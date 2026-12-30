# BeatBrawler Windows results · 3b66a4d

**72 Unity tests passed.** Across two recorded rounds, 125 beats dispatched without a skip or duplicate. See the [verification matrix](../TEST_MATRIX.md) for the scope of these measurements.

The owner ran Build.cmd with Unity 6000.7.1f1 on Windows. The supplied console manifest for run `3b66a4d5-4jxzneid` records a completed package pending physical verification. The source digest matches the retained kit. Local review confirmed the executable and private ZIP hashes below and counted passing test cases in both Unity XML files.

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

## Review of local evidence

Recalculated from the four CSV files in playtest ft46jdjt. The summary references the same revision and both verified package hashes. The recorded resolutions match the requests. Each capture contains one round.

| Recorded resolution | Frames | Sampled frame time total | Median frame | Beats | Median dispatch | Max dispatch | Skipped / duplicate |
|---|---:|---:|---:|---:|---:|---:|---:|
| 1280 × 720 | 8,343 | 34.82 s | 4.1672 ms | 83 | 11.1389 ms | 21.1513 ms | 0 / 0 |
| 1920 × 1080 | 4,407 | 18.42 s | 4.1630 ms | 42 | 10.9933 ms | 20.7167 ms | 0 / 0 |

For each capture, beat indices run consecutively from zero. The skip fields and duplicate counters are zero. Sort each timing series and take rank ceil(0.95 × count) for p95. Mean FPS uses recorded frame count divided by summed frame duration. The session clocks include time outside those samples. Neither FPS figure represents an entire session or a hardware comparison.

The profiler reported zero peak working set and unavailable allocation values. Exclude both from performance claims. Process CPU time lacks matching capture windows. Hardware, physical input, sound quality, clean-machine use and [distribution permissions](../ASSET_PROVENANCE.md) remain separate checks. See the [physical checklist](../WINDOWS_BUILD.md).

[Full engineering roadmap](../ROADMAP.md)