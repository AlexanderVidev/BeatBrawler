# Beat Brawler — consolidated product roadmap V3.1

**Updated:** 2026-12-28 · **Current:** Phase 5G owner playtest corrections; Phase 6 is gated.
**Source baseline:** `aa5b3de` (63/63 final Unity checks and subsequent owner playtest).  
This is the current, complete roadmap for the original Unity/C# rhythm fighter. It supersedes conflicting scope and sequencing in the historical V2.0 plan and V3.1 schedule; the V3.1 engineering workflow, test discipline, authorship and release-permission constraints stay in force.

## Current state and findings

**Latest owner playtest:** See Phase 5G below for the authoritative correction scope and order. The earlier combined Windows review passed 1 EditMode, 46 PlayMode and 16 Main checks at 1080p, but the physical playtest identified real usability and gameplay problems that reopen acceptance. The previous source/plan descriptions below are retained for history where superseded by 5G.

- Phases 1–3 established a playable project, combat/match lifecycle and verified shared DSP beat scheduler/music analysis. Phase 4 implemented bounded statistical adaptive AI and seeded policy comparisons. Phase 5A selected cleared pixel art; Phase 5B integrated Echo Grove, fighters/animations, health and beat HUD, title/track/difficulty/guide/pause/result menus, normal and perfect guards, original combat sounds, settings and visual feedback.
- The previous checkpoint passed 1 Edit Mode + 29 Play Mode tests before final presentation-only corrections; all 7 Main checks passed after corrections. All three track sweeps passed. The baseline is functionally verified, not final-quality gameplay acceptance.
- Owner reports a premature invisible wall, fighters unable to pass, repetitive attacks, unreliable enemy blocking and an attack-range/edge exploit, short songs, a desire for a more polished title/HUD, less debug-like text, jumping and possible charged attacks, multiple maps and character choice. The exact combat exploit and subjective AI quality are not yet reproduced.
- The pre-5C build used a deliberately conservative **4-world-unit art inset** for both replacement fighters (capped by viewport), plus a shared opponent-body clamp that intentionally prevents pass-through. Both decisions are reopened by the owner. Preserve neutral stability, hit resolution, grounding and the beat clock while changing the traversal requirement.
- Current metadata: Slate Circuit, Copper Current and Static Relay are each **36.0 seconds**. Keep these useful short regression/practice tracks even if longer playable tracks replace or supplement them.
- Current AI uses a bounded 32-observation history of committed public player actions with smoothed action frequencies and first-order transitions, music energy/section context, seeded probabilities, range and difficulty rules. It adapts within a round; no neural-learning, persistent training or proven human-play superiority claim. Measure actual execution and player experience, not just sampled policy decisions.

## Phase overview

| Phase | Status | Deliverable | Recommended capability / reasoning |
|---|---|---|---|
| 1 — Recovery & baseline | Complete | Preserved original, runnable local project, baseline and issue inventory | Codex medium |
| 2 — Combat foundation | Baseline passed; movement scope reopened in 5C | Shared health, input, lifecycle, collision and reset foundation | Codex medium |
| 3 — Rhythm & music analysis | Verified baseline | DSP clock, track metadata, timing tests and analysis CLI | Codex medium/high for timing |
| 4 — Adaptive AI & benchmarks | Implemented and tested; real fight-quality work moves to 5D | Causal statistical prediction, policy comparisons, difficulty | Codex medium/high for algorithm review |
| 5A — Art direction | Complete | Verified art direction, asset candidates and license records | ChatGPT medium / Codex medium |
| 5B — Visual integration | Implemented, automated baseline passed; final acceptance carried forward | Playable Echo Grove slice, controls, combat poses, HUD, menus, sounds | Codex medium |
| 5C — Menu, movement, crossover & jump | Automated pass; jump and menu reopened in 5G | Better title, screen-edge travel, opponent-facing crossover and jumping | Codex medium/high for physics |
| 5D — Combat feel & adaptive AI 2.0 | Implemented; owner-confirmed balance defects, 5G | Fair range, readable defense, responsive combat, genuinely adaptive opponent; charge trial | Codex medium/high for AI |
| 5E — Music, arenas & fighter choice | Automated pass; map/selection and match flow reopened in 5G | Longer cleared tracks, small map selection and selectable fighters | Codex medium / ChatGPT creative |
| 5F — Final presentation & integration | Automated pass; presentation and tutorial reopened in 5G | Premium cohesive UI, clean HUD, effects, training and real whole-game playtest | Codex medium / ChatGPT review |
| 5G — Owner playtest corrections | **Next / pending implementation** | Grounding, fair combat, charge, clean menus, distinct maps, KO-only matches and impact feedback | Codex medium/high |
| 6 — QA, performance & release candidate | Planned; gated by 5G | Regression/benchmarks, clean Windows build, accessibility and reproducibility | Codex medium |
| 7A — Distribution | Planned, permission-gated | Authorized clean build/source release | Codex low/medium |
| 7B — Portfolio | Planned | README, demo, case study, résumé and LinkedIn | ChatGPT low/medium |

