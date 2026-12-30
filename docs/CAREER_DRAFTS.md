# BeatBrawler · Private application drafts

## Résumé

**BeatBrawler | Unity, C#, Python, GitHub Actions**  
Independent continuation of a UC Santa Cruz team project

- Extended a beat-synchronized combat engine and measured p95 dispatch delays below 20 ms across two Windows captures totaling 125 beats, with zero recorded skips or duplicates.
- Evaluated an adaptive opponent against seeded player profiles. Using action transitions improved next-action accuracy from 40.3% to 55.5% on the mixed profile.
- Automated portable checks on Windows and Linux and verified a packaged Unity candidate with 72 passing tests, including a 20-rematch state-reset scenario.

Use bullets one and three for systems or general software roles. For AI roles, lead with bullet two. For defensive engineering, substitute the following for bullet two.

- Tested malformed timing metadata and verified that a zero-tempo fixture caused the automated verification command to exit with a failure.

## LinkedIn project description

I continued BeatBrawler, a rhythm fighting game that began as a UC Santa Cruz team project. I focused on a question players can feel immediately. Can an opponent learn their habits while still committing to moves fairly?

I used completed actions to predict the next move and compared the model with a frequency baseline. Action order helped on mixed patterns but offered no advantage on random inputs. I also tested how consistently the game processed beats and whether rematches cleared stale combat state. The Windows candidate passed 72 Unity tests.

## Short demo plan

| Time | Show | Narration |
|---|---|---|
| 0–6 s | A clean perfect guard | “Timing a guard on the beat prevents damage.” |
| 6–15 s | Hold guard, then tap in the gold window | “Holding guard reduces the hit. A fresh tap can stop it entirely.” |
| 15–27 s | Alternate strike and guard, then show the predictor | “The opponent sees only earlier moves. Order matters even when counts are equal.” |
| 27–38 s | Contrast mixed and random predictions | “The transition model helped on patterns and stayed near chance on random play.” |
| 38–45 s | Rematch and timing results | “I checked that rematches clear state and measured how late the game processed each beat.” |

## Evidence and sharing

Use [the Windows measurements](evidence/WINDOWS_3b66a4d.md), [AI benchmark](AI_BENCHMARK.md), [portable checks](evidence/PHASE_6_PORTABLE.md) and [CI run](https://github.com/AlexanderVidev/BeatBrawler/actions/runs/52732411499). Confirm personal contribution wording before use. Keep private links, earlier development captures and uncleared assets out of public drafts. Capture the candidate only with approved material. No public release or posting is implied.
