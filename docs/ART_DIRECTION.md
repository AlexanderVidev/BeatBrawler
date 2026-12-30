# Fighter animation and arena art

Players select Ember or Frost. Match setup assigns the other fighter to the CPU. Fighter selection and arena selection are independent.

## Sprite alignment

| Source sheet | Cell size | Idle foot position from top | Bottom pivot fraction |
|---|---|---|---|
| Martial Hero 3 | 126 × 126 px | 82 px | 0.3492 |
| Medieval Warrior Pack 3 | 135 × 135 px | 86 px | 0.3630 |

Use the idle foot position as a baseline when checking animation frames. Keep the full cell canvas across poses. Transparent padding and weapon reach make the sheet bounds a poor estimate of body size. Check foot contact during walking, landing and recovery on both floors.

## Arenas and interface

Echo Grove uses five 512 × 360 forest layers. Sunset Relay uses procedural pixel scenery. Check both maps for a readable floor line, visible fighter silhouettes and clear timing cues. Rajdhani Regular and Bold supply the interface typefaces.

## Source verification

The [archive guide](../ThirdParty/ArtSources/README.md) explains how to compare all four archives with the manifest. The [asset inventory](ASSET_PROVENANCE.md) identifies sources and license evidence.