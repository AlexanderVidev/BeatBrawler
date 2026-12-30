import tempfile
from pathlib import Path
import unittest
from windows_rc import results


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
