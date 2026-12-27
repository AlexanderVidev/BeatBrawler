# Phase 5A — Art direction and asset handoff (completed 2026-12-27)

## Decision

Use **Martial Hero 3** as player and **Medieval Warrior Pack 3** as opponent, both by LuizMelo. This replaces the original proposed Medieval Warrior Pack 1/1.2 (not the same pack). Inspecting the actual files showed the original 1.2 is an add-on with five sheets rather than a complete character; its scale is about twice the hero's. The newer warrior has matching native proportions and the complete core animation set. Both chosen packages are free, CC0, carry embedded license statements, and are included unchanged outside Unity Assets for reproducible Phase 5B import. Credit the artist in the game and README.

Scope: one polished, playable original rhythm-duel arena. No gameplay rules, input timing, AI or scene changes in this phase. Phase 4 implementation is on `phase-4-adaptive-ai` at `41c9ebc4233baa8786cdfc03848d3b2c3ec68c00`. Its own recorded new Unity/edge verification is outstanding; owner reports Phase 4 complete. Do not represent the runtime gate as independently passed; rerun before merging gameplay changes into main or modifying scenes.

## Asset comparison

License is a hard gate (commercial use and raw redistribution for a future public-source repo). Then prioritize native-scale compatibility, core action coverage, clear silhouette, and integration cost. Rankings are qualitative design judgments, not empirical scores.

| Pair/opponent | License | Coverage | Compatibility | Decision |
|---|---|---|---|---|
| Hero 3 + Medieval Warrior Pack 3 | CC0 in both archives | 9 sheets each; no explicit guard | Actual idle heights about 41 / 38 px, matching pixel detail, distinct silhouettes | Selected |
| Hero 3 + Fantasy Warrior | CC0 listing | 9 sheets; no explicit guard | Listed 27×45 px; not downloaded | Fallback |
| Hero 3 + Martial Hero 2 | CC0 listing | 7 sheets; no explicit guard | Same creator, less varied opponent silhouette and fewer attacks; not inspected | Fallback |
| Hero 3 + original Medieval Warrior 1/1.2 | CC0 listing | 1.2 alone lacks core clips; separate base download timed out | Add-on run silhouette ~76 px tall; mismatched scale | Rejected |
| Existing samurai + skeleton | Game-use permits; raw redistribution restricted | Incomplete prototype wiring | Existing mismatched animation/readability | Retain historical local assets only |

## Verified archives and sprites

- `ThirdParty/Phase5A/Martial Hero 3.zip`: SHA-256 `45ca3c5f89e7fdbdff1e1fd0b5c67db2ecaa8ad6ca061fd7f5ac740db18a8696`. Source https://luizmelo.itch.io/martial-hero-3 (download dated 2021-06-24).
- `ThirdParty/Phase5A/Medieval Warrior Pack 3.zip`: SHA-256 `cde894266c7d8cd696640e451681e06059f933073644669ac89e61033fb54fbd`. Source https://luizmelo.itch.io/medieval-warrior-pack-3 (download dated 2021-02-11).
- Both archives contain License.txt. CC0 deed: https://creativecommons.org/publicdomain/zero/1.0/. Archive contents and alpha bounding boxes checked locally. Artwork not modified or imported yet.
- Hero 3: horizontal 126×126 native cells, idle ground feet bottom edge y=82 (top-down image coordinate), normalized bottom pivot y=(126-82)/126=0.3492; start x=0.5 then visually adjust around body center (not weapon bounds).
- Warrior 3: horizontal 135×135 cells, idle ground edge y=86, normalized bottom pivot y=(135-86)/135=0.3630; start x=0.5, confirm foot/contact alignment.
- Native idle heights measured from opaque silhouette, including equipment; use uniform pixels-per-unit for both and verify world height and current collider dimensions separately. Do not use whole transparent sheet as body collider. Retain cell canvas; no tight trimming per frame. Unity Sprite Mode Multiple, grid by cell size, point filter, compression None, mipmaps off, alpha transparency, stable pivots; clip lengths based on actual frame counts. Start same PPU (e.g. 32 only if it fits existing world/collider scale) and validate both fighters in staging scene. Ground edge is not exact pivot proof: manual frame and both-facing inspection required.

| Gameplay state | Hero 3 | Warrior 3 | Integration |
|---|---|---|---|
| Idle | Idle (10) | Idle (10) | Loop and enter after recovery |
| Move | Run (8) | Run (6) | Loop based on actual movement, not input alone |
| Attack | Attack1 (7), 2 (6), 3 (9) | Attack1 (4), 2 (4), 3 (5) | One readable attack first; third clip is optional visual variation, not new combat action |
| Guard | None | None | Original held-guard pose adapted from own licensed frames; distinct small shield/brace icon and ring, avoid showing active swing |
| Hit | Take Hit (3) | Get Hit (3) | One-shot based on damage event; guard feedback separately |
| KO | Death (11) | Death (9) | One-shot, hold final state; reset on rematch |
| Optional future jump | Going Up / Going Down (3 each) | Jump / Fall (2 each) | Don't enable now: Phase 4 deferred jumping, crossing and perfect guard |

