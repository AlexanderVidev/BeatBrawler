using UnityEngine;
using TMPro;
using System.Collections;

public class DamagePopupManager : MonoBehaviour
{
    public static DamagePopupManager instance;

    [Header("Assign Prefab & Canvas")]
    public GameObject damagePopupPrefab;
    public Canvas worldCanvas;           // assign DamageCanvas

    [Header("Settings")]
    public float floatDuration = 1f;
    public Vector3 floatOffset = new Vector3(0, 0.3f, 0);
    public Vector2 horizontalSpread = new Vector2(-0.5f, 0.5f);
    public float scaleUpTime = 0.2f;
    public float criticalScale = 1.5f;  // for big hits
    public int criticalThreshold = 20;  // damage amount that triggers "critical" effect

    void Awake()
    {
        if (instance != null) Destroy(instance.gameObject);
        instance = this;
    }

    public void ShowDamage(Transform target, int amount)
    {
        if (damagePopupPrefab == null || worldCanvas == null || amount <= 0) return;

        // Random horizontal offset
        float randomX = Random.Range(horizontalSpread.x, horizontalSpread.y);
        Vector3 spawnPos = target.position + floatOffset + new Vector3(randomX, 0, 0);

        // Instantiate popup
        GameObject popup = Instantiate(damagePopupPrefab, worldCanvas.transform);
        popup.transform.position = spawnPos;

        TMP_Text text = popup.GetComponent<TMP_Text>();
        if (text == null)
        {
            Destroy(popup);
            return;
        }
        text.text = $"-{amount}";

        // If critical hit, make it bigger and red
        if (amount >= criticalThreshold)
        {
            text.color = Color.red;
            popup.transform.localScale *= criticalScale;
        }

        // Start floating and fading coroutine
        StartCoroutine(FollowFloatFade(popup, target));
    }

    private IEnumerator FollowFloatFade(GameObject popup, Transform target)
    {
        TMP_Text text = popup.GetComponent<TMP_Text>();
        Vector3 startPos = popup.transform.position;
        Vector3 endPos = startPos + Vector3.up * 1f; // final position after floating

        float elapsed = 0f;
        Vector3 originalScale = popup.transform.localScale;

        while (elapsed < floatDuration)
        {
            // Move upward
            popup.transform.position = Vector3.Lerp(startPos, endPos, elapsed / floatDuration);

            // Fade out
            text.color = new Color(text.color.r, text.color.g, text.color.b, 1 - (elapsed / floatDuration));

            // Slight pop animation at start
            if (elapsed < scaleUpTime)
            {
                float t = elapsed / scaleUpTime;
                popup.transform.localScale = Vector3.Lerp(Vector3.zero, originalScale, t);
            }

            elapsed += Time.deltaTime;
            yield return null;
        }

        Destroy(popup);
    }
}
