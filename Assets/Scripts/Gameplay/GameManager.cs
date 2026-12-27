using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Song Library")]
    public List<SongChoice> songLibrary;
    public static SongChoice selectedSong;

    [Header("Fighter References")]
    public Fighter player;
    public Fighter enemy;

    [Header("UI References")]
    public GameObject startMenuPanel;
    public GameObject victoryPanel;
    public Text victoryText;
    public GameObject songPromptPanel;
    public GameObject songMenuPanel;

    // Background control
    private InfiniteParallaxLayer[] parallaxLayers;

    private bool hasEnded;
    private float? timeScaleBeforePause;

    private void OnEnable() { AudioSync.OnSongEnded += ReportSongEnd; }
    private void OnDisable()
    {
        AudioSync.OnSongEnded -= ReportSongEnd;
        ResumeFight();
    }

    private void Update()
    {
        if (!Input.GetKeyDown(KeyCode.Escape)) return;
        if (timeScaleBeforePause.HasValue) ResumeFight();
        else PauseFight();
    }

    public void PauseFight()
    {
        if (AudioSync.Instance == null || !AudioSync.Instance.PauseSongPlayback()) return;
        if (player is PlayerController controller) controller.ClearBufferedInput();
        timeScaleBeforePause = Time.timeScale;
        Time.timeScale = 0f;
    }

    public void ResumeFight()
    {
        if (!timeScaleBeforePause.HasValue) return;
        if (AudioSync.Instance != null) AudioSync.Instance.ResumeSongPlayback();
        RestoreTimeScale();
    }

    private void RestoreTimeScale()
    {
        if (!timeScaleBeforePause.HasValue) return;
        Time.timeScale = timeScaleBeforePause.Value;
        timeScaleBeforePause = null;
    }

    private void Awake()
    {
        Instance = this;

        // Ensure the fighters can auto-face each other if your Fighter supports it
        if (player != null && enemy != null)
        {
            player.opponent = enemy.transform;
            enemy.opponent  = player.transform;
            player.autoFaceOpponent = true;
            enemy.autoFaceOpponent  = true;
        }

        if (victoryText == null && victoryPanel != null)
            victoryText = victoryPanel.GetComponentInChildren<Text>(true);

        // Cache all parallax layers in the scene (even if disabled in hierarchy)
        parallaxLayers = Object.FindObjectsByType<InfiniteParallaxLayer>(
            FindObjectsInactive.Include,       // include disabled objects (old 'true')
            FindObjectsSortMode.None           // unsorted is faster
        );
        WireParallaxTargets();
        SetParallaxActive(false); // background stays still until gameplay starts
    }

    private void Start()
    {
        EnterMainMenuState();
    }

    // ---------------- State ----------------

    void EnterMainMenuState()
    {
        if (startMenuPanel)   startMenuPanel.SetActive(true);
        if (songMenuPanel)    songMenuPanel.SetActive(false);
        if (songPromptPanel)  songPromptPanel.SetActive(false);
        if (victoryPanel)     victoryPanel.SetActive(false);

        if (player) player.SetCanAct(false);
        if (enemy)  enemy.SetCanAct(false);

        SetParallaxActive(false);
    }

    public void StartGameplay()
    {
        ResetFight();
    }

    public void ResetFight()
    {
        RestoreTimeScale();
        if (AudioSync.Instance == null || !AudioSync.Instance.StartSongPlayback())
        {
            EnterMainMenuState();
            return;
        }
        if (startMenuPanel)   startMenuPanel.SetActive(false);
        if (songMenuPanel)    songMenuPanel.SetActive(false);
        if (songPromptPanel)  songPromptPanel.SetActive(false);
        if (victoryPanel)     victoryPanel.SetActive(false);

        // Reset fighters
        if (player) player.ResetFighter();
        if (enemy)  enemy.ResetFighter();
        hasEnded = false;

        SetParallaxActive(true);   // start background motion now
    }

    public void ReportKO(Fighter loser)
    {
        if (loser == null || (loser != player && loser != enemy) ||
            loser.health == null || loser.health.currentHealth != 0) return;

        FinishRound(loser.team == Team.Player ? "Enemy Wins!" : "Player Wins!");
    }

    private void ReportSongEnd()
    {
        int playerHP = player.health.currentHealth;
        int enemyHP = enemy.health.currentHealth;
        FinishRound(playerHP == enemyHP ? "Draw!" :
            playerHP > enemyHP ? "Time Up\nPlayer Wins!" : "Time Up\nEnemy Wins!");
    }

    private void FinishRound(string result)
    {
        if (hasEnded) return;
        hasEnded = true;
        RestoreTimeScale();
        if (AudioSync.Instance != null) AudioSync.Instance.StopSongPlayback();

        if (player) player.SetCanAct(false);
        if (enemy)  enemy.SetCanAct(false);

        if (victoryText) victoryText.text = result;
        if (victoryPanel) victoryPanel.SetActive(true);

        SetParallaxActive(false); // pause background on victory
    }

    // --------------- UI Buttons ---------------

    public void OnClickStartGame()
    {
        if (startMenuPanel) startMenuPanel.SetActive(false);
        if (songMenuPanel)  songMenuPanel.SetActive(true);
    }

    public void OnClickPlayAgain()
    {
        if (victoryPanel)    victoryPanel.SetActive(false);
        if (songPromptPanel) songPromptPanel.SetActive(true);
    }

    public void OnClickKeepSong()   { ResetFight(); }

    public void OnClickChangeSong()
    {
        if (songPromptPanel) songPromptPanel.SetActive(false);
        if (songMenuPanel)   songMenuPanel.SetActive(true);
    }

    public void QuitToDesktop()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    // --------------- Parallax helpers ---------------

    void WireParallaxTargets()
    {
        if (parallaxLayers == null) return;
        var cam = Camera.main ? Camera.main.transform : null;

        foreach (var l in parallaxLayers)
        {
            if (!l) continue;
            if (!l.follow && cam)     l.follow = cam;
            if (!l.player && player)  l.player = player.transform;
            l.active = false; // explicit off at boot
        }
    }

    void SetParallaxActive(bool on)
    {
        if (parallaxLayers == null) return;
        foreach (var l in parallaxLayers) if (l) l.SetActive(on);
    }
}
