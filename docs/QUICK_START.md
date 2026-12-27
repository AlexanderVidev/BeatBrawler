# Local playtest quick start

1. Open the Beat Brawler development checkout in Unity Hub using the editor version in `ProjectSettings/ProjectVersion.txt`. This branch declares 6000.1.13f1. The separate asset-complete Windows copy is documented as migrated to 6000.7.1f1 (Unity 6.7 LTS) and needs the Phase 3 changes synchronized before its playtest.
2. If the Unity title says Untitled or you see a blank blue Game view, open Assets/Scenes/Main.unity (File > Open Scene, or double-click Main in Assets/Scenes).
3. Click the toolbar Play button. In the in-game menu choose Start and select Slate Circuit, Copper Current or Static Relay.
4. Use A/D or Left/Right to move, J to buffer attack, K to buffer block. Press J or K up to 200 ms before a beat to commit on that beat. Escape pauses and resumes the fight.
5. At the result screen, choose Play Again and Keep Song or Change Song. Click the toolbar Stop button to return to editing.

See [Rhythm timing](RHYTHM_TIMING.md) for calibration and analyzer instructions. The private source snapshot still needs the art and UI dependencies documented in [Repository transfer](REPOSITORY_TRANSFER.md) for a full Main-scene playtest.
