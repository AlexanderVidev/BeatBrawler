using UnityEngine;

// Presentation only. Damage and beat decisions remain in Fighter and AudioSync.
public sealed class CombatView : MonoBehaviour
{
    Fighter fighter;
    SpriteRenderer art;
    Animator anim;
    Vector3 home;
    Quaternion rest;
    float impactAt = -10, deathAt = -10, strikeAt = -10, cueUntil;
    string cue;
    bool blocked, preciseBlocked, down, wasGuarding, wasPreparing, heavyStrike;
    float guardAt = -10, guardExitAt = -10;
    internal enum CombatPose { Idle, Move, Rise, Fall, Land, Windup, Strike, ChargeWindup, HeavyStrike, GuardEnter, GuardHold, GuardImpact, PerfectImpact, GuardRelease, Hit, Knockout }
    internal CombatPose Pose { get; private set; }
    internal string ActiveCue => Time.time < cueUntil ? cue : null;
    GUIStyle label;
    Sprite[] idle, run, strike, hit, death;
    float previousX;
    double sampledTick;
    bool walking;

    void ResetMotion()
    {
        previousX=fighter.MovementX;
        sampledTick=Time.fixedTimeAsDouble;
        walking=false;
    }
    float guardBlend, tilt;
    internal bool HasReplacementArt => idle != null;
    bool QueuedStrike => fighter is PlayerController p && p.QueuedAction == CombatAction.Attack;
    bool GuardReaction => blocked && impactAt >= strikeAt && Time.time-impactAt >= 0 && Time.time-impactAt < .22f;
    internal bool ShieldVisible => !down && guardBlend > .01f && (fighter.GuardActive || GuardReaction);

    sealed class Skin
    {
        internal string name, key;
        internal int foot, contact;
        internal Sprite[] idle, run, strike, hit, death;
        internal bool Valid => idle?.Length>0 && run?.Length>0 && strike?.Length>contact &&
            hit?.Length>0 && death?.Length>0;
    }
    readonly Skin[] skins = {
        new Skin { name="Ember", key="F0", foot=82, contact=4 },
        new Skin { name="Frost", key="F1", foot=86, contact=2 }
    };
    int skin;
    internal string FighterName => skins[skin].name;
    internal bool CanSwap => skins[0].Valid && skins[1].Valid;
    internal void SetSkin(int index)
    {
        if (!skins[index].Valid) return;
        skin=index;
        var set=skins[index];
        idle=set.idle; run=set.run; strike=set.strike; hit=set.hit; death=set.death;
        home=Vector3.down*.86f;
        art.sprite=idle[0];
    }

    void Start()
    {
        if (!art) return;
        var sheets = gameObject.AddComponent<EchoGrove>();
        foreach(var set in skins)
        {
            Sprite[] Load(string action) => sheets.LoadFrames(set.key+action,
                20*Mathf.Abs(art.transform.lossyScale.y),set.foot);
            set.run=Load("Run");
            set.strike=Load("Attack1");
            set.hit=Load("Hit");
            set.death=Load("Death");
            set.idle=Load("Idle");
        }
        SetSkin(fighter.team==Team.Player ? 0 : 1);
        ResetMotion();
    }

    internal string PreviewName(int index) => skins[index].name;
    internal Sprite PreviewFrame(int index) => skins[index].Valid ? skins[index].idle[0] : null;
    internal void DrawFighterPreview(int index,Rect bounds,bool mirror)
    {
        var frame=PreviewFrame(index);
        if(!frame || Event.current.type!=EventType.Repaint) return;
        Rect cell=frame.rect;
        float scale=Mathf.Min(bounds.width/(cell.width*.72f),bounds.height/((cell.height-frame.pivot.y)*.87f));
        float floor=bounds.height-2;
        var uv=new Rect((mirror?cell.xMax:cell.xMin)/frame.texture.width,0,
            (mirror?-1:1)*cell.width/frame.texture.width,1);
        GUI.BeginGroup(bounds);
        GUI.DrawTextureWithTexCoords(new Rect((bounds.width-cell.width*scale)*.5f,
            floor-(cell.height-frame.pivot.y)*scale,cell.width*scale,cell.height*scale),frame.texture,uv);
        GUI.EndGroup();
    }

