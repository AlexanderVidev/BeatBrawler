"""Verify the Phase 5A sources and prepare a Phase 5B import outside Unity Assets."""

import argparse
import hashlib
import json
from pathlib import Path
import struct
from tempfile import TemporaryDirectory
from zipfile import ZipFile

ROOT = Path(__file__).resolve().parents[1]
SOURCE = ROOT / "ThirdParty" / "Phase5A"
FIGHTERS = (
    {
        "name": "Hero", "archive": "Martial Hero 3.zip", "prefix": "Martial Hero 3/Sprite",
        "size": 126, "ground": 82, "attackContactCandidate": 4,
        "clips": {"Idle": ("Idle", 10), "Move": ("Run", 8), "Attack": ("Attack1", 7),
                  "Hit": ("Take Hit", 3), "KO": ("Death", 11)},
    },
    {
        "name": "Warrior", "archive": "Medieval Warrior Pack 3.zip", "prefix": "Medieval Warrior Pack 3/Sprites",
        "size": 135, "ground": 86, "attackContactCandidate": 2,
        "clips": {"Idle": ("Idle", 10), "Move": ("Run", 6), "Attack": ("Attack1", 4),
                  "Hit": ("Get Hit", 3), "KO": ("Death", 9)},
    },
)


def digest(content):
    return hashlib.sha256(content).hexdigest()


def png_size(content):
    if content[:8] != b"\x89PNG\r\n\x1a\n" or content[12:16] != b"IHDR":
        raise ValueError("Expected a PNG with an IHDR chunk")
    return struct.unpack(">II", content[16:24])


def write(output, path, content):
    target = output / path
    target.parent.mkdir(parents=True, exist_ok=True)
    target.write_bytes(content)
    return {"path": path, "sha256": digest(content)}


def verified_sources():
    manifest = json.loads((SOURCE / "manifest.json").read_text(encoding="utf-8"))
    sources = {}
    for record in manifest["archives"]:
        path = SOURCE / record["file"]
        content = path.read_bytes()
        if len(content) != record["bytes"] or digest(content) != record["sha256"]:
            raise ValueError(f"Archive checksum or size mismatch: {path.name}")
        with ZipFile(path) as archive:
            broken = archive.testzip()
            if broken:
                raise ValueError(f"Corrupt archive member: {path.name}/{broken}")
        sources[path.name] = path
    return manifest, sources


def stage_fighter(output, spec, archive_path):
    size = spec["size"]
    result = {"name": spec["name"], "cellPixels": size, "groundEdgeFromTop": spec["ground"],
              "pivot": [0.5, (size - spec["ground"]) / size],
              "attackContactCandidateZeroBased": spec["attackContactCandidate"], "clips": {}}
    with ZipFile(archive_path) as archive:
        for state, (sheet, frame_count) in spec["clips"].items():
            content = archive.read(f"{spec['prefix']}/{sheet}.png")
            if png_size(content) != (size * frame_count, size):
                raise ValueError(f"Incorrect grid for {spec['name']} {state}")
            asset = write(output, f"Fighters/{spec['name']}/{state}.png", content)
            asset["frames"] = [[index * size, 0, size, size] for index in range(frame_count)]
            result["clips"][state] = asset
        exact_license = archive.read(spec["prefix"].split("/")[0] + "/License.txt")
        result["license"] = write(output, f"Credits/{spec['name']}-CC0.txt", exact_license)
    return result


def stage(output):
    manifest, sources = verified_sources()
    result = {
        "textureDefaults": {"filter": "Point", "compression": "None", "mipMaps": False,
                            "alphaIsTransparency": True, "pixelsPerUnitCandidate": 32},
        "sources": manifest["archives"],
        "fighters": [stage_fighter(output, spec, sources[spec["archive"]]) for spec in FIGHTERS],
        "forestLayersBackToFront": [],
        "fonts": [],
    }
    with ZipFile(sources["dark_forest.zip"]) as archive:
        for index in range(1, 6):
            name = f"dark_forest_{index}.png"
            content = archive.read("dark_forest/" + name)
            if png_size(content) != (512, 360):
                raise ValueError(f"Incorrect canvas size for {name}")
            result["forestLayersBackToFront"].append(write(output, "Forest/" + name, content))

    with ZipFile(sources["Rajdhani-source.zip"]) as archive:
        for name in ("Rajdhani-Regular.ttf", "Rajdhani-Bold.ttf", "OFL.txt", "METADATA.pb"):
            content = archive.read("Rajdhani/" + name)
            expected = manifest["rajdhaniOriginalFiles"].get(name)
            if expected and digest(content) != expected:
                raise ValueError(f"Incorrect Rajdhani source digest: {name}")
            folder = "Fonts" if name.endswith(".ttf") else "Credits"
            result["fonts"].append(write(output, f"{folder}/{name}", content))

    (output / "import-manifest.json").write_text(json.dumps(result, indent=2) + "\n", encoding="utf-8")


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--output", type=Path, required=True, help="A new, empty directory outside the Unity project")
    output = parser.parse_args().output.resolve()
    if output == ROOT or ROOT in output.parents:
        parser.error("The output must be outside the Unity project.")
    try:
        if output.exists() and (not output.is_dir() or any(output.iterdir())):
            raise ValueError("The output must be empty.")
        output.parent.mkdir(parents=True, exist_ok=True)
        with TemporaryDirectory(prefix="beatbrawler-art-", dir=output.parent) as temp:
            staged = Path(temp) / "staged"
            stage(staged)
            if output.exists():
                output.rmdir()
            staged.rename(output)
    except (ValueError, OSError) as error:
        parser.exit(1, f"Staging failed: {error}\n")
    print(f"Verified art staged in {output}")


if __name__ == "__main__":
    main()
