#!/usr/bin/env python3
"""Estimate a Beat Brawler beat map from a local audio file."""

import argparse
import json
from pathlib import Path

import librosa
import numpy as np
from scipy.signal import find_peaks

SAMPLE_RATE = 22_050
HOP = 256
FRAME_LENGTH = 2048
MAX_ENERGY_POINTS = 2500


def normalize01(values):
    minimum = np.min(values)
    spread = np.ptp(values)
    if spread < 1e-12:
        return np.zeros_like(values)
    return (values - minimum) / spread


def energy_sections(onsets, energy, duration, target_sections):
    hop_seconds = HOP / SAMPLE_RATE
    smoothing_frames = min(len(onsets), round(1.0 / hop_seconds))
    novelty = np.convolve(onsets, np.ones(smoothing_frames) / smoothing_frames, mode="same")
    peaks, _ = find_peaks(
        novelty,
        distance=max(1, len(novelty) // target_sections),
        prominence=np.percentile(novelty, 70) * 0.25,
    )
    peaks = sorted(sorted(peaks, key=lambda peak: novelty[peak], reverse=True)[: target_sections - 1])
    boundaries = [0.0, *(float(peak * hop_seconds) for peak in peaks if peak * hop_seconds < duration), duration]
    means = [
        float(np.mean(energy[int(start / hop_seconds) : max(int(start / hop_seconds) + 1, int(end / hop_seconds))]))
        for start, end in zip(boundaries, boundaries[1:])
    ]
    low, high = np.percentile(means, [25, 75])
    labels = ["mid_energy"] * len(means)
    if high > low:
        labels = ["low_energy" if value <= low else "high_energy" if value >= high else "mid_energy" for value in means]
    return [
        {"start": start, "end": end, "label": label}
        for start, end, label in zip(boundaries, boundaries[1:], labels)
    ]


def analyze(input_path, target_sections=8, bpm_hint=None):
    if target_sections < 1:
        raise ValueError("Section count must be at least one.")
    if bpm_hint is not None and (not np.isfinite(bpm_hint) or bpm_hint <= 0):
        raise ValueError("BPM hint must be finite and positive.")

    samples, rate = librosa.load(input_path, sr=None, mono=True)
    if not len(samples) or not np.isfinite(samples).all():
        raise ValueError("Audio must contain finite samples.")
    duration = len(samples) / rate
    if rate != SAMPLE_RATE:
        samples = librosa.resample(samples, orig_sr=rate, target_sr=SAMPLE_RATE)

    onsets = librosa.onset.onset_strength(y=samples, sr=SAMPLE_RATE, hop_length=HOP)
    tempo, beat_times = librosa.beat.beat_track(
        onset_envelope=onsets, sr=SAMPLE_RATE, hop_length=HOP, units="time", bpm=bpm_hint
    )
    bpm = float(np.asarray(tempo).reshape(-1)[0])
    beats = [float(time) for time in beat_times if 0 <= time < duration]
    if not beats or not np.isfinite(bpm) or bpm <= 0:
        raise ValueError("No beat grid detected. Supply a track with a clear pulse.")
    if any(left >= right for left, right in zip(beats, beats[1:])):
        raise ValueError("Detected beat times must be strictly increasing.")

    rms = librosa.feature.rms(y=samples, frame_length=FRAME_LENGTH, hop_length=HOP)[0]
    energy = normalize01(rms)
    energy_times = librosa.frames_to_time(np.arange(len(energy)), sr=SAMPLE_RATE, hop_length=HOP)
    sample_times = np.linspace(0.0, duration, min(len(energy), MAX_ENERGY_POINTS))
    return {
        "schema_version": 1,
        "duration_seconds": duration,
        "bpm": bpm,
        "beats": beats,
        "energy_curve": np.interp(sample_times, energy_times, energy).round(5).tolist(),
        "sections": energy_sections(onsets, energy, duration, target_sections),
    }


def plot_analysis(data):
    import matplotlib.pyplot as plt

    times = np.linspace(0, data["duration_seconds"], len(data["energy_curve"]))
    plt.plot(times, data["energy_curve"], label="Normalized RMS energy")
    for beat in data["beats"]:
        plt.axvline(beat, color="black", alpha=0.15)
    for section in data["sections"]:
        plt.axvspan(section["start"], section["end"], alpha=0.10)
    plt.xlabel("Time (s)")
    plt.legend()
    plt.show()


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--input", required=True, type=Path, help="Local audio file")
    parser.add_argument("--output", default=Path("MusicAnalysis.json"), type=Path)
    parser.add_argument("--sections", type=int, default=8, help="Maximum energy segment count")
    parser.add_argument("--bpm", type=float, help="Optional independently verified tempo hint")
    parser.add_argument("--plot", action="store_true", help="Plot the estimated grid and energy")
    args = parser.parse_args()

    try:
        if args.input.resolve() == args.output.resolve():
            raise ValueError("Input and output must be separate files.")
        result = analyze(args.input, args.sections, args.bpm)
        encoded = json.dumps(result, indent=2, allow_nan=False) + "\n"
        args.output.write_text(encoded, encoding="utf-8")
    except (ValueError, OSError, RuntimeError) as exc:
        parser.exit(1, f"Audio analysis failed: {exc}\n")

    print(f"{args.output}: {result['bpm']:.1f} BPM, {len(result['beats'])} beats, {result['duration_seconds']:.2f} s")
    if args.plot:
        plot_analysis(result)


if __name__ == "__main__":
    main()
