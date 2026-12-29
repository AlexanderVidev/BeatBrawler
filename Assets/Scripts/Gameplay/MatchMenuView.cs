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
            string number=ImpactNumber(m.Amount);
            Color tone=m.Perfect ? Gold : m.Guarded ? Mint : Paper;
            // No hit/block/role captions. A legible isolated number follows its recipient.
            // Outline offset remains fixed when reduced motion is enabled.
            for(int dx=-2;dx<=2;dx+=4)
                for(int dy=-2;dy<=2;dy+=4)
                    Label(new Rect(rect.x+dx,rect.y+dy,rect.width,rect.height),number,impactNumber,Deep);
            Label(rect,number,impactNumber,tone);

        }
    }
    internal static string ImpactNumber(int damage) => damage<=0 ? "0" : "-"+damage;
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
    private GUIStyle logo, heading, body, small, button, impactNumber;
    private readonly List<(CanvasGroup group, float alpha, bool interactable, bool blocks)> legacy = new();
    private readonly List<(CanvasGroup group, float alpha)> healthGroups = new();
    private readonly Dictionary<SongChoice,string> trackTempos = new();
    private readonly Dictionary<SongChoice,int> trackLoopSeconds=new();
    private static readonly Color Ink = new Color32(23,22,33,255);
    private static readonly Color Panel = new Color32(37,36,52,255);
    private static readonly Color Mint = new Color32(105,255,220,255);
    private static readonly Color Edge = new Color32(77,75,97,255);
    private static readonly Color Muted = new Color32(186,185,203,255);
    private static readonly Color Deep = new Color32(13,12,21,255);
    private static readonly Color Paper = new Color32(248,243,231,255);
    private static readonly Color Violet = new Color32(184,166,255,255);
    private static readonly Color Coral = new Color32(255,131,133,255);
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
        logo = new GUIStyle(GUI.skin.label){fontSize=89,fontStyle=FontStyle.Bold,alignment=TextAnchor.MiddleLeft,wordWrap=false};
        heading = new GUIStyle(GUI.skin.label){fontSize=30,fontStyle=FontStyle.Bold,alignment=TextAnchor.MiddleLeft};
        body = new GUIStyle(GUI.skin.label){fontSize=17,wordWrap=true,alignment=TextAnchor.MiddleLeft};
        small = new GUIStyle(body){fontSize=14};
        button = new GUIStyle(GUI.skin.label){wordWrap=false,fontSize=17,fontStyle=FontStyle.Bold,alignment=TextAnchor.MiddleCenter};
        impactNumber=new GUIStyle(button){fontSize=29};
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
        var previous=GUI.contentColor;
        style.normal.textColor=Color.white;
        GUI.contentColor=color;
        GUI.Label(rect,text,style);
        GUI.contentColor=previous;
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
                Option(new Rect(57,279,300,58),"PLAY",match.OnClickStartGame,true);
                Option(new Rect(57,351,198,43),"HOW TO PLAY",()=>SetGuide(true));
                Option(new Rect(266,351,91,43),"EXIT",match.QuitToDesktop,quiet:true);
                break;
            case 1:
                Option(new Rect(92,446,142,44),"BACK",()=>SetGuide(false));
                Option(new Rect(650,446,218,44),"TUTORIAL",()=>match.StartTraining(),true);
                break;
            case 2:
                if(arena && arena.Ready)
                {
                    Option(new Rect(52,138,198,132),"ECHO GROVE",()=>match.SelectArena(false),selected:!arena.Rooftop,card:0);
                    Option(new Rect(262,138,198,132),"SUNSET RELAY",()=>match.SelectArena(true),selected:arena.Rooftop,card:1);
                }
                if(SwapReady)
                    Option(new Rect(500,282,408,39),"CHOOSE FIGHTER",OpenFighterChooser);
                var brain=match.enemy ? match.enemy.GetComponent<BehaviorController>() : null;
                var selected=brain ? brain.Difficulty : OpponentDifficulty.Standard;
                for(int i=0;i<3;i++)
                {
                    var difficulty=(OpponentDifficulty)i;
                    Option(new Rect(546+120*i,52,114,37),difficulty.ToString().ToUpperInvariant(),
                        ()=>match.SelectDifficulty(difficulty),selected:selected==difficulty);
                }
                fullTracks=match.FullTracks.ToArray();
                for(int i=0;i<fullTracks.Length;i++)
                {
                    var track=fullTracks[i];
                    Option(new Rect(64+i*292,413,248,40),"FIGHT",()=>match.LaunchFullTrack(track),true);
                }
                Option(new Rect(52,475,132,35),"BACK",match.ReturnToTitle);
                break;
            case 5:
                if(SwapReady)
                {
                    Option(new Rect(108,107,356,306),"EMBER",()=>draftFighter=0,selected:draftFighter==0,card:2);
                    Option(new Rect(496,107,356,306),"FROST",()=>draftFighter=1,selected:draftFighter==1,card:3);
                    Option(new Rect(650,446,218,44),"CONFIRM",ConfirmFighter,true);
                }
                Option(new Rect(92,446,142,44),"BACK",CloseFighterChooser);
                // Keep Back before Confirm in traversal, regardless of availability.
                if(SwapReady) (options[2],options[3])=(options[3],options[2]);
                break;
            case 3:
                Option(new Rect(260,360,440,52),"REMATCH",match.ResetFight,true);
                Option(new Rect(260,424,214,42),"CHANGE SETUP",match.ReturnToTrackSelection);
                Option(new Rect(486,424,214,42),"TITLE",match.ReturnToTitle);
                break;
            case 6:
                Option(new Rect(258,104,444,46),"RESUME  [ESC]",match.ResumeFight,true);
                Slider(new Rect(258,166,444,38),"MUSIC",()=>PresentationSettings.Music,v=>PresentationSettings.Music=v);
                Slider(new Rect(258,210,444,38),"EFFECTS",()=>PresentationSettings.Effects,v=>PresentationSettings.Effects=v);
                Option(new Rect(258,258,444,38),"REDUCED MOTION & FLASHES   "+(PresentationSettings.ReducedEffects?"ON":"OFF"),()=>PresentationSettings.ReducedEffects=!PresentationSettings.ReducedEffects);
                Option(new Rect(258,304,444,38),"MATCH COACHING   "+(PresentationSettings.Coaching?"ON":"OFF"),()=>PresentationSettings.Coaching=!PresentationSettings.Coaching);
                if(match.Lesson==null)
                    Option(new Rect(258,370,444,37),"NEXT FIGHT: "+(match.ExperimentalAttackNextRound?"J TAP / HOLD [TEST]":"J + H [DEFAULT]"),()=>match.SetExperimentalAttackControls(!match.ExperimentalAttackNextRound));
                Option(new Rect(258,446,216,42),"RESTART",match.ResetFight);
                Option(new Rect(486,446,216,42),match.Lesson!=null?"HOW TO PLAY":"CHANGE SETUP",match.ReturnToTrackSelection);
                break;
            case 4:
                Option(new Rect(260,267,440,50),"REPLAY TUTORIAL",match.ResetFight,true);
                Option(new Rect(260,333,440,46),"HOW TO PLAY",match.ReturnToGuide);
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
        var r=option.Bounds;
        Round(r,option.Selected?new Color32(62,53,87,255):Panel,17);
        if(option.Card<2)
        {
            arena.DrawMapPreview(new Rect(r.x+7,r.y+7,r.width-14,88),option.Card==1);
            Label(new Rect(r.x+12,r.y+98,r.width-24,27),option.Text,small,Paper);
            if(option.Selected)
            {
                Round(new Rect(r.xMax-78,r.y+13,64,19),Violet,9);
                Label(new Rect(r.xMax-78,r.y+13,64,19),"SELECTED",new GUIStyle(button){fontSize=10},Deep);
            }
        }
        else
        {
            bool chosen=option.Selected;
            Label(new Rect(r.x+16,r.y+9,r.width-32,28),chosen?"YOUR FIGHTER":"RIVAL",button,chosen?Violet:Muted);
            Round(new Rect(r.x+12,r.y+40,r.width-24,222),Deep,12);
            hero.DrawFighterPreview(option.Card-2,new Rect(r.x+22,r.y+44,r.width-44,212),option.Card==3);
            Label(new Rect(r.x+10,r.y+264,r.width-20,35),option.Text,new GUIStyle(button){fontSize=23},Paper);
        }
        if(option.Selected || focus) Round(r,focus?Paper:Violet,17,focus?2:1.5f);
    }

    static Rect Inset(Rect r,float n) => new Rect(r.x+n,r.y+n,r.width-2*n,r.height-2*n);
    static void Round(Rect r,Color color,float radius=12,float border=0)
    {
        if(r.width<=0 || r.height<=0) return;
        radius=Mathf.Min(radius,Mathf.Min(r.width,r.height)*.5f);
        GUI.DrawTexture(r,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,color,border,radius);
    }
    static void Surface(Rect r,Color color) => Round(r,color,13);
    static void Frame(Rect r,Color accent)
    {
        Round(new Rect(r.x,r.y+8,r.width,r.height),new Color(.035f,.025f,.055f,.55f),26);
        Round(r,Ink,26);
    }
    void DrawSlider(MenuOption o,bool focus)
    {
        var r=o.Bounds;
        if(focus) Round(r,Violet,19,2);
        Label(new Rect(r.x+12,r.y,140,r.height),o.Text,small,Paper);
        var track=SliderTrack(r);
        float v=Mathf.Clamp01(o.ReadSlider());
        Round(track,Edge,5);
        if(v>0) Round(new Rect(track.x,track.y,track.width*v,track.height),Violet,5);
        Round(new Rect(track.x+track.width*v-7,track.center.y-7,14,14),Paper,7);
        Label(new Rect(r.xMax-55,r.y,50,r.height),Mathf.RoundToInt(v*100)+"%",button,Paper);
    }
    void DrawOption(MenuOption option,int index)
    {
        var r=option.Bounds;
        bool focus=selectedIndex==index;
        if(option.Card>=0) { DrawCard(option,focus); return; }
        if(option.ReadSlider!=null) { DrawSlider(option,focus); return; }
        bool primary=option.Primary;
        bool chosen=option.Selected;
        float radius=r.height*.5f;
        if(primary || chosen)
        {
            Round(r,primary?Paper:Violet,radius);
            if(focus) Round(Inset(r,3),Deep,radius,1.5f);
        }
        else
        {
            if(focus) Round(r,Panel,radius);
            if(!option.Quiet || focus) Round(r,focus?Violet:Edge,radius,focus?2:1);
        }
        if(pressedIndex==index) Round(Inset(r,3),new Color(0,0,0,.18f),radius);
        var tone=primary||chosen?Deep:focus?Paper:option.Quiet?Muted:Paper;
        if(page==0 && primary)
        {
            var left=new GUIStyle(button){fontSize=22,alignment=TextAnchor.MiddleLeft};
            Label(new Rect(r.x+25,r.y,r.width-86,r.height),option.Text,left,tone);
            Round(new Rect(r.xMax-48,r.center.y-19,38,38),Deep,19);
            Label(new Rect(r.xMax-48,r.center.y-19,38,38),">",new GUIStyle(button){fontSize=22},Paper);
        }
        else Label(r,option.Text,button,tone);
    }

    internal bool HudVisible => match && !match.MenuVisible && AudioSync.Instance &&
        AudioSync.Instance.IsPlaying && !AudioSync.Instance.IsPaused;

    internal static float LifeFraction(int hp,int maximum) =>
        maximum>0 ? Mathf.Clamp01((float)hp/maximum) : 0;

    internal static Rect LifeFill(Rect rail,float fraction,bool right)
    {
        float width=rail.width*Mathf.Clamp01(fraction);
        return new Rect(right?rail.xMax-width:rail.x,rail.y,width,rail.height);
    }
    void Life(Fighter fighter,CombatView view,bool right)
    {
        var hp=fighter.health;
        float fraction=LifeFraction(hp.currentHealth,hp.maxHealth);
        float x=right ? 610 : 20;
        Color accent=right ? Coral : Violet;
        Color paint=fraction<=.2f ? Coral : accent;
        Round(new Rect(x,12,330,64),new Color(.045f,.04f,.075f,.93f),13);
        string name=view && view.HasReplacementArt ? view.FighterName.ToUpperInvariant() : "";
        int skin=(match.Swapped?1:0)^(right?1:0);
        float picX=right?x+282:x+4;
        if(view && view.HasReplacementArt) view.DrawFighterPreview(skin,new Rect(picX,16,44,53),right);
        float tx=right?x+12:x+54;
        var left=new GUIStyle(small){fontStyle=FontStyle.Bold};
        Label(new Rect(tx,14,165,21),(right?"RIVAL":"YOU")+"  /  "+name,left,accent);
        var rightAlign=new GUIStyle(button){alignment=TextAnchor.MiddleRight,fontSize=18};
        Label(new Rect(tx+160,13,102,23),$"{hp.currentHealth}/{hp.maxHealth}",rightAlign,Paper);
        var rail=new Rect(tx,43,262,21);
        Round(rail,new Color32(58,55,74,255),10);
        var fill=LifeFill(rail,fraction,right);
        if(fill.width>0) Round(fill,paint,10);
    }

    internal static float BeatMarkerX(Rect rail,float distance) => Mathf.Lerp(rail.xMax,rail.xMin,Mathf.Clamp01(distance));
    internal static float TimingZoneWidth(float width,float interval,float window) => width*Mathf.Clamp01(window/Mathf.Max(.001f,interval));
    static void DrawRhythmMeter(Rect r,float interval,float lead,float perfectWindow,float distance,bool ready,bool precise)
    {
        var rail=new Rect(r.x+6,r.center.y-4,r.width-12,8);
        float valid=TimingZoneWidth(rail.width,interval,lead);
        float perfect=TimingZoneWidth(rail.width,interval,perfectWindow);
        Round(rail,Edge,4);
        Round(new Rect(rail.xMax-valid,rail.y,valid,rail.height),new Color32(55,167,124,255),4);
        Round(new Rect(rail.xMax-perfect,rail.y,perfect,rail.height),Gold,4);
        float x=BeatMarkerX(rail,distance);
        // Shape, color and position encode the timing state; the real clock drives all three.
        Color marker=precise?Gold:ready?Mint:Paper;
        Round(new Rect(rail.xMax-7,r.center.y-7,14,14),Paper,7,2);
        Round(new Rect(x-4,r.center.y-7,8,14),marker,4);
        if(precise) Round(new Rect(x-7,r.center.y-10,14,20),Gold,7,1.5f);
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
        Round(new Rect(365,12,230,64),Deep,14);
        Label(new Rect(373,14,90,25),clock.CurrentBeatIndex<0 ? "READY" :
            Mathf.RoundToInt(clock.CurrentSongData.bpm)+" BPM",small,Muted);
        Label(new Rect(468,13,116,27),GameManager.FormatElapsed(match.FightElapsedSeconds),new GUIStyle(button){fontSize=22},Paper);
        DrawRhythmMeter(new Rect(377,42,206,23),interval,player.inputLeadSeconds,Fighter.PerfectWindow,distance,ready,precise);
        DrawImpacts();
        if(!match.Coaching) return;
        string prompt=precise ? "TAP K   /   PERFECT" : ready ? (player.UnifiedAttack ? "TAP J   /   STRIKE     K   /   GUARD" : "J   /   STRIKE       K   /   GUARD") : "WAIT FOR THE BEAT";
        if(player.QueuedAction!=CombatAction.Idle)
            prompt=player.QueuedAction==CombatAction.Attack ? "STRIKE QUEUED" : "GUARD QUEUED";
        Round(new Rect(328,494,304,30),Deep,15);
        Label(new Rect(328,494,304,30),prompt,button,precise ? Gold : Mint);
        var lesson=match.Lesson;
        if(lesson==null) return;
        bool reachable=match.LessonInRange;
        Round(new Rect(90,82,780,36),Deep,18);
        Label(new Rect(98,82,72,36),Mathf.Min((int)lesson.Current+1,(int)TrainingLesson.Step.Complete)+" / "+(int)TrainingLesson.Step.Complete,button,Gold);
        Label(new Rect(174,82,690,36),lesson.Hint(clock.CurrentBeatIndex,reachable),body,Color.white);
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
                    Round(new Rect(365,12,230,64),Deep,14);
                    Label(new Rect(365,14,230,32),"K.O.",new GUIStyle(button){fontSize=25},Gold);
                    DrawImpacts();
                    Label(new Rect(365,46,230,24),GameManager.FormatElapsed(match.FightElapsedSeconds),button,Color.white);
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
        Label(new Rect(50,78,430,101),"BEAT",logo,Paper);
        Label(new Rect(52,159,445,86),"BRAWLER",new GUIStyle(logo){fontSize=62},Paper);
        Round(new Rect(57,247,104,5),Violet,2.5f);

    }

    void DrawGuide()
    {
        Label(new Rect(92,38,776,40),"HOW TO PLAY",heading,Color.white);
        Label(new Rect(92,79,776,30),"Listen for the beat. Press when the marker reaches green or gold.",body,Color.white);
        string[] labels={"WAIT","STRIKE / GUARD","PERFECT BLOCK"};
        float[] distances={.78f,.25f,.08f};
        for(int i=0;i<3;i++)
        {
            float x=92+i*262;
            Surface(new Rect(x,116,252,60),Panel);
            Label(new Rect(x,119,252,23),labels[i],button,i==0?Muted:i==1?Mint:Gold);
            DrawRhythmMeter(new Rect(x+22,145,208,22),.6f,.2f,Fighter.PerfectWindow,distances[i],i>0,i==2);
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
        Round(new Rect(x+7,y+7,77,40),Deep,20);
        Label(new Rect(x+7,y+7,77,40),key,button,Violet);
        Label(new Rect(x+93,y+2,278,50),description,small,Color.white);
    }

    void DrawPaused()
    {
        Frame(new Rect(224,34,512,468),Violet);
        Label(new Rect(258,48,444,44),"PAUSED",new GUIStyle(heading){alignment=TextAnchor.MiddleCenter,fontSize=35},Paper);
        if(match.Lesson==null)
        {
            var controller=(PlayerController)match.player;
            Label(new Rect(258,344,444,24),"Controls now: "+(controller.UnifiedAttack?"J tap / hold":"J + H")+"  /  Restart to apply",small,Muted);
            if(match.ExperimentalAttackNextRound || controller.UnifiedAttack)
                Label(new Rect(258,411,444,26),"Tap in green; hold through the beat; release in green.",small,Mint);
        }
    }

    void DrawTracks()
    {
        Frame(new Rect(28,24,904,494),Violet);
        Label(new Rect(52,42,440,48),"FIGHT SETUP",heading,Paper);
        Label(new Rect(546,31,362,19),"DIFFICULTY",small,Muted);
        Label(new Rect(52,107,408,25),"MAP",small,Muted);
        Label(new Rect(500,107,408,25),"FIGHTERS",small,Muted);
        if(SwapReady)
        {
            for(int i=0;i<2;i++)
            {
                float x=500+i*208;
                bool player=i==0;
                int skin=(match.Swapped?1:0)^i;
                Round(new Rect(x,138,200,132),Panel,17);
                hero.DrawFighterPreview(skin,new Rect(x+7,143,186,96),!player);
                Label(new Rect(x+6,239,188,25),(player?"YOU: ":"RIVAL: ")+hero.PreviewName(skin),button,player?Violet:Coral);
            }
        }
        Label(new Rect(52,318,460,24),"MUSIC",small,Muted);
        for(int i=0;i<fullTracks.Length;i++)
        {
            var track=fullTracks[i];
            float x=52+i*292;
            Round(new Rect(x,347,272,117),Panel,17);
            trackTempos.TryGetValue(track,out string bpm);
            int secs=trackLoopSeconds.TryGetValue(track,out var duration)?duration:Mathf.RoundToInt(track.audioClip.length);
            Label(new Rect(x+14,353,244,29),track.songName,new GUIStyle(heading){fontSize=21},Paper);
            Label(new Rect(x+14,383,244,23),$"{bpm}   /   {secs/60}:{secs%60:00} LOOP",small,Muted);
        }
        if(fullTracks.Length==0)
            Label(new Rect(52,347,856,68),"No full tracks are available. Check the game assets.",body,Paper);
    }

    void DrawFighterChooser()
    {
        Frame(new Rect(82,34,796,470),Mint);
        Label(new Rect(110,51,740,45),"CHOOSE YOUR FIGHTER",heading,Color.white);
    }

    void DrawResult()
    {
        bool tutorial=match.Lesson!=null;
        var centerTitle=new GUIStyle(heading){alignment=TextAnchor.MiddleCenter,fontSize=42};
        if(tutorial)
        {
            Frame(new Rect(180,90,600,356),Violet);
            Label(new Rect(202,118,556,65),"TUTORIAL COMPLETE",new GUIStyle(centerTitle){fontSize=35},Paper);
            var centered=new GUIStyle(body){alignment=TextAnchor.MiddleCenter};
            Label(new Rect(236,190,488,48),"Ready for a full fight? Return to How to Play or replay the lesson.",centered,Muted);
            return;
        }
        Frame(new Rect(155,52,650,450),Violet);
        int playerHp=match.player.health.currentHealth, rivalHp=match.enemy.health.currentHealth;
        bool playerWon=rivalHp==0 && playerHp>0, rivalWon=playerHp==0 && rivalHp>0;
        string winner=playerWon?"VICTORY":rivalWon?"DEFEAT":"DOUBLE K.O.";
        Label(new Rect(185,66,590,65),winner,centerTitle,playerWon?Paper:Coral);
        Label(new Rect(185,132,590,31),"FIGHT DURATION   "+GameManager.FormatElapsed(match.FightElapsedSeconds),
            new GUIStyle(body){alignment=TextAnchor.MiddleCenter},Muted);
        for(int i=0;i<2;i++)
        {
            bool isPlayer=i==0;
            var fighter=isPlayer?match.player:match.enemy;
            var art=isPlayer?hero:rival;
            Color accent=isPlayer?Violet:Coral;
            float x=185+i*300;
            Round(new Rect(x,177,290,156),Panel,17);
            Label(new Rect(x+14,184,262,27),(isPlayer?"YOU":"RIVAL")+"  /  "+art.FighterName.ToUpperInvariant(),small,accent);
            int skin=(match.Swapped?1:0)^i;
            if(art.HasReplacementArt) art.DrawFighterPreview(skin,new Rect(x+6,215,120,104),!isPlayer);
            Label(new Rect(x+138,220,136,35),$"{fighter.health.currentHealth}/{fighter.health.maxHealth}",new GUIStyle(heading){fontSize=26},Paper);
            Label(new Rect(x+138,256,136,24),fighter.health.currentHealth==0?"K.O.":"HP",small,Muted);
            var rail=new Rect(x+138,285,134,15);
            Round(rail,Edge,7.5f);
            var fill=LifeFill(rail,LifeFraction(fighter.health.currentHealth,fighter.health.maxHealth),false);
            if(fill.width>0) Round(fill,accent,7.5f);
        }
    }
}
