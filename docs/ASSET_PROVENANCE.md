# Asset and release provenance

## Phase 5E — 2026-12-28

Lantern Drift, Prism Drive and Voltage Rush are new instrumental OpenAI Sound generations for Beat Brawler. Each is 125 seconds. Game copies use 44.1 kHz Vorbis quality 4 with 1.5 dB attenuation. Maps were analyzed from the encoded copies with Tools/audio_analyzer.py. For Prism Drive only, use bpm=120 and trim=False in librosa.beat.beat_track. Default trimming dropped the final 29 seconds despite a clear 500 ms pulse in the envelope. The other maps use automatic detection. Confirm by ear in Unity before acceptance. Distribution review remains open.

Sunset Relay uses original procedural pixel scenery. Ember and Frost are display names for existing F0 and F1 assets under the same staging and attribution rules. No new third-party art.

Private course baseline only: local music/audio, music maps, character sprites and background assets remain in the historical project/copy. Verify license/permission before any public source, recording or build. Do not publish raw third-party assets or tracks without confirmed authorization. No protected music downloads from external sources.

| Item | Source | Status |
|---|---|---|
| Samurai | https://xzany.itch.io/samurai-2d-pixel-art | Game use permitted; raw asset redistribution restricted. Replace for public source. |
| Skeleton | https://jesse-m.itch.io/skeleton-pack | Game use permitted; raw pack redistribution restricted. Replace for public source. |
| Martial Hero 3 | https://luizmelo.itch.io/martial-hero-3 | Selected CC0; actual archive and license inspected. See PHASE_5A_ART_DIRECTION.md. Staged outside Assets; not imported. |
| Medieval Warrior (original candidate) | https://luizmelo.itch.io/medieval-warrior-pack | Superseded by Medieval Warrior Pack 3 after file inspection. Not imported. |
| Existing songs/related metadata | Local course project | Rights unverified. Retain privately; replace with original/cleared music and newly generated analysis for release. |
| Background/fonts/UI assets | Local course project | Audit provenance and bundled license before reuse. |
| Original group code | Git history/course report/slides | Preserve contributors and confirm publication authorization. |

## Phase 3 development soundtrack

Slate Circuit, Copper Current, and Static Relay are original 36-second instrumental generations made with OpenAI Sound for this project. The Unity assets in `Assets/Songs/Phase3` are Vorbis encodes of those generations. Their accompanying beat maps were analyzed from the checked-in encodes. The track estimates are 95.7, 120.2, and 152.0 BPM respectively. Decoding, peak level and the asset GUIDs were checked in the development workspace. Perceptual alignment in Unity and the distribution review remain pending.

## Phase 5A approved candidate inventory

| Item | Source | Status |
|---|---|---|
| Medieval Warrior Pack 3 | https://luizmelo.itch.io/medieval-warrior-pack-3 | Selected CC0; actual complete archive, embedded license and sprite dimensions inspected. Staged outside Assets; not imported. |
| Dark forest | https://val-demar.itch.io/dark-forest | Creator listing CC0; original archive contains five 512×360 RGBA PNGs and Aseprite source; verified and staged. No embedded license file; retain creator listing attribution. |
| Rajdhani | https://github.com/google/fonts/tree/main/ofl/rajdhani | OFL 1.1; unmodified official Regular/Bold TTFs, original OFL.txt and METADATA.pb packaged and staged. Retain copyright and license in source/build. |
| Original UI/ground and VFX | Project-authored | Planned in Phase 5B. |

All four source archives passed ZIP integrity and SHA-256 checks. Exact archive hashes and source URLs are in [manifest](../ThirdParty/Phase5A/manifest.json). Full art direction: [Phase 5A](PHASE_5A_ART_DIRECTION.md). Legacy prototype asset restrictions and source permissions remain unchanged.
