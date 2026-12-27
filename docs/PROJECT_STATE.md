# Project state — 2026-12-25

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
