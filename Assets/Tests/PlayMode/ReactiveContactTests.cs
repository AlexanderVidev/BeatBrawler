using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class ReactiveContactTests
{
    private GameObject arena;
    private static readonly float[] Sides = { -1f, 1f };

    [UnityTearDown]
    public IEnumerator TearDown()
    {
        Object.Destroy(arena);
        yield return null;
    }

    [UnityTest]
    public IEnumerator RepeatedApproachLeavesPlayerInPlaceAndStopsAtContact(
        [ValueSource(nameof(Sides))] float side)
    {
        arena = new GameObject("Reactive contact fixture");
        var camera = new GameObject("Arena camera").AddComponent<Camera>();
        camera.transform.SetParent(arena.transform);
        camera.tag = "MainCamera";
        camera.orthographic = true;
        camera.orthographicSize = 3.5f;
        camera.aspect = 1f;

        var player = CreateFighter<PlayerController>("Player", side * 2.65f);
        player.clampToCamera = false;
        player.minX = -3f;
        player.maxX = 3f;
        player.playerModel = player.gameObject.AddComponent<PlayerModel>();
        var enemy = CreateFighter<ReactiveEnemyController>("Enemy", side * 0.25f);
        enemy.opponent = player.transform;
        player.opponent = enemy.transform;
        yield return null;

        float initialPlayerX = player.transform.position.x;
        float initialEnemyX = enemy.MovementX;
        var approach = new OpponentDecision(CombatAction.Idle, OpponentState.Aggressive,
            MoveIntent.Approach, 0, default, "contact fixture");
        for (int beat = 0; beat < 12; beat++)
        {
            enemy.OnAIDecision(beat, approach, 1);
            for (int step = 0; step < 8; step++)
            {
                yield return new WaitForFixedUpdate();
                Assert.That(player.transform.position.x, Is.EqualTo(initialPlayerX).Within(0.001f));
                Assert.That(side * (player.transform.position.x - enemy.MovementX), Is.GreaterThanOrEqualTo(0.619f));
                Assert.That(Mathf.Abs(enemy.MovementX), Is.LessThanOrEqualTo(3.05f));
            }
        }

        Assert.That(side * (enemy.MovementX - initialEnemyX), Is.GreaterThan(1f));
        player.MoveHorizontally(side, 0.3f);
        Assert.That(player.transform.position.x, Is.EqualTo(side * 3f).Within(0.001f));

        enemy.OnAIDecision(12, approach, 1);
        yield return new WaitForFixedUpdate();
        yield return new WaitForFixedUpdate();
        enemy.SetCanAct(false);
        float stoppedAt = enemy.MovementX;
        for (int step = 0; step < 8; step++) yield return new WaitForFixedUpdate();
        Assert.That(enemy.MovementX, Is.EqualTo(stoppedAt).Within(0.001f));
    }

    [UnityTest]
    public IEnumerator CameraContractionDoesNotMoveAStationaryFighter(
        [ValueSource(nameof(Sides))] float side)
    {
        arena = new GameObject("Camera edge fixture");
        var camera = new GameObject("Arena camera").AddComponent<Camera>();
        camera.transform.SetParent(arena.transform);
        camera.tag = "MainCamera";
        camera.orthographic = true;
        camera.orthographicSize = 5f;
        camera.aspect = 16f / 9f;

        const float padding = 0.5f;
        float start = side * (camera.orthographicSize * camera.aspect - padding - 0.15f);
        var player = CreateFighter<PlayerController>("Player", start);
        player.clampPadding = padding;
        var body = player.GetComponent<Rigidbody2D>();
        int neutralSamples = 0;
        player.ReadInput = () =>
        {
            neutralSamples++;
            return (0f, false, false);
        };
        yield return null;

        camera.aspect -= 0.05f; // the edge retreats past the fighter by 0.10 world units
        float current = player.transform.position.x;
        int samplesBeforeContraction = neutralSamples;
        yield return null;
        Assert.That(neutralSamples, Is.GreaterThan(samplesBeforeContraction),
            "PlayerController.Update did not consume the neutral input source.");
        float stepTime = 1f / 60f;
        Physics2D.SyncTransforms();
        Assert.That(player.transform.position.x, Is.EqualTo(current).Within(0.001f));
        Assert.That(body.position.x, Is.EqualTo(current).Within(0.001f));

        player.MoveHorizontally(side, stepTime);
        Assert.That(player.transform.position.x, Is.EqualTo(current).Within(0.001f));

        player.MoveHorizontally(-side, stepTime);
        Assert.That(player.transform.position.x,
            Is.EqualTo(current - side * player.moveSpeed * stepTime).Within(0.001f));
        player.MoveHorizontally(-side, stepTime);
        float edge = camera.orthographicSize * camera.aspect - padding;
        Assert.That(side * player.transform.position.x, Is.LessThan(edge));

        player.MoveHorizontally(side, 1f);
        Assert.That(side * player.transform.position.x, Is.EqualTo(edge).Within(0.001f));
    }

    [UnityTest]
    public IEnumerator DecisionUsesOnlyCompletedOlderActionsAndClearsOnTrackChange()
    {
        arena = new GameObject("Causal decision fixture");
        var player = CreateFighter<PlayerController>("Player", -1f);
        var model = player.gameObject.AddComponent<PlayerModel>();
        player.playerModel = model;
        var enemy = CreateFighter<ReactiveEnemyController>("Enemy", 1f);
        enemy.opponent = player.transform;
        var brain = enemy.GetComponent<BehaviorController>();
        OpponentDecision observed = default;
        brain.OnDecision += (_, decision, _) => observed = decision;
        yield return null;

        var first = new SongData { beats = new System.Collections.Generic.List<float> { 0f, 0.5f, 1f } };
        player.BufferCombatInput(true, false, 0);
        brain.ProcessBeat(first, 0);
        Assert.That(observed.Prediction.Attack, Is.EqualTo(1d / 3d).Within(0.0001));
        Assert.That(model.LastObservation, Is.Null);

        model.ObserveBeat(0, CombatAction.Attack);
        brain.ProcessBeat(first, 1);
        double priorAttack = observed.Prediction.Attack;
        Assert.That(priorAttack, Is.GreaterThan(1d / 3d));

        model.ObserveBeat(2, CombatAction.Guard);
        brain.ProcessBeat(first, 2);
        Assert.That(observed.Prediction.Attack, Is.EqualTo(priorAttack).Within(0.0001));
        brain.ProcessBeat(new SongData(), 0);
        Assert.That(observed.Prediction.Attack, Is.EqualTo(1d / 3d).Within(0.0001));
    }

    [UnityTest]
    public IEnumerator EnemyChargeUsesSharedRecoveryAndCannotRepeatRelease()
    {
        arena=new GameObject("Heavy rival");
        var enemy=CreateFighter<ReactiveEnemyController>("Enemy",0);
        enemy.attackOrigin=enemy.transform;
        yield return null;
        var attack=new OpponentDecision(CombatAction.Attack,OpponentState.Aggressive,MoveIntent.Hold,1,default,"heavy");
        enemy.PrepareCharge(0,2);
        enemy.OnAIDecision(0,attack,0);
        Assert.IsTrue(enemy.Charging);
        Assert.IsFalse(enemy.SwingActive || enemy.TryJump());
        enemy.OnAIDecision(1,attack,0);
        Assert.IsTrue(enemy.Charging);
        enemy.OnAIDecision(2,attack,0);
        enemy.OnAIDecision(2,attack,0);
        Assert.IsFalse(enemy.Charging);
        Assert.AreEqual(1,enemy.GetComponentsInChildren<AttackHitbox>().Length);
        yield return new WaitForSeconds(.17f);
        Assert.IsFalse(enemy.CanPlanStrike(3));
        Assert.IsFalse(enemy.CanPlanStrike(4));
        Assert.IsTrue(enemy.CanPlanStrike(5));
    }

    [UnityTest]
    public IEnumerator EnemyWarnsSwingsAndLeavesOneBeatOpen()
    {
        arena = new GameObject("Telegraph fixture");
        var enemy = CreateFighter<ReactiveEnemyController>("Enemy", 0);
        enemy.attackOrigin = enemy.transform;
        yield return null;
        var attack = new OpponentDecision(CombatAction.Attack, OpponentState.Aggressive,
            MoveIntent.Hold, 1, default, "windup");
        var guard = new OpponentDecision(CombatAction.Guard, OpponentState.Neutral,
            MoveIntent.Hold, 0, default, "guard");
        enemy.PrepareStrike(0);
        Assert.IsTrue(enemy.WindingUp);
        Assert.IsNull(enemy.GetComponentInChildren<AttackHitbox>());
        enemy.OnAIDecision(0, attack, 0);
        enemy.OnAIDecision(0, attack, 0);
        Assert.AreEqual(1, enemy.GetComponentsInChildren<AttackHitbox>().Length);
        Assert.IsTrue(enemy.CounterWindow);
        yield return new WaitForSeconds(.21f);
        enemy.PrepareStrike(1);
        Assert.IsFalse(enemy.WindingUp);
        enemy.OnAIDecision(1, guard, 0);
        Assert.IsTrue(enemy.GuardActive);
        yield return new WaitForSeconds(.22f);
        enemy.PrepareStrike(2);
        Assert.IsTrue(enemy.WindingUp);
        enemy.OnAIDecision(3, attack, 0);
        Assert.IsNull(enemy.GetComponentInChildren<AttackHitbox>());
        Assert.IsFalse(enemy.WindingUp);
        enemy.ResetFighter();
        Assert.IsFalse(enemy.WindingUp || enemy.CounterWindow);
    }

    private static readonly int[] Difficulties = {0, 1, 2};

    [UnityTest]
    public IEnumerator DifficultyReservesActualRecoveryBeats(
        [ValueSource(nameof(Difficulties))] int difficultyIndex)
    {
        var difficulty = (OpponentDifficulty)difficultyIndex;
        arena = new GameObject("Difficulty fixture");
        var enemy = CreateFighter<ReactiveEnemyController>("Enemy",0);
        enemy.attackOrigin = enemy.transform;
        enemy.GetComponent<BehaviorController>().SetDifficulty(difficulty);
        yield return null;
        var attack = new OpponentDecision(CombatAction.Attack,OpponentState.Aggressive,
            MoveIntent.Hold,1,default,"windup");
        enemy.PrepareStrike(0);
        enemy.OnAIDecision(0,attack,0);
        Assert.AreEqual(1,enemy.GetComponentsInChildren<AttackHitbox>().Length);
        yield return new WaitForSeconds(.18f);
        int lastOpen = difficulty==OpponentDifficulty.Easy?2:1;
        for(int beat=1;beat<=lastOpen;beat++)
        {
            enemy.PrepareStrike(beat);
            Assert.IsFalse(enemy.WindingUp);
            enemy.OnAIDecision(beat,attack,0);
            Assert.IsNull(enemy.GetComponentInChildren<AttackHitbox>());
        }
        enemy.PrepareStrike(lastOpen+1);
        Assert.IsTrue(enemy.WindingUp);
        enemy.ResetFighter();
        Assert.IsFalse(enemy.WindingUp || enemy.CounterWindow);
    }

    [UnityTest]
    public IEnumerator PlayerCannotChainStrikesButCanGuardDuringRecovery()
    {
        arena = new GameObject("Player recovery fixture");
        var player=CreateFighter<PlayerController>("Player",0);
        player.attackOrigin=player.transform;
        yield return null;
        player.BufferCombatInput(true,false,0);
        player.CommitBeat(0);
        Assert.IsTrue(player.SwingActive);
        yield return new WaitForSeconds(.18f);
        player.BufferCombatInput(true,false,1);
        Assert.AreEqual(CombatAction.Idle,player.QueuedAction);
        player.BufferCombatInput(false,true,1);
        player.BufferCombatInput(true,false,1);
        player.CommitBeat(1);
        Assert.IsTrue(player.GuardActive);
        Assert.IsFalse(player.SwingActive);
        player.BufferCombatInput(true,false,2);
        Assert.AreEqual(CombatAction.Attack, player.QueuedAction,
            "Legal future strike may be queued before previous guard expires");
        yield return new WaitForSeconds(.28f);
        player.CommitBeat(2);
        Assert.IsTrue(player.SwingActive);
        player.ResetFighter();
        Assert.IsTrue(player.CanStrikeOnBeat(0));
    }

    [UnityTest]
    public IEnumerator RivalJumpUsesCompletedPredictionAndDoesNotAlsoGuard()
    {
        arena = new GameObject("Rival jump fixture");
        var enemy = CreateFighter<ReactiveEnemyController>("Enemy",0);
        var player = CreateFighter<PlayerController>("Player",3);
        enemy.attackOrigin = enemy.transform;
        enemy.opponent = player.transform;
        yield return null;
        var approach = new OpponentDecision(CombatAction.Guard,OpponentState.Defensive,
            MoveIntent.Approach,0,new ActionPrediction(.8,.1),"observed aggression");
        enemy.OnAIDecision(1,approach,.5);
        Assert.IsTrue(enemy.Airborne);
        Assert.IsFalse(enemy.GuardActive || enemy.CanCommitAction);
        yield return new WaitForSeconds(.12f);
        Assert.Greater(enemy.transform.position.y,0);
        yield return new WaitForSeconds(.7f);
        Assert.AreEqual(0,enemy.transform.position.y,.001f);
        Assert.IsFalse(enemy.Airborne);
        enemy.OnAIDecision(3,approach,.5);
        Assert.IsTrue(enemy.GuardActive);
        Assert.IsFalse(enemy.Airborne);
    }

    [Test]
    public void PolicyAttackRatesIncreaseWithDifficulty()
    {
        int Count(OpponentDifficulty level)
        {
            var policy = new OpponentPolicy(OpponentMode.Adaptive,level,42);
            int count = 0, reservedUntil = -1;
            for(int beat=0;beat<2000;beat++)
            {
                var decision = policy.Decide(beat,.5,0,true,beat>reservedUntil);
                if(decision.Action == CombatAction.Attack)
                {
                    count++;
                    reservedUntil=beat+(level==OpponentDifficulty.Easy ? 2 : 1);
                }
            }
            return count;
        }
        int easy=Count(OpponentDifficulty.Easy);
        int standard=Count(OpponentDifficulty.Standard);
        int hard=Count(OpponentDifficulty.Hard);
        Debug.Log($"Difficulty 2000 beats: easy={easy}, standard={standard}, hard={hard}");
        Assert.That(easy,Is.LessThan(standard));
        Assert.That(standard,Is.LessThan(hard));
    }

    private T CreateFighter<T>(string name, float x) where T : Fighter
    {
        var obj = new GameObject(name);
        obj.transform.SetParent(arena.transform);
        obj.transform.position = Vector3.right * x;
        var body = obj.AddComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Kinematic;
        obj.AddComponent<BoxCollider2D>().size = new Vector2(0.6f, 1f);
        var fighter = obj.AddComponent<T>();
        if (fighter is PlayerController player)
            player.ReadInput = () => (0f, false, false);
        return fighter;
    }
}
