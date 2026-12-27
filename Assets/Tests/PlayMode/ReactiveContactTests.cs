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
        enemy.playerModel = player.playerModel;
        enemy.opponent = player.transform;
        player.opponent = enemy.transform;
        yield return null;

        float initialPlayerX = player.transform.position.x;
        float initialEnemyX = enemy.MovementX;
        for (int beat = 0; beat < 12; beat++)
        {
            enemy.OnAIDecision(beat, BehaviorController.EnemyAction.Block,
                BehaviorController.MoveIntent.Approach, 3f, 2.2f, true);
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

        enemy.OnAIDecision(12, BehaviorController.EnemyAction.Block,
            BehaviorController.MoveIntent.Approach, 3f, 2.2f, true);
        enemy.SetCanAct(false);
        float stoppedAt = enemy.MovementX;
        for (int step = 0; step < 8; step++) yield return new WaitForFixedUpdate();
        Assert.That(enemy.MovementX, Is.EqualTo(stoppedAt).Within(0.001f));
    }

    private T CreateFighter<T>(string name, float x) where T : Fighter
    {
        var obj = new GameObject(name);
        obj.transform.SetParent(arena.transform);
        obj.transform.position = Vector3.right * x;
        var body = obj.AddComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Kinematic;
        obj.AddComponent<BoxCollider2D>().size = new Vector2(0.6f, 1f);
        return obj.AddComponent<T>();
    }
}
