"""Check authored loop inputs using the sample boundaries in AudioSync.PrepareLoop."""
import json
from pathlib import Path
import re
import unittest

ROOT = Path(__file__).resolve().parents[1]


class LoopTests(unittest.TestCase):
    def test_authored_regions(self):
        import numpy as np
        import soundfile

        code = (ROOT / "Assets/Scripts/Gameplay/GameManager.cs").read_text(encoding="utf8")
        tracks = re.findall(r'\("([a-z-]+)",\s*"[^"]+",\s*[.\d]+f,\s*(\d+),\s*(\d+)\)', code)
        self.assertEqual(len(tracks), 3)
        base = ROOT / "Assets/Resources/MatchMusic"
        for name, first, end in tracks:
            with self.subTest(track=name):
                first, end = int(first), int(end)
                beats = np.array(json.loads((base / (name + "-map.json")).read_text())["beats"],
                                 dtype=np.float32).astype(float)
                samples, rate = soundfile.read(base / (name + ".ogg"), always_2d=True)
                self.assertTrue(0 <= first < end < len(beats))
                self.assertEqual((end - first) % 16, 0)
                lead = min(.10, beats[first] * .5)
                start, stop = (round((beats[i] - lead) * rate) for i in (first, end))
                fade = min(start, (stop - start) // 4, int(rate * .035))
                self.assertGreater(fade, 1)
                self.assertLessEqual(stop, len(samples))
                self.assertTrue(start <= beats[first] * rate < beats[end - 1] * rate < stop)
                # The smoothstep blend ends exactly on the sample before start.
                step = np.abs(samples[start] - samples[start - 1]).max()
                self.assertLess(step, .1, "Large wrap discontinuity")
                print(f"{name}: {end-first} beats, {(stop-start)/rate:.3f}s, "
                      f"{fade} fade frames, max channel wrap step {step:.6f}")
