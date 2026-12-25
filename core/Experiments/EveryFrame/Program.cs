// What every frame pays for (brief 341): the game's plain rules called as the game calls them, with the game's own numbers, in microseconds and bytes a frame: dotnet run -c Release --project core/Experiments/EveryFrame -- [ground] [raft] [people] [fog] [sea] [hills] [plants] [cliffs] [charts] [shadow] [valley]
using System;
using System.Linq;

public static class EveryFrameProgram
{
    public static int Main(string[] args)
    {
        var timed = new Timed();
        bool All(string name) => args.Length == 0 || args.Contains(name);
        if (All("raft")) RaftOnSand.Time(timed);
        if (All("ground")) GroundUnderfoot.Time(timed);
        if (All("people")) Villagers.Time(timed);
        if (All("fog")) FogAbout.Time(timed);
        if (All("sea")) AtSea.Time(timed);
        if (All("hills")) TheRest.Hills(timed);
        if (All("plants")) TheRest.Plants(timed);
        if (All("cliffs")) TheRest.Cliffs(timed);
        if (All("charts")) TheRest.Charts(timed);
        if (All("shadow")) TheRest.Shadow(timed);
        if (All("valley")) TheRest.Valley(timed);
        timed.Dearest();
        return 0;
    }
}
