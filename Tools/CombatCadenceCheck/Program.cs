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
