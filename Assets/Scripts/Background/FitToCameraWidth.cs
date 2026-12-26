using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(SpriteRenderer))]
public class FitToCamera2D : MonoBehaviour
{
    public Camera cam;

    public enum FitMode { FitWidth, FitHeight, Cover, Contain }
    public FitMode mode = FitMode.FitWidth;

    public bool snapBottom = false;   // put the sprite on the bottom edge (good for ground)
    public float padding = 0f;        // extra world-units added to width (optional)

    SpriteRenderer sr;
    float lastAspect = -1f, lastSize = -1f;

    void OnEnable()  { sr = GetComponent<SpriteRenderer>(); UpdateFit(); }
    void OnValidate(){ sr = GetComponent<SpriteRenderer>(); UpdateFit(); }

    void LateUpdate()
    {
        if (!cam) cam = Camera.main;
        if (!cam || !sr || !sr.sprite) return;

        // Refit only when camera size/aspect changes (window resize or zoom)
        if (Mathf.Abs(cam.aspect - lastAspect) > 0.0001f ||
            Mathf.Abs(cam.orthographicSize - lastSize) > 0.0001f)
        {
            UpdateFit();
        }
    }

    void UpdateFit()
    {
        if (!cam) cam = Camera.main;
        if (!cam || !sr || !sr.sprite) return;

        lastAspect = cam.aspect;
        lastSize   = cam.orthographicSize;

        // Sprite local size in world units (independent of current transform scale)
        Vector2 spriteWH = sr.sprite.bounds.size;

        float worldH = cam.orthographicSize * 2f;
        float worldW = worldH * cam.aspect + padding;

        float s;
        switch (mode)
        {
            case FitMode.FitWidth:
                s = worldW / spriteWH.x; break;
            case FitMode.FitHeight:
                s = worldH / spriteWH.y; break;
            case FitMode.Cover:   // fill both dims, allow cropping
                s = Mathf.Max(worldW / spriteWH.x, worldH / spriteWH.y); break;
            default:              // Contain: show all, allow letterboxing
                s = Mathf.Min(worldW / spriteWH.x, worldH / spriteWH.y); break;
        }

        transform.localScale = new Vector3(s, s, 1f);

        // vertical placement
        if (snapBottom)
        {
            float halfH = cam.orthographicSize;
            float extY  = (spriteWH.y * s) * 0.5f;
            transform.position = new Vector3(0f, -halfH + extY, transform.position.z);
        }
        else
        {
            transform.position = new Vector3(0f, 0f, transform.position.z);
        }
    }
}
