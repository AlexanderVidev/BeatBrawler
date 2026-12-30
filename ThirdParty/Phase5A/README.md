# Fighter, environment and font sources

The Windows build stages fighter art for Ember and Frost, forest layers for Echo Grove and the interface fonts. Sunset Relay uses procedural scenery. Keep these four archives intact outside Unity’s Assets directory. The [manifest](manifest.json) records their source URLs, license evidence and SHA-256 hashes.

| Archive | Use | License |
|---|---|---|
| Martial Hero 3.zip | Fighter sprites | CC0 |
| Medieval Warrior Pack 3.zip | Fighter sprites | CC0 |
| dark_forest.zip | Echo Grove background layers | CC0 as stated on the creator’s page |
| Rajdhani-source.zip | Font source, metadata and license | SIL Open Font License 1.1 |

## Verify the archives

From the repository root, run the following command in PowerShell.

```powershell
Get-FileHash ThirdParty/Phase5A/*.zip -Algorithm SHA256
```

Compare the hashes with the manifest before extraction. The forest archive has no embedded license file. Keep the source listing as evidence and retain the original font license and copyright notices.

[Sprite alignment and arena art](../../docs/PHASE_5A_ART_DIRECTION.md) · [Windows build guide](../../docs/WINDOWS_RC.md)

[Full engineering roadmap](../../docs/ROADMAP.md)