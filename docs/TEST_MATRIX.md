# Verification matrix

## Windows candidate at 3b66a4d

[Build evidence](evidence/WINDOWS_3b66a4d.md) records 72 passes and the package hashes. Physical tutorial completion and return remain open.

## Windows PlayMode at 441a4eba

The owner supplied a Unity 6000.7.1f1 run lasting 421 seconds. 66 of 71 passed, five failed, none skipped. The three bundled full tracks dispatched all 757 beats with zero skips. Lantern Drift, Prism Drive and Voltage Rush had p95 delays of 20.38, 20.53 and 20.67 ms respectively. The missing practice recordings remain unverified. Recheck the Main scene, opening strike at 95.703125 BPM and all three practice maps after the staging repairs. Keep the 33 ms limit and duplicate and skip checks.

## Phase 6 evidence checklist — [portable results](evidence/PHASE_6_PORTABLE.md)

Run `python Tools/windows_rc.py --stage-only` to create the [Windows verification kit](WINDOWS_RC.md). Require both XML suites, the Main matrix, build log, candidate hashes, profile CSV pairs and physical test notes from one revision.

For each run record commit, tool versions, command, fixture or seed, platform, result, skip reason and artifact location. Keep CI simulation measurements and live Windows measurements in separate rows.

- [x] Clean checkout passed locally and a deliberately invalid BPM failed.
- [x] [Hosted CI](https://github.com/AlexanderVidev/BeatBrawler/actions/runs/52717559703) passed and uploaded portable-results.
- [x] Compare the opponent against fixed baselines on the same seeds and player profiles. Record sample sizes, decisions and fight outcomes.
- [x] Validate all six timing maps at controlled 60 FPS. Require p95 beat error at most 33 ms and zero missing or duplicate beats. Report 30/120 FPS and hitch behavior separately.
- [x] Run current EditMode, PlayMode and Main checks. Cover 36 launch combinations (2 maps × 2 fighters × 3 tracks × 3 difficulty levels), both KO directions, tutorial startup and 20 consecutive rematches. Distinguish scripted openings from full fights.
- [x] Record [720p and 1080p player summaries](evidence/WINDOWS_3b66a4d.md#windows-player-performance) for 3b66a4d. Both runs met the reported FPS and p95 timing targets.
- [ ] Verify hardware, settings, actual resolutions, median frame time, CPU time, peak memory, GC allocation rate and skipped or duplicate beats from session evidence.
- [ ] Check real keyboard input, binding conflicts, restart persistence, walking at high render rates, guard timing, music loops, sound mix and reduced motion. Retest the packaged Windows candidate.

Older results below apply only to the tested revisions.

## Phase 5G owner playtest regression additions — pending (2026-12-28)

The following acceptance cases supersede conflicting previous practice-menu, charge-deferral and Time Up expectations. Do not erase historical test reports. No new game run was performed for this plan.

- [ ] 5G.1 Reproduce physical Space tapping/holding, repeated jumps and crossover on both maps, both roles and edges. Record fixed/frame positions, ground, flight flags and Y before every takeoff/landing; assert no accumulation, legal air state, neutral/edge invariants and pause/hit/KO/reset.
- [ ] 5G.2 Preserve exact actual Main Standard pursuit probes (1.15, 2.35 target gap, previously 16 taps and 70/0 HP). Extend to off-beat taps, every-beat attacks, holds, varied mash rate, retreat at windup/active frame, edge bait, guards, alternate and mixed profiles across all difficulties and full tracks. Trace accepted vs attempted inputs, actual guard and strike/contact timing, range and recovery; compare fixed seeds and human rounds. Don't make diagnostic execution pass an assertion that AI balance is good.
- [ ] 5G.3 Heavy attack tests for tap/hold/release, legal beat queue, duration bounds, interruption/cancel, guard/perfect/chip/whiff, jump, AI parity, visual/audio feedback, rematch and tutorial.
- [ ] 5G.4 Keyboard and mouse screenshot/playtest of simplified title, guide and tutorial Back/Replay/return routes; no Choose Track in guide or practice toggle/tracks in ordinary setup. Label Map. Test focus/wrap and both resolutions.
- [ ] 5G.5 Switch to each map and ensure preview and rendered floor both change, same stable collider/ground/spawn/edges. Select either fighter by visual card, confirm player/rival, return/rematch. All 2 maps × 2 roles × 3 full songs × 3 difficulties launch/reset.
- [ ] 5G.6 Play a live match through multiple song ends with both HP positive and unequal; no Time Up, no reset pieces or history, clock rebase and monotonic match actions, no duplicate/skipped beat/contact or stale inputs; KO at boundary and both directions/simultaneous KO; pause/change setup/restart/rematch; retain standalone six-map scheduler tests and independent tutorial loop. Explicitly replace obsolete Time Up winner expectations in Unity match fixtures.
- [ ] 5G.6 Seamless audio acceptance: capture and listen to two full-track loop transitions per song, including pause/resume near boundary; measure beat spacing, missed/duplicate events, audible gap/click and level discontinuities. Test timer start, pause, resume, multiple loops, KO freeze, same results duration, restart/rematch reset and no time-based round ending.
- [ ] 5G.7 Confirm rendered actual damage -10/-2/0 and remaining-HP delta for both roles/sides, edge/crossover/overlap, trades, whiffs, no duplicate or wrong-side number, no residual fill at zero, cues match real contacts, readable motion/contrast at 720p/1080p without debug clutter.
- [ ] 5G.7a Heavy controls: compare J/H baseline against experimental J tap/hold/release at all BPMs; measure input-to-beat acceptance/latency, accidental light/charge, guard cancel, interruptions, held/repeated presses, recovery and owner preference. Do not change default until accepted.
- [ ] 5G.7b Menu visuals/onboarding: title, guide, setup, fighter chooser, Escape/pause/settings, tutorial end, KO/result/rematch at 720p/1080p; inspect physical key/mouse routes, focus/hover/selection, contrast, reduced-motion and no clipping; verify novice can describe green/gold beat windows and recovery after reading guide.
- [ ] 5G.8 Full Windows suite and actual keyboard/mouse/audio acceptance, including all previous outstanding 5C items. Test settings persistence, audio loop transitions, mask/clipping and timing outliers; preserve p95 <=33 ms and no skipped/duplicate beat gates. Record source SHA, exact counts, failures and screenshots. Owner reviews updated playable copy before closing Phase 5.

## Combined Phase 5 Windows review — 2026-12-28

Windows, Unity 6000.7.1f1 DX12, asset-complete isolated Phase5Windows project. Source baseline a06a4765642e1e42c67938e5d4f6d9ae39fd0915. Compared all gameplay and checked-in test scripts with the branch, allowing Windows line endings. The only runtime change in this review adjusts the fighter selector caption and previews. Keep the manual checklist below open.

- Used Unity TestRunnerApi with EditMode assembly BeatBrawler.EditModeTests and PlayMode assemblies BeatBrawler.PlayModeTests and Phase4LocalMainChecks, one assembly per run. Copy [the supplemental fixture](evidence/Phase5BMainSceneChecks.cs.txt) into the local test assembly as before. Create work/phase5c-captures beside the project to enable screenshots. The ReviewRepeatedAttack cases verify input delivery and log outcomes. A green test there does **not** indicate good balance.
- Initial EditMode 1/1 and PlayMode 46/46. Game view started at QHD and switched to 1280×720 during the first PlayMode run. Main at 1280×720 passed 9/9, then 16/16 with extra probes. Observed the two fighter previews obscuring YOU and SWAP. Shortened the spacing and inset smaller previews. Rechecked ReviewHudStates at 720p with both role orders after the change.
- 1920×1080 after the change — EditMode 1/1, PlayMode 46/46, Main 16/16. The first 1080p Main run exited before saving results during the loop probe. The count is from a complete rerun and includes diagnostic probes. Keep local XML, raw screenshots, licensed assets and editor caches out of Git.
- 5A/B — verified 15 local PNG payloads and 71 nonempty fighter frames. Inspected title, both arenas, both fighter assignments, edge strikes and separate mint chip, gold perfect and red hit reactions. No new source archive rights check.
- 5C — both visible edges, camera contraction, facing, walk-through, jump and pause tests passed. Neutral Main drift 0.00000 on each side, tolerance 0.035. Controller injection exercises the game logic. Physical key holds and a human feel check remain.
- 5D — Main player strikes at center and both walls from both directions hit at 0, 0.1 and 2.45 units and missed at 2.55. Standard lost to repeated on-beat attacks near and far. At target gaps 1.15 and 2.35, 16 taps left the player at 70 HP and rival at zero. These are scripted pursuits on the first practice song, not independent random samples. The simplified combat tool also shows zero Standard leads in 30 spam trials and 30 edge trials. Keep BB-027 open.
- 5E — 24 launches and rematches per full Main pass. Each playback suite dispatched 967/967 beats across all six tracks, no skips or duplicates. First pass p95 20.24–20.53 ms, second pass 20.39–20.67 ms, threshold 33 ms. Prism Drive maximum 165.66 ms in a run with a 448 ms DSP frame gap, then 30.83 ms on repeat. No cause established. Playback tests use a fixture without a live fight. These are dispatch delays, not speaker latency.
- 5F — checked pause, results, full health, 1 HP and zero at KO. Both fighter selections completed all seven lessons through controller delegates with 10/2/0 damage, restart and normal match return. A separate natural track loop preserved the current lesson. Manual retries, settings persistence and listening remain.
- Additional checks — compiled Tools/CombatCadenceCheck and Tools/TimingCheck with Unity's bundled .NET 10 Roslyn and ran both, passing all six map arguments to TimingCheck. Ran python -m unittest discover -s Tools -v with 9 passed and 2 skipped because librosa was unavailable.

### Remaining acceptance checklist and original procedure

Use the asset-complete Windows development copy, Unity 6000.7.1f1. Preserve local-only staged assets. Record branch SHA, resolution, editor version, logs, screenshots, inputs and any failures. Run full EditMode and PlayMode suites and refresh supplemental Main tests from evidence/Phase5BMainSceneChecks.cs.txt. Repeat at 1280×720 and 1920×1080. The detailed 5C, 5D and 5E procedures below remain in force.

- [ ] **5C first — movement and menus.** Physically hold A/D and arrows to each edge. Check both fighters, neutral drift ≤0.035, camera changes, ground and air crossovers in both directions, stable facing at overlap, active strikes, guards, jump limits, landing, pause, KO, rematch and keyboard/mouse routes.
- [ ] 5A and 5B — check staged art, attribution, character scale, grounded feet, run and slash poses, both guard reactions, impact sounds, settings and original human playtest.
- [ ] 5D — reproduce every-beat J and edge baiting. Check scripted vs adaptive behavior, spam, guard, telegraph, recovery, 10/2/0 damage, 75 ms precision, pressure resets and F8 traces. Standard lost 30/30 against spam in the simplified simulation. Charge is disabled.
- [ ] 5E — run all 24 launch combinations plus full rounds across tiers, six tracks, both arenas and both roles. Listen for alignment and natural endings. Test pause, restart, KO and rematch.
- [ ] 5F — verify one set of mirrored bars, 100, 1 and 0 HP, K.O. reveal, rhythm windows, attack/recovery symbols, shadows, landing and legibility in both arenas. Toggle Match coaching, reduced motion, music and effects. Resume and relaunch to verify persistence. Listen for pulse masking, overlap and clipping.
- [ ] How to Play > Start Training — pass each step using real input. Intentionally miss, block early, use perfect timing, miss the counter and try again. Let the song end and confirm step retention. Check restart, completion, Train Again, Change Setup and the return to normal AI. Repeat on both sides.
- [ ] Record and fix defects, rerun affected tests and review full integration before closing Phase 5.

### 5F offline evidence

Roslyn 4.8 / .NET 8 compatibility runs of CombatCadenceCheck and TimingCheck (all six maps) passed including both-sided training, invalid contacts, missed timing, rebase and 967/967 dispatches. Normal and DEVELOPMENT_BUILD gameplay compatibility compiles passed with the earlier Unity 2021 reference substitutions and three serialized-field warnings. These are separate from Unity tests.

FFmpeg ebur128 measured Lantern Drift at -21.1, Prism Drive at -18.1 and Voltage Rush at -15.9 LUFS integrated. Respective gain factors 1.24, 0.88 and 0.68 target about -19.2 before master gain. Generated cue peaks at the new 0.52 effects default were 0.322 before swing trim. Swing RMS was -19.82 dBFS versus -23.39 for hit, so swing gain is now 0.62 of the other cues. A real listening pass remains necessary.

## Phase 5E — combined Phase 5 checklist addition, 2026-12-28

Run after 5F with the earlier Phase 5 lists. Import with the staged Echo Grove assets in Unity 6000.7.1f1. Run full EditMode and PlayMode suites. Allow over eight minutes for six real-time tracks alone. Refresh the supplemental Main fixture from evidence/Phase5BMainSceneChecks.cs.txt. EveryStageAndSideSupportsBothSongLengthsAndRematch covers 24 launch/reset combinations and mid-fight rejection. Inspect both resolutions with keyboard and mouse. Check role-specific windup, guard, jump, edge, death, pause, restart, return to setup and unchanged stats. Listen for pulse alignment, section transitions, endings and mix levels. Test actual long matches, KO and time-out. Repeat 5D pressure and range profiles on full tracks.

Offline evidence using the previous Roslyn compatibility setup, normal and DEVELOPMENT_BUILD compiles passed with the three existing warnings. TimingCheck against Assets/Resources/Phase5E/*.json and Assets/Songs/Phase3/*.json dispatched 967/967 at simulated 60 fps. Full maps had 197, 250 and 310 beats with p95 15.746, 16.015 and 15.994 ms. An isolated AI harness ran SongBeatContext.At with each map beat, three tiers, seeds 0–29, rotating observed actions every eight beats and reserved windup/recovery. All 68,130 decisions respected locks and had finite aggression. No claim about actual frame timing, perceived music sync, rendered appearance or player balance.

## Combined 5C and 5D verification — 2026-12-28

Run the 5C list below and 5B.4 human checks together with these checks at the end, per owner request. All native checks remain pending.

1. Run full EditMode, PlayMode and Main suites on Windows Unity 6000.7.1f1. Include MainDimensionsHitAtCrossoverButDoNotExtendOuterRange and GroundedHitBrieflyStopsMovementButPreservesQueuedGuard. Repeat with the actual Main actors from both directions at separation 0, 0.1, 2.45 and 2.55, center and walls, jumping and passing during active frames. Check slash art against actual contacts and trigger widths.
2. Toggle F8 in editor or development builds. Save COMBAT lines for onset, contact, whiff, facing, distance, bounds, actual guard, precision, decision, windup and recovery. Compare with video. Ensure no debug overlay in release. Check 10/2/0 damage, 75 ms presses, ordinary holds, 90 ms grounded movement stagger, guard continuity, simultaneous trades, pause and rematch.
3. Run all difficulties on each track. Repeat every-beat J, holds, alternating actions, movement, mixed actions, random actions, abrupt switches and baiting at range. Record executed actions, actual perfect and ordinary blocks per incoming hit, attack runs, movement stalls, misses, damage, counter windows, wins and player impressions. Verify F8 attempts against contact outcomes and reset history. Repeat after 5E.

### Offline evidence

Run dotnet run --project Tools/CombatCadenceCheck and dotnet run --project Tools/TimingCheck -- Assets/Songs/Phase3/*.json on an SDK matching the projects. Here the same sources were compiled directly with Roslyn 4.8 on .NET 8.0.15. Normal and DEVELOPMENT_BUILD gameplay compatibility compiles passed with the 5C substitutions and three serialized-field warnings. Beat simulation passed 210/210.

Main serialized origin magnitude 0.6, offset 0.8, hit width 1.2, target half-width 0.5 give an old center-distance interval (0.30, 2.50). The inner extension adds 0.45 toward the attacker, preserving the far edge. Mirrored arithmetic sweep passed. Defensive retreat intents in a 32-decision in-range spam probe went from 31 to 0. This counts requests, not completed movement.

The beat model ran 5 policies × 3 tiers × 8 profiles × 30 seeds = 3,600 simulated rounds of up to 72 beats. The tool prints per-condition counts. Identical player generators and seed schedules, simplified movement and guard resolution, no precision timing, jumping, physics, reaction or frame order. Wins count health leads at termination. Do not infer human win rates. Standard baseline versus new adaptive:

| Profile | Old connected / swings | New connected / swings | New health leads / 30 |
|---|---|---|---|
| Edge bait | 94 / 270 | 160 / 283 | 0 |
| Every-beat attack | 13 / 94 | 90 / 90 | 0 |
| Moving | 268 / 391 | 271 / 387 | 6 |
| Guard | 584 / 584 | 565 / 565 | 30 |

New policy capped runs at two windup choices before a defensive choice. On a separate 128-beat switch sequence prediction improved only from 110 to 111 correct. A one-beat player attack lock after blocks and an automatic counter variant did not solve spam in exploratory runs. Neither shipped.

ChargeProbe tests either side under identical rules. Legal hold of one or two beats, release for 16 or 22 damage, one recovery beat, interrupted or expired holds cancel. At 72 beats with every fourth attempt missing, tap / short / long gave 540 / 288 / 308 damage or 108 / 54 / 56 chip against continuous normal guard. This simple throughput probe does not establish strategic value. Defer game integration, charge cues and control conflicts until normal pacing is balanced.

## Phase 5C verification — 2026-12-28

Offline Linux runs used Roslyn 4.8 and .NET 8.0.15. Compiled the tool sources with their linked gameplay files and ran dotnet CombatCadence.dll and dotnet Timing.dll Assets/Songs/Phase3/*.json. Cadence passed 30 seeds × 2,000 beats per difficulty plus bounds, tie facing and jump checks at five tick rates. The 60 fps scheduler simulation dispatched 210/210 beats across three maps with no skips or duplicates. An additional compatibility compile used Unity 2021.3 reference assemblies, substitutions for newer APIs and stand-ins for UI, popup and parallax dependencies. It passed with three serialized-field warnings. This does not verify Unity 6 compilation, rendering or physics.

Pending in the Windows asset-complete copy with 6000.7.1f1:

1. Run the complete EditMode and PlayMode suites including MatchTests and ReactiveContactTests. Refresh the supplemental fixture from evidence/Phase5BMainSceneChecks.cs.txt. Run Main checks at 1280×720 and 1920×1080. Optional capture directory is ../work/phase5c-captures relative to project root.
2. Check title art, hover, arrows, Enter, Back, guide, difficulty and every track, pause settings, resume, results and replay. Check reduced effects. Inspect both standing silhouettes at both edges. Slash tips can extend past the camera. Preserve the neutral 0.035-unit tolerance.
3. Walk and jump through both ways near center and edges on all tempos. Check guard and attack orientation, active swings, no duplicate damage, height misses, real contact on descent, camera changes, landing, pause, KO and rematch. Confirm both characters stay on the ground plane when idle. Record findings before closing 5C.

## Phase 5B guard and 720p regression — 2026-12-28

Unity 6000.7.1f1 on asset-complete isolated Windows project via TestRunnerApi.

| Run | Edit | Play | Supplemental Main |
|---|---:|---:|---:|
| Guard pose initial `combat-pass-11` | 1/1 | 29/29 | 6/7 |
| Actual duration and pose priority correction `combat-pass-12` (720p) | — | — | 7/7 |
| Final shield/label visual correction `combat-pass-13` (720p) | — | — | 7/7 |

The initial new Main case failed its post-guard expiry assertion because the fixture waited only 0.14 s, assuming a 0.25 s guard. Main has serialized `timingRange: 0.5`; production uses min(setting, 0.9 × beat interval). Fixture now supplies damage near that actual guard expiry and retains the assertion. It uses real input buffering, actual guard state and production ReceiveHit: precise 10→0, held 10→2, unguarded 10→10, rival ordinary 10→2. It asserts pose, cue, no false shield on full damage and reset. The edge fixtures retain 0.035 tolerance and both final drift measurements were 0.00000.

Reviewed final 1280×720 captures of all four outcome scenarios and both player-facing strike silhouettes at limits (programmatic visual-only strike trigger, not manual physical contact). Earlier captures exposed a residual guard arc on unblocked damage and a raised sword crossing its label. Both corrected and inspected again. Existing full checked-in suite passed before these narrow presentation-only corrections, not repeated afterward. Python 9 passed, 2 skipped. [Fixture](evidence/Phase5BMainSceneChecks.cs.txt) and [local XML/capture hashes](evidence/PHASE_5B_GUARD_2026-12-28.json). Do not equate this with actual keyboard or full-round usability acceptance.

## Phase 5B menu integration and visual smoke — 2026-12-28

- Full Windows Unity 6000.7.1f1 TestRunnerApi menu revision: 1/1 EditMode, 29/29 PlayMode, 6/6 supplemental Main (36/36, no failures/skips/inconclusive). New `MenuRoutesStartOnlyKnownTrackAndReturnSafelyFromPauseAndResult` and `MenuPresentationAttachedAndRoutes`. Main fixture preserved in [Phase5BMainSceneChecks.cs.txt](evidence/Phase5BMainSceneChecks.cs.txt).
- 1920×1080 interactive Game view: title/guide, choose track, Easy selection and description, Slate Circuit round start, Escape pause, reduced-flash toggle, music slider and change-track. Detected incoming warning layered over pause and health bars visible behind menu; corrected both.
- Correction reran 6/6 supplemental Main checks, including `CombatOverlayAllowed` on pause/active/result and health-group alpha on menu/round transition. Full checked-in suite was not repeated after the narrow presentation-only correction; it was run immediately before it. No music or combat logic changes. Live 1080p recheck: title/track HUD hidden, Copper Current round HP restored, pause unobstructed, change-track and back-to-title succeeded. Python: 9 passed, 2 skipped.
- Remaining: 720p and both-edge silhouette review, normal/perfect guard pose quality, physical keyboard hold and dedicated mix/full-round balance evaluation, release build.

## Phase 5B Windows presentation regression — 2026-12-28

Windows Unity 6000.7.1f1, licensed interactive editor, isolated asset-complete project. TestRunnerApi executed assembly filters for BeatBrawler.EditModeTests, BeatBrawler.PlayModeTests and Phase4LocalMainChecks; output saved locally as XML by the temporary launcher (not distributed with the project).

| Revision | EditMode | PlayMode | Supplemental Main | Total |
|---|---:|---:|---:|---:|
| Combat refinement (`4dc30d1`) | 1/1 | 25/25 | 5/5 | 31/31 |
| Audio, pause/settings and timing-lane update | 1/1 | 28/28 | 5/5 | 34/34 |

No failures, skips or inconclusive Unity cases. The three supported track sweeps passed, all mirrored contact/clamp tests passed, all three real reserved-recovery difficulty cases passed, and the full Main scene checks include actual HP/KO, both neutral edges, combat feedback, and safe movement margin. New tests: CombatSoundWavesAreDeterministicDistinctAndBounded, CombatCuesAndPauseTrackSelectionFollowRealEvents, VolumeChangesDoNotStopTheBeatSchedule; PerfectGuardStopsDamageOnceThenHeldGuardTakesChip now verifies the actual cue, too. Python: `python -m unittest discover -s Tools -p "test_*.py"` ran 11 cases, 9 passed, 2 skipped.

Not yet accepted: perceptual sound/mix quality, manual menu interactions including reduced-effects toggle, physical keyboard hold, dedicated guard pose, visible sprite edges and UI at 720p/1080p, full-round player balance, standalone build.

## Phase 5B combat refinement — 2026-12-27

- `dotnet run --project Tools/CombatCadenceCheck/CombatCadenceCheck.csproj --configuration Release` using the installed Unity .NET SDK: passed (30 seeds × 2,000 beats for each level). Counts: Easy 9,792; Standard 14,911; Hard 16,592 attack preparations. Reserved beats never sample actions; both camera contraction invariants pass. This is a pure policy and bounds check, not actual Unity match simulation.
- `python -m unittest discover -s Tools -p "test_*.py"`: 11 cases, 9 passed, 2 skipped.
- C# gameplay, PlayMode test and supplemental Main test compilation passed using Unity 6000.7.1f1 installed Roslyn SDK and generated reference projects. Includes new DifficultyReservesActualRecoveryBeats (three levels), PolicyAttackRatesIncreaseWithDifficulty, QueuedActionReflectsLatestAcceptedInputAndClearsOnPause and ReplacementArtHasSafeMovementMargin. Existing compiler warnings remain.
- Full Unity suite **pending**. Separate copied project launched with `-batchmode -nographics -runTests -testPlatform EditMode` but failed to initialize licensing (IPC refused; com.unity.editor.headless not found). Interactive Verification project unavailable to automation. Do not combine earlier 17/17 results with this revision.
- The local supplemental fixture is preserved at [Phase5BMainSceneChecks.cs.txt](evidence/Phase5BMainSceneChecks.cs.txt), using the existing Phase4LocalMainChecks assembly name and Gameplay reference. The edge fixture uses EffectiveClampPadding while retaining 0.035 drift tolerance and injected neutral input. Target 16:9 framing and actual difficulty menu are still to be inspected at 720p/1080p.

## Echo Grove and perfect guard — 2026-12-27

Windows Unity 6000.7.1f1 TestRunnerApi on the isolated asset-complete project. Selected 1 EditMode, 12 PlayMode and 4 supplemental Main cases. Includes 75 ms boundary, fresh perfect then held chip then reset, duplicate/expired windup, counter and reset, edge contact, pause, rematches, HUD and real replacement attack sprites. No complete song timing sweep or difficulty balance claim for this revision. Running `python Tools/stage_echo.py` with the verified archive folder twice produced 15 identical payloads. All 17 selected cases passed. QHD editor view showed correct floor contact and some cropping of the outer limb at the extreme boundaries.

## Combat feedback checkpoint — 2026-12-27

Windows Unity 6000.7.1f1, isolated asset-complete project, TestRunnerApi. First pass passed 1 EditMode, 17 PlayMode and 3 local Main checks. After held guard and sprite adjustments, reran EditMode and selected PlayMode cases for same-frame priority, pause, scheduled impact and 20 rematches (5/5). All 4 local Main cases passed including both edges, HUD/KO and CombatFeedback. The latter injects guard across two beats, switches to attack, checks SamuraiBlock and SamuraiAttack, triggers SkeletonAttack directly through the view, then checks the disabled player fill at KO. Physical input and visual quality still require playtesting.

## Owner playtest follow-up — 2026-12-27

The owner reports controls generally seem to work, but combat feels like continuous attacks without understandable defense; guard animations do not distinguish success/failure, a hit can deal 2 damage even when blocking, both fighters lack readable attack/action animations, and a small red health-fill segment remains at 0/100 HP. Treat the latter and unclear feedback as owner-reported visual issues, not independently reproduced causes. The owner has not explicitly confirmed sustained physical held input/neutral positioning at both edges; do not upgrade that manual gate on this report alone.

- **BB-015 (combat mechanics review before visual integration):** Existing normal guard uses `blockDamageFactor = 0.2`, so a 10-point incoming hit becomes 2 chip damage. Verify beat window, committed guard duration, reset and real mitigation, and assess a zero-damage well-timed perfect block versus ordinary guard and missed/late defense. Define timing, balance, AI parity, and test expectations before changing mechanics. Present the explicit decision to the owner; do not silently implement a new parry/perfect-block mechanic or change damage. Evaluate whether aggressive AI attack cadence sufficiently allows understandable defensive opportunities; retain the fair one-action-per-beat baseline unless an approved design change is warranted.
- **BB-018–019 (mandatory Phase 5B):** Both fighters must have readable idle/run/attack/guard/hit/KO states and beat-aligned strikes, defensive stance, real successful-block animation/impact and distinctive feedback for actual mitigation (including clearly labeled 2 chip damage if retained), ordinary unguarded/late hit and missed/no-hit outcomes. Teach the guard timing and show why the action succeeded or failed. Only display a perfect-block cue if that mechanic is adopted and actually triggered. No feedback for inputs rejected by the beat system; do not imply an attack was blocked if it was not.
- **BB-021 (mandatory Phase 5B):** Investigate remaining red fill at 0/100 and fix both HUD bars: at 0 HP the *health fill* must be completely empty (including red slivers, caps or minimum-size artifacts); distinguish empty-bar background/frame from health fill. Check 100, 90, 10, 2 and 0 HP, chip/lethal/overkill, both sides, KO, restart, and 720p/1080p. Numeric and graphical HP must agree immediately; decorative damage trail must not leave a misleading remnant at KO.
- **BB-022/023 (Phase 5B/6):** Combat readability, attack cadence and defense teaching must be judged in actual full rounds, not merely a sprite swap; retest both outcomes and rematches, rhythm and accessibility. No new gameplay implementation in this roadmap checkpoint.

**Latest checkpoint (2026-12-27):** Actual Windows Unity 6000.7.1f1 verification of `07f3c48` passed all 18 checked-in and 3 supplemental Main tests (21/21). Both stationary edge checks recorded 0.00000 drift with verified neutral samples; both camera contraction cases passed. All 210 track beats and the 33 ms p95 target passed. Live menu/round and keyboard taps were smoke-tested; sustained physical held-key controls at both edges remain unverified because desktop automation cannot hold keys. Keep that separate manual check open before formally closing Phase 4 and starting Phase 5B. [Final Windows evidence](evidence/PHASE_4_WINDOWS_FINAL_2026-12-27.md).

Historical checkpoints below are retained for traceability and superseded where applicable.

| Test ID | Scope | Required checks | Status |
|---|---|---|---|
| T001 | Baseline | Exact Unity version, packages, C# file list, scene exists and builds; no missing project scripts | Static inventory and fallback compiler passed; normal editor opened Main and entered Play Mode; standalone build pending |
| T002 | Input/movement | Left/right, facing, collision, arena edges, input spam, menu gating | Partial - approach and short D/J inputs observed; held-key edge tests pending |
| T003 | Combat | Hit/miss, guard, damage/health, simultaneous inputs, KO, double KO, both sides | Partial - both dealt damage; guard reduced a hit to 2; enemy victory observed |
| T004 | Round lifecycle | Select track, start, stop, restart repeatedly (20), change song, no lingering actions or movement | Partial - KO, replay Keep Song, full HP/position reset, fresh move history verified once |
| T005 | Timing | Synthetic known beat fixture, scheduler error by FPS, missing/duplicate count, long-track drift, hitch policy, calibration | DSP scheduler implemented; 8 local beat-map timestamp checks pass; quantitative timing pending |
| T006 | AI | Repeatable seeded profiles; legal actions; song changes; reset; prediction accuracy and policy comparisons | Pending |
| T007 | Animation/UI | Action/impact/feedback, both facings, tutorial, resolution and accessibility | Partial - grounded sprites, Start/song menu and damage feedback verified; animation/visual polish pending |
| T008 | Release | Clean Windows build, reproducible setup, license inventory, CI; WebGL only if test passes | Pending |

Record command/date/environment, expected result and observed result for each execution. Runtime failures and incomplete tests are not passes. Baseline audit: `python Tools/baseline_audit.py --root . --output ../work/baseline-audit.json`.

## Baseline evidence (2026-12-25)

- `python -m unittest discover -s Tools -p 'test_baseline_audit.py' -v` — 4/4 passed.
- Static audit above — exit 0, 20 files, 41 dependencies, 13 recognized custom scene script GUIDs, no missing script metadata or media pointers. GUID validation is not Unity import validation.
- `python Tools/compile_static.py --root . --reference-project <matching existing Unity-generated Assembly-CSharp.csproj> --unity-editor-data <Unity 6000.1.13f1 Editor/Data> --output ../work/Assembly-CSharp.Baseline.dll` — exit 0, 20 project scripts and 289 previously generated Unity reference assemblies; six warnings (serialized fields reported unassigned, unused fields). No editor source generation/scene import/build/playtest performed.
- Unity batchmode (`-batchmode -nographics -quit -projectPath <isolated copy> -logFile <baseline log>`) — exit 199, IPC license connection timeout. No project compilation/playtest occurred in editor. Restore normal-session Unity Hub access before claiming T001 passes.


## Live repair evidence (2026-12-25, Unity 6000.1.13f1 DX12)

1. Opened Main scene (initially Untitled/blue), selected existing local 8 Bit Music entry. Baseline enemy approached and player HP dropped to 90.
2. After lifecycle repair, Unity recompilation showed 0 errors / 2 unused serialized-field warnings. Attack and block both logged. Enemy won at 0 player HP. Play Again -> Keep Song restored 100/100 for both, positions reset. Next attack history was exactly "attack" rather than previous round "block, attack"; guarded enemy lost 2 HP.
3. After movement/facing correction, repeated D/J taps: player HP 60, enemy HP 66, 4 attack records; no runtime errors; separate fighter positions observed.
4. After scene corrections, Start -> song list -> 8 Bit Music -> grounded fight verified, repeated D/J taps yielded player 80 HP and enemy 76 HP; 0 runtime errors shown. Unity left at start menu in Play Mode. Key holding not available in UI automation.
5. Ran python -m unittest discover -s Tools -p 'test_*.py' -v: 8/8 passed; scene menu attachment/activation, shared ground height and existing beat timestamp validation are static checks.
6. Post-fix baseline audit PASS. Fallback compilation PASS, 20 scripts, 289 references, 4 warnings. Diff reviewed; no full build or comprehensive Play Mode automated test.

These are smoke tests, not proof of exact timing, AI fairness, all songs, all movement cases or release quality.

## Phase 2 automated checkpoint

The Unity Test Framework suite lives in `Assets/Tests`. In Unity 6000.1.13f1, open **Window → General → Test Runner**. Run **Edit Mode → Run All**, then **Play Mode → Run All**. The Play Mode fixture creates its own fighters, UI panels and silent audio clips in memory. Running these tests does not require restoring the prototype tracks or opening Main.

| Mode | Checks | Status |
|---|---|---|
| Edit Mode | Lethal damage sends one KO notification per life. Full heal permits a new KO. | Pending Unity execution |
| Play Mode | Both KO outcomes over twenty rematches, clean health, positions and action history, no stale hitboxes or buffered guard | Pending Unity execution |
| Play Mode | Guard takes priority for same-frame input, latest input wins across frames, consumed input stays consumed, guard clears on reset | Pending Unity execution |
| Play Mode | Repeated player movement into both arena edges and into the opponent from both sides, mirrored attack origin and physics-trigger damage | Pending Unity execution |
| Play Mode | Song change loads a new clip and beat map, a real scheduled beat consumes input, and natural track end reports a draw | Pending Unity execution |

- Cloud checkout baseline and post-change static suite: `python -m unittest discover -s Tools -p 'test_*.py' -v` (8/8 passed).
- The Cloud checkout has no Unity 6000.1.13f1 editor. Unity compilation and test execution need the matching editor. The Main-scene smoke test still needs the authorized local development assets documented in REPOSITORY_TRANSFER.md.
- Remaining Phase 2 verification includes the Main scene, actual keyboard controls, and the reactive opponent's movement teardown during a slide.

## Phase 3 timing checkpoint

| Check | Result |
|---|---|
| `python -m unittest discover -s Tools -p 'test_*.py' -v` with analyzer dependencies | 10/10 passed. Synthetic analyzer fixtures detected 96, 120 and 150 BPM pulse trains within 3 BPM and under 40 ms p95 phase error. Silence was rejected. |
| `python Tools/baseline_audit.py --root . --output <audit path>` | Passed static inventory. Three Main audio and beat-map GUID pairs resolved, and FFprobe confirmed 36 seconds of Vorbis audio per file. |
| `dotnet run --project Tools/TimingCheck -- Assets/Songs/Phase3/*.json` | The Cloud .NET CLI could not create its first-run mutex. Compiled the same C# sources with the .NET 8.0.428 SDK's Roslyn compiler and ran the resulting executable with `dotnet exec`. Clock assertions passed. |
| Synthetic scheduler run | Three 360-beat grids at 30, 60 and 120 FPS had zero skipped or duplicate beats. Variable-interval hitch dispatched 9 of 12 beats with 3 explicit skips and zero duplicates. |
| Three original maps at simulated 60 FPS | Slate Circuit 51/51, p95 15.993 ms. Copper Current 72/72, p95 15.403 ms. Static Relay 87/87, p95 15.835 ms. Zero duplicates and skips across all three. |
| Unity 60 FPS full-track timing, physics impact, pause, and Main scene | Pending Unity 6000.1.13f1 and scene assets. See [Rhythm timing](RHYTHM_TIMING.md) for the reproducible tests. |

## Pre-Phase 4 review

- Reviewed the Phase 2 and 3 Cloud changes against source snapshot `8d2fbc6` and checked the project path recorded by the owner. The Cloud branch declares Unity 6000.1.13f1 and the player bundle version remains 1.0. The separate Windows development copy was documented on GitHub at `c1f21e8` as migrated to Unity 6000.7.1f1. That handoff records a rebuilt gameplay assembly and leaves the post-upgrade playtest open. GitHub main contains the handoff notes. The Cloud Phase 2/3 gameplay commits remain on the local phase branches.
- The scene contract regression initially found six button bindings whose serialized type still named `Assembly-CSharp`. Updated them to `BeatBrawler.Gameplay` and checked the five target methods across the six buttons. This verifies the serialized data. Button behavior still needs an editor run.
- Eleven Python tests passed. The C# timing simulation compiled the checked-in scheduler and map classes and dispatched all 210 soundtrack beats at simulated 60 FPS with zero skips or duplicates and per-track p95 delay of 15.4–16.0 ms. The intentional hitch reported three skips and no duplicates. Git LFS integrity and full FFmpeg decode passed for all three 36-second tracks.
- **Gate remains open.** The Cloud environment lacks Unity and the asset-complete Main scene. The available checks cover source, serialized references, audio files and simulated timing. They do not cover editor import, the button flow, actual DSP and physics impact timing, the contact/pushing report in BB-013, movement and facing, or twenty live rematches. Verify the combined revision in the licensed Windows editor before beginning Phase 4.

## Cloud editor setup follow-up

- Sky connected to the Linux Cloud desktop. The owner's Windows Unity session was outside that desktop.
- Extracted the official Unity 6000.1.13f1 managed assemblies, Unity UI and TextMesh Pro sources, and Unity Test Framework 1.5.1 from the Linux installer. Roslyn compiled all 22 gameplay sources and both the Edit Mode and Play Mode test assemblies against those components. The gameplay compilation reported four existing field warnings, including two inspector-assigned fields. This check did not open the project or execute Unity tests.
- The installer transfer stopped before the native Unity executable was extracted. The Cloud workspace still lacked a local Unity license and the asset-complete scene. The Unity runtime gate remains open. The Windows handoff ZIP contains the changed code, scene, tests, and three materialized original tracks for application to a copy of the existing licensed project.

## Windows runtime acceptance - 2026-12-26

Integrated Codex checkpoint `267987e7542ed01b9b0c4c83a94e660a889b4735` into the asset-complete local development copy while preserving Unity 6000.7.1f1 (6.7 LTS) and URP 17.7.0. Reapplied all 13 sprite material references to the updated Main scene. All three original Phase 3 OGG files were materialized and verified against their LFS SHA-256 pointers.

- Unity editor compilation succeeded; 0 errors, 5 warnings (including legacy input and unused fields).
- Edit Mode: 1/1 pass (KO notification and health reset).
- Play Mode: 9/9 pass in 111.334 seconds. Coverage: held movement and bounds, attacks facing either way, one action per input, guard arbitration, paused count-in, scheduled beat/physics timing, all three actual soundtrack runs, switching tracks and natural draw, twenty rematches and both winners. No skipped/duplicate beats in normal track tests.
- Actual playback at 60 FPS: Slate Circuit (51 beats, p95 20.39 ms, max 20.68 ms); Copper Current (72 beats, p95 20.53 ms, max 21.26 ms); Static Relay (87 beats, p95 20.24 ms, max 21.26 ms). All below the 33 ms p95 gate. Single scheduled beat and physics impact delay test both measured 13.33 ms.
- Python: 9 passed, 2 skipped (audio-analysis dependencies unavailable locally); Codex reported 11/11 on its environment. Standalone scheduling harness reproduced on installed .NET 11 using identical checked-in C# sources; .NET 8 reference packs unavailable locally. 210/210 scheduled beats, no normal skips or duplicates; p95 15.403/15.993/15.835 ms; intentional hitch skipped 3 beats with no duplicates.
- Live Main: rendering, Start, three-track menu, Slate Circuit, Escape pause/resume, guard input logged, enemy approach/damage/KO, Play Again > Change Song > Copper Current, full health and spawn reset. Zero console errors in this session. Enemy remained near the player without visibly pushing them to the edge in this limited run. BB-013 remains open for reactive-opponent contact/edge stress; BB-014–016 remain design backlog. Actual keyboard taps do not substitute for the passing automated action assertions.
- Standalone executable and clean-clone asset-complete imports are not verified. Existing uncleared local prototype art remains excluded from GitHub. Raw Unity logs/results retained locally, not published.
- Phase 1 recovery and Phase 2/3 automated runtime gates verified. Phase 4 adaptive opponent implementation/evaluation is not present in Codex checkpoint; begin with contact regression and combat semantics, then seeded policy comparisons. No Phase 4 completion claim.

## Phase 4 checks

| Check | Observed result |
|---|---|
| Python suite and static audit | 11/11 passed. Audit found no missing script metadata or unmaterialized LFS assets. |
| .NET AI benchmark, see [AI benchmark](AI_BENCHMARK.md) | Behavior, fairness and geometry assertions passed. Two identical executions produced the same JSON. 5,760 simulated matches and 25,600 prediction trials recorded. |
| Fallback C# compile | 25 gameplay sources and both test assemblies compiled with Roslyn against Unity 6000.1.13f1 and the previously extracted UI/test assemblies. This is a source compatibility check against older references. |
| Unity 6000.7.1f1 Edit Mode and Play Mode | Pending on the Phase 4 branch. Windows baseline: 10 previously passing tests. Added two parameterized reactive contact cases and a causal observation and track-reset case. Verify full suite plus sustained Main contact at each edge. |


## Phase 5B preparation

- Source parity check passed for Assets, Packages and ProjectSettings between `41c9ebc` and `9eda4f4`. The verified 10-test Windows baseline is still the Phase 2/3 suite. No Phase 4 Windows export or adaptive-contact recording was accessible.
- `python Tools/stage_phase5b_art.py --output <new directory outside Unity>` verified all source hashes and ZIP files. Two independent staging directories matched byte-for-byte. A tampered archive and an occupied output directory were rejected. The 11 Python tests and static Unity audit passed. The unchanged Phase 4 standalone benchmark reproduced the recorded JSON.
- Windows Phase 4 evidence and Phase 5B editor checks are tracked in [Phase 5B status](PHASE_5B_STATUS.md).

## Windows Phase 4 verification — 2026-12-27 (failed gate)

Tested commit `41c9ebc4233baa8786cdfc03848d3b2c3ec68c00` on Windows Unity 6000.7.1f1 in the asset-complete development copy. Before running, verified 104 tracked gameplay/test/scene/settings/package files against GitHub; unchanged checked-in tests. Executed both test assemblies through Unity's TestRunnerApi in the signed-in editor, with a temporary editor-only launcher. **Edit Mode: 1/1 passed; Play Mode: 9/12 passed, 3 failed; total 10/13.** Both reactive approach contact cases (-1, +1) passed; causal observation/track reset failed. Play Mode run duration 115.545 s.

| Failed test | Actual assertion | Location |
|---|---|---|
| HeldMovementRespectsBoundsAndAttackHitsWhenFacingEitherWay | Expected facing +1, was -1 | MatchTests.cs:316 (called at 139) |
| SupportedTrackCompletesAt60Fps (slate-circuit) | Expected 51 beat IDs, got 50 | MatchTests.cs:300 |
| DecisionUsesOnlyCompletedOlderActionsAndClearsOnTrackChange | Expected 0.3333333333 ±0.0001, was 0 | ReactiveContactTests.cs:86 |

Full per-case outcome, failure messages, sanitized stack traces and original export SHA-256 hashes: [Windows test evidence](evidence/PHASE_4_WINDOWS_2026-12-27.json). Raw NUnit XML exports remain local; report is extracted from authentic XML, not fabricated XML. Main scene sustained edge playtest remains unperformed; no visual integration acceptance claim. **Gate remains closed**: diagnose failures, preserve preexisting assertions and fair/timing semantics, rerun full 13-case suite on Windows and verify Main at both arena edges before starting runtime art integration. Investigate whether Slate Circuit is a timing hitch/environment flake or reproducible regression; do not simply relax the expected count. Codex medium reasoning for fixes, ChatGPT for Windows verification.

## Owner playtest verification extensions — BB-017–020

| ID | Required regression or manual check | Phase / status |
|---|---|---|
| T003a | Both fighters: authoritative HP and visible numeric/bar HP agree at spawn, repeated nonlethal hits (20→10), guard chip, exact lethal hit (10→0), overkill, one KO, disabled actions, restart; verify both winners. Diagnose apparent enemy KO at 10 rather than assuming root cause. | Phase 4 repair, open |
| T007a | Both fighters: idle/run/attack/guard/hit/KO clips, slash contact visual aligned with actual committed strike, both facing directions, hit vs miss, no damage from animation events. Record live clips or safe staging screenshots. | Phase 5B, open |
| T007b | Committed guard stance and actual defended hit show appropriate text/shape and chip damage; unguarded hit and miss distinguished; no false perfect parry or buffered/rejected action cue, feedback clears after reset. | Phase 5B, open |
| T007c | Feet visibly align with ground in idle/move/guard/hit recovery, both sides and arena edges, 1280×720 and 1920×1080, after rematches; collision bounds unaffected by cosmetic correction. | Phase 5B, open (reopened BB-012) |

Phase 6 test matrix must include these alongside the earlier Windows test gate, three-track timing, contact, both winners and 20 rematches.

## Windows repair checkpoint for the Phase 4 gate

| Case | Change and evidence |
|---|---|
| Held movement and both-facing hits | The old offset calculation combined world bounds from the previous physics step with the fighter's already moved Transform. Repeated same-frame steps could cross the opponent. Contact now uses local body offsets for the shapes in Main and the movement fixture. Facing reads the authoritative movement positions and refreshes at attack commitment. The original bounds, facing, and damage assertions remain. |
| Slate Circuit at 60 FPS | The old export contained a count but no missing ID or frame sample. The schedule has 51 beats, its last beat is at 32.496 s of 36 s, and its shortest interval is 0.615 s. An injected hitch in the standalone check coalesced exactly one beat as designed. The Windows trial now reports missing IDs, skipped IDs and the largest DSP frame gap. It allows one fresh trial only if a frame spanning both deadlines accounts for every missing ID. A passing trial must still deliver every ID, with zero skips or duplicates and p95 at most 33 ms. DSP scheduling and combat dispatch are unchanged. The original Windows cause remains unconfirmed. |
| Causal decision and song reset | The reactive enemy requires a brain. On an active object, Unity can awaken the required brain while its requested fighter is still being added. The brain now resolves the fighter when processing the beat instead of keeping the Awake result. Existing causality and reset assertions remain. |
| BB-017 HP, KO and time up | Reviewed both Main health bindings. Health event data now updates both HUD values, KO accepts a registered fighter only at zero HP, and the damage popup shows signed damage actually removed. Unequal track-end decisions say Time Up. Added two parameterized HUD/KO cases and one positive-HP timeout case. Exact hit, overkill, guard chip, nonlethal damage, restart and both winners have regression coverage. The owner's original playtest scenario has not been independently reproduced. |

Cloud checks passed with 11 Python tests, static audit, Git LFS check, and standalone timing assertions with the same timing output as the baseline. Roslyn compiled 25 gameplay sources and both test assemblies against the available Unity 6000.1.13f1 reference set. The revised suite expects 16 cases on Windows Unity 6000.7.1f1. Record the full run, all three soundtrack results, and the manual Main checks for both edges and apparent KO before accepting Phase 4.

## Windows repair rerun — 2026-12-27

Tested gameplay repair `eb3a1cc6d4e8bd71b6abd077ea32da26b3e51acf` on Unity 6000.7.1f1. Verified 104 tracked gameplay, test, scene, package and settings files before import. Existing checked-in suite **16/16 passed** (Edit Mode 1/1; Play Mode 15/15, 117.144 s). All three previously failing regressions and the three new health/timeout cases passed. The timing threshold remains p95 <=33 ms; all three tracks passed on the first trial.

| Track | Beats | p95 | Missing / skipped / duplicate |
|---|---:|---:|---|
| Slate Circuit | 51 | 20.39 ms | 0 / 0 / 0 |
| Copper Current | 72 | 20.53 ms | 0 / 0 / 0 |
| Static Relay | 87 | 20.24 ms | 0 / 0 / 0 |

Supplemental temporary Main-scene assembly, using actual scene assets, programmatic placement and production methods (not a manual keyboard playtest): 2/3 passed. Actual health HUD showed enemy alive at 10 HP, KO at zero, correct full-health restart and both winners. Left-edge adaptive approach passed over nine seconds, min gap 1.4 units, max player drift 0. Right-edge case failed stationary-player displacement: 0.089758873 units vs tolerance 0.035, at 0.678 s test duration. This does not establish the cause or prove repeated enemy pushing. The original fixture is retained; a focused rerun adds logs of player/rigidbody, enemy, beat, camera bounds and input before failure without loosening assertions. Phase 4 checked-in regressions pass; **Main-scene acceptance gate still open** pending diagnostic follow-up. No art integration or code changes in this evidence commit. Report: [Windows repair test evidence](evidence/PHASE_4_WINDOWS_REPAIR_2026-12-27.json) (extracted case summary, sanitized stacks and original XML SHA-256). Raw XML retained locally.

## Presentation quality verification extensions (BB-021–023)

- **T007d — HUD:** both bars are mirrored/anchored, display authoritative current/max values, immediate fill/KO and reset agree, low-health and damage cues legible independent of color, no obscuring delayed trail. Verify exact hit/guard/zero and 720p/1080p.
- **T007e — Whole-game presentation:** before/after screenshots and full match including menu/track selection, count-in, actual beat/attack/guard/hit/KO, both facings, grounded feet, pause, results and replay. Check consistent asset scale, readability, contrast and no clipping; report actual user-facing defects and resolve release-blocking items. Phase 5B.
- **T008a — Phase 6 polish gate:** retest full Unity suite and actual soundtrack p95, both edge cases, all actions and both winners/20 rematches, keyboard usability, accessibility/volume/reduced-flash options where implemented, performance and clean Windows executable; validate only adopted optional refinements. No gameplay claims without recorded evidence.

## Phase 4 right-edge repair and Windows handoff

| Evidence | Result |
|---|---|
| Recorded Windows run on `eb3a1cc` | 16/16 checked-in tests passed. The supplemental Main health and left-edge cases passed. The right-edge case displaced the idle player by 0.089758873 units against a 0.035 limit. |
| Confirmed movement defect | `MoveHorizontally(0, dt)` used an absolute clamp against the current camera range, then wrote any correction directly to the player's Transform. A viewport contraction could therefore move the player with no input. |
| Controlled before-and-after execution | Ran the tracked player movement method with Unity stand-ins and a camera aspect change from 16:9 by −0.05 at orthographic size 5. Starting 0.15 units inside either edge, the old code displaced the player by 0.100000 units on each side. The repair produced 0.000000 drift, blocked outward motion, and allowed normal inward movement. This was a headless reproduction of the defect. |
| Attribution of the original Windows displacement | The failure occurred early in the test while Main normally uses a two-second count-in before Slate Circuit's first beat at 1.253878 s into the clip. Both fighter bodies are kinematic and full kinematic contacts are disabled. A beat-driven push is unlikely. The Windows export does not contain the camera bounds, input or body positions needed to confirm the specific trigger. |
| Cloud post-change checks | 11 Python tests, static Unity audit and Git LFS check passed. AI benchmark and rhythm timing JSON exactly matched their earlier runs. Roslyn compiled gameplay, both test assemblies and the supplemental diagnostic against the available Unity 6000.1.13f1 references. |

### Windows rerun

1. Run the **18 checked-in Edit Mode and Play Mode cases** in Windows Unity 6000.7.1f1. Keep the original 16 and both new `CameraContractionDoesNotMoveAStationaryFighter` cases. All 210 track beat IDs and the 33 ms p95 target still apply.
2. Run the [supplemental Main diagnostics](evidence/Phase4MainSceneChecks-diagnostic.cs.txt) in the asset-complete local project. Verify actual HUD/KO and both sides of `AdaptiveContactAtMainEdge`. The existing **0.035** stationary drift and overlap limits remain. Export results and include `EDGE setup`, `MAIN edge`, and any `EDGE drift` or `EDGE preceding frame` lines. The diagnostic now retains the last eight rendered-frame samples to capture transient input and viewport changes.
3. In Main, hold neutral near each edge during adaptive approach, then move away and rematch. Record observed input, drift, separation, and replay behavior in the test report.

Unity assets and scene configuration stay at the Phase 5A baseline until this gate passes. Phase 5B includes the full BB-018–022 overhaul after acceptance.

## Windows EDGE diagnostic rerun — 2026-12-27 (pre-final repair)

The delayed local diagnostic rerun executed against the previously synchronized gameplay commit `eb3a1cc6d4e8bd71b6abd077ea32da26b3e51acf`, **not** the newer camera-contraction repair `cb2b82e`. Actual HUD/KO passed; both edge checks failed their stationary-drift threshold. Exact exported Console lines:

```text
EDGE setup side=-1 player=-8.2389 enemy=-5.4389 camera=0.0000 aspect=1.7778 boundsPadding=0.5000 beat=-1 input=0
EDGE drift side=-1 initial=-8.2389 player=-8.1149 playerRB=-8.1149 enemy=-6.8389 enemyRB=-6.8389 gap=1.2760 beat=5 camera=0.0000 aspect=1.7778 rightLimit=8.3889 input=1
EDGE setup side=1 player=8.2389 enemy=5.4389 camera=0.0000 aspect=1.7778 boundsPadding=0.5000 beat=-1 input=0
EDGE drift side=1 initial=8.2389 player=8.1358 playerRB=8.1358 enemy=5.4389 enemyRB=5.4389 gap=2.6969 beat=-1 camera=0.0000 aspect=1.7778 rightLimit=8.3889 input=-1
```

Crucial observation: at both sampled drift frames, Horizontal input is nonzero (left input=1, right input=-1). The right displacement occurs before the first beat (beat=-1); enemy position remains unchanged at 5.4389; camera and aspect unchanged from setup. Player Transform and Rigidbody agree. At the left, positive input corresponds to inward motion; at the right negative input corresponds to inward motion. These rerun results are **not valid neutral-input evidence of an enemy push**; input was present, but source of input and original historical failure remain unconfirmed. This does not disprove the separately reproduced camera-clamp defect or validate its repair. Retest the latest revision with verified neutral input continuously, distinguish contaminated tests from gameplay failures, and maintain the original 0.035 tolerance. Full per-case diagnostic export summary with exact lines and raw XML hash: [EDGE evidence](evidence/PHASE_4_WINDOWS_EDGE_DIAGNOSTIC_2026-12-27.json). Latest 18-case + Main suite is still unverified.

## Neutral-input edge fixture

The uploaded trace explains the diagnostic rerun. With unchanged camera center and aspect, the left player moved inward by about 0.1240 units with raw input `+1`. The right player moved inward by about 0.1031 with raw input `-1`. At the right edge the enemy was still at its starting position and the clock was still at beat `-1`. The trace does not identify the physical input device or establish the cause of the earlier run without diagnostic samples. The camera-contraction defect remains a separate regression. [Recorded Windows trace](evidence/PHASE_4_WINDOWS_EDGE_DIAGNOSTIC_2026-12-27.json)

The supplemental edge fixture now supplies zero horizontal, attack and guard input to the Main player for the duration of each case. It verifies that the production Update consumed this source and restores live input in `finally`. Raw input is still sampled for comparison. Physics, AI, beat dispatch, the approach requirement and the **0.035** drift and overlap tolerances remain part of the check. The mirrored viewport fixtures also use neutral input and sample a live controller Update.

Use the [updated supplemental diagnostic](evidence/Phase4MainSceneChecks-diagnostic.cs.txt) in the temporary Unity test assembly named `Phase4LocalMainChecks`. Run all 18 checked-in tests and the three supplemental Main cases on Unity 6000.7.1f1. Export `MAIN edge` lines with a nonzero `neutralSamples` count and any drift trace. Keep the separate live-controls check near both edges to verify real hardware input.

Cloud verification compiled the gameplay and both test assemblies plus the supplemental test against the available Unity references. A headless controller replay supplied nonzero raw axes, held position through 60 injected neutral Updates on each side, and moved again after restoring the live source. All 11 Python tests passed. Windows runtime verification remains pending.


## Phase 5G.1 grounding regression

Windows Unity 6000.7.1f1, asset-complete local Main at 1080p. Baseline three added tests failed: 15/16 repeated moving jumps never rose; the controlled +0.75 elevated starting body landed at -1.650 instead of -2.400 (first fighter). The precise input sequence behind the owner's floating report is unconfirmed. After the shared spawn-ground/synchronized coordinate repair, all 16 moving jumps reached -0.2522 and landed at -2.4000, with Transform and Rigidbody agreeing to 0.002. Both fighters also recovered from an injected elevation; simultaneous moving player/AI jumps with pause/resume/rematch passed at requested 30 and 120 FPS caps. Existing KO, hit/guard, jump evasion, contact, edge, and rematch checks passed. Rigidbody interpolation is disabled to avoid competing pose writers; check visual smoothness in owner playtest.

Final targeted run: **1/1 EditMode, 40/40 PlayMode, 21/21 supplemental Main = 62/62**. Six `SupportedTrackCompletesAt60Fps` long cases were excluded from the final filtered run; two short tracks passed before intentionally stopping the initial full rerun. Do not claim full timing acceptance. Full suite, physical Space holds/taps, edge/crossover and visual acceptance remain at 5G.8. The Main repeated-attack probes still produced player/enemy HP 70/0 after 16 taps at target gaps 1.15 and 2.35; the combat issue is not fixed in this patch.

Re-run the [supplemental Main test source](evidence/Phase5BMainSceneChecks.cs.txt) in `Phase4LocalMainChecks`; install fixture in the asset-complete copy as before. [Run summary and source XML hashes](evidence/PHASE_5G1_WINDOWS_2026-12-28.json).


## Phase 5G.2 combat and adaptive AI

Normal-strike rules now require one full recovery beat after a strike (Easy rival: two); legal guard and footwork remain available. Normal rival decisions prepare up to 180 ms before the beat (at least 75 ms scheduled lead remaining or no strike), and execute only on that exact beat; tutorial retains its instructional full-beat warning. A late/hitched plan cannot create an untelegraphed strike. Approach slides track visible current opponent position within the existing travel budget. Standard/Hard use completed attack history to guard predicted strikes, counter observed recovery and choose whether to cover their own recovery; the 10/2/0 damage and 75 ms perfect block rules and actual hit envelopes remain unchanged. Standard precision cadence is three beats, Hard two, plus the existing timed window and observable pressure. The J binding is unchanged.

Windows targeted 1/1 EditMode, 41/41 PlayMode (six soundtrack sweeps excluded), 24/24 supplemental Main = 66/66. Prior Standard pursuit probes 70/0 HP after 16 taps now both 0/80, with 20 timed attempts, 10 legal player strikes and 10 rival strikes. Standard/Hard retreat-bait probes ended 0/80 and 0/90; measured maximum warning lead 178/176 ms. The 36-second timing-aware Standard profile on a full track logged 26 perfect-guarded strike beats, 22 player strikes and 100/68 HP; not a complete match win. 30-seed offline proxy: Easy/Standard/Hard AI HP-lead counts against spam 0/30, 30/30, 30/30; all tiers had increasing legal strike rates. Full human and cross-content acceptance remains at 5G.8.

The initial focused Main run passed 5/7 but failed both tutorial counters because buffering a legal future strike was rejected while the previous guard was still active. The repair distinguishes future-beat recovery eligibility from action availability at commitment. Both complete tutorial routes and the revised PlayMode guard-to-strike test now pass. Geometry-only checks explicitly commit synthetic spaced beats; thresholds remain unchanged. Benchmark was updated from the older full-beat windup proxy to same-beat commitment and shared recovery, including raw player attempts vs legal strikes. It is a simplified policy proxy, not actual win-rate proof or evidence of neural learning.

Repeat the checked-in PlayMode suite excluding only `SupportedTrackCompletesAt60Fps` for this focused run, one EditMode check, plus the [supplemental Main fixture](evidence/Phase5BMainSceneChecks.cs.txt) in `Phase4LocalMainChecks`. [Windows test summary and XML hashes](evidence/PHASE_5G2_WINDOWS_2026-12-28.json), [seeded benchmark CSV](evidence/PHASE_5G2_CADENCE_PROXY_2026-12-28.csv). Full suite, physical controls, all songs/roles/maps/difficulties and visual/human fairness remain the combined gate.


## Phase 5G.3 heavy attack

H hold through a legal beat to charge; release H in the green 200 ms lead window for either of the next two beats. One beat charge deals 16 damage; two beats deal 22 (base normal 10); chip 3/4 with 20% block, perfect 0. Rooted and unable to jump/strike/guard while charging; K cancels and can queue guard. Off-window release, unguarded contact, second-beat timeout, pause and round stop cancel; a fresh hold is required. Both fighters share hitbox envelope, active duration 120 ms and two full recovery beats after release. Standard/Hard Adaptive only choose a charge when predicted guard >= .45 and a legal strike is planned (at most once per nine beats; Standard one beat, Hard two); no live input read. Existing sprite poses are reused with distinct brace/lean, visible charge/ready/heavy labels and original non-musical charge/swing/cancel sound effects. Tutorial now has eight steps and requires a confirmed heavy contact after counter.

Windows Unity 6000.7.1f1: first targeted run 1 EditMode + 44 PlayMode + 24 Main = 69/69; after correcting tutorial counter and adding defense/timeout/adaptive charge cases, 1 EditMode + 46 PlayMode + 4 focused Main = 51/51. Across both runs, 72 distinct targeted cases passed (1 EditMode, 46 PlayMode, 25 Main); six long soundtrack sweeps remain excluded. Actual adaptive guard-heavy probe: rival started at beat 1, released at beat 2, player HP 97. Both real tutorial paths completed; 1080p charge and release captures and corrected 8/8 lesson label reviewed. Cadence and lesson CLI benchmark passed (old charge probe explicitly historical); Python 9 passed, 2 asset-dependent skips in review copy. Physical keyboard/mouse/audio, remaining heavy balance and integrated content acceptance remain at 5G.8.

See [5G.3 verification summary](evidence/Phase5G3HeavyVerification.md). The remaining 5G.3 checklist includes K/jump physical priority, full-song/difficulty balance, heavy whiff/edge/crossover and reduced-effects/audio/720p review; retain at 5G.8.

### Phase 5G.4 targeted verification (Windows)

Unity 6000.7.1f1: 1/1 EditMode, 46/46 PlayMode and 8/8 supplemental Main checks passed. Both real tutorial sides and new `SimplifiedMenuKeyboardPointerAndFullTrackRoutes` passed. 1080p rendered title, guide and both map setup snapshots reviewed; 720p and physical keyboard/mouse remain in the acceptance gate. See `docs/evidence/Phase5G4MenuVerification.md`.

### Phase 5G.5 targeted Windows verification

Unity 6000.7.1f1 6/6 supplemental Main cases passed: MapSurfaceAndVisualFighterSelection (36 combinations), EveryStageAndSideSupportsBothSongLengthsAndRematch, MenuPresentationAttachedAndRoutes, RepeatedMovingJumpsReturnToSpawnGround both sides, SimplifiedMenuKeyboardPointerAndFullTrackRoutes. 1080p floor/chooser screenshots reviewed. Physical input, 720p and full regression deferred to 5G.8.

### Phase 5G.6 targeted Windows verification

Unity 6000.7.1f1: 1/1 EditMode + 48/48 PlayMode + 7/7 supplemental Main = 56/56. Six long one-shot soundtrack tests excluded. Main used real full-track PCM construction and checked each sample seam; live repeats used temporary shortened four-beat regions, not full authored periods. Offline real-map cyclic-clock probes exercised 2,160 unique beats in three simulated cycles per track plus multi-cycle hitch/pause. HUD and KO result observed at 1080p. Full-length live loops/listening, 720p/physical acceptance and same-step reciprocal lethal hit handling remain open. See `docs/evidence/Phase5G6LoopVerification.md`.


### Phase 5G.7 damage and reciprocal-contact verification

5G.7 implemented: recipient-anchored, role-labelled actual HP deltas, distinct normal/held/perfect feedback, bounded and separated marker layout, and same-physics-step contact batching for reciprocal lethal draws (sequential KO still wins). Existing sprites and impact sound assets retained; recoil and landing pose tuned. Windows Unity 6000.7.1f1: 1 EditMode + 51 PlayMode + 8 supplemental Main = 60/60, then 2/2 focused Main checks after the final label/capture edit (61 distinct passing cases). 1080p hit, block, perfect, overkill and zero HP captures inspected. Full hardware, 720p, animation/audio feel and six long standalone soundtrack sweeps remain open at 5G.8.

See [5G.7 evidence](evidence/Phase5G7ImpactVerification.md). Keep the 5G.7 acceptance checklist open until integrated owner review; no full-length listening or new authored animation sheets are claimed.


### Phase 5G.7a heavy-control comparison

5G.7a experimental implementation: ordinary fights can opt into J tap/hold via Escape → Next fight → Restart; no mid-round remap, no persistent preference, and tutorial/default still use J/H. A tap must start and release in the same 200 ms window; holds reach 120 ms before charge can reserve a beat, then release in the next two beat windows under unchanged heavy rules. The 1,620-case deterministic comparison (40/80/110 ms press durations, 10–200 ms leads, 30/60/120 FPS, all three tempos) accepted 1,569 separate-control taps (96.9%) vs 930 unified (57.4%); zero accidental charges in the sampled grid; accepted unified taps classified 64–70 ms later on average, but both hit on the same scheduled beat. Six real Unity synthetic-track trials at 95.703/120/151.999 BPM landed 10 light and 16 heavy damage on the same beats in both modes. Recommend retaining J/H as default because the tap/hold prototype misses roughly 41% of baseline-accepted taps in this grid. Owner physical A/B preference and whether to remove or retain the test setting remain at 5G.8; do not change the default without approval. Windows Unity 6000.7.1f1 targeted 1 EditMode + 62 PlayMode + 10 supplemental Main = 73/73; six long standalone soundtrack sweeps excluded. Main tested selection, no live remap, restart, tutorial/default isolation and exit back to normal, plus existing regression cases. 1080p selected and active pause captures inspected.

See [5G.7a evidence](evidence/Phase5G7aAttackControlComparison.md). Physical gameplay and subjective acceptance remain pending. Do not equate a synthetic acceptance grid with a measured human error rate.


### Phase 5G.7b all-menu theme and rhythm onboarding

5G.7b implemented: original angular navy/mint/gold menu theme with shared panel, button and focus treatment across title, guide, setup, chooser, pause, tutorial completion and KO results. Existing map/fighter art, routes, controls and soundtrack assets remain intact. The guide includes three labelled examples drawn by the same rhythm meter as the real HUD, green/gold input explanation, guard damage, recovery and charge instructions; default J/H remains unchanged. Main pause now uses shared keyboard/pointer navigation and adjustable music/effects sliders; settings, reduced motion, coaching and next-round experimental control toggle retained. Windows Unity 6000.7.1f1: 1 EditMode + 62 PlayMode + 11 supplemental Main = 74/74 targeted tests; six long standalone soundtrack sweeps excluded. Fresh 1080p title, guide, setup, chooser, pause, victory and tutorial completion captures inspected. Physical input, 720p, novice comprehension and full owner acceptance remain at 5G.8.

New supplemental Main case `MenuThemeLayoutsAndPauseKeyboardPointer`: title, guide, chooser, pause action bounds, volume keyboard and drag clamp, motion/coaching toggle, resume, restart, setup and tutorial return; restores settings in finally. See [5G.7b evidence](evidence/Phase5G7bMenuVerification.md). Keep physical and 720p checklist open.


### Phase 5G.8 unfiltered baseline (2026-12-29)

5G.8 unfiltered Windows baseline: 101/101 Unity 6000.7.1f1 cases (1 EditMode, 68 PlayMode, 32 supplemental Main), no failures/skips/inconclusive. All six standalone full-duration sweeps dispatched 967/967 unique beats, no reported skips; live p95 20.24–20.53 ms, worst single dispatch 41.58 ms (Prism Drive). Voltage Rush observed a 362.67 ms DSP frame gap without missing a beat; no timing gate relaxed. Deterministic CLI all six maps p95 15.403–16.015 ms, no duplicate/skipped beats at 60 FPS; cadence benchmark passed. Python 9 passed, 2 dependency-gated skips (librosa unavailable). Main verified both edge/facing/ground profiles, 16 moving jumps returning to -2.4000 and peak -0.2522, both Standard spam probes ending player/rival HP 0/80, both retreat probes 0/80 and 0/90, and timing-aware profile 36/0. All map/fighter/full-song/difficulty launch combinations and existing menu, training, heavy, block, KO and shortened loop regressions passed. At the baseline checkpoint, owner physical input, 720p/rendered result variants, settings persistence follow-up, full audible repeat/mix and heavy-control approval remained open.

[Detailed evidence](evidence/Phase5G8Verification.md). The later 5G decisions supersede historical charge-disabled and Time Up expectations; keep the outstanding physical checklist and all exit gates open.


### Phase 5G.8 focused capture, settings and build follow-up

**5G.8 follow-up checkpoint (2026-12-29):** 9/9 focused supplemental Main cases at 1280×720 and 1/1 at 1920×1080 passed, including new `SettingsPersistenceAndAllResultRoutes`. Combined with the unfiltered baseline: 102 distinct Unity cases, 111 passing executions, zero failures. Settings save/restore and restart, victory/defeat/draw, frozen timer, rematch reset and title route verified in the runtime. Fresh menu, tutorial and result captures reviewed; no observed clipping. Standalone Windows build succeeded (0 errors, 12 warnings, 118,702,661 bytes); launched successfully into the title screen. Build is local at `outputs/BeatBrawler-5G8/BeatBrawler.exe`; no binary added to GitHub. Owner physical gameplay, audible full-period seam/mix, actual application-relaunch settings persistence, subjective visual/combat feel, and heavy-control decision remain open. Phase 6 stays blocked.


### Phase 5G.9 owner menu refinement

**5G.9 — Owner menu refinement (2026-12-29):** Owner approved the interactive map/fighter and difficulty selection and clearer tutorial, but reported the raised plain title plinth and requested a different menu/button design. Replaced the opaque title block with the selected arena's actual floor texture and projected its surface from the gameplay camera; title idle sprites use that same anchor (445.5/540 at Main's default camera, versus the former hard-coded 425). Both Echo Grove and Sunset Relay follow the chosen map, with contact shadows and restrained left-only readability shading. Kept only Play, How to Play and Exit on title. Redesigned shared chamfered, amber/navy buttons, focus/selected states and panel treatment across title/setup/guide/chooser/pause/results; widened map and fighter cards and reorganized setup without altering its options, gameplay rules, audio or tutorial content. Moved selected map label above the floor. Windows Unity 6000.7.1f1: 5/5 focused Main cases at 1080p, 5/5 at 720p, then 5/5 at 720p after final font tint/button inset/seam adjustments; inspected fresh captures at both resolutions, including both title maps. The final minor styling adjustment was rerun at 720p, not a separate final 1080p run. Full 5G.8 unfiltered regression is historical; renewed owner aesthetic and physical/audio acceptance remain open. Phase 6 remains blocked.

Focused tests: `TitleUsesMatchingArenaGroundAndMenuActions`, `SimplifiedMenuKeyboardPointerAndFullTrackRoutes`, `MenuThemeLayoutsAndPauseKeyboardPointer`, `SettingsPersistenceAndAllResultRoutes`, `MapSurfaceAndVisualFighterSelection`. The new case checks exact viewport projection, lower-than-legacy anchor, selected-map retention and action bounds for both title maps; reviewed captures supplement rather than replace geometric assertions. All five pass for each recorded verified run; XML stays local `work/5g9`.


### Phase 5G.10 full interface redesign

**5G.10 — Full interface redesign (2026-12-29):** Replaced the prior chamfered button/panel style with rounded cream primary actions, outlined secondary actions, violet selection/focus, consistent type and spacing across title, fight setup, fighter chooser, guide/tutorial, pause and every result route. Setup has side-by-side map and fighter selectors and a dedicated music row. Preserved map-floor alignment, menu routes, settings and existing combat/audio rules. Rebuilt the combat HUD with mirrored continuous HP fills, portraits, actual HP, elapsed timer and an advancing rhythm marker with real green input/gold perfect-block timing windows. Ordinary fights show actual signed HP loss over the affected fighter (including gold `0` for a perfect block) and existing hit/guard effects rather than event-description cards or above-fighter action text. Visual windup/recovery chevrons and charge diamond replace routine labels; instructional tutorial and optional coaching remain. Windows Unity 6000.7.1f1: 15/15 focused supplemental Main tests at 1280×720, followed by 2/2 menu checks after shortening a guide sentence that wrapped in the captures. Fresh captures reviewed at 720p, including both map titles, setup, guide, fighter chooser, pause, result variants, tutorial completion, mirrored HP at zero/one/full and simultaneous impacts. No new 1080p or unfiltered run for 5G.10; prior 5G.8 full regression is historical. Owner preference, physical controls and audible seam acceptance still open; Phase 6 remains blocked.

Focused tests: `TitleUsesMatchingArenaGroundAndMenuActions`, `SimplifiedMenuKeyboardPointerAndFullTrackRoutes`, `MenuThemeLayoutsAndPauseKeyboardPointer`, `SettingsPersistenceAndAllResultRoutes`, `MapSurfaceAndVisualFighterSelection`, `RedesignedHudUsesExactHealthAndTimingGeometry`, `ActualHealthHudAndKo`, `GuardPresentationFollowsActualOutcomes`, `ImpactFeedbackDistinguishesPerfectAndHeldGuard`, `ImpactFeedbackReportsActualHealthLossAndClears`, `ReviewHudStates`, `CombatFeedback`, `ExperimentalControlSelectionAppliesOnRestartAndKeepsTutorial`, `ReviewRealTraining(-1.0f)`, `ReviewRealTraining(1.0f)`. The final two reruns were `MenuThemeLayoutsAndPauseKeyboardPointer` and `SimplifiedMenuKeyboardPointerAndFullTrackRoutes`. See [verification evidence](evidence/Phase5G10InterfaceVerification.md).


### Phase 5G.9R owner-selected refinement

**5G.9R — Owner-selected refinement (2026-12-29):** Owner rejected the 5G.10 full menu/HUD redesign and selected only its compact title action arrangement, Rival naming, and numeric-only combat feedback. Restored the 5G.9 navy/amber/mint menu design, setup arrangement, all other menu treatments, segmented HP bars and two-marker beat meter. Play has centered text with no arrow; How to Play and Exit share the row beneath it, without arrows. Difficulty buttons no longer show the small selected square; existing selected fill and focus border remain. Setup identifies the other fighter as Rival (name follows selected skin). Kept numeric damage only above fighters, including mint chip and gold zero for perfect block, and retained the 5G.10 ordinary-fight visual cues in lieu of text tags. Tutorial instructions and optional bottom coaching remain. No gameplay, control, music or timing changes. 5G.10 is superseded as the design direction, with its commit/build preserved for comparison. 11/11 fresh focused Main checks passed in Windows Unity 6000.7.1f1 at 1280×720 (0 failures/skips/inconclusive); inspected actual title, all three difficulty states, Rival label, perfect-block and simultaneous hit captures. Owner visual/physical/audio acceptance still open; Phase 6 remains blocked.

Focused tests: `OwnerRefinementUsesCompactTitleAndNumericFeedback`, `TitleUsesMatchingArenaGroundAndMenuActions`, `SimplifiedMenuKeyboardPointerAndFullTrackRoutes`, `MenuThemeLayoutsAndPauseKeyboardPointer`, `SettingsPersistenceAndAllResultRoutes`, `MapSurfaceAndVisualFighterSelection`, `ImpactFeedbackReportsActualHealthLossAndClears`, `ImpactFeedbackDistinguishesPerfectAndHeldGuard`, `GuardPresentationFollowsActualOutcomes`, `ReviewHudStates`, `ActualHealthHudAndKo`. The first stale run before script refresh is discarded; only the fresh 11-case run counts. 5G.10-only HUD geometry assertions were replaced by the new compact-title, numeric formatting, HP fraction and all-difficulty selection regression reflecting the restored design. No new 1080p or unfiltered regression run. See [verification evidence](evidence/Phase5G9RVerification.md).

## Phase 6A — Rematches and audio validation

Windows, 2026-12-29. Code checkpoint d064fcb. The standalone harness used a private Unity 6000.7.1f1 player with a locally compiled gameplay assembly, NUnit assertions and a coroutine driver. These were targeted logic checks in hidden windows. They do not establish visual quality, editor compatibility or human input feel.

- The Main scene test selected Hard and the first full track. After each opening beat it seeded history and buffered a guard, forced alternating KOs and clicked Rematch. Twenty consecutive resets preserved difficulty and track, restored health and controls, and cleared player history, queued actions, impacts and attack hitboxes. Each opening produced one beat and one AI decision. These were accelerated round starts, not twenty complete fights.
- Five checks passed at 1080p on the main-based fixture. Both rematch tests, training lifecycle, the authored loop probe and map/fighter combinations passed. A compatibility run with the pending 5G.14 fixture passed five checks each at 720p and 1080p, substituting the independent results test for training lifecycle.
- TimingCheck reproduced acceptance of a NaN clip duration before the fix. It now rejects invalid clip lengths for both legacy and versioned maps. Tests include malformed energy and section data, 30/60/120 FPS grids and a deliberate hitch. Roslyn compiled the tool against .NET 10.0.16 references. Run it with the three Phase3 JSON files and the three Phase5E map files. At simulated 60 FPS all six maps dispatched 967 beats in total without skips or duplicates. Per-map p95 delays were 15.40–16.02 ms. This simulation does not measure device latency.
- Python unittest discovery in Tools passed nine tests and skipped two without librosa. The local 6A player reuses the existing Windows shell and assets with a rebuilt gameplay DLL. Launch reached input initialization and scene load. Unity telemetry endpoints were unavailable. Editor licensing, settings persistence, full regression, profiling, visual review, listening and owner acceptance remain open.
