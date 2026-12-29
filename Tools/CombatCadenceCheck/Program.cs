using System;
int Count(OpponentDifficulty level,int seed) {
    var policy=new OpponentPolicy(OpponentMode.Adaptive,level,seed);
    int count=0,reservedUntil=-1;
    for(int beat=0;beat<2000;beat++){
        bool free=beat>reservedUntil;
        var result=policy.Decide(beat,.5,0,true,true,strikeAvailable:free);
        if(!free && result.Action==CombatAction.Attack) throw new Exception("Recovery beat produced strike");
        if(result.Action==CombatAction.Attack){
            count++;
            reservedUntil=beat+(level==OpponentDifficulty.Easy?2:1);
        }
    }
    return count;
}
int easy=0,normal=0,hard=0;
for(int seed=0;seed<30;seed++){
    int e=Count(OpponentDifficulty.Easy,seed),n=Count(OpponentDifficulty.Standard,seed),h=Count(OpponentDifficulty.Hard,seed);
    if(!(e<n && n<h))throw new Exception($"Difficulty order seed {seed}: {e}/{n}/{h}");
    easy+=e;normal+=n;hard+=h;
}
Console.WriteLine($"30 seeds x 2000 beats: easy {easy}, standard {normal}, hard {hard}");
foreach(float side in new[]{-1f,1f}){
    float bound=5f, x=side*5.5f;
    if(HorizontalContact.ClampToArena(x,x,-bound,bound)!=x ||
       HorizontalContact.ClampToArena(x,x+side,-bound,bound)!=x ||
       Math.Abs(HorizontalContact.ClampToArena(x,x-side*.25f,-bound,bound)-(x-side*.25f))>1e-6)throw new Exception("Contraction regression");
}
Console.WriteLine("PASS: difficulty order, strike recovery, and contraction invariants");

foreach (float dt in new[] { 1f/30, 1f/50, 1f/60, 1f/120, .011f })
{
    var arc = new JumpArc();
    if (!arc.Begin() || arc.Begin()) throw new Exception("Double jump");
    float peak = 0, height = 0;
    bool falling = false;
    int steps = 0;
    while (arc.Airborne && steps++ < 200)
    {
        float previous = height;
        height = arc.Advance(dt);
        if (height < 0 || height > JumpArc.Apex+.001f || (falling && height > previous))
            throw new Exception("Flight curve");
        peak = Math.Max(peak,height);
        falling |= height < previous;
        if (arc.Advance(0) != height) throw new Exception("Pause moved fighter");
    }
    if (!falling || height != 0 || peak < JumpArc.Apex-.01f || !arc.Begin() ||
        Math.Abs(steps*dt-JumpArc.Duration)>dt+.001f) throw new Exception("Landing or restart");
}
foreach (int sign in new[] { -1,1 })
{
    float pad = HorizontalContact.EdgePadding(.5f,.5f,true);
    float limit = 5f*16/9-pad;
    float end = HorizontalContact.ClampToArena(-sign*limit,sign*20,-limit,limit);
    if (pad < .5f || pad > 1.1f || sign*end < 7.78f ||
        HorizontalContact.Facing(0,sign) != sign || HorizontalContact.Facing(-end,sign) != -sign)
        throw new Exception("Traversal or crossover");
}
Console.WriteLine("PASS: mirrored traversal, facing tie, jump at five tick rates, pause and landing");

// Reproduce Main's old inner blind spot and the defensive retreat from reach.
var probe = new OpponentPolicy(OpponentMode.Adaptive,OpponentDifficulty.Standard,42);
int retreats=0;
for(int b=0;b<32;b++){
    var d=probe.Decide(b,.5,0,true,true);
    if(d.Movement==MoveIntent.Retreat) retreats++;
    probe.Observe(b,CombatAction.Attack);
}
Console.WriteLine($"Main old interval against unit bodies: ({.6+.8-.6-.5:F2}, {.6+.8+.6+.5:F2}), defensive retreats {retreats}/32");
if(retreats!=0) throw new Exception("Unnecessary retreat within reach");

float extra=HorizontalContact.InnerExtension(.6f,.8f,1.2f);
foreach(int sign in new[]{1,-1}){
    float center=sign*(1.4f-extra/2);
    float reach=(1.2f+extra)/2+.5f;
    for(int i=0;i<=260;i++){
        float gap=i*.01f;
        if(i==250)continue; // touching boundaries are physics-engine dependent
        if((Math.Abs(sign*gap-center)<reach)!=(i<250))throw new Exception("Main strike envelope");
    }
}
var retry = new OpponentPolicy(OpponentMode.Adaptive,OpponentDifficulty.Standard,42);
retry.RecordStrike(false);
var reset = retry.Decide(0,1,0,true,true);
if(reset.Action!=CombatAction.Guard || reset.Movement!=MoveIntent.Approach)
    throw new Exception("Whiff response");