## Phase 5C — Menu, movement, crossover and jumping

*Original implementation scope. Phase 5G supersedes conflicting menu and jump acceptance details.*

**5C.1 Home-menu upgrade (first task).** Preserve the existing menu structure, content and working routes. Make the home screen visually more polished: strong game identity, integrated arena/character art, purposeful hierarchy/typography, attractive buttons with responsive hover/selection/transition states, cohesive pixel-art-inspired style, readable at 720p/1080p. Do not redesign the underlying flow just for appearance; prepare space for later map/fighter selectors without placeholder controls. Verify title, play, how-to-play, settings, back, pause/resume and result routes with keyboard and mouse. Later 5F gives the entire interface its final styling.

**5C.2 Full usable arena.** Replace the 4-unit artwork-driven inset with a measured body/ground/camera boundary that permits both fighters near each visible screen edge without clipping essential body silhouettes. A slash/particle effect may extend outside the frame; it must not determine a large invisible wall. Preserve no escape beyond ground bounds, stationary neutral input, no passive pushing, camera changes, correct positions on rematch and both resolutions. Test travel in both directions at both edges for each fighter. Do not just remove all bounds.

**5C.3 Intentional crossover and opposing facing.** Let fighters walk through one another in either direction; their bodies no longer block horizontal travel or push each other. Keep intentional hitboxes/ground contacts separate from body collision. Automatically face the other fighter (left when the rival is left, right when the rival is right); retain the last stable facing at exact overlap and flip as positions cross. Already-committed swing geometry must stay consistent with the animated action: no mid-swing hit teleport, double hit or phantom damage, with normal auto-facing resuming immediately when safe. Mirror sprite, attacks, block/guard and AI approach; handle overlap, same position, fast movement, both edges and both directions. Explicitly replace prior no-crossing assertions with pass-through/no-passive-displacement invariants; do not merely relax tolerances.

**5C.4 Jumping (adopted).** Prototype Space as the default jump input; settle exact jump height/speed after playtesting. Provide grounded/rising/falling/landing states, controlled horizontal movement in air, intentional aerial crossover, correct ground contacts and sprite poses; prevent unintended double/infinite jumps, falling off the floor, air-lock, stale airborne state on pause/KO/reset, and free invulnerability. Start with jumping as a movement action; define air attack/guard eligibility and beat rules before adding them. AI must use the same ground/air and battle rules once 5D integrates them. Use only compatible cleared animation art. Verify both fighters, jump near left/right limits and at all tempos, and verify attack/guard/hitbox direction/height against actual states.

**Exit:** visually improved home menu, full traversal/crossing, reliable grounded/airborne movement, both-facing combat, existing match/health/beat invariants and new tests in Windows. First fix/report observed defects; no unrelated game rewrite.

## Phase 5D — Combat feel and adaptive AI 2.0 (high priority)

*Original implementation scope. Phase 5G.2–3 govern the remaining combat/AI and heavy attack work.*

**5D.1 Reproduce the spacing exploit and audit combat.** Instrument actual distance, relative facing, body bounds, attack origin, active hitbox, onset/recovery, movement intents, hit/whiff and guard state at contact. Reproduce the reported situation where the enemy remains just beyond the player's usable range while attacking/evading. Compare the apparent slash reach to real hitboxes; eliminate unintentional unreachable attack positions, stale facing, false range decisions and permanent safe-distance loops. Distinct legitimate ranges are allowed only when visibly telegraphed and counterable. Fix repeated attacks that offer too little response time and unreliable blocking if reproduction confirms them. Preserve 10 base damage, ordinary 2 chip and 75 ms zero-damage perfect block as the baseline unless tuning is explicitly designed and tested.

