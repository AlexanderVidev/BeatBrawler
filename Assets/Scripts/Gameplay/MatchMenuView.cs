using UnityEngine;
using System.Collections.Generic;
using System.Linq;

// Draws the presentation over the original scene panels without changing their
// lifecycle or serialized callbacks. Only installed in the full Main scene.
public sealed class MatchMenuView : MonoBehaviour
{
    private GameManager match;
    internal sealed class ImpactMark
    {
        internal Fighter Target;
        internal int Amount;
        internal bool Guarded, Perfect;
        internal float Created;
    }
    readonly List<ImpactMark> impacts=new();
    internal IReadOnlyList<ImpactMark> ActiveImpacts => impacts;
    internal void ClearImpacts() => impacts.Clear();
    internal void RecordImpact(Fighter target,int amount,bool guarded,bool perfect)
    {
        impacts.RemoveAll(m=>!m.Target || Time.time-m.Created>=.75f);
        if(impacts.Count>=8) impacts.RemoveAt(0);
        impacts.Add(new ImpactMark { Target=target,Amount=amount,Guarded=guarded,Perfect=perfect,Created=Time.time });
    }
    // Positions are in the HUD's logical coordinate space. Shared separation keeps
    // marks readable even when fighters overlap, cross or fight at a screen edge.
    internal static Vector2 SeparateImpactCenters(float playerX,float enemyX)
    {
        const float min=72,max=888,gap=144;
        playerX=Mathf.Clamp(playerX,min,max);
        enemyX=Mathf.Clamp(enemyX,min,max);
        if(Mathf.Abs(playerX-enemyX)>=gap) return new Vector2(playerX,enemyX);
        float mid=Mathf.Clamp((playerX+enemyX)*.5f,min+gap*.5f,max-gap*.5f);
        return playerX<=enemyX ? new Vector2(mid-gap*.5f,mid+gap*.5f) : new Vector2(mid+gap*.5f,mid-gap*.5f);
    }
    Vector2 ImpactPoint(Fighter fighter,Camera cam,float zoom)
    {
        var point=cam.WorldToScreenPoint(fighter.transform.position+Vector3.up*1.75f);
        return new Vector2((point.x-(Screen.width-960*zoom)*.5f)/zoom,(Screen.height-point.y)/zoom);
    }
    void DrawImpacts()
    {
        var cam=Camera.main;
        if(!cam || !match.player || !match.enemy) return;
        float zoom=Mathf.Min(Screen.width/960f,Screen.height/540f);
        if(zoom<=0) return;
        var p=ImpactPoint(match.player,cam,zoom);
        var e=ImpactPoint(match.enemy,cam,zoom);
        var centers=SeparateImpactCenters(p.x,e.x);
        int pCount=0,eCount=0;
        for(int i=impacts.Count-1;i>=0;i--)
        {
            var m=impacts[i];
            if(!m.Target || Time.time-m.Created>=.75f) continue;
            bool you=m.Target==match.player;
            int stack=you ? pCount++ : eCount++;
            float age=Mathf.Clamp01((Time.time-m.Created)/.75f);
            float rise=PresentationSettings.ReducedEffects ? 0 : 14*age;
            float y=Mathf.Clamp((you ? p.y : e.y)-rise,112,440);
            // Stack older contacts inward from the current card; keep all inside the HUD.
            y=Mathf.Clamp(y,112+stack*42,440)-stack*42;
            var rect=new Rect((you ? centers.x : centers.y)-66,y,132,40);
            Color role=you ? Mint : Gold;
            Color tone=m.Perfect ? Gold : m.Guarded ? Mint : new Color32(255,137,114,255);
            Fill(rect,Ink);
            Fill(new Rect(rect.x,rect.y,3,rect.height),role);
            Label(new Rect(rect.x+5,rect.y,122,17),(you ? "YOU" : "RIVAL")+" / "+(m.Perfect ? "PERFECT" : m.Guarded ? "BLOCK" : "HIT"),impactLabel,role);
            Label(new Rect(rect.x+5,rect.y+16,122,24),m.Amount==0 ? "0" : "-"+m.Amount,impactNumber,tone);
        }
    }
    private bool showGuide,showFighterChooser;
    int draftFighter;
    internal bool GuideVisible => match && Visible(match.startMenuPanel) && showGuide;
    internal void SetGuide(bool value) { showGuide=value; showFighterChooser=false; page=-1; }
    int page=-1, selectedIndex, pressedIndex=-1;
    bool confirmHeld;
    bool SwapReady => hero && rival && hero.CanSwap && rival.CanSwap;
    Vector2 lastPointer = new Vector2(-100,-100);
    internal sealed class MenuOption
    {
        internal string Text;
        internal Rect Bounds;
        internal bool Primary, Selected, Quiet;
        internal int Card=-1; // 0/1 map, 2/3 fighter
        internal System.Action Action;
    }
    readonly List<MenuOption> options=new();
    internal IReadOnlyList<MenuOption> Options => options;
    internal int FocusedOption => selectedIndex;
    SongChoice[] fullTracks=System.Array.Empty<SongChoice>();
    EchoGrove arena;
    CombatView hero, rival;
    private GUIStyle logo, heading, body, small, button, impactLabel, impactNumber;
    private readonly List<(CanvasGroup group, float alpha, bool interactable, bool blocks)> legacy = new();
    private readonly List<(CanvasGroup group, float alpha)> healthGroups = new();
    private readonly Dictionary<SongChoice,string> trackTempos = new();
    private readonly Dictionary<SongChoice,int> trackLoopSeconds=new();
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
                if (data != null) { trackTempos[track]=Mathf.RoundToInt(data.bpm)+" BPM"; trackLoopSeconds[track]=Mathf.RoundToInt((float)GameManager.MatchTrackDuration(track)); }
            }
            catch(System.ArgumentException) { }
        }
    }

    private void LateUpdate()
    {
        impacts.RemoveAll(m=>!m.Target || Time.time-m.Created>=.75f);
        if (!match.MenuVisible) { confirmHeld=false; page=-1; pressedIndex=-1; showFighterChooser=false; }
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
        impactLabel=new GUIStyle(button){fontSize=12};
        impactNumber=new GUIStyle(button){fontSize=22};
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

    int ScreenPage()
    {
        if(!match || !match.MenuVisible) return -1;
        if(Visible(match.victoryPanel) || Visible(match.songPromptPanel)) return match.Lesson!=null ? 4 : 3;
        if(Visible(match.songMenuPanel)) return showFighterChooser ? 5 : 2;
        return showGuide ? 1 : 0;
    }

    void Option(Rect bounds,string text,System.Action action,bool primary=false,bool selected=false,bool quiet=false,int card=-1)
    {
        options.Add(new MenuOption{Bounds=bounds,Text=text,Action=action,Primary=primary,Selected=selected,Quiet=quiet,Card=card});
    }

    // The drawn buttons are also the complete keyboard and pointer action list.
    // No separately maintained count or hidden focus stops.
    internal int RefreshMenuOptions()
    {
        int screen=ScreenPage();
        if(screen!=page) { page=screen; selectedIndex=0; pressedIndex=-1; }
        options.Clear();
        switch(screen)
        {
            case 0:
                Option(new Rect(64,272,332,52),"PLAY",match.OnClickStartGame,true);
                Option(new Rect(64,338,332,48),"HOW TO PLAY",()=>SetGuide(true));
                Option(new Rect(64,450,110,34),"EXIT",match.QuitToDesktop,quiet:true);
                break;
            case 1:
                Option(new Rect(110,443,166,44),"BACK",()=>SetGuide(false));
                Option(new Rect(614,443,236,44),"TUTORIAL",()=>match.StartTraining(),true);
                break;
            case 2:
                if(arena && arena.Ready)
                {
                    Option(new Rect(84,120,128,130),"ECHO GROVE",()=>match.SelectArena(false),selected:!arena.Rooftop,card:0);
                    Option(new Rect(220,120,128,130),"SUNSET RELAY",()=>match.SelectArena(true),selected:arena.Rooftop,card:1);
                }
                if(SwapReady)
                    Option(new Rect(84,386,264,40),"CHOOSE FIGHTER",OpenFighterChooser);
                var brain=match.enemy ? match.enemy.GetComponent<BehaviorController>() : null;
                var selected=brain ? brain.Difficulty : OpponentDifficulty.Standard;
                for(int i=0;i<3;i++)
                {
                    var difficulty=(OpponentDifficulty)i;
                    Option(new Rect(382+164*i,115,154,40),difficulty.ToString().ToUpperInvariant(),
                        ()=>match.SelectDifficulty(difficulty),selected:selected==difficulty);
                }
                fullTracks=match.FullTracks.ToArray();
                for(int i=0;i<fullTracks.Length;i++)
                {
                    var track=fullTracks[i];
                    Option(new Rect(756,208+i*68,108,46),"FIGHT",()=>match.LaunchFullTrack(track),true);
                }
                Option(new Rect(84,436,154,42),"BACK",match.ReturnToTitle);
                break;
            case 5:
                if(SwapReady)
                {
                    Option(new Rect(108,105,356,306),"EMBER",()=>draftFighter=0,selected:draftFighter==0,card:2);
                    Option(new Rect(496,105,356,306),"FROST",()=>draftFighter=1,selected:draftFighter==1,card:3);
                    Option(new Rect(614,443,236,44),"CONFIRM",ConfirmFighter,true);
                }
                Option(new Rect(110,443,166,44),"BACK",CloseFighterChooser);
                // Keep Back before Confirm in traversal, regardless of availability.
                if(SwapReady) (options[2],options[3])=(options[3],options[2]);
                break;
            case 3:
                Option(new Rect(185,336,590,48),"REMATCH",match.ResetFight,true);
                Option(new Rect(185,398,290,42),"CHANGE SETUP",match.ReturnToTrackSelection);
                Option(new Rect(485,398,290,42),"TITLE",match.ReturnToTitle);
                break;
            case 4:
                Option(new Rect(185,267,590,48),"REPLAY TUTORIAL",match.ResetFight,true);
                Option(new Rect(185,338,590,48),"HOW TO PLAY",match.ReturnToGuide);
                break;
        }
        selectedIndex=Mathf.Clamp(selectedIndex,0,Mathf.Max(0,options.Count-1));
        return screen;
    }

    internal bool HandleMenuKey(KeyCode key,bool down)
    {
        RefreshMenuOptions();
        if(key==KeyCode.Return || key==KeyCode.KeypadEnter)
        {
            if(!down) { confirmHeld=false; return true; }
            if(confirmHeld) return true;
            confirmHeld=true;
            if(options.Count>0) options[selectedIndex].Action();
            return true;
        }
        if(!down || options.Count==0) return false;
        switch(key)
        {
            case KeyCode.UpArrow: case KeyCode.LeftArrow:
                selectedIndex=WrapSelection(selectedIndex,-1,options.Count); return true;
            case KeyCode.DownArrow: case KeyCode.RightArrow: case KeyCode.Tab:
                selectedIndex=WrapSelection(selectedIndex,1,options.Count); return true;
            case KeyCode.Escape:
                if(page==1) SetGuide(false);
                else if(page==5) CloseFighterChooser();
                else if(page==2 || page==3) match.ReturnToTitle();
                else if(page==4) match.ReturnToGuide();
                else return false;
                return true;
            default: return false;
        }
    }

    internal bool HandleMenuPointer(Vector2 point,EventType type)
    {
        RefreshMenuOptions();
        int index=options.FindIndex(o=>o.Bounds.Contains(point));
        if(type==EventType.MouseMove)
        {
            if(index>=0) selectedIndex=index;
            return false;
        }
        if(type==EventType.MouseDown)
        {
            pressedIndex=index;
            if(index>=0) selectedIndex=index;
            return index>=0;
        }
        if(type!=EventType.MouseUp) return false;
        bool activate=index>=0 && index==pressedIndex;
        bool consumed=pressedIndex>=0;
        pressedIndex=-1;
        if(activate) options[index].Action();
        return consumed;
    }

    void OpenFighterChooser()
    {
        if(!SwapReady) return;
        draftFighter=match.Swapped?1:0;
        showFighterChooser=true;
        page=-1;
    }

    void CloseFighterChooser() { showFighterChooser=false; page=-1; }
    void ConfirmFighter()
    {
        if(SwapReady && match.SelectFighters(draftFighter==1)) CloseFighterChooser();
    }

    void DrawCard(MenuOption option,bool focus)
    {
        var rect=option.Bounds;
        Color edge=option.Selected ? Mint : focus ? Gold : new Color32(67,84,101,255);
        Fill(new Rect(rect.x,rect.y+3,rect.width,rect.height),new Color32(6,13,24,255));
        Fill(rect,edge);
        Fill(new Rect(rect.x+3,rect.y+3,rect.width-6,rect.height-6),option.Selected?new Color32(28,66,70,255):Panel);
        if(option.Card<2)
        {
            arena.DrawMapPreview(new Rect(rect.x+5,rect.y+5,rect.width-10,91),option.Card==1);
            var old=small.alignment;
            small.alignment=TextAnchor.MiddleCenter;
            Label(new Rect(rect.x+4,rect.y+98,rect.width-8,27),option.Text,small,option.Selected?Mint:Color.white);
            small.alignment=old;
        }
        else
        {
            bool chosen=option.Selected;
            Label(new Rect(rect.x+15,rect.y+8,rect.width-30,30),chosen?"YOUR FIGHTER":"RIVAL",button,chosen?Mint:Gold);
            Fill(new Rect(rect.x+16,rect.y+42,rect.width-32,218),new Color32(14,24,38,255));
            Fill(new Rect(rect.x+16,rect.y+255,rect.width-32,3),chosen?Mint:Gold);
            hero.DrawFighterPreview(option.Card-2,new Rect(rect.x+16,rect.y+42,rect.width-32,213),option.Card==3);
            Label(new Rect(rect.x+10,rect.y+263,rect.width-20,35),option.Text,button,Color.white);
        }
        // Keyboard/pointer focus is independent of the committed/draft choice.
        if(focus) Fill(new Rect(rect.x+3,rect.y+3,rect.width-6,4),Gold);
    }

    void DrawOption(MenuOption option,int index)
    {
        var rect=option.Bounds;
        bool focus=selectedIndex==index;
        if(option.Card>=0) { DrawCard(option,focus); return; }
        Color accent=option.Primary || option.Selected ? Mint : Gold;
        if(!option.Quiet || focus)
        {
            Fill(new Rect(rect.x,rect.y+3,rect.width,rect.height),new Color32(6,13,24,255));
            Fill(rect,focus ? accent : option.Selected ? new Color32(33,82,83,255) :
                option.Primary ? new Color32(33,82,83,255) : Panel);
            Fill(new Rect(rect.x,rect.y,option.Selected?5:3,rect.height),accent);
        }
        Label(rect,option.Text,button,focus ? Ink : option.Quiet ? Gold : Color.white);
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
        Label(new Rect(379,14,93,25),clock.CurrentBeatIndex<0 ? "READY" :
            Mathf.RoundToInt(clock.CurrentSongData.bpm)+" BPM",small,Mint);
        Label(new Rect(474,14,102,25),GameManager.FormatElapsed(match.FightElapsedSeconds),button,Color.white);
        float valid=94*Mathf.Clamp01(player.inputLeadSeconds/interval);
        float perfect=94*Mathf.Clamp01(Fighter.PerfectWindow/interval);
        Fill(new Rect(386,42,188,10),Panel);
        Fill(new Rect(480-valid,42,2*valid,10),new Color32(28,111,96,255));
        Fill(new Rect(480-perfect,42,2*perfect,10),new Color32(163,115,42,255));
        Fill(new Rect(479,38,2,18),Color.white);
        float marker=precise ? 16 : ready ? 12 : 8;
        for(int sign=-1;sign<=1;sign+=2)
            Fill(new Rect(477+sign*distance*91,47-marker*.5f,6,marker),precise ? Gold : ready ? Mint : Color.white);
        DrawImpacts();
        if(!match.Coaching) return;
        string prompt=precise ? "TAP K   /   PERFECT" : ready ? (player.UnifiedAttack ? "TAP J   /   STRIKE     K   /   GUARD" : "J   /   STRIKE       K   /   GUARD") : "WAIT FOR THE BEAT";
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
                    Label(new Rect(376,14,208,25),"K.O.",button,Gold);
                    DrawImpacts();
                    Label(new Rect(376,39,208,20),GameManager.FormatElapsed(match.FightElapsedSeconds),button,Color.white);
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
            int screen=RefreshMenuOptions();
            if(screen==3 || screen==4) DrawResult();
            else if(screen==2) DrawTracks();
            else if(screen==5) DrawFighterChooser();
            else DrawTitle();
            for(int i=0;i<options.Count;i++) DrawOption(options[i],i);
            var e=Event.current;
            if(e.type==EventType.KeyDown || e.type==EventType.KeyUp)
            {
                if(HandleMenuKey(e.keyCode,e.type==EventType.KeyDown)) e.Use();
            }
            else if(e.type==EventType.MouseMove || (e.type==EventType.Repaint && e.mousePosition!=lastPointer))
                HandleMenuPointer(e.mousePosition,EventType.MouseMove);
            else if((e.type==EventType.MouseDown || e.type==EventType.MouseUp) && e.button==0 &&
                HandleMenuPointer(e.mousePosition,e.type)) e.Use();
        }
        finally { lastPointer=Event.current.mousePosition; GUI.matrix=before; GUI.depth=depth; }
    }

    void DrawTitle()
    {
        if(showGuide)
        {
            Fill(new Rect(82,34,796,470),Ink);
            Fill(new Rect(82,34,796,3),Gold);
            DrawGuide();
            return;
        }

        // Keep the existing pixel artwork and fighters, with room for the title.
        float t=PresentationSettings.ReducedEffects ? 0 : Time.unscaledTime;
        Fill(new Rect(0,0,960,540),Ink);
        GUI.BeginGroup(new Rect(0,0,960,540));
        if(arena) arena.DrawTitleForest(t);
        GUI.EndGroup();
        Fill(new Rect(0,0,960,540),new Color(.02f,.04f,.1f,.24f));
        for(int i=0;i<32;i++)
        {
            float a=i/31f;
            Fill(new Rect(i*16,0,16,540),new Color(.035f,.06f,.115f,1-a*a));
        }
        Fill(new Rect(0,425,960,115),Ink);
        Fill(new Rect(440,424,520,3),Gold);
        if(hero) hero.DrawTitleFighter(570,425,5,t,false);
        if(rival) rival.DrawTitleFighter(806,425,5,t,true);

        Label(new Rect(55,86,430,90),"BEAT",logo,Color.white);
        Label(new Rect(55,159,460,90),"BRAWLER",logo,Gold);
    }

    void DrawGuide()
    {
        Label(new Rect(110,55,740,46),"HOW TO PLAY",heading,Color.white);
        GuideRow(112,"A / D  or  arrows","Move through your rival to switch sides.");
        GuideRow(165,"SPACE","Jump to evade. Land before striking or guarding.");
        GuideRow(218,"J","Tap in green to strike. One recovery beat follows.");
        GuideRow(271,"K","Hold to guard. Tap in gold for a zero-damage perfect block.");
        GuideRow(324,"H","Hold through a beat; release in green within two beats. K cancels; two recovery beats.");
        GuideRow(377,"ESC","Pause, adjust settings, restart or leave the fight.");
    }

    void GuideRow(float y,string key,string description)
    {
        Fill(new Rect(110,y,740,45),Panel);
        Label(new Rect(125,y,188,45),key,button,Mint);
        Label(new Rect(318,y,516,45),description,body,Color.white);
    }

    void DrawTracks()
    {
        Fill(new Rect(54,36,852,468),Ink);
        Fill(new Rect(54,36,852,3),Gold);
        Label(new Rect(84,49,790,40),"FIGHT SETUP",heading,Color.white);
        Label(new Rect(84,92,264,26),"MAP",small,Mint);
        if(SwapReady)
        {
            Label(new Rect(84,260,264,26),"FIGHTERS",small,Mint);
            for(int i=0;i<2;i++)
            {
                float x=84+i*136;
                bool player=i==0;
                int skin=(match.Swapped?1:0)^i;
                Fill(new Rect(x,288,128,90),Panel);
                hero.DrawFighterPreview(skin,new Rect(x,289,128,64),!player);
                var old=small.alignment;
                small.alignment=TextAnchor.MiddleCenter;
                Label(new Rect(x,351,128,24),(player?"YOU: ":"AI: ")+hero.PreviewName(skin),small,player?Mint:Gold);
                small.alignment=old;
            }
        }
        Label(new Rect(382,92,482,26),"DIFFICULTY",small,Mint);
        Label(new Rect(382,178,482,26),"MUSIC",small,Mint);
        for(int i=0;i<fullTracks.Length;i++)
        {
            var track=fullTracks[i];
            float y=202+i*68;
            Fill(new Rect(382,y,482,58),Panel);
            trackTempos.TryGetValue(track,out string bpm);
            int secs=trackLoopSeconds.TryGetValue(track,out var duration)?duration:Mathf.RoundToInt(track.audioClip.length);
            Label(new Rect(398,y+3,348,26),track.songName,heading,Color.white);
            Label(new Rect(398,y+30,348,23),$"{bpm}   /   {secs/60}:{secs%60:00} LOOP",small,Gold);
        }
        if(fullTracks.Length==0)
            Label(new Rect(382,202,482,68),"No full tracks are available. Check the game assets.",body,Color.white);
    }

    void DrawFighterChooser()
    {
        Fill(new Rect(82,34,796,470),Ink);
        Fill(new Rect(82,34,796,3),Gold);
        Label(new Rect(110,51,740,45),"CHOOSE YOUR FIGHTER",heading,Color.white);
    }

    void DrawResult()
    {
        bool tutorial=match.Lesson!=null;
        if(tutorial)
        {
            Fill(new Rect(155,90,650,360),Ink);
            Fill(new Rect(155,90,650,3),Gold);
            Label(new Rect(185,120,590,65),"Tutorial complete!",heading,Mint);
            return;
        }

        Fill(new Rect(155,61,650,407),Ink);
        Fill(new Rect(155,61,650,3),Gold);
        int playerHp=match.player.health.currentHealth, rivalHp=match.enemy.health.currentHealth;
        bool playerWon=rivalHp==0 && playerHp>0, rivalWon=playerHp==0 && rivalHp>0;
        string winner=playerWon?"VICTORY":rivalWon?"DEFEAT":"DOUBLE K.O.";
        Label(new Rect(185,78,590,48),winner,heading,playerWon?Mint:Gold);
        Label(new Rect(185,125,590,30),"FIGHT DURATION   "+GameManager.FormatElapsed(match.FightElapsedSeconds),body,Color.white);
        for(int i=0;i<2;i++)
        {
            bool isPlayer=i==0;
            var fighter=isPlayer?match.player:match.enemy;
            var art=isPlayer?hero:rival;
            Color accent=isPlayer?Mint:Gold;
            float x=185+i*300;
            Fill(new Rect(x,166,290,152),Panel);
            Fill(new Rect(x,166,4,152),accent);
            Label(new Rect(x+12,174,270,26),(isPlayer?"YOU":"RIVAL")+"   /   "+art.FighterName.ToUpperInvariant(),small,accent);
            int skin=(match.Swapped?1:0)^i;
            if(art.HasReplacementArt) art.DrawFighterPreview(skin,new Rect(x+6,202,120,101),!isPlayer);
            Label(new Rect(x+136,222,140,35),$"{fighter.health.currentHealth} / {fighter.health.maxHealth}",body,Color.white);
            Label(new Rect(x+136,251,140,27),fighter.health.currentHealth==0?"K.O.":"HP",small,accent);
            Fill(new Rect(x+136,280,134,9),Ink);
            float fraction=LifeFraction(fighter.health.currentHealth,fighter.health.maxHealth);
            if(fraction>0) Fill(new Rect(x+136,280,134*fraction,9),accent);
        }
    }
}
