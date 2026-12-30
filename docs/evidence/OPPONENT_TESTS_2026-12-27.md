# Opponent verification archive · 2026-12-27

This report records an earlier test environment. The [Windows results](WINDOWS_3b66a4d.md) cover the current package. See the [playtest guide](../QUICK_START.md) for current tracks and controls.

- Evaluated gameplay/test revision: `07f3c484320474cb3b090d7ee42061dcdc6def7d`.
- Environment: actual Windows Unity 6000.7.1f1 (6.7 LTS); license entitlement resolved. Asset-complete isolated local copy, original development directory not modified.
- Pre-import source comparison: 99/100 tracked files in Assets/Scripts, Assets/Tests, Packages and ProjectSettings matched the revision (raw or normalized CRLF); local ProjectSettings.asset retains Unity 6.7 serialized settings. Local Main scene and asset bindings were retained, not asserted byte-identical. The temporary supplemental assembly was named Phase4LocalMainChecks and used the exact updated diagnostic source. Test launcher was local-only.
- All actual XML reports were exported by Unity Test Runner and parsed; raw exports retained locally, not committed.

| Suite | Passed | Failed | Skipped | SHA-256 of exported XML |
|---|---:|---:|---:|---|
| Edit Mode | 1 | 0 | 0 | c889f006bc533666d803577db68239f29d34565127f3f5f3b38e8e340186d21a |
| Play Mode | 17 | 0 | 0 | c09ba073203d60c805ba96df0533900fd7c28306aea8292bd3d4a53972274a12 |
| Supplemental Main | 3 | 0 | 0 | cde24a06b939c8781adb8835ac6d4761cfe62b518b0d53371258e13696daf64d |
| Total | **21** | **0** | **0** | |

Both new CameraContractionDoesNotMoveAStationaryFighter cases, the repeated approach cases, causal AI reset, HUD/KO, 20 rematches, both winners and timing checks passed.

| Track | Delivered beats | p95 | Max | Missing / skipped |
|---|---:|---:|---:|---|
| Slate Circuit | 51 | 20.39 ms | 20.68 ms | 0 / 0 |
| Copper Current | 72 | 20.53 ms | 21.26 ms | 0 / 0 |
| Static Relay | 87 | 20.24 ms | 21.26 ms | 0 / 0 |

All track assertions passed, including exact IDs/no duplicates; no retry required; all p95 values below 33 ms.

## Actual Main-scene diagnostics

```
EDGE setup side=-1 suppliedHorizontal=0 frame=21 realTime=6.7226 dt=0.00294 player=-8.23889 playerRB=-8.23889 enemy=-5.43889 enemyRB=-5.43889 beat=-1 rawHorizontal=0.00000 camera=0.00000 size=5.00000 aspect=1.77778 leftLimit=-8.38889 rightLimit=8.38889
MAIN edge side=-1, initialGap=2.800, minGap=1.400, maxPlayerDrift=0.00000, beatDelta=10, neutralSamples=4330
EDGE setup side=1 suppliedHorizontal=0 frame=4358 realTime=15.7958 dt=0.00182 player=8.23889 playerRB=8.23889 enemy=5.43889 enemyRB=5.43889 beat=-1 rawHorizontal=0.00000 camera=0.00000 size=5.00000 aspect=1.77778 leftLimit=-8.38889 rightLimit=8.38889
MAIN edge side=1, initialGap=2.800, minGap=1.400, maxPlayerDrift=0.00000, beatDelta=10, neutralSamples=4460
```

Both drift results are below the unchanged 0.035-unit limit. No EDGE drift lines were observed. ActualHealthHudAndKo passed. The historical failure trigger is still unconfirmed; the controlled rerun is clear.

## Live smoke test and remaining limitation

Main opened in Play Mode; Start and three-track menu worked. A Slate Circuit round started with 100/100 HP each; keyboard taps A/D/J/K were sent, enemy HP decreased to 90 and damage was visible. Sustained held-key input at both edges could not be exercised through Windows desktop automation (held keys unsupported). The 21-case automated and supplemental runtime gate passed. This run predates the current fighter art.

[Full engineering roadmap](../ROADMAP.md)