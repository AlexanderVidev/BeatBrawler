using UnityEngine;
using System.Collections.Generic;

// Draws the presentation over the original scene panels without changing their
// lifecycle or serialized callbacks. Only installed in the full Main scene.
public sealed class MatchMenuView : MonoBehaviour
{
    private GameManager match;
    private bool showGuide;
    int page = -1, selectedIndex, item;
    bool submit, confirmHeld, practice;
    bool HasFull => match.songLibrary.Count > match.PracticeCount;
    int FirstSong => HasFull && !practice ? match.PracticeCount : 0;
    int EndSong => HasFull && practice ? match.PracticeCount : match.songLibrary.Count;
    bool SwapReady => hero && rival && hero.CanSwap && rival.CanSwap;
    Vector2 lastPointer;
    EchoGrove arena;
    CombatView hero, rival;
    private GUIStyle logo, heading, body, small, button;
    private readonly List<(CanvasGroup group, float alpha, bool interactable, bool blocks)> legacy = new();
    private readonly List<(CanvasGroup group, float alpha)> healthGroups = new();
    private readonly Dictionary<SongChoice,string> trackTempos = new();
    private static readonly Color Ink = new Color32(16,24,39,255);
    private static readonly Color Panel = new Color32(26,41,57,255);
    private static readonly Color Mint = new Color32(105,255,220,255);
    private static readonly Color Gold = new Color32(245,179,107,255);

    internal void Bind(GameManager owner)
    {
        match = owner;
        arena = owner.GetComponent<EchoGrove>();
        hero = owner.player.GetComponent<CombatView>();
        rival = owner.enemy.GetComponent<CombatView>();
        foreach(var root in new[] { match.startMenuPanel, match.songMenuPanel,
            match.songPromptPanel, match.victoryPanel })
        {
            if (!root) continue;
            var group = root.GetComponent<CanvasGroup>();
            if (!group) group = root.AddComponent<CanvasGroup>();
            legacy.Add((group,group.alpha,group.interactable,group.blocksRaycasts));
            group.alpha = 0;
            group.interactable = false;
            group.blocksRaycasts = false;
        }
        foreach (var hud in Object.FindObjectsByType<HealthBarUI>(FindObjectsInactive.Include))
        {
            if (hud.targetHealth != match.player.health && hud.targetHealth != match.enemy.health) continue;
            var group = hud.GetComponent<CanvasGroup>();
            if (!group) group = hud.gameObject.AddComponent<CanvasGroup>();
            healthGroups.Add((group,group.alpha));
        }
        foreach (var track in match.songLibrary)
        {
            if (track == null || !track.beatMapJson) continue;
            try
            {
                var data=JsonUtility.FromJson<SongData>(track.beatMapJson.text);
                if (data != null) trackTempos[track]=Mathf.RoundToInt(data.bpm)+" BPM";
            }
            catch(System.ArgumentException) { }
        }
    }

    private void LateUpdate()
    {
        if (!match.MenuVisible) { confirmHeld = false; page = -1; }
        foreach (var previous in healthGroups)
            if(previous.group) previous.group.alpha = 0; // Legacy sliders still receive HP events for compatibility.
    }

    private void OnDestroy()
    {
        // Restore the existing UI if this presentation is removed independently.
        foreach (var previous in legacy)
            if(previous.group) { previous.group.alpha = previous.alpha; previous.group.interactable = previous.interactable; previous.group.blocksRaycasts = previous.blocks; }
        foreach (var previous in healthGroups)
            if(previous.group) previous.group.alpha = previous.alpha;
    }

    static bool Visible(GameObject panel) => panel && panel.activeInHierarchy;

    private void Styles()
    {
        if (logo != null) return;
        logo = new GUIStyle(GUI.skin.label){fontSize=74,fontStyle=FontStyle.BoldAndItalic,alignment=TextAnchor.MiddleLeft,wordWrap=false};
        heading = new GUIStyle(GUI.skin.label){fontSize=27,fontStyle=FontStyle.Bold,alignment=TextAnchor.MiddleLeft};
        body = new GUIStyle(GUI.skin.label){fontSize=17,wordWrap=true,alignment=TextAnchor.MiddleLeft};
        small = new GUIStyle(body){fontSize=14};
        button = new GUIStyle(GUI.skin.label){wordWrap=false,fontSize=17,fontStyle=FontStyle.Bold,alignment=TextAnchor.MiddleCenter};
    }