    internal void DrawTitleFighter(float x,float floor,float scale,float time,bool mirror)
    {
        if (idle == null || Event.current.type != EventType.Repaint) return;
        Sprite frame = idle[(int)(time*8)%idle.Length];
        Rect cell = frame.rect;
        float width = frame.texture.width;
        var uv = new Rect((mirror ? cell.xMax : cell.xMin)/width,0,
            (mirror ? -1 : 1)*cell.width/width,1);
        GUI.DrawTextureWithTexCoords(new Rect(x-cell.width*scale*.5f,
            floor-(cell.height-frame.pivot.y)*scale,cell.width*scale,cell.height*scale),frame.texture,uv);
    }

    void DrawFrame(bool preparing)
    {
        // A second render of one enemy physics step is not a stop.
        if (!(fighter is ReactiveEnemyController) || sampledTick!=Time.fixedTimeAsDouble)
        {
            float x=fighter.MovementX;
            walking=Mathf.Abs(x-previousX) > .0001f;
            previousX=x;
            sampledTick=Time.fixedTimeAsDouble;
        }
        var loop = walking ? run : idle;
        float age = Time.time-strikeAt;
        float sinceHit = Time.time-impactAt;
        if (down) { Pose = CombatPose.Knockout; art.sprite = death[Mathf.Min(death.Length-1,(int)((Time.time-deathAt)*16))]; }
        else if (GuardReaction)
        {
            Pose = preciseBlocked ? CombatPose.PerfectImpact : CombatPose.GuardImpact;
            // No guard sheet exists in the staged CC0 packs. Use a grounded brace/deflection
            // from their existing frames, never the conspicuous slash/contact frames.
            art.sprite = preciseBlocked ? (skin==0 ? strike[0] : hit[hit.Length-1]) : hit[0];
        }
        else if (age >= 0 && age < .12f)
        {
            Pose = heavyStrike ? CombatPose.HeavyStrike : CombatPose.Strike;
            int contact = skins[skin].contact;
            art.sprite = strike[Mathf.Min(strike.Length-1,contact+(int)(age*12))];
        }
        else if (sinceHit < .16f && !blocked) { Pose = CombatPose.Hit; art.sprite = hit[Mathf.Min(hit.Length-1,(int)(sinceHit*18))]; }
        else if (fighter.Airborne)
        {
            Pose = fighter.Rising ? CombatPose.Rise : CombatPose.Fall;
            // The staged packs currently contain run frames but no separate jump sheets.
            art.sprite = run[fighter.Rising ? run.Length/4 : 3*run.Length/4];
        }
        else if (fighter.GuardActive)
        {
            bool entering = Time.time-guardAt < .07f;
            Pose = entering ? CombatPose.GuardEnter : CombatPose.GuardHold;
            art.sprite = entering && skin==0 ? strike[0] : hit[Mathf.Min(1,hit.Length-1)];
        }
        else if (fighter.Charging)
        {
            Pose=CombatPose.ChargeWindup;
            art.sprite=strike[Mathf.Max(0,skins[skin].contact-1)];
        }
        else if (preparing || QueuedStrike)
        {
            Pose = CombatPose.Windup;
            int contact = skins[skin].contact;
            float lead = (float)(AudioSync.Instance?.SecondsToBeat ?? .2);
            float progress = 1-Mathf.Clamp01(lead/.2f);
            art.sprite = strike[Mathf.Min(contact-1,Mathf.FloorToInt(progress*contact))];
        }
        else if (age < .27f)
        {
            Pose = heavyStrike ? CombatPose.HeavyStrike : CombatPose.Strike;
            int contact = skins[skin].contact;
            art.sprite = strike[Mathf.Min(strike.Length-1,contact+(int)(age*12))];
        }
        else if (fighter.Landing)
        {
            Pose = CombatPose.Land;
            art.sprite = hit[0];
        }
        else if (Time.time-guardExitAt < .09f)
        {
            Pose = CombatPose.GuardRelease;
            art.sprite = hit[hit.Length-1];
        }
        else { Pose = walking ? CombatPose.Move : CombatPose.Idle; art.sprite = loop[(int)(Time.time*(walking ? 14 : 9))%loop.Length]; }
    }
    static readonly Color Mint = new Color32(105,255,220,255);
    static readonly Color Gold = new Color32(255,210,103,255);
    static readonly Color HitTint = new Color32(255,154,125,255);