// Matched beat-level proxy, same-beat commit with shared recovery. No Unity collisions, precision timing, jumps or hitstun.
// Same player stream and energy per seed for each policy. Resolve before movement.
Console.WriteLine("tier,mode,profile,beats,swings,guards,blocks,hits,whiffs,recoveryBeats,outOfRange,dealt,taken,wins,correct,maxChain,playerAttempts,playerLegal");
foreach(OpponentDifficulty level in Enum.GetValues(typeof(OpponentDifficulty)))
foreach(OpponentMode mode in Enum.GetValues(typeof(OpponentMode)))
foreach(string profile in new[]{"spam","guard","move","alternate","mixed","random","edge","switch"}){
    int beats=0,swings=0,guards=0,blocks=0,hits=0,misses=0,open=0,far=0,dealt=0,taken=0,wins=0,correct=0,maxChain=0,playerAttempts=0,playerLegal=0;
    for(int seed=0;seed<30;seed++){
        var policy=new OpponentPolicy(mode,level,seed);
        var rng=new Random(seed+100);
        double gap=3;
        int locked=-1,playerLocked=-1,hp=100,other=100,chain=0;
        for(int b=0;b<72 && hp>0 && other>0;b++){
            beats++;
            double energy=.5+.45*Math.Sin(b*.35);
            bool range=gap<2.5,free=b>locked;
            if(!range)far++;
            var d=policy.Decide(b,energy,0,range,true,strikeAvailable:free);
            var act=profile switch {
                "spam"=>CombatAction.Attack, "guard"=>CombatAction.Guard,
                "move"=>b%4==0 ? CombatAction.Attack : CombatAction.Idle,
                "alternate"=>b%2==0 ? CombatAction.Attack : CombatAction.Guard,
                "mixed"=>rng.NextDouble()<.6 ? CombatAction.Attack : CombatAction.Guard,
                "random"=>(CombatAction)rng.Next(3),
                "edge"=>b%3==0 ? CombatAction.Idle : CombatAction.Attack,
                _=>b%16<8 ? CombatAction.Guard : CombatAction.Attack
            };
            if(act==CombatAction.Attack){
                playerAttempts++;
                if(b<=playerLocked)act=CombatAction.Idle;
                else {playerLegal++;playerLocked=b+1;}
            }
            if(d.Prediction.MostLikely==act)correct++;
            bool guard=d.Action==CombatAction.Guard;
            if(guard)guards++;
            if(d.Action==CombatAction.Attack){
                if(!free)throw new Exception("Illegal strike during recovery");
                swings++;
                policy.RecordStrike(range);
                if(range){
                    hits++;
                    int dmg=act==CombatAction.Guard?2:10;
                    dealt+=dmg;other-=dmg;
                }else misses++;
                locked=b+(level==OpponentDifficulty.Easy?2:1);
                maxChain=Math.Max(maxChain,++chain);
            }else{
                if(!free)open++;
                chain=0;
            }
            if(act==CombatAction.Attack && range){
                if(guard){blocks++;policy.RecordBlock();}
                int dmg=guard?2:10;
                taken+=dmg;hp-=dmg;
            }
            policy.Observe(b,act);
            if(d.Movement==MoveIntent.Approach)gap=Math.Min(gap,Math.Max(1.4,gap-1.5));
            if(d.Movement==MoveIntent.Retreat)gap+=1.3;
            if(profile=="edge" && b%3==0)gap=2.55;
            if(profile=="move")gap+=b%4<2?.9:-.65;
            gap=Math.Clamp(gap,0,8);
        }
        if(hp>other)wins++;
    }
    if(maxChain>1 || hits+misses!=swings)throw new Exception("Cadence or contact accounting");
    Console.WriteLine($"{level},{mode},{profile},{beats},{swings},{guards},{blocks},{hits},{misses},{open},{far},{dealt},{taken},{wins},{correct},{maxChain},{playerAttempts},{playerLegal}");
}

// Compare adaptation on an identical, untruncated stream with abrupt switches.
foreach(var mode in new[]{OpponentMode.BaselineAdaptive,OpponentMode.Adaptive}){
    var model=new OpponentPolicy(mode,OpponentDifficulty.Standard,42);
    int correct=0;
    for(int i=0;i<128;i++){
        var expected=i%16<8?CombatAction.Guard:CombatAction.Attack;
        var guess=model.Decide(i,.5,0,true,true).Prediction.MostLikely;
        if(guess==expected)correct++;
        model.Observe(i,expected);
    }
    Console.Error.WriteLine($"Switch sequence {mode}: {correct}/128");
}

