# Beat Brawler - V3.1 execution schedule

**Current checkpoint:** Phase 3 work being finalized in Codex; Phase 2/3 verification and synchronization required before Phase 4. **Date:** 2026-12-26.
**Repository:** personal continuation target AlexanderVidev/BeatBrawler (verified private; source snapshot migration via GitHub connector). Historical class repository stays separate.

| Phase | Status | Recommended capability / current tool | Reasoning | Exit gate |
|---|---|---|---|---|
| 1. Recovery / playable baseline | Complete (manual smoke test) | Coding agent / Codex | Medium | Main scene opens, fight starts and baseline recorded. |
| 2. Core gameplay stabilization | Completion evidence pending handoff | Coding agent / Codex | Medium | Both wins, movement/edge/guard/input invariants, 20 rematches, automated Unity tests without state leakage. |
| 3. Rhythm engine & music analysis | Being finalized in Codex; verification pending | Coding agent / Codex | Medium to high for clock diagnosis | Three supported tracks; synthetic timing/hitch tests; observed p95 timing and error counts. |
| 4. Adaptive AI & evaluation | Next, after Phase 2/3 gates | Coding agent / Codex; reasoning assistant for benchmark design | Medium to high for algorithm design | Seeded policy/profile comparisons, legal and fair actions, measured effects. |
| 5A. Asset research & visual direction | Upcoming | Research/creative assistant / ChatGPT | Medium | Verified licenses, cohesive art direction and compatible animation sets. |
| 5B. Animation & arena/UI integration | Upcoming | Coding agent / Codex | Medium | Complete polished fight/replay, readable animations and responsive UI. |
| 6. QA, benchmarks & release candidate | Upcoming | Coding agent / Codex | Medium | Clean Windows build, CI evidence, performance and regression suite. |
| 7A. Release/distribution | Upcoming | Coding agent / Codex | Low to medium | Clean approved public source/build, documented credits and licenses. |
| 7B. Portfolio materials | Upcoming | General-purpose writing/reasoning assistant / ChatGPT | Low to medium | Evidence-based README, demo, resume and LinkedIn project entry. |

## Current batch: synchronization and Phase 2/3 acceptance
- Verified: playable scene, menu, song selection, damage, enemy KO, Keep Song reset once, new history, grounded fighters and basic spacing.
- Remaining: automated Unity gameplay tests, held movement/arena edges and facing from both sides, player victory and track-switch/end, simultaneous input assertions, 20 sequential resets with no late hits/movement or stale state.
- Acceptance: tests execute successfully in normal Unity session; no runtime errors or state leakage; record commands and evidence. Do not treat static checks as full Play Mode tests.
- Recommended next model: code-focused agent, medium reasoning. Escalate temporarily only for a difficult reproducible issue. Batch fixes and tests.

## Handoff
At each checkpoint report the current phase, verified completed work, outstanding gate items, next phase and recommended capability/model/reasoning in chat. Keep exact tests, artifacts and commits in version control. Do not duplicate lengthy plans in each prompt.

## 2026-12-26 handoff and editor migration
- Local development copy has been opened and upgraded to Unity 6000.7.1f1 (6.7 LTS); editor and package settings changed and Assembly-CSharp.dll was rebuilt. The GitHub main snapshot still declares 6000.1.13f1. Do not mix editor migration changes with gameplay changes blindly; synchronize the Phase 3 Codex branch/commit, then verify import, compilation, Play Mode and package/build compatibility on 6.7.1f1 before publishing the migration.
- The owner indicates Phase 3 is being finalized in Codex. Main and local development checkout do not yet contain the Phase 3 handoff or its test evidence. Validate Phase 2/3 gates, record actual results and commit the approved changes. Keep restricted prototype audio/art out of the public-source pipeline.
- Next: Phase 4 (adaptive AI and evaluation), using Codex medium reasoning for implementation and automated tests; ChatGPT medium only if benchmark design or interpretation needs help. Verify legal actions, causal player-history use, seeded policy comparisons and metrics before Phase 5.

## Deferred combat additions (2026-12-26)

- After Phase 3 handoff, reopen the Phase 2 contact/facing regression check: stop continuous enemy pushing, support deliberate side changes and consistent opposing facing.
- In Phase 4's combat design checkpoint, evaluate ordinary guard chip damage, zero-damage perfect block/parry and optional jumping/crossover; decide beat timing, recovery and control semantics before implementation or AI benchmarks.
- Integrate adopted action animations in Phase 5B and verify mechanics in Phase 6. Continue Codex medium for implementation when scheduled.
- No new work is started now; see PROJECT_PLAN.md and BUGS.md (BB-013–016).
