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

    internal bool MenuVisible => (startMenuPanel && startMenuPanel.activeInHierarchy) ||
        (songMenuPanel && songMenuPanel.activeInHierarchy) || (songPromptPanel && songPromptPanel.activeInHierarchy) ||
        (victoryPanel && victoryPanel.activeInHierarchy);
    private bool hasEnded;
    double elapsedBeforeRun, elapsedStartedAt;
    bool elapsedRunning;
    internal double FightElapsedSeconds => elapsedBeforeRun+(elapsedRunning ? System.Math.Max(0,Time.unscaledTimeAsDouble-elapsedStartedAt):0);
    internal static string FormatElapsed(double seconds)
    {
        long total=(long)System.Math.Max(0,System.Math.Floor(seconds));
        return $"{total/60:00}:{total%60:00}";
    }
    void StartElapsed(bool reset)
    {
        if(reset) elapsedBeforeRun=0;
        elapsedStartedAt=Time.unscaledTimeAsDouble;
        elapsedRunning=true;
    }
    void FreezeElapsed()
    {
        elapsedBeforeRun=FightElapsedSeconds;
        elapsedRunning=false;
    }
    internal float RevealResultAt {get; private set;}
    internal TrainingLesson Lesson {get; private set;}
    internal bool LessonInRange {get;private set;}
    internal bool Coaching => Lesson!=null || PresentationSettings.Coaching;

    internal bool StartTraining()
    {
        if (!player || !(enemy is ReactiveEnemyController) || songLibrary==null ||
            songLibrary.Count==0 || (AudioSync.Instance && AudioSync.Instance.IsPlaying)) return false;
        var tutorialTrack=songLibrary.Take(PracticeCount).FirstOrDefault(t=>t!=null && t.audioClip && t.beatMapJson);
        if(tutorialTrack==null) return false;
        selectedSong=tutorialTrack;
        Lesson=new TrainingLesson(player.MovementX,enemy.MovementX);
        ResetFight();
        return Lesson!=null;
    }

    internal void TrainingContact(Fighter attacker,Fighter target,bool blocked,bool perfect,int beat,bool heavy=false)
    {
        if(Lesson==null || hasEnded || !((attacker==player && target==enemy) ||
            (attacker==enemy && target==player))) return;
        Lesson.Contact(attacker==player,blocked,perfect,beat,heavy);
        if(Lesson.Done) FinishRound("End of tutorial");
    }
    private MatchMenuView menuView;
    private CombatContactResolver contacts;
    private bool resolvingContacts;
    private Fighter pendingLoser;
    internal bool Owns(Fighter fighter) => fighter && (fighter==player || fighter==enemy);
    internal bool HasImpactFeedback(Fighter fighter) => menuView && Owns(fighter);
    internal void RecordImpact(Fighter fighter,int amount,bool guarded,bool perfect)
    {
        if(HasImpactFeedback(fighter)) menuView.RecordImpact(fighter,amount,guarded,perfect);
    }
    internal bool QueueContact(Fighter source,Fighter target,int damage)
    {
        if(!contacts || !isActiveAndEnabled || hasEnded || Lesson!=null || MenuVisible ||
            !Owns(source) || !Owns(target) || !source.CanAct || !target.CanAct) return false;
        contacts.Enqueue(target,damage);
        return true;
    }
    internal void BeginContacts() { resolvingContacts=true; pendingLoser=null; }
    internal void EndContacts()
    {
        resolvingContacts=false;
        var loser=pendingLoser;
        pendingLoser=null;
        if(loser) ReportKO(loser);
    }
    void ClearContacts()
    {
        if(contacts) contacts.Clear();
        pendingLoser=null;
        if(menuView) menuView.ClearImpacts();
    }
    internal bool Swapped { get; private set; }
    internal int PracticeCount { get; private set; }
    internal IEnumerable<SongChoice> FullTracks => songLibrary == null
        ? Enumerable.Empty<SongChoice>()
        : songLibrary.Skip(PracticeCount).Where(track => track != null && track.audioClip && track.beatMapJson);
    internal bool LaunchFullTrack(SongChoice track) =>
        Lesson == null && songMenuPanel && songMenuPanel.activeInHierarchy &&
        FullTracks.Contains(track) && LaunchTrack(track);

    internal bool SelectFighters(bool swap)
    {
        if ((AudioSync.Instance && AudioSync.Instance.IsPlaying) || !player || !enemy) return false;
        var a=player.GetComponent<CombatView>();
        var b=enemy.GetComponent<CombatView>();
        if (!a || !b || !a.CanSwap || !b.CanSwap) return false;
        a.SetSkin(swap ? 1 : 0);
        b.SetSkin(swap ? 0 : 1);
        Swapped=swap;
        return true;
    }

    internal bool SelectArena(bool rooftop)
    {
        if ((AudioSync.Instance && AudioSync.Instance.IsPlaying) ||
            !TryGetComponent<EchoGrove>(out var stage) || !stage.Ready) return false;
        stage.SelectStage(rooftop);
        return true;
    }

    void LoadFullSongs()
    {
        PracticeCount=songLibrary.Count;
        // Relative playback trims from integrated loudness, target about -19.2 LUFS before master.
        // Phrase lengths are multiples of sixteen beats, with fade-out/outro excluded.
        // The original full-length files/maps remain intact for standalone verification.
        foreach(var (key,title,gain,first,end) in new[] { ("lantern-drift","Lantern Drift",1.24f,12,188),
            ("prism-drive","Prism Drive",.88f,4,244), ("voltage-rush","Voltage Rush",.68f,0,304) })
        {
            string path="Phase5E/"+key;
            var clip=Resources.Load<AudioClip>(path);
            var map=Resources.Load<TextAsset>(path+"-map");
            if(!clip || !map) { Debug.LogWarning("Missing full track or map: "+title); continue; }
            songLibrary.Add(new SongChoice { songName=title,playbackGain=gain,audioClip=clip,beatMapJson=map,loopFirstBeat=first,loopEndBeat=end });
        }
    }
    internal static double MatchTrackDuration(SongChoice track)
    {
        if(track!=null && track.loopFirstBeat>=0 && track.beatMapJson)
        {
            var data=JsonUtility.FromJson<SongData>(track.beatMapJson.text);
            if(data?.beats!=null && track.loopEndBeat>track.loopFirstBeat && track.loopEndBeat<data.beats.Count)
                return data.beats[track.loopEndBeat]-data.beats[track.loopFirstBeat];
        }
        return track!=null && track.audioClip ? track.audioClip.length : 0;
    }
    private float? timeScaleBeforePause;
    internal bool PauseVisible => timeScaleBeforePause.HasValue;
    internal bool ExperimentalAttackNextRound { get; private set; }
    internal bool SetExperimentalAttackControls(bool value)
    {
        if(Lesson!=null || (!MenuVisible && !timeScaleBeforePause.HasValue)) return false;
        ExperimentalAttackNextRound=value;
        return true;
    }

    private void OnEnable() { AudioSync.OnSongEnded += ReportSongEnd; }
    private void OnDisable()
    {
        AudioSync.OnSongEnded -= ReportSongEnd;
        ClearContacts();
        ResumeFight();
    }

    private void Update()
    {
        if(hasEnded && Lesson!=null && Lesson.Done)
        {
            if(Time.unscaledTime>=RevealResultAt) ReturnToGuide();
            return;
        }
        if(Lesson!=null && !hasEnded && AudioSync.Instance && !AudioSync.Instance.IsPaused)
        {
            Lesson.Observe(player.MovementX,enemy.MovementX,player.Airborne);
            LessonInRange=enemy is ReactiveEnemyController rival && rival.CanReachOpponent();
        }
        if (!Input.GetKeyDown(KeyCode.Escape)) return;
        if (timeScaleBeforePause.HasValue) ResumeFight();
        else PauseFight();
    }

    public void PauseFight()
    {
        if(contacts) contacts.Flush();
        if(hasEnded) return;
        if (AudioSync.Instance == null || !AudioSync.Instance.PauseSongPlayback()) return;
        FreezeElapsed();
        if (player is PlayerController controller) { controller.ClearBufferedInput(); controller.CancelCharge(); }
        if (enemy) { enemy.ClearPrecision(); enemy.CancelCharge(); if(enemy is ReactiveEnemyController rival) rival.CancelPreparedStrike(); }
        CombatAudio.Silence();
        timeScaleBeforePause = Time.timeScale;
        Time.timeScale = 0f;
    }

    public void ResumeFight()
    {
        if (!timeScaleBeforePause.HasValue) return;
        if (AudioSync.Instance != null) AudioSync.Instance.ResumeSongPlayback();
        if(!hasEnded && AudioSync.Instance && AudioSync.Instance.IsPlaying) StartElapsed(false);
        RestoreTimeScale();
    }

    private void RestoreTimeScale()
    {
        if (!timeScaleBeforePause.HasValue) return;
        try { PresentationSettings.Save(); }
        catch (PlayerPrefsException) { Debug.LogWarning("Settings could not be saved. Keeping them for this session."); }
        Time.timeScale = timeScaleBeforePause.Value;
        timeScaleBeforePause = null;
    }

    private void Awake()
    {
        Instance = this;
        contacts=gameObject.AddComponent<CombatContactResolver>();
        contacts.Bind(this);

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
        {
            gameObject.AddComponent<EchoGrove>().Build(Camera.main);
            var effects = new GameObject("Combat audio");
            effects.transform.SetParent(transform,false);
            effects.AddComponent<CombatAudio>();
            if (startMenuPanel && songMenuPanel && songPromptPanel && victoryPanel && songLibrary != null && songLibrary.Count > 0)
            {
                LoadFullSongs();
                menuView = gameObject.AddComponent<MatchMenuView>();
                menuView.Bind(this);
            }
        }
        EnterMainMenuState();
    }

    // ---------------- State ----------------

    void EnterMainMenuState()
    {
        ClearContacts();
        FreezeElapsed();
        elapsedBeforeRun=0;
        Lesson=null;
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

    public void ResetFight() => BeginRound(false);

    private void BeginRound(bool continuing)
    {
        ClearContacts();
        FreezeElapsed();
        RestoreTimeScale();
        CombatAudio.Silence();
        if (AudioSync.Instance == null || !AudioSync.Instance.StartSongPlayback(Lesson==null))
        {
            EnterMainMenuState();
            return;
        }
        if (startMenuPanel)   startMenuPanel.SetActive(false);
        if (songMenuPanel)    songMenuPanel.SetActive(false);
        if (songPromptPanel)  songPromptPanel.SetActive(false);
        if (victoryPanel)     victoryPanel.SetActive(false);

        // Reset fighters
        if (player is PlayerController controlled) controlled.ConfigureAttackControls(Lesson==null && ExperimentalAttackNextRound);
        if (player) player.ResetFighter();
        if (enemy)  enemy.ResetFighter();
        if(Lesson!=null)
        {
            if(continuing) Lesson.Rebase(player.MovementX,enemy.MovementX);
            else Lesson=new TrainingLesson(player.MovementX,enemy.MovementX);
        }
        hasEnded = false;
        StartElapsed(!continuing);

        SetParallaxActive(true);   // start background motion now
    }

    public void ReportKO(Fighter loser)
    {
        if (loser == null || (loser != player && loser != enemy) ||
            loser.health == null || loser.health.currentHealth != 0) return;

        if(resolvingContacts) { pendingLoser=loser; return; }
        bool bothDown=player && player.health && player.health.currentHealth==0 && enemy && enemy.health && enemy.health.currentHealth==0;
        FinishRound(bothDown ? "Double K.O. - Draw!" : loser.team == Team.Player ? "Enemy Wins!" : "Player Wins!");
    }

    private void ReportSongEnd()
    {
        if(Lesson!=null) { BeginRound(true); return; }
        // Normal rounds use a continuous clock; standalone one-shot audio completion
        // is not a combat result. Only KO or player navigation stops a normal round.
    }

    private void FinishRound(string result)
    {
        if (hasEnded) return;
        hasEnded = true;
        FreezeElapsed();
        RestoreTimeScale();
        if (AudioSync.Instance != null) AudioSync.Instance.StopSongPlayback();

        if (player) player.SetCanAct(false);
        if (enemy)  enemy.SetCanAct(false);

        bool knockout=(player && player.health && player.health.currentHealth<=0) ||
            (enemy && enemy.health && enemy.health.currentHealth<=0);
        RevealResultAt=Time.unscaledTime+(Lesson!=null && Lesson.Done ? 1.5f : knockout ? (PresentationSettings.ReducedEffects ? .40f : .52f) : 0f);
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
    private GUIStyle pauseHeader, pauseText, pauseButton;
    private void DrawPause()
    {
        float scale = Mathf.Clamp(Mathf.Min(Screen.height/800f,Screen.width/720f),.55f,2.4f);
        bool experiment=Lesson==null && player is PlayerController;
        float extra=experiment ? 86 : 0;
        float w=460*scale,h=(444+extra)*scale,x=(Screen.width-w)*.5f,y=(Screen.height-h)*.5f;
        var old = GUI.color;
        var background = GUI.backgroundColor;
        int depth = GUI.depth;
        GUI.depth = -100;
        GUI.color = new Color(0,0,0,.68f);
        GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),Texture2D.whiteTexture);
        GUI.color = new Color32(16,24,39,255);
        GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);
        GUI.color = new Color32(245,179,107,255);
        GUI.DrawTexture(new Rect(x,y,w,3*scale),Texture2D.whiteTexture);
        GUI.color = Color.white;
        if (pauseHeader == null)
        {
            pauseHeader = new GUIStyle(GUI.skin.label) { alignment=TextAnchor.MiddleCenter,fontStyle=FontStyle.Bold };
            pauseText = new GUIStyle(GUI.skin.label) { alignment=TextAnchor.MiddleLeft };
            pauseButton = new GUIStyle(GUI.skin.button) { fontStyle=FontStyle.Bold };
        }
        pauseHeader.fontSize = Mathf.RoundToInt(30*scale);
        pauseText.fontSize = pauseButton.fontSize = Mathf.RoundToInt(17*scale);
        GUI.Label(new Rect(x,y+14*scale,w,45*scale),"PAUSED",pauseHeader);
        float left=x+28*scale, inner=w-56*scale;
        GUI.Label(new Rect(left,y+67*scale,inner,28*scale),
            "MUSIC  "+Mathf.RoundToInt(PresentationSettings.Music*100)+"%",pauseText);
        PresentationSettings.Music=GUI.HorizontalSlider(new Rect(left,y+99*scale,inner,25*scale),PresentationSettings.Music,0,1);
        GUI.Label(new Rect(left,y+132*scale,inner,28*scale),
            "EFFECTS  "+Mathf.RoundToInt(PresentationSettings.Effects*100)+"%",pauseText);
        PresentationSettings.Effects=GUI.HorizontalSlider(new Rect(left,y+164*scale,inner,25*scale),PresentationSettings.Effects,0,1);
        if (GUI.Button(new Rect(left,y+202*scale,inner,36*scale),
            "Reduced motion and flashes  "+(PresentationSettings.ReducedEffects ? "ON" : "OFF"),pauseButton))
            PresentationSettings.ReducedEffects=!PresentationSettings.ReducedEffects;
        if (GUI.Button(new Rect(left,y+248*scale,inner,36*scale),
            "Match coaching  "+(PresentationSettings.Coaching ? "ON" : "OFF"),pauseButton))
            PresentationSettings.Coaching=!PresentationSettings.Coaching;
        if(experiment)
        {
            var controlled=(PlayerController)player;
            GUI.Label(new Rect(left,y+290*scale,inner,22*scale),
                "Controls now: "+(controlled.UnifiedAttack ? "J tap / hold" : "J + H")+"   (restart to apply)",pauseText);
            if(GUI.Button(new Rect(left,y+316*scale,inner,36*scale),
                "Next fight: "+(ExperimentalAttackNextRound ? "J tap / hold [TEST]" : "J + H [DEFAULT]"),pauseButton))
                SetExperimentalAttackControls(!ExperimentalAttackNextRound);
            if(ExperimentalAttackNextRound || controlled.UnifiedAttack)
                GUI.Label(new Rect(left,y+354*scale,inner,22*scale),
                    "Tap in green; hold through beat; release in green.",pauseText);
        }
        GUI.backgroundColor=new Color32(81,208,170,255);
        if (GUI.Button(new Rect(left,y+(301+extra)*scale,inner,46*scale),"RESUME  [ESC]",pauseButton)) ResumeFight();
        GUI.backgroundColor=background;
        if (GUI.Button(new Rect(left,y+(362+extra)*scale,(inner-10*scale)*.5f,42*scale),"RESTART",pauseButton)) ResetFight();
        if (GUI.Button(new Rect(left+(inner+10*scale)*.5f,y+(362+extra)*scale,(inner-10*scale)*.5f,42*scale),
            Lesson!=null ? "HOW TO PLAY" : "CHANGE SETUP",pauseButton)) ReturnToTrackSelection();
        GUI.backgroundColor = background;
        GUI.color = old;
        GUI.depth = depth;
    }

    internal void ReturnToTrackSelection()
    {
        if(Lesson!=null) { ReturnToGuide(); return; }
        RestoreTimeScale();
        if (AudioSync.Instance) AudioSync.Instance.StopSongPlayback();
        CombatAudio.Silence();
        EnterMainMenuState();
        OnClickStartGame();
    }

    internal void ReturnToGuide()
    {
        ReturnToTitle();
        if (menuView) menuView.SetGuide(true);
    }

    internal void ReturnToTitle()
    {
        RestoreTimeScale();
        if (AudioSync.Instance) AudioSync.Instance.StopSongPlayback();
        CombatAudio.Silence();
        EnterMainMenuState();
        if(menuView) menuView.SetGuide(false);
    }

    internal bool LaunchTrack(SongChoice track)
    {
        if (track == null || songLibrary == null || !songLibrary.Contains(track) ||
            (AudioSync.Instance && AudioSync.Instance.IsPlaying)) return false;
        Lesson=null;
        selectedSong = track;
        StartGameplay();
        return AudioSync.Instance && AudioSync.Instance.IsPlaying;
    }

    void OnGUI()
    {
        if (timeScaleBeforePause.HasValue) { if(!menuView) DrawPause(); return; }
        if (menuView || !songMenuPanel || !songMenuPanel.activeInHierarchy || !enemy ||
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
        if(Lesson!=null) { ReturnToGuide(); return; }
        if(menuView) menuView.SetGuide(false);
        if (startMenuPanel) startMenuPanel.SetActive(false);
        if (songMenuPanel)  songMenuPanel.SetActive(true);
    }

    public void OnClickPlayAgain()
    {
        if(Lesson!=null) { ResetFight(); return; }
        if (victoryPanel)    victoryPanel.SetActive(false);
        if (songPromptPanel) songPromptPanel.SetActive(true);
    }

    public void OnClickKeepSong()   { ResetFight(); }

    public void OnClickChangeSong()
    {
        if(Lesson!=null) { ReturnToGuide(); return; }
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

