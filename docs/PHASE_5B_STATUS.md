# Phase 5B preparation and Windows acceptance

Work starts from Phase 5A commit `9eda4f4`. Its `Assets`, `Packages` and `ProjectSettings` match Phase 4 commit `41c9ebc`. The approved art and integration criteria are in [Phase 5A art direction](PHASE_5A_ART_DIRECTION.md).

## Phase 4 Windows evidence

The project state records the owner's Phase 4 completion report. The Cloud workspace and repository provide no independent Windows Unity Test Runner export or live edge-stress result for `41c9ebc`. GitHub lists no commit statuses for that revision. The previous Windows 10-test pass belongs to the Phase 2/3 baseline.

To close the prerequisite, run the Phase 4 revision or the gameplay-identical Phase 5A revision in the asset-complete Windows project on Unity 6000.7.1f1. Export Edit Mode and Play Mode results. Expect 13 cases from the current source, including the two sides of `ReactiveContactTests.RepeatedApproachLeavesPlayerInPlaceAndStopsAtContact` and `DecisionUsesOnlyCompletedOlderActionsAndClearsOnTrackChange`. Record the actual total, outcomes and tested revision. In Main, hold position near both arena edges while the reactive enemy approaches repeatedly, then retreat and rematch. Record which sides passed, any displacement or lingering movement, and relevant Console output. Keep historical local art and media out of any shared recording.

## Art staging completed

```sh
python Tools/stage_phase5b_art.py --output ../beatbrawler-phase5b-staging
```

The command verifies the four approved source archive hashes and integrity, then extracts unchanged copies of the ten selected fighter sheets, the five forest layers, the two Rajdhani fonts, and the source notices. Its manifest records checksums, cell rectangles, pivots, and candidate import settings. The output is outside the Unity project. Two runs yielded identical files.

Both Attack1 sheets face right in the inspected PNGs. Hero frame 5 and Warrior frame 3 are the first conspicuous slash silhouettes (one-based). They are candidates for the committed-beat visual; alignment with measured contact still needs editor verification. Uniform 32 pixels per unit and the idle foot pivots are staging candidates. Guard art still needs a held pose and a distinct cue.

## Phase 5B acceptance after the prerequisite

| Acceptance item | Evidence required |
|---|---|
| Asset import and both facings | Verify point filtering, feet and collider alignment, scale, and sprite appearance in the staging scene. Retain creator credits and Rajdhani OFL notices. |
| Action presentation and teardown | Observe idle, move, strike, guard, hit and KO. Drive visual state from existing committed actions and damage. Verify both outcomes and 20 rematches. |
| Echo Grove arena and interface | Verify the cleared forest, original stage, Rajdhani text, responsive health and beat HUD, tutorial, track/difficulty selection, pause and replay flow. Capture 1280×720 and 1920×1080 evidence. |
| Rhythm and contact regression | Run the full Unity suite and all three tracks. Compare Windows p95 beat timing to the 33 ms gate and retest reactive contact at both edges. |

Game integration and editor acceptance remain pending. Stop at the Phase 5B gate.