**5D.2 Make combat skill-based and responsive.** Tune startup/impact/recovery, hitstun, fair counter windows, movement, hit confirmation, attack and guard response, normal versus precision guard, and visible effect/sound alignment. Separate guard intent, committed guard and actual mitigation. Preserve one legal committed combat action per beat and shared DSP timing; no animation-driven extra damage. Ensure jumping and crossover don't cancel recovery or create an unblockable exploit.

**5D.3 Improve the AI's actual decisions.** Keep lawful, causal observations: prior committed actions, timing habits, current visible movement, distance, facing, reachable actions, recent hit/whiff/guard outcomes and music context — not hidden pressed keys or future decisions. Upgrade the existing 32-action predictor as evidence warrants (e.g. recency weighting, context-conditioned action sequences, model confidence and fallback), and improve tactical state selection: close space, hold viable range, defend reliably, punish predictable spam or over-defending, retreat/reposition, counter, occasionally jump and use attacks with clear recovery. Add anti-stall/anti-spam handling with fair, interruptible counterplay; difficulty should differ by reaction/precision, consistency, prediction and strategy rather than hidden damage boosts or omniscience. Easy must be learnable; Standard adaptive and balanced; Hard more capable but punishable. Training mode may use scripted attacks and guards rather than an unpredictable adaptive opponent. Do not claim reinforcement/deep learning without an evaluated implementation.

**5D.4 Charge attack (recommended prototype, conditional ship).** Keep tap J as the normal strike. Evaluate holding J to charge for a bounded number of beats, releasing to commit a telegraphed stronger strike on a legal beat, with a real risk/recovery cost, clear charge/impact art and sound. Specify cancel, early/late release, guard/jump conflicts, KO/pause/reset and AI parity. No damage/reach numbers locked before prototype tests. Benchmark normal versus charged attacks, guard/chip/precision and frequency/whiff/counter risk; ship only if it improves rhythm strategy without rewarding spam or destabilizing normal attacks.

**5D.5 Demonstrate adaptation and tune.** Compare scripted, music-only, player-only, baseline adaptive and improved adaptive policies using identical rules, multiple fixed seeds, and attack-spam, guard-heavy, movement-heavy, alternating, mixed, random and range-exploit profiles. Report committed attack/guard rates, actual block/perfect-block frequency when attacked, whiffs/confirmed hits, recovery/counter opportunities, repeat streaks, time stalled outside usable range, damage, win rates, action diversity, prediction accuracy versus simple baselines and response to changed behavior. Test rematch/history reset, view actual decisions in a development overlay, run all difficulty tiers, and repeat the long-track tests after 5E. Human playtest remains mandatory. Avoid a claim that more aggression alone is better AI.

**Exit:** no reproducible uncounterable range or attack-spam loop, legitimate visible attacks/defense, measurable evidence of adaptive decisions, stable fair difficulty tiers and actual complete matches. Charge may be deferred with a recorded reason; core movement, jump and AI improvement cannot be deferred.

## Phase 5E — Music and modest selectable content

*Original implementation scope. Phase 5G.4–6 supersede conflicting practice-selection, map/fighter selection and song-end behavior.*

**5E.1 Longer rhythm tracks.** Target three original or verified redistribution-cleared full-length tracks of approximately 2–3 minutes, with distinct tempos and musical sections; retain the existing 36-second tracks for fast practice and regressions. Keep appropriate beat maps and validate exact duration, count/order, DSP timing, no duplicate/missed beats, start/count-in, pause/resume, restart and track-end behavior. Decide match time/round structure after playtesting: KO can end a match without requiring the full song; avoid awkward premature endings or artificial delays. Use Sound for new original music unless the existing production workflow establishes another method. No protected external music.

**5E.2 Selectable arenas.** Target two arenas including Echo Grove and one new original or cleared arena, with a distinct background/palette, cohesive visual layering, readable fighters and shared functional ground/camera contract. Selection before match, consistent spawn/edge/jump/facing behavior, no new environmental hazards needed for this scope. More than two is optional after the core is stable.

**5E.3 Selectable fighters.** Start with the two existing art-supported fighters as selectable player/rival choices, swapping roles cleanly. Use data-driven definitions for portrait, sprite clips, scale, ground pivot, hitboxes/attack properties and needed animations, with common initial combat parameters where possible. First ensure equivalent control, guarding/jumping/KO/reset and AI support for either; then consider meaningful balanced differences. A third fighter or additional roster is optional only after the two work well and assets are cleared. Include character/map selection UI and rematch/change-selection flow. No paid assets or public release without authorization.