Attack sprite impact frames and visual telegraphs must align with the existing committed beat action/physics strike; no animation event may apply authoritative damage or modify action availability. Phase 5B identify weapon contact visually (e.g. warrior attack1 third frame is a candidate, not a verified timing mapping). Drive animation adapter with authoritative action and outcome, do not introduce root motion or change fixed-tick body traversal. Lock direction through attack/guard if necessary without changing current gameplay semantics. Preserve one action per beat, existing buffered inputs, ordinary guard chip, no crossing, subsequent AI tests.

## Cohesive visual concept: Echo Grove

A dark forest duel at dusk, slate-blue silhouettes and a low-contrast fog, amber lanterns and a level stone stage. Original rhythm lighting accents pulse on committed beats without scaling or relocating hitboxes. Player muted olive/warm accent, armored opponent cool blue; strong silhouettes against dim background. Fixed camera, 16:9 target; fighters visually occupy ~20–25% of screen height, clear action space and unobstructed floor. Use consistent native pixel scale and nearest filtering; integer-scaled pixel camera where practical. No distracting scroll on static camera; parallax layers give depth, optionally slow ambient drift. Ground/collision is a separate flat platform and not inferred from sprite transparency.

Palette: deep navy #101827, slate #26384E, muted forest #405C59, warm copper #F5B36B, cool cyan #65D8E8, pale cream #F4F0E6, damage #E76C65. Outcome and rhythm semantics must use shape/text as well as color.

| Element | Source / design | Status |
|---|---|---|
| Background | Dark forest by Val_DeMar (Vladimir Hovakimyan), https://val-demar.itch.io/dark-forest, creator listing CC0, five blue-toned layers | Archive acquired, hash and five layers verified; import pending |
| Stage | Original flat stone platform and lantern/beat details; optional CC0 stony tile candidate https://alfihar2026.itch.io/free-pixel-art-tileset | Original is preferred to avoid extra asset dependencies; candidate listing only |
| Typography | Rajdhani, https://github.com/google/fonts/tree/main/ofl/rajdhani, SIL OFL, retain copyright and OFL text if bundled | Regular and Bold official files acquired; OFL text and metadata included; import pending |
| UI | Original clean arcade panels, no third-party UI dependency | Build with uGUI/TMP and custom graphics |
| Combat feedback | Original pixel sparks, guard ring, damage numbers, beat indicator. Optional CC0 sword-slash sprites https://skulitom.itch.io/sword-slash-pixel-fx | Listing verified; prefer original effects and use no bundled audio unless separately cleared |
| Music | Already integrated original Phase 3 soundtrack: Slate Circuit, Copper Current, Static Relay | Preserve; no new music scope |

## UX and accessibility

- Title: Beat Brawler, Play, Settings, How to Play, Exit; track/difficulty selector with actual BPM and clear start button, no fake features or extra modes. Use existing menu lifecycle.
- HUD: opposing health bars and numeric values, track title/BPM/difficulty, centered beat lane with approaching beat markers and count-in; show existing input acceptance/judgment only if sourced from engine (do not invent perfect/parry or late scoring absent actual implementation). Keep combat screen legible at 1280×720 and 1920×1080.
- Footer hints: movement A/D or arrows, J attack, K guard, Escape pause; tutorial shows 200 ms pre-beat buffering and count-in.
- Pause menu: Resume, existing settings such as music volume if implemented, return to menu with safe lifecycle. Results: winner/draw, Play Again / Change Track and Exit; clear reset.
- Readability: high contrast, no color-only health/beat cues, concise instructions; separate hits and guards by shape/label; offer reduced flash/screen shake and independent volume if practical. Cosmetic options cannot alter physics/timing.
- Developer-only diagnostic overlay for policy choice and benchmark metrics, off by default; no FPS/accuracy claims unless measured.

## Phase 5B implementation batches and gate

1. Verify Phase 4 new Unity tests (13 expected incl. parameterizations if unchanged; confirm runner actual count) and live reactive contact both edges before changing scenes. Save baseline evidence and preserve source branch.
2. Import only selected archive sprites and author per-fighter asset definitions/cell slicing metadata with license attribution; developer source archive is canonical. Track actual PNG imports through Git LFS and new metadata. In staging scene inspect idle anchor, collider fit, both facings and pixel size. Use the verified five-layer background; do not retain uncleared historical assets in release build.
3. Implement isolated visual adapter and animation controller. Test all legal actions, hit/guard/KO, 20 rematches, both facing directions and no late events. Assert gameplay state and timing unchanged from Phase 4. Character/guard artwork adjustments must be original or CC0-derived and documented.
4. Build Echo Grove backdrop/level/UI with beat-clock driven feedback. Replace old menus, fonts, UI and background with cleared content. No new mechanics; optional crossover/parry/jump remain deferred. Keep 3 original tracks, all four AI policy modes and difficulty options accessible only where appropriate.
5. Re-run full Unity test suite and Main manual test, all three rhythm tracks, contact stress, both victory outcomes, rematch, track/difficulty switching and pause. Compare timing p95 <=33 ms under new visuals. Verify screen sizes, contrast and keyboard usability. No claiming final release or clean-clone build until Phase 6.

