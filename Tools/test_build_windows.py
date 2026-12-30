import tempfile
from pathlib import Path
import unittest
from build_windows import results


class ReleaseGateTests(unittest.TestCase):
    def test_partial_or_skipped_suite_fails(self):
        with tempfile.TemporaryDirectory() as tmp:
            path = Path(tmp) / "tests.xml"
            for total, status in [(2, "Passed"), (1, "Skipped"), (1, "Failed"), (1, "Passed")]:
                path.write_text(f'<test-run result="Passed" total="{total}">'
                                f'<test-case result="{status}" fullname="Game.Test"/></test-run>')
                if total == 1 and status == "Passed":
                    self.assertEqual(results(path), ["Game.Test"])
                else:
                    with self.assertRaises(RuntimeError):
                        results(path)

    def test_profile_rejects_incomplete_measurements(self):
        from profile_summary import summarize
        with tempfile.TemporaryDirectory() as tmp:
            path = Path(tmp) / "run.csv"
            path.write_text("# bufferFull=False\nround,frame_ms,gc_bytes\n1,16,3\n1,17,-1\n")
            beats = path.with_suffix(".beats.csv")
            beats.write_text("# bufferFull=False duplicates=0\nindex,skipped,delay_ms\n1,1,12\n")
            result = summarize(path)
            self.assertEqual(result["p95_ms"], 17)
            self.assertIsNone(result["gc_bytes_per_second"])
            self.assertFalse(result["timing_within_target"])
            beats.write_text("# bufferFull=True duplicates=0\nindex,skipped,delay_ms\n0,0,10\n")
            with self.assertRaises(ValueError):
                summarize(path)

    def test_source_zip_excludes_build_outputs(self):
        import build_windows
        from unittest.mock import patch
        from zipfile import ZipFile
        with tempfile.TemporaryDirectory() as tmp:
            root = Path(tmp)
            for name in ("Assets/game.cs", "Tools/build_windows.py", "Tools/bin/cache", "Builds/old.zip", ".env"):
                path = root / name
                path.parent.mkdir(parents=True, exist_ok=True)
                path.write_text("example")
            archive = root / "source.zip"
            with patch.object(build_windows, "ROOT", root):
                build_windows.archive_source(archive)
            with ZipFile(archive) as source:
                self.assertEqual(set(source.namelist()), {"Assets/game.cs", "Tools/build_windows.py"})

    def test_extracted_project_stages_without_git(self):
        import build_windows
        import shutil
        from unittest.mock import patch
        with tempfile.TemporaryDirectory() as tmp:
            root = Path(tmp).resolve()
            for folder in ("Assets", "Tools", "ThirdParty", "Packages", "ProjectSettings"):
                shutil.copytree(build_windows.ROOT / folder, root / folder,
                                ignore=shutil.ignore_patterns("bin", "obj", "__pycache__"))
            out = root / "Builds"
            out.mkdir()
            with patch.object(build_windows, "ROOT", root), patch.object(build_windows, "KIT", root / "kit.json"):
                project, _ = build_windows.stage(out, "source-zip")
            self.assertEqual(len(list((project / "Assets/Resources/MatchMusic").glob("*.ogg"))), 3)
            self.assertEqual(len(list((project / "Assets/Resources/EchoGrove").glob("*.bytes"))), 15)
            view = (project / "Assets/Scripts/Gameplay/CombatView.cs").read_text(encoding="utf-8")
            for prefix, controller in (("Player", "PlayerAnimator"), ("Opponent", "EnemyAnimator")):
                self.assertIn('"' + prefix + '"', view)
                states = (project / "Assets" / (controller + ".controller")).read_text(encoding="utf-8")
                for action in ("Stand", "Attack", "Move", "Block"):
                    self.assertIn("m_Name: " + prefix + action, states)
                    self.assertTrue((project / "Assets" / (prefix + action + ".anim")).is_file())
