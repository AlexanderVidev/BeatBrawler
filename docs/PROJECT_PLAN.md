# Beat Brawler — Final Portfolio Development Plan V2.0

> **Current scope supersession — 2026-12-28:** See [Consolidated product roadmap V3.0](ROADMAP.md) for the full current plan, phases 1–7, acceptance gates, status and priorities. The owner has reopened the no-crossing/large arena inset decisions and adopted jumping, improved AI, home menu and HUD polish. Charge is a conditional experiment; longer music and small selectable arena/fighter expansion are planned. Phase 5C–5F now precede Phase 6. This V2.0 historical plan remains below for provenance; where scope, order or status conflicts, ROADMAP.md governs. Engineering protocol V3.1, fair beat rules, source preservation, and licensing/publication gates remain intact.

**Status:** Phase 5A design and source assets complete; current gates and tool assignments in [PHASE_SCHEDULE.md](PHASE_SCHEDULE.md). The final [Phase 5A art direction](PHASE_5A_ART_DIRECTION.md) supersedes earlier character/background candidates in this historical plan.

**Original project:** [AlexanderVidev/Beat-Brawler](https://github.com/AlexanderVidev/Beat-Brawler) (private).

**Objective:** Turn the CMPM 146 group prototype into a polished, reproducible rhythm-based fighting game and a technically credible personal portfolio project. Preserve original authorship; identify the independent continuation separately.

## 1. Release definition

Build an original 2D side-view duel, with one playable fighter, one adaptive opponent, one polished arena, three distinct original or redistribution-cleared music tracks, three difficulty tiers, a tutorial, clear rhythm feedback, a complete match/restart loop, and accessible audio/visual settings. Keep the original Unity C# and Python music-analysis workflow unless a measured technical blocker warrants migration. Target Windows first; publish a browser build only if rhythm timing and performance are acceptable in WebGL.

The player can move, attack (light/heavy if balanced), guard, and dodge; all committed combat actions obey documented beat windows. The opponent uses the same legal action rules. Design clear telegraphs, hit confirmation, recovery, and counterplay. Inputs, visuals, audio, and combat outcomes must agree. Prioritize one excellent fight over many mediocre characters or levels.

## 2. Art direction and asset selection

Preferred free pair: LuizMelo's **Martial Hero 3** for the lead fighter and **Medieval Warrior (v1.2)** for the opponent. Both creator listings identify CC0 and offer free downloads. They have closely related pixel-art provenance and attack, idle, run, hit, and death animations; Hero 3 has three attacks, while Medieval Warrior lists three attacks, crouch, roll, and slide. Neither listing includes a dedicated block animation. Implement a clearly readable guard pose/clip and dash for each only after inspection of the actual sprite sheets. Validate dimensions, pivots, consistent scale, silhouettes, frame counts, all directional flips, and visual readability at gameplay size. Use Martial Hero 2 as fallback if silhouettes or proportions are incompatible.

Sources (creator listings, checked December 25, 2026):
- https://luizmelo.itch.io/martial-hero-3 — free, CC0, idle/run, 3 attacks, rise/fall, hit/death.
- https://luizmelo.itch.io/medieval-warrior-pack — free, CC0, idle/run, jump/fall, 3 attacks, hit/death, crouch/roll/slide, alternate run.
- https://luizmelo.itch.io/martial-hero-2 — free, CC0, idle/run, jump/fall, 2 attacks, hit/death.
- https://pixramen.itch.io/2d-action-platformer-sci-fi-vagabond — free, comprehensive animation set, commercial use permitted but resale restriction; do not assume public raw-asset redistribution is authorized.
- https://xzany.itch.io/samurai-2d-pixel-art and https://jesse-m.itch.io/skeleton-pack — old assets permit game use but restrict asset redistribution; keep original private snapshot and exclude from a public source release pending permissions.

Art decision is provisional until import and visual compatibility checks; no purchase required. Keep visual identity consistent, build original arena/UI and rhythm VFX, and credit creators even where not required. For any other assets verify exact license, source, version and redistribution conditions. No unverified commercial music or music-derived files in public release. Generate original soundtrack(s) using Sound if needed; validate rights and beat maps. Keep original restricted history private and prepare a clean public release from authorized content; do not erase credits or rewrite the original group history.

## 3. Engineering priorities and architecture

1. Reliability: one authoritative match lifecycle, deterministic round resets, clean teardown, clear input/action arbitration, validated state transitions, collision/hitbox consistency.
2. Timing: DSP-clock anchored beat scheduler, monotonic beat IDs, explicit timing windows, input buffering, calibration, and shared event consumers. Separate musical event timestamp, gameplay execution timestamp, fixed physics tick, and visual impact; never describe gameplay as sample-accurate without evidence.
3. AI: state-based strategic policy (neutral/aggressive/defensive), legal action selection, player behavior model, music feature context, seeded random exploration/guards, difficulty and tunable parameters. Baselines: scripted, music-only, player-only, combined adaptive/predictive. Start with frequency and bigram transition estimates; use smoothing and a fallback for sparse data. Do not claim deep learning/RL unless actually implemented and evaluated.
4. Presentation: reusable FighterDefinition/animation adapter, action definitions with startup/impact/recovery, minimal scene coupling. Import art after mechanics baseline, not before. Add readable beat meter with early/late/perfect feedback, sound and VFX.
5. Tooling: Python analyzer CLI with pinned dependencies, schema validation, explicit metadata/time units/track duration, synthetic timing fixtures and tests, reproducible benchmark harness and machine-readable results. Support a developer-side custom audio analysis workflow; no streaming or arbitrary runtime upload required for V1.

## 4. Execution phases and acceptance gates

### Phase 1 — Preserve, baseline, and scope lock (P0)
- Inspect repository history, Unity version 6000.1.13f1, packages, Git LFS, project scene and asset provenance; work from an isolated branch or local copy, not main. Never pull restricted audio just for convenience; use approved local files or clean test fixtures.
- Create root AGENTS.md, architecture map, issue backlog and a short decision log. Record existing baseline commit and screenshots/video only with authorized assets/audio.
- Open/compile project in matching Unity installation, verify scene references, keyboard controls, menus, every fighter action, song select, restart and KO; document repro steps and severity. Confirm actual behavior before declaring runtime bugs.
- Audit source contributions and class/publication permissions; isolate restricted assets, music and teammate code until redistribution is authorized.
- Gate: reproducible baseline/build status, confirmed bug list, source and permission inventory, clean development workflow. If Unity or asset access is unavailable, explicitly report blocker and distinguish static findings.

### Phase 2 — Match and combat foundation (P0)
- Fix player and opponent movement, bounds, collision/facing and attack origin/hitbox math; unify physics strategy and prevent overlap/overshoot.
- Build action state machine and enforce one committed action per configured beat; resolve simultaneous inputs deterministically, guard and hit semantics, cooldowns, damage/hitstun, safe KO and double-KO rule.
- Centralize match lifecycle: ready/countdown, active, paused if supported, round end, restart. Stop music/beat events/coroutines at completion. Reset health, input buffers, model history, enemy counters/energy, active movement, visuals and subscribers.
- Add Edit Mode logic tests and Play Mode scene smoke tests during repair.
- Gate: repeated fights can complete and restart with no state leakage, invalid actions or new errors; confirmed P0 combat bugs closed.

### Phase 3 — Beat engine and track analysis (P0)
- Implement DSP-time scheduler with exact planned timestamps, beat ID and interval available before notifying listeners, input buffer with defined early/late policy, calibration, hitch/missed-beat policy, pause/resume and track-switch behavior.
- Fix song initialization and metadata refresh; validate beat timestamp ordering/range, missing or malformed metadata, track length, no-beat inputs; replace unverified tracks with original/cleared audio at different tempos.
- Refactor Librosa analyzer into documented CLI and schema; distinguish energy-based segment labels from verified musical structure; test synthetic metronome and known tempo/variable intervals.
- Measure scheduled versus observed beat and impact timing, drift, missed/duplicate beats, multiple frame rates and intentional hitch scenarios. Separate visual timing from audio-device latency.
- Gate: three supported tracks complete correctly, synthetic fixtures pass, no missed/duplicate events in controlled tests; at 60 FPS target p95 absolute beat event error <=33 ms under controlled conditions. Report limitations and measured hardware/timing, not claims without data.

### Phase 4 — Adaptive AI and evaluation (P1)
- Fix stale song context and history-size/repetition mismatch; represent actions/contexts explicitly, include idle and observation timing; make every policy use the same combat constraints.
- Implement strategic states, legal action selectors and predictive bigram model with smoothing, fallback and bounded adaptation. Ensure prediction never reads future/hidden player inputs. Provide seeded simulation, debug overlay/log showing state, aggression, probabilities and reasons.
- Build scripted, music-only, player-only and combined adaptive policies, plus predictable/spam, defensive, mixed and random player profiles. Compare prediction accuracy against simple baselines, attack/guard selection by energy, repeated-action punishment, win rates and action diversity. Report sample counts and random seeds, and avoid claiming improvement if not supported.
- Tune three difficulty tiers with distinct reaction/timing/strategy parameters rather than hidden unfair damage boosts.
- Gate: automated scenarios demonstrate that track context and player history can change behavior, and the opponent remains fair; quantitative report with limitations.

### Phase 5 — Character replacement and visual vertical slice (P1)
- Import preferred CC0 pair into isolated test scene; verify source licenses, sprite pivots/scales and all required animations. If mismatched, use fallback pair or original custom sprites. Design guard poses, dash/roll, hit reactions and knockout transitions for both. Build an animation adapter so visuals can change without combat rewrites.
- Align animation impact frames to scheduled beats; attacks display wind-up, impact and recovery; avoid visual-only hit detection. Add visually distinct dodge/guard/light/heavy attack, hit flash and optional screen shake with accessibility toggle.
- Build a consistent original arena/background, responsive title/song/select/tutorial/HUD/results, pause/volume controls, rhythm indicator, performance and accessibility options. Keep artwork modest and cohesive.
- Gate: all available actions have clear feedback and transitions; one fully polished arena; complete match and replay with new characters; UX smoke tests pass.

### Phase 6 — Quality, benchmarks and release candidate (P0 for shipping)
- Expand Edit Mode/Play Mode, Python unit and integration tests, malformed/empty data cases, beat-stall tests, AI determinism and invariant tests. Test frame-rate variations, long songs, at least 20 sequential rematches, resolution scaling, audio and real user controls.
- Add CI for Python tests/lint and feasible Unity tests/builds, respecting licensing/runner constraints. No claim of CI passing until a run succeeds. Build Windows package from a clean checkout. Evaluate WebGL audio/timing independently and omit browser build if quality is inadequate.
- Profile CPU/frame pacing, memory and GC on reference hardware; target 60 FPS in normal gameplay and note exact device/config. Publish reproducible benchmark CSV/JSON, summary and limitations. Resolve release-blocking defects; document any remaining noncritical issues.
- Gate: clean release candidate, verified tests/builds and reproducible metrics, no known game-breaking bugs or unhandled exceptions in defined test suite.

### Phase 7 — Public release and professional portfolio (P1)
- Create a clean public repository/release only when permissions are established; preserve the private historical project; publish source with verified redistributable assets, licenses, provenance, no private information or restricted history. Credit original team and clearly document individual continuation contributions.
- Write README with install/run, controls, architecture diagram, algorithm explanation, reproducible benchmark commands/results, screenshots and demonstration. Publish versioned Windows release, optionally validated browser build, and itch.io page; use original soundtrack and licensed art in recordings.
- Prepare a short gameplay/engineering demo, case study, résumé bullets with measured evidence, LinkedIn project entry and GitHub pin. No invented metrics, sole-author claims, or claims that a heuristic is a learned neural AI.
- Gate: external reviewer can run the game and understand the engineering work, inspect results and distinguish original group work from independent enhancements.

## 5. Portfolio outcomes and scope control

Required evidence: architecture diagram; documented design decisions; working product/demo; automated tests and CI evidence; rhythm timing benchmark; AI comparison results; original contribution log; licensing inventory and reproducible release. This serves general software engineering, game/real-time systems, AI/ML infrastructure and applied AI positions without committing to a particular career path.

Defer online multiplayer, multiple game modes, large story/levels, mobile ports, character roster, user-uploaded music, RL/deep learning, and broad progression systems until after V1. Optional stretch: one extra opponent archetype or difficulty challenge only if all release gates have passed. Do not turn Phase 5 into a separate game rewrite.

## 6. Working method

- ChatGPT: requirements, architecture review, research, feature prioritization, test plan, benchmark interpretation and portfolio wording. Codex: isolated branch implementation, tests, Unity editor/runtime work, commits, CI/build integration. Use agents in parallel only when explicitly requested/authorized and tasks are independent.
- Keep phase gate evidence with the repo and update backlog when findings change. For each task: reproduce, write/choose a test, implement the smallest coherent fix, run checks, document results, review and commit. Review broader changes at each gate; avoid unrelated rewrites.
- Final approval checkpoint: confirm build and asset compatibility before committing to the art pair; confirm exact public release scope/permissions before opening a public repository. No purchases, repo visibility changes, or public posting are authorized by this plan alone.

**First execution:** Phase 1. No gameplay edits, purchases, or public releases have occurred during planning.

## Execution overlay (V3.1)
See PHASE_SCHEDULE.md and ENGINEERING_PROTOCOL.md for the current phase, model/tool categories, estimated effort and required handoffs. The product scope and seven gates above are unchanged.

## Combat mechanics follow-up (owner request, 2026-12-26)

Deferred until the Phase 3 handoff; roadmap only, not implemented.

- **P1 — Contact and arena pressure (Phase 2 regression follow-up, before Phase 4 benchmarks):** Reproduce the enemy walking into the player and continuously pushing them toward the arena edge. Stop normal approach at contact/fighting distance; distinguish intentional attack knockback from passive body pushing. Both fighters stay within bounds and can move away freely. Retest at both arena edges and across repeated rematches.
- **P1 — Side switching and facing (Phase 2 regression follow-up):** Support intentional side changes/crossovers without clipping or uncontrolled pushing. Evaluate automatic opponent-facing while neutral/moving, preserving facing through committed actions where needed for clear inputs; mirror sprites, attack origins, guard direction and AI approach consistently. Test side changes in both directions, at boundaries, and during action recovery. Exact control rules to be decided.
- **P1 — Guard and perfect guard (Phase 4 combat design before policy benchmarks):** Retain and verify existing blocking. Define normal guard damage reduction (potential chip damage) versus a well-timed parry/perfect block that takes zero damage. Determine timing windows, input/beat integration, direction, recovery, readability and anti-spam rules during design. Benchmark both policies under the same legal-action constraints.
- **P2 — Jump and aerial crossover (Phase 4 design evaluation; Phase 5 animation integration if adopted):** Evaluate jumping, grounded/airborne states, gravity/landing, arena bounds, collision while airborne, intentional jumping over an opponent and automatic facing after landing. Decide air attacks/guards and beat integration before implementation. Do not add a mandatory feature until the core combat loop is stable.
- **Phase 5/6 follow-through:** Match animations and effects to every adopted action, and test both-facing hits/guards, passive contact, deliberate crossovers, guard damage, zero-damage perfect blocks, timing edges and repeated rounds. Tune mechanics with playtests rather than copying another game's exact rules.

## Owner playtest acceptance extension (2026-12-27)

The owner reports missing attack/defense animations and feedback, apparent death at 10 displayed enemy HP, and floating fighters. Track BB-017–020 in [BUGS.md](BUGS.md). Treat the HP/KO discrepancy as a core regression to reproduce and repair before Phase 5B; the animation, readable block/guard/hit feedback and grounding issues are mandatory Phase 5B acceptance. Verify real committed actions, both facings, both winners, HUD/HP sync, 20 rematches and the full rhythm suite in Phase 6. No new mechanics approved by this update.

## Portfolio presentation and polish quality bar (2026-12-27)

The current prototype is intentionally not the final product. Required Phase 5B overhaul: grounded and fully animated fighters, action/impact/defense feedback, redesigned mirrored health/beat HUD (BB-021), visually coherent original stage and whole menu-to-replay experience (BB-022). Verify in Windows as individual integration batches. Phase 6 includes a deliberate whole-game playtest and polish pass before the release candidate, with evidence-based refinements (BB-023), accessible and readable feedback, performance, clean build and regressions. Preserve scope: one complete arena, two fighters, three tracks and fair adaptive AI; defer speculative features unless separately approved. See BUGS and PHASE_SCHEDULE for acceptance and gates.
