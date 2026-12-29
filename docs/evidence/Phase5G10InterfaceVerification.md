# Phase 5G.10 — Interface redesign verification

**5G.10 — Full interface redesign (2026-12-29):** Replaced the prior chamfered button/panel style with rounded cream primary actions, outlined secondary actions, violet selection/focus, consistent type and spacing across title, fight setup, fighter chooser, guide/tutorial, pause and every result route. Setup has side-by-side map and fighter selectors and a dedicated music row. Preserved map-floor alignment, menu routes, settings and existing combat/audio rules. Rebuilt the combat HUD with mirrored continuous HP fills, portraits, actual HP, elapsed timer and an advancing rhythm marker with real green input/gold perfect-block timing windows. Ordinary fights show actual signed HP loss over the affected fighter (including gold `0` for a perfect block) and existing hit/guard effects rather than event-description cards or above-fighter action text. Visual windup/recovery chevrons and charge diamond replace routine labels; instructional tutorial and optional coaching remain. Windows Unity 6000.7.1f1: 15/15 focused supplemental Main tests at 1280×720, followed by 2/2 menu checks after shortening a guide sentence that wrapped in the captures. Fresh captures reviewed at 720p, including both map titles, setup, guide, fighter chooser, pause, result variants, tutorial completion, mirrored HP at zero/one/full and simultaneous impacts. No new 1080p or unfiltered run for 5G.10; prior 5G.8 full regression is historical. Owner preference, physical controls and audible seam acceptance still open; Phase 6 remains blocked.

## Windows results

- Unity 6000.7.1f1, real Main scene at 1280×720: 15 passed, 0 failed, 0 skipped, 0 inconclusive.
- `TitleUsesMatchingArenaGroundAndMenuActions` — passed
- `SimplifiedMenuKeyboardPointerAndFullTrackRoutes` — passed
- `MenuThemeLayoutsAndPauseKeyboardPointer` — passed
- `SettingsPersistenceAndAllResultRoutes` — passed
- `MapSurfaceAndVisualFighterSelection` — passed
- `RedesignedHudUsesExactHealthAndTimingGeometry` — passed
- `ActualHealthHudAndKo` — passed
- `GuardPresentationFollowsActualOutcomes` — passed
- `ImpactFeedbackDistinguishesPerfectAndHeldGuard` — passed
- `ImpactFeedbackReportsActualHealthLossAndClears` — passed
- `ReviewHudStates` — passed
- `CombatFeedback` — passed
- `ExperimentalControlSelectionAppliesOnRestartAndKeepsTutorial` — passed
- `ReviewRealTraining(-1.0f)` — passed
- `ReviewRealTraining(1.0f)` — passed
- Final menu text correction: both menu/route tests passed again (0 failed/skipped/inconclusive); reviewed corrected guide capture.
- New geometry test covers mirrored HP at zero/one/full, fractional fill, timing-window geometry across three tempos and numeric impact formatting. All earlier gameplay rules, effect animations and settings retained.
- Real tutorial completed from both sides. Observed title ground maps, setup, guide, chooser, pause, all result types, zero HP, simultaneous loss, perfect/chip/hit effects. Captures and XML kept locally in `work/5g10` and `work/phase5c-captures`.
- Full 5G.8 baseline remains historical, not repeated for this UI-only change. New 1080p, owner preference, physical/audio and standalone smoke acceptance not verified.

Windows standalone player build succeeded: 0 errors, 9 warnings, 118,703,173 bytes; `outputs/BeatBrawler-5G10/BeatBrawler.exe` in the local verification workspace. Previous 5G.9 build preserved. Executable startup is not independently smoke-tested for 5G.10. No build binaries committed.

Phase 6 remains blocked pending owner acceptance and remaining roadmap gates.
