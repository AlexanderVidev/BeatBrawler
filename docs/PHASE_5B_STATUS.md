# Phase 5B preparation and Windows acceptance

## Guard presentation and 720p update — 2026-12-28

Guard now uses grounded braced/deflection/release frame sequences composed from the staged CC0 art instead of idle, with distinct gold zero-damage, cyan chip and red hit effects. Authoritative guard/impact events gate the shield; unguarded damage immediately clears it. Existing tempo, precision, damage, movement and AI contracts unchanged. Initial Windows full checked-in regression: 30/30; new supplemental Main fixture initially failed due to assuming the controller default guard duration rather than Main's serialized setting. Fixed the fixture and reran 7/7, then corrected a visible shield linger and label placement; final Main 7/7, review at 1280×720 shows distinct outcomes and both player strike silhouettes within bounds. Guard relies on existing CC0 frame sources, not new dedicated sprite sheets. Remaining 5B.4 acceptance: actual human round quality, physical holds, mix, remaining 1080p/rival visual checks; Phase 6 thereafter.

## Menu integration update — 2026-12-28

New runtime title/controls guide, three-track/difficulty menu, pause/settings and result/rematch flow preserve the old scene contracts. Full menu-revision regression passed 36/36 Unity tests. A live Full HD smoke test exposed a warning drawn across the pause panel and health bars showing behind title/song menus; the corrective pass suppressed combat overlay during pause/menu state and hid/reinstated HUD CanvasGroups without affecting combat data. Main regression after correction passed 6/6. Remaining visual and full-round acceptance is scheduled in 5B.2/5B.4 before Phase 6.

## Windows verification and presentation update — 2026-12-28

The combat-refinement and audio/accessibility checkpoints passed 31/31 and 34/34 Unity checks respectively in the isolated asset-complete Windows editor. The new original non-musical combat sounds play only on actual combat events, and the music/effect settings leave the DSP beat clock unchanged. Added a pause/settings overlay and a colour-coded beat lane. The three source songs and the approved combat rules are unchanged. See TEST_MATRIX for details. Remaining: dedicated guard pose and full-round visual/readability/mix acceptance, cohesive menus/control guide, manual physical input, 720p/1080p and release-eligibility verification.

## Owner playtest follow-up — 2026-12-27

The owner reports controls generally seem to work, but combat feels like continuous attacks without understandable defense; guard animations do not distinguish success/failure, a hit can deal 2 damage even when blocking, both fighters lack readable attack/action animations, and a small red health-fill segment remains at 0/100 HP. Treat the latter and unclear feedback as owner-reported visual issues, not independently reproduced causes. The owner has not explicitly confirmed sustained physical held input/neutral positioning at both edges; do not upgrade that manual gate on this report alone.

- **BB-015 (combat mechanics review before visual integration):** Existing normal guard uses `blockDamageFactor = 0.2`, so a 10-point incoming hit becomes 2 chip damage. Verify beat window, committed guard duration, reset and real mitigation, and assess a zero-damage well-timed perfect block versus ordinary guard and missed/late defense. Define timing, balance, AI parity, and test expectations before changing mechanics. Present the explicit decision to the owner; do not silently implement a new parry/perfect-block mechanic or change damage. Evaluate whether aggressive AI attack cadence sufficiently allows understandable defensive opportunities; retain the fair one-action-per-beat baseline unless an approved design change is warranted.
- **BB-018–019 (mandatory Phase 5B):** Both fighters must have readable idle/run/attack/guard/hit/KO states and beat-aligned strikes, defensive stance, real successful-block animation/impact and distinctive feedback for actual mitigation (including clearly labeled 2 chip damage if retained), ordinary unguarded/late hit and missed/no-hit outcomes. Teach the guard timing and show why the action succeeded or failed. Only display a perfect-block cue if that mechanic is adopted and actually triggered. No feedback for inputs rejected by the beat system; do not imply an attack was blocked if it was not.
- **BB-021 (mandatory Phase 5B):** Investigate remaining red fill at 0/100 and fix both HUD bars: at 0 HP the *health fill* must be completely empty (including red slivers, caps or minimum-size artifacts); distinguish empty-bar background/frame from health fill. Check 100, 90, 10, 2 and 0 HP, chip/lethal/overkill, both sides, KO, restart, and 720p/1080p. Numeric and graphical HP must agree immediately; decorative damage trail must not leave a misleading remnant at KO.
- **BB-022/023 (Phase 5B/6):** Combat readability, attack cadence and defense teaching must be judged in actual full rounds, not merely a sprite swap; retest both outcomes and rematches, rhythm and accessibility. No new gameplay implementation in this roadmap checkpoint.

