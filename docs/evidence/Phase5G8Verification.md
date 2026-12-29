# Phase 5G.8 integrated baseline (2026-12-29)

Source: `db33d0ff8d9717f5c4661ec3c1b73470eddf113d` on main, asset-complete isolated Phase5Windows project; real Windows Unity 6000.7.1f1. Compared 41 gameplay/test C# and beat-map files plus Main scene, damage prefab, editor build settings, Unity version, package manifest and lockfile against GitHub blob hashes (47 matches; normalized line endings when needed). Supplemental Main source matched the checked-in evidence fixture. No production source changes in this checkpoint.

## Full unfiltered Unity results

| Suite | Passed | Failed | Skipped |
|---|---:|---:|---:|
| EditMode | 1 | 0 | 0 |
| PlayMode | 68 | 0 | 0 |
| Supplemental Main | 32 | 0 | 0 |
| Total | 101 | 0 | 0 |

Removed both prior test-name filters; editor runner executed whole assemblies. PlayMode runtime 529.4 s; Main 237.6 s. Original XML retained in local `work/5g8/full-suite`.

| Live standalone track | Beats | p95 ms | max ms | Missing / skipped / duplicate |
|---|---:|---:|---:|---|
| Slate Circuit | 51 | 20.39 | 20.68 | 0 / 0 / 0 |
| Copper Current | 72 | 20.53 | 21.26 | 0 / 0 / 0 |
| Static Relay | 87 | 20.24 | 21.26 | 0 / 0 / 0 |
| Lantern Drift | 197 | 20.38 | 21.26 | 0 / 0 / 0 |
| Prism Drive | 250 | 20.53 | 41.58 | 0 / 0 / 0 |
| Voltage Rush | 310 | 20.39 | 29.96 | 0 / 0 / 0 |

All first trials passed; six standalone one-shot tracks ≠ listening to normal fight loops. Largest DSP frame gap was 42.67 ms on first five and 362.67 ms on Voltage Rush; no missing IDs. Preserve p95 ≤33 ms and zero skipped/duplicate gate.

## Main scene observations

- 16 repeated moving jumps: floor, body and transform all -2.4000 on landing, peak -0.2522. Both frame-cap cases and injected elevated body recovery passed.
- Standard repeated attack profiles at gaps 1.15 and 2.35: 20 taps, 10 legal strikes, 10 rival strikes, HP 0/80 both. Retreat profiles: 10 warnings, maximum lead .178 seconds, 10 rival strikes, HP 0/80 and 0/90.
- Timing-aware profile: 12 guard inputs, 20 strikes, HP 36/0. This is one deterministic-input trial, not proof of universal balance.
- All existing map/fighter/difficulty/full-track combinations; both side tutorial routes, actual tutorial loop retention, shortened authored-loop boundaries, menu options, heavy control A/B, damage, guard and KO checks passed.

## CLI and Python

- Python: `python -m unittest discover -s Tools -p 'test_*.py' -v` from asset-complete project. 9 passed, 2 skipped due to missing audio analyzer dependencies (librosa); no failure.
- CombatCadenceCheck on the installed Unity .NET 10 SDK: passed difficulty order, recovery, movement/jump, and tutorial contract; 30 seeds × 2,000 beats legal decisions Easy 12,437, Standard 20,818, Hard 23,280. Historical charge-prototype report not current tuning.
- TimingCheck compiled identical checked-in source against installed .NET 10 via a temporary local project (repository targets .NET 8; SDK not present). All six authored maps at simulated 60 FPS: 967/967 unique dispatches; p95 15.403–16.015 ms. Synthetic intentional hitch skipped 3 with matching accounting; no misrepresented live result.

## Remaining acceptance

5G.8 unfiltered Windows baseline: 101/101 Unity 6000.7.1f1 cases (1 EditMode, 68 PlayMode, 32 supplemental Main), no failures/skips/inconclusive. All six standalone full-duration sweeps dispatched 967/967 unique beats, no reported skips; live p95 20.24–20.53 ms, worst single dispatch 41.58 ms (Prism Drive). Voltage Rush observed a 362.67 ms DSP frame gap without missing a beat; no timing gate relaxed. Deterministic CLI all six maps p95 15.403–16.015 ms, no duplicate/skipped beats at 60 FPS; cadence benchmark passed. Python 9 passed, 2 dependency-gated skips (librosa unavailable). Main verified both edge/facing/ground profiles, 16 moving jumps returning to -2.4000 and peak -0.2522, both Standard spam probes ending player/rival HP 0/80, both retreat probes 0/80 and 0/90, and timing-aware profile 36/0. All map/fighter/full-song/difficulty launch combinations and existing menu, training, heavy, block, KO and shortened loop regressions passed. At the baseline checkpoint, owner physical input, 720p/rendered result variants, settings persistence follow-up, full audible repeat/mix and heavy-control approval remained open.

[Owner checklist](Phase5G8OwnerPlaytest.md). Phase 6 remains blocked; no claim of full physical play or audible seam acceptance.


## Focused follow-up and Windows playtest build

**5G.8 follow-up checkpoint (2026-12-29):** 9/9 focused supplemental Main cases at 1280×720 and 1/1 at 1920×1080 passed, including new `SettingsPersistenceAndAllResultRoutes`. Combined with the unfiltered baseline: 102 distinct Unity cases, 111 passing executions, zero failures. Settings save/restore and restart, victory/defeat/draw, frozen timer, rematch reset and title route verified in the runtime. Fresh menu, tutorial and result captures reviewed; no observed clipping. Standalone Windows build succeeded (0 errors, 12 warnings, 118,702,661 bytes); launched successfully into the title screen. Build is local at `outputs/BeatBrawler-5G8/BeatBrawler.exe`; no binary added to GitHub. Owner physical gameplay, audible full-period seam/mix, actual application-relaunch settings persistence, subjective visual/combat feel, and heavy-control decision remain open. Phase 6 stays blocked.

The additional Main fixture checks saved PlayerPrefs on resume, retained settings after round restart, all three result states, frozen duration, rematch HP/reset and title routing; it restores prior preferences. Genuine physical input and full application-relaunch persistence are not inferred from the fixture. Raw XML and capture files stay local. Review of the 720p and 1080p captures is not a substitute for owner visual preferences or full audible loop acceptance.
