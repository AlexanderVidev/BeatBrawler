# BeatBrawler asset inventory

## Fighters and arenas

Ember and Frost are the two selectable fighters. Either can face the other in Echo Grove or Sunset Relay. The Windows build stages the archived art before running Unity tests.

| Source | Use | License evidence |
|---|---|---|
| [Martial Hero 3](https://luizmelo.itch.io/martial-hero-3) | Fighter animation | CC0 in archive |
| [Medieval Warrior Pack 3](https://luizmelo.itch.io/medieval-warrior-pack-3) | Fighter animation | CC0 in archive |
| [Dark forest](https://val-demar.itch.io/dark-forest) | Echo Grove scenery | CC0 on creator listing. Keep a copy of the listing. |
| [Rajdhani](https://github.com/google/fonts/tree/main/ofl/rajdhani) | Regular and bold type | OFL 1.1. Retain copyright and license notices. |

Sunset Relay uses project-authored procedural scenery. The project also supplies the combat cues, ground and interface graphics. See the [archive manifest](../ThirdParty/Phase5A/manifest.json) for hashes and the [art guide](PHASE_5A_ART_DIRECTION.md) for sprite geometry.

## Match music

Lantern Drift, Prism Drive and Voltage Rush are 125-second instrumental tracks generated with OpenAI Sound. Game copies use 44.1 kHz Vorbis quality 4 with 1.5 dB attenuation. The analyzer reads the encoded copies. Prism Drive uses a 120 BPM hint with trimming disabled because automatic trimming dropped the final 29 seconds. The other two use automatic detection.

The timing suite also exercises three short practice maps with silent fixtures in the Windows kit. Only the three full tracks appear in match setup.

## Distribution

Keep the build private until contributor permissions, music terms and package notices are confirmed. See [project history](REPOSITORY_TRANSFER.md) and the [Windows procedure](WINDOWS_RC.md).