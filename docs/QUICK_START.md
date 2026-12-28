# Local playtest quick start

1. Open the Beat Brawler development checkout in Unity Hub using the editor version in `ProjectSettings/ProjectVersion.txt`. The integrated revision was verified in the asset-complete Windows copy using 6000.7.1f1 (Unity 6.7 LTS) and URP 17.7.0.
2. If the Unity title says Untitled or you see a blank blue Game view, open Assets/Scenes/Main.unity (File > Open Scene, or double-click Main in Assets/Scenes).
3. Click the toolbar Play button. In the in-game menu choose Play. Click the stage to switch between Echo Grove and Sunset Relay. Swap changes which fighter you control. Choose the difficulty, then Fight beside Lantern Drift, Prism Drive or Voltage Rush. Show Practice switches to the three 36-second songs.
4. Use A/D or Left/Right to move, J to buffer attack, K to buffer block. Press J or K up to 200 ms before a beat to commit on that beat. Tap Space to jump and steer with movement keys. Walking or jumping past the rival swaps sides automatically. Jumping clears queued actions. Land before attacking or blocking. Hold K for chip damage or press K fresh in the final 75 ms before the beat for a perfect block. Escape pauses and resumes the fight.
5. At the result screen, choose Rematch, Change Setup or Title. Click the toolbar Stop button to return to editing.

See [Rhythm timing](RHYTHM_TIMING.md) for calibration and analyzer instructions. The private source snapshot still needs the art and UI dependencies documented in [Repository transfer](REPOSITORY_TRANSFER.md) for a full Main-scene playtest.
