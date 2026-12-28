// What the one who ties herself on says, and when (-hold-the-rope, brief 389): four lines in all, each once, by where the rope's round stands (RopeRound): the two tugs as the rope is taken, the loop held out to whoever has free hands, a call to a friend who stands idle at the beam's end, and tomorrow. Plain sums.
using System.Collections.Generic;
using UnityEngine;

public sealed class RopeSpeaks
{
    public const float SpeaksFor = 2.2f, Idle = 1.5f, Calls = 2f, Again = 11f;

    public RopeOne? free;
    string line;
    float since = 99f, idles;
    bool first, asked, next;

    public bool Speaking => line != null && since < SpeaksFor;

    public bool Shows => idles > Idle;

    string Says(string words)
    {
        (line, since) = (words, 0f);
        return words;
    }

    public string Step(RopeKeeping k, RopeRound r, IReadOnlyList<RopeOne> crew, float dt)
    {
        since += dt;
        free = k.Free(crew);
        if (r.stage < RopeStage.Looks) first = asked = next = false;
        bool waits = r.outer >= 0 && r.stage is RopeStage.Goes or RopeStage.Leans && r.outBy > 3.6f && r.lean < 0.02f && r.low < 0.6f && r.lifts == 0;
        idles = waits ? idles + dt : Mathf.Min(idles, 0f);
        if (r.stage == RopeStage.Looks && !first && r.since is > 1.1f and < 4f && (first = true)) return Says(RopeFolk.First);
        if (k.offered && !asked && (asked = true)) return Says(RopeFolk.Asks);
        if (r.stage == RopeStage.Tomorrow && !next && r.since is > 0.3f and < 3f && (next = true)) return Says(RopeFolk.Next);
        if (idles <= Calls) return null;
        idles = -Again;
        return Says(RopeFolk.CallsOut);
    }
}
