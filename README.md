# Beat Brawler

A Unity/C# rhythm-based fighting game with beat-synchronized actions and an adaptive opponent that uses music characteristics and recent player decisions.

Originally developed as a CMPM 146 team project. This is Aleksandar Videv's independent continuation, not a claim of sole authorship of the original project. Historical contributor credit and release permissions are tracked in the project records.

## Development status
Phase 1 recovery and Phase 2/3 runtime verification passed on Windows Unity 6.7 LTS (10/10 Unity tests). Phase 4 adaptive AI and seeded benchmarks are implemented. Phase 5A art direction is complete, and Phase 5B art is staged outside Unity. Windows Phase 4 runtime evidence is the remaining prerequisite for visual integration.

- Unity: follow `ProjectSettings/ProjectVersion.txt` for the checked-out revision. The verified version is 6000.7.1f1 (Unity 6.7 LTS), using URP 17.7.0.
- Local setup and controls: [Quick start](docs/QUICK_START.md)
- Roadmap: [Project plan](docs/PROJECT_PLAN.md) and [V3.1 phase schedule](docs/PHASE_SCHEDULE.md)
- Verification: [Test matrix](docs/TEST_MATRIX.md) and [Phase 5B status](docs/PHASE_5B_STATUS.md)
- Asset and release permissions: [Provenance](docs/ASSET_PROVENANCE.md)

Legacy prototype assets and songs are not cleared for public redistribution. Phase 3 includes three original tracks. A clean release will use verified redistributable content.

**Private source snapshot:** Existing uncleared audio and third-party binary art are intentionally not committed to this repository. The full local development workspace remains playable; follow [repository transfer notes](docs/REPOSITORY_TRANSFER.md) before attempting a clean-clone playtest.
