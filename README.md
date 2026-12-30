# Beat Brawler

A Unity/C# rhythm-based fighting game with beat-synchronized actions and an adaptive opponent that uses music characteristics and recent player decisions.

Originally developed as a CMPM 146 team project. This is Aleksandar Videv's independent continuation, not a claim of sole authorship of the original project. Historical contributor credit and release permissions are tracked in the project records.

**[Engineering case study](docs/PORTFOLIO.md) · [Windows measurements](docs/evidence/WINDOWS_3b66a4d.md) · [Run the portable checks](docs/evidence/PHASE_6_PORTABLE.md)**

## Play a match

Choose Ember or Frost, pick Echo Grove or Sunset Relay, and select Easy, Standard or Hard. Fight to a knockout on **Lantern Drift**, **Prism Drive** or **Voltage Rush**. The track loops until the fight ends.

Move through your opponent to change sides. Time a light attack, charge a heavy attack or guard just before impact. The tutorial walks through each move. Settings and Pause share keyboard remapping, music and effects volume, reduced motion and coaching.

## How the opponent adapts

The opponent uses up to 32 completed beat observations to estimate what the player will do next. It combines action frequencies with transitions between consecutive actions. Difficulty changes how it responds to repeated attacks, blocks and recovery opportunities.

- [AI benchmark](docs/AI_BENCHMARK.md) covers earlier seeded simulations and their limits.
- [Rhythm timing](docs/RHYTHM_TIMING.md) describes the beat scheduler and analyzer.

## Verification

The private Windows candidate passed 72 Unity tests. Across two one-round samples, the game dispatched all 125 recorded beats without a skip or duplicate. The 95th percentile dispatch delay was 19.99 ms at 720p and 19.70 ms at 1080p. This measures game-side scheduling. Audio output latency requires a separate measurement.

The [portable suite](docs/evidence/PHASE_6_PORTABLE.md) runs without launching Unity. The [Windows instructions](docs/WINDOWS_RC.md) cover asset staging, editor checks, packaging and physical validation. Three original practice recordings remain unverified.

- [Setup and controls](docs/QUICK_START.md) · [Project state](docs/PROJECT_STATE.md)
- [Roadmap](docs/ROADMAP.md) · [Test evidence](docs/TEST_MATRIX.md)
- [Asset permissions](docs/ASSET_PROVENANCE.md) · [Repository transfer](docs/REPOSITORY_TRANSFER.md)

Private development project. Hands-on acceptance and distribution permissions remain open.