**Latest checkpoint (2026-12-27):** Actual Windows Unity 6000.7.1f1 verification of `07f3c48` passed all 18 checked-in and 3 supplemental Main tests (21/21). Both stationary edge checks recorded 0.00000 drift with verified neutral samples; both camera contraction cases passed. All 210 track beats and the 33 ms p95 target passed. Live menu/round and keyboard taps were smoke-tested; sustained physical held-key controls at both edges remain unverified because desktop automation cannot hold keys. Keep that separate manual check open before formally closing Phase 4 and starting Phase 5B. [Final Windows evidence](evidence/PHASE_4_WINDOWS_FINAL_2026-12-27.md).

Historical checkpoints below are retained for traceability and superseded where applicable.

Work starts from Phase 5A commit `9eda4f4`. Its `Assets`, `Packages` and `ProjectSettings` match Phase 4 commit `41c9ebc`. The approved art and integration criteria are in [Phase 5A art direction](PHASE_5A_ART_DIRECTION.md).

## Phase 4 Windows evidence

The Windows Phase 4 suite has now run and failed its gate. See the current results below. The prior 10-test pass belongs to the Phase 2/3 baseline.

To close the prerequisite, run the Phase 4 revision or the gameplay-identical Phase 5A revision in the asset-complete Windows project on Unity 6000.7.1f1. Export Edit Mode and Play Mode results. Expect 13 cases from the current source, including the two sides of `ReactiveContactTests.RepeatedApproachLeavesPlayerInPlaceAndStopsAtContact` and `DecisionUsesOnlyCompletedOlderActionsAndClearsOnTrackChange`. Record the actual total, outcomes and tested revision. In Main, hold position near both arena edges while the reactive enemy approaches repeatedly, then retreat and rematch. Record which sides passed, any displacement or lingering movement, and relevant Console output. Keep historical local art and media out of any shared recording.

## Art staging completed

```sh
python Tools/stage_phase5b_art.py --output ../beatbrawler-phase5b-staging
```

The command verifies the four approved source archive hashes and integrity, then extracts unchanged copies of the ten selected fighter sheets, the five forest layers, the two Rajdhani fonts, and the source notices. Its manifest records checksums, cell rectangles, pivots, and candidate import settings. The output is outside the Unity project. Two runs yielded identical files.

Both Attack1 sheets face right in the inspected PNGs. Hero frame 5 and Warrior frame 3 are the first conspicuous slash silhouettes (one-based). They are candidates for the committed-beat visual; alignment with measured contact still needs editor verification. Uniform 32 pixels per unit and the idle foot pivots are staging candidates. Guard art still needs a held pose and a distinct cue.

## Phase 5B acceptance after the prerequisite

| Acceptance item | Evidence required |
|---|---|
| Asset import and both facings | Verify point filtering, feet and collider alignment, scale, and sprite appearance in the staging scene. Retain creator credits and Rajdhani OFL notices. |
| Action presentation and teardown | Observe idle, move, strike, guard, hit and KO. Drive visual state from existing committed actions and damage. Verify both outcomes and 20 rematches. |
| Echo Grove arena and interface | Verify the cleared forest, original stage, Rajdhani text, responsive health and beat HUD, tutorial, track/difficulty selection, pause and replay flow. Capture 1280×720 and 1920×1080 evidence. |
| Rhythm and contact regression | Run the full Unity suite and all three tracks. Compare Windows p95 beat timing to the 33 ms gate and retest reactive contact at both edges. |

Game integration and editor acceptance remain pending. Stop at the Phase 5B gate.

## Windows Phase 4 verification — 2026-12-27 (failed gate)

