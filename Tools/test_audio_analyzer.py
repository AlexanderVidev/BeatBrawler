import importlib.util
from pathlib import Path
import tempfile
import unittest
import wave


@unittest.skipUnless(importlib.util.find_spec("librosa"), "Install the audio analyzer dependencies.")
class AudioAnalyzerTests(unittest.TestCase):
    def write_signal(self, path, tempo=None):
        import numpy as np

        rate = 22_050
        samples = np.zeros(14 * rate, dtype="<i2")
        if tempo:
            pulse = (np.random.default_rng(7).uniform(-1, 1, 220) *
                     np.linspace(12000, 0, 220)).astype("<i2")
            for second in np.arange(0.35, 13.8, 60 / tempo):
                start = round(second * rate)
                samples[start:start + len(pulse)] = pulse
        with wave.open(str(path), "wb") as wav:
            wav.setparams((1, 2, rate, 0, "NONE", "not compressed"))
            wav.writeframes(samples.tobytes())

    def test_detects_known_tempos_and_emits_a_complete_map(self):
        import numpy as np
        from audio_analyzer import analyze

        with tempfile.TemporaryDirectory() as directory:
            path = Path(directory) / "impulse-test.wav"
            for tempo in (96, 120, 150):
                with self.subTest(tempo=tempo):
                    self.write_signal(path, tempo)
                    result = analyze(path, target_sections=4)
                    beats = np.asarray(result["beats"])
                    period = 60 / tempo
                    error = np.abs((beats - 0.35 + period / 2) % period - period / 2)
                    self.assertEqual(result["schema_version"], 1)
                    self.assertEqual(result["duration_seconds"], 14)
                    self.assertAlmostEqual(result["bpm"], tempo, delta=3)
                    self.assertGreater(len(beats), (14 / period) * 0.75)
                    self.assertTrue(np.all(np.diff(beats) > 0))
                    self.assertLess(float(np.percentile(error, 95)), 0.04)
                    self.assertTrue(all(0 <= value <= 1 for value in result["energy_curve"]))
                    sections = result["sections"]
                    self.assertLessEqual(len(sections), 4)
                    self.assertEqual(sections[0]["start"], 0)
                    self.assertEqual(sections[-1]["end"], 14)
                    self.assertEqual([s["end"] for s in sections[:-1]], [s["start"] for s in sections[1:]])

    def test_rejects_audio_without_a_pulse(self):
        from audio_analyzer import analyze

        with tempfile.TemporaryDirectory() as directory:
            path = Path(directory) / "silence.wav"
            self.write_signal(path)
            with self.assertRaisesRegex(ValueError, "No beat grid"):
                analyze(path)
