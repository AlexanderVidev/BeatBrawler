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
    bool blocked, down, wasGuarding;
    GUIStyle label;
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
        down = wasGuarding = false;
        impactAt = deathAt = strikeAt = -10;
        cueUntil = 0;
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

    public void Impact(bool guarded, int amount)
    {
        blocked = guarded;
        impactAt = Time.time;
        cue = (guarded ? "BLOCK  CHIP  -" : "HIT  -") + amount;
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
        art.transform.localPosition = home + new Vector3(-side*kick,-fall*.47f,0);
        art.transform.localRotation = rest * Quaternion.Euler(0,0,side*(kick*75+fall*82));
        if (down) return;
        float age = Time.time-strikeAt;
        if (fighter.GuardActive) Play("Block",blocked && reaction < 1 ? .72f : .52f);
        else if (age < .27f) Play("Attack",Mathf.Lerp(.32f,.98f,age/.27f));
        else if (strikeAt > -9 || wasGuarding)
        {
            Play("Stand",0);
            strikeAt = -10;
        }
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

    void OnGUI()
    {
        if (Event.current.type != EventType.Repaint || !fighter || !art || !art.isVisible) return;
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
        if (Time.time < cueUntil)
            Tag(point.x,y,cue,blocked && !down && cue.StartsWith("BLOCK") ? Mint : Gold,182*scale,scale);
        else if (fighter.GuardActive)
            Tag(point.x,y,"GUARD",Mint,106*scale,scale);
        if (fighter is PlayerController player && clock && clock.IsPlaying && !clock.IsPaused)
        {
            bool ready = clock.TryGetInputBeat(player.inputLeadSeconds,out _);
            Tag(Screen.width*.5f,Screen.height-54*scale,
                ready ? "NOW    J  STRIKE     HOLD K  GUARD" : "WAIT FOR BEAT   /   HOLD K TO GUARD",
                ready ? Mint : Color.white,380*scale,scale);
        }
    }
}
