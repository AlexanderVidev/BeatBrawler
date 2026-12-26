using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SongMenuUI : MonoBehaviour
{
    [Header("UI References")]
    public GameObject buttonPrefab;
    public Transform contentParent;

    void OnEnable()
    {
        if (GameManager.Instance == null || buttonPrefab == null || contentParent == null)
        {
            Debug.LogError("GameManager or UI references not set in SongMenuUI!");
            return;
        }

        PopulateMenu();
    }

    void PopulateMenu()
    {

        foreach (Transform child in contentParent)
        {
            Destroy(child.gameObject);
        }

        foreach (var song in GameManager.Instance.songLibrary)
        {
            GameObject newButton = Instantiate(buttonPrefab, contentParent);

            TextMeshProUGUI buttonText = newButton.GetComponentInChildren<TextMeshProUGUI>();
            if (buttonText != null)
            {
                buttonText.text = song.songName;
            }

            Button buttonComponent = newButton.GetComponent<Button>();
            if (buttonComponent != null)
            {
                buttonComponent.onClick.AddListener(() => OnSongSelected(song));
            }
        }
    }

    void OnSongSelected(SongChoice selectedSong)
    {
        GameManager.selectedSong = selectedSong;

        GameManager.Instance.StartGameplay();
    }
}
