using UnityEngine;

public class PlayerController : Fighter
{
    [Header("Movement")]
    public float moveSpeed = 5f;

    [Header("Arena Bounds")]
    public bool clampToCamera = true;
    public float clampPadding = 0.5f;
    public float minX = -8f;
    public float maxX = 8f;

    [Header("Combat")]
    public int attackDamage = 10;
    public Vector2 hitboxSize = new Vector2(1.2f, 1.0f);
    public Vector2 hitboxOffset = new Vector2(0.8f, 0f);
    public float timingRange = 0.25f;
    [Min(0f)] public float inputLeadSeconds = 0.20f;

    [Header("AI Tracking")]
    public PlayerModel playerModel;

    internal System.Func<(float Horizontal, bool Attack, bool Guard)> ReadInput { get; set; } = ReadLiveInput;

    internal System.Func<bool> GuardPressed { get; set; } = () => Input.GetKeyDown(Bindings.Guard);
    internal System.Func<bool> ReadChargeHeld { get; set; } = () => Input.GetKey(Bindings.Heavy);
    internal System.Func<bool> ReadAttackHeld { get; set; } = () => Input.GetKey(Bindings.Strike);
    readonly UnifiedAttackGesture unifiedGesture=new();
    internal bool UnifiedAttack { get; private set; }
    internal void ConfigureAttackControls(bool unified)
    {
        UnifiedAttack=unified;
        unifiedGesture.Reset();
    }
    bool chargeConsumed, wasChargeHeld;
    int pendingChargeStart = -1, pendingChargeRelease = -1;
    private CombatAction bufferedAction;
    private int? bufferedBeatIndex;

    private Camera cam;
    internal CombatAction QueuedAction => bufferedBeatIndex.HasValue ? bufferedAction : CombatAction.Idle;
    internal float EffectiveClampPadding => EdgePadding(clampPadding);
    internal System.Func<bool> JumpPressed { get; set; } = () => Input.GetKeyDown(Bindings.Jump);

    protected override void Awake()
    {
        base.Awake();
        cam = Camera.main;
    }

    void OnEnable() { AudioSync.OnBeat += OnBeat; }
    void OnDisable() { AudioSync.OnBeat -= OnBeat; }

    internal void OnBeat() => CommitBeat(AudioSync.Instance != null ? AudioSync.Instance.CurrentBeatIndex : -1);

    internal void CommitBeat(int beat)
    {
        if (!canAct) return;
        var action = bufferedAction;
        var target = bufferedBeatIndex;
        bool precise = HasPrecisePress(beat);
        ClearBufferedInput();
        bool startCharge = pendingChargeStart == beat && beat >= 0;
        bool releaseCharge = pendingChargeRelease == beat && beat >= 0;
        pendingChargeStart = pendingChargeRelease = -1;
        if (Charging)
        {
            if (releaseCharge && ReleaseCharge(beat,attackDamage,hitboxSize,hitboxOffset))
                action = CombatAction.Attack;
            else { ExpireCharge(beat); action = CombatAction.Idle; }
            playerModel?.ObserveBeat(beat,action);
            return;
        }
        if (startCharge && action != CombatAction.Guard && TryBeginCharge(beat))
        {
            playerModel?.ObserveBeat(beat,CombatAction.Idle);
            return;
        }
        if (!CanCommitAction || (target.HasValue && beat != target.Value)) action = CombatAction.Idle;

        if (action == CombatAction.Attack)
        {
            if (CanStrikeOnBeat(beat)) { MarkStrikeBeat(beat); Attack(); }
            else { action = CombatAction.Idle; if (view) view.Recovering(); }
        }
        else if (action == CombatAction.Guard) StartCoroutine(GuardForBeat(timingRange, precise));
        if (playerModel != null) playerModel.ObserveBeat(beat, action);
    }

    internal void ClearBufferedInput()
    {
        ClearPrecision();
        bufferedAction = CombatAction.Idle;
        bufferedBeatIndex = null;
    }

    internal override void CancelCharge()
    {
        base.CancelCharge();
        pendingChargeStart = pendingChargeRelease = -1;
        unifiedGesture.Reset();
    }
    protected override void ClearRoundState()
    {
        ClearBufferedInput();
        pendingChargeStart = pendingChargeRelease = -1;
        wasChargeHeld = false;
        chargeConsumed = true;
        unifiedGesture.Reset();
        if (playerModel != null) playerModel.ClearHistory();
    }

