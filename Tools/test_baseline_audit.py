"""Synthetic tests for the read-only baseline inventory (no Unity required)."""
import json
import tempfile
import unittest
from pathlib import Path

from baseline_audit import audit


class BaselineAuditTests(unittest.TestCase):
    def setUp(self):
        self.temp = tempfile.TemporaryDirectory()
        self.root = Path(self.temp.name)
        self.addCleanup(self.temp.cleanup)

    def put(self, path, content):
        dest = self.root / path
        dest.parent.mkdir(parents=True, exist_ok=True)
        if isinstance(content, bytes):
            dest.write_bytes(content)
        else:
            dest.write_text(content, encoding="utf-8")

    def fixture(self):
        guid = "a" * 32
        self.put("ProjectSettings/ProjectVersion.txt", "m_EditorVersion: 6000.1.13f1\n")
        self.put("Packages/manifest.json", json.dumps({"dependencies": {"com.unity.test-framework": "1.5.1"}}))
        self.put("Assets/Scripts/Fighter.cs", "class Fighter {}")
        self.put("Assets/Scripts/Fighter.cs.meta", f"guid: {guid}\n")
        self.put("Assets/Scenes/Main.unity", f"  m_Script: {{fileID: 11500000, guid: {guid}, type: 3}}\n")

    def test_missing_paths(self):
        self.assertFalse(audit(self.root)["ok"])

    def test_good_static_fixture(self):
        self.fixture()
        result = audit(self.root)
        self.assertTrue(result["ok"])
        self.assertFalse(result["runtime_verified"])
        self.assertEqual(result["project_scripts"], 1)

    def test_lfs_pointer_detected(self):
        self.fixture()
        self.put("Assets/test.png", b"version https://git-lfs.github.com/spec/v1\noid sha256:abc\nsize 900\n")
        result = audit(self.root)
        self.assertFalse(result["ok"])
        self.assertEqual(result["unmaterialized_media_lfs_pointers"], ["Assets/test.png"])

    def test_missing_script_meta_detected(self):
        self.fixture()
        self.put("Assets/Scripts/NoMeta.cs", "class Missing {}")
        result = audit(self.root)
        self.assertFalse(result["ok"])
        self.assertEqual(result["missing_script_metas"], ["Assets/Scripts/NoMeta.cs"])


if __name__ == "__main__":
    unittest.main()
