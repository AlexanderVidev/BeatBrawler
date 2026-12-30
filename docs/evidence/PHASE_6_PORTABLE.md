# Phase 6 portable verification

Tested 705951dc72c1e25b161e4dd0051215ce8522d9cd on Linux x86-64, Python 3.12.14, librosa 0.11.0, SDKs 8.0.428 and 10.0.405. Install both SDKs and run from a fresh checkout.

```sh
python -m pip install librosa==0.11.0
python Tools/verify.py
```

The clean run exited 0 with five checks passed, zero failed and zero skipped. Python ran 11 tests. In a disposable clone, changing only Prism Drive's BPM from 120 to 0 produced the expected invalid beat interval failure and exit 1. Raw output lives in verification/report.json and the TimingCheck, CombatCadenceCheck and AICheck text files. CI retains verification/ for 14 days.

## Timing and sound

All six maps passed at simulated 60 FPS with zero misses or duplicates. Worst p95 was 16.015 ms on Prism Drive against a 33 ms limit. Synthetic 30 and 120 FPS grids peaked at 26.333 and 1.336 ms p95 respectively. The deliberate hitch skipped three beats and reached 303 ms p95. All three current tracks decoded to 125 seconds at 44.1 kHz with nonzero finite samples. Playback sync, device latency, loop seams and mix remain unverified.

## AI and allocation probe

The portable cadence suite covered 120 combinations. The separate Phase 3 simulation used seeds 1000–1031 across three maps, five modes, five profiles and three tiers for 7,200 fights. Each prediction column counts correct predictions out of 5,120. The final columns count Standard wins out of 96 per policy.

| Profile | Frequency | Bigram | Scripted | BaselineAdaptive | Adaptive |
|---|---:|---:|---:|---:|---:|
| Pattern |352|5056|96|82|94|
| Spam |5088|5088|0|0|0|
| Defensive |3823|3801|79|76|78|
| Mixed |2061|2842|76|50|74|
| Random |1737|1724|57|56|80|

Prediction counts reproduced the historical comparison. Bigram underperformed on defensive and random profiles. High spam predictability did not translate to wins. The simulation uses scripted range and simplified damage. It cannot establish live difficulty balance.

With the benchmark compile repairs in place, 10,000 warmed recent-weighted predictions over 32 observations allocated 1,600,000 managed bytes on the calling thread. Stack buffers reduced this to zero with byte-identical benchmark JSON. Reproduce the baseline by restoring only OpponentPolicy.cs from 8f8b8f1 in a disposable checkout and omitting the zero-byte assertion in AICheck. This measures .NET allocations only.

## Measurement scope

This Linux run covers six timing maps, including three test fixtures. Only Lantern Drift, Prism Drive and Voltage Rush appear in match setup. See the [Windows results](WINDOWS_3b66a4d.md) for Unity tests and player traces. The [verification matrix](../TEST_MATRIX.md) covers device and release checks.

[Full engineering roadmap](../ROADMAP.md)