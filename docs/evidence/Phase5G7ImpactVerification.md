# Phase 5G.7 Windows verification — 2026-12-29

Base: e2aa22717ea675eecabfae851f80286354839edc. Isolated asset-complete Phase5Windows project, Unity 6000.7.1f1. Roslyn compiled gameplay, PlayMode and Main supplemental assemblies. First Unity pass was interrupted by an automatic script reload; no complete result from that run is claimed.

| Run | Passed | Failed |
|---|---:|---:|
| EditMode | 1 | 0 |
| PlayMode (targeted; six long standalone soundtrack sweeps excluded) | 51 | 0 |
| Supplemental Main (targeted, original feedback label) | 8 | 0 |
| Final focused Main (BLOCK label and corrected screenshot frame capture) | 2 | 0 |

61 distinct selected cases passed across these runs; one Main damage case was repeated. New real-trigger tests confirmed reciprocal lethal hits in both creation orders, no post-KO contact in a later physics step, and separated HUD centers at edges and crossovers. Main tested normal -10 per role, raw HP changes creating no markers, overkill -5 at 5 HP, exactly one marker per confirmed ReceiveHit, no post-death marker, reset clearing, 0 perfect versus -2 held guard. Captures at 1920x1080 observed both recipient markers, perfect gold shield/0, held mint shield/-2, and zero rival HP with no residual fill. The markers can stack when hits occur within 0.75 s; these are intentionally bounded. The actual game uses the existing art and combat sound effects, not new guard or jump animation sheets. Physical 720p/1080p motion, close-range readability, timing/audio and reduced effects acceptance remain open. No change to beat windows, damage values, or the heavy button.

Raw XML hashes (local files retained):
```
editmode.xml: DE3E0ACA2AF33FE6564C7BFBB6762F672E3509400494AD41126CDCDDE5C7F762
main-feedback-final.xml: 48389C31734C37C10EC25CB4F5775B4BDB3686DB8AB413C936432320567B30F9
main-scene.xml: 5556D3795A67BE52C2C8F3255BE6FD5E2D90C3BA4966EDD347DE764CF429C8DC
playmode.xml: 1EB9F4A397E98757E32C744DC32842DDFF36CEF4A6E44D8F0FA66C9A94E3EEE7
```

Presentation capture names (local work/phase5c-captures): 1920x1080-impact-both.png, -impact-perfect.png, -impact-chip.png, -impact-lethal.png. These are controlled Main probes, not manual matches. Next: 5G.7a comparative heavy control, then 5G.7b menus/guide, 5G.8 complete acceptance.
