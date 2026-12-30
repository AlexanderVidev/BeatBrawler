# Beat scheduling and input timing

## Play and calibrate

The match menu offers Lantern Drift, Prism Drive and Voltage Rush. Each track loops until knockout. See the [Windows build notes](WINDOWS_BUILD.md).

With the default bindings, tap J for a light attack, hold H through a beat and release in green for a heavy attack, or hold K to guard. A fresh guard within 75 ms of impact prevents damage. See the [control guide](QUICK_START.md) for remapping. Escape pauses and resumes the duel. Pausing clears pending input and shifts future DSP deadlines by the pause duration.

`AudioSync.globalOffset` is an Inspector setting in seconds. Positive values shift gameplay later relative to the clip. The default is zero for the new tracks. The scheduler limits positive offset at the end of the track and adds count-in when an early first beat needs scheduling lead time. Scenario tests expose the observed DSP timestamp of gameplay dispatch and first physics damage separately. Output-device latency and perceived audiovisual alignment need local measurement.

When the game catches up after a frame hitch, it dispatches the most recent due beat and counts the intervening beats as skipped. The beat ID, planned DSP timestamp, observed DSP timestamp, and next interval are available to AI and gameplay callbacks before they run. In a live match, the end of the music clip starts the next loop.

## Analyze a local track

With Python 3.11 or 3.12, install the dependencies in a virtual environment and run the CLI. The historical `Assets/MusicAnalysis/musicAnalyzer.py` entry point also invokes this CLI.

```sh
python -m venv ../beatbrawler-analysis
. ../beatbrawler-analysis/bin/activate
python -m pip install -r Assets/MusicAnalysis/requirements.txt
python Tools/audio_analyzer.py --input /path/to/local-audio.ogg --output /path/to/beat-map.json
```

`--sections` caps the number of energy segments. `--bpm` accepts an independently verified tempo hint. `--plot` shows the grid against normalized RMS energy. The beat tracker estimates pulse from onsets, so inspect the plot when the groove or track boundaries make tempo or phase ambiguous.

| Version 1 field | Meaning |
|---|---|
| `schema_version` | Integer `1`. Existing unversioned maps retain their legacy interpretation. |
| `duration_seconds` | Decoded audio duration. The Unity importer may differ by up to 100 ms. |
| `bpm` | Global tempo estimate or verified hint. Scheduling uses the individual beat times. |
| `beats` | Strictly increasing seconds from the clip start, each in `[0, duration_seconds)`. |
| `energy_curve` | Uniform samples across the duration, inclusive of both endpoints. Normalized RMS values range from 0 to 1. |
| `sections` | Contiguous `{start, end, label}` intervals in seconds. `low_energy`, `mid_energy` and `high_energy` describe relative RMS within this track. |

## Verify

```sh
python -m unittest discover -s Tools -p 'test_*.py' -v
dotnet run --project Tools/TimingCheck -- Assets/Songs/PracticeMaps/*.json
```

The standalone .NET 8 check compiles the same C# scheduler as Unity. It exercises fixed and variable intervals, clock calibration, a pause, invalid maps, early input, missed beats during a hitch, and dispatch at 30, 60, and 120 simulated FPS. It prints dispatch error, counts and end-to-start delay change. It uses simulated frame timestamps.

In Unity 6000.7.1f1, run **Window → General → Test Runner → Play Mode**. `SupportedTrackCompletesAt60Fps` checks six maps, including three that use silent fixtures in the Windows kit. Each programmatic fight checks its beat count and result, and reports p95 and maximum DSP dispatch delay. `ScheduledBeatPublishesTimingBeforePhysicsImpact` logs a separate hit timestamp. Record editor version, platform, frame cap, DSP buffer and audio output configuration for actual timing evidence.

[Full engineering roadmap](ROADMAP.md)