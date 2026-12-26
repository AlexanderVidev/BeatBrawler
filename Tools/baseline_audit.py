#!/usr/bin/env python3
"""Read-only Unity project inventory; reports evidence, not a runtime test.

No dependencies or music decoding; can run before an editor/license is ready.
"""
from __future__ import annotations

import argparse
import json
import re
import sys
from pathlib import Path


def audit(root: Path) -> dict:
    version_path = root / "ProjectSettings/ProjectVersion.txt"
    manifest_path = root / "Packages/manifest.json"
    scene_path = root / "Assets/Scenes/Main.unity"
    scripts_root = root / "Assets/Scripts"
    required = [version_path, manifest_path, scene_path, scripts_root]
    missing = [str(p.relative_to(root)) for p in required if not p.exists()]
    if missing:
        return {"ok": False, "missing_required_paths": missing, "runtime_verified": False}

    editor = re.search(r"^m_EditorVersion:\s*(\S+)", version_path.read_text(encoding="utf-8-sig"), re.M)
    packages = json.loads(manifest_path.read_text(encoding="utf-8-sig"))["dependencies"]
    scripts = sorted(scripts_root.rglob("*.cs"))
    script_guids = {}
    empty_scripts = []
    missing_metas = []
    for script in scripts:
        name = script.relative_to(root).as_posix()
        if script.stat().st_size == 0:
            empty_scripts.append(name)
        meta = Path(str(script) + ".meta")
        if not meta.is_file():
            missing_metas.append(name)
            continue
        guid = re.search(r"^guid:\s*([a-f0-9]{32})", meta.read_text(encoding="utf-8-sig"), re.M)
        if guid:
            script_guids[guid.group(1)] = name
        else:
            missing_metas.append(name)

    scene = scene_path.read_text(encoding="utf-8-sig")
    scene_script_refs = re.findall(r"m_Script: \{fileID: 11500000, guid: ([a-f0-9]{32})", scene)
    project_scene_scripts = sorted({script_guids[g] for g in scene_script_refs if g in script_guids})
    # Other GUIDs may be Unity/package components, so absence from our script
    # dictionary does not prove the scene is broken.
    other_scene_script_guids = sorted({g for g in scene_script_refs if g not in script_guids})
    lfs_pointers = []
    media_extensions = {".png", ".jpg", ".jpeg", ".wav", ".mp3", ".ogg", ".ttf", ".otf"}
    for path in (root / "Assets").rglob("*"):
        if path.is_file() and path.suffix.lower() in media_extensions and path.stat().st_size < 256:
            with path.open("rb") as handle:
                if handle.read(64).startswith(b"version https://git-lfs.github.com/spec/v1"):
                    lfs_pointers.append(path.relative_to(root).as_posix())

    return {
        "ok": bool(editor) and not missing_metas and bool(scripts) and bool(project_scene_scripts) and not lfs_pointers,
        "runtime_verified": False,
        "unity_version": editor.group(1) if editor else None,
        "dependencies": len(packages),
        "unity_test_framework": packages.get("com.unity.test-framework"),
        "project_scripts": len(scripts),
        "empty_scripts": empty_scripts,
        "missing_script_metas": missing_metas,
        "main_scene_project_scripts": project_scene_scripts,
        "main_scene_other_script_guid_count": len(other_scene_script_guids),
        "unmaterialized_media_lfs_pointers": sorted(lfs_pointers),
        "limitations": ["Static inventory only; cannot validate Unity component import, compile, runtime behavior, licensing, or subjective visual quality."]
    }


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--root", type=Path, default=Path.cwd())
    parser.add_argument("--output", type=Path)
    args = parser.parse_args()
    result = audit(args.root.resolve())
    rendered = json.dumps(result, indent=2) + "\n"
    if args.output:
        args.output.parent.mkdir(parents=True, exist_ok=True)
        args.output.write_text(rendered, encoding="utf-8")
    print(rendered, end="")
    return 0 if result["ok"] else 1


if __name__ == "__main__":
    sys.exit(main())
