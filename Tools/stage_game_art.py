"""Stage the verified CC0 sheets locally. Run from the Unity project root before opening Unity."""
import hashlib
from pathlib import Path
import sys
from zipfile import ZipFile

source = Path(sys.argv[1]) if len(sys.argv) > 1 else Path("ThirdParty/ArtSources")
output = Path("Assets/Resources/EchoGrove")
archives = [
    ("Martial Hero 3", "45ca3c5f89e7fdbdff1e1fd0b5c67db2ecaa8ad6ca061fd7f5ac740db18a8696"),
    ("Medieval Warrior Pack 3", "cde894266c7d8cd696640e451681e06059f933073644669ac89e61033fb54fbd"),
    ("dark_forest", "19f1ad73a56010ee04e1de09b60c5a91211f2e5e3d9d06ba8cb019c109c52ae9"),
]
for name, digest in archives:
    if hashlib.sha256((source / (name + ".zip")).read_bytes()).hexdigest() != digest:
        raise ValueError("Archive hash mismatch: " + name)
output.mkdir(parents=True, exist_ok=True)
for index, (name, _) in enumerate(archives):
    with ZipFile(source / (name + ".zip")) as archive:
        if index == 2:
            for n in range(1, 6):
                (output / f"Forest{n}.bytes").write_bytes(archive.read(f"dark_forest/dark_forest_{n}.png"))
            continue
        folder = "Sprites" if index else "Sprite"
        for action in ["Idle", "Run", "Attack1", "Death", "Get Hit" if index else "Take Hit"]:
            key = "Hit" if action.endswith("Hit") else action
            (output / f"F{index}{key}.bytes").write_bytes(archive.read(f"{name}/{folder}/{action}.png"))
