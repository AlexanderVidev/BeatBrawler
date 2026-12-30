# BeatBrawler engineering roadmap

These seven completed milestones describe the playable Windows build and its engineering documentation. The [verification matrix](TEST_MATRIX.md) distinguishes automated results from hands-on release checks.

| Phase | Engineering work | Status |
|---|---|---|
| 1 · Player controls | Connect movement, attack and guard inputs to fighter state and on-screen feedback. | Complete |
| 2 · Combat loop | Resolve hits, apply damage and reset match state for rematches. | Complete |
| 3 · Music analysis and timing | Extract beat maps in Python and schedule actions on Unity’s audio clock. | Complete |
| 4 · Adaptive opponent | Predict moves from action history and compare strategies in seeded simulations. | Complete |
| 5 · Game experience | Integrate arenas, fighters, advanced combat, menus, tutorial and remappable controls. | Complete |
| 6 · Automated verification and packaging | Run cross-platform tests, package the Windows build and measure timing. | Complete |
| 7 · Engineering documentation | Document the architecture, benchmark results and Windows build with gameplay screenshots. | Complete |

## 1 · Player controls and feedback

- **Scene setup.** Place two fighters and their movement bounds in a shared arena. Track each fighter’s position, health and facing direction.
- **Player input.** Read movement independently of combat commands. Distinguish a fresh button press from a held guard.
- **Feedback.** Show the current pose and remaining health so the player can see the result of each action.

## 2 · Combat and round lifecycle

- **Contact.** Check attack range, hitboxes and recovery before resolving a strike.
- **Defense.** Apply normal damage, reduced guard damage or a perfect block based on the defender’s timing.
- **Round transitions.** Stop combat at knockout. Clear buffered inputs, active hitboxes and opponent history before the next round. Preserve the selected difficulty and track on rematch.

## 3 · Music analysis and scheduling

- **Track preparation.** Analyze the audio in Python and store beat timestamps, energy and song sections in JSON.
- **Playback.** Load the beat map and use Unity’s DSP clock to schedule combat. Buffer eligible inputs for the upcoming beat.
- **Synchronization.** Shift deadlines after a pause and discard expired inputs after a missed beat. Loop the soundtrack until a knockout. [Timing design](RHYTHM_TIMING.md)

## 4 · Opponent decisions and evaluation

- **Observation.** Record completed actions, including idle beats. Exclude the current and future beats from predictions.
- **Prediction.** Compare action frequencies with the moves that tend to follow the last action. Use smoothed frequencies when few transitions are available.
- **Response.** Combine the prediction with music context, distance, recovery and difficulty. Verify behavior with [seeded simulations](AI_BENCHMARK.md) and [Unity checks](evidence/PHASE_4_WINDOWS_FINAL_2026-12-27.md).

## 5 · Game experience

| Milestone | Result |
|---|---|
| 5A · Art direction | Selected fighter and environment assets and documented their sources. |
| 5B · Integration | Brought fighters, animation, combat cues and the Echo Grove floor into the main scene. |
| 5C · Movement | Added jumping, full arena traversal, crossing and automatic facing. |
| 5D · Combat | Refined attack recovery, guarding, enemy decisions and heavy attacks. |
| 5E · Content | Added three full tracks, two selectable arenas and fighter selection. |
| 5F · Presentation | Integrated the beat meter, health display, feedback and interactive tutorial. |
| 5G · Playtest revisions | Addressed jump and movement defects, changed to knockout-driven matches, redesigned menus and simplified tutorial completion. Follow-up work added settings, key remapping and sound previews. |

[Current controls](QUICK_START.md)

## 6 · Verify and package

The [portable checks](evidence/PHASE_6_PORTABLE.md) cover timing, malformed inputs, AI and combat cadence. The [Windows candidate](evidence/WINDOWS_3b66a4d.md) passed the Unity suites and produced two measured traces. Scripted openings and accelerated rematches cover state transitions.

## 7 · Engineering documentation

The [game overview](../README.md) shows the title screen, matchup and combat. The [case study](PORTFOLIO.md) traces a beat through the game, compares opponent strategies and explains the enemy animation fix. The [playtest guide](QUICK_START.md) covers controls and settings.

## Release scope

This roadmap covers the private build. See [Windows verification](WINDOWS_RC.md) for the release procedure and [asset sources](ASSET_PROVENANCE.md) for distribution considerations.