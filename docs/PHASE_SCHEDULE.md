# BeatBrawler execution schedule

The [roadmap](ROADMAP.md) defines the two remaining phases. This schedule replaces the earlier sequencing below.

| Phase | Execution order | Handoff |
|---|---|---|
| 6 · Codex High | Start with a clean-checkout test command. Reuse it in CI. Run the Windows profile, physical playtest and asset review alongside it. Repair failures and validate one candidate revision. | One report and a private Windows candidate. Record each outstanding check. |
| 7 · ChatGPT and Codex | Turn that report into the technical case study, demo, résumé and LinkedIn drafts. Verify claims, licenses, authorship and links together. | Owner-reviewed materials. Public release requires separate permission. |

A failed check returns to its owner within the same phase. Keep original commits and verify the merge. Carry forward existing test evidence with its original revision.

## Schedule archive

## Historical execution order — Phase 5G owner playtest corrections (2026-12-28)

[ROADMAP.md V3.1](ROADMAP.md) was the scope at that checkpoint; the older schedule below is historical. 5A–5F were implemented and combined automated checks yielded 63/63 passes in the final Windows run. Owner's physical test reopened the following gates.

| Package | Status | Focus | Capability |
|---|---|---|---|
| 5G.1 | **Next** | Elevated/infinite jump, shared grounding | Codex high |
| 5G.2 | Pending | Responsive, beat-bound normal combat, anti-spam, fair adaptive AI and retreat counterplay | Codex high |
| 5G.3 | Pending | Working balanced charge/heavy attack | Codex medium/high |
| 5G.4 | Pending | Minimal title, Tutorial route, Map label and full songs only in Play | Codex medium |
| 5G.5 | Pending | Distinct floors and visual role selection | Codex medium |
| 5G.6 | Pending | Continue round across song boundaries, KO/results redesign | Codex medium/high |
| 5G.7 | Pending | Attributable damage, hit/guard/KO presentation | Codex medium |
| 5G.8 | Pending gate | Updated full regression, physical play and owner feedback | Codex medium/high |
| 6 | Gated | QA, performance and release candidate | Codex medium |
| 7A/7B | Planned | Permission-gated distribution and portfolio | Codex / ChatGPT low–medium |

All eight packages must meet the 5G exit criteria before Phase 6.

## Historical scope and execution order — 2026-12-28

The [complete consolidated roadmap V3.0](ROADMAP.md) governs scope, detailed work packages and acceptance; preserve V3.1 execution principles. Phase 5B implemented the baseline and passed the final 7 supplemental Main checks after narrow presentation corrections (30 checked-in before those corrections). Unfinished 5B.4 manual/whole-round acceptance is carried into 5C–5F and Phase 6 rather than falsely closed. The owner expanded the product scope before QA:

| Phase | Status | Work / acceptance focus | Capability |
|---|---|---|---|
| 5C.1 | **Next** | Visually upgraded home menu; preserve all existing functional routes | Codex medium |
| 5C.2–3 | Planned | Full usable screen edges and intentional walk-through crossover, automatic opposing facing, no passive push, consistent hits | Codex medium/high |
| 5C.4 | Planned | Jump/air/land, shared movement and fair action eligibility | Codex medium/high |
| 5D | Planned, high priority | Reproduce range exploit; real combat/guard feel; tactical/causal AI 2.0, measurable adaptation, optional charged-attack prototype | Codex medium/high |
| 5E | Planned | Longer cleared/original music; modest extra arena and two selectable fighters where compatible | Codex medium / ChatGPT creative |
| 5F | Planned | Clean default HUD, training/debug modes, final presentation, interactive tutorial, mix, full real rounds and manual physical-input coverage | Codex medium / ChatGPT review |
| 6 | Planned | Full regressions, benchmark/profile, clean Windows release candidate | Codex medium |
| 7A/7B | Planned | Permission-gated distribution and portfolio | Codex / ChatGPT low–medium |

The previous no-crossing and 4-unit visual-inset rules are explicitly superseded; retain neutral-position stability, fair collision/hit logic and beat/HP gates. No gameplay code is changed by this planning commit.

## Phase 5B guard and visual validation — 2026-12-28

