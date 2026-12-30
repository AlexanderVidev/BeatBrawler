# Private Windows candidate 3b66a4d

The owner ran Build.cmd with Unity 6000.7.1f1 on Windows. The supplied console manifest for run `3b66a4d5-4jxzneid` records a completed package pending physical verification. The source digest matches the retained kit. The executable and ZIP digests below come from the owner's manifest. The binaries and final XML and build logs were not supplied for independent inspection.

| Item | SHA |
|---|---|
| Git revision | `3b66a4d505a76d528da318ef2669ea4a28ffcaff` |
| source.zip SHA-256 | `f78186566710a62da7afd010d99d39109d281657b4f8e511a303c4163e73549e` |
| BeatBrawler.exe SHA-256 | `01575a907fe777a17ab07bb4403cd90720405b7cb839ad0b1fbd5854e83d88b5` |
| BeatBrawler-private.zip SHA-256 | `5f8ac4c8de6fb1b0fe91283fb15a0a7d77d8339c03e0f88ebaaf1921ce8279bd` |

The build script requires every reported case to pass before packaging. EditMode passed 1/1 and PlayMode 71/71 with zero failures or skips. The required Main test covered 36 scripted openings, tutorial startup, both forced knockout directions and 20 accelerated rematches. It did not complete the tutorial or play through 36 full matches. The three practice maps used silent clocks for Copper Current, Slate Circuit and Static Relay. Their original recordings remain unverified. No detailed timing percentiles are inferred from the previous build.

[Portable CI on main](https://github.com/AlexanderVidev/BeatBrawler/actions/runs/52732411499) passed on Windows and Linux. Preserve this exact package for the [physical checks](../WINDOWS_RC.md). Verify clean-machine launch, full fights, tutorial return, real inputs, sound and persistence, then compare 720p and 1080p profiles. Keep distribution private pending [permissions review](../ASSET_PROVENANCE.md).