**Exit:** full-length track target is three, with at least one longer track verified first and retained short tracks; target two coherent maps and two selectable fighters if compatible assets and gameplay pass. If a content target is blocked, explicitly report the concrete blocker and defer only the expansion, not core gameplay quality. Verify every map/fighter combo and repeat AI/timing regression on longer songs.

## Phase 5F — Premium presentation, training and whole-game integration

*Original implementation scope. Phase 5G.4, 5G.6–8 govern remaining presentation, tutorial, and acceptance.*

- **5F.1 Fight HUD:** improve mirrored health bars (frames, visual identity, immediate true HP, optional brief damage trail that never misrepresents zero HP), optional portraits, rhythm timing indicator and readable important gameplay/round feedback. Make the default overlay clean: remove routine OFF BEAT, MISS, BLOCK CHIP, attack counters/debug numbers and internal AI widget spam from ordinary matches; preserve clear visual/audio feedback, accessible shape/contrast and meaningful beat readiness. Provide opt-in teaching/debug/evidence overlays; training can retain precise text. Add settings for feedback detail and accessibility where useful. Do not make success/failure or rhythm timing unreadable.
- **5F.2 Animation & effects:** improve transitions, running/jumping/landing, actual guard poses (existing sheets currently reuse permitted frames instead of dedicated sheets), hits, slash size/alignment, KO/fall, environmental depth, subtle impactful FX with reduced-motion/flash setting, and coherent character scale/feet. Match effects to real correct actions; minimize obstructive tags. Improve lighting/palette, scenery and typography without compromising clear combat.
- **5F.3 Menu polish & real training:** preserve improved home flow; integrate track, map, fighter and difficulty selectors; consistent controls/settings/pause/rematch/result transitions and persisted preferences as appropriate. Build an interactive how-to-play/practice sequence: move, crossover, jump, timed attack, regular guard, perfect guard, counter after recovery and charge if shipped. Script predictable opponent behavior and display teaching feedback only when helpful.
- **5F.4 Mix and quality pass:** assess original music/SFX loudness and distinctness, adjust defaults and volume options, check that effects do not mask pulse. Play actual full rounds across all difficulties/tracks/maps/fighter roles. Physically hold keyboard movement and guard near both edges, test crossover/jump, timing and flow. Review 720p/1080p and both fighters' edge silhouettes. Verify all rematch/results/menu paths, round-end behavior, accessibility and all prior acceptance checks carried from 5B.4. Record issues and retest rather than claiming a good feel from screenshots alone.

**Exit:** cohesive polished original fighting game with clear controls, fun/counterable complete rounds, accessible unobtrusive UI, balanced AI, selected content, verified rhythm and complete end-to-end routes.

## Phase 5G — Owner playtest corrections (current execution plan)

The owner tested the asset-complete Windows build at `aa5b3de` after the 63/63 automated Unity pass. The live feedback below reopens acceptance. Earlier green tests remain historical evidence, not confirmation that these issues are solved. 5G consolidates the reopened 5C–5F gates and must finish before Phase 6. 5G.1 has an implemented, Windows-tested repair; physical acceptance remains in 5G.8. The other work packages are pending.

| Order | Work package | Priority | Recommended capability |
|---|---|---|---|
| 5G.1 | Reliable jumping and landing — implemented, automated pass; physical acceptance pending | P0 | Codex high for physics/debugging |
| 5G.2 | Skill-based combat and adaptive AI | P0 | Codex high for timing and AI |
| 5G.3 | Working heavy/charged attack | P1, after 5G.2 | Codex medium/high |
| 5G.4 | Simplified title, tutorial and match setup | P1 | Codex medium |
| 5G.5 | Complete map visuals and visual fighter selection | P1 | Codex medium |
| 5G.6 | KO-based match flow and results design | P0, after 5G.2 | Codex medium/high |
| 5G.7 | Damage and combat presentation | P1 | Codex medium |
| 5G.8 | Full playtest and integration acceptance | Gate | Codex medium/high + owner playtest |

### 5G.1 — Fix infinite jumping / elevated fighting (BB-016)

