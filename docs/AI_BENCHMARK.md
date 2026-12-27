# Phase 4 adaptive opponent and benchmark

## Runtime behavior

Main selects Adaptive on Standard with seed 42. The enemy uses the same beat callbacks and guard and hitbox rules as the player. Its attack probability combines musical energy and section context with a prediction based on earlier committed player actions. It checks attack reach, guard state, recovery and beat identity before committing. When outside reach it moves toward fighting distance or backs out if it is already inside the attack center. The enemy uses one fixed-tick movement path, and both fighters use the same horizontal contact calculation.

The prediction window holds up to 32 dispatched player actions, including idle. The previous action selects a row of outgoing transitions. Each row backs off toward a smoothed overall action frequency. A skipped beat breaks the transition. Easy delays access to the newest observation by one beat and uses two beats of attack recovery. Standard and Hard see the latest completed beat and use one and zero beats of attack recovery respectively. They also differ in how strongly predictions affect their decisions. Damage, guarding, health and the attack hitbox use the same values across difficulty settings.

For a live session, enable **Log Decisions** on the enemy's Behavior Controller. The Console records the policy, tier, beat, strategy, aggression, chosen action and movement, attack probability, predicted player actions, and the selection reason.

## Reproduce

Run from the repository root with .NET 8. The runner links the gameplay scheduler's companion AI, song-context and contact source files directly.

```sh
dotnet run --project Tools/AICheck -- Assets/Songs/Phase3/copper-current.json Assets/Songs/Phase3/slate-circuit.json Assets/Songs/Phase3/static-relay.json
```

The runner outputs JSON with deterministic checks, prediction counts, policy probes and match rows. It uses player seeds 1000–1031 and corresponding AI seeds 51000–51031 for the match matrix. Prediction trials use 160 beats per seed. Each policy/profile/tier group runs 96 simulated matches across the three tracks. The benchmark starts both fighters at 100 HP and uses 10 damage or 2 chip damage. Each 16-beat block opens with three out-of-range beats. Range follows the same schedule for every policy. Damage is simultaneous in the simulation, including a possible double KO draw. Movement and sprite/hitbox contacts are checked separately in Unity.

### Prediction accuracy

Each profile contributes 5,120 observations, including warmup. Percentages are correct top-choice predictions.

| Player profile | Frequency | Bigram |
|---|---:|---:|
| Repeating three-action pattern | 6.9% | 98.8% |
| Attack spam | 99.4% | 99.4% |
| Defensive | 74.7% | 74.2% |
| Mixed | 40.3% | 55.5% |
| Uniform random | 33.9% | 33.7% |

Transitions helped with the repeating and mixed profiles. The defensive and uniform profiles showed no gain in this run.

### Policy effects

Each probe has 2,048 in-range decisions after warmup. The low/high energy probe holds the observed player at guard. The spam/idle probe holds music at neutral. Entries are the number of attacks.

| Standard policy | Low energy | High energy | Player spams attack | Player idles |
|---|---:|---:|---:|---:|
| Scripted | 1,024 | 1,024 | 1,024 | 1,024 |
| Music only | 408 | 884 | 700 | 700 |
| Player only | 804 | 804 | 160 | 979 |
| Adaptive | 574 | 972 | 160 | 979 |

In the Standard attack-spam scenario, Adaptive guarded 2,976 of 3,352 in-range repeat attacks (88.8%). Music only guarded 1,120 of 1,883 (59.5%). All Standard policies lost all 96 spam-policy matches. Standard Adaptive won 93 of 96 mixed-profile matches, versus 96 for both Scripted and Music only. Across all five profiles, Adaptive finished 362–105–13 on Easy, 379–99–2 on Standard and 382–98–0 on Hard (wins–losses–draws). These are synthetic results under the fixed engagement schedule. Live combat balance still needs Unity verification. The JSON includes action counts, entropy and energy-conditioned counts for each match group.

## Combat decisions for this phase

- **BB-013 contact.** Test the real reactive controller at both ends of the arena in the licensed editor. The fixture asserts repeated approach, body separation, no displacement of a stationary player, escape toward the edge, and stopping after round disable.
- **BB-014 crossover.** Preserve existing auto-facing and the no-crossing rule. A deliberate crossover needs a separate collision and facing design for movement and recovery.
- **BB-015 guard.** Keep ordinary chip damage. A zero-damage parry would change the input windows, recovery, and benchmark combat rules. Defer implementation.
- **BB-016 jumping.** Defer until aerial collision, crossover, landing and beat timing have a defined control rule.

Windows verification uses Unity 6000.7.1f1 and URP 17.7.0. Run both Unity suites and exercise the new adaptive enemy in the asset-complete Main scene before closing Phase 4.