    static void Fill(Rect rect, Color color)
    {
        var saved = GUI.color;
        GUI.color = color;
        GUI.DrawTexture(rect,Texture2D.whiteTexture);
        GUI.color = saved;
    }

    static void Label(Rect rect,string text,GUIStyle style,Color color)
    {
        style.normal.textColor=color;
        GUI.Label(rect,text,style);
    }

    internal static int WrapSelection(int current, int direction, int count) =>
        count > 0 ? (current + direction + count) % count : 0;

    void BeginNavigation(int screen, int count)
    {
        item = 0;
        submit = false;
        if (screen != page) { page = screen; selectedIndex = 0; }
        var e = Event.current;
        if (e.type == EventType.KeyUp && (e.keyCode == KeyCode.Return || e.keyCode == KeyCode.KeypadEnter))
            confirmHeld = false;
        if (e.type != EventType.KeyDown) return;
        switch(e.keyCode)
        {
            case KeyCode.UpArrow: case KeyCode.LeftArrow:
                selectedIndex = WrapSelection(selectedIndex,-1,count); break;
            case KeyCode.DownArrow: case KeyCode.RightArrow: case KeyCode.Tab:
                selectedIndex = WrapSelection(selectedIndex,1,count); break;
            case KeyCode.Return: case KeyCode.KeypadEnter: submit = !confirmHeld; confirmHeld = true; break;
            case KeyCode.Escape:
                if (screen == 1) showGuide = false;
                else if (screen == 2) match.ReturnToTitle();
                else return;
                break;
            default: return;
        }
        e.Use();
    }

    bool Button(Rect rect,string text,bool primary=false)
    {
        int index = item++;
        var e = Event.current;
        bool hover = rect.Contains(e.mousePosition);
        if (hover && !submit && (e.mousePosition != lastPointer || e.type == EventType.MouseDown))
            selectedIndex = index;
        bool focus = selectedIndex == index;
        Color accent = primary ? Mint : Gold;
        Fill(new Rect(rect.x,rect.y+3,rect.width,rect.height),new Color32(6,13,24,255));
        Fill(rect,focus ? accent : primary ? new Color32(33,82,83,255) : Panel);
        Fill(new Rect(rect.x,rect.y,4,rect.height),accent);
        if (focus)
        {
            float offset = PresentationSettings.ReducedEffects ? 0 : 2*Mathf.Sin(5*Time.unscaledTime);
            Label(new Rect(rect.x+10+offset,rect.y,18,rect.height),">",body,Ink);
        }
        Label(rect,text,button,focus ? Ink : Color.white);
        return GUI.Button(rect,GUIContent.none,GUIStyle.none) || (focus && submit);
    }


    internal bool HudVisible => match && !match.MenuVisible && AudioSync.Instance &&
        AudioSync.Instance.IsPlaying && !AudioSync.Instance.IsPaused;

    internal static float LifeFraction(int hp,int maximum) =>
        maximum>0 ? Mathf.Clamp01((float)hp/maximum) : 0;

    void Life(Fighter fighter,CombatView view,bool right)
    {
        var hp=fighter.health;
        float fraction=LifeFraction(hp.currentHealth,hp.maxHealth);
        float x=right ? 590 : 20;
        Color accent=right ? Gold : Mint;
        Color paint=fraction<=.2f ? new Color32(255,114,94,255) : accent;
        Fill(new Rect(x,14,350,48),Ink);
        Fill(new Rect(right ? x+346 : x,14,4,48),accent);
        string name=view && view.HasReplacementArt ? view.FighterName.ToUpperInvariant() : "";
        string role=right ? "RIVAL" : "YOU";
        string hpText=$"{hp.currentHealth} / {hp.maxHealth}";
        Label(new Rect(x+12,15,174,24),right ? hpText : role+"   /   "+name,small,right ? Color.white : accent);
        var align=small.alignment;
        small.alignment=TextAnchor.MiddleRight;
        Label(new Rect(x+164,15,174,24),right ? name+"   /   "+role : hpText,small,right ? accent : Color.white);
        small.alignment=align;
        float left=x+12, span=326, fill=span*fraction;
        Fill(new Rect(left,41,span,13),new Color32(46,58,76,255));
        if(fill>0)
        {
            float start=right ? left+span-fill : left;
            Fill(new Rect(start,41,fill,13),paint);
            Fill(new Rect(start,41,fill,3),new Color(1,1,1,.38f));
        }
        for(int i=1;i<10;i++) Fill(new Rect(left+span*i/10,41,1,13),Ink);
    }