- Reproduce with physical Space taps and holds, consecutive jumps, walking/jumping across the rival, near both edges, both maps/roles, during hit/guard, pause/resume and KO/rematch. Record actual transform and Rigidbody2D Y, flight state, grounded floor reference, velocities and frame/fixed-tick ordering.
- Code inspection shows TryJump captures current transform Y as the floor on each takeoff. A stale/elevated transform could rebase the arc; investigate that hypothesis, including transform/rigidbody synchronization, rather than assume it is the root cause.
- Use an authoritative arena-ground/spawn reference and a single consistent position update path. Require a grounded takeoff, bounded rise/fall, landing at the original floor on every jump, no accumulated elevation and no unintended double jump. Airborne eligibility, facing, crossover and full edge travel remain fair.
- Acceptance: repeated real-controller jumps (including rapid and held Space), grounded strikes and guards after landing, hit/KO/pause/rematch safety at multiple frame rates; test both fighters. Reproduce the owner symptom first or document why it cannot be reproduced; add the regression before closure.

**5G.1 implementation and Windows automated verification:** authoritative spawn Y + deterministic flight height, synchronized two-axis Rigidbody/Transform writes for player footwork and enemy beat slides; grounded correction and round-stop restoration. Baseline: 15/16 walking jumps never rose and an injected elevated body landed 0.75 units above spawn on the first tested fighter. The elevated-body scenario is controlled; the exact original physical input sequence is not established. Corrected: all 16 moving jumps landed at -2.4000 with measured peak -0.2522; both fighters recovered from injected elevation. Simultaneous moving jumps, pause and rematch passed at 30/120 FPS target settings. Real hardware taps/holds and visual smoothness (rigidbody interpolation disabled to avoid competing writers) remain for the combined 5G.8 owner playtest. See [test evidence](TEST_MATRIX.md#phase-5g1-grounding-regression).

### 5G.2 — Stop attack spam and make enemy attacks fair and responsive (BB-026/027)

- Owner wins by repeated attacks regardless of song or difficulty and can retreat during long enemy windup, avoid swings almost every time, then strike back. Prior Main scripted pursuit independently defeated Standard at both 1.15 and 2.35 target gaps with 70 HP left after 16 taps. Owner called the attack key G once; documented default is J. Verify actual bindings, off-beat vs accepted presses, holding/repeated taps, input windows and committed strikes before changing them.
- Measure player and enemy startup, active hit, recovery, reachable range, guard, stagger, movement and actual damage. Separate normal attacks from charges. Align telegraph/impact with the beat, animation and reachable volume. Normal enemy attacks need a responsive, visible timing window, viable spacing and fair commitment. A successful deliberate dodge should remain possible; eliminate the reliable retreat-and-punish loop via timing, positioning, recovery and tactical variety, never unavoidable/excess-range hits.
- Upgrade fair causal AI to respond to completed patterns and observed movement, defend predictable repeated attacks, choose reliable approach and counter opportunities, vary offense, use appropriate blocks/precision, and respond when the player changes strategy. Do not inspect uncommitted/hidden inputs or give unexplained damage, timing or reach advantage. Easy remains approachable; Standard meaningfully counters spam; Hard is capable and readable. Retain the 10/2/0 and fresh 75 ms perfect-guard baseline unless deliberate measured tuning warrants change.
- Preserve one committed action per beat, accurate hit/whiff, mirrored attacks and recovery. If changing attack buffering, guard timing, movement commitment or recovery, specify shared rules for both fighters and verify counterplay. Avoid simply slowing the player, making all attacks heavy, or forcing wins by arbitrary difficulty multipliers.
- Acceptance: run physical and scripted repeated J, mashing/holding/off-beat inputs, guard-heavy, retreat/edge bait, crossover, mixed and timing-aware profiles across all full songs/difficulties/maps/roles; use seeded baseline comparisons and actual match results, report damage, hits/whiffs, blocks, counters, recovery, win rates and attempts vs legal attacks. No universal guaranteed win from repetitive attack/retreat; player wins remain possible through timing, defense and choices. Recheck timing clocks and frame-rate invariants.

### 5G.3 — Heavy attack (BB-028)

The owner expected a heavy attack to work. No heavy attack is implemented in the reviewed playable build; 5D.4 was an offline prototype only. Adopt a working charged-strike feature target now, after normal offense/defense is balanced. Suggested control is hold and release J on the beat, brief tap J for normal strike; settle exact charge duration, damage, reach and recovery through testing. Make charge start, ready, release, cancel and impact visually/audio distinct, include in tutorial and visible control guide. Both fighters follow the same timing/guard/recovery constraints. Test early/late release, guard, jump, interruption, pause, KO and reset; no spam/infinite charge or repeated charge dominance. If a prototype fails, revise before acceptance or explicitly agree with owner to defer; don't advertise a nonworking control.

### 5G.4 — Simplify the menu and tutorial (BB-024/023, BB-031)

- Home title screen: game name, prominent Play and How to Play, calm artwork/space; remove excess straplines, control legend, navigation hints, decorations and redundant text. Retain a small Exit utility only if needed for desktop usability. No extra player-facing main actions or clutter.
- How to Play: concise controls and two clear actions, Back and Tutorial (rename Start Training). Remove Choose Track. Tutorial completion returns to How to Play/title with Replay Tutorial if helpful; no direct track picker from training. Normal match setup comes from Play on the title.
- Play opens a clean fight setup. Label the arena selector Map instead of Stage. Show selected map visually. Remove Show Practice / Show Full Tracks and practice tracks from normal selection. Only full-length songs appear in Play. Keep short tracks internally for tutorial and regression tests, no asset deletion. Keep difficulty and direct song selection clear.
- Acceptance: keyboard and mouse navigation, no dead focus/wrap positions after removed controls, explicit back routes, no normal-match launch from tutorial, no hidden practice toggle, 720p and 1080p with no overlapping or crowded labels.

### 5G.5 — Distinct complete maps and character chooser (BB-030, BB-032)

- Echo Grove should have a forest-themed playable surface; Sunset Relay a rooftop-themed surface. Replace the common generic floor when the map changes, include foreground/ground treatment consistent with each map and visibly distinct silhouettes/materials. Preserve collision, measured ground height, shadows, spawn and screen-edge rules; don't let cosmetic tiles cause movement or floating issues. Preview must reflect the actual map including its floor; maintain map choice on rematch.
- Replace the one-line YOU Ember vs Frost / SWAP toggle with a dedicated visually obvious character selection screen or panel. Show large portraits/sprites of the two available fighters and their names (names secondary to appearance), explicit selection highlight and confirmation/back. Select the player's character directly and assign the other as the rival by default. Keep two existing fighters and shared rules for now. No need for paid or new roster assets.
- Acceptance: both choices via click/keyboard, unmistakable selected player, both maps and surfaces displayed together, both pairings playable with correct poses/ground/HP/attack geometry, persistence across rematch and no clutter. Check actual rendered pixels at both resolutions and all map/fighter/difficulty/full-track combinations.

### 5G.6 — Match ends at KO, not song expiration (BB-033)

- Remove automatic Time Up wins/draws on song end in ordinary fights. Proposed implementation: replay the chosen soundtrack with a controlled beat-schedule transition while maintaining the same round, both HP values, fighter positions, valid combat state, AI history and setup. Decide the musical handoff/count-in after listening; don't reset combat or grant accidental extra attacks, invisible free damage or a silent stalled fight. Keep the one-legal-action-per-beat rule across track boundaries and distinguish song-local beat index from match-wide progression if necessary. Tutorial loop behavior remains independent.
- End on actual KO (explicitly handle simultaneous KO), or player-requested exit/change setup/restart. Handle intentional inactivity through fair AI pressure and an accessible pause/exit route; no automatic score-based time limit. Redesign the whole round-end experience: clear winner/KO reveal, readable result and final HP, simple Rematch / Change Setup / Title, consistent visuals/audio and accessibility. No fabricated clock/score or premature result when the music ends.
- Acceptance: let every full track end with both fighters alive and unequal HP; continue combat across at least two song boundaries with unchanged health, AI history and no skipped/duplicate actions; test pause/restart/KO near boundary, both winners, simultaneous KO, rematch and tutorial. Update historical Time Up tests intentionally and retain independent natural-song-end/audio timing tests.

### 5G.7 — Clear damage confirmation and full combat visual polish (BB-021/022, BB-034)

- Show actual damage reliably on the side of the fighter receiving it: visible floating `-10` on a normal hit, `-2` on chip guard, and distinct perfect-block/0 feedback. If the player hits the enemy, the number appears on the enemy side near the enemy; if the enemy hits the player, vice versa. Follow the damaged fighter through crossover and adapt/clamp near edges. Use the actual HP delta, exactly once per confirmed impact, never on a miss or double for one hit; handle remaining HP below damage and simultaneous trades.
- Link hit sparks, pose/recoil, sound and mirrored HP bar to confirmed impact; maintain visually distinct player/rival cues even when they overlap, with readable type, contrast, minimal occlusion and reduced-motion support. Preserve empty zero HP bars. Keep routine off-beat/miss/debug monitors out of the default fight overlay. Improve strike/block/jump/landing animation readability, rhythm cue and the cohesive overall combat presentation.
- Acceptance: both directions/roles, overlapping bodies, wall hits, regular/perfect blocks, full/partial/zero HP, simultaneous attacks, whiffs, KO and resets at both resolutions. Inspect screenshots and motion/audio, not just hidden slider values.

### 5G.8 — Whole-game validation before Phase 6

Re-run updated EditMode, PlayMode, supplemental Main, Python/CLI benchmarks and physical playtests. The previous 63/63 baseline is a starting point; no fixed future count. Check all difficulties, both maps, both fighter roles and three full tracks; retain short tracks for internal tests/tutorial. Verify all six beat maps independently, loop-boundary rhythm and audio mix, user menus/keyboard, actual fight feel, and settings persistence. Include all outstanding 5C checks explicitly. Record remaining bugs, repair and rerun only the affected tests plus a final complete regression. Deliver updated playable local build and private GitHub checkpoint to the owner for another playtest.

**Exit gate:** owner-confirmed responsive and fair combat with no repeat-attack or retreat exploit, no elevated-floor jump bug, working heavy attack or explicit owner-approved deferral, clean menus and visual selection, distinct map floors, no automatic Time Up, clear damage and KO feedback, full regression and physical acceptance. Phase 6 remains blocked by this gate.

## Phase 6 — QA, optimization and release candidate

- Run full Edit/Play Mode, supplemental integrated Main, Python tests; update tests for adopted crossover/jump/charge and new content. Include malformed metadata, frame-rate/hitch scenarios, music duration, pause/resume, KO both sides, at least 20 sequential rematches, no stale events/input/AI history, real physical controls and 720p/1080p. Preserve beat-error target p95 ≤33 ms at controlled 60 FPS and measure missed/duplicate events; do not relax unrelated gates.
- Reproducible AI benchmark outputs (fixed seeds, profiles, metrics and limitations); full difficulty/track/fighter/map checks. Profile reference hardware CPU, frame pacing, memory and GC; target normal 60 FPS, fix verified bottlenecks only. Retest actual input and audio-device limitations.
- Clean Windows build with authorized local assets; verify install/launch/menus, complete fight/replay and no gameplay-blocking defects. Optional WebGL only if timing and performance gates pass. CI where feasible and licensed; record actual runs, no unverified claims.
- Record accessibility, content/asset license provenance, build/version, known limitations and acceptance evidence. Stop at release candidate until distribution rights are verified.

## Phase 7 — Distribution and portfolio

**7A:** Permission-gated clean source/build release; keep private class history and unauthorized legacy assets private. Credit original group and individual continuation accurately; versioned Windows package and optional itch.io/validated browser build only with approval, approved original/cleared music/art and no private data.

**7B:** README, run/controls, real screenshots/demo, architecture, explanation of adaptive statistical model and reproducible benchmark evidence, case study, résumé bullet points, LinkedIn and GitHub pin. Do not claim deep learning, sole historical authorship or metrics not actually measured.

## Out of scope / decision rules

Still defer online multiplayer, story/campaign, complex progression, large roster/maps, mobile ports, player-uploaded music, neural/RL redesign unless separately approved. Aim for a small excellent local duel. A charged strike is an adopted feature target subject to balanced implementation or explicit owner-approved deferral; jumping, full screen traversal, crossover, meaningful AI improvement, better home/HUD and clear normal gameplay are adopted priorities. Content targets and exact timing/damage/art choices are provisional until verified. Nothing in this roadmap authorizes purchases, external publication or use of protected assets/music.

**Immediate task:** Phase 5G.2. Address attack-spam and enemy windup/spacing using measured, causal combat rules. Carry 5G.1 physical acceptance forward to 5G.8. Do not advance to Phase 6 before the new exit gate passes.
