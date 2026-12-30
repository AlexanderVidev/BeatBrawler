using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

public class PreferenceTests
{
    [Test]
    public void RejectsDamagedBindingsAtomically()
    {
        Assert.IsTrue(Bindings.TryDecode("A,D,Space,J,H,K,Escape", out var valid));
        Assert.AreEqual(KeyCode.J, valid[3]);
        foreach (string value in new[] { null, "", "A,D", new string(',', 129),
            "A,D,Space,J,H,A,Escape", "97,D,Space,J,H,K,Escape", "Escape,D,Space,J,H,K,A" })
        {
            Assert.IsFalse(Bindings.TryDecode(value, out var result));
            Assert.IsNull(result);
        }
    }

    [Test]
    public void RejectsNonFiniteVolume()
    {
        foreach (float value in new[] { float.NaN, float.PositiveInfinity, float.NegativeInfinity })
            Assert.AreEqual(.52f, PresentationSettings.Volume(value, .52f));
        Assert.AreEqual(1f, PresentationSettings.Volume(2f, .52f));
        Assert.AreEqual(0f, PresentationSettings.Volume(-1f, .52f));
    }
}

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
        if (!Object.FindFirstObjectByType<AudioListener>()) fixture.AddComponent<AudioListener>();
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

    private static readonly float[] AttackTempos={95.703125f,120f,151.99908f};
    private static readonly bool[] ControlModes={false,true};

    [Test]
    public void UnifiedGestureRequiresSameWindowAndConsumesEachHoldOnce()
    {
        var g=new UnifiedAttackGesture();
        var none=UnifiedAttackGesture.Intent.None;
        Assert.AreEqual(none,g.Sample(false,false,0,-1,false,false,-1));
        Assert.AreEqual(none,g.Sample(true,true,.81,0,true,false,-1));
        Assert.AreEqual(UnifiedAttackGesture.Intent.Light,g.Sample(false,false,.87,0,true,false,-1));
        Assert.AreEqual(none,g.Sample(false,false,.9,0,true,false,-1));
        // Press too close to a beat: a late short release is not a strike or a charge.
        g.Sample(true,true,.98,0,true,false,-1);
        Assert.AreEqual(none,g.Sample(false,false,1.02,-1,false,false,-1));
        // Offbeat press may become a deliberate hold, but may not become a tap.
        g.Sample(true,true,1.1,-1,false,false,-1);
        Assert.AreEqual(none,g.Sample(false,false,1.16,1,true,false,-1));
        g.Sample(true,true,1.20,-1,false,false,-1);
        Assert.AreEqual(UnifiedAttackGesture.Intent.StartCharge,g.Sample(true,false,1.42,1,true,false,-1));
        Assert.AreEqual(none,g.Sample(true,false,1.45,1,true,false,-1));
        Assert.AreEqual(UnifiedAttackGesture.Intent.ReleaseHeavy,g.Sample(false,false,1.88,2,false,true,1));
        // Releasing a reserved hold before it starts cancels, not downgrades.
        g.Sample(true,true,2.1,-1,false,false,-1);
        Assert.AreEqual(UnifiedAttackGesture.Intent.StartCharge,g.Sample(true,false,2.23,3,true,false,-1));
        Assert.AreEqual(UnifiedAttackGesture.Intent.CancelCharge,g.Sample(false,false,2.24,3,true,false,-1));
        // Paused/interrupted held input cannot rearm until a release is observed.
        g.Reset();
        Assert.AreEqual(none,g.Sample(true,true,3.0,4,true,false,-1));
        Assert.AreEqual(none,g.Sample(true,false,3.5,5,true,false,-1));
        Assert.AreEqual(none,g.Sample(false,false,3.6,5,true,false,-1));
        g.Sample(true,true,3.65,5,true,false,-1);
        Assert.AreEqual(UnifiedAttackGesture.Intent.Light,g.Sample(false,false,3.7,5,true,false,-1));
        g.Sample(true,true,4.0,-1,false,false,-1);
        Assert.AreEqual(UnifiedAttackGesture.Intent.StartCharge,g.Sample(true,false,4.2,6,true,false,-1));
        Assert.AreEqual(UnifiedAttackGesture.Intent.CancelCharge,g.Sample(false,false,4.4,-1,false,true,6));
        g.Sample(true,true,5.0,-1,false,false,-1);
        Assert.AreEqual(UnifiedAttackGesture.Intent.StartCharge,g.Sample(true,false,5.2,7,true,false,-1));
        Assert.AreEqual(UnifiedAttackGesture.Intent.CancelCharge,g.Sample(false,false,6.8,10,false,true,7));
        // Same-frame down/up is a tap, not a fabricated hold.
        Assert.AreEqual(UnifiedAttackGesture.Intent.Light,g.Sample(false,true,7.0,11,true,false,-1));
    }

    [TestCase(30)]
    [TestCase(60)]
    [TestCase(120)]
    public void UnifiedTapAcceptanceComparisonAtFrameRates(int fps)
    {
        foreach(float bpm in AttackTempos)
        {
            int baseline=0, unified=0, accidental=0, attempts=0;
            double totalExtra=0;
            double dt=1.0/fps;
            float due=.75f+180f/bpm;
            foreach(double duration in new[]{.040,.080,.110})
            for(int offset=10;offset<=200;offset+=10)
            for(int phase=0;phase<3;phase++)
            {
                attempts++;
                var clock=new BeatSchedule(new[]{due},bpm,0,0);
                var gesture=new UnifiedAttackGesture();
                bool wasHeld=false, baselineAccepted=false;
                double sampledPress=0;
                for(double t=due-.32+phase*dt/3;t<due+.20;t+=dt)
                {
                    clock.TryDispatch(t,out _);
                    bool window=clock.TryGetInputBeat(t,.20f,out int id);
                    bool held=t>=due-offset*.001 && t<due-offset*.001+duration;
                    bool pressed=held && !wasHeld;
                    if(pressed) { sampledPress=t; if(window) { baseline++; baselineAccepted=true; } }
                    var intent=gesture.Sample(held,pressed,t,window?id:-1,window,false,-1);
                    if(intent==UnifiedAttackGesture.Intent.Light)
                    {
                        Assert.IsTrue(baselineAccepted);
                        unified++;
                        totalExtra+=t-sampledPress;
                    }
                    if(intent==UnifiedAttackGesture.Intent.StartCharge) accidental++;
                    wasHeld=held;
                }
            }
            Assert.Less(unified,baseline,"Release-before-beat limits the available tap window.");
            Assert.Greater(unified,0);
            // A nominal 110 ms hold may quantize across the 120 ms threshold at low FPS;
            // count this cost rather than pretending threshold classification is frame-exact.
            TestContext.WriteLine($"AB bpm={bpm:F3} fps={fps} attempts={attempts} baseline={baseline} unified={unified} accidentalCharge={accidental} extraMs={totalExtra*1000/unified:F1}");
        }
    }

    [UnityTest]
    public IEnumerator BothControlModesLandLightAndHeavyAtAllTempos(
        [ValueSource(nameof(AttackTempos))] float bpm,[ValueSource(nameof(ControlModes))] bool unified)
    {
        Assert.IsTrue(match.SetExperimentalAttackControls(unified));
        var song=CreateSilentTrack("A/B controls",8,.75f);
        song.beatMapJson=new TextAsset(JsonUtility.ToJson(new SongData
        {
            bpm=bpm,beats=Enumerable.Range(0,10).Select(i=>.75f+i*60f/bpm).ToList()
        }));
        trackAssets.Add(song.beatMapJson);
        bool j=false,h=false,press=false;
        player.ReadAttackHeld=()=>j;
        player.ReadChargeHeld=()=>h;
        player.ReadInput=()=>(0f,press,false);
        player.JumpPressed=()=>false;
        // Let the fixture initialize before starting the real-time input window.
        yield return null;
        float deadline = 0;
        for (int attempt = 0; attempt < 2; attempt++)
        {
            StartSong(song);
            Assert.AreEqual(unified, player.UnifiedAttack);
            deadline = Time.realtimeSinceStartup + 6;
            double last = AudioSettings.dspTime;
            bool crossedWindow = false;
            while (audioSync.CurrentBeatIndex < 0 && Time.realtimeSinceStartup < deadline)
            {
                if (audioSync.TryGetInputBeat(.19f, out int target) && target == 0) break;
                last = AudioSettings.dspTime;
                yield return null;
                if (audioSync.CurrentBeat is BeatDispatch first)
                    crossedWindow = first.Index == 0 && last <= first.PlannedDspTime - .19;
            }
            // Only a measured hitch before any input may restart the fixture.
            if (!crossedWindow || attempt != 0) break;
            Debug.LogWarning("Setup frame crossed the entire first input window. Restarting once.");
            audioSync.StopSongPlayback();
            yield return null;
        }
        Assert.AreEqual(-1, audioSync.CurrentBeatIndex);
        Assert.IsTrue(audioSync.TryGetInputBeat(.19f, out int opening) && opening == 0);
        j=true; press=true;
        yield return null;
        press=false;
        yield return null;
        j=false;
        while(audioSync.CurrentBeatIndex<0 && Time.realtimeSinceStartup<deadline) yield return null;
        yield return new WaitForSeconds(.16f);
        Assert.AreEqual(90,enemy.health.currentHealth,"Light must resolve once on beat 0.");
        Assert.IsFalse(player.Charging);
        Assert.IsFalse(player.StrikeRecoveredForBeat(1));
        // Deliberate long hold through recovery; earliest eligible charge beat is 2.
        if(unified) j=true; else h=true;
        while(!player.Charging && Time.realtimeSinceStartup<deadline) yield return null;
        Assert.IsTrue(player.Charging);
        Assert.AreEqual(2,player.ChargeBeat);
        while(!audioSync.TryGetInputBeat(.16f,out _) && Time.realtimeSinceStartup<deadline) yield return null;
        j=h=false;
        while(audioSync.CurrentBeatIndex<3 && Time.realtimeSinceStartup<deadline) yield return null;
        yield return new WaitForSeconds(.16f);
        Assert.AreEqual(74,enemy.health.currentHealth,"Heavy release must resolve once on beat 3.");
        Assert.IsFalse(player.Charging);
        Assert.IsFalse(player.StrikeRecoveredForBeat(4));
        Assert.IsFalse(player.StrikeRecoveredForBeat(5));
        Assert.IsTrue(player.StrikeRecoveredForBeat(6));
        TestContext.WriteLine($"AB live bpm={bpm:F3} unified={unified} lightBeat=0 heavyStart=2 heavyRelease=3 hp=74");
    }

    [UnityTest]
    public IEnumerator UnifiedAttackCancelsOnGuardPauseJumpHitAndRoundReset()
    {
        Assert.IsTrue(match.SetExperimentalAttackControls(true));
        var song=CreateSilentTrack("Unified cancellation",8,.75f);
        song.beatMapJson=new TextAsset(JsonUtility.ToJson(new SongData
        {
            bpm=120,beats=Enumerable.Range(0,12).Select(i=>.75f+i*.5f).ToList()
        }));
        trackAssets.Add(song.beatMapJson);
        bool held=false,guard=false,jump=false;
        player.ReadInput=()=>(0f,false,guard);
        player.ReadAttackHeld=()=>held;
        player.ReadChargeHeld=()=>true; // H must be ignored in experimental mode.
        player.JumpPressed=()=>jump;
        StartSong(song);
        yield return null;
        held=true;
        float deadline=Time.realtimeSinceStartup+7;
        while(!player.Charging && Time.realtimeSinceStartup<deadline) yield return null;
        Assert.IsTrue(player.Charging);
        guard=true;
        yield return null;
        Assert.IsFalse(player.Charging);
        guard=false;
        while(audioSync.CurrentBeatIndex<1 && Time.realtimeSinceStartup<deadline) yield return null;
        Assert.IsFalse(player.Charging || player.SwingActive);
        held=false; yield return null; yield return null;
        held=true;
        while(!player.Charging && Time.realtimeSinceStartup<deadline) yield return null;
        Assert.IsTrue(player.Charging);
        player.ReceiveHit(10);
        Assert.IsFalse(player.Charging);
        match.PauseFight();
        Assert.IsTrue(match.SetExperimentalAttackControls(false));
        Assert.IsTrue(player.UnifiedAttack,"Changing next-round preference must not remap a live fight.");
        match.ResumeFight();
        while(audioSync.CurrentBeatIndex<4 && Time.realtimeSinceStartup<deadline) yield return null;
        Assert.IsFalse(player.Charging || player.SwingActive);
        Assert.AreEqual(100,enemy.health.currentHealth);
        held=false; yield return null; yield return null;
        held=true; jump=true;
        yield return null;
        jump=false;
        Assert.IsTrue(player.Airborne);
        while(player.Airborne && Time.realtimeSinceStartup<deadline) yield return null;
        Assert.IsFalse(player.Charging || player.SwingActive);
        player.ReceiveHit(100);
        Assert.IsFalse(player.CanAct);
        match.ResetFight();
        Assert.IsFalse(player.UnifiedAttack);
        Assert.IsTrue(player.CanAct);
        Assert.AreEqual(100,enemy.health.currentHealth);
    }

    [UnityTest]
    public IEnumerator HeavyInputReleaseHitsAndReservesTwoBeats()
    {
        StartSong(CreateSilentTrack("Heavy",5,.65f,1.25f));
        bool held=false;
        player.ReadChargeHeld=()=>held;
        player.ReadInput=()=>(0,false,false);
        player.JumpPressed=()=>false;
        yield return null;
        held=true;
        float deadline=Time.realtimeSinceStartup+3;
        while(!player.Charging && Time.realtimeSinceStartup<deadline) yield return null;
        Assert.IsTrue(player.Charging);
        Assert.AreEqual(0,player.ChargeBeat);
        Assert.IsFalse(player.SwingActive || player.TryJump());
        float x=player.MovementX;
        player.MoveHorizontally(1,1);
        Assert.AreEqual(x,player.MovementX);
        while(!audioSync.TryGetInputBeat(.14f,out _) && Time.realtimeSinceStartup<deadline) yield return null;
        held=false;
        while(audioSync.CurrentBeatIndex<1 && Time.realtimeSinceStartup<deadline) yield return null;
        yield return new WaitForSeconds(.17f);
        Assert.AreEqual(84,enemy.health.currentHealth);
        Assert.IsFalse(player.Charging);
        Assert.IsFalse(player.StrikeRecoveredForBeat(2));
        Assert.IsFalse(player.StrikeRecoveredForBeat(3));
        Assert.IsTrue(player.StrikeRecoveredForBeat(4));
    }

    [UnityTest]
    public IEnumerator HeavyFullChargeAndInterruptTimeoutReset()
    {
        StartSong(CreateSilentTrack("Heavy lifecycle",8,5f));
        player.ReadInput=()=>(0,false,false);
        player.ReadChargeHeld=()=>false;
        Assert.IsTrue(player.TryBeginCharge(0));
        Assert.IsFalse(player.ReleaseCharge(0,10,player.hitboxSize,player.hitboxOffset));
        Assert.IsTrue(player.ReleaseCharge(2,10,player.hitboxSize,player.hitboxOffset));
        Assert.IsFalse(player.ReleaseCharge(2,10,player.hitboxSize,player.hitboxOffset));
        yield return new WaitForSeconds(.17f);
        Assert.AreEqual(78,enemy.health.currentHealth);
        Assert.IsTrue(player.TryBeginCharge(5));
        player.ReceiveHit(10);
        Assert.IsFalse(player.Charging);
        Assert.IsFalse(player.ReleaseCharge(6,10,player.hitboxSize,player.hitboxOffset));
        Assert.IsTrue(player.TryBeginCharge(7));
        player.ExpireCharge(9);
        Assert.IsFalse(player.Charging);
        Assert.IsTrue(player.TryBeginCharge(10));
        match.PauseFight();
        Assert.IsFalse(player.Charging);
        match.ResumeFight();
        Assert.IsTrue(player.TryBeginCharge(11));
        match.ResetFight();
        Assert.IsFalse(player.Charging);
        Assert.IsTrue(player.TryBeginCharge(0));
        player.ReceiveHit(100);
        Assert.IsFalse(player.Charging);
    }

    [UnityTest]
    public IEnumerator HeavyContactsRespectPerfectAndOrdinaryGuard()
    {
        StartSong(CreateSilentTrack("Heavy guard",4,.65f,1.25f));
        bool pressed=false;
        player.ReadInput=()=>(0,false,pressed || audioSync.TryGetInputBeat(Fighter.PerfectWindow,out _));
        player.GuardPressed=()=> { if(pressed) return false; pressed=true; return true; };
        Assert.IsTrue(enemy.TryBeginCharge(0));
        float deadline=Time.realtimeSinceStartup+4;
        while(!player.GuardActive && Time.realtimeSinceStartup<deadline) yield return null;
        Assert.IsTrue(player.PerfectActive);
        Assert.IsTrue(enemy.ReleaseCharge(1,10,enemy.hitboxSize,enemy.hitboxOffset));
        yield return new WaitForSeconds(.16f);
        Assert.AreEqual(100,player.health.currentHealth);
        // Reset the attacker only, leaving the continuous held-K state intact.
        enemy.ResetFighter();
        Assert.IsTrue(enemy.TryBeginCharge(0));
        while((!player.GuardActive || audioSync.CurrentBeatIndex<1) && Time.realtimeSinceStartup<deadline) yield return null;
        Assert.IsTrue(player.GuardActive);
        Assert.IsFalse(player.PerfectActive);
        Assert.IsTrue(enemy.ReleaseCharge(2,10,enemy.hitboxSize,enemy.hitboxOffset));
        yield return new WaitForSeconds(.16f);
        Assert.AreEqual(96,player.health.currentHealth);
    }

    [UnityTest]
    public IEnumerator HeavyInputEarlyReleaseAndHeldTimeoutDoNotAttack()
    {
        var song=CreateSilentTrack("Heavy holds",6,.65f,1.25f);
        var data=new SongData { bpm=120f, beats=new List<float>{.65f,1.25f,1.85f,2.45f,3.05f,3.65f,4.25f,4.85f} };
        song.beatMapJson=new TextAsset(JsonUtility.ToJson(data));
        trackAssets.Add(song.beatMapJson);
        StartSong(song);
        bool held=false;
        player.ReadChargeHeld=()=>held;
        player.ReadInput=()=>(0,false,false);
        player.JumpPressed=()=>false;
        yield return null;
        held=true;
        float deadline=Time.realtimeSinceStartup+5.5f;
        while(!player.Charging && Time.realtimeSinceStartup<deadline) yield return null;
        Assert.IsTrue(player.Charging);
        held=false; // release immediately after start, outside the next input window
        yield return null;
        yield return null;
        Assert.IsFalse(player.Charging);
        held=true;
        while(audioSync.CurrentBeatIndex<5 && Time.realtimeSinceStartup<deadline) yield return null;
        Assert.AreEqual(5,audioSync.CurrentBeatIndex);
        Assert.IsFalse(player.Charging || player.SwingActive);
        Assert.AreEqual(100,enemy.health.currentHealth);
        held=false;
        yield return null;
        yield return null;
        held=true;
        while(!player.Charging && Time.realtimeSinceStartup<deadline) yield return null;
        Assert.IsTrue(player.Charging,"A fresh H hold should rearm after the timeout.");
    }

    [Test]
    public void PerfectTimingHasAStrictDeadline()
    {
        var map = new BeatSchedule(new[] { 1f }, 120, 0, 0);
        Assert.IsFalse(map.TryGetInputBeat(.924, Fighter.PerfectWindow, out _));
        Assert.IsTrue(map.TryGetInputBeat(.925, Fighter.PerfectWindow, out _));
        Assert.IsTrue(map.TryGetInputBeat(.999, Fighter.PerfectWindow, out _));
        Assert.IsFalse(map.TryGetInputBeat(1, Fighter.PerfectWindow, out _));
    }

    [UnityTest]
    public IEnumerator PerfectGuardStopsDamageOnceThenHeldGuardTakesChip()
    {
        var sounds = CreateChild("Precision audio").AddComponent<CombatAudio>();
        StartSong(CreateSilentTrack("Precision", 4, .65f, 1.25f));
        bool pressed = false;
        player.ReadInput = () => (0f,false,pressed || audioSync.TryGetInputBeat(Fighter.PerfectWindow,out _));
        player.GuardPressed = () =>
        {
            if (pressed) return false;
            pressed = true;
            return true;
        };
        float deadline = Time.realtimeSinceStartup + 5;
        while (!player.GuardActive && Time.realtimeSinceStartup < deadline) yield return null;
        Assert.IsTrue(player.GuardActive);
        player.ReceiveHit(10);
        Assert.AreEqual(100,player.health.currentHealth);
        Assert.AreEqual(CombatCue.PerfectBlock,sounds.LastCue);
        int first = audioSync.CurrentBeatIndex;
        while ((!player.GuardActive || audioSync.CurrentBeatIndex == first) &&
            Time.realtimeSinceStartup < deadline) yield return null;
        Assert.AreNotEqual(first,audioSync.CurrentBeatIndex);
        player.ReceiveHit(10);
        Assert.AreEqual(98,player.health.currentHealth);
        match.ResetFight();
        player.ReceiveHit(10);
        Assert.AreEqual(90,player.health.currentHealth);
    }

    [Test]
    public void MenuRoutesStartOnlyKnownTrackAndReturnSafelyFromPauseAndResult()
    {
        var first = CreateSilentTrack("First menu track",4,2f);
        var second = CreateSilentTrack("Second menu track",4,2f);
        match.songLibrary = new List<SongChoice> { first,second };
        Assert.IsFalse(match.LaunchTrack(null));
        Assert.IsFalse(match.LaunchTrack(CreateSilentTrack("Unknown",4,2f)));
        match.OnClickStartGame();
        Assert.IsTrue(match.LaunchTrack(first));
        Assert.AreSame(first,GameManager.selectedSong);
        Assert.IsFalse(match.LaunchTrack(second));
        match.PauseFight();
        match.ReturnToTitle();
        Assert.IsTrue(match.startMenuPanel.activeSelf);
        Assert.IsFalse(audioSync.IsPlaying || audioSync.IsPaused || player.CanAct || enemy.CanAct);
        match.OnClickStartGame();
        Assert.IsTrue(match.LaunchTrack(second));
        Assert.AreSame(second,GameManager.selectedSong);
        enemy.ReceiveHit(1000);
        Assert.IsTrue(match.victoryPanel.activeSelf);
        match.ReturnToTrackSelection();
        Assert.IsTrue(match.songMenuPanel.activeSelf);
        Assert.IsFalse(match.victoryPanel.activeSelf || player.CanAct || enemy.CanAct);
        Assert.IsTrue(match.LaunchTrack(first));
        Assert.IsTrue(player.CanAct && enemy.CanAct);
        Assert.AreEqual(100,enemy.health.currentHealth);
    }

    [Test]
    public void CombatSoundWavesAreDeterministicDistinctAndBounded()
    {
        var cues = System.Enum.GetValues(typeof(CombatCue)).Cast<CombatCue>();
        var lengths = new HashSet<int>();
        foreach(var cue in cues)
        {
            var first = CombatSoundDesign.Build(cue);
            var second = CombatSoundDesign.Build(cue);
            Assert.AreEqual(first,second);
            Assert.IsTrue(lengths.Add(first.Length));
            Assert.That(first.Max(x=>Mathf.Abs(x)),Is.EqualTo(.62f).Within(.001f));
            Assert.That(first[0],Is.Zero);
            Assert.That(first[first.Length-1],Is.Zero);
        }
    }

    [Test]
    public void CombatCuesAndPauseTrackSelectionFollowRealEvents()
    {
        var audio = CreateChild("Combat audio").AddComponent<CombatAudio>();
        StartSong(CreateSilentTrack("Audio cue",4,2f));
        player.BufferCombatInput(true,false);
        player.OnBeat();
        Assert.AreEqual(CombatCue.Swing,audio.LastCue);
        enemy.ReceiveHit(10);
        Assert.AreEqual(CombatCue.Hit,audio.LastCue);
        match.ResetFight();
        player.BufferCombatInput(false,true);
        player.OnBeat();
        player.ReceiveHit(10);
        Assert.AreEqual(CombatCue.Block,audio.LastCue);
        Assert.AreEqual(98,player.health.currentHealth);
        match.PauseFight();
        Assert.IsTrue(audioSync.IsPaused);
        match.ReturnToTrackSelection();
        Assert.IsFalse(audioSync.IsPlaying || audioSync.IsPaused);
        Assert.IsTrue(match.songMenuPanel.activeSelf);
        Assert.IsFalse(player.CanAct || enemy.CanAct);
        match.StartGameplay();
        Assert.IsTrue(player.CanAct && enemy.CanAct);
        enemy.ReceiveHit(1000);
        Assert.AreEqual(CombatCue.Knockout,audio.LastCue);
        Assert.IsTrue(match.victoryPanel.activeSelf);
    }

    [UnityTest]
    public IEnumerator VolumeChangesDoNotStopTheBeatSchedule()
    {
        float music = PresentationSettings.Music, effects = PresentationSettings.Effects;
        bool reduced = PresentationSettings.ReducedEffects;
        try
        {
            StartSong(CreateSilentTrack("Mute",4,.35f,1.2f));
            PresentationSettings.Music=0;
            PresentationSettings.Effects=0;
            PresentationSettings.ReducedEffects=true;
            yield return null;
            Assert.AreEqual(0,audioSync.GetComponent<AudioSource>().volume);
            float until = Time.realtimeSinceStartup+3;
            while(audioSync.CurrentBeatIndex<0 && Time.realtimeSinceStartup<until) yield return null;
            Assert.GreaterOrEqual(audioSync.CurrentBeatIndex,0);
            Assert.IsTrue(audioSync.IsPlaying);
            PresentationSettings.Music=2;
            Assert.AreEqual(1,PresentationSettings.Music);
            PresentationSettings.Effects=-1;
            Assert.AreEqual(0,PresentationSettings.Effects);
        }
        finally
        {
            PresentationSettings.Music=music;
            PresentationSettings.Effects=effects;
            PresentationSettings.ReducedEffects=reduced;
        }
    }

    [Test]
    public void QueuedActionReflectsLatestAcceptedInputAndClearsOnPause()
    {
        StartSong(CreateSilentTrack("Queued cue", 4, 2f));
        Assert.AreEqual(CombatAction.Idle, player.QueuedAction);
        player.BufferCombatInput(true,false,0);
        Assert.AreEqual(CombatAction.Attack, player.QueuedAction);
        player.BufferCombatInput(true,true,0);
        Assert.AreEqual(CombatAction.Guard, player.QueuedAction);
        match.PauseFight();
        Assert.AreEqual(CombatAction.Idle, player.QueuedAction);
        match.ResumeFight();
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
        // Stop in range by input, since bodies no longer stop one another.
        player.MoveHorizontally(1f, 1.325f/player.moveSpeed);
        AssertFacingAndSpacing(1f);
        yield return AttackAndExpectDamage();

        match.ResetFight();
        player.transform.position = new Vector3(0.675f, 0f, 0f);
        enemy.transform.position = new Vector3(-0.675f, 0f, 0f);
        Physics2D.SyncTransforms();
        for (int step = 0; step < 50; step++) player.MoveHorizontally(1f, 0.02f);
        Assert.That(player.transform.position.x, Is.EqualTo(player.maxX));
        // Stop in range by input, since bodies no longer stop one another.
        player.MoveHorizontally(-1f, 1.325f/player.moveSpeed);
        AssertFacingAndSpacing(-1f);
        yield return AttackAndExpectDamage();
    }

    [TestCase(-1,100,0f)]
    [TestCase(0,100,0f)]
    [TestCase(1,100,.01f)]
    [TestCase(101,100,1f)]
    [TestCase(1,0,0f)]
    public void MirroredLifeBarsUseCurrentHealth(int hp,int max,float expected)
    {
        Assert.AreEqual(expected,MatchMenuView.LifeFraction(hp,max),.00001f);
    }

    [TestCase(0,-1,3,2)]
    [TestCase(2,1,3,0)]
    [TestCase(0,1,2,1)]
    public void MenuNavigationWraps(int index,int direction,int count,int expected)
    {
        Assert.AreEqual(expected,MatchMenuView.WrapSelection(index,direction,count));
    }

    [UnityTest]
    public IEnumerator WalkThroughBothDirectionsAndStrikeWithoutPushing()
    {
        StartSong(CreateSilentTrack("Crossover",8,4f));
        player.ReadInput = () => (0,false,false);
        player.JumpPressed = () => false;
        enemy.transform.position = Vector3.zero;
        Physics2D.SyncTransforms();
        foreach (int sign in new[] { 1,-1 })
        {
            player.transform.position = Vector3.left * sign;
            player.MoveHorizontally(sign,1/player.moveSpeed);
            Assert.AreEqual(0,player.transform.position.x,.001f);
            player.MoveHorizontally(sign,1/player.moveSpeed);
            yield return null;
            yield return null;
            Assert.AreEqual(sign,player.transform.position.x,.001f);
            Assert.AreEqual(0,enemy.transform.position.x,.001f);
            AssertFacingAndSpacing(-sign);
            Assert.AreEqual(sign,Mathf.Sign(enemy.spriteRoot.localScale.x));
            Assert.AreEqual(sign,Mathf.Sign(enemy.attackOrigin.localPosition.x));
        }
        yield return AttackAndExpectDamage();
        Assert.IsTrue(player.SwingActive);
        player.MoveHorizontally(1,2/player.moveSpeed);
        Assert.AreEqual(1,Mathf.Sign(player.attackOrigin.localPosition.x));
        Assert.IsFalse(player.TryJump());
        yield return new WaitForSeconds(.2f);
        AssertFacingAndSpacing(-1);
        Assert.AreEqual(90,enemy.health.currentHealth);
    }

    [UnityTest]
    public IEnumerator JumpCrossesPausesLandsAndResetsBothFighters()
    {
        StartSong(CreateSilentTrack("Jump",8,4f));
        player.ReadInput = () => (0,false,false);
        bool pressed = true;
        player.JumpPressed = () => { bool value = pressed; pressed = false; return value; };
        player.BufferCombatInput(true,false,0);
        yield return null;
        yield return new WaitForFixedUpdate();
        Assert.IsTrue(player.Airborne && player.Rising);
        Assert.AreEqual(CombatAction.Idle,player.QueuedAction);
        Assert.IsFalse(player.TryJump());
        player.BufferCombatInput(false,true,0);
        Assert.AreEqual(CombatAction.Idle,player.QueuedAction);
        player.MoveHorizontally(1,2.35f/player.moveSpeed);
        AssertFacingAndSpacing(-1);
        match.PauseFight();
        float y = player.transform.position.y;
        Assert.Greater(y,0);
        yield return new WaitForSecondsRealtime(.1f);
        Assert.AreEqual(y,player.transform.position.y);
        match.ResumeFight();
        yield return new WaitForSeconds(.75f);
        Assert.IsFalse(player.Airborne);
        Assert.AreEqual(0,player.transform.position.y,.001f);
        Assert.IsTrue(enemy.TryJump());
        yield return new WaitForFixedUpdate();
        Assert.Greater(enemy.transform.position.y,0);
        match.ResetFight();
        Assert.IsFalse(player.Airborne || enemy.Airborne);
        Assert.AreEqual(0,enemy.transform.position.y,.001f);
        Assert.IsTrue(player.TryJump());
        yield return new WaitForFixedUpdate();
        player.ReceiveHit(1000);
        Assert.IsFalse(player.Airborne);
        Assert.AreEqual(0,player.transform.position.y,.001f);
    }

    [UnityTest]
    public IEnumerator GroundStrikeMissesAtApexAndHitsAfterLanding()
    {
        StartSong(CreateSilentTrack("Height",8,4f));
        player.ReadInput = () => (0,false,false);
        player.JumpPressed = () => false;
        Assert.IsTrue(enemy.TryJump());
        yield return new WaitForSeconds(.26f);
        Assert.Greater(enemy.transform.position.y,1f);
        player.BufferCombatInput(true,false);
        player.CommitBeat(-1);
        Assert.IsTrue(player.SwingActive);
        yield return new WaitForSeconds(.48f);
        Assert.IsFalse(enemy.Airborne);
        Assert.AreEqual(enemy.health.maxHealth,enemy.health.currentHealth);
        yield return AttackAndExpectDamage();
    }

    [UnityTest]
    public IEnumerator MainDimensionsHitAtCrossoverButDoNotExtendOuterRange()
    {
        StartSong(CreateSilentTrack("Close",8,4f));
        player.ReadInput = () => (0,false,false);
        player.JumpPressed = () => false;
        player.GetComponent<BoxCollider2D>().size = Vector2.one;
        enemy.GetComponent<BoxCollider2D>().size = Vector2.one;
        player.attackOrigin.localPosition = enemy.attackOrigin.localPosition = Vector3.right*.6f;
        player.transform.position = Vector3.zero;
        int contactBeat=100;
        foreach (float gap in new[]{-.1f,0f,.1f,-2.45f,2.45f,-2.55f,2.55f})
        {
            enemy.transform.position = Vector3.right*gap;
            Physics2D.SyncTransforms();
            bool expected = Mathf.Abs(gap)<2.5f;
            Assert.AreEqual(expected,enemy.CanReachOpponent(),"forecast at "+gap);
            int before = enemy.health.currentHealth;
            player.BufferCombatInput(true,false);
            player.CommitBeat(contactBeat); contactBeat+=2;
            yield return new WaitForSeconds(.2f);
            Assert.AreEqual(expected ? 10 : 0,before-enemy.health.currentHealth,"contact at "+gap);
        }
    }

    [UnityTest]
    public IEnumerator GroundedHitBrieflyStopsMovementButPreservesQueuedGuard()
    {
        StartSong(CreateSilentTrack("Reaction",8,4f));
        player.ReadInput=()=>(0,false,false);
        player.JumpPressed=()=>false;
        float x=player.transform.position.x;
        player.BufferCombatInput(false,true,0);
        player.ReceiveHit(10);
        player.MoveHorizontally(1,.05f);
        Assert.AreEqual(x,player.transform.position.x);
        Assert.IsFalse(player.TryJump());
        Assert.AreEqual(CombatAction.Guard,player.QueuedAction);
        yield return new WaitForSeconds(.12f);
        player.MoveHorizontally(1,.05f);
        Assert.Greater(player.transform.position.x,x);
        match.ResetFight();
        Assert.IsFalse(player.HitReaction);
    }

    private static readonly bool[] DefeatedFighters = { false, true };

    [UnityTest]
    public IEnumerator HealthDisplayReachesZeroBeforeKoAndResets(
        [ValueSource(nameof(DefeatedFighters))] bool playerLoses)
    {
        Fighter loser = playerLoses ? player : enemy;
        Fighter winner = playerLoses ? enemy : player;
        var hud = new GameObject("Health HUD", typeof(RectTransform));
        hud.transform.SetParent(fixture.transform, false);
        hud.SetActive(false);
        var display = hud.AddComponent<HealthBarUI>();
        display.targetHealth = loser.health;
        display.slider = hud.AddComponent<Slider>();
        var healthFill = new GameObject("HP fill", typeof(RectTransform), typeof(Image));
        healthFill.transform.SetParent(hud.transform, false);
        display.fill = healthFill.GetComponent<Image>();
        var label = new GameObject("HP text", typeof(RectTransform));
        label.transform.SetParent(hud.transform, false);
        display.healthText = label.AddComponent<TextMeshProUGUI>();
        hud.SetActive(true);
        yield return null;

        int deaths = 0;
        loser.health.onDeath += () =>
        {
            deaths++;
            AssertHealth(0);
            Assert.That(match.victoryPanel.activeSelf, Is.True);
            Assert.That(loser.CanAct || winner.CanAct, Is.False);
        };

        void AssertHealth(int hp)
        {
            Assert.That(loser.health.currentHealth, Is.EqualTo(hp));
            Assert.That(display.slider.value, Is.EqualTo(hp));
            Assert.That(display.fill.enabled, Is.EqualTo(hp > 0), "Visible HP fill must disappear at KO and return on reset.");
            Assert.That(display.healthText.text, Is.EqualTo($"{hp} / 100"));
        }

        StartSong(CreateSilentTrack("Lethal and overkill", 8, 3f));
        AssertHealth(100);
        if (playerLoses)
        {
            player.BufferCombatInput(false, true);
            player.OnBeat();
            player.ReceiveHit(10);
            AssertHealth(98);
            yield return new WaitForSeconds(player.timingRange + 0.02f);
        }

        loser.ReceiveHit(loser.health.currentHealth - 20);
        AssertHealth(20);
        loser.ReceiveHit(10);
        AssertHealth(10);
        match.ReportKO(loser);
        Assert.That(loser.CanCommitAction, Is.True);
        Assert.That(match.victoryPanel.activeSelf, Is.False);
        Assert.That(deaths, Is.Zero);

        loser.ReceiveHit(10);
        Assert.That(deaths, Is.EqualTo(1));
        Assert.That(match.victoryText.text, Is.EqualTo(playerLoses ? "Enemy Wins!" : "Player Wins!"));
        loser.health.TAKE(99);
        Assert.That(deaths, Is.EqualTo(1));

        match.OnClickPlayAgain();
        match.OnClickKeepSong();
        AssertHealth(100);
        Assert.That(loser.CanCommitAction, Is.True);
        loser.ReceiveHit(90);
        AssertHealth(10);
        loser.ReceiveHit(99);
        AssertHealth(0);
        Assert.That(deaths, Is.EqualTo(2));
    }

    [Test]
    public void CyclicScheduleKeepsAbsoluteBeatIdsAndPhaseAcrossHitches()
    {
        var schedule=new BeatSchedule(new[]{.125f,.625f,1.125f,1.625f},120,10,0,2,12);
        for(int i=0;i<12;i++)
        {
            double due=10.125+i*.5;
            Assert.IsTrue(schedule.TryGetInputBeat(due-.05,.1f,out int id));
            Assert.AreEqual(i,id);
            Assert.IsFalse(schedule.TryDispatch(due-.001,out _));
            Assert.IsTrue(schedule.TryDispatch(due,out var beat));
            Assert.AreEqual(i,beat.Index);
            Assert.AreEqual(12+i%4,schedule.SourceIndex(i));
            Assert.AreEqual(.5f,beat.IntervalSeconds,.00001);
            Assert.IsFalse(schedule.TryDispatch(due,out _));
        }
        Assert.IsTrue(schedule.TryDispatch(20.23,out var hitch));
        Assert.AreEqual(20,hitch.Index);
        Assert.AreEqual(8,hitch.SkippedBeats);
        schedule.DelayBy(3);
        Assert.IsFalse(schedule.TryDispatch(20.625,out _));
        Assert.IsTrue(schedule.TryDispatch(23.625,out var afterPause));
        Assert.AreEqual(21,afterPause.Index);
        Assert.AreEqual(0,afterPause.SkippedBeats);
    }

    [UnityTest]
    public IEnumerator PositiveHpAndElapsedTimeContinueAcrossRepeatedTrackBoundaries()
    {
        StartSong(CreateSilentTrack("Continuous",1,.15f,.65f));
        player.ReadInput=()=>(0,false,false);
        enemy.ReceiveHit(90);
        int deaths=0;
        enemy.health.onDeath+=()=>deaths++;
        var observed=new List<int>();
        var gaps=new List<double>();
        double last=0;
        void Observe()
        {
            var beat=audioSync.CurrentBeat.Value;
            observed.Add(beat.Index);
            if(last!=0) gaps.Add(beat.PlannedDspTime-last);
            last=beat.PlannedDspTime;
        }
        AudioSync.OnBeat+=Observe;
        try
        {
            float deadline=Time.realtimeSinceStartup+5;
            while(audioSync.CurrentBeatIndex<2 && Time.realtimeSinceStartup<deadline) yield return null;
            Assert.GreaterOrEqual(audioSync.CurrentBeatIndex,2);
            Assert.IsTrue(audioSync.IsPlaying && player.CanAct && enemy.CanAct);
            Assert.IsFalse(match.victoryPanel.activeSelf);
            Assert.AreEqual(10,enemy.health.currentHealth);
            Assert.AreEqual(100,player.health.currentHealth);
            player.MoveHorizontally(-1,.1f);
            float x=player.MovementX;
            double frozenBefore=match.FightElapsedSeconds;
            match.PauseFight();
            double frozen=match.FightElapsedSeconds;
            int beatBefore=audioSync.CurrentBeatIndex;
            yield return new WaitForSecondsRealtime(.25f);
            Assert.AreEqual(frozen,match.FightElapsedSeconds,.01);
            Assert.AreEqual(beatBefore,audioSync.CurrentBeatIndex);
            match.ResumeFight();
            while(audioSync.CurrentBeatIndex<5 && Time.realtimeSinceStartup<deadline) yield return null;
            CollectionAssert.AreEqual(Enumerable.Range(0,6),observed.Take(6));
            Assert.AreEqual(x,player.MovementX,.01);
            Assert.AreEqual(10,enemy.health.currentHealth);
            Assert.AreEqual(0,deaths);
            Assert.Greater(match.FightElapsedSeconds,frozenBefore+1);
            // Pause shifts deadlines, but uninterrupted loop boundaries retain the calibrated beat gap.
            Assert.AreEqual(.5,gaps[1],.0001);
            Assert.AreEqual(.5,gaps[3],.0001);
            enemy.ReceiveHit(10);
            Assert.IsTrue(match.victoryPanel.activeSelf);
            Assert.IsFalse(audioSync.IsPlaying);
            Assert.AreEqual("Player Wins!",match.victoryText.text);
            double finished=match.FightElapsedSeconds;
            yield return new WaitForSecondsRealtime(.15f);
            Assert.AreEqual(finished,match.FightElapsedSeconds,.001);
            match.ResetFight();
            Assert.Less(match.FightElapsedSeconds,.05);
            Assert.AreEqual(-1,audioSync.CurrentBeatIndex);
            Assert.AreEqual(100,enemy.health.currentHealth);
        }
        finally { AudioSync.OnBeat-=Observe; }
    }

    [UnityTest]
    public IEnumerator StandaloneTrackSwitchRetainsNaturalSongEndEventWithoutCombatResult()
    {
        var first=CreateSilentTrack("First",8,3f);
        StartSong(first);
        enemy.ReceiveHit(enemy.health.maxHealth);
        match.OnClickPlayAgain();
        match.OnClickChangeSong();
        Assert.IsTrue(match.songMenuPanel.activeSelf);
        var second=CreateSilentTrack("Second",1,.10f,.2f);
        GameManager.selectedSong=second;
        int ends=0;
        var observed=new List<int>();
        void End()=>ends++;
        void Beat()=>observed.Add(audioSync.CurrentBeatIndex);
        AudioSync.OnSongEnded+=End;
        AudioSync.OnBeat+=Beat;
        try
        {
            Assert.IsTrue(audioSync.StartSongPlayback());
            Assert.AreSame(second.audioClip,audioSync.GetComponent<AudioSource>().clip);
            Assert.IsFalse(audioSync.GetComponent<AudioSource>().loop);
            float deadline=Time.realtimeSinceStartup+5;
            while(audioSync.IsPlaying && Time.realtimeSinceStartup<deadline) yield return null;
            Assert.IsFalse(audioSync.IsPlaying);
            CollectionAssert.AreEqual(new[]{0,1},observed);
            Assert.AreEqual(1,ends);
            Assert.IsFalse(match.victoryPanel.activeSelf);
        }
        finally { AudioSync.OnSongEnded-=End; AudioSync.OnBeat-=Beat; }
    }

    [UnityTest]
    public IEnumerator ReciprocalRealContactsTradeAndDrawInEitherCreationOrder()
    {
        StartSong(CreateSilentTrack("Reciprocal",8,4f));
        for(int order=0;order<2;order++)
        {
            match.ResetFight();
            player.health.TAKE(90);
            enemy.health.TAKE(90);
            Fighter first=order==0 ? player : enemy;
            Fighter second=order==0 ? enemy : player;
            SpawnTrade(first);
            SpawnTrade(second);
            Physics2D.SyncTransforms();
            yield return new WaitForFixedUpdate();
            yield return new WaitForFixedUpdate();
            Assert.AreEqual(0,player.health.currentHealth);
            Assert.AreEqual(0,enemy.health.currentHealth);
            Assert.AreEqual("Double K.O. - Draw!",match.victoryText.text);
            Assert.IsFalse(player.CanAct || enemy.CanAct);
        }
    }

    [UnityTest]
    public IEnumerator SeparatePhysicsStepsDoNotTradeAfterKnockout()
    {
        StartSong(CreateSilentTrack("Separate",8,4f));
        player.health.TAKE(90);
        enemy.health.TAKE(90);
        SpawnTrade(player);
        Physics2D.SyncTransforms();
        yield return new WaitForFixedUpdate();
        yield return new WaitForFixedUpdate();
        Assert.AreEqual("Player Wins!",match.victoryText.text);
        SpawnTrade(enemy);
        Physics2D.SyncTransforms();
        yield return new WaitForFixedUpdate();
        yield return new WaitForFixedUpdate();
        Assert.AreEqual(10,player.health.currentHealth);
        Assert.AreEqual(0,enemy.health.currentHealth);
    }

    void SpawnTrade(Fighter owner)
    {
        new GameObject("Confirmed contact").AddComponent<AttackHitbox>()
            .Initialize(owner,10,.15f,new Vector2(5,2),Vector2.zero);
    }

    [Test]
    public void ImpactCentersStaySeparatedAtEdgesAndCrossovers()
    {
        foreach(var pair in new[]{new Vector2(0,0),new Vector2(960,960),new Vector2(500,460),
            new Vector2(460,500),new Vector2(80,800),new Vector2(800,80)})
        {
            var separated=MatchMenuView.SeparateImpactCenters(pair.x,pair.y);
            Assert.That(separated.x,Is.InRange(72,888));
            Assert.That(separated.y,Is.InRange(72,888));
            Assert.GreaterOrEqual(Mathf.Abs(separated.x-separated.y),144);
            if(pair.x!=pair.y) Assert.AreEqual(Mathf.Sign(pair.x-pair.y),Mathf.Sign(separated.x-separated.y));
        }
    }

    [UnityTest]
    public IEnumerator AlreadySimultaneousZeroHealthReportsDraw()
    {
        StartSong(CreateSilentTrack("Double KO",3,1));
        player.health.currentHealth=0;
        enemy.health.currentHealth=0;
        match.ReportKO(player);
        Assert.AreEqual("Double K.O. - Draw!",match.victoryText.text);
        Assert.IsTrue(match.victoryPanel.activeSelf);
        Assert.IsFalse(audioSync.IsPlaying || player.CanAct || enemy.CanAct);
        yield return null;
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
    private static readonly string[] SupportedTracks = { "slate-circuit", "copper-current", "static-relay",
        "lantern-drift", "prism-drive", "voltage-rush" };

    [UnityTest]
    public IEnumerator SupportedTrackCompletesAt60Fps([ValueSource(nameof(SupportedTracks))] string track)
    {
        bool full = System.Array.IndexOf(SupportedTracks,track)>=3;
        string path = (full ? "Assets/Resources/MatchMusic/" : "Assets/Songs/PracticeMaps/") + track;
        var clip = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>(path + ".ogg");
        var map = UnityEditor.AssetDatabase.LoadAssetAtPath<TextAsset>(path + (full ? "-map.json" : ".json"));
        Assert.That(map, Is.Not.Null);
        // A staged source kit can explicitly omit LFS placeholders. Exercise
        // those maps on a silent clock without claiming recording coverage.
        string omitted = System.IO.Path.Combine(Application.dataPath, "..", "omitted-practice.txt");
        if (!full && !clip && System.IO.File.Exists(omitted) &&
            System.IO.File.ReadAllLines(omitted).Contains(track + ".ogg"))
        {
            var metadata = JsonUtility.FromJson<SongData>(map.text);
            Assert.AreEqual(36f, metadata.duration_seconds);
            clip = AudioClip.Create(track + " timing fixture", 36 * 44100, 1, 44100, false);
            trackAssets.Add(clip);
            track += " (silent map fixture)";
        }
        Assert.That(clip, Is.Not.Null);
        if(full)
        {
            Assert.That(clip.length,Is.InRange(120f,180f));
            var beats=JsonUtility.FromJson<SongData>(map.text).beats;
            Assert.Less(clip.length-beats.Last(),2f,"Missing final passage");
        }

        int frameLimit = Application.targetFrameRate;
        int vSync = QualitySettings.vSyncCount;
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 60;

        try
        {
            // Let the frame-rate cap take effect before timing the first song.
            yield return null;
            for (int attempt = 0; attempt < 2; attempt++)
            {
                var delays = new List<double>();
                var ids = new HashSet<int>();
                var skippedByHitch = new HashSet<int>();
                int reportedSkips = 0;
                var beatTimes = JsonUtility.FromJson<SongData>(map.text).beats;
                double previousDsp = AudioSettings.dspTime;
                double largestGap = 0;

                void ObserveBeat()
                {
                    var beat = audioSync.CurrentBeat.Value;
                    ids.Add(beat.Index);
                    delays.Add((beat.DispatchedDspTime - beat.PlannedDspTime) * 1000);
                    reportedSkips += beat.SkippedBeats;
                    if (beat.SkippedBeats == 0) return;

                    int first = beat.Index - beat.SkippedBeats;
                    double missedDeadline = beat.PlannedDspTime - ((double)beatTimes[beat.Index] - beatTimes[first]);
                    // A retry is justified only when sampling confirms a frame crossed
                    // both a missed deadline and the deadline that replaced it.
                    if (previousDsp >= missedDeadline) return;
                    for (int index = first; index < beat.Index; index++)
                        skippedByHitch.Add(index);
                }

                AudioSync.OnBeat += ObserveBeat;
                try
                {
                    GameManager.selectedSong=new SongChoice { songName = track, audioClip = clip, beatMapJson = map };
                    Assert.IsTrue(audioSync.StartSongPlayback());
                    float deadline = Time.realtimeSinceStartup + clip.length + 5f;
                    while (audioSync.IsPlaying && Time.realtimeSinceStartup < deadline)
                    {
                        yield return null;
                        double now = AudioSettings.dspTime;
                        largestGap = System.Math.Max(largestGap, now - previousDsp);
                        previousDsp = now;
                    }
                }
                finally
                {
                    AudioSync.OnBeat -= ObserveBeat;
                }

                Assert.That(audioSync.IsPlaying, Is.False);
                Assert.That(match.victoryPanel.activeSelf, Is.False);
                Assert.That(delays.Count, Is.EqualTo(ids.Count), "Duplicate beat IDs.");
                var missing = Enumerable.Range(0, beatTimes.Count).Where(id => !ids.Contains(id)).ToArray();
                string details = $"{track} trial {attempt + 1}: missing [{string.Join(", ", missing)}], " +
                    $"reported skips {reportedSkips}, confirmed hitch skips [{string.Join(", ", skippedByHitch.OrderBy(id => id))}], " +
                    $"largest DSP frame gap {largestGap * 1000:F2} ms.";
                if (attempt == 0 && missing.Length > 0 && reportedSkips == missing.Length && skippedByHitch.SetEquals(missing))
                {
                    Debug.LogWarning(details + " Repeating the real-time trial after a confirmed hitch.");
                    yield return null;
                    continue;
                }

                Assert.That(ids.Count, Is.EqualTo(beatTimes.Count), "Missing beat IDs. " + details);
                Assert.That(reportedSkips, Is.Zero, details);
                delays.Sort();
                var p95 = delays[Mathf.CeilToInt(0.95f * delays.Count) - 1];
                Debug.Log($"{track}: {delays.Count} beats, p95 {p95:F2} ms, max {delays[delays.Count - 1]:F2} ms. {details}");
                Assert.That(p95, Is.LessThanOrEqualTo(33));
                break;
            }
        }
        finally
        {
            Application.targetFrameRate = frameLimit;
            QualitySettings.vSyncCount = vSync;
        }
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
