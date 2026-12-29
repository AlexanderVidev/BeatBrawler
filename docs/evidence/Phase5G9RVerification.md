# Phase 5G.9R — Owner refinement verification

**5G.9R — Owner-selected refinement (2026-12-29):** Owner rejected the 5G.10 full menu/HUD redesign and selected only its compact title action arrangement, Rival naming, and numeric-only combat feedback. Restored the 5G.9 navy/amber/mint menu design, setup arrangement, all other menu treatments, segmented HP bars and two-marker beat meter. Play has centered text with no arrow; How to Play and Exit share the row beneath it, without arrows. Difficulty buttons no longer show the small selected square; existing selected fill and focus border remain. Setup identifies the other fighter as Rival (name follows selected skin). Kept numeric damage only above fighters, including mint chip and gold zero for perfect block, and retained the 5G.10 ordinary-fight visual cues in lieu of text tags. Tutorial instructions and optional bottom coaching remain. No gameplay, control, music or timing changes. 5G.10 is superseded as the design direction, with its commit/build preserved for comparison. 11/11 fresh focused Main checks passed in Windows Unity 6000.7.1f1 at 1280×720 (0 failures/skips/inconclusive); inspected actual title, all three difficulty states, Rival label, perfect-block and simultaneous hit captures. Owner visual/physical/audio acceptance still open; Phase 6 remains blocked.

## Fresh tests

- `OwnerRefinementUsesCompactTitleAndNumericFeedback` — passed
- `TitleUsesMatchingArenaGroundAndMenuActions` — passed
- `SimplifiedMenuKeyboardPointerAndFullTrackRoutes` — passed
- `MenuThemeLayoutsAndPauseKeyboardPointer` — passed
- `SettingsPersistenceAndAllResultRoutes` — passed
- `MapSurfaceAndVisualFighterSelection` — passed
- `ImpactFeedbackReportsActualHealthLossAndClears` — passed
- `ImpactFeedbackDistinguishesPerfectAndHeldGuard` — passed
- `GuardPresentationFollowsActualOutcomes` — passed
- `ReviewHudStates` — passed
- `ActualHealthHudAndKo` — passed

The pre-refresh run is excluded. The new test verifies the two adjacent title secondary actions, exact left/right alignment with Play, actual selection of each difficulty, HP fractions at 0/1/100 and numeric text. Fresh screenshot review confirms all requested visual changes; raw XML and screenshots retained locally in `work/5g9r` and `work/phase5c-captures`. No new 1080p or unfiltered run; no change to combat, input, maps, soundtrack or timing.

Windows standalone player build succeeded: 0 errors, 9 warnings, 118,703,685 bytes; `outputs/BeatBrawler-5G9-Refined/BeatBrawler.exe`. Previous 5G.9 and 5G.10 builds preserved. New executable startup not independently smoke-tested. No build binaries committed.
