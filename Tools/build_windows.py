"""Stage a clean private build from HEAD, run Unity and hash the Windows player."""
import argparse
import hashlib
import json
import os
import shutil
from pathlib import Path
import subprocess
import sys
import tempfile
import urllib.request
import xml.etree.ElementTree as ET
import zipfile

ROOT = Path(__file__).resolve().parents[1]
KIT = ROOT / "kit.json"
VERSION = (json.loads(KIT.read_text())["editor"] if KIT.exists() else
           (ROOT / "ProjectSettings/ProjectVersion.txt").read_text().splitlines()[0].split()[1])
DEFAULT = Path(os.environ.get("ProgramFiles", "C:/Program Files")) / "Unity/Hub/Editor" / VERSION / "Editor/Unity.exe"


PLAYER_GUIDE = """BeatBrawler | Windows x64

1. Extract the whole ZIP to a folder you can write to.
2. Double-click BeatBrawler.exe. Keep the Data folder, DLLs and Notices beside it.
3. Choose How to Play > Tutorial, or Play to set up a fight.

A/D or arrows: move    Space: jump    J: light attack
H: charge and release a heavy attack    K: guard    Esc: pause
Use Settings to change keys or adjust sound. No Unity installation is needed.
"""


def require(condition, reason):
    if not condition:
        raise RuntimeError(reason)


def results(path):
    root = ET.parse(path).getroot()
    cases = root.findall(".//test-case")
    for case in cases:
        if case.get("result") != "Passed":
            message = case.findtext("failure/message") or case.get("result")
            print(case.get("fullname"), str(message)[:500], flush=True)
    require(root.get("result") == "Passed" and cases and
            len(cases) == int(root.get("total", "-1")) and
            all(c.get("result") == "Passed" for c in cases), f"Unverified suite in {path}")
    return [c.get("fullname", "") for c in cases]


def digest(path):
    with path.open("rb") as stream:
        return hashlib.file_digest(stream, "sha256").hexdigest()


def archive_source(archive):
    """Stage only project inputs from an extracted GitHub source ZIP."""
    # Windows may supply an 8.3 alias for a temporary directory.
    root = ROOT.resolve()
    with zipfile.ZipFile(archive, "w", zipfile.ZIP_DEFLATED) as bundle:
        for folder in ("Assets", "Packages", "ProjectSettings", "Tools", "ThirdParty"):
            for path in sorted((root / folder).rglob("*")):
                rel = path.relative_to(root)
                if "__pycache__" in rel.parts or (folder == "Tools" and {"bin", "obj"} & set(rel.parts)):
                    continue
                if path.is_file() and path.resolve().is_relative_to(root):
                    bundle.write(path, rel)


def stage(out, revision):
    project = out / "project"
    project.mkdir()
    archive = out / "source.zip"
    if KIT.exists():
        shutil.copyfile(ROOT / "source.zip", archive)
        require(digest(archive) == json.loads(KIT.read_text())["sourceSHA256"], "Damaged kit")
    elif revision == "source-zip":
        archive_source(archive)
    else:
        subprocess.run(["git", "archive", "--format=zip", "-o", archive, revision,
                        "Assets", "Packages", "ProjectSettings", "Tools", "ThirdParty"], cwd=ROOT, check=True,
                       env={**os.environ, "GIT_LFS_SKIP_SMUDGE": "1"})
    with zipfile.ZipFile(archive) as source:
        source.extractall(project)
    require((project / "ProjectSettings/ProjectVersion.txt").read_text().splitlines()[0].split()[1] == VERSION,
            "Editor version mismatch")
    songs = list((project / "Assets/Resources/MatchMusic").glob("*.ogg"))
    require(len(songs) == 3, "Expected three full tracks")
    for song in songs:
        with song.open("rb") as stream:
            require(stream.read(4) == b"OggS", f"Missing OGG data in {song}")
    excluded = []
    for track in (project / "Assets/Songs/PracticeMaps").glob("*.ogg"):
        if track.stat().st_size < 512 and track.read_bytes().startswith(b"version https://git-lfs"):
            excluded.append(track.name)
            # Only remove pointer placeholders in this new build workspace.
            track.unlink()
            track.with_suffix(".ogg.meta").unlink()
    if excluded:
        (project / "omitted-practice.txt").write_text("\n".join(sorted(excluded)))
    subprocess.run([sys.executable, "Tools/stage_game_art.py"], cwd=project, check=True)
    artwork = list((project / "Assets/Resources/EchoGrove").glob("*.bytes"))
    require(len(artwork) == 15 and all(f.read_bytes().startswith(b"\x89PNG") for f in artwork),
            "Missing or corrupt staged art")
    return project, excluded


