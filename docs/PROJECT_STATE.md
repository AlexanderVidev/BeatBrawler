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

## Unity upgrade and Phase 3 handoff (2026-12-26)
- Verified Unity 6000.7.1f1 is installed and the local Beat-Brawler-Dev ProjectVersion.txt was migrated to that version; Unity editor log identifies 6000.7.1f1 and the local Assembly-CSharp.dll has a post-upgrade timestamp. Package manifest, lockfile and editor settings changed. Full post-upgrade gameplay/build verification has not been performed.
- The private personal repository main still declares 6000.1.13f1 at this checkpoint. The owner indicates Phase 3 is being finalized separately in Codex, but no associated branch, PR, commit or results were found in the checked repository or local development checkout. Avoid marking Phases 2/3 accepted until the Codex work and evidence are synchronized. Preserve the existing local changes; do not force-push or merge unreviewed migrations.
- Next gate: inspect the Phase 3 handoff, rerun relevant Phase 2/3 tests in Unity 6.7.1f1, publish approved package/editor migration as a coherent change, then begin Phase 4 adaptive AI and evaluation. See PHASE_SCHEDULE.md.
