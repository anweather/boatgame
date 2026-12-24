// Which numbers one's own body goes by: the game's (BodyNumbers), or with -one-body those felt out on the page (BodyFelt) laid over them.
public static class OneBody
{
    public const string Flag = "-one-body";

    public static BodyNumbers Numbers(bool felt)
    {
        var n = new BodyNumbers();
        if (!felt) return n;
        var f = new BodyFelt();
        n.walkPace = f.walkPace;
        n.runTimesAsFast = f.runTimesAsFast;
        n.startsIn = f.startsIn;
        n.stopsIn = f.stopsIn;
        n.turnsRoundIn = f.turnsRoundIn;
        n.jumpSpeed = LeavesAt(f.jumpHigh, f.jumpHangs);
        n.fallsBy = PulledBy(f.jumpHigh, f.jumpHangs);
        n.jumpLateBy = f.jumpLateBy;
        n.jumpEarlyBy = f.jumpEarlyBy;
        n.steersInAir = f.steersInAir;
        n.keepsToGround = f.keepsToGround;
        n.stepUp = f.stepUp;
        n.slidesByStepsAt = f.slidesByStepsAt;
        n.stepsEaseIn = f.stepsEaseIn;
        n.hoistsUp = f.hoistsUp;
        n.ropeLadderPace = f.ropeLadderPace;
        n.swimPace = f.swimPace;
        n.swimHardTimesAsFast = f.swimHardTimesAsFast;
        n.floatsUpBy = f.floatsUpBy;
        n.headAboveWater = f.headAboveWater;
        n.haulsOutAfter = f.haulsOutAfter;
        n.diveOut = f.diveOut;
        n.diveUp = f.diveUp;
        n.waterStops = f.waterStops;
        n.divesLookingDown = f.divesLookingDown;
        n.diveKeepsLook = f.diveKeepsLook;
        n.haulsOntoRaftIn = f.haulsOntoRaftIn;
        n.haulsOntoHullIn = f.haulsOntoHullIn;
        n.posesIn = f.posesIn;
        n.liesBackIn = f.liesBackIn;
        n.headBobs = f.headBobs;
        n.headBobsRound = f.headBobsRound;
        n.stepLong = f.stepLong;
        n.stepLongerByPace = f.stepLongerByPace;
        n.landingDips = f.landingDips;
        n.waterEasesIn = f.waterEasesIn;
        return n;
    }

    public static LadderPace Ladders(bool felt)
    {
        var p = new LadderPace();
        if (!felt) return p;
        var f = new BodyFelt();
        p.up = f.ladderUp;
        p.upLaden = f.ladderUpLaden;
        p.downTimesAsFast = f.ladderDownTimesAsFast;
        p.pullsAtEachRung = f.ladderPullsAtEachRung;
        return p;
    }

    public static float LeavesAt(float high, float hangs) => 4f * high / hangs;

    public static float PulledBy(float high, float hangs) => 8f * high / (hangs * hangs);
}