def bundle_runtime(kit, archive):
    # Official x64 embeddable distribution, including LICENSE.txt.
    # https://www.python.org/downloads/release/python-31312/
    if archive is None:
        archive = Path(kit.filename).parent / "python-embed.zip"
        url = "https://www.python.org/ftp/python/3.13.12/python-3.13.12-embed-amd64.zip"
        with urllib.request.urlopen(url, timeout=90) as response, archive.open("wb") as dest:
            shutil.copyfileobj(response, dest)
    require(digest(archive) == "76f238f606250c87c6beac75dccd35ee99070a13490555936abb6cb64ecce3d0",
            "Unexpected Windows runtime checksum")
    with zipfile.ZipFile(archive) as runtime:
        for name in runtime.namelist():
            kit.writestr("Runtime/" + name, runtime.read(name))


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--editor", type=Path, default=DEFAULT)
    parser.add_argument("--stage-only", action="store_true")
    parser.add_argument("--runtime", type=Path, help="Cached official Windows embed ZIP for kit creation")
    parser.add_argument("--play", action="store_true", help="Start the verified player after building")
    args = parser.parse_args()
    if not args.stage_only:
        require(os.name == "nt" and args.editor.is_file(), f"Install and activate Unity {VERSION} or pass --editor")
    if KIT.exists():
        revision = json.loads(KIT.read_text())["revision"]
    elif not (ROOT / ".git").exists():
        revision = "source-zip"
    else:
        revision = subprocess.check_output(["git", "rev-parse", "HEAD"], cwd=ROOT, text=True).strip()
        print("Exporting commit", revision, "without local edits")
    parent = ROOT / "Builds"
    parent.mkdir(exist_ok=True)
    out = Path(tempfile.mkdtemp(prefix=revision[:8] + "-", dir=parent))
    print("Evidence directory", out, flush=True)
    project, excluded = stage(out, revision)
    record = dict(revision=revision, editor=VERSION, omittedPointers=excluded,
                  sourceSHA256=digest(out / "source.zip"), status="staged")
    manifest = out / "evidence.json"

    def save():
        manifest.write_text(json.dumps(record, indent=2))

    save()
    if args.stage_only:
        if not KIT.exists():
            with zipfile.ZipFile(out / "BeatBrawler-Windows-Kit.zip", "w", zipfile.ZIP_DEFLATED) as kit:
                kit.write(out / "source.zip", "source.zip")
                kit.write(manifest, "kit.json")
                kit.write(project / "Tools/build_windows.py", "Tools/build_windows.py")
                kit.write(project / "Tools/profile_summary.py", "Tools/profile_summary.py")
                kit.write(ROOT / "docs/WINDOWS_BUILD.md", "README.md")
                launcher = (project / "Tools/Build.cmd").read_text(encoding="ascii")
                kit.writestr("Build.cmd", launcher.replace("\n", "\r\n"))
                bundle_runtime(kit, args.runtime)
        return
    editor = args.editor.resolve()

    def unity(label, *options):
        log = out / (label + ".log")
        print(f"Running {label}. Progress in {log}", flush=True)
        subprocess.run([editor, "-batchmode", "-projectPath", project, "-buildTarget", "Win64",
                        "-logFile", log, *options], check=True, timeout=3600)
        require(VERSION in log.read_text(encoding="utf8", errors="replace"), "Unexpected editor log")

    for suite in ("EditMode", "PlayMode"):
        target = out / (suite + ".xml")
        if suite == "PlayMode":
            # EditMode resolves UGUI into this new project's package cache.
            settings = project / "Assets/TextMesh Pro/Resources/TMP Settings.asset"
            if not settings.is_file():
                cache = project / "Library/PackageCache"
                packages = list(cache.glob("com.unity.ugui@*/**/TMP Essential Resources.unitypackage"))
                require(len(packages) == 1, f"Expected UGUI TMP Essential Resources under {cache}")
                unity("ImportTMP", "-importPackage", packages[0], "-quit")
                require(settings.is_file(), "TMP resources did not import. Check ImportTMP.log")
            record["silentPracticeTimingOnly"] = excluded
            save()
        try:
            unity(suite, "-runTests", "-testPlatform", suite, "-testResults", target)
        except subprocess.CalledProcessError:
            if target.is_file():
                results(target)
            raise
        cases = results(target)
        if suite == "PlayMode":
            for name in ("MainMatrixAndRematches", "RejectsDamagedBindingsAtomically", "RejectsNonFiniteVolume"):
                require(any(c.endswith("." + name) for c in cases), f"Missing test {name}")
        record[suite] = len(cases)
        save()
    player = out / "Player"
    player.mkdir()
    exe = player / "BeatBrawler.exe"
    unity("Build", "-quit", "-buildWindows64Player", exe)
    for name in ("BeatBrawler.exe", "UnityPlayer.dll", "BeatBrawler_Data/globalgamemanagers"):
        require((player / name).is_file() and (player / name).stat().st_size, f"Missing {name}")
    notices = player / "Notices"
    notices.mkdir()
    art = project / "ThirdParty/ArtSources"
    shutil.copyfile(art / "manifest.json", notices / "Art.json")
    for source, member in [("Martial Hero 3", "Martial Hero 3/License.txt"),
                           ("Medieval Warrior Pack 3", "Medieval Warrior Pack 3/License.txt"),
                           ("Rajdhani-source", "Rajdhani/OFL.txt")]:
        with zipfile.ZipFile(art / (source + ".zip")) as z:
            (notices / (source + ".txt")).write_bytes(z.read(member))
    shutil.copyfile(project / "Packages/packages-lock.json", notices / "packages-lock.json")
    for license_file in (project / "Library/PackageCache").glob("*/LICENSE*"):
        if license_file.is_file():
            shutil.copyfile(license_file, notices / (license_file.parent.name + "-" + license_file.name))
    # Unity symbol and diagnostic folders can contain source and local paths.
    package = out / "BeatBrawler-Windows-x64.zip"
    with zipfile.ZipFile(package, "w", zipfile.ZIP_DEFLATED) as bundle:
        bundle.writestr("START HERE.txt", PLAYER_GUIDE)
        for f in sorted(player.rglob("*")):
            rel = f.relative_to(player)
            if f.is_file() and not any("DoNotShip" in p or "BackUpThisFolder" in p for p in rel.parts):
                bundle.write(f, rel)
    record.update(status="built, pending physical verification", exeSHA256=digest(exe),
                  zipSHA256=digest(package))
    save()
    print(manifest.read_text())
    print("Play:", exe, flush=True)
    print("Player ZIP:", package, flush=True)
    if args.play:
        subprocess.Popen([str(exe)], cwd=player)


if __name__ == "__main__":
    main()
