# BeatBrawler

A single-player rhythm fighter built with **Unity, C# and Python**. Move freely, time attacks to the music and face an opponent that adapts to your last 32 actions.

[See the combat system](#how-a-fight-works) · [Review my contribution](#my-contribution) · [Check the test results](docs/evidence/WINDOWS_3b66a4d.md)

## Play on Windows

**Have `BeatBrawler-Windows-x64.zip`?** Right-click the ZIP, choose **Extract All**, open the extracted folder and double-click **BeatBrawler.exe**. Keep the whole folder together. The player needs no Unity installation. Start with **How to Play → Tutorial** or choose **Play** to set up a match.

**Used Code → Download ZIP?** GitHub supplies the Unity source. Install Unity **6000.7.1f1** with Windows build support and Python **3.11+**, extract the ZIP to a short path such as `C:\BB`, then double-click **Build and Play.cmd**. The first build runs the tests and takes several minutes. The game opens on success. [Build details and troubleshooting](docs/WINDOWS_BUILD.md)

![BeatBrawler title screen with Ember and Frost in Echo Grove](docs/images/title.png)

[Playtest guide](docs/QUICK_START.md) · [Engineering case study](docs/PORTFOLIO.md) · [Full roadmap](docs/ROADMAP.md) · [Windows results](docs/evidence/WINDOWS_3b66a4d.md)

## How a fight works

Play as **Ember** or **Frost** in **Echo Grove** or **Sunset Relay**. Choose Easy, Standard or Hard, then fight to Lantern Drift, Prism Drive or Voltage Rush.

Cross your rival to switch sides, jump to reposition, or charge a heavy attack. Each beat allows one combat action. Hold guard to reduce a normal hit from ten damage to two, or time a fresh guard within the final 75 ms to prevent damage. The music loops until a knockout.

| Choose the matchup | Time the next move |
|---|---|
| ![Sunset Relay setup with Standard difficulty and Prism Drive selected](docs/images/setup.png) | ![Ember and Frost facing each other under the beat meter](docs/images/fight.png) |

## My contribution

I developed the core player mechanics and helped design the interface. I independently refined combat timing, evaluated opponent strategies, built the tutorial and remappable controls, and automated regression tests on Windows and Linux.

## Engineering highlights

- **Rhythm scheduling.** A shared audio clock coordinates queued inputs, attack timing and opponent decisions. [Timing design](docs/RHYTHM_TIMING.md)
- **Adaptive AI.** In a seeded simulation, using action transitions improved next-move prediction on mixed patterns from 40.3% to 55.5%. Uniform random actions stayed near chance. [Benchmark and limitations](docs/AI_BENCHMARK.md)
- **Verification.** The Windows candidate passed 72 Unity tests. Two one-round captures recorded 125 beats without skips or duplicates. The 95th percentile dispatch delay was 19.99 ms at 720p and 19.70 ms at 1080p. These measure game processing, not speaker latency. [Measurements](docs/evidence/WINDOWS_3b66a4d.md)

## Engineering roadmap

| Phase | Engineering work | Status |
|---|---|---|
| 1 · Player controls | Connect movement, attack and guard inputs to fighter state and on-screen feedback. | Complete |
| 2 · Combat loop | Resolve hits, apply damage and reset match state for rematches. | Complete |
| 3 · Music analysis and timing | Extract beat maps in Python and schedule actions on Unity’s audio clock. | Complete |
| 4 · Adaptive opponent | Predict moves from action history and compare strategies in seeded simulations. | Complete |
| 5 · Game experience | Integrate arenas, fighters, advanced combat, menus, tutorial and remappable controls. | Complete |
| 6 · Automated verification and packaging | Run cross-platform tests, package the Windows build and measure timing. | Complete |
| 7 · Engineering documentation | Document the architecture, benchmark results and Windows build with gameplay screenshots. | Complete |

[Explore all seven phases](docs/ROADMAP.md) · [Project history](docs/PROJECT_HISTORY.md)

## Run and verify

Use the [Windows build instructions](docs/WINDOWS_BUILD.md) for the Unity 6000.7.1f1 build. The [portable verification suite](docs/evidence/PORTABLE_RESULTS.md) runs without Unity. See [test coverage](docs/TEST_MATRIX.md) for the scope of each result.