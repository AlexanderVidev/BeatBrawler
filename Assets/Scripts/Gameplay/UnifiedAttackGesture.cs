// Experimental J tap/hold interpretation. All intents still target the shared
// input window and are committed only by the existing PlayerController beat path.
internal sealed class UnifiedAttackGesture
{
    internal const double HoldSeconds=.120;
    internal enum Intent { None, Light, StartCharge, ReleaseHeavy, CancelCharge }
    bool requireRelease=true, down, reserved;
    double pressedAt;
    int pressBeat=-1;

    internal void Reset()
    {
        requireRelease=true;
        down=reserved=false;
        pressBeat=-1;
    }

    internal Intent Sample(bool held,bool pressed,double now,int beat,bool strikeLegal,bool charging,int chargeBeat)
    {
        if(requireRelease)
        {
            if(!held && !pressed) requireRelease=false;
            return Intent.None;
        }
        if(!down && (held || pressed))
        {
            down=true;
            reserved=false;
            pressedAt=now;
            pressBeat=strikeLegal ? beat : -1;
        }
        if(!down) return Intent.None;
        double age=now-pressedAt;
        if(!held)
        {
            down=false;
            if(charging)
                return beat>chargeBeat && beat<=chargeBeat+2 ? Intent.ReleaseHeavy : Intent.CancelCharge;
            if(reserved) return Intent.CancelCharge;
            // A tap must begin AND end in the same legal window. A late release
            // does not leak into the next beat or become a light attack after charging.
            if(age<HoldSeconds && pressBeat>=0 && pressBeat==beat && strikeLegal)
                return Intent.Light;
            return Intent.None;
        }
        if(!reserved && !charging && age>=HoldSeconds && beat>=0 && strikeLegal)
        {
            reserved=true;
            return Intent.StartCharge;
        }
        return Intent.None;
    }
}
