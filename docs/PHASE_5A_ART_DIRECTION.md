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

## Archive verification



All four archives pass ZIP integrity checks and match the SHA-256 values in `ThirdParty/Phase5A/manifest.json`. Total asset cost: $0.

- **Dark forest:** `ThirdParty/Phase5A/dark_forest.zip`, original creator archive. Five RGBA PNGs, each 512×360, plus the source Aseprite project. Layer 1 is fully opaque, layers 2–5 have genuine transparent regions (last also has semitransparent pixels). Stack in numeric order from far to near; use nearest filtering, keep aspect ratio, crop/extend deliberately to fit 16:9, and validate floor/readability before considering subtle ambient drift. Do not use vegetation pixels as collision geometry. Creator's listing explicitly declares CC0 1.0; the archive contains no separate license text. Record the listing and attribution in shipped credits.
- **Rajdhani:** `ThirdParty/Phase5A/Rajdhani-source.zip`, locally packaged from unmodified Google Fonts repository source files (not an original publisher ZIP). Regular and Bold TTF, version 1.201, both parsed successfully and cover ASCII; retain original OFL.txt and metadata. Copyright 2014 Indian Type Foundry. Distribute license and copyright with source and build; do not sell fonts by themselves. Use Regular for labels and instructions, Bold for headers, health and timing. Check TMP glyphs for symbols used; substitute text or drawn marks if unsupported.
- Stage, beat accents, guard visual, menu panels and sparks are original project-authored graphics for Phase 5B. Do not download the optional asset candidates unless a clear need and license check emerges.