    void Update()
    {
        var audio = AudioSync.Instance;
        if (!canAct || (audio != null && audio.IsPaused)) return;

        var (horizontal, attack, guard) = ReadInput();
        if(UnifiedAttack) { UpdateUnified(audio,horizontal,attack,guard); return; }
        bool held = ReadChargeHeld();
        int chargeTarget = -1;
        bool window = audio && audio.TryGetInputBeat(inputLeadSeconds,out chargeTarget);
        if (!held)
        {
            if (wasChargeHeld)
            {
                pendingChargeStart = -1;
                if (Charging)
                {
                    if (window && chargeTarget > ChargeBeat && chargeTarget <= ChargeBeat+2)
                        pendingChargeRelease = chargeTarget;
                    else CancelCharge();
                }
            }
            chargeConsumed = false;
        }
        if (guard)
        {
            if (Charging || pendingChargeStart >= 0) CancelCharge();
            if (held) chargeConsumed = true;
        }
        else if (held && !chargeConsumed && !Charging && window && CanStrikeOnBeat(chargeTarget))
        {
            pendingChargeStart = chargeTarget;
            chargeConsumed = true;
            ClearBufferedInput();
        }
        wasChargeHeld = held;
        MoveHorizontally(horizontal, Time.deltaTime);
        // Jump wins simultaneous input. Attacks and guards require a grounded fighter.
        if (JumpPressed() && TryJump()) { pendingChargeStart = -1; return; }
        if (Airborne || Charging || pendingChargeStart >= 0) return;
        if (guard && GuardPressed()) SampleGuardPress(audio);
        if ((attack || guard) && audio != null && audio.TryGetInputBeat(inputLeadSeconds, out int beatIndex))
            BufferCombatInput(attack, guard, beatIndex);
        else if (attack && audio && audio.IsPlaying && view)
            view.OffBeat();
    }

    void UpdateUnified(AudioSync audio,float horizontal,bool pressed,bool guard)
    {
        MoveHorizontally(horizontal,Time.deltaTime);
        if(JumpPressed() && TryJump()) { CancelCharge(); return; }
        if(Airborne || guard || GuardActive)
        {
            CancelCharge();
            if(!Airborne && guard)
            {
                if(GuardPressed()) SampleGuardPress(audio);
                if(audio && audio.TryGetInputBeat(inputLeadSeconds,out int target))
                    BufferCombatInput(false,true,target);
            }
            return;
        }
        // Release already queued for this beat; guard can still cancel it above.
        if(pendingChargeRelease>=0) return;
        int beat=-1;
        if(!audio || !audio.TryGetInputBeat(inputLeadSeconds,out beat)) beat=-1;
        bool legal=beat>=0 && CanStrikeOnBeat(beat);
        var intent=unifiedGesture.Sample(ReadAttackHeld(),pressed,Time.unscaledTimeAsDouble,beat,legal,Charging,ChargeBeat);
        switch(intent)
        {
            case UnifiedAttackGesture.Intent.Light:
                BufferCombatInput(true,false,beat);
                break;
            case UnifiedAttackGesture.Intent.StartCharge:
                pendingChargeStart=beat;
                ClearBufferedInput();
                break;
            case UnifiedAttackGesture.Intent.ReleaseHeavy:
                pendingChargeRelease=beat;
                break;
            case UnifiedAttackGesture.Intent.CancelCharge:
                CancelCharge();
                break;
        }
    }

    private static (float Horizontal, bool Attack, bool Guard) ReadLiveInput() =>
        (Bindings.Horizontal, Input.GetKeyDown(Bindings.Strike), Input.GetKey(Bindings.Guard));

    internal void MoveHorizontally(float direction, float deltaTime)
    {
        if (!canAct) return;
        if (animator != null)
            animator.SetBool("isWalking", direction != 0f);

        float dx = HitReaction || Charging ? 0 : direction * moveSpeed * deltaTime;
        float left = minX;
        float right = maxX;
        if (clampToCamera && cam != null)
        {
            float halfW = cam.orthographicSize * cam.aspect;
            left = cam.transform.position.x - halfW + EffectiveClampPadding;
            right = cam.transform.position.x + halfW - EffectiveClampPadding;
        }
        float currentX = transform.position.x;
        float nextX = HorizontalContact.ClampToArena(currentX, currentX + dx, left, right);
        dx = nextX - currentX;
        if (dx != 0f) SetHorizontalPosition(nextX);

        AutoFaceToOpponent();
    }

    internal void BufferCombatInput(bool attackPressed, bool blockPressed, int? beatIndex = null)
    {
        if (!canAct || Airborne || Charging || (!attackPressed && !blockPressed)) return;
        // A recovering strike cannot displace a legal buffered guard.
        if (attackPressed && !blockPressed && beatIndex.HasValue && !StrikeRecoveredForBeat(beatIndex.Value))
        {
            if (view) view.Recovering();
            return;
        }
        // Latest input wins; block wins if both are pressed in the same frame.
        if (!blockPressed) ClearPrecision();
        bufferedAction = blockPressed ? CombatAction.Guard : CombatAction.Attack;
        bufferedBeatIndex = beatIndex;
    }

    void Attack()
    {
        AutoFaceToOpponent();
        PerformFlash(Color.yellow, 0.1f); 

        Vector2 off = hitboxOffset;
        off.x = Mathf.Abs(off.x) * (facingRight ? 1 : -1);
        SpawnHitbox(attackDamage, 0.12f, hitboxSize, off);

    }
}


