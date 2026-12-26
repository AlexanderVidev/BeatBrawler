# Beat Brawler - V3.1 execution schedule

**Current development phase:** 3 of 7 (rhythm engine and track analysis). Phase 2 Unity verification is pending. **Date:** 2026-12-25.
**Repository:** personal continuation target AlexanderVidev/BeatBrawler (verified private; source snapshot migration via GitHub connector). Historical class repository stays separate.

| Phase | Status | Recommended capability / current tool | Reasoning | Exit gate |
|---|---|---|---|---|
| 1. Recovery / playable baseline | Complete (manual smoke test) | Coding agent / Codex | Medium | Main scene opens, fight starts and baseline recorded. |
| 2. Core gameplay stabilization | Unity verification pending | Coding agent / Codex | Medium | Both wins, movement/edge/guard/input invariants, 20 rematches, automated Unity tests without state leakage. |
| 3. Rhythm engine & music analysis | In progress | Coding agent / Codex | Medium to high for clock diagnosis | Three supported tracks; synthetic timing/hitch tests; observed p95 timing and error counts. |
| 4. Adaptive AI & evaluation | Upcoming | Coding agent / Codex; reasoning assistant for benchmark design | Medium to high for algorithm design | Seeded policy/profile comparisons, legal and fair actions, measured effects. |
| 5A. Asset research & visual direction | Upcoming | Research/creative assistant / ChatGPT | Medium | Verified licenses, cohesive art direction and compatible animation sets. |
| 5B. Animation & arena/UI integration | Upcoming | Coding agent / Codex | Medium | Complete polished fight/replay, readable animations and responsive UI. |
| 6. QA, benchmarks & release candidate | Upcoming | Coding agent / Codex | Medium | Clean Windows build, CI evidence, performance and regression suite. |
| 7A. Release/distribution | Upcoming | Coding agent / Codex | Low to medium | Clean approved public source/build, documented credits and licenses. |
| 7B. Portfolio materials | Upcoming | General-purpose writing/reasoning assistant / ChatGPT | Low to medium | Evidence-based README, demo, resume and LinkedIn project entry. |

## Current batch — Phase 3

- The programmatic Phase 2 regression suite is ready for Unity. The Phase 2 runtime gate still needs execution and the full-scene movement checks.
- Phase 3 includes an isolated DSP scheduler, a documented input window and calibration setting, original tracks with versioned beat maps, a Librosa CLI, and a standalone timing check.
- Remaining gate evidence is the Unity 6000.1.13f1 three-track run, the 60 FPS dispatch and physics-impact measurements, and the keyboard pause and calibration playtest in Main.
- Use a code-focused agent at medium reasoning for verification. Escalate temporarily if observed DSP timing needs diagnosis.

## Handoff
At each checkpoint report the current phase, verified completed work, outstanding gate items, next phase and recommended capability/model/reasoning in chat. Keep exact tests, artifacts and commits in version control. Do not duplicate lengthy plans in each prompt.
