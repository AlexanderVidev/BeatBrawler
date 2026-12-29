# Phase 5G.7a — Heavy-control A/B — 2026-12-29

Base: 55efdb63e8d9ea5be4e3ab633248e56cff11c543. Isolated asset-complete Phase5Windows project; Unity 6000.7.1f1. Roslyn compiled gameplay, PlayMode and Main supplemental assemblies; refresh verified before final Unity run. An earlier run against the previous cached assembly is not counted.

| Windows targeted suite | Passed | Failed |
|---|---:|---:|
| EditMode | 1 | 0 |
| PlayMode (six long standalone track sweeps omitted) | 62 | 0 |
| Supplemental Main | 10 | 0 |
| Total | 73 | 0 |

## Comparative measurement

5G.7a experimental implementation: ordinary fights can opt into J tap/hold via Escape → Next fight → Restart; no mid-round remap, no persistent preference, and tutorial/default still use J/H. A tap must start and release in the same 200 ms window; holds reach 120 ms before charge can reserve a beat, then release in the next two beat windows under unchanged heavy rules. The 1,620-case deterministic comparison (40/80/110 ms press durations, 10–200 ms leads, 30/60/120 FPS, all three tempos) accepted 1,569 separate-control taps (96.9%) vs 930 unified (57.4%); zero accidental charges in the sampled grid; accepted unified taps classified 64–70 ms later on average, but both hit on the same scheduled beat. Six real Unity synthetic-track trials at 95.703/120/151.999 BPM landed 10 light and 16 heavy damage on the same beats in both modes. Recommend retaining J/H as default because the tap/hold prototype misses roughly 41% of baseline-accepted taps in this grid. Owner physical A/B preference and whether to remove or retain the test setting remain at 5G.8; do not change the default without approval.

Inputs are a deterministic grid, not human usage. Each tempo/FPS combination has 180 attempted taps: hold 40, 80 or 110 ms; physical onset 10–200 ms before the beat in 10 ms increments; three sample phases. Both modes use the same 200 ms pre-beat window and dispatch-before-input sample contract. Separate J/H counts a legal sampled key-down; unified uses the production UnifiedAttackGesture and BeatSchedule classes. Accepted unified taps require sampled release in the same beat window, no delayed light hit; measured extraMs is release minus press sample time for accepted unified taps (classification latency, not hit-to-beat latency). Data from NUnit and independently reproduced offline with those exact C# classes. Accidental charges: zero in this grid, not a proof for unbounded hold durations or hardware.

```
AB bpm=95.703 fps=30 attempts=180 baseline=165 unified=90 accidentalCharge=0 extraMs=64.1
AB bpm=120.000 fps=30 attempts=180 baseline=165 unified=90 accidentalCharge=0 extraMs=64.1
AB bpm=151.999 fps=30 attempts=180 baseline=168 unified=93 accidentalCharge=0 extraMs=64.2
AB bpm=95.703 fps=60 attempts=180 baseline=177 unified=108 accidentalCharge=0 extraMs=69.6
AB bpm=120.000 fps=60 attempts=180 baseline=177 unified=108 accidentalCharge=0 extraMs=69.6
AB bpm=151.999 fps=60 attempts=180 baseline=177 unified=108 accidentalCharge=0 extraMs=69.6
AB bpm=95.703 fps=120 attempts=180 baseline=180 unified=111 accidentalCharge=0 extraMs=70.0
AB bpm=120.000 fps=120 attempts=180 baseline=180 unified=111 accidentalCharge=0 extraMs=70.0
AB bpm=151.999 fps=120 attempts=180 baseline=180 unified=111 accidentalCharge=0 extraMs=70.0
```

Both control modes landed 10 damage at beat 0 and 16 damage at beat 3 (charge started beat 2, final rival HP 74) in six Unity actual collision trials with silent synthetic tracks at the full soundtrack BPMs. Recovery excluded beats 4–5 after heavy, eligible at 6. Gesture tests covered late and offbeat releases, threshold, single-use, reserved hold cancel, skipped/late heavy release and rearm; real player cancellation tested guard, hit, pause, jump, KO and round restart. H ignored while testing J tap/hold. Real Main setting test confirmed selection applies only after restart, no tutorial remap, and return to normal match. 1080p controlled captures: `1920x1080-control-experiment-selected.png`, `1920x1080-control-experiment-active.png`. Physical keyboard/mouse, subjective learning and final test-mode retention decision deferred to 5G.8. No source music, assets or balance values changed.

Raw local XML SHA-256:
```
editmode.xml: 96A477BC476C6EE5E0B3D255DA312811FBAD6AA70AE50CDC924F78F2F731B0AF
main-scene.xml: 5575C4E2BAC5990BCA0F865799BE10D819D86C7498C1155C003C2CF267DB248D
playmode.xml: B0414EACC42F04784CF7B7B626E9C0A7958DBE0C6727D63EA7CB402870DB1569
```