    void DrawHud()
    {
        Life(match.player,hero,false);
        Life(match.enemy,rival,true);
        var clock=AudioSync.Instance;
        var player=(PlayerController)match.player;
        float interval=Mathf.Max(.2f,clock.BeatInterval);
        float distance=Mathf.Clamp01((float)clock.SecondsToBeat/interval);
        bool ready=clock.TryGetInputBeat(player.inputLeadSeconds,out _);
        bool precise=clock.TryGetInputBeat(Fighter.PerfectWindow,out _);
        Fill(new Rect(376,14,208,48),Ink);
        Label(new Rect(376,14,208,25),clock.CurrentBeatIndex<0 ? "READY" :
            Mathf.RoundToInt(clock.CurrentSongData.bpm)+" BPM",button,Color.white);
        float valid=94*Mathf.Clamp01(player.inputLeadSeconds/interval);
        float perfect=94*Mathf.Clamp01(Fighter.PerfectWindow/interval);
        Fill(new Rect(386,42,188,10),Panel);
        Fill(new Rect(480-valid,42,2*valid,10),new Color32(28,111,96,255));
        Fill(new Rect(480-perfect,42,2*perfect,10),new Color32(163,115,42,255));
        Fill(new Rect(479,38,2,18),Color.white);
        float marker=precise ? 16 : ready ? 12 : 8;
        for(int sign=-1;sign<=1;sign+=2)
            Fill(new Rect(477+sign*distance*91,47-marker*.5f,6,marker),precise ? Gold : ready ? Mint : Color.white);
        if(!match.Coaching) return;
        string prompt=precise ? "TAP K   /   PERFECT" : ready ? "J   /   STRIKE       K   /   GUARD" : "WAIT FOR THE BEAT";
        if(player.QueuedAction!=CombatAction.Idle)
            prompt=player.QueuedAction==CombatAction.Attack ? "STRIKE QUEUED" : "GUARD QUEUED";
        Fill(new Rect(328,494,304,30),Ink);
        Label(new Rect(328,494,304,30),prompt,button,precise ? Gold : Mint);
        var lesson=match.Lesson;
        if(lesson==null) return;
        bool reachable=match.LessonInRange;
        Fill(new Rect(90,69,780,36),Ink);
        Label(new Rect(98,69,72,36),Mathf.Min((int)lesson.Current+1,(int)TrainingLesson.Step.Complete)+" / "+(int)TrainingLesson.Step.Complete,button,Gold);
        Label(new Rect(174,69,690,36),lesson.Hint(clock.CurrentBeatIndex,reachable),body,Color.white);
    }