| Work package | Status | Remaining |
|---|---|---|
| 5B.1 Combat refinement and difficulty | Checked-in regressions passed | Human full-round timing/fairness and physical held controls. |
| 5B.2 Character/arena/HUD/audio | Guard pose sequence, accurate distinct impacts, final 7/7 Main and 720p player edge captures verified | Audio mix, remaining 1080p and rival edge/silhouette review; subjective animation quality (guard art uses staged CC0 frames). |
| 5B.3 Menus/guide/match flow | Implemented and validated at 1080p; Main routes and HUD visibility pass at 720p | Final whole-game UX review. |
| 5B.4 Integration acceptance | Next | Full rounds on supported tracks/difficulties, physical input, balance/mix, rematches and complete visual review. |

Use Codex medium for evidence-backed implementation/QA and Windows playtest for subjective acceptance. Phase 6 and release remain pending.

## Phase 5B menu and visual checkpoint — 2026-12-28

| Work package | Status | Remaining acceptance |
|---|---|---|
| 5B.1 Combat refinement & difficulty | Automated regressions passed | Physical held movement/guard and human fight-quality evaluation. |
| 5B.2 Character/arena/HUD/audio polish | Source integrated; 1080p game/menu smoke-tested, original SFX and settings tested | Dedicated guard animation and contact/readability, visible edge silhouettes, 720p, audible mix and full-round quality. |
| 5B.3 Menus, guide & match flow | Implemented; automated route and Main tests plus 1080p interaction smoke checks passed | Final polish, remaining visual matrix, optional interactive practice rather than static guide. |
| 5B.4 Integration acceptance | Next | Full playthrough/replay acceptance, manual controls, performance/visual review; document remaining defects. |

Phase 6 and 7 remain pending.

## Phase 5B Windows checkpoint — 2026-12-28

| Work package | Status | Remaining acceptance |
|---|---|---|
| 5B.1 Combat refinement & difficulty | Automated regression passed 31/31, then 34/34 including audio/settings | Physical controls and live fight fairness. |
| 5B.2 Character/arena/HUD/audio polish | Original combat SFX, timing zones and reduced effects implemented and tested | Audible quality, dedicated guard treatment, sprite framing and HUD at 720p/1080p. |
| 5B.3 Menus, tutorial & match flow | In progress: pause, restart and track change implemented; difficulty available | Coherent title, track selection, control guide, victory/rematch flow and visual interaction checks. |
| 5B.4 Integration acceptance | Upcoming | Complete playthroughs, physical held input, multi-resolution checks and documented outstanding issues. |

Phase 6 (QA, optimization and release candidate) and Phase 7 (release and portfolio) remain upcoming. Use Codex medium for implementation and Unity verification, design review and actual playtest for balance.

## Phase 5B work packages — 2026-12-27

The combat, gameplay, and visual tasks below belong to Phase 5B; Phase 6 starts after the integration gate.

| Work package | Status | Acceptance |
|---|---|---|
| 5B.1 Combat refinement & difficulty | Current — source and offline checks passed; Unity rerun pending | Distinct easy/standard/hard pacing, telegraph and counter, responsive strike/guard/precise block, edge framing, actual playtest fairness. |
| 5B.2 Character/arena/HUD/audio polish | Partially integrated; remaining | Complete readable animations and dedicated guard treatment, coherent stage/HUD, contact effects, original combat sounds, volume and reduced flash; inspect 720p/1080p. |
| 5B.3 Menus, tutorial & match flow | Upcoming (difficulty selection first pass implemented) | Cohesive title/song/difficulty selection, tutorial, pause/settings, victory and replay; no broken menu routes. |
| 5B.4 Integration acceptance | Upcoming | Complete playthroughs and rematches, visual and physical control checks, full song and contact regressions; document outstanding noncritical issues. |

Phase 6 remains full QA/optimization and release-candidate build; Phase 7 remains release and portfolio. Use Codex medium for implementation and Unity verification, ChatGPT for design/playtest review.

## Owner playtest follow-up — 2026-12-27

The owner reports controls generally seem to work, but combat feels like continuous attacks without understandable defense; guard animations do not distinguish success/failure, a hit can deal 2 damage even when blocking, both fighters lack readable attack/action animations, and a small red health-fill segment remains at 0/100 HP. Treat the latter and unclear feedback as owner-reported visual issues, not independently reproduced causes. The owner has not explicitly confirmed sustained physical held input/neutral positioning at both edges; do not upgrade that manual gate on this report alone.

