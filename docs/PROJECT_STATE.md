# Project state — 2026-12-25

## Latest owner playtest corrections — Phase 5G.1–7a implemented (2026-12-29)

All 5A–5F received combined Windows review, with 63/63 Unity checks in the final run at `aa5b3de`. Owner then played that build on Windows and reported issues documented in [Phase 5G](ROADMAP.md#phase-5g--owner-playtest-corrections-current-execution-plan) and BUGS.md. Phase 5 remains open. The prior automated pass is valid evidence for those fixtures; the reported infinite/elevated jump, universal repeated-attack win and retreat-punish weakness reopen acceptance.

Execution order: 5G.1 ground/jump fix, 5G.2 combat/AI rebalancing, 5G.3 heavy attack, 5G.4 simplified title/tutorial/setup, 5G.5 complete map floors/visual character choice, 5G.6 KO-only match flow/results, seamless track loops and elapsed time, 5G.7 damage presentation, 5G.7a heavy-control A/B, 5G.7b cohesive all-menu polish and rhythm onboarding, 5G.8 full verification and owner review. 5G.1 fixed the authoritative ground reference and passed 62 targeted Unity tests. 5G.2 implemented shared strike recovery, short normal opponent telegraphs and causal adaptive responses; 66 targeted checks passed. Windows targeted 1/1 EditMode, 41/41 PlayMode (six soundtrack sweeps excluded), 24/24 supplemental Main = 66/66. Prior Standard pursuit probes 70/0 HP after 16 taps now both 0/80, with 20 timed attempts, 10 legal player strikes and 10 rival strikes. Standard/Hard retreat-bait probes ended 0/80 and 0/90; measured maximum warning lead 178/176 ms. The 36-second timing-aware Standard profile on a full track logged 26 perfect-guarded strike beats, 22 player strikes and 100/68 HP; not a complete match win. 30-seed offline proxy: Easy/Standard/Hard AI HP-lead counts against spam 0/30, 30/30, 30/30; all tiers had increasing legal strike rates. Full human and cross-content acceptance remains at 5G.8. Short practice tracks remain internal. Normal fights should continue across track ends until KO; music continuity design is proposed and must be validated. 5G.3 added a real heavy attack using separate H hold/release (J unchanged). Windows Unity 6000.7.1f1: first targeted run 1 EditMode + 44 PlayMode + 24 Main = 69/69; after correcting tutorial counter and adding defense/timeout/adaptive charge cases, 1 EditMode + 46 PlayMode + 4 focused Main = 51/51. Across both runs, 72 distinct targeted cases passed (1 EditMode, 46 PlayMode, 25 Main); six long soundtrack sweeps remain excluded. Actual adaptive guard-heavy probe: rival started at beat 1, released at beat 2, player HP 97. Both real tutorial paths completed; 1080p charge and release captures and corrected 8/8 lesson label reviewed. Cadence and lesson CLI benchmark passed (old charge probe explicitly historical); Python 9 passed, 2 asset-dependent skips in review copy. Physical keyboard/mouse/audio, remaining heavy balance and integrated content acceptance remain at 5G.8. 5G.4 simplified title/guide/fight setup and tutorial return/replay routing, filtered ordinary track selection to the three full tracks, and unified keyboard/pointer menu options. Windows Unity: 1 EditMode + 46 PlayMode + 8 supplemental Main = 55/55 targeted checks passed. 1080p title, guide and both map setup captures reviewed. Physical input and 720p visual acceptance remain pending. 5G.5 is implemented in the isolated local Windows copy (map-specific floor art and direct visible fighter chooser), with gameplay, PlayMode and supplemental Main assemblies compiled successfully; six targeted Main cases passed on Unity 6000.7.1f1 including all 36 full-content combinations, both repeated moving jump cases and menu routes. 1080p chooser and both distinct floor captures reviewed. Owner reports liking the interactive map/fighter previews. 720p and physical acceptance remain open. Latest feedback adds overall menu/button polish including Escape/results, clear rhythm explanation before Tutorial, heavy-control comparison (no mapping change yet), seamless loops and HUD/results elapsed duration. Owner reports abrupt repeats in the version played; exact build/version and cause not confirmed. 5G.6 implementation: ordinary rounds loop the chosen soundtrack without resetting the round or beat IDs; local loop PCM regions use the existing music and matched sample-count clock, with AI context mapping to original beat indices. Elapsed time excludes pause, freezes on KO and resets on rematch. Result card shows portraits, HP and exact frozen duration. 56/56 targeted Unity checks (1 EditMode + 48 PlayMode + 7 supplemental Main) passed; deterministic cyclic schedule 2,160 unique beats across three authored periods per song plus hitch/pause passed. Full authored PCM sample-seam checks and shortened live region repeats passed, not a full-length audible listening test. Actual music-device acceptance, 720p/physical and simultaneous reciprocal lethal contacts remain open. 5G.7 implemented: recipient-anchored, role-labelled actual HP deltas, distinct normal/held/perfect feedback, bounded and separated marker layout, and same-physics-step contact batching for reciprocal lethal draws (sequential KO still wins). Existing sprites and impact sound assets retained; recoil and landing pose tuned. Windows Unity 6000.7.1f1: 1 EditMode + 51 PlayMode + 8 supplemental Main = 60/60, then 2/2 focused Main checks after the final label/capture edit (61 distinct passing cases). 1080p hit, block, perfect, overkill and zero HP captures inspected. Full hardware, 720p, animation/audio feel and six long standalone soundtrack sweeps remain open at 5G.8. 5G.7a experimental implementation: ordinary fights can opt into J tap/hold via Escape → Next fight → Restart; no mid-round remap, no persistent preference, and tutorial/default still use J/H. A tap must start and release in the same 200 ms window; holds reach 120 ms before charge can reserve a beat, then release in the next two beat windows under unchanged heavy rules. The 1,620-case deterministic comparison (40/80/110 ms press durations, 10–200 ms leads, 30/60/120 FPS, all three tempos) accepted 1,569 separate-control taps (96.9%) vs 930 unified (57.4%); zero accidental charges in the sampled grid; accepted unified taps classified 64–70 ms later on average, but both hit on the same scheduled beat. Six real Unity synthetic-track trials at 95.703/120/151.999 BPM landed 10 light and 16 heavy damage on the same beats in both modes. Recommend retaining J/H as default because the tap/hold prototype misses roughly 41% of baseline-accepted taps in this grid. Owner physical A/B preference and whether to remove or retain the test setting remain at 5G.8; do not change the default without approval. Windows Unity 6000.7.1f1 targeted 1 EditMode + 62 PlayMode + 10 supplemental Main = 73/73; six long standalone soundtrack sweeps excluded. Main tested selection, no live remap, restart, tutorial/default isolation and exit back to normal, plus existing regression cases. 1080p selected and active pause captures inspected. 5G.7b implemented: original angular navy/mint/gold menu theme with shared panel, button and focus treatment across title, guide, setup, chooser, pause, tutorial completion and KO results. Existing map/fighter art, routes, controls and soundtrack assets remain intact. The guide includes three labelled examples drawn by the same rhythm meter as the real HUD, green/gold input explanation, guard damage, recovery and charge instructions; default J/H remains unchanged. Main pause now uses shared keyboard/pointer navigation and adjustable music/effects sliders; settings, reduced motion, coaching and next-round experimental control toggle retained. Windows Unity 6000.7.1f1: 1 EditMode + 62 PlayMode + 11 supplemental Main = 74/74 targeted tests; six long standalone soundtrack sweeps excluded. Fresh 1080p title, guide, setup, chooser, pause, victory and tutorial completion captures inspected. Physical input, 720p, novice comprehension and full owner acceptance remain at 5G.8. Next task: 5G.8 using Codex medium reasoning: full integrated verification, repairs and owner playtest. Owner A/B decision remains open. No physical acceptance is claimed. Earlier entries below are historical.

## Phase 5 Windows review — 2026-12-28

Phase 5 remains open. See TEST_MATRIX.md for Windows results, timing outlier, selector correction and remaining hands-on checks. 5C is included. Tested movement, crossover, camera, guard, jump, KO, six songs, 24 launch/rematch combinations and training in the actual editor. The updated supplemental fixture includes range, training, HUD and repeated-attack diagnostics.

Next priority is BB-027. Reproduce the 1.15 and 2.35 pursuit cases, compare across difficulties and tracks, then test a fair response using completed actions. Preserve the windup, recovery, 75 ms precision rule and 10/2/0 damage. Recheck the manual list before Phase 6. Earlier entries below describe prior checkpoints.

## Phase 5F source checkpoint — 2026-12-28

Next is the combined Phase 5 review in TEST_MATRIX.md. Phase 5C still requires the full Windows movement and menu checks. Keep 5D balance and all other Phase 5 gates open until tested. Earlier status entries are historical.

5F adds true-HP mirrored bars, compact rhythm cues, optional coaching, seven practical lessons, saved pause preferences, landing and KO presentation, shadows and playback trims. The Windows Unity 6000.7.1f1 editor, physical keyboard, art, playability and listening checks remain pending. Capture failures, fix and rerun before Phase 6.

## Phase 5E content checkpoint — 2026-12-28

Three 125-second Sound tracks and maps, the Sunset Relay rooftop and selectable Ember/Frost assignments are ready in source. Practice songs remain. Choose the stage, swap fighters and toggle track length from Choose Your Fight. Rematch retains the setup. The two fighters share the existing stats, origin and collision settings. Their names and new stage name are working titles.

Next implement 5F presentation, training and integration. Per owner request, defer all Phase 5 Windows verification until the end of Phase 5. Carry 5B.4 human review, 5C movement, 5D repeated attacks and spacing balance, 5E audio alignment and 5F acceptance forward together. Earlier checkpoints are historical. No native verification claimed here.

## Phase 5D combat checkpoint — 2026-12-28

Owner requested a combined Windows pass at the end. Carry 5B.4 human acceptance, all 5C and 5D checks together. Implementation can continue before that pass. No Unity verification or phase closure claimed.

5D.1–3 source changes cover close contact, grounded impact, pressure and whiff responses, attack cadence, recent observations and F8 diagnostics. 5D.4 charge stays offline. 5D.5 first comparison is in TEST_MATRIX.md. Next balance priority is repeated J and edge baiting. The proxy still heavily favors players who attack on every beat. Verify live outcomes before committing to changes in attack availability or damage. Repeat on longer music after 5E.

## Phase 5C source checkpoint — 2026-12-28

5C.1–4 implemented for editor review. Title uses existing Echo Grove and fighter art. Both fighters can cross and turn, with facing held through active hitboxes. The standing allowance starts at 1.05 units for staged art, subject to body size and camera checks. Space jumps for 0.62 s to a 2.15-unit apex. Combat input requires ground contact. The rival can jump on approach on Standard or Hard against frequent attacks, at most once every eight beats. Jump poses reuse existing frames.

Offline checks passed as recorded in TEST_MATRIX. Next run the asset-complete Windows Unity 6000.7.1f1 suite and playtest both resolutions. Keep 5B.4 human checks open. Then begin 5D.1 range and defense reproduction. No claim that enemy repetition or spacing is solved.

## Owner expanded roadmap — 2026-12-28

The complete current plan is now [ROADMAP.md (V3.0)](ROADMAP.md). Baseline remains `f93e391`; no new implementation in this planning checkpoint. Owner likes the current menu features and improvement, requests stronger home-menu identity, actual full screen-edge travel, body pass-through and mutual automatic facing, jumping, better combat/AI defense/range behavior, longer songs, cleaner fight overlay/health presentation, possible charged attack, multiple maps and character choice. Existing code confirms the conservative 4-unit visual inset and no-crossing body clamp; these are now deliberate requirements changes. Track metadata confirms all three are 36.0 s. Attack spam, unreliable blocking and edge-of-reach exploit are owner reports awaiting reproduction; no cause or fix claimed.

**Next:** Phase 5C.1 home-menu visual facelift preserving current functionality, then 5C.2–4 edge/crossover/jump mechanics. 5D AI/combat is a high-priority acceptance gate. Charge is a conditional prototype; longer cleared tracks, small map/fighter selection and final overlay/training in 5E/5F. Carry open 5B.4 human playtest/visual/audio checks forward; do not enter QA or release until revised acceptance gates pass. Private continuation branch only.

## Phase 5B guard-presentation and 720p checkpoint — 2026-12-28

Implemented explicit entry, braced hold, ordinary impact, perfect deflection and release poses for both Echo Grove fighters. The staged CC0 sheets lack a standalone guard animation, so the existing grounded non-slash frames are reused with authored pose transitions and distinct motion; no new asset or license was introduced. Gold perfect-block/0, cyan block/chip and red unguarded-hit cues now differ in color, geometry and text. The shield is shown only for actual guard or recent confirmed guarded impact, and an unguarded hit clears it. A newly committed strike supersedes old guard feedback motion. No gameplay, damage, timing, hitbox or AI changes.

Windows Unity 6000.7.1f1: initial full checked-in run 30/30 (1 EditMode, 29 PlayMode, including all tracks); initial supplemental 6/7 because the new fixture assumed the controller default instead of Main's serialized 0.5 s guard setting. Corrected fixture uses the actual beat-capped duration; then 7/7 Main passed at 1280×720. Visual inspection exposed a lingering shield on the unguarded frame; corrected and reran all 7 Main cases successfully. Final rendered captures show distinct guard outcomes, an unobstructed raised blade and cue, both player strike silhouettes inside the playable limits, grounded feet and readable HUD at 720p. The earlier full suite was not rerun after the visual-only corrections. Main used injected input and the actual ReceiveHit path, not a human keyboard playthrough. Python 9 passed/2 skipped. [Evidence](evidence/PHASE_5B_GUARD_2026-12-28.json).

**Next: 5B.4 full integration acceptance** — physical held controls, real full-round fairness/feel over all difficulties and tracks, audio mix assessment and remaining 1080p edge/fighter visual checks. Then Phase 6 performance, QA and clean Windows build. No public release.

## Phase 5B menu integration checkpoint — 2026-12-28

Replaced the prototype title, song-menu and round-result presentation with an Echo Grove themed runtime menu, preserving existing scene panels/callbacks and the match lifecycle. Added a controls guide explaining normal/precise guard and counter timing, three track rows showing the analyzed tempo, Easy/Standard/Hard selector, and direct rematch/change-track/title actions. Updated pause and menu layering after live inspection: combat tags are suppressed whenever paused or a non-combat menu is active, and health HUDs are hidden behind menus without disabling health updates. No track, beat map, damage or policy revisions.

Verification: the full Windows Unity menu revision passed **36/36** (1 EditMode, 29 PlayMode, 6 supplemental Main). The isolated layering correction subsequently passed the 6 supplemental Main cases, including new overlay and HUD visibility assertions. 1080p live smoke checks covered title, controls, Easy selection, Slate Circuit, pause, reduced-effects toggle, music slider and change-track. The corrected title/track menus, Copper Current round HUD, unobstructed pause, change-track and return-to-title were visually rechecked at 1080p. The guide is instructional, not an interactive training mode; settings are session scoped; track menu is sized for the three current tracks.

**Next:** Phase 5B.2/5B.4 visual and gameplay acceptance — dedicated guard treatment, better combat polish, audio mix assessment, full-round fairness on all difficulties, physical held controls, 720p and both edge silhouette checks. Follow with Phase 6 performance, Windows build and release-candidate QA. The original checkout remains untouched.

## Phase 5B presentation and Windows regression checkpoint — 2026-12-28

The asset-complete isolated Windows verification project is accessible again. The combat refinement checkpoint `4dc30d1` passed all 26 checked-in tests and five supplemental Main-scene checks (31/31). Added independent original procedural combat sounds for committed swings, actual hits, ordinary blocks, perfect blocks and knockouts. Music/effects levels (session-scoped; defaults 80%/65%), reduced flashes/impact particles, an Escape pause overlay with restart/change track, and a track/tempo-labelled timing lane with legal-input and 75 ms perfect-guard windows are implemented. No existing tracks, beat maps, hit values or collider sizes changed.

**Verification:** Windows Unity 6000.7.1f1 TestRunnerApi; pass 8 includes new sound waveform, outcome/track transition and mute/beat-schedule tests, plus the existing precise-block cue assertion. Results: 1 EditMode, 28 PlayMode and 5 supplemental Main checks passed (34/34). Python: 9 passed, 2 skipped. Full three-song regression and all difficulty/edge checks passed. This is automated evidence, not proof of subjective sound quality, physical keyboard hold, or full-round visual balance.

**Next:** 5B.3 coherent title, track selection, how-to-play and victory/rematch flow; live pause/settings smoke test; 5B.2 dedicated guard animation/readability and 720p/1080p visual review remain open. Phase 5B.4 integration acceptance precedes Phase 6. The historical original project and uncleared assets remain unchanged.

## Phase 5B combat refinement checkpoint — 2026-12-27

Implemented difficulty selection in the existing song menu, distinct AI pacing, reserved windup/strike/recovery scheduling, a queued-input cue with anticipation frames, smoothly blended guard bracing, and a conservative visual-safe arena inset. At 16:9 the 4-unit inset gives the replacement sprites room for their full attack silhouettes; it reduces traversable width and must be visually verified in complete rounds. Narrower viewports cap the inset to preserve traversable space. Neutral input and inward movement after camera contraction remain protected. The original collider sizes, beat timing, hit values and 75 ms perfect window are unchanged.

Easy reserves two unguarded recovery beats and does not attempt precise guards. Standard reserves one recovery beat and may attempt precise guard every sixth beat. Hard reserves one recovery beat, samples attacks more frequently and may attempt precise guard every third beat. Attempts use the same existing clock window and only resolve on guard decisions. The fixed-seed simulation measures policy preparations, not player win rate or live fight balance.

**Verification checkpoint:** gameplay and PlayMode/supplemental Main test assemblies compile against the existing Unity references. Standalone cadence check passed across 30 seeds × 2,000 beats per difficulty (Easy 9,792, Standard 14,911, Hard 16,592 preparations). Python suite: 9 passed, 2 skipped. The separate Unity batch test copy could not initialize licensing (refused IPC and missing headless entitlement); no live tests passed for this revision. The interactive editor is not accessible in this session. The full Unity suite and five supplemental Main cases are queued in the isolated verification project for the next accessible editor session.

**Next:** execute the queued Windows regression and inspect all difficulties and both extremes in a live round. Then proceed to the remaining Phase 5B presentation, audio/accessibility, menus and tutorial work packages. Phase 6 remains upcoming.

## Echo Grove and perfect guard — 2026-12-27

Phase 5B gameplay and presentation checkpoint. Before opening the project, run `python Tools/stage_echo.py` from the root to verify and stage the three CC0 archives from ThirdParty/Phase5A. The generated Resources files are local derivatives. Without them the older visuals remain. The adapters still depend on the asset-complete Main scene. Public release remains gated on removal of legacy dependencies and credits.

Tap J for strike. Hold K for normal guard. A fresh K press in the last 75 ms before the scheduled strike beat gives zero damage on guard. This owner-approved change supersedes earlier deferral. Enemy attacks warn one beat early, swing on the next beat and leave the following beat open. Watch the timing bar for counter timing. Remaining work includes balance across difficulties, manual controls, menus, performance and multi-resolution acceptance.

## Combat feedback checkpoint — 2026-12-27

Phase 5B is in progress. Tap J in the displayed beat window to attack. Hold K to queue guard each beat, then release K before tapping J. Guard takes priority when both are down. A guarded 10-point hit costs 2 HP. Damage, AI decisions and one action per beat are unchanged. The first presentation pass uses the existing local clips and does not clear them for redistribution. Remaining work includes full-round readability and cadence review, grounding and HUD review at 720p/1080p, and replacement art.

## Owner playtest follow-up — 2026-12-27

The owner reports controls generally seem to work, but combat feels like continuous attacks without understandable defense; guard animations do not distinguish success/failure, a hit can deal 2 damage even when blocking, both fighters lack readable attack/action animations, and a small red health-fill segment remains at 0/100 HP. Treat the latter and unclear feedback as owner-reported visual issues, not independently reproduced causes. The owner has not explicitly confirmed sustained physical held input/neutral positioning at both edges; do not upgrade that manual gate on this report alone.

- **BB-015 (combat mechanics review before visual integration):** Existing normal guard uses `blockDamageFactor = 0.2`, so a 10-point incoming hit becomes 2 chip damage. Verify beat window, committed guard duration, reset and real mitigation, and assess a zero-damage well-timed perfect block versus ordinary guard and missed/late defense. Define timing, balance, AI parity, and test expectations before changing mechanics. Present the explicit decision to the owner; do not silently implement a new parry/perfect-block mechanic or change damage. Evaluate whether aggressive AI attack cadence sufficiently allows understandable defensive opportunities; retain the fair one-action-per-beat baseline unless an approved design change is warranted.
- **BB-018–019 (mandatory Phase 5B):** Both fighters must have readable idle/run/attack/guard/hit/KO states and beat-aligned strikes, defensive stance, real successful-block animation/impact and distinctive feedback for actual mitigation (including clearly labeled 2 chip damage if retained), ordinary unguarded/late hit and missed/no-hit outcomes. Teach the guard timing and show why the action succeeded or failed. Only display a perfect-block cue if that mechanic is adopted and actually triggered. No feedback for inputs rejected by the beat system; do not imply an attack was blocked if it was not.
- **BB-021 (mandatory Phase 5B):** Investigate remaining red fill at 0/100 and fix both HUD bars: at 0 HP the *health fill* must be completely empty (including red slivers, caps or minimum-size artifacts); distinguish empty-bar background/frame from health fill. Check 100, 90, 10, 2 and 0 HP, chip/lethal/overkill, both sides, KO, restart, and 720p/1080p. Numeric and graphical HP must agree immediately; decorative damage trail must not leave a misleading remnant at KO.
- **BB-022/023 (Phase 5B/6):** Combat readability, attack cadence and defense teaching must be judged in actual full rounds, not merely a sprite swap; retest both outcomes and rematches, rhythm and accessibility. No new gameplay implementation in this roadmap checkpoint.

**Latest checkpoint (2026-12-27):** Actual Windows Unity 6000.7.1f1 verification of `07f3c48` passed all 18 checked-in and 3 supplemental Main tests (21/21). Both stationary edge checks recorded 0.00000 drift with verified neutral samples; both camera contraction cases passed. All 210 track beats and the 33 ms p95 target passed. Live menu/round and keyboard taps were smoke-tested; sustained physical held-key controls at both edges remain unverified because desktop automation cannot hold keys. Keep that separate manual check open before formally closing Phase 4 and starting Phase 5B. [Final Windows evidence](evidence/PHASE_4_WINDOWS_FINAL_2026-12-27.md).

Historical checkpoints below are retained for traceability and superseded where applicable.

**Current phase:** 1 — recovery/baseline (in progress). **No gameplay fixes verified yet.**

- Original private remote: AlexanderVidev/Beat-Brawler. Remote main HEAD `535b97e41712fc1091e5eb25fc0d4af65a5477a1`; its parent is local committed baseline `5c4a36bc2a561579c1c4f1a73bd92975d7531539`. The remote-only commit changes README.md only (GitHub connector commit inspection).
- Isolated local copy: `Beat-Brawler-Dev`, branch `portfolio-development`, local baseline `5c4a36b`. Original local checkout preserved, including its uncommitted scene/font/metadata changes. Copied scene/font files restored from the local committed blobs. Two local untracked Unity meta files also existed and are recorded as local differences, not intentional product changes.
- Unity version 6000.1.13f1 installed; Git 2.53.0 and LFS 3.7.1 available. Direct GitHub DNS unavailable in command environment; GitHub connector reads work. Git local clone/filters intermittently fail because the Windows shell subprocess cannot create a named object. Used a protected local file-copy approach rather than editing original.
- Local asset and package cache copied from user's existing authorized local files for baseline only; no public redistribution. No audio was fetched from the internet.
- Baseline audit: PASS, 4/4 synthetic Python tests; 20 gameplay scripts, 41 manifest dependencies, 13 project-script GUIDs in main scene, no missing project-script meta files, no unresolved media LFS pointers. JSON evidence: workspace `work/baseline-audit.json`.
- Fallback C# source compilation: PASS, 20 gameplay scripts, 289 reference assemblies from the matching local generated project, Unity bundled Roslyn compiler exit 0, six warnings. This is not a Unity build or runtime test. See `Tools/compile_static.py` and TEST_MATRIX.
- Unity batch initialization: BLOCKED, exit 199, licensing IPC connection timed out after 60 seconds. Log: workspace `work/unity-baseline.log`. Manual action requested: open the isolated copy in Unity Hub under normal signed-in session, using matching editor.
- V3.1 execution overlay in place (see PHASE_SCHEDULE); V3.0 setup complete: AGENTS, protocol mapping, canonical plan, architecture, backlog, state, decision/asset inventory, test matrix and reproducible baseline harness. Historical Phase 1 gate has since passed the manual playable-baseline smoke test; standalone build remains a release gate.

## First repair checkpoint (2026-12-25)

- Normal Unity 6000.1.13f1 session opened successfully. The blue screen was an empty Untitled scene with a camera, not broken game code. Opened Assets/Scenes/Main.unity and entered Play Mode.
- Baseline: Start menu, song selection, fight, enemy approach and damage (player HP 100 to 90) all observed. Fighters floated above the ground, overlapping movement and asymmetric attack origins were evident.
- Core changes: DSP-relative scheduler with latest-due-beat hitch policy and shared beat index; stop on KO or track end; round reset clears pending input, history, movement, flash/block and hitboxes; AI consumes prior committed player history and reads current song; one buffered action per beat (latest press wins, block on a simultaneous frame); repetition lookback reaches threshold; clamp approach and both fighters against their body colliders; mirror attack origins; prevent duplicate death damage.
- Scene: grounded both fighters at Y=-2.4, disabled inactive panels in initial scene, and moved SongMenuUI to the song menu (previously attached to the replay prompt). Re-tested after detecting and correcting an empty-menu regression.
- Observed after repair: Unity compilation zero errors, two unused-field warnings. First run: block and attack history records, enemy KO at 0 HP, Play Again / Keep Song restored both at 100 HP and original positions, first post-restart attack history was only "attack", and enemy took 2 guarded damage. After spacing/scene fixes, repeated attack inputs produced damage on both sides (80 and 76 HP), no runtime errors shown, fighters on ground and separate at captured moments. Returned editor to Play Mode on Start menu for user.
- Automated source/static checks: 8/8 Python tests, including new scene-contract checks and existing beat map timestamp validation; static audit PASS; fallback C# compiler PASS (4 warnings; Unity serialized references account for 2). No standalone build, 20-cycle lifecycle test, exact DSP timing benchmark, all-track playtest, or held-key edge test yet.
- No new music or third-party assets; existing prototype assets remain local/uncleared. Original checkout untouched. No remote publication yet.

Next: automated Unity gameplay tests, clock/hitch and song-change verification, movement edge cases, player victory and end-of-track test; then animation and visual/audio portfolio upgrades.

## Repository transition and V3.1 (2026-12-25)
- Original group repository remains private and unchanged: AlexanderVidev/Beat-Brawler.
- New personal continuation target: AlexanderVidev/BeatBrawler. Verified private and empty at migration; owner authorized source transfer. Release permissions remain unresolved.
- Latest verified gameplay checkpoint 84aa27f on local portfolio-development. Git shell cannot resolve github.com. A source snapshot is prepared for connector migration rather than pushing full repository history; the original local first-party and third-party assets remain intact. See REPOSITORY_TRANSFER.md.
- Next work batch: Phase 2 Unity regression suite, movement/facing tests, both victory outcomes, twenty rematches and stale actions; then Phase 3 rhythm measurements. See PHASE_SCHEDULE for capability/model assignments.

## Unity upgrade and Phase 3 handoff (2026-12-26)
- Verified Unity 6000.7.1f1 is installed and the local Beat-Brawler-Dev ProjectVersion.txt was migrated to that version; Unity editor log identifies 6000.7.1f1 and the local Assembly-CSharp.dll has a post-upgrade timestamp. Package manifest, lockfile and editor settings changed. Full post-upgrade gameplay/build verification has not been performed.
- The private personal repository main still declares 6000.1.13f1 at this checkpoint. The owner indicates Phase 3 is being finalized separately in Codex, but no associated branch, PR, commit or results were found in the checked repository or local development checkout. Avoid marking Phases 2/3 accepted until the Codex work and evidence are synchronized. Preserve the existing local changes; do not force-push or merge unreviewed migrations.
- Next gate: inspect the Phase 3 handoff, rerun relevant Phase 2/3 tests in Unity 6.7.1f1, publish approved package/editor migration as a coherent change, then begin Phase 4 adaptive AI and evaluation. See PHASE_SCHEDULE.md.

## Render pipeline migration (2026-12-26)
- Unity Hub warned that the Built-In Render Pipeline is deprecated. Local development copy now references bundled Universal Render Pipeline 17.7.0 with the official 2D Renderer template assets, matching Unity 6000.7.1f1. All 13 Main scene built-in sprite-material references were converted to the package's unlit sprite material to preserve the existing appearance without requiring lights; GraphicsSettings and the URP global settings map were assigned. The package manager resolved URP in packages-lock.json, and Unity Hub no longer displays the project warning.
- Before the change, affected project settings, package files and scenes were backed up in the workspace work/urp-backup-20261226-010104 directory. Batch editor stalled at licensing initialization; normal Hub launch was initiated, but full Play Mode appearance and gameplay testing are still pending. Include these changes in the Phase 3 handoff after successful import and visual verification; no changes were pushed to GitHub for this migration.

## Phase 2 regression checkpoint

- Phase 2 is in progress on `phase-2-gameplay-regressions` in the personal BeatBrawler continuation. Added Edit Mode and Play Mode tests covering both winners, twenty rematches, stale combat actions, guard arbitration, player movement and facing, track changes, and natural track end. See TEST_MATRIX for the run instructions and coverage.
- Python static suite passed 8/8. Unity compilation and runtime results are pending. The fixture uses generated silence and programmatic scene objects, so it can run against the source snapshot in Unity 6000.1.13f1. The Main-scene playtest needs the authorized local assets.
- Next Phase 2 batch: run both Unity suites, add reactive-opponent movement coverage, and verify the full scene in the asset-complete development copy. Phase 3 follows the Phase 2 gate.

## Phase 3 rhythm checkpoint

- Started Phase 3 on `phase-3-rhythm-engine` from the Phase 2 regression checkpoint. The Phase 2 Unity gate remains pending.
- Added DSP timestamps and hitch accounting, per-beat input windows, count-in and playback pause, metadata validation, and a Librosa CLI with a versioned map format. Main now references three original Sound instrumentals with measured tempos of 95.7, 120.2, and 152.0 BPM.
- Ten Python tests, the static scene audit, asset-reference verification and the standalone C# timing check passed. At simulated 60 FPS the three maps dispatched all 210 beat IDs with zero duplicates. The per-track p95 range was 15.403 to 15.993 ms. The intentional hitch skipped three beats and dispatched each remaining beat once.
- Unity 6000.1.13f1 remains unavailable in this workspace. The Phase 2 suite, Phase 3 three-track playback and hit timing, and full-scene keyboard and pause checks await a matching editor and, for Main, the authorized local art and UI assets.

## Pre-Phase 4 review

- Compared this checkout with the GitHub main documentation handoff at `c1f21e8`. The Unity 6.7 LTS migration is recorded for the owner's separate local Windows copy. This Cloud branch still declares Unity 6000.1.13f1 and carries the Phase 2/3 changes awaiting synchronization and verification on the upgraded copy.
- Corrected six outdated Main menu callback assembly names after reproducing the metadata mismatch with a scene contract test. Automated source, scheduler and audio checks passed. The remaining Unity gate and owner-reported contact check are recorded in TEST_MATRIX. Phase 4 remains pending.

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

## Phase 4 implementation checkpoint

- Based on verified Windows baseline `6a2f75f`. Unity 6000.7.1f1, the URP assets and settings, and the package configuration compare byte-for-byte with that baseline.
- Added reactive contact coverage, a single fixed-tick enemy movement path, causal action prediction, four policy modes, three difficulty presets, and decision diagnostics. Main uses Adaptive / Standard. BB-014–016 were reviewed before implementation. Ordinary guard chip damage and the no-crossing rule remain the combat baseline.
- The standalone benchmark completed 5,760 matches, 25,600 prediction observations, and paired probes for music and player influence. See [AI benchmark](AI_BENCHMARK.md) for the numbers and assumptions.
- Phase 4 remains open pending the new contact/causality fixtures and adaptive Main verification in Windows Unity 6.7 LTS. The Cloud results do not close that gate.


## Phase 5A visual research checkpoint

Owner reported Phase 4 complete and requested Phase 5A. Phase 4 implementation branch has benchmark evidence but Windows runtime gate remains unrecorded; do not treat that as independently passed. Selected Martial Hero 3 + Medieval Warrior Pack 3 after actual sprite archive and native-scale analysis; their original CC0 archives are checked in outside Assets. See [Phase 5A art direction](PHASE_5A_ART_DIRECTION.md) for file hashes, animation mapping, Echo Grove arena/UI, and Phase 5B tasks. Auxiliary background/font archive acquisition and integrity verification have since completed (see closure below). No Unity assets/scenes/gameplay code updated in this research branch. Phase 5B requires Phase 4 runtime gate and visual import acceptance.

## Phase 5A closure — 2026-12-27

Art direction, source acquisition and provenance complete. Four verified ZIPs staged outside Unity Assets: the two CC0 fighters, CC0 Dark forest (five transparent/opaque layers, 512×360) and Rajdhani Regular/Bold with OFL 1.1 license and original metadata. All archive integrity checks and hashes match; source cost $0. Final import specification and handoff: [Phase 5A art direction](PHASE_5A_ART_DIRECTION.md), [source archive manifest](../ThirdParty/Phase5A/manifest.json). No gameplay or Unity assets were edited; runtime visual compatibility is Phase 5B. Phase 4 Windows acceptance evidence remains outstanding in the repo despite owner-reported completion. Codex medium next, after verifying/recording that gate.


## Phase 5B preparation checkpoint

- Started from Phase 5A `9eda4f4`. The Unity project matches the Phase 4 implementation revision `41c9ebc` in Assets, Packages and ProjectSettings.
- Verified all four source archives and prepared a reproducible offline import manifest for the selected fighter sheets, forest layers, fonts and notices. Confirmed candidate strike frames by inspecting both Attack1 sheets.
- The owner-reported Phase 4 result still lacks a Windows test export or live edge result in the available sources. Phase 5B Unity integration remains gated. See [Phase 5B status](PHASE_5B_STATUS.md).

## Windows Phase 4 verification — 2026-12-27 (failed gate)

Tested commit `41c9ebc4233baa8786cdfc03848d3b2c3ec68c00` on Windows Unity 6000.7.1f1 in the asset-complete development copy. Before running, verified 104 tracked gameplay/test/scene/settings/package files against GitHub; unchanged checked-in tests. Executed both test assemblies through Unity's TestRunnerApi in the signed-in editor, with a temporary editor-only launcher. **Edit Mode: 1/1 passed; Play Mode: 9/12 passed, 3 failed; total 10/13.** Both reactive approach contact cases (-1, +1) passed; causal observation/track reset failed. Play Mode run duration 115.545 s.

| Failed test | Actual assertion | Location |
|---|---|---|
| HeldMovementRespectsBoundsAndAttackHitsWhenFacingEitherWay | Expected facing +1, was -1 | MatchTests.cs:316 (called at 139) |
| SupportedTrackCompletesAt60Fps (slate-circuit) | Expected 51 beat IDs, got 50 | MatchTests.cs:300 |
| DecisionUsesOnlyCompletedOlderActionsAndClearsOnTrackChange | Expected 0.3333333333 ±0.0001, was 0 | ReactiveContactTests.cs:86 |

Full per-case outcome, failure messages, sanitized stack traces and original export SHA-256 hashes: [Windows test evidence](evidence/PHASE_4_WINDOWS_2026-12-27.json). Raw NUnit XML exports remain local; report is extracted from authentic XML, not fabricated XML. Main scene sustained edge playtest remains unperformed; no visual integration acceptance claim. **Gate remains closed**: diagnose failures, preserve preexisting assertions and fair/timing semantics, rerun full 13-case suite on Windows and verify Main at both arena edges before starting runtime art integration. Investigate whether Slate Circuit is a timing hitch/environment flake or reproducible regression; do not simply relax the expected count. Codex medium reasoning for fixes, ChatGPT for Windows verification.

## Phase 4 Windows repair checkpoint

- Based on branch revision `a750173` and the recorded Windows test evidence. Repaired the stale geometry sampling behind the same-frame facing regression and the required-component initialization edge behind the missing AI decision.
- Kept exact beat counts and the 33 ms timing criterion. Added Slate Circuit diagnostics and a single retry only for confirmed frame-hitch coalescing. The captured Windows export cannot establish which beat was missing.
- Investigated BB-017 and distinguished zero-HP KOs, positive-HP timeouts, and floating damage. Added HUD, exact lethal hit, chip, overkill, both-winner and replay checks. Windows verification of the reported symptom is still pending.
- Cloud compilation, timing assertions and 11 Python checks passed. The next action is the full Windows 16-case rerun plus sustained reactive contact at each edge in Main. BB-018–020 and Phase 5B visual integration remain gated.

## Windows repair rerun — 2026-12-27

Tested gameplay repair `eb3a1cc6d4e8bd71b6abd077ea32da26b3e51acf` on Unity 6000.7.1f1. Verified 104 tracked gameplay, test, scene, package and settings files before import. Existing checked-in suite **16/16 passed** (Edit Mode 1/1; Play Mode 15/15, 117.144 s). All three previously failing regressions and the three new health/timeout cases passed. The timing threshold remains p95 <=33 ms; all three tracks passed on the first trial.

| Track | Beats | p95 | Missing / skipped / duplicate |
|---|---:|---:|---|
| Slate Circuit | 51 | 20.39 ms | 0 / 0 / 0 |
| Copper Current | 72 | 20.53 ms | 0 / 0 / 0 |
| Static Relay | 87 | 20.24 ms | 0 / 0 / 0 |

Supplemental temporary Main-scene assembly, using actual scene assets, programmatic placement and production methods (not a manual keyboard playtest): 2/3 passed. Actual health HUD showed enemy alive at 10 HP, KO at zero, correct full-health restart and both winners. Left-edge adaptive approach passed over nine seconds, min gap 1.4 units, max player drift 0. Right-edge case failed stationary-player displacement: 0.089758873 units vs tolerance 0.035, at 0.678 s test duration. This does not establish the cause or prove repeated enemy pushing. The original fixture is retained; a focused rerun adds logs of player/rigidbody, enemy, beat, camera bounds and input before failure without loosening assertions. Phase 4 checked-in regressions pass; **Main-scene acceptance gate still open** pending diagnostic follow-up. No art integration or code changes in this evidence commit. Report: [Windows repair test evidence](evidence/PHASE_4_WINDOWS_REPAIR_2026-12-27.json) (extracted case summary, sanitized stacks and original XML SHA-256). Raw XML retained locally.

## Phase 4 final edge repair

- Started from `11f6ac2` with the recorded 16/16 Windows baseline. Confirmed and repaired the idle camera-clamp displacement path in `cb2b82e`. A controlled headless replay measured 0.10 units before and zero after at both edges. The specific Windows right-edge trigger still needs the diagnostic rerun.
- Retained the threshold, added two mirrored viewport cases, and expanded the supplemental trace to capture input, viewport, rigidbodies and beat index around a failure. The rhythm and adaptive benchmark outputs match their prior baselines. Health, AI, audio and Unity scene assets were untouched.
- Next gate is Windows Unity 6.7 with 18 checked-in cases and three supplemental Main checks, plus a live two-sided contact and replay check. Phase 5B visual integration starts when those results are recorded.

## Windows EDGE diagnostic rerun — 2026-12-27 (pre-final repair)

The delayed local diagnostic rerun executed against the previously synchronized gameplay commit `eb3a1cc6d4e8bd71b6abd077ea32da26b3e51acf`, **not** the newer camera-contraction repair `cb2b82e`. Actual HUD/KO passed; both edge checks failed their stationary-drift threshold. Exact exported Console lines:

```text
EDGE setup side=-1 player=-8.2389 enemy=-5.4389 camera=0.0000 aspect=1.7778 boundsPadding=0.5000 beat=-1 input=0
EDGE drift side=-1 initial=-8.2389 player=-8.1149 playerRB=-8.1149 enemy=-6.8389 enemyRB=-6.8389 gap=1.2760 beat=5 camera=0.0000 aspect=1.7778 rightLimit=8.3889 input=1
EDGE setup side=1 player=8.2389 enemy=5.4389 camera=0.0000 aspect=1.7778 boundsPadding=0.5000 beat=-1 input=0
EDGE drift side=1 initial=8.2389 player=8.1358 playerRB=8.1358 enemy=5.4389 enemyRB=5.4389 gap=2.6969 beat=-1 camera=0.0000 aspect=1.7778 rightLimit=8.3889 input=-1
```

Crucial observation: at both sampled drift frames, Horizontal input is nonzero (left input=1, right input=-1). The right displacement occurs before the first beat (beat=-1); enemy position remains unchanged at 5.4389; camera and aspect unchanged from setup. Player Transform and Rigidbody agree. At the left, positive input corresponds to inward motion; at the right negative input corresponds to inward motion. These rerun results are **not valid neutral-input evidence of an enemy push**; input was present, but source of input and original historical failure remain unconfirmed. This does not disprove the separately reproduced camera-clamp defect or validate its repair. Retest the latest revision with verified neutral input continuously, distinguish contaminated tests from gameplay failures, and maintain the original 0.035 tolerance. Full per-case diagnostic export summary with exact lines and raw XML hash: [EDGE evidence](evidence/PHASE_4_WINDOWS_EDGE_DIAGNOSTIC_2026-12-27.json). Latest 18-case + Main suite is still unverified.

## Phase 4 neutral-input fixture checkpoint

- The newly uploaded Windows trace shows inward raw input at both failed samples and steady camera bounds. In the right-edge sample the enemy stayed at its starting position before the first beat. The earlier undiagnosed displacement remains unclassified.
- The Main diagnostic and synthetic stationary fixtures now inject neutral player commands while the real movement, physics and AI run. The drift threshold and viewport-contraction fix remain in place. The next gate is the 18 checked-in and three supplemental Main cases in Windows Unity 6.7. [Verification procedure](TEST_MATRIX.md#neutral-input-edge-fixture)
