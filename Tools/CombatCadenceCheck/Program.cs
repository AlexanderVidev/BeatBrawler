using System;
int Count(OpponentDifficulty level,int seed) {
    var policy=new OpponentPolicy(OpponentMode.Adaptive,level,seed);
    int count=0,reservedUntil=-1;
    for(int beat=0;beat<2000;beat++){
        bool free=beat>reservedUntil;
        var result=policy.Decide(beat,.5,0,true,free);
        if(!free && result.Action!=CombatAction.Idle) throw new Exception("Reserved beat produced action");
        if(result.Action==CombatAction.Attack){
            count++;
            reservedUntil=beat+(level==OpponentDifficulty.Easy?3:2);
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
Console.WriteLine("PASS: difficulty order, reserved actions, and contraction invariants");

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