    public void Bind(Fighter subject, SpriteRenderer renderer, Animator animator)
    {
        fighter = subject;
        art = renderer;
        anim = animator;
        // Align both sets of sprites with the grass without moving combat colliders.
        home = art.transform.localPosition + art.transform.parent.InverseTransformVector(Vector3.down * .15f);
        rest = art.transform.localRotation;
    }

    void Play(string action, float phase)
    {
        if (!anim || !anim.isActiveAndEnabled || !anim.runtimeAnimatorController) return;
        string prefix = fighter.team == Team.Player ? "Samurai" : "Skeleton";
        int state = Animator.StringToHash("Base Layer." + prefix + action);
        if (anim.HasState(0,state)) anim.Play(state,0,phase);
    }

    public void ResetView()
    {
        ResetMotion();
        tilt=0;
        down = wasGuarding = wasPreparing = false;
        impactAt = deathAt = strikeAt = -10;
        guardAt = guardExitAt = -10;
        blocked = preciseBlocked = false;
        Pose = CombatPose.Idle;
        cueUntil = 0;
        guardBlend = 0;
        art.transform.localPosition = home;
        art.transform.localRotation = rest;
        Play("Stand",0);
    }

    public void ChargeStarted() { strikeAt=-10; cueUntil=0; }
    public void ChargeCanceled() { cue="CHARGE CANCELED"; cueUntil=Time.time+.26f; }
    public void Strike(bool heavy=false)
    {
        heavyStrike=heavy;
        strikeAt = Time.time;
        guardExitAt = -10;
        guardBlend = 0;
        Play("Attack",.32f);
    }

    public void Guard()
    {
        strikeAt = -10;
        guardAt = Time.time;
        guardExitAt = -10;
        Play("Block",.35f);
    }

    public void Recovering()
    {
        if (Time.time < cueUntil) return;
        cue = "RECOVERING";
        cueUntil = Time.time + .24f;
    }

    public void OffBeat()
    {
        if (Time.time < cueUntil) return;
        cue = "OFF BEAT";
        cueUntil = Time.time + .24f;
    }

    public void Miss()
    {
        if (Time.time - impactAt < .32f) return;
        cue = "MISS";
        cueUntil = Time.time + .26f;
    }

    public void Impact(bool guarded, int amount, bool precise)
    {
        blocked = guarded;
        preciseBlocked = precise;
        impactAt = Time.time;
        guardBlend = guarded ? 1 : 0;
        cue = precise ? "PERFECT BLOCK  0" : (guarded ? "BLOCK  CHIP  -" : "HIT  -") + amount;
        cueUntil = Time.time + .43f;
    }

    public void Knockout()
    {
        down = true;
        deathAt = Time.time;
        cue = "KO";
        cueUntil = Time.time + 1;
    }

