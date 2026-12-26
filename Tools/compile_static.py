#!/usr/bin/env python3
"""Compile project gameplay C# against an existing Unity-generated reference project.

Fallback when Unity licensing/editor launch is blocked. This is not a Unity
project build: no import, Unity source generators, scene validation or playtest.
The reference project must match the Unity version and package versions.
"""
from __future__ import annotations

import argparse
from pathlib import Path
import subprocess
import xml.etree.ElementTree as ET


def main() -> int:
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument("--root", type=Path, default=Path.cwd())
    p.add_argument("--reference-project", type=Path, required=True)
    p.add_argument("--unity-editor-data", type=Path, required=True)
    p.add_argument("--output", type=Path, required=True)
    args = p.parse_args()
    project_root = ET.parse(args.reference_project).getroot()
    data = args.unity_editor_data.resolve()
    compiler = data / "DotNetSdkRoslyn/csc.dll"
    dotnet = data / "NetCoreRuntime/dotnet.exe"
    refs = []
    for node in project_root.findall(".//Reference/HintPath"):
        reference = Path(node.text or "")
        if not reference.is_absolute():
            reference = args.reference_project.resolve().parent / reference
        if not reference.is_file():
            raise FileNotFoundError(f"Missing Unity reference: {reference}")
        refs.append(str(reference.resolve()))
    defines = project_root.findtext(".//DefineConstants", "")
    scripts = sorted((args.root.resolve() / "Assets/Scripts").rglob("*.cs"))
    if not scripts or not refs:
        raise RuntimeError("Missing project C# sources or Unity reference assemblies")
    args.output = args.output.resolve()
    args.output.parent.mkdir(parents=True, exist_ok=True)
    # Response file avoids Windows command-line length limits.
    rsp = args.output.with_suffix(".rsp")
    arguments = ["/nologo", "/target:library", "/langversion:9.0", "/nostdlib+",
                 f'/define:{defines}', f'/out:"{args.output}"']
    arguments.extend(f'/reference:"{ref}"' for ref in refs)
    arguments.extend(f'"{script}"' for script in scripts)
    rsp.write_text("\n".join(arguments), encoding="utf-8")
    print(f"Compiling {len(scripts)} gameplay scripts with {len(refs)} reference assemblies; not a Unity Editor build.", flush=True)
    return subprocess.run([str(dotnet), str(compiler), f"@{rsp}"], check=False).returncode


if __name__ == "__main__":
    raise SystemExit(main())
