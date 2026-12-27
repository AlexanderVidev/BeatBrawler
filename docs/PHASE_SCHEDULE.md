# Beat Brawler - V3.1 execution schedule

**Current checkpoint:** Phase 1 recovery and Phase 2/3 runtime suites passed on Windows Unity 6.7.1f1. Phase 4 implementation and standalone evidence are ready for Windows verification. **Date:** 2026-12-26.
**Repository:** personal continuation target AlexanderVidev/BeatBrawler (verified private; source snapshot migration via GitHub connector). Historical class repository stays separate.

| Phase | Status | Recommended capability / current tool | Reasoning | Exit gate |
|---|---|---|---|---|
| 1. Recovery / playable baseline | Complete (manual smoke test) | Coding agent / Codex | Medium | Main scene opens, fight starts and baseline recorded. |
| 2. Core gameplay stabilization | Runtime suite passed; BB-013 contact stress open | Coding agent / Codex | Medium | Both wins, movement/edge/guard/input invariants, 20 rematches, automated Unity tests without state leakage. |
| 3. Rhythm engine & music analysis | Runtime timing gate passed | Coding agent / Codex | Medium to high for clock diagnosis | Three supported tracks; synthetic timing/hitch tests; observed p95 timing and error counts. |
| 4. Adaptive AI & evaluation | In progress; Windows verification pending | Coding agent / Codex; reasoning assistant for benchmark design | Medium to high for algorithm design | Seeded policy/profile comparisons, legal and fair actions, measured effects. |
| 5A. Asset research & visual direction | Upcoming | Research/creative assistant / ChatGPT | Medium | Verified licenses, cohesive art direction and compatible animation sets. |
| 5B. Animation & arena/UI integration | Upcoming | Coding agent / Codex | Medium | Complete polished fight/replay, readable animations and responsive UI. |
| 6. QA, benchmarks & release candidate | Upcoming | Coding agent / Codex | Medium | Clean Windows build, CI evidence, performance and regression suite. |
| 7A. Release/distribution | Upcoming | Coding agent / Codex | Low to medium | Clean approved public source/build, documented credits and licenses. |
| 7B. Portfolio materials | Upcoming | General-purpose writing/reasoning assistant / ChatGPT | Low to medium | Evidence-based README, demo, resume and LinkedIn project entry. |

## Current batch: Phase 4 verification

- Verified: Unity 10/10 tests, live Main menu/round/pause/replay, three actual soundtrack runs below 33 ms p95. See TEST_MATRIX.
- Completed in the Cloud checkout: single fixed-tick enemy movement path and reactive contact coverage, bounded causal prediction, four policy variants, three difficulty settings, and seeded comparisons. See [AI benchmark](AI_BENCHMARK.md).
- Gate outstanding: run the new Unity fixtures and the existing 10-test baseline on Windows, then exercise the adaptive enemy at both edges in Main.
- Recommended tool: Codex, medium reasoning; ChatGPT medium for design or evaluation interpretation if needed. Do not proceed to Phase 5 until Phase 4 gate passes.

## Handoff
At each checkpoint report the current phase, verified completed work, outstanding gate items, next phase and recommended capability/model/reasoning in chat. Keep exact tests, artifacts and commits in version control. Do not duplicate lengthy plans in each prompt.

## Historical 2026-12-26 handoff and editor migration (superseded by Windows runtime acceptance)
- Local development copy has been opened and upgraded to Unity 6000.7.1f1 (6.7 LTS); editor and package settings changed and Assembly-CSharp.dll was rebuilt. The GitHub main snapshot still declares 6000.1.13f1. Do not mix editor migration changes with gameplay changes blindly; synchronize the Phase 3 Codex branch/commit, then verify import, compilation, Play Mode and package/build compatibility on 6.7.1f1 before publishing the migration.
- The owner indicates Phase 3 is being finalized in Codex. Main and local development checkout do not yet contain the Phase 3 handoff or its test evidence. Validate Phase 2/3 gates, record actual results and commit the approved changes. Keep restricted prototype audio/art out of the public-source pipeline.
- Next: Phase 4 (adaptive AI and evaluation), using Codex medium reasoning for implementation and automated tests; ChatGPT medium only if benchmark design or interpretation needs help. Verify legal actions, causal player-history use, seeded policy comparisons and metrics before Phase 5.

## Deferred combat additions (2026-12-26)

- After Phase 3 handoff, reopen the Phase 2 contact/facing regression check: stop continuous enemy pushing, support deliberate side changes and consistent opposing facing.
- In Phase 4's combat design checkpoint, evaluate ordinary guard chip damage, zero-damage perfect block/parry and optional jumping/crossover; decide beat timing, recovery and control semantics before implementation or AI benchmarks.
- Integrate adopted action animations in Phase 5B and verify mechanics in Phase 6. Continue Codex medium for implementation when scheduled.
- No new work is started now; see PROJECT_PLAN.md and BUGS.md (BB-013–016).
