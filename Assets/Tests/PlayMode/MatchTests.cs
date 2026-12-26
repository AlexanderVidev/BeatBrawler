using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

public class MatchTests
{
    private GameObject fixture;
    private GameManager match;
    private PlayerController player;
    private EnemyController enemy;
    private AudioSync audioSync;
    private readonly List<Object> trackAssets = new();
    private SongChoice previousSong;

    [UnitySetUp]
    public IEnumerator SetUp()
    {
        previousSong = GameManager.selectedSong;
        fixture = new GameObject("Match fixture");
        player = CreateFighter<PlayerController>("Player", -0.675f, Team.Player);
        player.playerModel = player.gameObject.AddComponent<PlayerModel>();
        player.clampToCamera = false;
        player.minX = -2f;
        player.maxX = 2f;
        enemy = CreateFighter<EnemyController>("Enemy", 0.675f, Team.Enemy);
        audioSync = CreateChild("Audio").AddComponent<AudioSync>();
        audioSync.startDelay = 0f;

        var managerObject = CreateChild("Match");
        managerObject.SetActive(false);
        match = managerObject.AddComponent<GameManager>();
        match.player = player;
        match.enemy = enemy;
        match.startMenuPanel = CreateChild("Start");
        match.songMenuPanel = CreateChild("Song menu");
        match.songPromptPanel = CreateChild("Replay");
        match.victoryPanel = CreateChild("Victory");
        var label = new GameObject("Result", typeof(RectTransform), typeof(Text));
        label.transform.SetParent(match.victoryPanel.transform, false);
        match.victoryText = label.GetComponent<Text>();
        managerObject.SetActive(true);
        yield return null;
    }

    [UnityTearDown]
    public IEnumerator TearDown()
    {
        if (match != null) match.ResumeFight();
        if (audioSync != null) audioSync.StopSongPlayback();
        GameManager.selectedSong = previousSong;
        Object.Destroy(fixture);
        foreach (var asset in trackAssets) Object.Destroy(asset);
        trackAssets.Clear();
        yield return null;
    }

    [UnityTest]
    public IEnumerator TwentyRematchesClearActionsAndReportBothWinners()
    {
        Assert.That(match.startMenuPanel.activeSelf, Is.True);
        Assert.That(player.CanAct, Is.False);
        match.OnClickStartGame();
        Assert.That(match.songMenuPanel.activeSelf, Is.True);
        StartSong(CreateSilentTrack("Rematches", 8, 3f));

        for (int round = 0; round < 20; round++)
        {
            player.BufferCombatInput(true, false);
            player.OnBeat();
            Assert.That(player.GetComponentInChildren<AttackHitbox>(), Is.Not.Null);
            player.BufferCombatInput(false, true);
            player.MoveHorizontally(-1f, 1f);

            Fighter loser = round % 2 == 0 ? enemy : player;
            Fighter survivor = round % 2 == 0 ? player : enemy;
            loser.ReceiveHit(loser.health.maxHealth);
            Assert.That(match.victoryPanel.activeSelf, Is.True);
            Assert.That(match.victoryText.text,
                Is.EqualTo(loser == enemy ? "Player Wins!" : "Enemy Wins!"));
            Assert.That(audioSync.IsPlaying, Is.False);
            Assert.That(player.CanAct || enemy.CanAct, Is.False);
            survivor.ReceiveHit(survivor.health.maxHealth);
            Assert.That(survivor.health.currentHealth, Is.EqualTo(survivor.health.maxHealth));
            Assert.That(player.GetComponentInChildren<AttackHitbox>(), Is.Null);

            match.OnClickPlayAgain();
            Assert.That(match.songPromptPanel.activeSelf, Is.True);
            match.OnClickKeepSong();
            Assert.That(match.victoryPanel.activeSelf || match.songPromptPanel.activeSelf, Is.False);
            Assert.That(player.CanAct && enemy.CanAct && audioSync.IsPlaying, Is.True);
            Assert.That(audioSync.CurrentBeatIndex, Is.EqualTo(-1));

            // Advance the physics loop to catch an attack from the previous round.
            player.OnBeat();
            yield return new WaitForFixedUpdate();
            Assert.That(player.playerModel.GetLastNMoves(5), Is.Empty);
            Assert.That(player.GetComponentInChildren<AttackHitbox>(), Is.Null);
            Assert.That(player.health.currentHealth, Is.EqualTo(player.health.maxHealth));
            Assert.That(enemy.health.currentHealth, Is.EqualTo(enemy.health.maxHealth));
            Assert.That(player.transform.position.x, Is.EqualTo(-0.675f).Within(0.001f));
            Assert.That(enemy.transform.position.x, Is.EqualTo(0.675f).Within(0.001f));
        }
    }

