# BeatBrawler development roadmap

This timeline groups the work by engineering milestone. The original game already had beat-synchronized combat, music analysis and an adaptive opponent. The later phases document how I extended and tested those systems.

| Phase | Engineering work | Status |
|---|---|---|
| 1 · Player mechanics and UI | Developed core player mechanics, contributed to the original interface and audited the Unity scene for continued development. | Complete |
| 2 · Combat foundation | Tested hit detection, guarding, movement, round resets and rematches. | Complete |
| 3 · Rhythm engine | Scheduled actions against the audio clock and analyzed tracks in Python. | Complete |
| 4 · Adaptive opponent | Compared action frequencies and transition models in seeded simulations. | Complete |
| 5 · Playable game | Integrated pixel art, arenas, jumping, heavy attacks, tutorial, HUD and remappable controls. | Implemented |
| 6 · Verification | Automated checks on Windows and Linux, packaged a Windows candidate and measured frame and beat timing. | Final checks open |
| 7 · Presentation and distribution | Documented engineering decisions and results. Public distribution awaits approval. | In progress |

## 1 · Develop player mechanics and establish a baseline

I developed the core player mechanics and contributed to the interface while the team integrated combat, music analysis and opponent behavior. When I continued independently, I inventoried scripts and package dependencies, checked the main scene’s script references and audited asset availability. [Original contributions](REPOSITORY_TRANSFER.md) · [Historical baseline records](https://github.com/AlexanderVidev/BeatBrawler/blob/323d49601bb9ad691c54500041a2e053c7484b94/docs/PROJECT_STATE.md)

## 2 · Stabilize combat and match state

Establish consistent damage, guard priority and round transitions. Add regression cases for both winners, movement, facing, changing tracks and stale inputs after rematches. The later knockout-only rules supersede the prototype's end-of-song behavior. [Original regression records](https://github.com/AlexanderVidev/BeatBrawler/blob/323d49601bb9ad691c54500041a2e053c7484b94/docs/TEST_MATRIX.md)

## 3 · Refine the rhythm engine

Generate beat maps in Python, schedule beats on Unity's DSP clock and buffer player actions for a target beat. Define how pause, skipped beats and expired inputs interact. The original practice tracks and the later full-length match tracks serve different roles. [Rhythm design](RHYTHM_TIMING.md)

## 4 · Evaluate an adaptive opponent

Estimate next-action probabilities from completed actions and compare against simpler policies using repeatable seeds. Test recovery, range, guards and movement in Unity separately from the statistical simulation. [AI benchmark](AI_BENCHMARK.md) · [Windows checkpoint](evidence/PHASE_4_WINDOWS_FINAL_2026-12-27.md)

## 5 · Expand the playable game

| Milestone | Result |
|---|---|
| 5A · Art direction | Selected fighter and environment assets and documented their sources. |
| 5B · Integration | Brought fighters, animation, combat cues and the Echo Grove floor into the main scene. |
| 5C · Movement | Added jumping, full arena traversal, crossing and automatic facing. |
| 5D · Combat | Refined attack recovery, guarding, enemy decisions and heavy attacks. |
| 5E · Content | Added three full tracks, two selectable arenas and fighter selection. |
| 5F · Presentation | Integrated the beat meter, health display, feedback and interactive tutorial. |
| 5G · Playtest revisions | Addressed jump and movement defects, changed to knockout-driven matches, redesigned menus and simplified tutorial completion. Follow-up work added settings, key remapping and sound previews. |

[Current controls](QUICK_START.md) · [Historical iteration record](https://github.com/AlexanderVidev/BeatBrawler/blob/323d49601bb9ad691c54500041a2e053c7484b94/docs/ROADMAP.md)

## 6 · Verify and package

The [portable checks](evidence/PHASE_6_PORTABLE.md) cover timing, malformed inputs, AI and combat cadence. The [Windows candidate](evidence/WINDOWS_3b66a4d.md) passed the Unity suites and produced two measured traces. Scripted openings and accelerated rematches cover state transitions. Full matches with physical controls remain a separate check.

**Remaining work** includes physical input and listening checks, clean-machine verification, valid memory and allocation measurements and a final check of the packaged controls. See the [test matrix](TEST_MATRIX.md).

## 7 · Present and distribute

The [case study](PORTFOLIO.md) explains the architecture, opponent behavior and measured results. Development screenshots appear in the [README](../README.md). Before public distribution, verify team permissions, asset terms and credits. Capture approved footage from the candidate and confirm that any public links work for viewers outside the private repository. [Rights and sources](ASSET_PROVENANCE.md)
