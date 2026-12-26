#!/usr/bin/env python3
"""
Music Analyzer

Outputs JSON with:
  - bpm: float
  - beats: list[float]                    (beat times in seconds)
  - energy_curve: list[float]             (downsampled RMS 0–1)
  - sections: list[{start, end, label}] 

Usage:
  python musicAnalyzer.py --input path/to/song.mp3 --output MusicAnalysis.json
  or
  python musicAnalyzer.py --input path/to/song.mp3 --output MusicAnalysis.json --sections num-of-sections --plot
"""

import argparse
import json
import math
from dataclasses import dataclass, asdict
from typing import List, Dict

import numpy as np
import librosa
from scipy.signal import find_peaks

import matplotlib.pyplot as plt


# --------------------------- Helpers ---------------------------

def normalize01(x: np.ndarray) -> np.ndarray:
    """Normalize array to [0, 1]"""
    x = np.asarray(x, dtype=float)
    if x.size == 0:
        return x
    lo, hi = float(np.min(x)), float(np.max(x))
    if hi <= lo + 1e-12:
        return np.zeros_like(x)
    return (x - lo) / (hi - lo)


def downsample_curve(curve: np.ndarray, max_points: int = 2500) -> np.ndarray:
    """Uniformly downsample curve to <= max_points while preserving shape."""
    curve = np.asarray(curve, dtype=float)
    if curve.size <= max_points:
        return curve
    idx = np.linspace(0, curve.size - 1, max_points).astype(int)
    return curve[idx]


def section_labels_from_energy(boundary_times: np.ndarray, energy_per_frame: np.ndarray, hop_time: float) -> List[Dict]:
    """
    Label segments by relative energy percentiles:
    - highest → 'chorus'
    - lowest  → 'break' (or 'intro' if first)
    - middle  → 'verse'
    """
    sections: List[Dict] = []

    # Compute mean energy per segment
    means = []
    for i in range(len(boundary_times) - 1):
        s, e = float(boundary_times[i]), float(boundary_times[i + 1])
        a = int(round(s / hop_time))
        b = max(a + 1, int(round(e / hop_time)))
        val = float(np.mean(energy_per_frame[a:b])) if b > a else 0.0
        means.append(val)

    if len(means):
        p25, p75 = np.percentile(means, [25, 75])
    else:
        p25 = p75 = 0.0

    for i in range(len(boundary_times) - 1):
        s, e = float(boundary_times[i]), float(boundary_times[i + 1])
        a = int(round(s / hop_time))
        b = max(a + 1, int(round(e / hop_time)))
        m = float(np.mean(energy_per_frame[a:b])) if b > a else 0.0
        if i == 0 and m <= p25:
            lab = "break"  # or "intro" if you prefer
        elif m >= p75:
            lab = "chorus"
        elif m <= p25:
            lab = "break"
        else:
            lab = "verse"
        sections.append({"start": round(s, 3), "end": round(e, 3), "label": lab})

    return sections


