# Issue backlog — baseline static findings

## Windows PlayMode failures at 441a4eba

Main logged two missing TMP material exceptions and three missing legacy parallax sprites. Import essentials, guard outline material use and remove the prototype background once the new arena is ready. Match fixtures logged missing-listener warnings and the first attack fixture missed the beat-zero input window. Add a fixture listener and allow one restart only on a measured pre-input hitch. Three missing OGG references failed the playback suite. Use silent clocks solely for the expressly omitted practice maps and keep original recording verification separate. The [3b66a4d run](evidence/WINDOWS_3b66a4d.md) passed all 71 PlayMode cases, including the repaired fixtures.

## Phase 6 Windows staging

The three Phase 3 practice recordings in a source checkout are Git LFS pointers. Staging excludes the placeholders from a disposable export. The tutorial has a full-track fallback. The Main scene test passed. Verify the physical tutorial before closing this issue.

## Phase 6 portable repairs

AICheck referenced removed collision clamping. CombatCadenceCheck lacked Unity key labels. Both compile again and run in the portable suite. Invalid volume and binding persistence have regression tests awaiting Unity. See [verification](evidence/PHASE_6_PORTABLE.md).

## Latest owner playtest — Phase 5G (2026-12-28)

Reviewed build: `aa5b3de`. See [Phase 5G roadmap](ROADMAP.md#phase-5g--owner-playtest-corrections-current-execution-plan). All owner-reported items remain subject to the combined acceptance gate. BB-016 has an implemented and Windows-verified automated repair; the original physical trigger remains unconfirmed. BB-026/027 have targeted Windows and proxy verification, but full playtest acceptance remains open.

| Issue | Priority / work package | Current finding | Acceptance summary |
|---|---|---|---|
| BB-016 repair verified; physical acceptance pending | P0 / 5G.1 | Space jump can leave the player fighting higher in the air, repeated takeoffs may accumulate height. Old code sampled current transform Y as floor and mixed Rigidbody/Transform writes. Reproduced lost moving jumps and controlled stale-floor rebasing; now uses immutable spawn Y and synchronized position writes. See TEST_MATRIX.md. | Ground reference and RB/transform agree; bounded jump returns to original floor repeatedly, both fighters, maps, edge/crossover, pause, KO and rematch. |
| BB-026 targeted repair verified; owner acceptance pending | P0 / 5G.2 | Long enemy windup allows repeated step-back dodge and counter; opponent attack feel slower than player's. Owner could avoid almost all attacks this way. 5G.2 changes normal warnings from a full beat to up to 180 ms scheduled lead and tracks visible movement; both targeted retreat bots lost. | Measure real timing/range and make normal offense responsive and visibly counterable; no guaranteed retreat exploit, no unavoidable hits. |
| BB-027 targeted repair verified; owner acceptance pending | P0 / 5G.2 | Owner reports button mashing beats all difficulties and songs. Previously confirmed Standard pursuit loss in Main. 5G.2 reversed both probes (player 0 HP, rival 80 HP); timing-aware profile reached 100/68 HP in 36 s. | Verify input timing/bindings and legal committed strikes; causal adaptive anti-spam/spacing/defense, seeded and real-match evidence across tiers. |
| BB-028 implemented, targeted verification passed; owner acceptance pending | P1 / 5G.3 | Expected heavy attack was absent. Implemented H hold/release with 16/22 damage, two-beat recovery, cancellation, timed defense, adaptive rival and tutorial; see TEST_MATRIX.md. | Implement and playtest balanced heavy attack with clear control, telegraph, charge/release, guard, recovery, AI and tutorial; explicit agreement needed if deferred. |
| BB-024/023 reopened | P1 / 5G.4 | Implemented and Windows targeted-tested in 5G.4; physical/720p acceptance pending. | Simple title/Play/How to Play, Back/Tutorial only in guide, no direct song selection from tutorial, return to title/guide. |
| BB-031 | P1 / 5G.4 | Implemented and Windows targeted-tested in 5G.4; physical/720p acceptance pending. | Label Map; display only full tracks; keep short tracks for internal tutorial/tests; correct keyboard/mouse routes. |
| BB-030 implemented; targeted runtime passed | P1 / 5G.5 | Visual fighter cards and chooser implemented; owner likes previews; targeted runtime passed; physical acceptance not yet closed. | Dedicated visual choice with large fighter previews and a clear selected role, rival default, confirm/back. |
| BB-032 implemented; targeted runtime passed | P1 / 5G.5 | Distinct floor art and previews implemented in isolated local source; targeted runtime passed; physical acceptance pending. | Distinct map-specific floor and matching preview, no physics regression. |
| BB-033 implemented; targeted verification passed | P0 / 5G.6 | Normal match loops and KO-only result implemented. 56 targeted cases passed; double-zero result is draw, 5G.7 resolves reciprocal lethal contacts in the same physics step; both creation orders passed. | Normal round continues across music loops without reset; only KO or explicit player exit/restart, complete redesigned result flow. |
| BB-034 implemented; targeted verification passed | P1 / 5G.7 | Confirmed contact delta markers at recipient, distinct YOU/RIVAL and HIT/BLOCK/PERFECT; 1080p captures and targeted tests passed; physical/720p review pending. | Actual HP delta on damaged fighter, once per confirmed impact, both roles, crossover and edges; 10/2/0 distinct feedback; empty zero bar. |

| BB-035 implemented; auditory acceptance pending | P0 / 5G.6 | Authored sample-count loop regions and pre-beat seam blend implemented; actual PCM seam and shortened region repeats passed; full-length listening not yet done. | Audibly seamless, phrase-aligned loops for all full tracks; measured beat continuity, no duplicated/skipped beats, HP/state preserved. |
| BB-036 implemented; targeted verification passed | P1 / 5G.6 | HUD/result duration, pause exclusion and KO freeze/rematch reset targeted-tested. | Elapsed MM:SS, pauses excluded, persists across loops, frozen at KO, reset on rematch, never a time limit. |
| BB-037 prototype implemented; owner A/B pending | P1 / 5G.7a | Measured 1,569 vs 930 accepted taps in 1,620 synthetic attempts; J/H remains default, opt-in test mode applies after restart. | Compare current J/H to single J tap/hold/release; measure input timing, clarity and accidental charges; owner decision before changing defaults. |
| BB-038 implemented; targeted verification passed | P1 / 5G.7b | Owner likes current map/fighter previews but wants all menus and buttons visually upgraded, including Escape and results. | Consistent original UI style; preserve simplicity, preview cards, input/return routes, legibility and accessibility. |
| BB-039 implemented; novice acceptance pending | P1 / 5G.7b | Key instructions/tutorial are helpful but the underlying rhythm rule is hard to understand. | Explain beat windows, guards, timing/recovery and cue meaning before controls/Tutorial; verify beginner comprehension. |

Do not mark an issue closed based on prior fixture results. Retest within the actual Main scene and deliver a playable checkpoint after combined acceptance.

## Phase 5 Windows findings — 2026-12-28

- BB-027 remains open. Standard lost both Main pursuit probes with the player at 70 HP after 16 taps. One input per beat was enough while walking to maintain either a 1.15 or 2.35 target gap. Keep these cases in regression testing and separate outcome metrics from test execution.
- BB-026 has passing Main evidence for 24 player contact cases including overlap and outside reach. This does not rule out misses during movement.
- Corrected the fighter selector. Both previews covered part of the label at 720p. Rechecked both role assignments at 720p and 1080p. At both sizes the rival HP fill fell to zero pixels during KO.
- Keep listening and performance checks open. One Prism Drive dispatch reached 165.66 ms on the first run, 30.83 ms maximum on repeat. No missing beats. Full results and pending human acceptance are in TEST_MATRIX.md.

## Phase 5F implementation — 2026-12-28

BB-021/022/023 source changes await rendered and interactive acceptance. In particular, verify no residual HP color at zero, no duplicated legacy bars, readable action signals without coaching, real lesson progress across loops and return to normal AI. Guard and jump poses still use the staged sheets. Keep BB-024, BB-025, BB-014, BB-016 (5C), BB-026/027 (5D) and BB-029/030 (5E) open for the same review.

## Phase 5E implementation — 2026-12-28

BB-029 and BB-030 have source changes awaiting combined verification. Check six songs, perceptual timing through the last passage, swapped guards/strike contact and ground alignment, visibility against Sunset Relay and all rematches. BB-026 and BB-027 remain open.

## Phase 5D status — 2026-12-28

- BB-026 open. Confirmed a geometric blind spot under 0.30 units in Main and unnecessary in-range retreat in a policy probe. Updated both sides' inner reach and adaptive movement. The exact owner's sequence, corresponding slash art and real contacts need the combined Unity pass.
- BB-027 open. Adaptive policy now limits attack runs and uses completed guard and miss outcomes. Against every-beat strikes the simplified Standard model lost 30/30 trials. Preserve this adversarial case when balancing. Verify precision, movement, actual guards and recovery on Windows.
- BB-028 deferred after an offline prototype. No charge control or extra damage in the game.

## Phase 5C implementation update — 2026-12-28

BB-024, BB-025, BB-014 and BB-016 have source changes and regression coverage pending Unity verification. Earlier descriptions below describe the pre-change build. BB-026 and BB-027 remain open. Verify wall retreat, jump frequency and actual guard outcomes during 5D.

## New owner-playtest scope and issue register — 2026-12-28

The owner likes the visual progress but considers the game unfinished. Current governing plan: [ROADMAP.md V3.0](ROADMAP.md). The following issues and adopted feature requirements replace conflicting historical acceptance criteria where noted. Only code inspection/metadata and owner reports are recorded here; no fixes are claimed.

| ID | Priority / phase | Finding or requirement | Acceptance |
|---|---|---|---|
| BB-024 | P1 / 5C.1 | Home menu features work but appearance needs a substantial upgrade | Preserve routes and content, art-directed hierarchy, controls, hover/transitions, 720p/1080p. |
| BB-025 | P0 / 5C.2, supersedes inset part of BB-020 | Both characters stop far from visible screen edges; code confirms shared conservative 4-unit visual-art inset (capped on narrow viewports). | Measured playable bounds near visible edges, body on screen, no slash-driven invisible wall, neutral drift and camera/rematch regression. |
| BB-014 reopened | P0 / 5C.3 | Owner explicitly wants intentional body pass-through; prior no-crossing clamp is confirmed in both controllers. | Both directions, both edge cases, opponent-facing and accurate mirrored hit/guard geometry; no passive push, stuck overlap, phantom or double damage. Prior no-crossing test expectation intentionally replaced, not silently loosened. |
| BB-016 adopted | P1 / 5C.4 | Jumping now planned, not merely deferred | Ground/air/land, horizontal air control, aerial crossing, bounds, no infinite jumping, correct combat and lifecycle. |
| BB-026 | P0 / 5D.1 | Owner reports an opponent safe-distance/edge-of-attack exploit, attack repetition and unreliable blocks; not independently reproduced. | Measure actual attack volumes, ranges, distance, action/guard and recovery; reproduce and remove uncounterable exploit, distinguish intended spacing from unreachable attack behavior; verify hit/whiff mitigation. |
| BB-027 | P1 / 5D | AI should feel and demonstrably be smarter than attack spam | Fair causal adaptive tactic/prediction evaluation, baseline comparisons, guard and attack rates/outcomes, successful counterplay, difficulty, anti-stall and human full rounds. |
| BB-028 | P2 / 5D.4 | Consider holding J for charged attack | Prototype bounded charge/release on legal beat, cost/telegraph/AI parity; ship only if supported by playtest and regressions. |
| BB-029 | P1 / 5E.1 | Short tracks; each of current three metadata durations is 36.0 seconds | Target three longer original/cleared 2–3-minute tracks, retain short tests; full clock/track lifecycle verification. |
| BB-030 | P2 / 5E.2–3 | New map choice and character choice requested if feasible | Target 2 maps including Echo Grove, 2 selectable existing fighters; shared mechanics, role swapping, compatibility/cleared assets and verified combos. |
| BB-021/022/023 reopened | P1 / 5F | Improve health bars, clean default fight overlay, richer visuals and actual tutorial | Authoritative HP with no zero fill; no routine debug-text clutter in ordinary fight, optional detailed cues in practice/debug, accessible rhythm/impact cues, stronger visual/audio polish and interactive training. |

The exact charged-attack values, jump physics, music length/selection, and content/style choices remain proposed until design/verification. Preserve shared beat system and normal/perfect guard baseline until deliberate tested tuning.

## Phase 5B guard and 720p visual checkpoint — 2026-12-28

BB-019: no longer use idle frame zero as the guard. Actual committed guard has entry/hold/release and distinct ordinary and perfect impact pose/FX. Ordinary block is cyan and labels chip damage; perfect block is gold and explicitly indicates zero damage; unguarded hit is red. Captures exposed a residual shield on the unguarded impact, corrected by gating the shield on actual guard/confirmed guarded reaction and clearing blend on unguarded damage. A new actual accepted strike has precedence over an old guard reaction. Existing guard durations, 75 ms precision window and damage values remain unchanged. BB-018/020: both player slash captures at the playable left/right limits in 1280×720 showed whole silhouettes and grounded feet; both actual neutral approaches passed zero drift. Remaining subjective visual quality, rival/1080p edges, physical controls, mix and full rounds are open. Standalone guard artwork is not available in the cleared sheets; reuse rather than introducing incompatible/uncleared art.

## Phase 5B menu/overlay checkpoint — 2026-12-28

BB-018/019/021/022/023: themed title, controls guide, track/difficulty selection and result/rematch flow implemented. Live 1080p test showed a combat warning overlapping the pause panel and old health bars showing through title/song panels. The correction gates combat overlay rendering by pause/menu state and hides HUD CanvasGroups only in menus, leaving numerical HP and zero-fill behavior unchanged. New Main assertions cover the gating and alpha restoration. Remaining visual/subjective guard and combat quality, physical input, actual audio mix and both-edge multi-resolution acceptance stay open.

## Phase 5B Windows presentation checkpoint — 2026-12-28

BB-015/018/019/020/021/022/023: Windows regression passed 31/31 on combat refinement and 34/34 after additional original combat SFX, timing zone, music/effects controls, reduced flash and pause/track-change implementation. The prior 75 ms perfect block, 2 chip damage, HUD-zero and edge tolerances remain unchanged. Tests cover actual guard outcomes, waveform boundaries, mute without stopping the beat clock, pause/track transition, both health displays and the three difficulty levels. Do not close visual acceptance: dedicated guard pose, full-round feel, actual audio quality, physical held input and multi-resolution framing remain open.

## Phase 5B combat refinement checkpoint — 2026-12-27

BB-015/019/020/022/023: implemented difficulty-specific attack preparation probability, actual reserved recovery, difficulty-select controls in the song menu, precise-guard cadence, queued action feedback and animated anticipation/guard bracing. The previous policy could sample ignored actions in reserved beats; the revised behavior sends actionAvailable=false for reserved beats. Tests cover reserved beats, reset, difficulty ordering and queued cue state.

BB-020 visual clipping: the previous QHD edge screenshot showed the replacement hero partly cropped. Added a shared conservative 4-world-unit sprite inset (capped for narrow views) using art presence rather than collider size; targeted 16:9 only for full silhouette clearance. The hero archive's largest measured opacity extent including an 8-degree tilt is about 3.66 units before recoil/lean. Do not claim resolved until both edges are visually inspected, and review the reduced play area. No collider dimensions or player neutral-clamp tolerance changed.

Live scene and menu acceptance remain open due to desktop/editor and batch licensing availability. The reserved-beat simulation, sources and tests compile; no runtime acceptance claim.

## Echo Grove and perfect guard — 2026-12-27

BB-015/018/019/021/022/023 update. AI policy samples remain unchanged but execution now reserves the swing and recovery beats. Enemy precision attempts are limited to every fourth beat, in reach and only on a guard decision. The player and enemy use the same 75 ms DSP window. A skipped strike expires. Guard uses a braced pose and shield overlay since neither replacement pack has a guard sheet. Open visual issue: outer limbs clip near the extreme camera edges in the QHD Game view. Keep camera and neutral movement regression coverage when addressing framing. Existing benchmark results describe the policy, not the new execution cadence.

## Combat feedback checkpoint — 2026-12-27

BB-015/018/019/021 remain open for visual acceptance. Observed red fill at 0/100 in the old Main victory screen. The HUD now disables the fill at zero and restores it on heal. Players can hold K across beat windows. Strike, guard, recoil, KO, miss and chip cues use combat events. The sprite offset leaves colliders untouched. Check feet in motion, cue overlap and the damage popup on both sides. No perfect guard or damage change.

## Owner playtest follow-up — 2026-12-27

The owner reports controls generally seem to work, but combat feels like continuous attacks without understandable defense; guard animations do not distinguish success/failure, a hit can deal 2 damage even when blocking, both fighters lack readable attack/action animations, and a small red health-fill segment remains at 0/100 HP. Treat the latter and unclear feedback as owner-reported visual issues, not independently reproduced causes. The owner has not explicitly confirmed sustained physical held input/neutral positioning at both edges; do not upgrade that manual gate on this report alone.

- **BB-015 (combat mechanics review before visual integration):** Existing normal guard uses `blockDamageFactor = 0.2`, so a 10-point incoming hit becomes 2 chip damage. Verify beat window, committed guard duration, reset and real mitigation, and assess a zero-damage well-timed perfect block versus ordinary guard and missed/late defense. Define timing, balance, AI parity, and test expectations before changing mechanics. Present the explicit decision to the owner; do not silently implement a new parry/perfect-block mechanic or change damage. Evaluate whether aggressive AI attack cadence sufficiently allows understandable defensive opportunities; retain the fair one-action-per-beat baseline unless an approved design change is warranted.
- **BB-018–019 (mandatory Phase 5B):** Both fighters must have readable idle/run/attack/guard/hit/KO states and beat-aligned strikes, defensive stance, real successful-block animation/impact and distinctive feedback for actual mitigation (including clearly labeled 2 chip damage if retained), ordinary unguarded/late hit and missed/no-hit outcomes. Teach the guard timing and show why the action succeeded or failed. Only display a perfect-block cue if that mechanic is adopted and actually triggered. No feedback for inputs rejected by the beat system; do not imply an attack was blocked if it was not.
- **BB-021 (mandatory Phase 5B):** Investigate remaining red fill at 0/100 and fix both HUD bars: at 0 HP the *health fill* must be completely empty (including red slivers, caps or minimum-size artifacts); distinguish empty-bar background/frame from health fill. Check 100, 90, 10, 2 and 0 HP, chip/lethal/overkill, both sides, KO, restart, and 720p/1080p. Numeric and graphical HP must agree immediately; decorative damage trail must not leave a misleading remnant at KO.
- **BB-022/023 (Phase 5B/6):** Combat readability, attack cadence and defense teaching must be judged in actual full rounds, not merely a sprite swap; retest both outcomes and rematches, rhythm and accessibility. No new gameplay implementation in this roadmap checkpoint.

Initial findings below were **static**; see the repair checkpoint evidence after the table. P0 = blocks core reliable fight or rhythm; P1 = important correctness/quality; P2 = cleanup. Record reproduction, test and fix commit in this file when available.

| ID | Priority | Evidence / symptom to reproduce | Acceptance |
|---|---|---|---|
| BB-001 | P0 | `BehaviorController.Start` caches `AudioSync.CurrentSongData` before song selection; no refresh. | Selecting different songs and replaying updates energy/section context and resets beat index/cache. |
| BB-002 | P0 | `AudioSync.BeatCoroutine` uses scaled frame waits and invokes listeners before updating interval/timestamp. | DSP-relative times and beat IDs correct; no missing/duplicate beats in controlled test; defined hitch policy. |
| BB-003 | P0 | `Fighter.ResetFighter` resets health/position/canAct only; buffer, coroutines, history, block, AI counters persist. | Repeated reset, KO and track switch clear round state; no late hit/movement/actions. |
| BB-004 | P0 | `GameManager.ReportKO` stops AudioSource but not beat coroutine; player OnBeat lacks canAct guard. | KO/song end stops beat decisions and gameplay, no stale input on restart. |
| BB-005 | P1 | `PlayerController.OnBeat` can attack and block when both buffers set; timing and actionAvailable flags are unused for gating. | Deterministic mutually exclusive input resolution, one committed action per beat. |
| BB-006 | P1 | AI `ApplyMovement`: approach step multiplies speed again, boundary reverses movement, sprite bounds influence movement; slide can continue through reset. | No overlap/overshoot or reversal surprise, both fighters remain inside arena and stop at round end. |
| BB-007 | P1 | Scene BehaviorController history count = 3, repetition threshold = 5; condition unreachable. | History and repetition semantics tested, patterns affect policy. |
| BB-008 | P1 | `Fighter` flips sprite only; attacks origins independently offset; Animator attack/block clips not triggered by scripts. | Facing/offset works on both sides; actions drive readable animations and hit direction. |
| BB-009 | P1 | AI class `ReactiveEnemyController` lives in `AI/EnemyController.cs`; `BeatIndicatorUI` in BeatIndicator.cs. Scene GUID wiring exists but Unity import/attach compatibility needs runtime verification. | No missing script or animation references in baseline scene. |
| BB-010 | P2 | Empty AudioTimeline/PlayerInputLogger/analyzer tool, unused TMP samples, no custom automated tests/CI. | Remove only after reference check, implement test suite and document clean build. |

Blocker: direct git network DNS and MSYS process error. Private GitHub connector reads remain available, but a push/remote PR has not been attempted.


## Repair checkpoint and evidence

| ID | Status |
|---|---|
| BB-001 | Implemented current-song context and reset; song-change/energy metrics pending. |
| BB-002 | Implemented DSP-relative scheduler and latest-due-beat hitch policy; timing metrics pending. |
| BB-003 | Smoke-tested KO/replay: both HP and positions reset, new history starts empty. Full 20-cycle test pending. |
| BB-004 | Observed KO and victory panel; cleanup implemented; natural song-end and no-late-action assertions pending. |
| BB-005 | Observed attack/block input records, one-slot arbitration implemented; automated simultaneous-input assertions pending. |
| BB-006 | Observed crossing/overlap before correction; shared spacing, capped approach, clamped boundaries implemented; after correction fight damages both without crossing at observed moments. Held movement/edge stress pending. |
| BB-007 | Lookback reaches repetition threshold (5); policy impact not benchmarked. |
| BB-008 | Origins mirrored; fight damage works in default positions; both-facing and new animations pending. |
| BB-009 | Editor loaded scene and entered Play Mode, no runtime missing-script errors observed; cleanup pending. |
| BB-011 | Resolved empty Untitled scene by opening Main; documented quick start. |
| BB-012 | Fixed floating fighters, overlapping initial panels, and song-list component attached to replay prompt. Final scene Start, song menu, fight visually verified. |

## Deferred combat backlog — owner playtest feedback (2026-12-26)

| ID | Priority | Reported / proposed | Acceptance |
|---|---|---|---|
| BB-013 | P1 | Owner reports enemy approach continuously pushes player toward arena edge (extends BB-006). | Normal contact/approach does not push the opponent indefinitely; intentional knockback is explicit; movement escape and boundaries tested. |
| BB-014 | P1 | Deliberate side switching and consistent facing requested (extends BB-008). | Both directions work; facing, movement, hitbox and guard direction agree; no unintended overlap or edge traps. |
| BB-015 | P1 | Verify existing blocking; evaluate normal guard chip damage and timed perfect guard/parry. | Normal guard reduces damage; if adopted, correctly timed perfect guard takes zero damage; invalid/late guard handled; timing and spam cases tested. |
| BB-016 | P2 | Optional jumping and aerial crossover. | Design decision recorded; if adopted, grounded/airborne transitions, landing, crossover/facing, boundaries and beat/action rules tested. |

Status: deferred; no gameplay implementation in this update. BB-013/014 are owner-reported behavior/design follow-ups, not independently reproduced in this update. BB-015/016 are proposed mechanics.

## Windows runtime follow-up (2026-12-26)
Unity 10/10 tests passed, including both-facing attacks, held movement/bounds, arbitration, twenty rematches, track changes, end-of-track and playback timing. BB-001–005 runtime coverage passed; BB-006/008 fixture coverage passed but contact/crossover and animation coverage remain. BB-007 policy impact remains Phase 4. BB-013 not reproduced in a limited live reactive match, but no dedicated contact/edge stress case yet; keep open. BB-014–016 remain planned. Do not claim full AI or final build acceptance.

## Phase 4 contact and policy checkpoint

- **BB-013**: Code review found two enemy movement paths on attack beats, with the nudge and slide both able to write a physics target. The change removes the nudge and clamps fixed-tick movement against current body geometry. Deterministic bounds checks passed. The two-sided stress fixture uses real kinematic bodies; execution awaits Windows Unity 6.7. The original sustained-pushing report has not been reproduced in a live session here.
- **BB-007**: Causal bigram prediction and frequency fallback are covered by the seeded benchmark. The prediction sample buffer is separate from the display history and records idle. Runtime integration verification is pending.
- **BB-014–016**: Reviewed and deferred deliberate crossover, perfect guard/parry, and aerial movement. The benchmark keeps normal guard and contact rules.

## Owner playtest follow-up — 2026-12-27

All items below are open; observations are owner-reported, not independently reproduced in this checkpoint. No gameplay or Unity asset edits in this backlog update.

| ID | Priority | Phase | Symptom / requirement | Acceptance |
|---|---|---|---|---|
| BB-017 | P0 | Phase 4 repair gate | Enemy appears to die while the health display still reads 10 HP. Reproduce and determine whether KO is early, the HUD is stale, or another cause. | For both fighters, authoritative HP and numeric/bar display agree after every damage event; a fighter at positive HP remains alive and acts legally; the exact lethal hit clamps HP to 0, updates the HUD before/on the KO presentation, fires KO once, stops actions and resets correctly. Test exact 10→0, nonlethal 20→10, overkill, guard chip, replay and both winners. |
| BB-018 | P1 | Phase 5B | Both fighters lack working visible attack animations (extends BB-008). | Every committed attack produces a readable slash/attack clip and appropriately timed visual swing on both facings; distinguish active/recovery frames, hit vs miss, hit-stun and KO. The authoritative beat and physics determine damage; animation/VFX cannot cause extra hits or bypass the one-action-per-beat rule. Guard and movement animation transitions recover correctly. |
| BB-019 | P1 | Phase 5B | Guard/defend/block needs understandable visual and text feedback. | Show a distinct held guard/brace pose on committed defense, plus a short matched "BLOCKED" or "GUARDED" cue when an incoming strike is actually defended (with actual chip damage if any). Distinguish guard intent, successful mitigation, normal damage, hit/miss and KO visually; use text/shape as well as color. Do not label a perfect parry unless that deferred mechanic is implemented. No feedback for an action the clock rejected; no lingering feedback after reset. |
| BB-020 | P1 | Phase 5B (reopen BB-012) | Fighters still appear to float above the floor; owner requests lower positions. | Both characters' feet contact the visible arena floor at idle/run/guard and after hit recovery/rematch, with stable shared footing and sprite pivots across both facings. Align visual offsets and collider/ground geometry; do not change collision, distance, or motion rules just to hide a sprite offset. Verify at 720p/1080p and both arena edges. |

Phase order: first reproduce/investigate BB-017 alongside the three existing failed Windows regressions; preserve prior test assertions, then confirm full runtime gate. BB-018–020 belong to the already-approved Phase 5B art/animation/HUD work and are required acceptance items, not optional new mechanics. In Phase 6 rerun the complete suite, visual/live checks and rematches. Jump, optional crossover and perfect guard/parry remain explicitly deferred (BB-014–016); do not implement them as part of these bug fixes.

## Windows repair checkpoint

- **BB-017:** The damage popup had a bare damage number, and a track-end decision shared the same result text as a KO even when both fighters had HP. These are distinct plausible explanations. The code now labels damage with a minus sign, shows Time Up for unequal track-end decisions and requires zero HP for KO. The numeric HUD and slider update from the same health notification. Regression cases cover exact lethal damage and overkill for both fighters, with guard chip and positive-HP timeout coverage. Windows reproduction and verification remain open.
- **BB-018–020:** Reviewed the required beat-aligned attack clips, actual defended-hit cue, and stable shared visual footing. Implementation remains gated on the Phase 4 Windows rerun. No animation, arena, or scene changes in this checkpoint.

## Windows repair rerun — 2026-12-27

Tested gameplay repair `eb3a1cc6d4e8bd71b6abd077ea32da26b3e51acf` on Unity 6000.7.1f1. Verified 104 tracked gameplay, test, scene, package and settings files before import. Existing checked-in suite **16/16 passed** (Edit Mode 1/1; Play Mode 15/15, 117.144 s). All three previously failing regressions and the three new health/timeout cases passed. The timing threshold remains p95 <=33 ms; all three tracks passed on the first trial.

| Track | Beats | p95 | Missing / skipped / duplicate |
|---|---:|---:|---|
| Slate Circuit | 51 | 20.39 ms | 0 / 0 / 0 |
| Copper Current | 72 | 20.53 ms | 0 / 0 / 0 |
| Static Relay | 87 | 20.24 ms | 0 / 0 / 0 |

Supplemental temporary Main-scene assembly, using actual scene assets, programmatic placement and production methods (not a manual keyboard playtest): 2/3 passed. Actual health HUD showed enemy alive at 10 HP, KO at zero, correct full-health restart and both winners. Left-edge adaptive approach passed over nine seconds, min gap 1.4 units, max player drift 0. Right-edge case failed stationary-player displacement: 0.089758873 units vs tolerance 0.035, at 0.678 s test duration. This does not establish the cause or prove repeated enemy pushing. The original fixture is retained; a focused rerun adds logs of player/rigidbody, enemy, beat, camera bounds and input before failure without loosening assertions. Phase 4 checked-in regressions pass; **Main-scene acceptance gate still open** pending diagnostic follow-up. No art integration or code changes in this evidence commit. Report: [Windows repair test evidence](evidence/PHASE_4_WINDOWS_REPAIR_2026-12-27.json) (extracted case summary, sanitized stacks and original XML SHA-256). Raw XML retained locally.

## Portfolio-quality presentation follow-up — owner request (2026-12-27)

The owner considers the current prototype far from release quality. Phase 5B is a substantial visual/UX integration pass, not just replacement sprites. Do not label the game finished until Phase 6's playable quality and release gates are satisfied. The current art, animations, and HUD remain placeholders until implemented/tested.

| ID | Priority | Phase | Requirement | Acceptance |
|---|---|---|---|---|
| BB-021 | P1 | Phase 5B | Redesign both health bars and the combat HUD. | Mirrored top-side bars anchored to fighters, readable names, authoritative current/max HP and consistent fill, distinct low-health and hit/guard cues with text/shape as well as color. A short optional delayed damage trail may decorate the real immediate HP fill but must never report false HP or obscure KO. Clear labels and rhythm/count-in indicators driven by the real clock; responsive 1280×720 and 1920×1080; no control/arena overlap, consistent palette/fonts, reset/KO correctness. |
| BB-022 | P1 | Phase 5B, Phase 6 polish gate | Overall fight presentation and UX is visibly prototype-level. | One complete art-directed Echo Grove fight: consistent sprite scale/feet, full idle/run/attack/guard/hit/KO animation coverage, readable slash/impact/guard VFX, clear damage/defense feedback, coherent stage/backdrop and HUD, smooth menus/track and difficulty selection/tutorial/pause/result/replay. Use original or verified cleared graphics; keep music and physics rules intact. Perform a focused whole-game before/after visual review and resolve blockers; Phase 6 tests playability, responsiveness, accessibility, performance and clean build. |
| BB-023 | P2 | Phase 6 refinement / post-V1 backlog as appropriate | Consider additional game feel and usability refinement after the reliable core. | Playtest and prioritize only evidence-backed refinements: optional hit-stop/camera shake only if timing unaffected and reduced-motion compatible, original/cleared SFX with volume control, subtle environmental effects, improved instructions/settings, transition polish and balance/readability. Evaluate each against a concrete need, no unapproved new gameplay mechanics or scope expansion; defer noncritical extras rather than block release indefinitely. |

BB-018–020 (attacks, guard feedback, floating fighters) remain mandatory Phase 5B issues. Existing soundtrack and scheduler, fair adaptive AI, normal guard and no-crossing rules must not regress. Jump/crossover/parry are still separate deferred decisions; no new implementation authorized here. Phase 4 repair checked-in suite passed 16/16, supplemental Main scene 2/3; focused right-edge displacement diagnostic remains pending. No runtime changes here.

## BB-013 viewport-clamp follow-up

The player used to snap inside the camera rectangle even with zero input when the rectangle contracted past the fighter. Controlled execution reproduced the snap at both edges. The repaired path blocks outward movement and allows stepwise retreat under player control. The original Windows run lacks the diagnostic inputs needed to confirm that the same trigger caused its right-edge displacement. The checked-in viewport regressions and unchanged Main contact thresholds are ready for Windows. [Evidence and rerun](TEST_MATRIX.md#phase-4-right-edge-repair-and-windows-handoff)


## BB-040 — title foreground and menu design (Phase 5G.9)

Owner observed a raised monochrome block beneath the title fighters and requested an improved overall UI. The former `DrawTitle` used a hard-coded y=425 and opaque Ink fill below it, independent of the map. Implemented title ground projection and actual map floor texture, matching fighter anchor, fresh shared button styling and expanded setup cards. Focused Main tests pass and both title backgrounds inspected at 720p/1080p; owner acceptance pending. No changes to combat, music, controls or maps' physical geometry.


## BB-041 — Full UI redesign and removal of hit descriptions (5G.10)

Owner requested a distinctly different visual design across every menu and button, including pause and results; redesigned health and beat meter; actual HP-loss numbers instead of text hit descriptions, retaining existing visual block and attack feedback. Implemented consistently across the existing menu routes and ordinary fights. Tutorial coaching stays instructional. Focused 720p checks passed; owner visual acceptance remains open. No new combat, physics, music or control rules.


### BB-041 owner follow-up — 5G.9R

5G.10 full redesign rejected. Restore the 5G.9 menu, HUD and beat-meter styling while preserving only compact title arrangement, Rival naming, numeric impact feedback and label-free normal combat effects. Remove arrow icons and small selected square. Implemented and verified by the focused Windows cases and captures; owner acceptance pending.
