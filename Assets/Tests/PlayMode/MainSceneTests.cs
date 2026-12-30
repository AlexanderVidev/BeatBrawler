using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public class MainSceneTests
{
    private SongChoice previous;
    private Scene original;

    [UnityTest]
    public IEnumerator MainMatrixAndRematches()
    {
        previous = GameManager.selectedSong;
        original = SceneManager.GetActiveScene();
        yield return SceneManager.LoadSceneAsync("Main", LoadSceneMode.Additive);
        SceneManager.SetActiveScene(SceneManager.GetSceneByName("Main"));
        yield return null;
        var match = GameManager.Instance;
        var clock = AudioSync.Instance;
        Assert.IsTrue(match && clock);
        var tracks = match.FullTracks.ToArray();
        Assert.AreEqual(3, tracks.Length);
        Assert.IsTrue(match.StartTraining());
        Assert.IsNotNull(match.Lesson);
        match.ReturnToTitle();
        int launches = 0;
        foreach (bool rooftop in new[] { false, true })
        foreach (bool swap in new[] { false, true })
        foreach (var track in tracks)
        foreach (OpponentDifficulty tier in System.Enum.GetValues(typeof(OpponentDifficulty)))
        {
            Assert.IsTrue(match.SelectArena(rooftop));
            Assert.IsTrue(match.SelectFighters(swap));
            Assert.IsTrue(match.SelectDifficulty(tier));
            Assert.IsTrue(match.LaunchTrack(track), track.songName);
            yield return null;
            Assert.IsTrue(clock.IsPlaying);
            Assert.AreEqual(track.loopEndBeat - track.loopFirstBeat, clock.LoopBeatCount);
            Assert.AreEqual(GameManager.MatchTrackDuration(track), clock.LoopDuration, .001);
            Assert.AreEqual(swap, match.Swapped);
            Assert.IsNull(match.Lesson);
            match.ReturnToTitle();
            Assert.IsFalse(clock.IsPlaying);
            launches++;
        }
        Assert.AreEqual(36, launches);
        Assert.IsTrue(match.LaunchTrack(tracks[0]));
        match.PauseFight();
        Assert.IsTrue(clock.IsPaused);
        match.ResumeFight();
        Assert.IsFalse(clock.IsPaused);
        for (int i = 0; i < 20; i++)
        {
            var loser = i % 2 == 0 ? match.enemy : match.player;
            loser.health.TAKE(loser.health.maxHealth);
            Assert.IsTrue(match.victoryPanel.activeSelf);
            Assert.IsFalse(clock.IsPlaying);
            match.OnClickKeepSong();
            Assert.IsTrue(clock.IsPlaying);
            Assert.AreEqual(-1, clock.CurrentBeatIndex);
            Assert.IsFalse(match.victoryPanel.activeSelf);
            foreach (var fighter in new[] { match.player, match.enemy })
                Assert.AreEqual(fighter.health.maxHealth, fighter.health.currentHealth);
            yield return null;
        }
    }

    [UnityTearDown]
    public IEnumerator Cleanup()
    {
        if (GameManager.Instance) GameManager.Instance.ReturnToTitle();
        GameManager.selectedSong = previous;
        if (original.isLoaded) SceneManager.SetActiveScene(original);
        var scene = SceneManager.GetSceneByName("Main");
        if (scene.isLoaded) yield return SceneManager.UnloadSceneAsync(scene);
    }
}