// The same bindings drive gameplay, coaching, the guide and the pause screen.
internal static class Bindings
{
    internal static readonly string[] Actions={"MOVE LEFT","MOVE RIGHT","JUMP","LIGHT ATTACK","HEAVY ATTACK","GUARD","PAUSE"};
    static readonly KeyCode[] defaults={KeyCode.A,KeyCode.D,KeyCode.Space,KeyCode.J,KeyCode.H,KeyCode.K,KeyCode.Escape};
    static readonly KeyCode[] keys=(KeyCode[])defaults.Clone();
    const string Pref="BB.controls.v1";
    static string LocalFile=>System.IO.Path.Combine(Application.dataPath,"..","BeatBrawler-controls.txt");
    static string Load()
    {
        if(!Application.isEditor && System.IO.File.Exists(LocalFile))
        {
            try
            {
                using (var reader = System.IO.File.OpenText(LocalFile))
                {
                    var buffer = new char[MaxLength + 1];
                    int count = reader.ReadBlock(buffer, 0, buffer.Length);
                    if (count <= MaxLength) return new string(buffer, 0, count);
                }
            }
            catch(System.Exception e) when(e is System.IO.IOException || e is System.UnauthorizedAccessException) { }
        }
        return PlayerPrefs.GetString(Pref,"");
    }
    const int MaxLength = 128;
    static Bindings()
    {
        if (TryDecode(Load(), out var decoded)) decoded.CopyTo(keys, 0);
    }

    internal static bool TryDecode(string value, out KeyCode[] decoded)
    {
        decoded = null;
        if (string.IsNullOrEmpty(value) || value.Length > MaxLength) return false;
        var saved = value.Split(',');
        if (saved.Length != defaults.Length) return false;
        var candidate = new KeyCode[saved.Length];
        for (int i = 0; i < saved.Length; i++)
        {
            if (!System.Enum.TryParse(saved[i], out KeyCode key) || key.ToString() != saved[i] ||
                !Allowed(key, i) || System.Array.IndexOf(candidate, key, 0, i) >= 0) return false;
            candidate[i] = key;
        }
        decoded = candidate;
        return true;
    }
    internal static KeyCode Jump=>keys[2];
    internal static KeyCode Strike=>keys[3];
    internal static KeyCode Heavy=>keys[4];
    internal static KeyCode Guard=>keys[5];
    internal static KeyCode Pause=>keys[6];
    static bool Held(int i,KeyCode arrow)=>Input.GetKey(keys[i]) ||
        (keys[i]==defaults[i] && System.Array.IndexOf(keys,arrow)<0 && Input.GetKey(arrow));
    internal static float Horizontal=>(Held(1,KeyCode.RightArrow)?1f:0f)-(Held(0,KeyCode.LeftArrow)?1f:0f);
    internal static string Name(int i)
    {
        var k=keys[i];
        if(k>=KeyCode.Alpha0 && k<=KeyCode.Alpha9) return ((int)k-(int)KeyCode.Alpha0).ToString();
        return k==KeyCode.Escape?"ESC":k.ToString().Replace("Arrow","").Replace("LeftShift","L SHIFT").Replace("RightShift","R SHIFT").ToUpperInvariant();
    }
    static bool Allowed(KeyCode k,int i)=>(k>=KeyCode.A && k<=KeyCode.Z) ||
        (k>=KeyCode.Alpha0 && k<=KeyCode.Alpha9) || (k>=KeyCode.UpArrow && k<=KeyCode.LeftArrow) ||
        k==KeyCode.Space || k==KeyCode.LeftShift || k==KeyCode.RightShift || (i==6 && k==KeyCode.Escape);
    internal static string Assign(int i,KeyCode key)
    {
        if(i < 0 || i >= keys.Length) return "Unknown action.";
        if(!Allowed(key,i)) return "Use a letter, number, arrow, Shift or Space.";
        int other=System.Array.IndexOf(keys,key);
        if(other>=0 && other!=i) return Name(other)+" is assigned to "+Actions[other]+".";
        keys[i]=key;
        return Save();
    }
    internal static string Reset() { defaults.CopyTo(keys,0); return Save(); }
    static string Save()
    {
        try {
            string value=string.Join(",",keys);
            if(!Application.isEditor && System.IO.File.Exists(LocalFile)) return SaveLocal(value);
            PlayerPrefs.SetString(Pref,value);
            PlayerPrefs.Save();
            return "Controls saved.";
        }
        catch(PlayerPrefsException) { return SaveLocal(string.Join(",",keys)); }
    }
    static string SaveLocal(string value)
    {
        if(!Application.isEditor)
        {
            try { System.IO.File.WriteAllText(LocalFile,value); return "Controls saved."; }
            catch(System.Exception e) when(e is System.IO.IOException || e is System.UnauthorizedAccessException) { }
        }
        return "Applied for this session. Saving unavailable.";
    }
}