- **BB-015 (combat mechanics review before visual integration):** Existing normal guard uses `blockDamageFactor = 0.2`, so a 10-point incoming hit becomes 2 chip damage. Verify beat window, committed guard duration, reset and real mitigation, and assess a zero-damage well-timed perfect block versus ordinary guard and missed/late defense. Define timing, balance, AI parity, and test expectations before changing mechanics. Present the explicit decision to the owner; do not silently implement a new parry/perfect-block mechanic or change damage. Evaluate whether aggressive AI attack cadence sufficiently allows understandable defensive opportunities; retain the fair one-action-per-beat baseline unless an approved design change is warranted.
- **BB-018–019 (mandatory Phase 5B):** Both fighters must have readable idle/run/attack/guard/hit/KO states and beat-aligned strikes, defensive stance, real successful-block animation/impact and distinctive feedback for actual mitigation (including clearly labeled 2 chip damage if retained), ordinary unguarded/late hit and missed/no-hit outcomes. Teach the guard timing and show why the action succeeded or failed. Only display a perfect-block cue if that mechanic is adopted and actually triggered. No feedback for inputs rejected by the beat system; do not imply an attack was blocked if it was not.
- **BB-021 (mandatory Phase 5B):** Investigate remaining red fill at 0/100 and fix both HUD bars: at 0 HP the *health fill* must be completely empty (including red slivers, caps or minimum-size artifacts); distinguish empty-bar background/frame from health fill. Check 100, 90, 10, 2 and 0 HP, chip/lethal/overkill, both sides, KO, restart, and 720p/1080p. Numeric and graphical HP must agree immediately; decorative damage trail must not leave a misleading remnant at KO.
- **BB-022/023 (Phase 5B/6):** Combat readability, attack cadence and defense teaching must be judged in actual full rounds, not merely a sprite swap; retest both outcomes and rematches, rhythm and accessibility. No new gameplay implementation in this roadmap checkpoint.

**Latest checkpoint (2026-12-27):** Actual Windows Unity 6000.7.1f1 verification of `07f3c48` passed all 18 checked-in and 3 supplemental Main tests (21/21). Both stationary edge checks recorded 0.00000 drift with verified neutral samples; both camera contraction cases passed. All 210 track beats and the 33 ms p95 target passed. Live menu/round and keyboard taps were smoke-tested; sustained physical held-key controls at both edges remain unverified because desktop automation cannot hold keys. Keep that separate manual check open before formally closing Phase 4 and starting Phase 5B. [Final Windows evidence](evidence/PHASE_4_WINDOWS_FINAL_2026-12-27.md).

Historical checkpoints below are retained for traceability and superseded where applicable.

**Current checkpoint:** Automated Windows suite and Main scene diagnostics passed 21/21; held-key live controls remain the only open manual Phase 4 gate.
**Repository:** personal continuation target AlexanderVidev/BeatBrawler (verified private; source snapshot migration via GitHub connector). Historical class repository stays separate.

| Phase | Status | Recommended capability / current tool | Reasoning | Exit gate |
|---|---|---|---|---|
| 1. Recovery / playable baseline | Complete (manual smoke test) | Coding agent / Codex | Medium | Main scene opens, fight starts and baseline recorded. |
| 2. Core gameplay stabilization | Runtime suite passed; BB-013 contact stress open | Coding agent / Codex | Medium | Both wins, movement/edge/guard/input invariants, 20 rematches, automated Unity tests without state leakage. |
| 3. Rhythm engine & music analysis | Runtime timing gate passed | Coding agent / Codex | Medium to high for clock diagnosis | Three supported tracks; synthetic timing/hitch tests; observed p95 timing and error counts. |
| 4. Adaptive AI & evaluation | Windows 21/21 passed; manual held-key check pending | Coding agent / Codex; reasoning assistant for benchmark design | Medium to high for algorithm design | Seeded policy/profile comparisons, legal and fair actions, measured effects. |
| 5A. Asset research & visual direction | Complete — all 4 source archives and licenses verified; design finalized | Research/creative assistant / ChatGPT | Medium | Verified licenses, cohesive art direction and compatible animation sets. |
| 5B. Animation & arena/UI integration | Art and combat integrated; refinement/Unity verification ongoing | Coding agent / Codex | Medium | Complete polished fight/replay, readable animations and responsive UI. |
| 6. QA, benchmarks & release candidate | Upcoming | Coding agent / Codex | Medium | Clean Windows build, CI evidence, performance and regression suite. |
| 7A. Release/distribution | Upcoming | Coding agent / Codex | Low to medium | Clean approved public source/build, documented credits and licenses. |
| 7B. Portfolio materials | Upcoming | General-purpose writing/reasoning assistant / ChatGPT | Low to medium | Evidence-based README, demo, resume and LinkedIn project entry. |

