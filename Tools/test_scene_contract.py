"""Regression checks for scene wiring and existing beat-map metadata.

These checks do not substitute for Unity Play Mode tests.
"""
import json
import math
import re
import unittest
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]


class SceneContractTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        scene = (ROOT / "Assets/Scenes/Main.unity").read_text(encoding="utf-8-sig")
        cls.objects = {
            int(match[1]): match[2]
            for match in re.finditer(r"^--- !u!\d+ &(\d+)\n(.*?)(?=^--- !u!|\Z)", scene, re.M | re.S)
        }

    def test_song_list_behavior_belongs_to_song_menu(self):
        manager = next(o for o in self.objects.values() if "  songMenuPanel:" in o)
        menu_id = int(re.search(r"songMenuPanel: \{fileID: (\d+)\}", manager)[1])
        song_ui = next(o for o in self.objects.values() if "  buttonPrefab:" in o and "  contentParent:" in o)
        self.assertIn(f"m_GameObject: {{fileID: {menu_id}}}", song_ui)
        component_id = next(i for i, o in self.objects.items() if o == song_ui)
        self.assertIn(f"component: {{fileID: {component_id}}}", self.objects[menu_id])

    def test_main_buttons_use_the_game_manager_assembly(self):
        manager_id = next(object_id for object_id, obj in self.objects.items()
                          if "  songMenuPanel:" in obj)
        assembly = json.loads((ROOT / "Assets/Scripts/BeatBrawler.Gameplay.asmdef").read_text())["name"]
        bindings = []
        for obj in self.objects.values():
            for target_type, method in re.findall(
                rf"m_Target: \{{fileID: {manager_id}\}}\n\s+m_TargetAssemblyTypeName: ([^\n]+)\n\s+m_MethodName: (\w+)",
                obj,
            ):
                bindings.append((method, target_type))
        self.assertEqual({method for method, _ in bindings}, {
            "OnClickStartGame", "OnClickPlayAgain", "OnClickKeepSong",
            "OnClickChangeSong", "QuitToDesktop",
        })
        for method, target_type in bindings:
            with self.subTest(method=method):
                self.assertEqual(target_type, f"GameManager, {assembly}")

    def test_only_start_panel_is_active_initially(self):
        manager = next(o for o in self.objects.values() if "  songMenuPanel:" in o)
        for name, active in (("startMenuPanel", 1), ("songMenuPanel", 0), ("victoryPanel", 0), ("songPromptPanel", 0)):
            with self.subTest(panel=name):
                obj_id = int(re.search(rf"{name}: \{{fileID: (\d+)\}}", manager)[1])
                self.assertIn(f"m_IsActive: {active}", self.objects[obj_id])

    def test_fighters_share_ground_height(self):
        positions = []
        for name in ("Player", "Enemy"):
            obj_id = next(i for i, o in self.objects.items() if re.search(rf"^  m_Name: {name}$", o, re.M))
            transform = next(o for o in self.objects.values() if o.startswith("Transform:") and f"m_GameObject: {{fileID: {obj_id}}}" in o)
            positions.append(float(re.search(r"m_LocalPosition: \{x: [^,]+, y: ([^,]+)", transform)[1]))
        self.assertEqual(positions[0], positions[1])
        self.assertLess(positions[0], 0)

    def test_existing_beat_maps_are_strictly_increasing(self):
        maps = list((ROOT / "Assets/MusicAnalysis").glob("*.json"))
        self.assertTrue(maps)
        for path in maps:
            with self.subTest(beat_map=path.name):
                beats = json.loads(path.read_text(encoding="utf-8-sig"))["beats"]
                self.assertTrue(beats)
                self.assertTrue(all(math.isfinite(t) and t >= 0 for t in beats))
                self.assertTrue(all(a < b for a, b in zip(beats, beats[1:])))


if __name__ == "__main__":
    unittest.main()