    [Test]
    public void SameFrameGuardWinsAndEachInputIsConsumedOnce()
    {
        StartSong(CreateSilentTrack("Input", 8, 3f));
        player.BufferCombatInput(true, true);
        player.OnBeat();
        Assert.That(player.playerModel.GetLastNMoves(5), Is.EqualTo(new[] { "block" }));
        Assert.That(player.GetComponentInChildren<AttackHitbox>(), Is.Null);
        player.ReceiveHit(10);
        Assert.That(player.health.currentHealth, Is.EqualTo(98));

        match.ResetFight();
        player.ReceiveHit(10);
        Assert.That(player.health.currentHealth, Is.EqualTo(90));
        player.BufferCombatInput(false, true);
        player.BufferCombatInput(true, false);
        player.OnBeat();
        Assert.That(player.playerModel.GetLastNMoves(5), Is.EqualTo(new[] { "attack" }));
        Assert.That(player.GetComponentsInChildren<AttackHitbox>().Length, Is.EqualTo(1));
        player.OnBeat();
        Assert.That(player.playerModel.GetLastNMoves(5), Is.EqualTo(new[] { "attack" }));
        Assert.That(player.GetComponentsInChildren<AttackHitbox>().Length, Is.EqualTo(1));
    }

    [UnityTest]
    public IEnumerator HeldMovementRespectsBoundsAndAttackHitsWhenFacingEitherWay()
    {
        StartSong(CreateSilentTrack("Movement", 8, 3f));
        for (int step = 0; step < 50; step++) player.MoveHorizontally(-1f, 0.02f);
        Assert.That(player.transform.position.x, Is.EqualTo(player.minX));
        for (int step = 0; step < 50; step++) player.MoveHorizontally(1f, 0.02f);
        AssertFacingAndSpacing(1f);
        yield return AttackAndExpectDamage();

        match.ResetFight();
        player.transform.position = new Vector3(0.675f, 0f, 0f);
        enemy.transform.position = new Vector3(-0.675f, 0f, 0f);
        Physics2D.SyncTransforms();
        for (int step = 0; step < 50; step++) player.MoveHorizontally(1f, 0.02f);
        Assert.That(player.transform.position.x, Is.EqualTo(player.maxX));
        for (int step = 0; step < 50; step++) player.MoveHorizontally(-1f, 0.02f);
        AssertFacingAndSpacing(-1f);
        yield return AttackAndExpectDamage();
    }

    [UnityTest]
    public IEnumerator TrackSwitchUsesNewBeatMapAndNaturalEndReportsDraw()
    {
        StartSong(CreateSilentTrack("First", 8, 3f));
        enemy.ReceiveHit(enemy.health.maxHealth);
        match.OnClickPlayAgain();
        match.OnClickChangeSong();
        Assert.That(match.songMenuPanel.activeSelf, Is.True);

        var secondTrack = CreateSilentTrack("Second", 1, 0.10f, 0.2f);
        StartSong(secondTrack);
        Assert.That(audioSync.GetComponent<AudioSource>().clip, Is.SameAs(secondTrack.audioClip));
        Assert.That(audioSync.CurrentSongData.beats, Is.EqualTo(new[] { 0.10f, 0.2f }));
        player.BufferCombatInput(false, true);

        float deadline = Time.realtimeSinceStartup + 5f;
        var observedActions = new List<string>();
        void ObserveBeat() => observedActions = player.playerModel.GetLastNMoves(5);
        AudioSync.OnBeat += ObserveBeat;
        try
        {
            while (audioSync.IsPlaying && Time.realtimeSinceStartup < deadline)
                yield return null;
        }
        finally
        {
            AudioSync.OnBeat -= ObserveBeat;
        }

        Assert.That(audioSync.IsPlaying, Is.False, "The DSP clock did not reach the end of the clip.");
        Assert.That(observedActions, Is.EqualTo(new[] { "block" }));
        Assert.That(audioSync.CurrentSongData, Is.Null);
        Assert.That(audioSync.CurrentBeatIndex, Is.EqualTo(-1));
        Assert.That(match.victoryPanel.activeSelf, Is.True);
        Assert.That(match.victoryText.text, Is.EqualTo("Draw!"));
        Assert.That(player.CanAct || enemy.CanAct, Is.False);
    }

