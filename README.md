# BeatBrawler

A single-player rhythm fighter built with **Unity, C# and Python**. Move freely, time attacks to the music and face an opponent that adapts to your last 32 actions.

![BeatBrawler title screen with Ember and Frost in Echo Grove](docs/images/title.png)

[Playtest guide](docs/QUICK_START.md) · [Engineering case study](docs/PORTFOLIO.md) · [Full roadmap](docs/ROADMAP.md) · [Windows results](docs/evidence/WINDOWS_3b66a4d.md)

## How a fight works

Choose Ember or Frost, an arena, a difficulty and a soundtrack. Each beat allows one combat action. Hold guard to reduce a normal hit from ten damage to two, or time a fresh guard within the final 75 ms to prevent damage. The music loops until a knockout.

| Choose the matchup | Time the next move |
|---|---|
| ![Sunset Relay setup with Hard difficulty and Prism Drive selected](docs/images/setup.png) | ![Ember and Frost facing each other under the beat meter](docs/images/fight.png) |

*Screenshots from earlier Windows development builds.*

## My contribution

I developed the core player mechanics and contributed to the interface in the original collaboration. I then took BeatBrawler forward independently, refining combat timing, evaluating opponent strategies, building the tutorial and remappable controls, and automating regression tests on Windows and Linux.

## Engineering highlights

- **Rhythm scheduling.** A shared audio clock coordinates queued inputs, attack timing and opponent decisions. [Timing design](docs/RHYTHM_TIMING.md)
- **Adaptive AI.** In a seeded simulation, using action transitions improved next-move prediction on mixed patterns from 40.3% to 55.5%. Uniform random actions stayed near chance. [Benchmark and limitations](docs/AI_BENCHMARK.md)
- **Verification.** The Windows candidate passed 72 Unity tests. Two one-round captures recorded 125 beats without skips or duplicates. The 95th percentile dispatch delay was 19.99 ms at 720p and 19.70 ms at 1080p. These measure game processing, not speaker latency. [Measurements](docs/evidence/WINDOWS_3b66a4d.md)

## Development timeline

| Phase | Engineering work | Status |
|---|---|---|
| 1 · Player mechanics and UI | Developed core player mechanics, contributed to the original interface and audited the Unity scene for continued development. | Complete |
| 2 · Combat foundation | Tested hit detection, guarding, movement, round resets and rematches. | Complete |
| 3 · Rhythm engine | Scheduled actions against the audio clock and analyzed tracks in Python. | Complete |
| 4 · Adaptive opponent | Compared action frequencies and transition models in seeded simulations. | Complete |
| 5 · Playable game | Integrated pixel art, arenas, jumping, heavy attacks, tutorial, HUD and remappable controls. | Implemented |
| 6 · Verification | Automated checks on Windows and Linux, packaged a Windows candidate and measured frame and beat timing. | Final checks open |
| 7 · Presentation and distribution | Documented engineering decisions and results. Public distribution awaits approval. | In progress |

## Run and verify

Use the [Windows build instructions](docs/WINDOWS_RC.md) for the private Unity 6000.7.1f1 candidate. The [portable verification suite](docs/evidence/PHASE_6_PORTABLE.md) runs without Unity. See [test coverage](docs/TEST_MATRIX.md) for remaining checks.

## Credits and availability

See [original contributors](docs/REPOSITORY_TRANSFER.md) and [asset credits](docs/ASSET_PROVENANCE.md). The Windows build remains private pending final playtesting and permissions review.
