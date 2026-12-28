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
        if (enemy) enemy.ClearPrecision();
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
        if (player && enemy && player.spriteRoot && enemy.spriteRoot && GameObject.Find("BackgroundRoot"))
            gameObject.AddComponent<EchoGrove>().Build(Camera.main);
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

    internal bool SelectDifficulty(OpponentDifficulty value)
    {
        if (!enemy || (AudioSync.Instance && AudioSync.Instance.IsPlaying)) return false;
        if (!enemy.TryGetComponent<BehaviorController>(out var brain)) return false;
        brain.SetDifficulty(value);
        return true;
    }

    private GUIStyle difficultyButton;
    private GUIStyle difficultyTitle;
    void OnGUI()
    {
        if (!songMenuPanel || !songMenuPanel.activeInHierarchy || !enemy ||
            !enemy.TryGetComponent<BehaviorController>(out var brain)) return;
        float scale = Mathf.Clamp(Screen.height/800f,.65f,2.4f);
        if (difficultyButton == null)
        {
            difficultyButton = new GUIStyle(GUI.skin.button) {fontStyle=FontStyle.Bold};
            difficultyTitle = new GUIStyle(GUI.skin.label) {alignment=TextAnchor.MiddleCenter,fontStyle=FontStyle.Bold};
        }
        difficultyButton.fontSize = Mathf.RoundToInt(16*scale);
        difficultyTitle.fontSize = Mathf.RoundToInt(17*scale);
        float x = Screen.width*.5f, y = Screen.height*.82f;
        var old = GUI.color;
        var oldBackground = GUI.backgroundColor;
        GUI.color = new Color32(16,24,39,245);
        GUI.DrawTexture(new Rect(x-237*scale,y-29*scale,474*scale,94*scale),Texture2D.whiteTexture);
        GUI.color = Color.white;
        GUI.Label(new Rect(x-220*scale,y-28*scale,440*scale,30*scale),"SELECT DIFFICULTY",difficultyTitle);
        for(int i=0;i<3;i++)
        {
            var choice = (OpponentDifficulty)i;
            GUI.backgroundColor = brain.Difficulty == choice ? new Color32(73,198,166,255) : new Color32(75,93,124,255);
            if (GUI.Button(new Rect(x+(-216+i*146)*scale,y+5*scale,140*scale,40*scale),
                (brain.Difficulty == choice ? "? " : "")+choice,difficultyButton))
                SelectDifficulty(choice);
        }
        GUI.backgroundColor = oldBackground;
        GUI.color = old;
    }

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
