"""Stage a clean private build from HEAD, run Unity and hash the Windows player."""
import argparse
import hashlib
import json
import os
from pathlib import Path
import subprocess
import sys
import tempfile
import xml.etree.ElementTree as ET
import zipfile

ROOT = Path(__file__).resolve().parents[1]
VERSION = (ROOT / "ProjectSettings/ProjectVersion.txt").read_text().splitlines()[0].split()[1]
DEFAULT = Path(os.environ.get("ProgramFiles", "C:/Program Files")) / "Unity/Hub/Editor" / VERSION / "Editor/Unity.exe"


def require(condition, reason):
    if not condition:
        raise RuntimeError(reason)


def results(path):
    root = ET.parse(path).getroot()
    cases = root.findall(".//test-case")
    require(root.get("result") == "Passed" and cases and
            len(cases) == int(root.get("total", "-1")) and
            all(c.get("result") == "Passed" for c in cases), f"Unverified suite in {path}")
    return [c.get("fullname", "") for c in cases]


def digest(path):
    with path.open("rb") as stream:
        return hashlib.file_digest(stream, "sha256").hexdigest()


def stage(out, revision):
    project = out / "project"
    project.mkdir()
    archive = out / "source.zip"
    subprocess.run(["git", "archive", "--format=zip", "-o", archive, revision,
                    "Assets", "Packages", "ProjectSettings", "Tools", "ThirdParty"], cwd=ROOT, check=True)
    with zipfile.ZipFile(archive) as source:
        source.extractall(project)
    excluded = []
    for track in (project / "Assets/Songs/Phase3").glob("*.ogg"):
        if track.stat().st_size < 512 and track.read_bytes().startswith(b"version https://git-lfs"):
            excluded.append(track.name)
            # Only remove pointer placeholders in this new build workspace.
            track.unlink()
            track.with_suffix(".ogg.meta").unlink()
    subprocess.run([sys.executable, "Tools/stage_echo.py"], cwd=project, check=True)
    artwork = list((project / "Assets/Resources/EchoGrove").glob("*.bytes"))
    require(len(artwork) == 15 and all(f.read_bytes().startswith(b"\x89PNG") for f in artwork),
            "Missing or corrupt staged art")
    return project, excluded


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--editor", type=Path, default=DEFAULT)
    parser.add_argument("--stage-only", action="store_true")
    args = parser.parse_args()
    if not args.stage_only:
        require(os.name == "nt" and args.editor.is_file(), f"Install and activate Unity {VERSION} or pass --editor")
    revision = subprocess.check_output(["git", "rev-parse", "HEAD"], cwd=ROOT, text=True).strip()
    require(not subprocess.check_output(["git", "status", "--porcelain", "--untracked-files=no"], cwd=ROOT),
            "Commit tracked changes before building from HEAD")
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
        return
    editor = args.editor.resolve()

    def unity(label, *options):
        log = out / (label + ".log")
        subprocess.run([editor, "-batchmode", "-projectPath", project, "-buildTarget", "Win64",
                        "-logFile", log, *options], check=True, timeout=3600)
        require(VERSION in log.read_text(encoding="utf8", errors="replace"), "Unexpected editor log")

    for suite in ("EditMode", "PlayMode"):
        target = out / (suite + ".xml")
        unity(suite, "-runTests", "-testPlatform", suite, "-testResults", target)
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
    # Unity symbol and diagnostic folders can contain source and local paths.
    package = out / "BeatBrawler-private.zip"
    with zipfile.ZipFile(package, "w", zipfile.ZIP_DEFLATED) as bundle:
        for f in sorted(player.rglob("*")):
            rel = f.relative_to(player)
            if f.is_file() and not any("DoNotShip" in p or "BackUpThisFolder" in p for p in rel.parts):
                bundle.write(f, rel)
    record.update(status="built, pending physical verification", exeSHA256=digest(exe),
                  zipSHA256=digest(package))
    save()
    print(manifest.read_text())


if __name__ == "__main__":
    main()
