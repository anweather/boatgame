using System.Threading.Tasks;
using UnityEngine;

// What the city in the cave hands to the ears (-hollow with -town-sound), and with it the two ways there where they stand (-hollow-ways): how each sound comes round the corners of the rock (WaysHeard, joined on a worker and until then nothing is heard), how close the rock is and how the air draws, the Light and where it lies, what a step falls on, and that no sea, no open wind and no rain reach in.
public static class HollowHeard
{
    public const string List = "hollow";
    public const float Round = 620f, BoardsWithin = 0.4f, OnBoards = 1.2f;

    static bool Boards(Vector3 feet)
    {
        foreach (var site in HollowSites.All)
            if (!site.OnRock && Mathf.Abs(feet.y - site.at.y) < OnBoards && site.Off(feet.x, feet.z) < BoardsWithin) return true;
        return false;
    }

    public static TownHeard Of(Vector3 middle, System.Func<float> hour, System.Func<float> lit, System.Func<Vector3?> light)
    {
        if (!NewSounds.Town) return null;
        var ways = WaysInWorld.On ? LowWork.Run(() => WaysInWorld.Ways) : Task.FromResult<HollowWays>(null);
        var heard = LowWork.Run(() => HollowEarshot.Of(ways.Result));
        bool Near(Vector3 at) => (at - middle).sqrMagnitude < Round * Round;
        return TownHeard.Here = new TownHeard
        {
            town = List, corner = middle, within = Round, hour = hour, lit = lit, light = light,
            listens = ear => { if (heard.IsCompleted) heard.Result.Step(ear); },
            comes = at => heard.IsCompleted ? heard.Result.Comes(new Vector3((float)at[0], (float)at[1], (float)at[2])) : null,
            close = at => ways.IsCompleted ? HollowEarshot.CloseAt(ways.Result, at - middle) : 0f,
            draught = at => CavesHere.At(at)?.Air(at) ?? Vector3.zero,
            outside = at => Near(at) ? new TownHeard.Reaching(0f, 0f, 0f) : null,
            under = at => !Near(at) ? TownHeard.Footing.Unsaid : Boards(at - middle) ? TownHeard.Footing.OverNothing : TownHeard.Footing.Rock,
        };
    }
}
