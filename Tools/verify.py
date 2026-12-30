"""Portable Phase 6 checks. Run with python Tools/verify.py."""
import csv
import hashlib
import json
import os
import platform
import subprocess
import sys
import unittest
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
os.chdir(ROOT)
OUT = Path("verification")
OUT.mkdir(exist_ok=True)
os.environ["DOTNET_NOLOGO"] = "1"
old = sorted(Path("Assets/Songs/PracticeMaps").glob("*.json"))
current = sorted(Path("Assets/Resources/MatchMusic").glob("*-map.json"))


def require(condition, message):
    if not condition:
        raise ValueError(message)


def tests():
    suite = unittest.defaultTestLoader.discover("Tools")
    result = unittest.TextTestRunner(verbosity=2).run(suite)
    report["python"] = dict(total=result.testsRun, skipped=len(result.skipped),
                            errors=len(result.errors), failures=len(result.failures))
    require(result.testsRun >= 11 and result.wasSuccessful() and not result.skipped,
            "Missing, skipped or failing Python tests")


def assets():
    import soundfile
    import numpy as np
    require(len(current) == len(old) == 3, "Missing maps")
    durations = {}
    for path in current:
        audio, rate = soundfile.read(path.with_name(path.name.replace("-map.json", ".ogg")))
        seconds = len(audio) / rate
        require(rate == 44100 and np.isfinite(audio).all() and np.any(audio)
                and abs(seconds - json.loads(path.read_text())["duration_seconds"]) < .1,
                f"Invalid audio {path}")
        durations[path.stem] = seconds
    report["seconds"] = durations
    direct = json.loads(Path("Packages/manifest.json").read_text())["dependencies"]
    locked = json.loads(Path("Packages/packages-lock.json").read_text())["dependencies"]
    for name, version in direct.items():
        require(locked[name]["version"] == version, f"Dependency mismatch {name}")
    report["packages"] = {"direct": len(direct), "locked": len(locked)}
    base = Path("ThirdParty/ArtSources")
    archives = json.loads((base / "manifest.json").read_text())["archives"]
    require(len(archives) == 4, "Incomplete archive manifest")
    for entry in archives:
        data = (base / entry["file"]).read_bytes()
        require(hashlib.sha256(data).hexdigest() == entry["sha256"], entry["file"])


def run(name, paths=()):
    proc = subprocess.run(["dotnet", "run", "--project", "Tools/" + name, "--", *paths],
                          capture_output=True, text=True, timeout=300)
    (OUT / (name + ".txt")).write_text(proc.stdout + proc.stderr)
    if proc.returncode:
        print(proc.stdout[-1500:], proc.stderr[-1500:])
        proc.check_returncode()
    return proc.stdout


def timing():
    rows = json.loads(run("TimingCheck", old + current))
    require(len(rows) == 16 and sum(r["hitch"] for r in rows) == 1, "Timing coverage")
    for r in rows:
        require(r["duplicate"] == 0 and r["scheduled"] == r["dispatched"] + r["skipped"]
                and (r["skipped"] > 0 if r["hitch"] else r["skipped"] == 0)
                and 0 <= r["p95_ms"] <= r["max_ms"]
                and (r["fps"] != 60 or r["hitch"] or r["p95_ms"] <= 33), str(r))
    report["timing"] = rows


def cadence():
    lines = run("CombatCadenceCheck").splitlines()
    start = next(i for i, line in enumerate(lines) if line.startswith("tier,mode,"))
    rows = list(csv.DictReader(lines[start:]))
    require(len(rows) == len({(r["tier"], r["mode"], r["profile"]) for r in rows}) == 120
            and all(0 < int(r["beats"]) <= 2160 and 0 <= int(r["wins"]) <= 30 for r in rows),
            "Invalid cadence matrix")
    report["cadenceRows"] = len(rows)


def ai():
    data = json.loads(run("AICheck", old))
    require(data["deterministicChecks"] == "passed" and data["firstSeed"] == 1000
            and data["seedsPerScenario"] == 32, "AI configuration")
    predictions = data["predictions"]
    require([(p["profile"], p["observations"], p["frequencyCorrect"], p["bigramCorrect"])
             for p in predictions] == [
                 ("Pattern", 5120, 352, 5056), ("Spam", 5120, 5088, 5088),
                 ("Defensive", 5120, 3823, 3801), ("Mixed", 5120, 2061, 2842),
                 ("Random", 5120, 1737, 1724)], "Prediction baseline changed")
    rows = data["matches"]
    require(len(rows) == len({(r["difficulty"], r["mode"], r["profile"]) for r in rows}) == 75
            and all(min(r["wins"], r["losses"], r["draws"]) >= 0 and
                    r["wins"] + r["losses"] + r["draws"] == 96 for r in rows), "Match matrix")
    report["ai"] = data


report = dict(revision=subprocess.check_output(["git", "rev-parse", "HEAD"], text=True).strip(),
              sdks=subprocess.check_output(["dotnet", "--list-sdks"], text=True).splitlines(),
              system=platform.platform(), interpreter=platform.python_version(), checks={})
for check in (tests, assets, timing, cadence, ai):
    try:
        check()
        report["checks"][check.__name__] = "pass"
    except Exception as error:
        report["checks"][check.__name__] = str(error) or type(error).__name__
    print(check.__name__, report["checks"][check.__name__], flush=True)
    (OUT / "report.json").write_text(json.dumps(report, allow_nan=False))
sys.exit(any(status != "pass" for status in report["checks"].values()))
