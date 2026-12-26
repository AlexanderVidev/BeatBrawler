using UnityEngine;
using System.Collections;

/// Attach to the LAYER PARENT that contains SegA + SegB (or + SegC).
/// Children keep SpriteRenderer + FitToCamera2D (no ParallaxLayer).
public class InfiniteParallaxLayer : MonoBehaviour
{
    [Header("References")]
    public Transform follow;     // usually Main Camera (to know screen center)
    public Transform player;     // player movement drives parallax

    [Header("Motion")]
    [Tooltip("Base drift in world-units/sec. Positive = move left.")]
    public float baseAutoSpeed = 0f;        // clouds: small value like 0.02
    [Tooltip("How much this layer reacts to player horizontal movement.")]
    [Range(0f, 1f)] public float playerFollowFactor = 0.5f;

    [Header("Control")]
    public bool active = false;             // GameManager toggles this

    Transform[] segs;
    float segWidth;
    float prevPlayerX;
    bool playerInit;

    Camera cam;

    IEnumerator Start()
    {
        cam = Camera.main;
        if (follow == null && cam) follow = cam.transform;

        int c = transform.childCount;
        if (c < 2)
        {
            Debug.LogError($"[InfiniteParallaxLayer] '{name}' needs at least TWO child segments.", this);
            yield break;
        }

        segs = new Transform[c];
        for (int i = 0; i < c; i++) segs[i] = transform.GetChild(i);

        // Let FitToCamera2D scale children this frame
        yield return null;

        var sr = segs[0].GetComponent<SpriteRenderer>();
        if (!sr || !sr.sprite)
        {
            Debug.LogError($"[InfiniteParallaxLayer] '{name}' child 0 missing SpriteRenderer or sprite.", this);
            yield break;
        }

        segWidth = sr.sprite.bounds.size.x * segs[0].lossyScale.x;

        // Line up segments side-by-side: A, B, (C)
        float baseX = segs[0].position.x;
        for (int i = 1; i < segs.Length; i++)
        {
            var p = segs[i].position;
            segs[i].position = new Vector3(baseX + segWidth * i, p.y, p.z);
        }

        if (player) { prevPlayerX = player.position.x; playerInit = true; }
    }

    void Update()
    {
        if (segs == null || segs.Length == 0) return;

        // pause but keep baseline fresh
        if (!active)
        {
            if (player) { prevPlayerX = player.position.x; playerInit = true; }
            return;
        }

        float dx = 0f;

        // 1) auto drift (clouds)
        dx += -baseAutoSpeed * Time.deltaTime;

        // 2) react to player movement
        if (player)
        {
            if (!playerInit) { prevPlayerX = player.position.x; playerInit = true; }
            float playerDeltaX = player.position.x - prevPlayerX;
            prevPlayerX = player.position.x;

            // player +X => background -X
            dx += -playerDeltaX * playerFollowFactor;
        }

        if (dx != 0f)
        {
            for (int i = 0; i < segs.Length; i++)
                segs[i].position += new Vector3(dx, 0f, 0f);
        }

        // ---- Bidirectional recycle ----
        float camX     = follow ? follow.position.x : 0f;
        float halfW    = cam ? cam.orthographicSize * cam.aspect : segWidth * 0.5f;
        float leftEdge = camX - halfW;
        float rightEdge= camX + halfW;

        float leftmost  = float.PositiveInfinity;
        float rightmost = float.NegativeInfinity;
        for (int i = 0; i < segs.Length; i++)
        {
            float x = segs[i].position.x;
            if (x < leftmost)  leftmost  = x;
            if (x > rightmost) rightmost = x;
        }

        float recycleLeftX  = leftEdge  - segWidth * 0.5f;  // if center is left of this -> move to right end
        float recycleRightX = rightEdge + segWidth * 0.5f;  // if center is right of this -> move to left end

        for (int i = 0; i < segs.Length; i++)
        {
            float x = segs[i].position.x;

            // Too far left? move to the far right end
            if (x < recycleLeftX)
            {
                segs[i].position = new Vector3(rightmost + segWidth, segs[i].position.y, segs[i].position.z);
                rightmost = segs[i].position.x;
            }
            // Too far right? move to the far left end
            else if (x > recycleRightX)
            {
                segs[i].position = new Vector3(leftmost - segWidth, segs[i].position.y, segs[i].position.z);
                leftmost = segs[i].position.x;
            }
        }
    }

    public void SetActive(bool on)
    {
        active = on;
        if (player) { prevPlayerX = player.position.x; playerInit = true; }
    }
}