    void OnGUI()
    {
        if(match && Visible(match.victoryPanel) && Time.unscaledTime<match.RevealResultAt)
        {
            if(Event.current.type==EventType.Repaint)
            {
                Styles();
                float factor=Mathf.Min(Screen.width/960f,Screen.height/540f);
                var matrix=GUI.matrix;
                GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-960*factor)/2,0,0),
                    Quaternion.identity,new Vector3(factor,factor,1));
                try
                {
                    Life(match.player,hero,false);
                    Life(match.enemy,rival,true);
                    Fill(new Rect(376,14,208,48),Ink);
                    Label(new Rect(376,14,208,48),"K.O.",button,Gold);
                }
                finally { GUI.matrix=matrix; }
            }
            return;
        }
        if(HudVisible && Event.current.type==EventType.Repaint)
        {
            Styles();
            var prior=GUI.matrix;
            float zoom=Mathf.Min(Screen.width/960f,Screen.height/540f);
            GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-960*zoom)/2,0,0),
                Quaternion.identity,new Vector3(zoom,zoom,1));
            try { DrawHud(); } finally { GUI.matrix=prior; }
            return;
        }
        if(!match || !(Visible(match.startMenuPanel) || Visible(match.songMenuPanel) ||
            Visible(match.songPromptPanel) || Visible(match.victoryPanel))) { confirmHeld = false; return; }
        Styles();
        float scale=Mathf.Min(Screen.width/960f,Screen.height/540f);
        var before=GUI.matrix;
        int depth=GUI.depth;
        GUI.depth=-80;
        Fill(new Rect(0,0,Screen.width,Screen.height),new Color(.025f,.045f,.07f,.72f));
        GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-960*scale)*.5f,
            (Screen.height-540*scale)*.5f,0),Quaternion.identity,new Vector3(scale,scale,1));
        try
        {
            int screen = Visible(match.victoryPanel) || Visible(match.songPromptPanel) ? 3 :
                Visible(match.songMenuPanel) ? 2 : showGuide ? 1 : 0;
            int count = 3;
            if(screen==2)
            {
                count=4+(SwapReady?1:0)+(arena && arena.Ready?1:0)+(HasFull?1:0);
                for(int i=FirstSong;i<EndSong;i++)
                    if(match.songLibrary[i]!=null) count++;
            }
            BeginNavigation(screen,count);
            if (screen == 3) DrawResult();
            else if (screen == 2) DrawTracks();
            else DrawTitle();
        }
        finally { lastPointer=Event.current.mousePosition; GUI.matrix=before; GUI.depth=depth; }
    }

    void DrawTitle()
    {
        if(showGuide)
        {
            Fill(new Rect(54,56,852,428),Ink);
            Fill(new Rect(54,56,4,428),Gold);
            DrawGuide();
            return;
        }

        // Reuse the arena and fighter textures. No extra scene actors or clocks.
        float t = PresentationSettings.ReducedEffects ? 0 : Time.unscaledTime;
        Fill(new Rect(0,0,960,540),Ink);
        GUI.BeginGroup(new Rect(0,0,960,540));
        if (arena) arena.DrawTitleForest(t);
        GUI.EndGroup();
        Fill(new Rect(0,0,960,540),new Color(.02f,.04f,.1f,.24f));
        for (int i=0;i<32;i++)
        {
            float a = i/31f;
            Fill(new Rect(i*16,0,16,540),new Color(.035f,.06f,.115f,1-a*a));
        }
        for (int i=0;i<26;i++)
        {
            float x = 475+(i*137)%476+5*Mathf.Sin(i+t);
            float y = 430-Mathf.Repeat(i*73+t*(6+i%6),375);
            Fill(new Rect(x,y,2+i%3,2+i%3),new Color(1,.75f,.36f,.55f+.35f*Mathf.Sin(i+t*2)));
        }
        Fill(new Rect(0,425,960,115),Ink);
        Fill(new Rect(440,424,520,3),Gold);
        if (hero) hero.DrawTitleFighter(570,425,5,t,false);
        if (rival) rival.DrawTitleFighter(806,425,5,t,true);

        Label(new Rect(61,47,370,32),"RHYTHM COMBAT   /   ECHO GROVE",small,Mint);
        Label(new Rect(55,70,430,90),"BEAT",logo,Color.white);
        Label(new Rect(55,143,460,90),"BRAWLER",logo,Gold);
        Label(new Rect(62,225,368,54),"Read the windup. Strike on the beat. Time your guard to take no damage.",body,Color.white);
        if(Button(new Rect(64,294,336,54),"PLAY",true)) match.OnClickStartGame();
        if(Button(new Rect(64,361,210,45),"HOW TO PLAY")) showGuide=true;
        if(Button(new Rect(286,361,114,45),"EXIT")) match.QuitToDesktop();
        Label(new Rect(62,449,845,32),"A / D or arrows   Move        Space   Jump        J   Strike       H   Heavy       K   Guard        Esc   Pause",body,Color.white);
        Label(new Rect(62,483,845,26),"Arrow keys to select     /     Enter to confirm",small,Mint);
    }

    void DrawGuide()
    {
        Label(new Rect(85,73,760,46),"HOW TO PLAY",heading,Color.white);
        GuideRow(131,"MOVE","A / D or arrows to pass your rival. Space to jump. Land before attacking or guarding.");
        GuideRow(190,"STRIKE","Tap J in the green window. Strike on the beat, then guard or move for one recovery beat.");
        GuideRow(249,"GUARD","Hold K during incoming attacks. A normal guard reduces 10 damage to 2.");
        GuideRow(308,"PERFECT BLOCK","Release K, then tap it again in the gold window just before impact to take zero damage.");
        GuideRow(367,"HEAVY","Hold H through a beat, release in green on either next beat. K cancels. Two recovery beats after release.");
        if(Button(new Rect(85,438,180,34),"BACK")) showGuide=false;
        if(Button(new Rect(283,438,334,34),"START TRAINING",true) && match.StartTraining())
        { showGuide=false; return; }
        if(Button(new Rect(638,438,235,34),"CHOOSE TRACK"))
        { showGuide=false; match.OnClickStartGame(); }
    }

    void GuideRow(float y,string label,string description)
    {
        Fill(new Rect(84,y,792,50),Panel);
        Label(new Rect(99,y,200,50),label,body,Mint);
        Label(new Rect(304,y,555,50),description,body,Color.white);
    }

    void DrawTracks()
    {
        Fill(new Rect(54,36,852,468),Ink);
        Fill(new Rect(54,36,4,468),Gold);
        Label(new Rect(84,44,700,40),"CHOOSE YOUR FIGHT",heading,Color.white);
        if(arena && arena.Ready && Button(new Rect(84,91,340,36),
            arena.Rooftop ? "STAGE   /   SUNSET RELAY" : "STAGE   /   ECHO GROVE"))
            match.SelectArena(!arena.Rooftop);
        if(SwapReady)
        {
            if(Button(new Rect(434,91,426,36),"YOU "+hero.FighterName.ToUpperInvariant()+
                " vs "+rival.FighterName.ToUpperInvariant()+"  /  SWAP"))
                match.SelectFighters(!match.Swapped);
            hero.DrawTitleFighter(480,122, .72f,0,false);
            rival.DrawTitleFighter(814,122, .72f,0,true);
        }
        var brain=match.enemy ? match.enemy.GetComponent<BehaviorController>() : null;
        var selected=brain ? brain.Difficulty : OpponentDifficulty.Standard;
        for(int i=0;i<3;i++)
        {
            var difficulty=(OpponentDifficulty)i;
            if(Button(new Rect(84+264*i,141,252,34),difficulty.ToString().ToUpperInvariant(),selected==difficulty))
                match.SelectDifficulty(difficulty);
        }
        string details=selected==OpponentDifficulty.Easy ? "Rival leaves longer recovery and never attempts perfect guards." :
            selected==OpponentDifficulty.Hard ? "Rival reads patterns quickly and tries more precise guards." :
            "Rival counters repeated strikes and guards predictable attacks.";
        Label(new Rect(84,176,790,28),details,small,Color.white);
        int first=FirstSong, end=EndSong;
        Label(new Rect(84,210,405,32),HasFull && !practice ? "FULL TRACKS" : "PRACTICE TRACKS",body,Mint);
        if(HasFull && Button(new Rect(594,208,266,34),practice ? "SHOW FULL TRACKS" : "SHOW PRACTICE"))
            practice=!practice;
        for(int i=first;i<end;i++)
        {
            SongChoice track=match.songLibrary[i];
            if(track==null) continue;
            float y=254+(i-first)*60;
            Fill(new Rect(84,y,792,52),Panel);
            trackTempos.TryGetValue(track,out string bpm);
            int secs=track.audioClip ? Mathf.RoundToInt(track.audioClip.length) : 0;
            Label(new Rect(99,y,345,52),track.songName,body,Color.white);
            Label(new Rect(451,y,190,52),$"{bpm}     {secs/60}:{secs%60:00}",body,Gold);
            if(Button(new Rect(676,y+6,185,38),"FIGHT",true)) { match.LaunchTrack(track); return; }
        }
        if(Button(new Rect(84,448,180,35),"BACK")) match.ReturnToTitle();
        Label(new Rect(282,448,600,35),"Select the stage or fighter button to switch. Rematch keeps your setup.",small,Color.white);
    }

    void DrawResult()
    {
        Fill(new Rect(155,90,650,360),Ink);
        Fill(new Rect(155,90,650,3),Gold);
        string result=match.victoryText ? match.victoryText.text.Replace("\n","  /  ") : "Round complete";
        Label(new Rect(185,120,590,65),result,heading,Mint);
        string scores=match.Lesson!=null ? "All seven lessons complete. Ready for a match?" : $"PLAYER   {match.player.health.currentHealth} HP      /      RIVAL   {match.enemy.health.currentHealth} HP";
        Label(new Rect(185,197,590,48),scores,body,Color.white);
        if(Button(new Rect(185,267,590,48),match.Lesson!=null ? "TRAIN AGAIN" : "REMATCH",true)) match.ResetFight();
        if(Button(new Rect(185,338,290,48),"CHANGE SETUP")) match.ReturnToTrackSelection();
        if(Button(new Rect(485,338,290,48),"TITLE")) match.ReturnToTitle();
    }
}
