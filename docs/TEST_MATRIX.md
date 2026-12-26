# Verification matrix

| Test ID | Scope | Required checks | Status |
|---|---|---|---|
| T001 | Baseline | Exact Unity version, packages, C# file list, scene exists and builds; no missing project scripts | Static inventory and fallback compiler passed; normal editor opened Main and entered Play Mode; standalone build pending |
| T002 | Input/movement | Left/right, facing, collision, arena edges, input spam, menu gating | Partial - approach and short D/J inputs observed; held-key edge tests pending |
| T003 | Combat | Hit/miss, guard, damage/health, simultaneous inputs, KO, double KO, both sides | Partial - both dealt damage; guard reduced a hit to 2; enemy victory observed |
| T004 | Round lifecycle | Select track, start, stop, restart repeatedly (20), change song, no lingering actions or movement | Partial - KO, replay Keep Song, full HP/position reset, fresh move history verified once |
| T005 | Timing | Synthetic known beat fixture, scheduler error by FPS, missing/duplicate count, long-track drift, hitch policy, calibration | DSP scheduler implemented; 8 local beat-map timestamp checks pass; quantitative timing pending |
| T006 | AI | Repeatable seeded profiles; legal actions; song changes; reset; prediction accuracy and policy comparisons | Pending |
| T007 | Animation/UI | Action/impact/feedback, both facings, tutorial, resolution and accessibility | Partial - grounded sprites, Start/song menu and damage feedback verified; animation/visual polish pending |
| T008 | Release | Clean Windows build, reproducible setup, license inventory, CI; WebGL only if test passes | Pending |

Record command/date/environment, expected result and observed result for each execution. Runtime failures and incomplete tests are not passes. Baseline audit: `python Tools/baseline_audit.py --root . --output ../work/baseline-audit.json`.

## Baseline evidence (2026-12-25)

- `python -m unittest discover -s Tools -p 'test_baseline_audit.py' -v` — 4/4 passed.
- Static audit above — exit 0, 20 files, 41 dependencies, 13 recognized custom scene script GUIDs, no missing script metadata or media pointers. GUID validation is not Unity import validation.
- `python Tools/compile_static.py --root . --reference-project <matching existing Unity-generated Assembly-CSharp.csproj> --unity-editor-data <Unity 6000.1.13f1 Editor/Data> --output ../work/Assembly-CSharp.Baseline.dll` — exit 0, 20 project scripts and 289 previously generated Unity reference assemblies; six warnings (serialized fields reported unassigned, unused fields). No editor source generation/scene import/build/playtest performed.
- Unity batchmode (`-batchmode -nographics -quit -projectPath <isolated copy> -logFile <baseline log>`) — exit 199, IPC license connection timeout. No project compilation/playtest occurred in editor. Restore normal-session Unity Hub access before claiming T001 passes.


## Live repair evidence (2026-12-25, Unity 6000.1.13f1 DX12)

1. Opened Main scene (initially Untitled/blue), selected existing local 8 Bit Music entry. Baseline enemy approached and player HP dropped to 90.
2. After lifecycle repair, Unity recompilation showed 0 errors / 2 unused serialized-field warnings. Attack and block both logged. Enemy won at 0 player HP. Play Again -> Keep Song restored 100/100 for both, positions reset. Next attack history was exactly "attack" rather than previous round "block, attack"; guarded enemy lost 2 HP.
3. After movement/facing correction, repeated D/J taps: player HP 60, enemy HP 66, 4 attack records; no runtime errors; separate fighter positions observed.
4. After scene corrections, Start -> song list -> 8 Bit Music -> grounded fight verified, repeated D/J taps yielded player 80 HP and enemy 76 HP; 0 runtime errors shown. Unity left at start menu in Play Mode. Key holding not available in UI automation.
5. Ran python -m unittest discover -s Tools -p 'test_*.py' -v: 8/8 passed; scene menu attachment/activation, shared ground height and existing beat timestamp validation are static checks.
6. Post-fix baseline audit PASS. Fallback compilation PASS, 20 scripts, 289 references, 4 warnings. Diff reviewed; no full build or comprehensive Play Mode automated test.

These are smoke tests, not proof of exact timing, AI fairness, all songs, all movement cases or release quality.