    [UnityTest]
    public IEnumerator PausedCountInResumesWithoutReplayingBufferedInput()
    {
        StartSong(CreateSilentTrack("Pause", 3, 0.25f, 0.5f));
        player.BufferCombatInput(false, true, 0);
        match.PauseFight();
        Assert.That(audioSync.IsPaused, Is.True);
        yield return new WaitForSecondsRealtime(0.45f);
        Assert.That(audioSync.CurrentBeatIndex, Is.EqualTo(-1));
        match.ResumeFight();
        Assert.That(audioSync.IsPaused, Is.False);

        float deadline = Time.realtimeSinceStartup + 3f;
        while (audioSync.CurrentBeatIndex < 0 && Time.realtimeSinceStartup < deadline)
            yield return null;

        Assert.That(audioSync.CurrentBeatIndex, Is.EqualTo(0));
        Assert.That(player.playerModel.GetLastNMoves(5), Is.Empty);
    }

    [UnityTest]
    public IEnumerator ScheduledBeatPublishesTimingBeforePhysicsImpact()
    {
        StartSong(CreateSilentTrack("Impact", 3, 0.15f, 0.5f));
        player.BufferCombatInput(true, false, 0);
        BeatDispatch? decisionBeat = null;
        BeatDispatch? actionBeat = null;
        double impactDsp = -1;
        void ObserveDecision() => decisionBeat = audioSync.CurrentBeat;
        void ObserveBeat() => actionBeat = audioSync.CurrentBeat;
        void ObserveDamage(int current, int maximum)
        {
            if (current < maximum) impactDsp = AudioSettings.dspTime;
        }

        AudioSync.OnDecisionBeat += ObserveDecision;
        AudioSync.OnBeat += ObserveBeat;
        enemy.health.onHealthChanged += ObserveDamage;
        try
        {
            float deadline = Time.realtimeSinceStartup + 2f;
            while (impactDsp < 0 && Time.realtimeSinceStartup < deadline)
                yield return null;

            Assert.That(decisionBeat.HasValue && actionBeat.HasValue, Is.True);
            var decision = decisionBeat.Value;
            var beat = actionBeat.Value;
            Assert.That(decision.Index, Is.Zero);
            Assert.That(decision.PlannedDspTime, Is.EqualTo(beat.PlannedDspTime));
            Assert.That(decision.IntervalSeconds, Is.EqualTo(0.35f).Within(0.001f));
            Assert.That(beat.DispatchedDspTime, Is.GreaterThanOrEqualTo(beat.PlannedDspTime));
            Assert.That(impactDsp, Is.GreaterThanOrEqualTo(beat.DispatchedDspTime));
            Debug.Log($"Beat dispatch delay: {(beat.DispatchedDspTime - beat.PlannedDspTime) * 1000:F2} ms. " +
                      $"Physics impact delay: {(impactDsp - beat.PlannedDspTime) * 1000:F2} ms.");
        }
        finally
        {
            AudioSync.OnDecisionBeat -= ObserveDecision;
            AudioSync.OnBeat -= ObserveBeat;
            enemy.health.onHealthChanged -= ObserveDamage;
        }
    }

#if UNITY_EDITOR
    private static readonly string[] Phase3Tracks = { "slate-circuit", "copper-current", "static-relay" };

