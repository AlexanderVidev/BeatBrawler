# Beat Brawler

A Unity/C# rhythm-based fighting game with beat-synchronized actions and an adaptive opponent that uses music characteristics and recent player decisions.

Originally developed as a CMPM 146 team project. This is Aleksandar Videv's independent continuation, not a claim of sole authorship of the original project. Historical contributor credit and release permissions are tracked in the project records.

## Play a match

Choose Ember or Frost, pick Echo Grove or Sunset Relay, and select Easy, Standard or Hard. Fight to a knockout on **Lantern Drift**, **Prism Drive** or **Voltage Rush**. The track loops until the fight ends.

Move through your opponent to change sides. Time a light attack, charge a heavy attack or guard just before impact. The tutorial walks through each move. Settings and Pause share keyboard remapping, music and effects volume, reduced motion and coaching.

## How the opponent adapts

The opponent uses up to 32 completed beat observations to estimate what the player will do next. It combines action frequencies with transitions between consecutive actions. Difficulty changes how it responds to repeated attacks, blocks and recovery opportunities.

- [AI benchmark](docs/AI_BENCHMARK.md) covers earlier seeded simulations and their limits.
- [Rhythm timing](docs/RHYTHM_TIMING.md) describes the beat scheduler and analyzer.

## Development status

Playable on Windows in the asset-complete workspace. Phase 6A covered accelerated rematches, audio metadata and timing. Phase 6 combines automated checks, profiling, hands-on playtesting and a clean Windows candidate. Phase 7 turns the verified results into a case study and release materials subject to permissions.

- [Setup and controls](docs/QUICK_START.md) · [Project state](docs/PROJECT_STATE.md)
- [Roadmap](docs/ROADMAP.md) · [Test evidence](docs/TEST_MATRIX.md)
- [Assets and permissions](docs/ASSET_PROVENANCE.md) · [Repository transfer](docs/REPOSITORY_TRANSFER.md)

This private source snapshot omits binary dependencies. A clean clone alone cannot reproduce the full Windows game. Public distribution remains pending rights review.
