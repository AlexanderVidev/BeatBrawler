# Private Windows candidate 3b66a4d

The owner ran Build.cmd with Unity 6000.7.1f1 on Windows. The supplied console manifest for run `3b66a4d5-4jxzneid` records a completed package pending physical verification. The source digest matches the retained kit. The executable and ZIP digests below come from the owner's manifest. The binaries and final XML and build logs were not supplied for independent inspection.

| Item | SHA |
|---|---|
| Git revision | `3b66a4d505a76d528da318ef2669ea4a28ffcaff` |
| source.zip SHA-256 | `f78186566710a62da7afd010d99d39109d281657b4f8e511a303c4163e73549e` |
| BeatBrawler.exe SHA-256 | `01575a907fe777a17ab07bb4403cd90720405b7cb839ad0b1fbd5854e83d88b5` |
| BeatBrawler-private.zip SHA-256 | `5f8ac4c8de6fb1b0fe91283fb15a0a7d77d8339c03e0f88ebaaf1921ce8279bd` |

The build script requires every reported case to pass before packaging. EditMode passed 1/1 and PlayMode 71/71 with zero failures or skips. The required Main test covered 36 scripted openings, tutorial startup, both forced knockout directions and 20 accelerated rematches. It did not complete the tutorial or play through 36 full matches. The three practice maps used silent clocks for Copper Current, Slate Circuit and Static Relay. Their original recordings remain unverified. No detailed timing percentiles are inferred from the previous build.

[Portable CI on main](https://github.com/AlexanderVidev/BeatBrawler/actions/runs/52732411499) passed on Windows and Linux.

## Windows player performance

The owner supplied console summaries from two runs of the packaged player. Both averaged more than 60 FPS. The 95th percentile frame time was 4.17 ms in both runs, below the 16.67 ms frame budget at 60 FPS.

| Requested resolution | Mean FPS | p95 frame time | p95 beat dispatch delay |
|---|---:|---:|---:|
| 1280 × 720 | 239.6 | 4.17 ms | 19.99 ms |
| 1920 × 1080 | 239.2 | 4.17 ms | 19.70 ms |

Both beat delays were below 33 ms at the observed frame rates. The controlled 60 FPS Unity checks are separate. Dispatch delay measures when the game processed a beat. It does not measure speaker latency.

The launcher reported writing `Playtest-ft46jdjt.zip` locally. Only the console summaries were available for review. Actual display dimensions, hardware, matched settings, sample counts, median frame times, process CPU time, peak working set, GC allocation rate and skipped or duplicate beat counts remain unverified for these sessions.

Keep the candidate private pending [permissions review](../ASSET_PROVENANCE.md). The summaries do not establish clean-machine compatibility, tutorial completion, physical input behavior, audio quality or settings persistence. See the [physical checklist](../WINDOWS_RC.md).
