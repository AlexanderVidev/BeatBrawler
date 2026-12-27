# Phase 5A verified source archives

All four ZIPs were integrity-checked and acquired for $0. The fighters and forest are original creator ZIPs (CC0). Rajdhani-source.zip was assembled from unmodified official Google Fonts source files, with OFL 1.1 and metadata. Exact source URLs, license evidence and SHA-256 values: [manifest.json](manifest.json). Retain credits, notices, and original font license/copyright in distribution. The forest creator page explicitly grants CC0; no separate license file is embedded.

Keep these archives outside Unity Assets; Phase 5B imports only required sprites/font files, using repository LFS rules and .meta files. Preserve original archives. See [art direction](../../docs/PHASE_5A_ART_DIRECTION.md) for precise slicing, UI, and validation steps.

Verify from repository root in PowerShell:

```powershell
Get-FileHash ThirdParty/Phase5A/*.zip -Algorithm SHA256
```

Compare every hash with manifest.json before extracting. No Unity import or gameplay implementation here.
