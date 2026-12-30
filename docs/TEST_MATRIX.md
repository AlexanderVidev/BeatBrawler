# Verification coverage

| Scope | Evidence | Limits |
|---|---|---|
| Portable checks | [Python, timing, AI and cadence](evidence/PHASE_6_PORTABLE.md) · [CI workflow](../.github/workflows/portable.yml) | Synthetic timing excludes audio devices. |
| Opponent behavior | [Seeded comparisons](AI_BENCHMARK.md) | Simulated opponents cannot establish how fair a match feels. |
| Unity integration | [Candidate results](evidence/WINDOWS_3b66a4d.md) · [Main scene tests](../Assets/Tests/PlayMode/MainSceneTests.cs) | 1 EditMode and 71 PlayMode cases include scripted openings and accelerated resets. |
| Windows performance | [Frame and dispatch traces](evidence/WINDOWS_3b66a4d.md) | Two short, single-round samples. No valid memory or allocation figures. |

## Remaining acceptance checks

- [ ] Complete the tutorial with physical controls. Verify automatic return, remapped prompts, conflict handling, reset and persistence after restart.
- [ ] Play both sides and inspect enemy walking, crossing, jump landing, strike recovery, heavy attacks and guard timing across difficulties.
- [ ] Listen to track loops and transitions and check the effects mix, pause and resume. The game clock alone cannot establish audible sync.
- [ ] Profile comparable gameplay windows at 720p and 1080p with valid CPU, working set and allocation counters. Recheck p95 beat dispatch against 33 ms at controlled 60 FPS with no missed or duplicate beats.
- [ ] On a clean Windows machine verify launch, a full match, rematch and exit using the [candidate procedure](WINDOWS_RC.md).
- [ ] Confirm contributor and [asset permissions](ASSET_PROVENANCE.md) before distribution.

The [historical test log](https://github.com/AlexanderVidev/BeatBrawler/blob/323d49601bb9ad691c54500041a2e053c7484b94/docs/TEST_MATRIX.md) preserves older investigations and their original fixtures.
