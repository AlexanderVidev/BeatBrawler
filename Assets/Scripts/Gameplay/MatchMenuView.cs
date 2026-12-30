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
            Color tone=m.Perfect ? Gold : m.Guarded ? Mint : Color.white;
            // No hit/block/role captions. A legible isolated number follows its recipient.
            // Outline offset remains fixed when reduced motion is enabled.
            for(int dx=-2;dx<=2;dx+=4)
                for(int dy=-2;dy<=2;dy+=4)
                    Label(new Rect(rect.x+dx,rect.y+dy,rect.width,rect.height),number,impactNumber,Deep);
            Label(rect,number,impactNumber,tone);

        }
    }
    internal static string ImpactNumber(int damage) => damage<=0 ? "0" : "-"+damage;
    private bool showGuide,showFighterChooser,showSettings;
    AudioSource menuMusic;
    SongChoice menuTrack;

    internal bool EditingControls { get; private set; }
    int listening=-1;
    string keyNote="";
    float nextPreview;
    void PreviewEffects(float level)
    {
        PresentationSettings.Effects=level;
        if(level<=0) { CombatAudio.Silence(); return; }
        if(Time.unscaledTime<nextPreview) return;
        CombatAudio.Emit(CombatCue.Hit);
        nextPreview=Time.unscaledTime+.14f;
    }
    void Controls(bool open)
    {
        EditingControls=open;
        listening=-1;
        keyNote="";
        page=-1;
    }

    void CloseSettings()
    {
        showSettings=false;
        page=-1;
        try { PresentationSettings.Save(); }
        catch(PlayerPrefsException) { Debug.LogWarning("Settings are available for this session only."); }
    }

    void UpdateMenuMusic()
    {
        if(!menuMusic) return;
        bool active=match && !match.PauseVisible &&
            (Visible(match.startMenuPanel) || Visible(match.songMenuPanel));
        if(!active)
        {
            if(menuMusic.isPlaying) menuMusic.Stop();
            return;
        }
        menuMusic.volume=.45f*PresentationSettings.Music;
        if(!menuMusic.isPlaying && menuMusic.clip.loadState==AudioDataLoadState.Loaded)
            menuMusic.Play();
    }

    void OnDisable() { if(menuMusic) menuMusic.Stop(); }
    int draftFighter;
    internal bool GuideVisible => match && Visible(match.startMenuPanel) && showGuide;
    internal void SetGuide(bool value) { showSettings=false; showGuide=value; showFighterChooser=false; page=-1; }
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
    private GUIStyle heading, body, small, button, impactNumber;
    private readonly List<(CanvasGroup group, float alpha, bool interactable, bool blocks)> legacy = new();
    private readonly List<(CanvasGroup group, float alpha)> healthGroups = new();
    private readonly Dictionary<SongChoice,string> trackTempos = new();
    private readonly Dictionary<SongChoice,int> trackLoopSeconds=new();
    private static readonly Color Ink = new Color32(22,23,28,255);
    private static readonly Color Panel = new Color32(42,43,49,255);
    private static readonly Color Mint = new Color32(112,245,213,255);
    private static readonly Color Edge = new Color32(83,83,88,255);
    private static readonly Color Muted = new Color32(179,198,210,255);
    private static readonly Color Deep = new Color32(13,14,18,255);
    private static readonly Color Gold = new Color32(255,184,68,255);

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
        menuTrack=match.FullTracks.FirstOrDefault();
        if(menuTrack!=null)
        {
            var musicObject=new GameObject("Menu Music");
            musicObject.transform.SetParent(transform,false);
            menuMusic=musicObject.AddComponent<AudioSource>();
            menuMusic.playOnAwake=false;
            menuMusic.loop=true;
            menuMusic.spatialBlend=0;
            menuMusic.clip=menuTrack.audioClip;
            if(menuMusic.clip.loadState==AudioDataLoadState.Unloaded) menuMusic.clip.LoadAudioData();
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
        UpdateMenuMusic();
        impacts.RemoveAll(m=>!m.Target || Time.time-m.Created>=.75f);
        if (!match.MenuVisible && !match.PauseVisible) { confirmHeld=false; page=-1; pressedIndex=-1; showFighterChooser=false; }
        foreach (var previous in healthGroups)
            if(previous.group) previous.group.alpha = 0; // Legacy sliders still receive HP events for compatibility.
    }

    private void OnDestroy()
    {
        if(menuMusic) Destroy(menuMusic.gameObject);
        // Restore the existing UI if this presentation is removed independently.
        foreach (var previous in legacy)
            if(previous.group) { previous.group.alpha = previous.alpha; previous.group.interactable = previous.interactable; previous.group.blocksRaycasts = previous.blocks; }
        foreach (var previous in healthGroups)
            if(previous.group) previous.group.alpha = previous.alpha;
    }

    static bool Visible(GameObject panel) => panel && panel.activeInHierarchy;

    private void Styles()
    {
        if (heading != null) return;
        heading = new GUIStyle(GUI.skin.label){fontSize=27,fontStyle=FontStyle.Bold,alignment=TextAnchor.MiddleLeft};
        body = new GUIStyle(GUI.skin.label){fontSize=17,wordWrap=true,alignment=TextAnchor.MiddleLeft};
        small = new GUIStyle(body){fontSize=14};
        button = new GUIStyle(GUI.skin.label){wordWrap=false,fontSize=17,fontStyle=FontStyle.Bold,alignment=TextAnchor.MiddleCenter};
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
        if(EditingControls) return 8;
        if(match.PauseVisible) return 6;
        if(!match.MenuVisible) return -1;
        if(Visible(match.victoryPanel) || Visible(match.songPromptPanel)) return 3;
        if(Visible(match.songMenuPanel)) return showFighterChooser ? 5 : 2;
        return showSettings ? 7 : showGuide ? 1 : 0;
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
                Option(new Rect(104,465,194,53),"PLAY",match.OnClickStartGame,true);
                Option(new Rect(310,465,214,53),"HOW TO PLAY",()=>SetGuide(true));
                Option(new Rect(536,465,182,53),"SETTINGS",()=>showSettings=true);
                Option(new Rect(730,465,126,53),"EXIT",match.QuitToDesktop,quiet:true);
                break;
            case 1:
                Option(new Rect(40,464,155,48),"BACK",()=>SetGuide(false));
                Option(new Rect(673,464,247,48),"TUTORIAL",()=>match.StartTraining(),true);
                break;
            case 2:
                if(arena && arena.Ready)
                {
                    Option(new Rect(40,124,227,42),"ECHO GROVE",()=>match.SelectArena(false),selected:!arena.Rooftop,card:0);
                    Option(new Rect(275,124,227,42),"SUNSET RELAY",()=>match.SelectArena(true),selected:arena.Rooftop,card:1);
                }
                if(SwapReady)
                    Option(new Rect(40,392,462,42),"CHOOSE FIGHTER",OpenFighterChooser);
                var brain=match.enemy ? match.enemy.GetComponent<BehaviorController>() : null;
                var selected=brain ? brain.Difficulty : OpponentDifficulty.Standard;
                for(int i=0;i<3;i++)
                {
                    var difficulty=(OpponentDifficulty)i;
                    Option(new Rect(536+130*i,124,124,42),difficulty.ToString().ToUpperInvariant(),
                        ()=>match.SelectDifficulty(difficulty),selected:selected==difficulty);
                }
                fullTracks=match.FullTracks.ToArray();
                if(fullTracks.Length>0)
                {
                    trackIndex=Mathf.Clamp(trackIndex,0,fullTracks.Length-1);
                    for(int i=0;i<fullTracks.Length;i++)
                    {
                        int row=i;
                        Option(new Rect(536,214+i*76,384,68),fullTracks[i].songName,
                            ()=>trackIndex=row,selected:trackIndex==row,card:4+i);
                    }
                    Option(new Rect(536,462,384,56),"FIGHT",()=>match.LaunchFullTrack(fullTracks[trackIndex]),true);
                }
                Option(new Rect(40,464,155,48),"BACK",match.ReturnToTitle);
                break;
            case 5:
                if(SwapReady)
                {
                    Option(new Rect(40,96,424,342),"EMBER",()=>draftFighter=0,selected:draftFighter==0,card:2);
                    Option(new Rect(496,96,424,342),"FROST",()=>draftFighter=1,selected:draftFighter==1,card:3);
                    Option(new Rect(673,464,247,48),"CONFIRM",ConfirmFighter,true);
                }
                Option(new Rect(40,464,155,48),"BACK",CloseFighterChooser);
                // Keep Back before Confirm in traversal, regardless of availability.
                if(SwapReady) (options[2],options[3])=(options[3],options[2]);
                break;
            case 3:
                Option(new Rect(40,459,350,54),"REMATCH",match.ResetFight,true);
                Option(new Rect(404,459,288,54),"CHANGE SETUP",match.ReturnToTrackSelection);
                Option(new Rect(706,459,214,54),"TITLE",match.ReturnToTitle);
                break;
            case 8:
                for(int i=0;i<Bindings.Actions.Length;i++)
                {
                    int row=i;
                    Option(new Rect(552,104+i*47,336,39),listening==i?"PRESS A KEY":Bindings.Name(i),
                        ()=>{ listening=row; keyNote=""; },selected:listening==i);
                }
                Option(new Rect(40,463,258,48),"RESET DEFAULTS",()=>{listening=-1; keyNote=Bindings.Reset();});
                Option(new Rect(668,463,220,48),"BACK",()=>Controls(false),true);
                break;
            case 7:
            case 6:
                if(screen==6) Option(new Rect(418,100,492,45),"RESUME  ["+Bindings.Name(6)+"]",match.ResumeFight,true);
                Slider(new Rect(418,164,492,38),"MUSIC",()=>PresentationSettings.Music,v=>PresentationSettings.Music=v);
                Slider(new Rect(418,210,492,38),"SOUND FX",()=>PresentationSettings.Effects,PreviewEffects);
                Option(new Rect(418,258,492,38),"REDUCED MOTION & FLASHES   "+(PresentationSettings.ReducedEffects?"ON":"OFF"),()=>PresentationSettings.ReducedEffects=!PresentationSettings.ReducedEffects);
                Option(new Rect(418,304,492,38),"MATCH COACHING   "+(PresentationSettings.Coaching?"ON":"OFF"),()=>PresentationSettings.Coaching=!PresentationSettings.Coaching);
                Option(new Rect(418,370,492,46),"CHANGE CONTROLS",()=>Controls(true));
                if(screen==7)
                {
                    Option(new Rect(418,446,492,48),"BACK",CloseSettings,true);
                    break;
                }
                Option(new Rect(418,446,240,42),"RESTART",match.ResetFight);
                Option(new Rect(670,446,240,42),match.Lesson!=null?"HOW TO PLAY":"CHANGE SETUP",match.ReturnToTrackSelection);
                break;
        }
        selectedIndex=Mathf.Clamp(selectedIndex,0,Mathf.Max(0,options.Count-1));
        return screen;
    }

    internal bool HandleMenuKey(KeyCode key,bool down)
    {
        RefreshMenuOptions();
        if(page==8 && down && key!=KeyCode.None)
        {
            if(key==KeyCode.Escape)
            {
                if(listening>=0) { listening=-1; keyNote=""; }
                else Controls(false);
                return true;
            }
            if(listening>=0)
            {
                keyNote=Bindings.Assign(listening,key);
                listening=-1;
                return true;
            }
        }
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
                if(page==7) CloseSettings();
                else if(page==1) SetGuide(false);
                else if(page==5) CloseFighterChooser();
                else if(page==2 || page==3) match.ReturnToTitle();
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


    static readonly Color Paper=new Color32(255,242,211,255);
    static readonly Color Red=new Color32(255,82,58,255);
    readonly Dictionary<(int,TextAnchor,bool),GUIStyle> type=new();
    void Print(Rect r,string text,int size,Color color,TextAnchor align=TextAnchor.MiddleLeft,bool italic=false)
    {
        var key=(size,align,italic);
        if(!type.TryGetValue(key,out var style))
            type[key]=style=new GUIStyle(button){fontSize=size,alignment=align,fontStyle=italic?FontStyle.BoldAndItalic:FontStyle.Bold};
        Label(r,text,style,color);
    }
    static void Stripes(float x,float y,int count,Color tint)
    {
        for(int i=0;i<count;i++)
            for(int j=0;j<5;j++) Fill(new Rect(x+13*i-j*2,y+j*4,7,4),tint);
    }
    void Header(string title,string note)
    {
        Fill(new Rect(0,0,960,540),Ink);
        Fill(new Rect(0,0,960,76),Paper);
        Fill(new Rect(0,76,960,5),Red);
        Print(new Rect(36,0,620,76),title,39,Deep,TextAnchor.MiddleLeft,true);
        Print(new Rect(526,0,310,76),note,15,Deep,TextAnchor.MiddleRight);
        Stripes(860,28,5,Red);
        Fill(new Rect(40,448,880,1),Edge);
    }
    void Portrait(int skin,Rect box,bool reverse)
    {
        GUI.BeginGroup(box);
        hero.DrawFighterPreview(skin,new Rect(-box.width*.25f,-box.height*.7f,box.width*1.5f,box.height*1.72f),reverse);
        GUI.EndGroup();
    }
    void DrawCard(MenuOption o,bool focus)
    {
        Rect r=o.Bounds;
        Color c=o.Selected?Mint:Gold;
        Fill(r,focus?Paper:o.Selected?Mint:Edge);
        Rect inside=Inset(r,focus?4:2);
        Fill(inside,Deep);
        if(o.Card<2)
        {
            SetupChoice(o,focus);
            return;
        }
        Fill(inside,Color.Lerp(Deep,c,.16f));
        Print(new Rect(r.x+15,r.y+6,380,44),o.Selected?"P1   /   YOU":"CPU   /   RIVAL",19,c);
        Stripes(r.xMax-78,r.y+18,5,c);
        Portrait(o.Card-2,new Rect(r.x+6,r.y+50,r.width-12,213),o.Card==3);
        Fill(new Rect(r.x+5,r.y+262,r.width-10,75),c);
        Print(new Rect(r.x,r.y+262,r.width,75),o.Text,44,Deep,TextAnchor.MiddleCenter,true);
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
    void DrawSlider(MenuOption o,bool focus)
    {
        var r=o.Bounds;
        Fill(r,focus?Gold:Edge);
        Fill(Inset(r,2),Panel);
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
        if(page==2 && option.Card>=4) { TrackRow(option,focus); return; }
        if(option.Card>=0) { DrawCard(option,focus); return; }
        if(option.ReadSlider!=null) { DrawSlider(option,focus); return; }
        if(page==2 && !option.Primary && option.Bounds.y==124)
        {
            SetupChoice(option,focus);
            return;
        }
        Color face=focus?Paper:option.Selected?Mint:option.Primary?Red:Panel;
        Color ink=focus||option.Selected||option.Primary?Deep:Paper;
        if(pressedIndex==index) face=Gold;
        Fill(rect,face);
        if(focus) Fill(new Rect(rect.x,rect.y,7,rect.height),Red);
        if(page==2 && option.Primary)
        {
            Stripes(565,480,4,Deep);
            Stripes(856,480,4,Deep);
        }
        Print(rect,option.Text,page==0?23:option.Primary?21:16,ink,TextAnchor.MiddleCenter,page==0||option.Primary);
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
        Surface(new Rect(x,15,350,51),Deep);
        Surface(new Rect(x,11,350,51),Edge);
        Surface(new Rect(x+2,13,346,47),Ink);
        Fill(new Rect(right ? x+345 : x,19,5,34),accent);
        string name=view && view.HasReplacementArt ? view.FighterName.ToUpperInvariant() : "";
        string role=right ? "RIVAL" : "YOU";
        string hpText=$"{hp.currentHealth} / {hp.maxHealth}";
        Label(new Rect(x+12,15,174,24),right ? hpText : role+"   /   "+name,small,right ? Color.white : accent);
        var align=small.alignment;
        small.alignment=TextAnchor.MiddleRight;
        Label(new Rect(x+164,15,174,24),right ? name+"   /   "+role : hpText,small,right ? accent : Color.white);
        small.alignment=align;
        float left=x+12, span=326, fill=span*fraction;
        Fill(new Rect(left-2,37,span+4,22),Deep);
        Fill(new Rect(left,39,span,18),new Color32(59,53,88,255));
        if(fill>0)
        {
            float start=right ? left+span-fill : left;
            Fill(new Rect(start,39,fill,18),paint);
            Fill(new Rect(start,39,fill,3),new Color(1,1,1,.38f));
        }
        if(fill>0)
        {
            Fill(new Rect(right?left+span-fill:left,52,fill,5),new Color(0,0,0,.24f));
            float tip=Mathf.Min(fill,3);
            Fill(new Rect(right?left+span-fill:left+fill-tip,39,tip,18),Color.white);
        }
        for(int i=1;i<10;i++) Fill(new Rect(left+span*i/10-1,39,2,18),Ink);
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
        Surface(new Rect(376,11,208,54),Deep);
        Label(new Rect(386,14,93,25),clock.CurrentBeatIndex<0 ? "READY" :
            Mathf.RoundToInt(clock.CurrentSongData.bpm)+" BPM",small,Mint);
        Label(new Rect(474,14,102,25),GameManager.FormatElapsed(match.FightElapsedSeconds),button,Color.white);
        DrawRhythmMeter(new Rect(386,41,188,14),interval,player.inputLeadSeconds,Fighter.PerfectWindow,distance,ready,precise);
        DrawImpacts();
        if(!match.Coaching) return;
        string prompt=precise ? $"TAP {Bindings.Name(5)}  /  PERFECT" : ready ? $"{Bindings.Name(3)} STRIKE    {Bindings.Name(5)} GUARD" : "WAIT FOR THE BEAT";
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
        if(match && Visible(match.victoryPanel) && (match.Lesson?.Done==true || Time.unscaledTime<match.RevealResultAt))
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
                    if(match.Lesson?.Done==true)
                    {
                        Surface(new Rect(365,11,230,54),Deep);
                        Label(new Rect(365,11,230,54),"END OF TUTORIAL",button,Mint);
                        DrawImpacts();
                        return;
                    }
                    Surface(new Rect(376,11,208,54),Deep);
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
            if(screen==3) DrawResult();
            else if(screen==2) DrawTracks();
            else if(screen==5) DrawFighterChooser();
            else if(screen==6) DrawPaused();
            else if(screen==7) DrawSettings();
            else if(screen==8) DrawControls();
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

    // Original slanted 5x7 arcade lettering. Each row is a five-bit mask.
    static readonly int[][] glyphs={
        new[]{30,27,27,30,27,27,30},new[]{31,24,24,30,24,24,31},
        new[]{14,27,27,31,27,27,27},new[]{31,31,14,14,14,14,14},
        new[]{30,27,27,30,28,30,27},new[]{17,17,17,21,21,31,10},
        new[]{24,24,24,24,24,24,31}};
    static void Wordmark(string word,float y,float unit,Color tone)
    {
        for(int layer=1;layer>=0;layer--)
        for(int i=0;i<word.Length;i++)
        for(int row=0;row<7;row++)
        {
            int mask=glyphs["BEATRWL".IndexOf(word[i])][row];
            Color c=layer==1?Deep:row<4?tone:Color.Lerp(tone,Gold,.22f);
            for(int j=0;j<5;j++)
                if((mask & (16>>j))!=0)
                    Fill(new Rect(480-(6*word.Length)*unit*.5f+(6*i+j)*unit+(6-row)*unit*.18f,y+row*unit+layer*5,unit+.35f,unit+.35f),c);
        }
    }

    void DrawTitle()
    {

        if(showGuide){ DrawGuide(); return; }
        float t=PresentationSettings.ReducedEffects?0:Time.unscaledTime;
        float ground=TitleGroundY;
        Fill(new Rect(0,0,960,540),Deep);
        if(arena) arena.DrawTitleArena(new Rect(0,0,960,540),t,Camera.main);
        Fill(new Rect(0,0,960,ground),new Color(.03f,.02f,.1f,.38f));
        for(int i=0;i<56;i++)
        {
            float w=Mathf.Sqrt(1-Mathf.Pow((i-27.5f)/28,2))*196;
            Fill(new Rect(480-w,30+i*7,2*w,i<30?7:6-(i-30)*.16f),Color.Lerp(Red,Gold,i/55f));
        }
        if(hero) hero.DrawTitleFighter(135,ground,5.35f,t,false);
        if(rival) rival.DrawTitleFighter(825,ground,5.35f,t,true);
        Wordmark("BEAT",98,14,Paper);
        Wordmark("BRAWLER",215,10,Paper);
        Fill(new Rect(356,319,248,34),Deep);
        Print(new Rect(356,319,248,34),"R H Y T H M   /   F I G H T E R",14,Paper,TextAnchor.MiddleCenter);
        Fill(new Rect(0,451,960,89),Deep);
        Stripes(36,482,4,Red);
        Stripes(882,482,4,Red);
    }

    int trackIndex;
    void SetupChoice(MenuOption o,bool focus)
    {
        var r=o.Bounds;
        Fill(r,focus?Paper:Panel);
        Fill(Inset(r,focus?3:0),o.Selected?Mint:Panel);
        Print(r,o.Text,15,o.Selected?Deep:Paper,TextAnchor.MiddleCenter);
    }

    void TrackRow(MenuOption o,bool focus)
    {
        Rect r=o.Bounds;
        int n=o.Card-4;
        var song=fullTracks[n];
        trackTempos.TryGetValue(song,out string bpm);
        int secs=trackLoopSeconds.TryGetValue(song,out var length)?length:Mathf.RoundToInt(song.audioClip.length);
        Fill(r,focus?Paper:Panel);
        Fill(Inset(r,focus?3:0),o.Selected?Mint:Panel);
        Color ink=o.Selected?Deep:Paper;
        Color accent=o.Selected?Deep:Gold;
        Print(new Rect(549,r.y,44,68),(n+1).ToString("00"),22,accent,TextAnchor.MiddleCenter,true);
        Print(new Rect(604,r.y+4,244,34),song.songName,20,ink);
        Print(new Rect(604,r.y+33,244,27),$"{bpm}     /     {secs/60}:{secs%60:00} LOOP",14,o.Selected?Deep:Muted);
        if(!o.Selected) return;
        for(int j=0;j<9;j++)
        {
            float t=PresentationSettings.ReducedEffects?0:Time.unscaledTime*5;
            float h=6+21*Mathf.Abs(Mathf.Sin(j*1.4f+t));
            Fill(new Rect(854+j*5,r.center.y-h/2,3,h),Deep);
        }
    }

    void DrawTracks()
    {
        Header("FIGHT SETUP","BEAT BRAWLER");
        Print(new Rect(40,85,462,35),"MAP",17,Gold);
        Print(new Rect(536,85,384,35),"DIFFICULTY",17,Gold);
        Print(new Rect(536,174,384,35),"SOUNDTRACK",17,Gold);
        if(fullTracks.Length==0) Label(new Rect(536,235,380,58),"No full tracks available.",body,Paper);
        else Print(new Rect(218,462,286,56),fullTracks[trackIndex].songName.ToUpperInvariant(),17,Paper,TextAnchor.MiddleRight,true);
        var stage=new Rect(40,174,462,211);
        Fill(stage,Deep);
        if(arena && arena.Ready) arena.DrawMapPreview(stage,arena.Rooftop);
        GUI.BeginGroup(stage);
        float floor=stage.height*TitleGroundY/540f;
        float t=PresentationSettings.ReducedEffects?0:Time.unscaledTime;
        if(hero) hero.DrawTitleFighter(105,floor,3.1f,t,false);
        if(rival) rival.DrawTitleFighter(357,floor,3.1f,t,true);
        Fill(new Rect(0,stage.height-31,462,31),Deep);
        Print(new Rect(0,180,200,31),"YOU   /   "+(hero?hero.FighterName.ToUpperInvariant():""),15,Mint,TextAnchor.MiddleCenter);
        Print(new Rect(201,180,60,31),"VS",17,Paper,TextAnchor.MiddleCenter,true);
        Print(new Rect(262,180,200,31),(rival?rival.FighterName.ToUpperInvariant():"")+"   /   CPU",15,Gold,TextAnchor.MiddleCenter);
        GUI.EndGroup();
    }

    void DrawFighterChooser()
    {
        Header("CHOOSE YOUR FIGHTER","SELECT YOUR SIDE");
        Print(new Rect(454,221,52,60),"VS",21,Paper,TextAnchor.MiddleCenter,true);
    }

    void DrawGuide()
    {
        Header("HOW TO PLAY","TIME YOUR INPUT TO THE BEAT");
        string[] tips={"Watch the markers approach.","Queue a strike or guard.",$"Tap {Bindings.Name(5)} to take zero damage."};
        string[] names={"WAIT","STRIKE OR GUARD","PERFECT BLOCK"};
        for(int i=0;i<3;i++)
        {
            float x=40+i*298;
            Color c=i==0?Paper:i==1?Mint:Gold;
            Fill(new Rect(x,102,284,113),Panel);
            Print(new Rect(x,105,284,37),names[i],18,c,TextAnchor.MiddleCenter);
            DrawRhythmMeter(new Rect(x+25,150,234,14),.6f,.2f,Fighter.PerfectWindow,i==0?.78f:i==1?.25f:.08f,i>0,i==2);
            Print(new Rect(x,172,284,35),tips[i],15,Paper,TextAnchor.MiddleCenter);
        }
        GuideRow(40,235,Bindings.Name(0)+" / "+Bindings.Name(1),"Move or cross your rival.");
        GuideRow(490,235,Bindings.Name(2),"Jump. Land before attacking or guarding.");
        GuideRow(40,301,Bindings.Name(3),"Tap in green to strike. Recover for one beat.");
        GuideRow(490,301,Bindings.Name(5),"Hold to reduce damage. Tap in gold for a perfect block.");
        GuideRow(40,367,Bindings.Name(4),$"Hold for a beat. Release in green within two beats. {Bindings.Name(5)} cancels.");
        GuideRow(490,367,Bindings.Name(6),"Pause, change settings or restart.");
    }
    void GuideRow(float x,float y,string key,string hint)
    {
        Fill(new Rect(x,y,86,55),Paper);
        Print(new Rect(x,y,86,55),key,key.Length>9?9:key.Length>5?12:18,Deep,TextAnchor.MiddleCenter);
        Label(new Rect(x+98,y-3,328,61),hint,small,Paper);
    }
    void DrawControls()
    {
        Header("CONTROLS",listening<0?"SELECT A KEY TO CHANGE IT":"ESC TO CANCEL");
        for(int i=0;i<Bindings.Actions.Length;i++)
        {
            var y=104+i*47;
            Fill(new Rect(40,y,506,39),Deep);
            Print(new Rect(55,y,470,39),Bindings.Actions[i],17,listening==i?Mint:Paper);
        }
        Print(new Rect(40,427,870,21),keyNote!=""?keyNote:"Choose a key, then press a letter, number, arrow, Shift or Space.",14,Gold);
    }

    void DrawSettings()
    {
        Header("SETTINGS","CHANGES APPLY IMMEDIATELY");
        Print(new Rect(40,111,335,37),"CURRENT CONTROLS",19,Gold);
        for(int i=0;i<Bindings.Actions.Length;i++)
        {
            float y=164+i*42;
            Fill(new Rect(40,y,339,36),Deep);
            Print(new Rect(53,y,210,36),Bindings.Actions[i],15,Paper);
            Print(new Rect(260,y,104,36),Bindings.Name(i),16,Mint,TextAnchor.MiddleRight);
        }
        Print(new Rect(418,111,492,37),"AUDIO & GAMEPLAY",19,Gold);
        Print(new Rect(418,344,492,24),"Sound FX controls hits, blocks and swings.",14,Muted);
        Print(new Rect(40,464,360,30),"ESC   /   BACK",15,Muted);
    }

    void DrawPaused()
    {
        Fill(new Rect(389,0,571,540),Ink);
        Fill(new Rect(389,0,6,540),Red);
        Print(new Rect(416,14,450,71),"PAUSED",42,Paper,TextAnchor.MiddleLeft,true);
        Stripes(842,41,5,Red);
    }

    void DrawResult()
    {
        bool win=match.enemy.health.currentHealth==0 && match.player.health.currentHealth>0;
        string outcome=win?"VICTORY":match.enemy.health.currentHealth>0?"DEFEAT":"DOUBLE K.O.";
        Header(outcome,"TIME   "+GameManager.FormatElapsed(match.FightElapsedSeconds));
        for(int i=0;i<2;i++)
        {
            float x=40+i*450;
            Color c=i==0?Mint:Gold;
            var hp=(i==0?match.player:match.enemy).health;
            Fill(new Rect(x,108,430,314),Color.Lerp(Deep,c,.13f));
            Print(new Rect(x+16,115,398,45),i==0?"YOU":"RIVAL",24,c);
            if(SwapReady) Portrait((match.Swapped?1:0)^i,new Rect(x,162,430,185),i==1);
            Fill(new Rect(x,347,430,75),Deep);
            var art=i==0?hero:rival;
            Print(new Rect(x+14,351,235,44),art?art.FighterName.ToUpperInvariant():"",24,Paper);
            Print(new Rect(x+230,351,184,44),hp.currentHealth==0?"K.O.":hp.currentHealth+" HP",24,c,TextAnchor.MiddleRight);
            Fill(new Rect(x+16,396,398,10),Panel);
            float amount=LifeFraction(hp.currentHealth,hp.maxHealth);
            if(amount>0) Fill(new Rect(x+16,396,398*amount,10),c);
        }
    }
}

