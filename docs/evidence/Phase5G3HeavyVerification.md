# Phase 5G.3 — charged heavy verification (2026-12-28)

Base: `e4ecc948a063bc7cfe92495d165fc0ae63ffddcf`; asset-complete Windows project, licensed Unity 6000.7.1f1. Existing AGENTS.md scope retained; changed source files were compared against the branch base. No scenes, song recordings, project settings or third-party asset files changed.

H hold through a legal beat to charge; release H in the green 200 ms lead window for either of the next two beats. One beat charge deals 16 damage; two beats deal 22 (base normal 10); chip 3/4 with 20% block, perfect 0. Rooted and unable to jump/strike/guard while charging; K cancels and can queue guard. Off-window release, unguarded contact, second-beat timeout, pause and round stop cancel; a fresh hold is required. Both fighters share hitbox envelope, active duration 120 ms and two full recovery beats after release. Standard/Hard Adaptive only choose a charge when predicted guard >= .45 and a legal strike is planned (at most once per nine beats; Standard one beat, Hard two); no live input read. Existing sprite poses are reused with distinct brace/lean, visible charge/ready/heavy labels and original non-musical charge/swing/cancel sound effects. Tutorial now has eight steps and requires a confirmed heavy contact after counter.

Windows Unity 6000.7.1f1: first targeted run 1 EditMode + 44 PlayMode + 24 Main = 69/69; after correcting tutorial counter and adding defense/timeout/adaptive charge cases, 1 EditMode + 46 PlayMode + 4 focused Main = 51/51. Across both runs, 72 distinct targeted cases passed (1 EditMode, 46 PlayMode, 25 Main); six long soundtrack sweeps remain excluded. Actual adaptive guard-heavy probe: rival started at beat 1, released at beat 2, player HP 97. Both real tutorial paths completed; 1080p charge and release captures and corrected 8/8 lesson label reviewed. Cadence and lesson CLI benchmark passed (old charge probe explicitly historical); Python 9 passed, 2 asset-dependent skips in review copy. Physical keyboard/mouse/audio, remaining heavy balance and integrated content acceptance remain at 5G.8.

## Result integrity

| Run | EditMode SHA-256 | PlayMode SHA-256 | Main SHA-256 |
|---|---|---|---|
| First, all targeted Main | 44AA0B50703560CD3A2EA28202C972AE31C69CCD27F7CB681BA2E1A3B98919AC | 29C557516650B679C97E22C46381372AF8443AAAECE21EA956E97D88ABFCD93E | C0ED54B300DE098EAEA613129519ED2EDEBD29E36104DBB67FB2F3E4E2F06252 |
| Final focused Main | 67285A94748A21746D7F0C9CCACE13D13CEE0BC0B987A8117F20E75CAC67EEF2 | 6FCE7911464706FB571008035CCE4920A02CAF86A76E6B9FEA1CFC0892A33484 | 16D3DB36F8F60F80B26093BCABD8DECE37770DA3B5C0D74CE9920B1F5D350AD6 |

First valid run: 03:07–03:12 UTC Dec 29. Final: 03:13–03:14 UTC Dec 29. The earlier stale-assembly run was manually aborted before recompilation and is not accepted evidence. Run output and captures remain in local work/5g3 and work/live5, not shipped assets.

- HeavyInputReleaseHitsAndReservesTwoBeats: genuine player input delegate -> clock -> real hitbox, HP 84. HeavyFullChargeAndInterruptTimeoutReset: HP 78, charge canceled on hit, timeout, pause, reset and KO.
- HeavyContactsRespectPerfectAndOrdinaryGuard: real enemy heavy hitbox meets timed perfect guard, HP 100; continuous ordinary guard meets two-beat heavy, HP 96.
- HeavyInputEarlyReleaseAndHeldTimeoutDoNotAttack: early off-window release and indefinite hold cannot hit; new hold can rearm.
- EnemyChargeUsesSharedRecoveryAndCannotRepeatRelease: AI shared lifecycle, exact release, duplicate decision rejected and two recovery beats.
- GuardHeavyHistoryTriggersVisibleRivalCharge: Standard Adaptive, real Main, completed guard observations; start beat 1 and release beat 2, HP 97. Reviewed 1080p captures of charge and release with minimal HUD.
- ReviewRealTraining(-1/1): both sides, both skins and arenas complete all eight lessons including the confirmed heavy hit. Corrected 8/8 displayed; reviewed screenshot.
- Earlier 5G.2 repeated-attack probes still 0/80 versus rival, retreat bait 0/80 and 0/90; timing-aware profile won with 36/0 in first 5G.3 run (12 perfect guard beats and 20 strikes).
- Long soundtrack sweeps, physical input and full balance across all songs/difficulties remain for 5G.8. The 5G.4 UI redesign is next; don't claim Phase 5 acceptance yet.
