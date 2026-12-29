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
        internal System.Func<float> ReadSlider;
        internal System.Action<float> WriteSlider;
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
    private static readonly Color Edge = new Color32(65,91,109,255);
    private static readonly Color Muted = new Color32(179,198,210,255);
    private static readonly Color Deep = new Color32(9,17,29,255);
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
        if (!match.MenuVisible && !match.PauseVisible) { confirmHeld=false; page=-1; pressedIndex=-1; showFighterChooser=false; }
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
        logo = new GUIStyle(GUI.skin.label){fontSize=86,fontStyle=FontStyle.BoldAndItalic,alignment=TextAnchor.MiddleLeft,wordWrap=false};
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
        if(!match) return -1;
        if(match.PauseVisible) return 6;
        if(!match.MenuVisible) return -1;
        if(Visible(match.victoryPanel) || Visible(match.songPromptPanel)) return match.Lesson!=null ? 4 : 3;
        if(Visible(match.songMenuPanel)) return showFighterChooser ? 5 : 2;
        return showGuide ? 1 : 0;
    }

    void Option(Rect bounds,string text,System.Action action,bool primary=false,bool selected=false,bool quiet=false,int card=-1)
    {
        options.Add(new MenuOption{Bounds=bounds,Text=text,Action=action,Primary=primary,Selected=selected,Quiet=quiet,Card=card});
    }

    void Slider(Rect bounds,string text,System.Func<float> read,System.Action<float> write)
    {
        options.Add(new MenuOption{Bounds=bounds,Text=text,ReadSlider=read,WriteSlider=write});
    }

    static Rect SliderTrack(Rect r) => new Rect(r.x+154,r.y+17,r.width-216,10);
    void MoveSlider(MenuOption o,float x)
    {
        var track=SliderTrack(o.Bounds);
        o.WriteSlider(Mathf.Clamp01((x-track.x)/track.width));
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
                Option(new Rect(54,268,350,62),"PLAY",match.OnClickStartGame,true);
                Option(new Rect(54,343,350,52),"HOW TO PLAY",()=>SetGuide(true));
                Option(new Rect(54,416,142,37),"EXIT",match.QuitToDesktop,quiet:true);
                break;
            case 1:
                Option(new Rect(110,443,166,44),"BACK",()=>SetGuide(false));
                Option(new Rect(614,443,236,44),"TUTORIAL",()=>match.StartTraining(),true);
                break;
            case 2:
                if(arena && arena.Ready)
                {
                    Option(new Rect(62,119,166,132),"ECHO GROVE",()=>match.SelectArena(false),selected:!arena.Rooftop,card:0);
                    Option(new Rect(240,119,166,132),"SUNSET RELAY",()=>match.SelectArena(true),selected:arena.Rooftop,card:1);
                }
                if(SwapReady)
                    Option(new Rect(62,408,344,41),"CHOOSE FIGHTER",OpenFighterChooser);
                var brain=match.enemy ? match.enemy.GetComponent<BehaviorController>() : null;
                var selected=brain ? brain.Difficulty : OpponentDifficulty.Standard;
                for(int i=0;i<3;i++)
                {
                    var difficulty=(OpponentDifficulty)i;
                    Option(new Rect(438+150*i,119,141,42),difficulty.ToString().ToUpperInvariant(),
                        ()=>match.SelectDifficulty(difficulty),selected:selected==difficulty);
                }
                fullTracks=match.FullTracks.ToArray();
                for(int i=0;i<fullTracks.Length;i++)
                {
                    var track=fullTracks[i];
                    Option(new Rect(760,211+i*76,111,48),"FIGHT",()=>match.LaunchFullTrack(track),true);
                }
                Option(new Rect(62,463,144,38),"BACK",match.ReturnToTitle);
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
            case 6:
                Option(new Rect(234,100,492,45),"RESUME  [ESC]",match.ResumeFight,true);
                Slider(new Rect(234,164,492,38),"MUSIC",()=>PresentationSettings.Music,v=>PresentationSettings.Music=v);
                Slider(new Rect(234,210,492,38),"EFFECTS",()=>PresentationSettings.Effects,v=>PresentationSettings.Effects=v);
                Option(new Rect(234,258,492,38),"REDUCED MOTION & FLASHES   "+(PresentationSettings.ReducedEffects?"ON":"OFF"),()=>PresentationSettings.ReducedEffects=!PresentationSettings.ReducedEffects);
                Option(new Rect(234,304,492,38),"MATCH COACHING   "+(PresentationSettings.Coaching?"ON":"OFF"),()=>PresentationSettings.Coaching=!PresentationSettings.Coaching);
                if(match.Lesson==null)
                    Option(new Rect(234,370,492,37),"NEXT FIGHT: "+(match.ExperimentalAttackNextRound?"J TAP / HOLD [TEST]":"J + H [DEFAULT]"),()=>match.SetExperimentalAttackControls(!match.ExperimentalAttackNextRound));
                Option(new Rect(234,446,240,42),"RESTART",match.ResetFight);
                Option(new Rect(486,446,240,42),match.Lesson!=null?"HOW TO PLAY":"CHANGE SETUP",match.ReturnToTrackSelection);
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
            if(options.Count>0) options[selectedIndex].Action?.Invoke();
            return true;
        }
        if(!down || options.Count==0) return false;
        var focused=options[selectedIndex];
        if(focused.ReadSlider!=null && (key==KeyCode.LeftArrow || key==KeyCode.RightArrow))
        {
            focused.WriteSlider(Mathf.Clamp01(focused.ReadSlider()+(key==KeyCode.LeftArrow?-.05f:.05f)));
            return true;
        }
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
            if(index>=0)
            {
                selectedIndex=index;
                if(options[index].ReadSlider!=null && point.x>=SliderTrack(options[index].Bounds).x-8)
                    MoveSlider(options[index],point.x);
            }
            return index>=0;
        }
        if(type==EventType.MouseDrag && pressedIndex>=0 && pressedIndex<options.Count && options[pressedIndex].ReadSlider!=null)
        {
            MoveSlider(options[pressedIndex],point.x);
            return true;
        }
        if(type!=EventType.MouseUp) return false;
        bool activate=index>=0 && index==pressedIndex;
        bool consumed=pressedIndex>=0;
        pressedIndex=-1;
        if(activate) options[index].Action?.Invoke();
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
        Surface(rect,edge);
        Surface(new Rect(rect.x+3,rect.y+3,rect.width-6,rect.height-6),option.Selected?new Color32(28,66,70,255):Panel);
        if(option.Card<2)
        {
            arena.DrawMapPreview(new Rect(rect.x+5,rect.y+5,rect.width-10,93),option.Card==1);
            if(option.Selected)
            {
                Surface(new Rect(rect.x+rect.width-92,rect.y+10,82,21),Deep);
                Label(new Rect(rect.x+rect.width-92,rect.y+10,82,21),"SELECTED",new GUIStyle(button){fontSize=12},Mint);
            }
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

    static Rect Inset(Rect r,float n) => new Rect(r.x+n,r.y+n,r.width-2*n,r.height-2*n);
    static void Surface(Rect r,Color color)
    {
        float cut=Mathf.Min(8,Mathf.Min(r.width,r.height)*.2f);
        Fill(new Rect(r.x+cut,r.y,r.width-2*cut,cut*.5f+.6f),color);
        Fill(new Rect(r.x+cut*.5f,r.y+cut*.5f,r.width-cut,cut*.5f+.6f),color);
        Fill(new Rect(r.x,r.y+cut,r.width,r.height-2*cut+.6f),color);
        Fill(new Rect(r.x+cut*.5f,r.yMax-cut,r.width-cut,cut*.5f+.6f),color);
        Fill(new Rect(r.x+cut,r.yMax-cut*.5f,r.width-2*cut,cut*.5f),color);
    }
    static void Frame(Rect r,Color accent)
    {
        Surface(new Rect(r.x+3,r.y+7,r.width,r.height),new Color(.015f,.025f,.045f,.9f));
        Surface(r,new Color32(44,65,82,255));
        Surface(Inset(r,1),new Color32(12,22,35,255));
        Fill(new Rect(r.x+17,r.y+10,42,3),accent);
    }
    void DrawSlider(MenuOption o,bool focus)
    {
        var r=o.Bounds;
        Surface(r,focus?Gold:Edge);
        Surface(Inset(r,2),Panel);
        Label(new Rect(r.x+12,r.y,140,r.height),o.Text,small,Color.white);
        var track=SliderTrack(r);
        float v=Mathf.Clamp01(o.ReadSlider());
        Fill(track,Deep);
        if(v>0) Fill(new Rect(track.x,track.y,track.width*v,track.height),Mint);
        Fill(new Rect(track.x+track.width*v-3,track.y-4,6,18),Color.white);
        Label(new Rect(r.xMax-55,r.y,50,r.height),Mathf.RoundToInt(v*100)+"%",button,Color.white);
    }

    void DrawOption(MenuOption option,int index)
    {
        var rect=option.Bounds;
        bool focus=selectedIndex==index;
        if(option.Card>=0) { DrawCard(option,focus); return; }
        if(option.ReadSlider!=null) { DrawSlider(option,focus); return; }
        bool titleAction=page==0;
        Color face=option.Primary?new Color32(246,184,91,255):option.Selected?new Color32(27,77,77,255):new Color32(27,43,59,255);
        Color border=focus?Color.white:option.Primary?Gold:option.Selected?Mint:new Color32(58,82,100,255);
        Surface(new Rect(rect.x,rect.y+4,rect.width,rect.height),Deep);
        Surface(rect,border);
        Surface(Inset(rect,focus?2:1),face);
        // A dimensional inset highlight, not a second outline.
        if(rect.width>28) Fill(new Rect(rect.x+10,rect.y+3,rect.width-20,2),new Color(1,1,1,.16f));
        if(pressedIndex==index) Surface(Inset(rect,3),new Color(0,0,0,.22f));
        Color ink=option.Primary?Deep:option.Quiet?Muted:Color.white;
        if(titleAction && !option.Quiet)
        {
            var left=new GUIStyle(button){alignment=TextAnchor.MiddleLeft,fontSize=option.Primary?24:20};
            Label(new Rect(rect.x+22,rect.y,rect.width-66,rect.height),option.Text,left,ink);
            Label(new Rect(rect.xMax-46,rect.y,36,rect.height),">",new GUIStyle(button){fontSize=24},ink);
        }
        else Label(rect,option.Text,button,ink);
        if(option.Selected) Fill(new Rect(rect.xMax-12,rect.center.y-4,5,8),Mint);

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

    static void DrawRhythmMeter(Rect r,float interval,float lead,float perfectWindow,float distance,bool ready,bool precise)
    {
        float half=r.width*.5f;
        float valid=half*Mathf.Clamp01(lead/interval);
        float perfect=half*Mathf.Clamp01(perfectWindow/interval);
        Fill(r,Deep);
        Fill(new Rect(r.center.x-valid,r.y,2*valid,r.height),new Color32(28,111,96,255));
        Fill(new Rect(r.center.x-perfect,r.y,2*perfect,r.height),new Color32(163,115,42,255));
        Fill(new Rect(r.center.x-1,r.y-4,2,r.height+8),Color.white);
        float marker=precise?16:ready?12:8;
        for(int sign=-1;sign<=1;sign+=2)
            Fill(new Rect(r.center.x-3+sign*distance*(half-3),r.center.y-marker*.5f,6,marker),precise?Gold:ready?Mint:Color.white);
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
        DrawRhythmMeter(new Rect(386,42,188,10),interval,player.inputLeadSeconds,Fighter.PerfectWindow,distance,ready,precise);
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
        if(!match || !(match.PauseVisible || Visible(match.startMenuPanel) || Visible(match.songMenuPanel) ||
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
            else if(screen==6) DrawPaused();
            else DrawTitle();
            for(int i=0;i<options.Count;i++) DrawOption(options[i],i);
            var e=Event.current;
            if(e.type==EventType.KeyDown || e.type==EventType.KeyUp)
            {
                if(HandleMenuKey(e.keyCode,e.type==EventType.KeyDown)) e.Use();
            }
            else if(e.type==EventType.MouseMove || (e.type==EventType.Repaint && e.mousePosition!=lastPointer))
                HandleMenuPointer(e.mousePosition,EventType.MouseMove);
            else if((e.type==EventType.MouseDown || e.type==EventType.MouseUp || e.type==EventType.MouseDrag) && e.button==0 &&
                HandleMenuPointer(e.mousePosition,e.type)) e.Use();
        }
        finally { lastPointer=Event.current.mousePosition; GUI.matrix=before; GUI.depth=depth; }
    }

    internal float TitleGroundY => 540*(arena ? arena.MenuGroundFraction(Camera.main) : .825f);

    void DrawTitle()
    {
        if(showGuide)
        {
            Frame(new Rect(64,24,832,492),Gold);
            DrawGuide();
            return;
        }

        // Render the selected stage's own foreground and align both idle poses
        // to the exact projected world-floor top, with no opaque display plinth.
        float t=PresentationSettings.ReducedEffects ? 0 : Time.unscaledTime;
        Fill(new Rect(0,0,960,540),Deep);
        float ground=TitleGroundY;
        if(arena) arena.DrawTitleArena(new Rect(0,0,960,540),t,Camera.main);
        Fill(new Rect(0,0,960,ground),new Color(.025f,.045f,.09f,.17f));
        // Keep the scene visible under a left-only readability gradient.
        for(int i=0;i<36;i++)
        {
            float a=i/35f;
            Fill(new Rect(i*14,0,14,540),new Color(.035f,.06f,.10f,1-a*a));
        }
        // Small contact shadows sit immediately above the actual textured ground.
        foreach(float x in new[]{590f,808f})
        {
            Surface(new Rect(x-45,ground-3,90,8),new Color(.02f,.025f,.03f,.45f));
        }
        if(hero) hero.DrawTitleFighter(590,ground,4.45f,t,false);
        if(rival) rival.DrawTitleFighter(808,ground,4.45f,t,true);
        Label(new Rect(48,70,422,98),"BEAT",logo,Color.white);
        var compact=new GUIStyle(logo){fontSize=65};
        var priorTint=GUI.color;
        GUI.color=Gold;
        Label(new Rect(48,145,435,86),"BRAWLER",compact,Color.white);
        GUI.color=priorTint;
        Fill(new Rect(54,240,78,4),Mint);
    }

    void DrawGuide()
    {
        Label(new Rect(92,38,776,40),"HOW TO PLAY",heading,Color.white);
        Label(new Rect(92,79,776,30),"Listen to the beat or watch the two markers meet. Time your attacks and blocks just before impact.",body,Color.white);
        string[] labels={"WAIT","STRIKE / GUARD","PERFECT BLOCK"};
        float[] distances={.78f,.25f,.08f};
        for(int i=0;i<3;i++)
        {
            float x=92+i*262;
            Surface(new Rect(x,116,252,60),Panel);
            Label(new Rect(x,119,252,23),labels[i],button,i==0?Muted:i==1?Mint:Gold);
            DrawRhythmMeter(new Rect(x+22,151,208,10),.6f,.2f,Fighter.PerfectWindow,distances[i],i>0,i==2);
        }
        Label(new Rect(92,180,776,45),"Green: queue a strike or guard for the next beat. Gold: a fresh K press blocks all damage. Holding K reduces damage; mashing attacks cannot skip recovery.",body,Color.white);
        GuideRow(92,232,"A / D","Move freely (or use arrows). Cross your rival.");
        GuideRow(488,232,"SPACE","Jump; land before attacking or guarding.");
        GuideRow(92,294,"J","Tap in green. Recover for one beat.");
        GuideRow(488,294,"K","Hold to guard; tap in gold for a perfect block.");
        GuideRow(92,356,"H","Hold through a beat; release in green within two beats. K cancels. Recover two beats.");
        GuideRow(488,356,"ESC","Pause, adjust settings, restart or leave.");
    }

    void GuideRow(float x,float y,string key,string description)
    {
        Surface(new Rect(x,y,380,54),Panel);
        Surface(new Rect(x+7,y+7,77,40),Deep);
        Label(new Rect(x+7,y+7,77,40),key,button,Mint);
        Label(new Rect(x+93,y+2,278,50),description,small,Color.white);
    }

    void DrawPaused()
    {
        Frame(new Rect(204,34,552,468),Mint);
        Label(new Rect(234,47,492,44),"PAUSED",heading,Color.white);
        if(match.Lesson==null)
        {
            var controller=(PlayerController)match.player;
            Label(new Rect(234,344,492,24),"Controls now: "+(controller.UnifiedAttack?"J tap / hold":"J + H")+"  /  Restart to apply",small,Muted);
            if(match.ExperimentalAttackNextRound || controller.UnifiedAttack)
                Label(new Rect(234,411,492,26),"Tap in green; hold through the beat; release in green.",small,Mint);
        }
    }

    void DrawTracks()
    {
        Frame(new Rect(34,26,892,488),Mint);
        Fill(new Rect(422,96,1,394),Edge);
        Label(new Rect(62,45,817,42),"FIGHT SETUP",heading,Color.white);
        Label(new Rect(62,91,344,26),"MAP",small,Mint);
        if(SwapReady)
        {
            Label(new Rect(62,267,344,26),"FIGHTERS",small,Mint);
            for(int i=0;i<2;i++)
            {
                float x=62+i*178;
                bool player=i==0;
                int skin=(match.Swapped?1:0)^i;
                Surface(new Rect(x,295,166,104),Edge);
                Surface(new Rect(x+1,296,164,102),Panel);
                hero.DrawFighterPreview(skin,new Rect(x,298,166,74),!player);
                var old=small.alignment;
                small.alignment=TextAnchor.MiddleCenter;
                Label(new Rect(x,373,166,24),(player?"YOU: ":"AI: ")+hero.PreviewName(skin),small,player?Mint:Gold);
                small.alignment=old;
            }
        }
        Label(new Rect(438,91,441,26),"DIFFICULTY",small,Mint);
        Label(new Rect(438,178,441,26),"MUSIC",small,Mint);
        for(int i=0;i<fullTracks.Length;i++)
        {
            var track=fullTracks[i];
            float y=205+i*76;
            Surface(new Rect(438,y,441,61),Edge);
            Surface(new Rect(439,y+1,439,59),Panel);
            trackTempos.TryGetValue(track,out string bpm);
            int secs=trackLoopSeconds.TryGetValue(track,out var duration)?duration:Mathf.RoundToInt(track.audioClip.length);
            Label(new Rect(453,y+3,300,26),track.songName,new GUIStyle(heading){fontSize=21},Color.white);
            Label(new Rect(453,y+30,300,23),$"{bpm}   /   {secs/60}:{secs%60:00} LOOP",small,Gold);
        }
        if(fullTracks.Length==0)
            Label(new Rect(438,205,441,68),"No full tracks are available. Check the game assets.",body,Color.white);
    }

    void DrawFighterChooser()
    {
        Frame(new Rect(82,34,796,470),Mint);
        Label(new Rect(110,51,740,45),"CHOOSE YOUR FIGHTER",heading,Color.white);
    }

    void DrawResult()
    {
        bool tutorial=match.Lesson!=null;
        if(tutorial)
        {
            Frame(new Rect(155,90,650,360),Mint);
            Label(new Rect(185,120,590,65),"TUTORIAL COMPLETE",heading,Mint);
            Label(new Rect(185,190,590,42),"Ready for a full fight? Return to How to Play or replay the lesson.",body,Muted);
            return;
        }

        Frame(new Rect(155,61,650,407),Mint);
        int playerHp=match.player.health.currentHealth, rivalHp=match.enemy.health.currentHealth;
        bool playerWon=rivalHp==0 && playerHp>0, rivalWon=playerHp==0 && rivalHp>0;
        string winner=playerWon?"VICTORY":rivalWon?"DEFEAT":"DOUBLE K.O.";
        Label(new Rect(185,78,590,48),winner,new GUIStyle(heading){fontSize=38},playerWon?Mint:Gold);
        Label(new Rect(185,125,590,30),"FIGHT DURATION   "+GameManager.FormatElapsed(match.FightElapsedSeconds),body,Color.white);
        for(int i=0;i<2;i++)
        {
            bool isPlayer=i==0;
            var fighter=isPlayer?match.player:match.enemy;
            var art=isPlayer?hero:rival;
            Color accent=isPlayer?Mint:Gold;
            float x=185+i*300;
            Surface(new Rect(x,166,290,152),Edge);
            Surface(new Rect(x+1,167,288,150),Panel);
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