foreach(var tier in new[]{OpponentDifficulty.Easy,OpponentDifficulty.Standard,OpponentDifficulty.Hard}){
    var policy=new OpponentPolicy(OpponentMode.Adaptive,tier,42);
    for(int beat=0;beat<2;beat++){
        policy.Decide(beat,.5,0,false,true);
        policy.RecordBlock();
        policy.RecordBlock();
        if(policy.ExpectPressure(beat+1)!=(beat==1 && tier!=OpponentDifficulty.Easy))
            throw new Exception("Prior contact pressure");
    }
    if(policy.ExpectPressure(3))throw new Exception("Stale pressure");
}

// Offline design probe only. Either side may start a visible hold on a legal beat.
// Historical 5D.4 offline charge prototype (not runtime rules; 5G.3 uses two recovery beats).
// Runtime charge and guard behavior are verified in the Unity PlayMode/Main fixtures.
foreach(int hold in new[]{0,1,2}){
    int total=0,chip=0,attempts=0,whiffs=0;
    var charge=new ChargeProbe();
    for(int b=0;b<72;b++){
        int damage=charge.Step(b,hold>0 && b%(hold+2)<hold,false);
        if(damage==0) continue;
        attempts++;
        if(attempts%4==0){whiffs++;continue;}
        total+=damage;chip+=(int)Math.Round(.2*damage);
    }
    Console.Error.WriteLine($"Historical charge prototype hold {hold}: attempts={attempts} whiffs={whiffs} full={total} chip={chip}");
}
var cancel=new ChargeProbe();
if(cancel.Step(0,true,false)!=0 || cancel.Step(1,false,true)!=0 || cancel.Step(2,false,false)!=10 ||
    cancel.Step(3,true,false)!=0 || cancel.Step(4,true,false)!=0 || cancel.Step(5,true,false)!=0 ||
    cancel.Step(6,false,false)!=0 || cancel.Step(7,false,false)!=10)throw new Exception("Charge conflict or timeout");
var release=new ChargeProbe();
if(release.Step(1,true,false)!=0 || release.Step(2,false,false)!=16 || release.Step(2,false,false)!=0 ||
   release.Step(3,false,false)!=0 || release.Step(4,false,false)!=10)throw new Exception("Charge recovery");

foreach(int sign in new[]{-1,1})
{
    var lesson=new TrainingLesson(-3*sign,3*sign);
    void Check(TrainingLesson.Step expected)
    {
        if(lesson.Current!=expected) throw new Exception($"Training expected {expected}, got {lesson.Current}");
    }
    lesson.Contact(true,false,false,0);
    Check(TrainingLesson.Step.Move);
    lesson.Observe(-2*sign,3*sign,false);
    Check(TrainingLesson.Step.Cross);
    lesson.Observe(4*sign,3*sign,false);
    Check(TrainingLesson.Step.Jump);
    lesson.Observe(4*sign,3*sign,true);
    Check(TrainingLesson.Step.Jump);
    lesson.Observe(4*sign,3*sign,false);
    Check(TrainingLesson.Step.Strike);
    if(lesson.Warn(4,true))throw new Exception("Premature attack");
    lesson.Contact(true,false,false,-1);
    Check(TrainingLesson.Step.Strike);
    lesson.Contact(true,false,false,2);
    if(!lesson.Warn(4,true)||lesson.Warn(5,true)||lesson.Warn(8,false))throw new Exception("Warning cadence");
    lesson.Contact(false,false,false,5);
    Check(TrainingLesson.Step.Guard);
    lesson.Contact(false,true,false,9);
    lesson.Contact(false,true,false,13);
    Check(TrainingLesson.Step.Perfect);
    lesson.Contact(false,true,true,17);
    lesson.Contact(true,false,false,17);
    lesson.Contact(true,false,false,19);
    Check(TrainingLesson.Step.Counter);
    lesson.Contact(false,true,false,21);
    lesson.Rebase(-3*sign,3*sign);
    lesson.Contact(true,false,false,22);
    lesson.Contact(false,false,false,25);
    lesson.Contact(true,false,false,26);
    Check(TrainingLesson.Step.Counter);
    lesson.Contact(false,true,false,29);
    lesson.Contact(true,false,false,30);
    Check(TrainingLesson.Step.Charge);
    lesson.Contact(true,false,false,34);
    Check(TrainingLesson.Step.Charge);
    lesson.Contact(true,false,false,38,true);
    Check(TrainingLesson.Step.Complete);
}
Console.Error.WriteLine("PASS: both sides, eight lesson steps, missed guards, early/late counters, rebase");

sealed class ChargeProbe
{
    int start=-1,last=-1,recover=-1;
    bool expired;
    internal int Step(int beat,bool held,bool interrupted)
    {
        if(beat<=last)return 0;
        last=beat;
        if(interrupted || expired || beat<=recover){
            start=-1;expired=held;return 0;
        }
        if(held){
            if(start<0)start=beat;
            if(beat-start>=2){expired=true;start=-1;}
            return 0;
        }
        if(start<0)return 10;
        int age=beat-start;start=-1;
        if(age>2)return 0;
        recover=beat+1;
        return age==1?16:22;
    }
}