    void LateUpdate()
    {
        if (!fighter || !art) return;
        float side = Mathf.Sign(art.transform.localScale.x);
        if (wasGuarding && !fighter.GuardActive) guardExitAt = Time.time;
        float reaction = Mathf.Clamp01((Time.time-impactAt)/.19f);
        float kick = PresentationSettings.ReducedEffects ? 0 : Mathf.Sin(reaction * Mathf.PI) * (blocked ? .075f : .19f);
        float fall = down ? Mathf.SmoothStep(0,1,(Time.time-deathAt)/.32f) : 0;
        bool preparing = fighter.CanAct && fighter is ReactiveEnemyController enemy && enemy.WindingUp;
        float thrust = Mathf.Sin(Mathf.Clamp01((Time.time-strikeAt)/.25f)*Mathf.PI);
        guardBlend = Mathf.MoveTowards(guardBlend,!down && (fighter.GuardActive || GuardReaction) ? 1 : 0,Time.deltaTime*24);
        float lean = fighter.Charging ? -.16f : preparing || QueuedStrike ? -.08f : (heavyStrike ? .24f : .12f)*thrust;
        art.transform.localPosition = home + new Vector3(side*(lean-kick),-fall*.47f,0);
        art.transform.localRotation = rest * Quaternion.Euler(0,0,side*(kick*75+fall*82));
        if (idle != null)
        {
            DrawFrame(preparing);
            bool guarding = Pose == CombatPose.GuardEnter || Pose == CombatPose.GuardHold ||
                            Pose == CombatPose.GuardImpact || Pose == CombatPose.PerfectImpact || Pose == CombatPose.GuardRelease;
            float deflect = !PresentationSettings.ReducedEffects && Pose == CombatPose.PerfectImpact ? 3*Mathf.Sin(reaction*Mathf.PI) : 0;
            float wanted = Pose==CombatPose.Rise ? -8 : Pose==CombatPose.Fall ? 6 : 0;
            tilt=PresentationSettings.ReducedEffects ? 0 : Mathf.MoveTowards(tilt,wanted,Time.deltaTime*150);
            if(Pose==CombatPose.Land && !PresentationSettings.ReducedEffects) tilt=3;
            float brace = Pose == CombatPose.PerfectImpact ? kick*.5f-.025f*guardBlend : -kick-.045f*guardBlend;
            art.transform.localPosition = home + new Vector3(side*(guarding ? brace : lean-kick),
                Pose==CombatPose.Land && !PresentationSettings.ReducedEffects ? -.04f : 0,0);
            art.transform.localRotation = rest * Quaternion.Euler(0,0,side*(tilt+kick*50-(guarding ? 5*guardBlend+deflect : 0)));
        }
        if (down) { wasGuarding = false; return; }
        float age = Time.time-strikeAt;
        if (fighter.GuardActive || GuardReaction) Play("Block",GuardReaction ? .72f : .52f);
        else if (fighter.Charging || preparing) Play("Attack",fighter.Charging ? .13f : .18f);
        else if (age < .27f) Play("Attack",Mathf.Lerp(.32f,.98f,age/.27f));
        else if (strikeAt > -9 || wasGuarding || wasPreparing)
        {
            Play("Stand",0);
            strikeAt = -10;
        }
        wasPreparing = preparing;
        wasGuarding = fighter.GuardActive;
        if (anim && anim.runtimeAnimatorController && anim.isActiveAndEnabled)
            anim.SetBool("isBlocking",fighter.GuardActive);
    }

    void Tag(float x,float y,string text,Color tint,float width,float scale)
    {
        var box = new Rect(Mathf.Clamp(x-width/2,4,Mathf.Max(4,Screen.width-width-4)),y,width,32*scale);
        Color saved = GUI.color;
        GUI.color = new Color(.035f,.065f,.115f,.94f);
        GUI.DrawTexture(box,Texture2D.whiteTexture);
        GUI.color = tint;
        GUI.DrawTexture(new Rect(box.x,box.yMax-3*scale,width,3*scale),Texture2D.whiteTexture);
        GUI.color = Color.white;
        label.normal.textColor = tint;
        GUI.Label(box,text,label);
        GUI.color = saved;
    }

    internal static bool CombatOverlayAllowed => !(AudioSync.Instance && AudioSync.Instance.IsPaused) &&
        !(GameManager.Instance && GameManager.Instance.MenuVisible);

