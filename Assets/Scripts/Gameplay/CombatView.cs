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
    bool blocked, preciseBlocked, down, wasGuarding, wasPreparing;
    GUIStyle label;
    Sprite[] idle, run, strike, hit, death;
    float previousX;
    float guardBlend;
    internal bool HasReplacementArt => idle != null;
    bool QueuedStrike => fighter is PlayerController p && p.QueuedAction == CombatAction.Attack;

    void Start()
    {
        if (!art) return;
        bool hero = fighter.team == Team.Player;
        var sheets = gameObject.AddComponent<EchoGrove>();
        Sprite[] Load(string action) => sheets.LoadFrames((hero ? "F0" : "F1")+action,
            20*Mathf.Abs(art.transform.lossyScale.y),hero ? 82 : 86);
        run = Load("Run");
        strike = Load("Attack1");
        hit = Load("Hit");
        death = Load("Death");
        if (run != null && strike != null && hit != null && death != null) idle = Load("Idle");
        if (idle != null) home = Vector3.down * .86f;
        previousX = transform.position.x;
    }

    void DrawFrame(bool preparing)
    {
        bool walking = Mathf.Abs(transform.position.x-previousX) > .0001f;
        previousX = transform.position.x;
        var loop = walking ? run : idle;
        float age = Time.time-strikeAt;
        float sinceHit = Time.time-impactAt;
        if (down) art.sprite = death[Mathf.Min(death.Length-1,(int)((Time.time-deathAt)*16))];
        else if (age >= 0 && age < .12f)
        {
            int contact = fighter.team == Team.Player ? 4 : 2;
            art.sprite = strike[Mathf.Min(strike.Length-1,contact+(int)(age*12))];
        }
        else if (sinceHit < .16f && !blocked) art.sprite = hit[Mathf.Min(hit.Length-1,(int)(sinceHit*18))];
        else if (preparing || QueuedStrike)
        {
            int contact = fighter.team == Team.Player ? 4 : 2;
            float lead = (float)(AudioSync.Instance?.SecondsToBeat ?? .2);
            float progress = 1-Mathf.Clamp01(lead/.2f);
            art.sprite = strike[Mathf.Min(contact-1,Mathf.FloorToInt(progress*contact))];
        }
        else if (fighter.GuardActive) art.sprite = idle[0];
        else if (age < .27f)
        {
            int contact = fighter.team == Team.Player ? 4 : 2;
            art.sprite = strike[Mathf.Min(strike.Length-1,contact+(int)(age*12))];
        }
        else art.sprite = loop[(int)(Time.time*(walking ? 14 : 9))%loop.Length];
    }
    static readonly Color Mint = new Color32(105,255,220,255);
    static readonly Color Gold = new Color32(255,210,103,255);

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
        down = wasGuarding = wasPreparing = false;
        impactAt = deathAt = strikeAt = -10;
        cueUntil = 0;
        guardBlend = 0;
        art.transform.localPosition = home;
        art.transform.localRotation = rest;
        Play("Stand",0);
    }

    public void Strike()
    {
        strikeAt = Time.time;
        Play("Attack",.32f);
    }

    public void Guard()
    {
        strikeAt = -10;
        Play("Block",.35f);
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
        cue = precise ? "PERFECT BLOCK" : (guarded ? "BLOCK  CHIP  -" : "HIT  -") + amount;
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
        float reaction = Mathf.Clamp01((Time.time-impactAt)/.19f);
        float kick = Mathf.Sin(reaction * Mathf.PI) * (blocked ? .045f : .13f);
        float fall = down ? Mathf.SmoothStep(0,1,(Time.time-deathAt)/.32f) : 0;
        bool preparing = fighter.CanAct && fighter is ReactiveEnemyController enemy && enemy.WindingUp;
        float thrust = Mathf.Sin(Mathf.Clamp01((Time.time-strikeAt)/.25f)*Mathf.PI);
        guardBlend = Mathf.MoveTowards(guardBlend,fighter.GuardActive ? 1 : 0,Time.deltaTime*24);
        float lean = preparing || QueuedStrike ? -.08f : .12f*thrust;
        art.transform.localPosition = home + new Vector3(side*(lean-kick),-fall*.47f,0);
        art.transform.localRotation = rest * Quaternion.Euler(0,0,side*(kick*75+fall*82));
        if (idle != null)
        {
            DrawFrame(preparing);
            art.transform.localPosition = home + new Vector3(side*(lean-kick-.06f*guardBlend),-.045f*guardBlend,0);
            art.transform.localRotation = rest * Quaternion.Euler(0,0,side*(kick*50-7*guardBlend));
        }
        if (down) return;
        float age = Time.time-strikeAt;
        if (preparing) Play("Attack",.18f);
        else if (fighter.GuardActive) Play("Block",blocked && reaction < 1 ? .72f : .52f);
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
        Vector3 point = cam.WorldToScreenPoint(transform.position + Vector3.up*1.45f);
        float y = Screen.height-point.y;
        if (fighter.team == Team.Enemy) y -= 36*scale;
        if (fighter.CanAct && fighter is ReactiveEnemyController enemy)
        {
            if (enemy.WindingUp)
                Tag(point.x,y-37*scale,"INCOMING   /   HOLD K",Gold,222*scale,scale);
            else if (enemy.CounterWindow && Time.time-strikeAt > .12f)
                Tag(point.x,y-37*scale,"COUNTER   /   J",Mint,182*scale,scale);
        }
        if (guardBlend > .01f)
        {
            Vector3 shield = cam.WorldToScreenPoint(transform.position + Vector3.right*Mathf.Sign(art.transform.localScale.x)*.56f);
            var tint = GUI.color;
            GUI.color = new Color(Mint.r,Mint.g,Mint.b,guardBlend);
            for (int i=-4; i<=4; i++)
            {
                float curve = Mathf.Sign(art.transform.localScale.x)*(16-i*i);
                GUI.DrawTexture(new Rect(shield.x+curve*scale,Screen.height-shield.y+i*9*scale,5*scale,10*scale),Texture2D.whiteTexture);
            }
            GUI.color = tint;
        }
        float burst = (Time.time-impactAt)/.16f;
        if (!PresentationSettings.ReducedEffects && burst >= 0 && burst < 1)
        {
            Vector3 center = cam.WorldToScreenPoint(transform.position + Vector3.right * Mathf.Sign(art.transform.localScale.x)*.35f);
            Vector2 pivot = new Vector2(center.x,Screen.height-center.y);
            var matrix = GUI.matrix;
            var saved = GUI.color;
            Color spark = preciseBlocked ? new Color32(215,255,249,255) : blocked ? Mint : Gold;
            spark.a = 1-burst;
            GUI.color = spark;
            for (int i=0; i<8; i++)
            {
                GUIUtility.RotateAroundPivot(45,pivot);
                GUI.DrawTexture(new Rect(pivot.x+(6+24*burst)*scale,pivot.y-2*scale,
                    (i%2==0 ? 18 : 10)*scale,4*scale),Texture2D.whiteTexture);
            }
            GUI.matrix = matrix;
            GUI.color = saved;
        }
        if (Time.time < cueUntil)
            Tag(point.x,y,cue,blocked && !down && (cue.StartsWith("BLOCK") || cue == "PERFECT BLOCK") ? Mint : Gold,182*scale,scale);
        else if (fighter.GuardActive)
            Tag(point.x,y,"GUARD",Mint,106*scale,scale);
        if (fighter is PlayerController player && clock && clock.IsPlaying && !clock.IsPaused)
        {
            float cx = Screen.width*.5f;
            label.normal.textColor = Color.white;
            GUI.Label(new Rect(Screen.width*.03f,0,120*scale,Screen.height*.05f),"PLAYER",label);
            GUI.Label(new Rect(Screen.width*.97f-120*scale,0,120*scale,Screen.height*.05f),"RIVAL",label);
            GUI.Label(new Rect(cx-64*scale,Screen.height*.035f,128*scale,Screen.height*.06f),
                clock.CurrentBeatIndex < 0 ? "READY" : "BEAT  " + (clock.CurrentBeatIndex+1),label);
            float top = Screen.height*.12f;
            label.fontSize = Mathf.RoundToInt(13*scale);
            string track = GameManager.selectedSong != null ? GameManager.selectedSong.songName : "";
            string bpm = clock.CurrentSongData != null ? Mathf.RoundToInt(clock.CurrentSongData.bpm)+" BPM" : "";
            GUI.Label(new Rect(cx-190*scale,top+20*scale,380*scale,24*scale),track+"   |   "+bpm,label);
            label.fontSize = Mathf.RoundToInt(16*scale);
            float distance = Mathf.Clamp01((float)clock.SecondsToBeat / Mathf.Max(.2f,clock.BeatInterval));
            var saved = GUI.color;
            GUI.color = new Color32(16,24,39,225);
            GUI.DrawTexture(new Rect(cx-136*scale,top,272*scale,14*scale),Texture2D.whiteTexture);
            float interval = Mathf.Max(.2f,clock.BeatInterval);
            float validWidth = 126*scale*Mathf.Clamp01(player.inputLeadSeconds/interval);
            float perfectWidth = 126*scale*Mathf.Clamp01(Fighter.PerfectWindow/interval);
            GUI.color = new Color32(28,92,82,255);
            GUI.DrawTexture(new Rect(cx-validWidth,top,2*validWidth,14*scale),Texture2D.whiteTexture);
            GUI.color = new Color32(122,93,47,255);
            GUI.DrawTexture(new Rect(cx-perfectWidth,top,2*perfectWidth,14*scale),Texture2D.whiteTexture);
            GUI.color = Gold;
            GUI.DrawTexture(new Rect(cx-2*scale,top-4*scale,4*scale,22*scale),Texture2D.whiteTexture);
            GUI.color = Mint;
            for (int sign=-1;sign<=1;sign+=2)
                GUI.DrawTexture(new Rect(cx+(sign*distance*126-4)*scale,top+2*scale,8*scale,10*scale),Texture2D.whiteTexture);
            GUI.color = saved;
            bool ready = clock.TryGetInputBeat(player.inputLeadSeconds,out _);
            bool precise = clock.TryGetInputBeat(Fighter.PerfectWindow,out _);
            string queued = player.QueuedAction == CombatAction.Attack ? "STRIKE QUEUED" :
                player.QueuedAction == CombatAction.Guard ? "GUARD QUEUED" : null;
            if (queued != null)
                Tag(cx,Screen.height-90*scale,queued,Mint,190*scale,scale);
            Tag(Screen.width*.5f,Screen.height-54*scale,
                precise ? "J  STRIKE    /    TAP K  PERFECT BLOCK" :
                ready ? "NOW    J  STRIKE     HOLD K  GUARD" : "WAIT FOR BEAT   /   HOLD K TO GUARD",
                ready ? Mint : Color.white,380*scale,scale);
        }
    }
}