def novelty_boundaries(onset_env: np.ndarray, target_sections: int, hop_time: float) -> np.ndarray:

    novelty = np.asarray(onset_env, dtype=float)

    win = max(5, int(round(1.0 / hop_time)))  # roughly 1 second in frames
    if win > 1:
        novelty = np.convolve(novelty, np.ones(win) / win, mode="same")

    # space peaks to hit target_sections-ish
    distance = max(1, novelty.size // max(1, target_sections))
    prominence = np.percentile(novelty, 70) * 0.25
    peaks, _ = find_peaks(novelty, distance=distance, prominence=prominence)

    boundaries = [0] + sorted(peaks.tolist()) + [novelty.size - 1]
    return np.asarray(boundaries, dtype=float) * hop_time


def coerce_scalar(x) -> float:
    x_arr = np.atleast_1d(x)
    return float(x_arr[0])


# --------------------------- Data type ---------------------------

@dataclass
class Analysis:
    bpm: float
    beats: List[float]
    energy_curve: List[float]
    sections: List[Dict]


# --------------------------- Analysis ---------------------------

def analyze(input_path: str, output_path: str, target_sections: int = 8, plot: bool = False) -> None:

    # ---- Tunables for speed/robustness ----
    SR = None        # keep native SR (set 22050 for more speed if desired)
    HOP = 2048       # large hop → fewer frames → faster
    FRAME_LEN = 4096 # for RMS; should be >= HOP
    MAX_SECONDS = None  # cap analysis duration, for depbugging

    # Load audio
    y, sr = librosa.load(input_path, sr=SR, mono=True, duration=MAX_SECONDS)

    # Onset envelope & beat tracking
    onset_env = librosa.onset.onset_strength(y=y, sr=sr, hop_length=HOP)
    tempo, beat_times = librosa.beat.beat_track(
        onset_envelope=onset_env, sr=sr, hop_length=HOP, units="time"
    )
    tempo_f = coerce_scalar(tempo)
    beat_times = np.atleast_1d(beat_times).astype(float)
    beat_times_list = beat_times.ravel().tolist()

    # RMS energy → normalize to [0,1]
    rms = librosa.feature.rms(y=y, frame_length=FRAME_LEN, hop_length=HOP)[0]
    # replace arr.ptp() with np.ptp(arr) for NumPy ≥ 2.0
    rms_n = (rms - float(np.min(rms))) / (float(np.ptp(rms)) + 1e-12)
    rms_n = np.clip(rms_n, 0.0, 1.0)

    # Boundaries from novelty; then label via energy
    hop_time = HOP / float(sr)
    boundaries = novelty_boundaries(onset_env, target_sections, hop_time)

    # ensure we end at track end
    track_dur = len(y) / float(sr)
    if boundaries[-1] < track_dur - 1.5 * hop_time:
        boundaries = np.append(boundaries, track_dur)

    sections = section_labels_from_energy(boundaries, rms_n, hop_time)

    # Downsample energy
    energy_curve = downsample_curve(rms_n, max_points=2500)

    data = Analysis(
        bpm=float(np.round(tempo_f, 3)),
        beats=[float(np.round(t, 3)) for t in beat_times_list],
        energy_curve=[float(np.round(v, 5)) for v in energy_curve.tolist()],
        sections=sections,
    )

    with open(output_path, "w") as f:
        json.dump(asdict(data), f, indent=2)

    print(
        f"Wrote analysis → {output_path} | "
        f"tempo={tempo_f:.1f} BPM | beats={len(beat_times_list)} | sections={len(sections)}"
    )

    if plot:
        # Diagnostic plots, for debugging
        t_env = librosa.frames_to_time(np.arange(len(onset_env)), sr=sr, hop_length=HOP)
        t_rms = librosa.frames_to_time(np.arange(len(rms_n)), sr=sr, hop_length=HOP)

        plt.figure()
        plt.plot(t_env, normalize01(onset_env), label="onset_env")
        for bt in beat_times_list:
            plt.axvline(bt, alpha=0.2)
        plt.title(f"Beats & Onset envelope ({tempo_f:.1f} BPM)")
        plt.legend()
        plt.tight_layout()

        plt.figure()
        plt.plot(t_rms, rms_n, label="RMS energy")
        for seg in sections:
            plt.axvspan(seg["start"], seg["end"], alpha=0.12)
            plt.text((seg["start"] + seg["end"]) / 2, 0.9, seg["label"],
                     ha="center", va="center", fontsize=8)
        plt.title("Energy curve + sections")
        plt.legend()
        plt.tight_layout()
        plt.show()


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--input", required=True, help="Path to audio (wav/mp3/flac/etc.)")
    ap.add_argument("--output", default="MusicAnalysis.json", help="Output JSON")
    ap.add_argument("--sections", type=int, default=8, help="Target number of sections")
    ap.add_argument("--plot", action="store_true", help="Show diagnostic plots")
    args = ap.parse_args()

    analyze(args.input, args.output, target_sections=args.sections, plot=args.plot)


if __name__ == "__main__":
    main()
