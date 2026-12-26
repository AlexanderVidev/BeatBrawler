# Beat Brawler - V3.1 execution schedule

**Current phase:** 2 of 7 (core gameplay stabilization). **Date:** 2026-12-25.
**Repository:** personal continuation target AlexanderVidev/BeatBrawler (verified private; source snapshot migration via GitHub connector). Historical class repository stays separate.

| Phase | Status | Recommended capability / current tool | Reasoning | Exit gate |
|---|---|---|---|---|
| 1. Recovery / playable baseline | Complete (manual smoke test) | Coding agent / Codex | Medium | Main scene opens, fight starts and baseline recorded. |
| 2. Core gameplay stabilization | In progress | Coding agent / Codex | Medium | Both wins, movement/edge/guard/input invariants, 20 rematches, automated Unity tests without state leakage. |
| 3. Rhythm engine & music analysis | Upcoming | Coding agent / Codex | Medium to high for clock diagnosis | Three supported tracks; synthetic timing/hitch tests; observed p95 timing and error counts. |
| 4. Adaptive AI & evaluation | Upcoming | Coding agent / Codex; reasoning assistant for benchmark design | Medium to high for algorithm design | Seeded policy/profile comparisons, legal and fair actions, measured effects. |
| 5A. Asset research & visual direction | Upcoming | Research/creative assistant / ChatGPT | Medium | Verified licenses, cohesive art direction and compatible animation sets. |
| 5B. Animation & arena/UI integration | Upcoming | Coding agent / Codex | Medium | Complete polished fight/replay, readable animations and responsive UI. |
| 6. QA, benchmarks & release candidate | Upcoming | Coding agent / Codex | Medium | Clean Windows build, CI evidence, performance and regression suite. |
| 7A. Release/distribution | Upcoming | Coding agent / Codex | Low to medium | Clean approved public source/build, documented credits and licenses. |
| 7B. Portfolio materials | Upcoming | General-purpose writing/reasoning assistant / ChatGPT | Low to medium | Evidence-based README, demo, resume and LinkedIn project entry. |

## Current batch: Phase 2
- Verified: playable scene, menu, song selection, damage, enemy KO, Keep Song reset once, new history, grounded fighters and basic spacing.
- Remaining: automated Unity gameplay tests, held movement/arena edges and facing from both sides, player victory and track-switch/end, simultaneous input assertions, 20 sequential resets with no late hits/movement or stale state.
- Acceptance: tests execute successfully in normal Unity session; no runtime errors or state leakage; record commands and evidence. Do not treat static checks as full Play Mode tests.
- Recommended next model: code-focused agent, medium reasoning. Escalate temporarily only for a difficult reproducible issue. Batch fixes and tests. No engine migration.

## Handoff
At each checkpoint report the current phase, verified completed work, outstanding gate items, next phase and recommended capability/model/reasoning in chat. Keep exact tests, artifacts and commits in version control. Do not duplicate lengthy plans in each prompt.
