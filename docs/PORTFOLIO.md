# BeatBrawler · Making a rhythm fighter predictable enough to learn

Aleksandar Videv · Gameplay and systems engineering · Unity, C#, Python

A player should be able to learn when to guard. The opponent should be able to learn that the player keeps guarding. The engineering problem is keeping those decisions on the same clock without letting the opponent see the player's next input.

## One beat through the system

```mermaid
flowchart TD
    A["Track metadata"] --> B["Beat scheduler"]
    C["Buffered player action"] --> D["Beat commitment"]
    B --> D
    B --> E["Opponent decision"]
    H["Completed action history"] --> E
    E --> F["Range and contact checks"]
    D --> F
    F --> G["Damage and feedback"]
    D -->|"Available on later beats"| H
```

The input buffer accepts the player's action ahead of the beat. When the beat arrives, a fresh guard in the final 75 ms can prevent damage. Holding guard reduces a normal ten-point hit to two. Range and recovery still constrain the fight. The predictor excludes observations at or after the decision beat.

## Why action order matters

An alternating sequence of three strikes and three guards gives both actions the same frequency. After a guard, the observed transitions favor another strike. The model combines transition counts with smoothed frequencies so a single example cannot dominate the decision. It retains up to 32 completed actions.

In the [earlier seeded benchmark](AI_BENCHMARK.md), the transition predictor scored 55.5% on a mixed profile against 40.3% for frequency alone. Against uniform random actions the results were 33.7% and 33.9%. Predictable order helped. Random behavior gave the model little to learn. These results measure next-action accuracy, not wins or human difficulty.

## A defect at the boundary between clocks

Enemy movement advanced on physics ticks. At higher rendering rates, a second draw could see the same position and incorrectly select idle. The fix retains the last movement decision until the physics clock advances. A [targeted regression](https://github.com/AlexanderVidev/BeatBrawler/blob/323d49601bb9ad691c54500041a2e053c7484b94/docs/PROJECT_STATE.md) held the movement pose across eight draws in one tick for each fighter. A human visual check remains useful.

## Verification and tradeoffs

The [portable checks](evidence/PHASE_6_PORTABLE.md) exercise timing, combat cadence and the opponent without an editor. Setting a track tempo to zero in a disposable checkout demonstrated that malformed input fails the suite. Unity covers scene integration, including state cleanup across 20 accelerated rematches.

The [Windows candidate](evidence/WINDOWS_3b66a4d.md) passed 72 Unity tests. The measured p95 dispatch delays were 19.99 ms and 19.70 ms in two single-round captures against a 33 ms target. Neither run lost or duplicated a recorded beat. Longer sessions and physical audio checks are still needed to characterize what players hear.

## Attribution

I developed the core player mechanics and contributed to the UI in the [original collaboration](REPOSITORY_TRANSFER.md). My independent work focused on beat scheduling, opponent behavior, combat and interface revisions, and repeatable verification. [Asset and credit records](ASSET_PROVENANCE.md) govern distribution.