## Phase 4 final verification

- The Windows repair rerun passed all 16 checked-in cases, actual HUD/KO, and the left-edge Main case. The right-edge case exceeded its displacement tolerance.
- The viewport clamp repair has headless reproduction evidence and two new mirrored Play Mode cases. Run all 18 checked-in cases and the three supplemental Main checks in Windows Unity 6000.7.1f1. See [test matrix](TEST_MATRIX.md#phase-4-right-edge-repair-and-windows-handoff).
- Use Codex medium for Phase 5B integration once Phase 4 passes. Review live visuals on the licensed Windows setup before the Phase 5B gate.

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

## Completed batch: Phase 5A visual direction

- Two complete CC0 fighter archive candidates verified at file and pixel level and staged outside Unity Assets. Original Medieval Warrior 1.2 rejected due incomplete archive and scale mismatch; Warrior Pack 3 selected.
- See [Phase 5A art direction](PHASE_5A_ART_DIRECTION.md) for asset hashes, guard gap, concept and acceptance. Dark forest and Rajdhani archives acquired and verified; original UI and effects specified. No game implementation in Phase 5A.
- Phase 5B offline staging is reproducible. See [Phase 5B status](PHASE_5B_STATUS.md) for the Windows evidence request and integration criteria. Codex medium for Unity integration after the gate. Retain deferred mechanics.

## Windows Phase 4 verification — 2026-12-27 (failed gate)

Tested commit `41c9ebc4233baa8786cdfc03848d3b2c3ec68c00` on Windows Unity 6000.7.1f1 in the asset-complete development copy. Before running, verified 104 tracked gameplay/test/scene/settings/package files against GitHub; unchanged checked-in tests. Executed both test assemblies through Unity's TestRunnerApi in the signed-in editor, with a temporary editor-only launcher. **Edit Mode: 1/1 passed; Play Mode: 9/12 passed, 3 failed; total 10/13.** Both reactive approach contact cases (-1, +1) passed; causal observation/track reset failed. Play Mode run duration 115.545 s.

| Failed test | Actual assertion | Location |
|---|---|---|
| HeldMovementRespectsBoundsAndAttackHitsWhenFacingEitherWay | Expected facing +1, was -1 | MatchTests.cs:316 (called at 139) |
| SupportedTrackCompletesAt60Fps (slate-circuit) | Expected 51 beat IDs, got 50 | MatchTests.cs:300 |
| DecisionUsesOnlyCompletedOlderActionsAndClearsOnTrackChange | Expected 0.3333333333 ±0.0001, was 0 | ReactiveContactTests.cs:86 |

Full per-case outcome, failure messages, sanitized stack traces and original export SHA-256 hashes: [Windows test evidence](evidence/PHASE_4_WINDOWS_2026-12-27.json). Raw NUnit XML exports remain local; report is extracted from authentic XML, not fabricated XML. Main scene sustained edge playtest remains unperformed; no visual integration acceptance claim. **Gate remains closed**: diagnose failures, preserve preexisting assertions and fair/timing semantics, rerun full 13-case suite on Windows and verify Main at both arena edges before starting runtime art integration. Investigate whether Slate Circuit is a timing hitch/environment flake or reproducible regression; do not simply relax the expected count. Codex medium reasoning for fixes, ChatGPT for Windows verification.

## Owner playtest follow-up (2026-12-27)

- **Immediate Phase 4 repair — Codex medium:** add BB-017 (suspected enemy KO at 10 HP / HUD mismatch) to the three failed Windows regressions. Reproduce and establish authoritative HP versus displayed values; test nonlethal/lethal, chip damage, both outcomes and restart. Gate: all prior tests and new focused regressions pass in Windows plus Main edge verification.
- **Phase 5B — Codex medium, ChatGPT live visual review:** BB-018 (both attack animations with beat-aligned slash), BB-019 (guard pose plus real block/defense/hit feedback), BB-020 (floating fighter / ground alignment). Reference the selected art; no duplicate hit or false parry. These are mandatory visual acceptance criteria after the Phase 4 gate, not new combat mechanics.
- **Phase 6:** rerun health, movement/facing, contact, timing, visual state and 20 rematch tests, assess live responsiveness and screen sizes. BB-014–016 stay deferred unless separately approved.
- See [BUGS.md](BUGS.md) for the detailed issue contracts. This update is roadmap-only.

## Windows repair rerun — 2026-12-27

Tested gameplay repair `eb3a1cc6d4e8bd71b6abd077ea32da26b3e51acf` on Unity 6000.7.1f1. Verified 104 tracked gameplay, test, scene, package and settings files before import. Existing checked-in suite **16/16 passed** (Edit Mode 1/1; Play Mode 15/15, 117.144 s). All three previously failing regressions and the three new health/timeout cases passed. The timing threshold remains p95 <=33 ms; all three tracks passed on the first trial.

| Track | Beats | p95 | Missing / skipped / duplicate |
|---|---:|---:|---|
| Slate Circuit | 51 | 20.39 ms | 0 / 0 / 0 |
| Copper Current | 72 | 20.53 ms | 0 / 0 / 0 |
| Static Relay | 87 | 20.24 ms | 0 / 0 / 0 |

Supplemental temporary Main-scene assembly, using actual scene assets, programmatic placement and production methods (not a manual keyboard playtest): 2/3 passed. Actual health HUD showed enemy alive at 10 HP, KO at zero, correct full-health restart and both winners. Left-edge adaptive approach passed over nine seconds, min gap 1.4 units, max player drift 0. Right-edge case failed stationary-player displacement: 0.089758873 units vs tolerance 0.035, at 0.678 s test duration. This does not establish the cause or prove repeated enemy pushing. The original fixture is retained; a focused rerun adds logs of player/rigidbody, enemy, beat, camera bounds and input before failure without loosening assertions. Phase 4 checked-in regressions pass; **Main-scene acceptance gate still open** pending diagnostic follow-up. No art integration or code changes in this evidence commit. Report: [Windows repair test evidence](evidence/PHASE_4_WINDOWS_REPAIR_2026-12-27.json) (extracted case summary, sanitized stacks and original XML SHA-256). Raw XML retained locally.

## Portfolio polish delivery sequence — owner request (2026-12-27)

1. **Phase 4 final gate — Codex medium + ChatGPT Windows verification:** investigate the supplemental right-edge 0.08976-unit displacement, confirm actual player input/camera clamping/physics/AI causes, fix only confirmed defects; preserve all 16 passing assertions, retry the same Main-scene left/right and health checks. Diagnostic source is retained as [test](evidence/Phase4MainSceneChecks-diagnostic.cs.txt). No claim of a completed Phase 4 runtime gate until resolved.
2. **Phase 5B — Codex medium:** implement the entire approved Echo Grove visual direction in coherent batches. Required: both fighters' attacks and movement/guard/hit/KO animation, grounding, visual strike and defense feedback (BB-018–020), upgraded mirrored health HUD and beat/count-in indicator (BB-021), arena, menus/pause/tutorial/results/replay and cohesive legible presentation (BB-022). Review each batch in Windows before moving on. No new combat mechanics.
3. **Phase 6 — Codex medium for QA/build; ChatGPT for playtest/visual review:** explicit whole-game polish pass, collect before/after screenshots, playtest complete rounds, tune readability/feedback/accessibility, resolve release-blocking bugs, verify 720p/1080p, full regression/timing/contact suite and clean Windows build; optional BB-023 refinements only when measured and safe. Do not publish until gate passes. Non-critical stretch features stay in post-V1 backlog.
4. **Phase 7:** release and portfolio assets only from the verified polished build. The user considers current visuals unfinished; don't present prototype visuals as final.
