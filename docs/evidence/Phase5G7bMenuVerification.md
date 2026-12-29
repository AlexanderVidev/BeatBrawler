# Phase 5G.7b — Menu verification

Date: 2026-12-29. Isolated asset-complete Phase5Windows project, Unity 6000.7.1f1. Starting branch commit `76893c4a214d4ed1b2ece51b1d5f7a02a5bf2bc3`.

5G.7b implemented: original angular navy/mint/gold menu theme with shared panel, button and focus treatment across title, guide, setup, chooser, pause, tutorial completion and KO results. Existing map/fighter art, routes, controls and soundtrack assets remain intact. The guide includes three labelled examples drawn by the same rhythm meter as the real HUD, green/gold input explanation, guard damage, recovery and charge instructions; default J/H remains unchanged. Main pause now uses shared keyboard/pointer navigation and adjustable music/effects sliders; settings, reduced motion, coaching and next-round experimental control toggle retained. Windows Unity 6000.7.1f1: 1 EditMode + 62 PlayMode + 11 supplemental Main = 74/74 targeted tests; six long standalone soundtrack sweeps excluded. Fresh 1080p title, guide, setup, chooser, pause, victory and tutorial completion captures inspected. Physical input, 720p, novice comprehension and full owner acceptance remain at 5G.8.

## Results

| Suite | Passed | Failed |
| --- | ---: | ---: |
| EditMode | 1 | 0 |
| PlayMode (targeted) | 62 | 0 |
| Supplemental Main | 11 | 0 |
| Total | 74 | 0 |

All three assemblies compiled before verifying Unity's imports. The Main suite included authored loop boundary, experimental control mapping, damage markers and guard, all map/fighter combinations, new menu theme/pause, HUD, real tutorial on both sides, simplified menu routes and training lifecycle. The new check verifies nonoverlapping logical action bounds, shared pause input, 5% keyboard slider increments, mouse drag clamping, reduced-effects/coaching toggles, resume/restart and setup/tutorial return; settings are restored. Inspected fresh 1920×1080 title, guide, setup, fighter chooser, pause, result and tutorial completion captures in the local verification folder. No clipping observed in these captures. The labelled examples use the same rhythm drawing helper as the live HUD; no beat thresholds or combat behavior changed.

## Remaining

The targeted suite excludes six long standalone soundtrack sweeps. Physical keyboard/mouse, 1280×720 rendering, all result variants, novice comprehension, audible loops and full cross-content/owner acceptance stay in 5G.8. No Phase 6 advancement until exit gate passes.
