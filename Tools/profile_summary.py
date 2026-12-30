"""Read the paired frame and dispatch files produced by -bbProfile."""
import csv
import json
import math
from pathlib import Path
from statistics import median
import sys


def read(path):
    with path.open(encoding="utf-8-sig") as stream:
        meta = dict(pair.split("=") for pair in next(stream).split()[1:])
        rows = list(csv.DictReader(stream))
    if meta["bufferFull"] != "False" or not rows:
        raise ValueError(f"Truncated or empty profile {path}")
    return meta, rows


def p95(values):
    return sorted(values)[math.ceil(len(values) * .95) - 1]


def summarize(path):
    meta, frames = read(path)
    dispatch, beats = read(path.with_suffix(".beats.csv"))
    times = [float(row["frame_ms"]) for row in frames]
    delays = [float(row["delay_ms"]) for row in beats]
    allocated = [int(row["gc_bytes"]) for row in frames]
    if not all(math.isfinite(t) and t >= 0 for t in times + delays) or sum(times) == 0:
        raise ValueError("Invalid frame or dispatch times")
    skips = sum(int(row["skipped"]) for row in beats)
    duplicates = int(dispatch["duplicates"])
    return dict(session=meta, frames=len(frames), rounds=len({r["round"] for r in frames}),
                median_ms=median(times), p95_ms=p95(times), mean_fps=1000 * len(times) / sum(times),
                gc_bytes_per_second=None if min(allocated) < 0 else 1000 * sum(allocated) / sum(times),
                dispatches=len(beats), beat_p95_ms=p95(delays), skipped=skips, duplicates=duplicates,
                timing_within_target=not skips and not duplicates and p95(delays) <= 33)


if __name__ == "__main__":
    if len(sys.argv) < 2:
        sys.exit("Pass the frame CSV path for each run")
    for arg in sys.argv[1:]:
        print(json.dumps(summarize(Path(arg)), indent=2, allow_nan=False))