    // GUI primitives are screen-space only; they cannot affect collision or timing.
    static void Segment(Vector2 from,Vector2 to,float width,Color tint)
    {
        var matrix = GUI.matrix;
        var saved = GUI.color;
        Vector2 direction = to-from;
        GUI.color = tint;
        GUIUtility.RotateAroundPivot(Mathf.Atan2(direction.y,direction.x)*Mathf.Rad2Deg,from);
        GUI.DrawTexture(new Rect(from.x,from.y-width*.5f,direction.magnitude,width),Texture2D.whiteTexture);
        GUI.matrix = matrix;
        GUI.color = saved;
    }

    static void ShieldArc(Vector2 origin,float radius,float side,float scale,Color tint)
    {
        Vector2 Point(int i)
        {
            float angle = Mathf.Lerp(-1.08f,1.08f,i/12f);
            return origin + new Vector2(side*Mathf.Cos(angle),Mathf.Sin(angle))*radius;
        }
        for (int i=0;i<12;i++)
        {
            Segment(Point(i),Point(i+1),7*scale,new Color(.035f,.065f,.115f,tint.a*.85f));
            Segment(Point(i),Point(i+1),3*scale,tint);
        }
    }

    void OnGUI()
    {
        if (!CombatOverlayAllowed || Event.current.type != EventType.Repaint || !fighter || !art || !art.isVisible) return;
        var clock = AudioSync.Instance;
        if (!down && (!clock || !clock.IsPlaying)) return;
        var cam = Camera.main;
        if (!cam) return;
        float scale = Mathf.Clamp(Screen.height/800f,.7f,2.5f);
        if (label == null) label = new GUIStyle(GUI.skin.label)
            {alignment=TextAnchor.MiddleCenter,fontStyle=FontStyle.Bold};
        label.fontSize = Mathf.RoundToInt(16*scale);
        // The hero's raised deflection blade is taller than its braced silhouette.
        float labelHeight = skin==0 ?
            (ActiveCue != null && cue.StartsWith("PERFECT") ? 2.9f : 1.85f) : 1.45f;
        Vector3 point = cam.WorldToScreenPoint(transform.position + Vector3.up*labelHeight);
        float y = Screen.height-point.y;
        if (fighter.team == Team.Enemy) y -= 36*scale;
        bool coach=GameManager.Instance && GameManager.Instance.Coaching;
        bool cleanMatch=GameManager.Instance && GameManager.Instance.HasImpactFeedback(fighter) && GameManager.Instance.Lesson==null;
        if (fighter.CanAct && fighter is ReactiveEnemyController enemy)
        {
            bool opening=enemy.CounterWindow && Time.time-strikeAt > .12f;
            if (coach && !cleanMatch && (enemy.WindingUp || opening))
                Tag(point.x,y-37*scale,enemy.WindingUp ? "INCOMING   /   HOLD K" : "RECOVERING",
                    enemy.WindingUp ? Gold : Mint,222*scale,scale);
            else if(enemy.WindingUp || opening)
            {
                // Converging chevrons signal danger. Open brackets mark recovery.
                var mid=new Vector2(point.x,y);
                for(int sign=-1;sign<=1;sign+=2)
                {
                    var tip=mid+Vector2.right*sign*(opening?15:4)*scale;
                    var arm=Vector2.right*sign*(opening?-8:8)*scale;
                    Segment(tip,tip+arm+Vector2.up*7*scale,3*scale,opening?Mint:Gold);
                    Segment(tip,tip+arm-Vector2.up*7*scale,3*scale,opening?Mint:Gold);
                }
            }
        }
        float side = Mathf.Sign(art.transform.localScale.x);
        if (ShieldVisible)
        {
            Vector3 shield = cam.WorldToScreenPoint(transform.position + Vector3.right*side*.32f + Vector3.up*.25f);
            var origin = new Vector2(shield.x,Screen.height-shield.y);
            Color tint = GuardReaction && preciseBlocked ? Gold : Mint;
            tint.a = guardBlend;
            ShieldArc(origin,39*scale,side,scale,tint);
            if (GuardReaction && preciseBlocked && !PresentationSettings.ReducedEffects)
            {
                float progress = Mathf.Clamp01((Time.time-impactAt)/.22f);
                tint.a *= 1-progress;
                ShieldArc(origin,(43+24*progress)*scale,side,scale,tint);
            }
        }
        float burst = (Time.time-impactAt)/.16f;
        if (!PresentationSettings.ReducedEffects && burst >= 0 && burst < 1)
        {
            Vector3 center = cam.WorldToScreenPoint(transform.position + Vector3.right*side*.35f + Vector3.up*.25f);
            Vector2 pivot = new Vector2(center.x,Screen.height-center.y);
            Color spark = blocked && preciseBlocked ? Gold : blocked ? Mint : HitTint;
            spark.a = 1-burst;
            int count = blocked && !preciseBlocked ? 5 : 8;
            for (int i=0; i<count; i++)
            {
                // Chip deflects outwards; perfect block radiates gold; unguarded hit spreads red.
                float a = blocked && !preciseBlocked ? Mathf.Lerp(-1.1f,1.1f,i/(float)(count-1)) : i*Mathf.PI*2/count;
                var direction = new Vector2(side*Mathf.Cos(a),Mathf.Sin(a));
                Vector2 from = pivot + direction*(9+26*burst)*scale;
                Segment(from,from+direction*(i%2==0 ? 15 : 9)*scale,3*scale,spark);
            }
        }
        if(!PresentationSettings.ReducedEffects && fighter.Landing)
        {
            var foot=cam.WorldToScreenPoint(transform.position+Vector3.down*.86f);
            var pivot=new Vector2(foot.x,Screen.height-foot.y);
            for(int sign=-1;sign<=1;sign+=2)
                Segment(pivot+Vector2.right*sign*9*scale,pivot+new Vector2(sign*30,-4)*scale,
                    2*scale,new Color(1,.91f,.71f,.72f));
        }
        if (fighter.Charging)
        {
            bool ready=clock && clock.TryGetInputBeat(.20f,out int next) && next>fighter.ChargeBeat;
            if(cleanMatch)
            {
                // Visual charge cue without floating words: open / closed diamond.
                var mid=new Vector2(point.x,y);
                Color tone=ready?Gold:HitTint;
                float radius=ready?11:7;
                for(int sign=-1;sign<=1;sign+=2)
                {
                    var tip=mid+Vector2.right*sign*radius*scale;
                    Segment(tip,mid+Vector2.up*radius*scale,2.5f*scale,tone);
                    Segment(tip,mid+Vector2.down*radius*scale,2.5f*scale,tone);
                }
                return;
            }
            Tag(point.x,y,ready ? "HEAVY READY" : "CHARGING",HitTint,180*scale,scale);
            if (ready && fighter.team==Team.Player) Tag(point.x,y+34*scale,fighter is PlayerController p && p.UnifiedAttack ? "RELEASE J" : "RELEASE H",Gold,116*scale,scale);
            return;
        }
        if(cleanMatch) return;
        if (heavyStrike && Time.time-strikeAt>=0 && Time.time-strikeAt<.18f)
            Tag(point.x,y,"HEAVY",HitTint,105*scale,scale);
        if(!coach) return;
        if (ActiveCue != null && GameManager.Instance && GameManager.Instance.HasImpactFeedback(fighter) &&
            (cue.StartsWith("HIT") || cue.StartsWith("BLOCK") || cue.StartsWith("PERFECT"))) return;
        if (ActiveCue != null)
            Tag(point.x,y,cue,cue.StartsWith("PERFECT") ? Gold : cue.StartsWith("BLOCK") ? Mint :
                cue.StartsWith("HIT") ? HitTint : Gold,190*scale,scale);
        else if (fighter.GuardActive)
            Tag(point.x,y,"GUARD",Mint,106*scale,scale);
    }
}
