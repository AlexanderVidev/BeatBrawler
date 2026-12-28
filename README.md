# Beat Brawler

A Unity/C# rhythm-based fighting game with beat-synchronized actions and an adaptive opponent that uses music characteristics and recent player decisions.

Originally developed as a CMPM 146 team project. This is Aleksandar Videv's independent continuation, not a claim of sole authorship of the original project. Historical contributor credit and release permissions are tracked in the project records.

## Development status
Phases 1–5B established the working Windows Unity 6.7 LTS baseline, beat engine, adaptive AI, Echo Grove visual integration, normal/precise guard, menus, HUD and combat effects. Latest guard checkpoint passed 30 checked-in Unity cases before presentation-only corrections, then 7/7 supplemental Main cases after corrections. The expanded product roadmap is active: next home-menu polish, full arena traversal and crossover, jumping, combat and AI improvements, longer music, modest map/fighter selection, final presentation and full QA. The current playable baseline is not a release candidate.

- Unity: follow `ProjectSettings/ProjectVersion.txt` for the checked-out revision. The verified version is 6000.7.1f1 (Unity 6.7 LTS), using URP 17.7.0.
- Local setup and controls: [Quick start](docs/QUICK_START.md)
- Roadmap: [Complete current roadmap V3.0](docs/ROADMAP.md) · [Phase schedule](docs/PHASE_SCHEDULE.md) · [Historical project plan](docs/PROJECT_PLAN.md)
- Verification: [Test matrix](docs/TEST_MATRIX.md) and [Phase 5B status](docs/PHASE_5B_STATUS.md)
- Asset and release permissions: [Provenance](docs/ASSET_PROVENANCE.md)

Legacy prototype assets and songs are not cleared for public redistribution. Phase 3 includes three original tracks. A clean release will use verified redistributable content.

**Private source snapshot:** Existing uncleared audio and third-party binary art are intentionally not committed to this repository. The full local development workspace remains playable; follow [repository transfer notes](docs/REPOSITORY_TRANSFER.md) before attempting a clean-clone playtest.
