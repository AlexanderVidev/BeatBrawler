# Phase 5G.6 loop and elapsed fight verification

Windows Unity 6000.7.1f1, asset-complete Phase5Windows, 2026-12-29 local time. Targets: 1/1 EditMode + 48/48 PlayMode + 7/7 supplemental Main = 56/56. Six long standalone soundtrack sweeps excluded. Main included actual full-track PCM seam check, shortened live-loop probe, all 36 map/fighter/difficulty/full-song launch/rematch combinations, menu routing, HUD, training lifecycle and both tutorial paths.

| Track | Source beat region (end exclusive) | PCM period (s) | Beats | Max absolute last-to-first PCM sample delta |
|---|---:|---:|---:|---:|
| Lantern Drift | 12–188 | 110.004535 | 176 | 0.000458 |
| Prism Drive | 4–244 | 120.012336 | 240 | 0.001282 |
| Voltage Rush | 0–304 | 121.544853 | 304 | 0.005157 |

Existing approved local audio was cropped in memory at phrase boundaries with a 35ms (or shorter as required) pre-beat seam blend. No music assets were replaced or uploaded. Original tracks/maps remain available for independent natural-end tests. Import setting is Decompress On Load for the three full tracks; memory profiling and subjective listening remain required. The three authored periods deliberately omit intro/outro sections. Loop duration is displayed in match setup, not original file duration.

Offline C# production BeatSchedule probe used the actual beat maps and frame-rounded regions at 44100 Hz: 3 cycles each, 528+720+912=2160 unique monotonic beat IDs; tested input before every beat, source-index mapping, multi-cycle hitch coalescing and pause deadline shift. The checked-in PlayMode cyclic test separately covers no duplicate beats, correct mapping, strict lead and pause/hitch behavior. This is schedule verification, not a physical audio latency measurement.

Real Main live probe temporarily shortened each selected region to four beats and observed two actual loops with IDs 0–8, same HP and position, elapsed timer continuing, then real KO with frozen time. Production PCM full-length regions were built and sampled before the shortened runs. 1080p HUD/result screenshots inspected (including correct 100/90 HP and elapsed then 100/0 HP, victory, frozen duration and rematch/setup/title). PlayMode tested both KO winners, already-both-zero draw, sequential KO immunity, 20 rematches, pause timer freeze and standalone natural end. Actual reciprocal lethal hit callbacks are still serialized; 5G.7 must implement/test simultaneous contact adjudication rather than claim its acceptance.

XML SHA256:
- editmode.xml: 7E7D6D770F971B032119551DFCBB208201C8F60D29889B0214C6C909871271AE
- playmode.xml: E0277DF7CAE8DF25C2B16C1569AF7690FD969018E0CA712FD60041BE5BA89DF4
- main-scene.xml: 915F8B4F9593909AB633DB5E423F08426D165B182E90BA0FBC954AFB3852B61F

Open: physical audio review across two actual full periods per song, audible musical phrasing and mix, timing p95 full six tracks, physical keyboard/mouse, 720p, hardware memory/performance and integrated owner acceptance. Do not claim the repeat is imperceptible from sample delta alone.
