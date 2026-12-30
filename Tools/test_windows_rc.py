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