Phase 5A status: COMPLETE — visual direction selected, all four source archives acquired and verified; all source licenses recorded. Unity visual compatibility and runtime acceptance belong to Phase 5B. Phase 5B is Codex medium reasoning after Phase 4 runtime gate; ChatGPT for visual review as needed. No changes to Unity Assets or gameplay code in this research branch.

## Final source verification and integration detail (2026-12-27)

All four archives pass ZIP integrity checks and match the SHA-256 values in `ThirdParty/Phase5A/manifest.json`. Total asset cost: $0. Sources remain outside Unity Assets until Phase 5B.

- **Dark forest:** `ThirdParty/Phase5A/dark_forest.zip`, original creator archive. Five RGBA PNGs, each 512×360, plus the source Aseprite project. Layer 1 is fully opaque, layers 2–5 have genuine transparent regions (last also has semitransparent pixels). Stack in numeric order from far to near; use nearest filtering, keep aspect ratio, crop/extend deliberately to fit 16:9, and validate floor/readability before considering subtle ambient drift. Do not use vegetation pixels as collision geometry. Creator's listing explicitly declares CC0 1.0; the archive contains no separate license text. Record the listing and attribution in shipped credits.
- **Rajdhani:** `ThirdParty/Phase5A/Rajdhani-source.zip`, locally packaged from unmodified Google Fonts repository source files (not an original publisher ZIP). Regular and Bold TTF, version 1.201, both parsed successfully and cover ASCII; retain original OFL.txt and metadata. Copyright 2014 Indian Type Foundry. Distribute license and copyright with source and build; do not sell fonts by themselves. Use Regular for labels and instructions, Bold for headers, health and timing. Check TMP glyphs for symbols used; substitute text or drawn marks if unsupported.
- Stage, beat accents, guard visual, menu panels and sparks are original project-authored graphics for Phase 5B. Do not download the optional asset candidates unless a clear need and license check emerges.

### Layout contract (16:9, reference 1920×1080)

- Separate world and screen-space HUD; top corners show mirrored opponent/player health with names and actual HP counts; top center shows track and BPM plus difficulty only where applicable. Keep text at least 24 px nominal for primary HUD at 1080p; scale at 720p.
- Centered beat lane directly beneath HUD, with clear target mark and approaching beat markers driven from existing song clock; count-in and pause freeze reflect scheduler state. Leave the middle clear for combat readability; preserve current world bounds and no-crossing rules. Original flat stone foreground and lanterns frame the action without masking feet.
- Keep one consistent panel system across menus, pause and result. Do not add game modes, parry/jump mechanics, cosmetic claims, or timing grades not supported by current gameplay.
- Acceptance evidence: paired screenshots at 1280×720 and 1920×1080, both fighters facing either way in staging, hit/guard/KO state recording and Unity regression results. Store only appropriate evidence, not private legacy media. Actual import, screenshots and runtime tests are not performed in Phase 5A.

### Handoff

Start Phase 5B from this art-direction branch (or an explicitly reconciled descendant of current Phase 4 integration), preserving Phase 4 gameplay semantics. Record the owner-reported Phase 4 completion and confirm its outstanding new Windows Unity test/edge results before modifying runtime assets or scenes. Use Codex medium reasoning for source and editor integration; use ChatGPT for live visual review after the implementation checkpoint. No changes to gameplay/Unity assets made in this phase.

## HUD upgrade and portfolio-quality polish addendum

Health bars must be visibly modern and coherent with Echo Grove, not merely functional. Use mirrored, high-contrast bars at screen-safe corners, clear player/opponent name and current/max HP, readable low-health state, clear actual damage and guarded/chip hit response. Color is supplementary; display numbers and shape/text cues. Optional cosmetic damage trail must lag only the decorative layer, while authoritative fill and number update immediately and KO reads zero. Position the centered rhythm lane under the top HUD, include actual track/BPM/count-in/status and keep combat unobstructed. Maintain consistent panel style, fonts, background/foreground depth, grounded sprites and original VFX across title, track selection, fight, pause, result and replay. Verify 720p/1080p; reduced-flash and volume settings where feasible. Phase 5B mandatory; Phase 6 polish and release acceptance. No new mechanics or art implementation in this documentation revision.