    [UnityTest]
    public IEnumerator SupportedTrackCompletesAt60Fps([ValueSource(nameof(Phase3Tracks))] string track)
    {
        string path = "Assets/Songs/Phase3/" + track;
        var clip = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>(path + ".ogg");
        var map = UnityEditor.AssetDatabase.LoadAssetAtPath<TextAsset>(path + ".json");
        Assert.That(clip, Is.Not.Null);
        Assert.That(map, Is.Not.Null);

        var delays = new List<double>();
        var ids = new HashSet<int>();
        int skipped = 0;
        void ObserveBeat()
        {
            var beat = audioSync.CurrentBeat.Value;
            ids.Add(beat.Index);
            delays.Add((beat.DispatchedDspTime - beat.PlannedDspTime) * 1000);
            skipped += beat.SkippedBeats;
        }

        int frameLimit = Application.targetFrameRate;
        int vSync = QualitySettings.vSyncCount;
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 60;
        AudioSync.OnBeat += ObserveBeat;
        int expectedBeats;
        try
        {
            StartSong(new SongChoice { songName = track, audioClip = clip, beatMapJson = map });
            expectedBeats = audioSync.CurrentSongData.beats.Count;
            float deadline = Time.realtimeSinceStartup + clip.length + 5f;
            while (audioSync.IsPlaying && Time.realtimeSinceStartup < deadline)
                yield return null;
        }
        finally
        {
            AudioSync.OnBeat -= ObserveBeat;
            Application.targetFrameRate = frameLimit;
            QualitySettings.vSyncCount = vSync;
        }

        Assert.That(audioSync.IsPlaying, Is.False);
        Assert.That(match.victoryText.text, Is.EqualTo("Draw!"));
        Assert.That(ids.Count, Is.EqualTo(expectedBeats), "Missing beat IDs.");
        Assert.That(delays.Count, Is.EqualTo(ids.Count), "Duplicate beat IDs.");
        Assert.That(skipped, Is.Zero);
        delays.Sort();
        var p95 = delays[Mathf.CeilToInt(0.95f * delays.Count) - 1];
        Debug.Log($"{track}: {delays.Count} beats, p95 {p95:F2} ms, max {delays[delays.Count - 1]:F2} ms.");
        Assert.That(p95, Is.LessThanOrEqualTo(33));
    }
#endif

    private void AssertFacingAndSpacing(float facing)
    {
        Physics2D.SyncTransforms();
        var playerBounds = player.GetComponent<Collider2D>().bounds;
        var enemyBounds = enemy.GetComponent<Collider2D>().bounds;
        Assert.That(playerBounds.Intersects(enemyBounds), Is.False);
        Assert.That(Mathf.Sign(player.spriteRoot.localScale.x), Is.EqualTo(facing));
        Assert.That(Mathf.Sign(player.attackOrigin.localPosition.x), Is.EqualTo(facing));
    }

    private IEnumerator AttackAndExpectDamage()
    {
        player.BufferCombatInput(true, false);
        player.OnBeat();
        yield return new WaitForFixedUpdate();
        yield return new WaitForFixedUpdate();
        Assert.That(enemy.health.currentHealth, Is.EqualTo(enemy.health.maxHealth - player.attackDamage));
    }

    private T CreateFighter<T>(string name, float x, Team team) where T : Fighter
    {
        var body = CreateChild(name);
        body.transform.position = new Vector3(x, 0f, 0f);
        body.AddComponent<BoxCollider2D>().size = new Vector2(0.6f, 1f);
        body.AddComponent<Health>();
        var sprite = new GameObject("Sprite").transform;
        sprite.SetParent(body.transform, false);
        sprite.gameObject.AddComponent<SpriteRenderer>();
        var origin = new GameObject("Attack origin").transform;
        origin.SetParent(body.transform, false);
        origin.localPosition = Vector3.right * 0.2f;
        body.SetActive(false);
        T fighter = body.AddComponent<T>();
        fighter.spriteRoot = sprite;
        fighter.attackOrigin = origin;
        fighter.team = team;
        body.SetActive(true);
        return fighter;
    }

    private GameObject CreateChild(string name)
    {
        var child = new GameObject(name);
        child.transform.SetParent(fixture.transform, false);
        return child;
    }

    private SongChoice CreateSilentTrack(string name, int duration, float firstBeat, float? nextBeat = null)
    {
        const int frequency = 8000;
        var clip = AudioClip.Create(name, frequency * duration, 1, frequency, false);
        var songData = new SongData { bpm = 120f, beats = new List<float> { firstBeat } };
        if (nextBeat.HasValue) songData.beats.Add(nextBeat.Value);
        var beatMap = new TextAsset(JsonUtility.ToJson(songData));
        trackAssets.Add(clip);
        trackAssets.Add(beatMap);
        return new SongChoice { songName = name, audioClip = clip, beatMapJson = beatMap };
    }

    private void StartSong(SongChoice song)
    {
        GameManager.selectedSong = song;
        match.StartGameplay();
        Assert.That(audioSync.IsPlaying, Is.True);
    }
}
