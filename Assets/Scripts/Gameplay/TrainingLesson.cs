// Uses completed movement and contacts. No input polling or independent beat timer.
internal sealed class TrainingLesson
{
    internal enum Step { Move, Cross, Jump, Strike, Guard, Perfect, Counter, Charge, Complete }
    internal Step Current { get; private set; }
    internal bool Done => Current == Step.Complete;
    internal bool Sparring => Current >= Step.Guard && Current <= Step.Counter;
    float start, side;
    bool lifted;
    int counterBeat=-1;

    internal TrainingLesson(float player,float rival) => Rebase(player,rival);

    internal void Rebase(float player,float rival)
    {
        start=player;
        side=player<rival ? -1 : 1;
        lifted=false;
        counterBeat=-1;
    }

    internal void Observe(float player,float rival,bool airborne)
    {
        if(Current==Step.Move && System.Math.Abs(player-start)>=.8f) Current=Step.Cross;
        if(Current==Step.Cross && (player-rival)*side<-.25f && !airborne) Current=Step.Jump;
        if(Current!=Step.Jump) return;
        if(airborne) lifted=true;
        else if(lifted) Current=Step.Strike;
    }

    internal bool Warn(int beat,bool inRange) => Sparring && inRange && beat>=0 && beat%4==0;

    internal void Contact(bool fromPlayer,bool blocked,bool perfect,int beat,bool heavy=false)
    {
        if(beat<0) return;
        if(fromPlayer)
        {
            if(!blocked && Current==Step.Strike) Current=Step.Guard;
            else if(!blocked && Current==Step.Counter && counterBeat==beat) Current=Step.Charge;
            else if(!blocked && heavy && Current==Step.Charge) Current=Step.Complete;
            return;
        }
        if(Current==Step.Guard && blocked && !perfect) Current=Step.Perfect;
        else if(Current==Step.Perfect && blocked && perfect) Current=Step.Counter;
        if(Current==Step.Counter) counterBeat=blocked ? beat+1 : -1;
    }

    internal string Hint(int beat,bool reachable)
    {
        if(Current>=Step.Strike && !Done && !reachable) return $"Move within sword range using {Bindings.Name(0)} or {Bindings.Name(1)}.";
        return Current switch {
            Step.Move => $"Hold {Bindings.Name(0)} or {Bindings.Name(1)} to move.",
            Step.Cross => "Walk through your rival to switch sides. Watch both fighters turn.",
            Step.Jump => $"Press {Bindings.Name(2)} and land. You can steer with {Bindings.Name(0)} and {Bindings.Name(1)}.",
            Step.Strike => $"Tap {Bindings.Name(3)} as the markers enter the green zone. Land a hit.",
            Step.Guard => $"Hold {Bindings.Name(5)} before the warning to block. A regular block takes 2 damage.",
            Step.Perfect => $"Release {Bindings.Name(5)}. On the warning, tap {Bindings.Name(5)} as the markers reach gold.",
            Step.Counter when counterBeat==beat+1 => $"Release {Bindings.Name(5)} and tap {Bindings.Name(3)} in green for the very next beat.",
            Step.Counter => "Stay close. Block the next swing, then strike on the following beat.",
            Step.Charge => $"Hold {Bindings.Name(4)} through a beat. Release in green within two beats to land a heavy hit.",
            _ => "Training complete"
        };
    }
}