Tested commit `41c9ebc4233baa8786cdfc03848d3b2c3ec68c00` on Windows Unity 6000.7.1f1 in the asset-complete development copy. Before running, verified 104 tracked gameplay/test/scene/settings/package files against GitHub; unchanged checked-in tests. Executed both test assemblies through Unity's TestRunnerApi in the signed-in editor, with a temporary editor-only launcher. **Edit Mode: 1/1 passed; Play Mode: 9/12 passed, 3 failed; total 10/13.** Both reactive approach contact cases (-1, +1) passed; causal observation/track reset failed. Play Mode run duration 115.545 s.

| Failed test | Actual assertion | Location |
|---|---|---|
| HeldMovementRespectsBoundsAndAttackHitsWhenFacingEitherWay | Expected facing +1, was -1 | MatchTests.cs:316 (called at 139) |
| SupportedTrackCompletesAt60Fps (slate-circuit) | Expected 51 beat IDs, got 50 | MatchTests.cs:300 |
| DecisionUsesOnlyCompletedOlderActionsAndClearsOnTrackChange | Expected 0.3333333333 ±0.0001, was 0 | ReactiveContactTests.cs:86 |

Full per-case outcome, failure messages, sanitized stack traces and original export SHA-256 hashes: [Windows test evidence](evidence/PHASE_4_WINDOWS_2026-12-27.json). Raw NUnit XML exports remain local; report is extracted from authentic XML, not fabricated XML. Main scene sustained edge playtest remains unperformed; no visual integration acceptance claim. **Gate remains closed**: diagnose failures, preserve preexisting assertions and fair/timing semantics, rerun full 13-case suite on Windows and verify Main at both arena edges before starting runtime art integration. Investigate whether Slate Circuit is a timing hitch/environment flake or reproducible regression; do not simply relax the expected count. Codex medium reasoning for fixes, ChatGPT for Windows verification.

## Required owner-playtest visual follow-ups

After the Phase 4 gate, close BB-018–020 from [BUGS.md](BUGS.md): attack/slice animations for both fighters aligned with committed beats and actual hits; distinguish defensive stance, successful block with chip if applicable, unguarded hit and miss in visuals/text; correct floating feet via stable sprite pivots/ground alignment and validate idle/run/guard and reset at both facings and resolutions. Feedback must reflect authoritative events rather than raw key presses, must clear on reset and cannot create damage. BB-017 (KO at displayed 10 HP) is a Phase 4 correctness prerequisite, not a visual-only fix. No implementation in this roadmap update.

## Repair readiness

The three recorded failures and BB-017 have a gameplay repair checkpoint. The exact beat-count and p95 assertions remain mandatory. The revised Windows suite has 16 expected cases. Record the rerun on Unity 6000.7.1f1, then check sustained contact at both Main edges and compare a true lethal hit to a positive-HP timeout. [Repair evidence and checks](TEST_MATRIX.md)

## Windows repair rerun — 2026-12-27

Tested gameplay repair `eb3a1cc6d4e8bd71b6abd077ea32da26b3e51acf` on Unity 6000.7.1f1. Verified 104 tracked gameplay, test, scene, package and settings files before import. Existing checked-in suite **16/16 passed** (Edit Mode 1/1; Play Mode 15/15, 117.144 s). All three previously failing regressions and the three new health/timeout cases passed. The timing threshold remains p95 <=33 ms; all three tracks passed on the first trial.

| Track | Beats | p95 | Missing / skipped / duplicate |
|---|---:|---:|---|
| Slate Circuit | 51 | 20.39 ms | 0 / 0 / 0 |
| Copper Current | 72 | 20.53 ms | 0 / 0 / 0 |
| Static Relay | 87 | 20.24 ms | 0 / 0 / 0 |

Supplemental temporary Main-scene assembly, using actual scene assets, programmatic placement and production methods (not a manual keyboard playtest): 2/3 passed. Actual health HUD showed enemy alive at 10 HP, KO at zero, correct full-health restart and both winners. Left-edge adaptive approach passed over nine seconds, min gap 1.4 units, max player drift 0. Right-edge case failed stationary-player displacement: 0.089758873 units vs tolerance 0.035, at 0.678 s test duration. This does not establish the cause or prove repeated enemy pushing. The original fixture is retained; a focused rerun adds logs of player/rigidbody, enemy, beat, camera bounds and input before failure without loosening assertions. Phase 4 checked-in regressions pass; **Main-scene acceptance gate still open** pending diagnostic follow-up. No art integration or code changes in this evidence commit. Report: [Windows repair test evidence](evidence/PHASE_4_WINDOWS_REPAIR_2026-12-27.json) (extracted case summary, sanitized stacks and original XML SHA-256). Raw XML retained locally.

