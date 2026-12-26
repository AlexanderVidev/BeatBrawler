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
