# Phase 3 rhythm timing

## Play and calibrate

The Main song menu offers Slate Circuit, Copper Current and Static Relay. The development branch stores the three original encodes through Git LFS. After checking out the branch, use `git lfs pull` if a remote checkout contains pointers in place of clips.

Press J or K up to **200 ms before** the upcoming beat to queue an attack or guard. The latest eligible press replaces the earlier one and guard takes priority when both keys go down on the same frame. A press after a beat can only qualify for a future beat. If a frame hitch skips the targeted beat, its input expires. Escape pauses and resumes the duel. Pausing clears pending input and shifts future DSP deadlines by the pause duration.

`AudioSync.globalOffset` is an Inspector setting in seconds. Positive values shift gameplay later relative to the clip. The default is zero for the new tracks. The scheduler limits positive offset at the end of the track and adds count-in when an early first beat needs scheduling lead time. Scenario tests expose the observed DSP timestamp of gameplay dispatch and first physics damage separately. Output-device latency and perceived audiovisual alignment need local measurement.

When the game catches up after a frame hitch, it dispatches the most recent due beat and counts the intervening beats as skipped. The beat ID, planned DSP timestamp, observed DSP timestamp, and next interval are available to AI and gameplay callbacks before they run. If the last beat is close to the clip end, the round allows up to 150 ms after that beat for physics contact.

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
dotnet run --project Tools/TimingCheck -- Assets/Songs/Phase3/*.json
```

The standalone .NET 8 check compiles the same C# scheduler as Unity. It exercises fixed and variable intervals, clock calibration, a pause, invalid maps, early input, missed beats during a hitch, and dispatch at 30, 60, and 120 simulated FPS. It prints dispatch error, counts and end-to-start delay change. It uses simulated frame timestamps.

In Unity 6000.1.13f1, run **Window → General → Test Runner → Play Mode**. `SupportedTrackCompletesAt60Fps` plays each imported track in a programmatic fight, checks its beat count and result, and reports p95 and maximum DSP dispatch delay. `ScheduledBeatPublishesTimingBeforePhysicsImpact` logs a separate hit timestamp. Record editor version, platform, frame cap, DSP buffer and audio output configuration for actual timing evidence.