## Expanded visual quality acceptance (owner request, 2026-12-27)

In Phase 5B, deliver BB-018–022 as a coordinated overhaul: replace both placeholder characters with the selected sprite packs, align feet consistently in all applicable states, show beat-committed attacks/slashes and actual guard/hit/KO feedback, redesign the health bars as a mirrored fighting HUD with current/max HP, bar fill and readable damage/guard cues, add real-clock beat/count-in and coherent arena/menu/pause/tutorial/result/replay flow. Keep one common palette, typography and layout system. Immediate HP must remain the source of truth; avoid a deceptive delayed fill. Keep the middle fighting area visually clear. Check both facings, both edges, apparent floor contact and both 720p/1080p resolutions. Use before/after screenshots and live gameplay review; do not consider a sprite-only swap complete. Phase 6 then runs final whole-game polish, QA and build acceptance (BB-023 only as appropriate). Phase 4 Main-scene diagnostic still pending; no visual runtime changes until gate passes.

## Phase 4 final handoff

Offline art staging is ready. Windows previously passed all 16 checked-in cases, but the right-edge Main check remains open. The viewport clamp now preserves idle position when the camera narrows. The precise trigger in the historical Windows run remains unconfirmed. Rerun the 18-case suite and all three supplemental Main checks before starting the BB-018–022 runtime visual batches. [Windows handoff](TEST_MATRIX.md#phase-4-right-edge-repair-and-windows-handoff)

## Windows EDGE diagnostic rerun — 2026-12-27 (pre-final repair)

The delayed local diagnostic rerun executed against the previously synchronized gameplay commit `eb3a1cc6d4e8bd71b6abd077ea32da26b3e51acf`, **not** the newer camera-contraction repair `cb2b82e`. Actual HUD/KO passed; both edge checks failed their stationary-drift threshold. Exact exported Console lines:

```text
EDGE setup side=-1 player=-8.2389 enemy=-5.4389 camera=0.0000 aspect=1.7778 boundsPadding=0.5000 beat=-1 input=0
EDGE drift side=-1 initial=-8.2389 player=-8.1149 playerRB=-8.1149 enemy=-6.8389 enemyRB=-6.8389 gap=1.2760 beat=5 camera=0.0000 aspect=1.7778 rightLimit=8.3889 input=1
EDGE setup side=1 player=8.2389 enemy=5.4389 camera=0.0000 aspect=1.7778 boundsPadding=0.5000 beat=-1 input=0
EDGE drift side=1 initial=8.2389 player=8.1358 playerRB=8.1358 enemy=5.4389 enemyRB=5.4389 gap=2.6969 beat=-1 camera=0.0000 aspect=1.7778 rightLimit=8.3889 input=-1
```

Crucial observation: at both sampled drift frames, Horizontal input is nonzero (left input=1, right input=-1). The right displacement occurs before the first beat (beat=-1); enemy position remains unchanged at 5.4389; camera and aspect unchanged from setup. Player Transform and Rigidbody agree. At the left, positive input corresponds to inward motion; at the right negative input corresponds to inward motion. These rerun results are **not valid neutral-input evidence of an enemy push**; input was present, but source of input and original historical failure remain unconfirmed. This does not disprove the separately reproduced camera-clamp defect or validate its repair. Retest the latest revision with verified neutral input continuously, distinguish contaminated tests from gameplay failures, and maintain the original 0.035 tolerance. Full per-case diagnostic export summary with exact lines and raw XML hash: [EDGE evidence](evidence/PHASE_4_WINDOWS_EDGE_DIAGNOSTIC_2026-12-27.json). Latest 18-case + Main suite is still unverified.

## Neutral-input retest

The diagnostic rerun read real horizontal input in both failure frames. The replacement fixture supplies neutral commands and counts their consumption while preserving the original drift and overlap assertions. Use the updated [Windows verification procedure](TEST_MATRIX.md#neutral-input-edge-fixture) before starting visual integration.
