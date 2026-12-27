using System.Collections.Generic;
using UnityEngine;

// What a town's squares ask of its people (#1790): a counter wants its keeper, a stall its buyers, a spout somebody with a bucket, a seat somebody to sit on it, each a place, the hours and who would do it. Who answers is the nearest who lives by it and has not been asked, so nobody is added; a keeper leaves other work for it. DayPlanner puts the hour in the person's own day, so rain sends them home as it does everybody, and CityCrowd stands them exactly there.
public sealed class TownCall
{
    public Vector2 stand, heading = Vector2.up;
    public float from, to;
    public Doing doing;
    public CrowdPose pose;
    public string why;
    public bool keeps, seated;
    public TalkSpot spot;
}

public static class TownCalls
{
    public const float MostMetres = 170f, OldNearer = 80f;

    public static Dictionary<int, TownCall> Answered(TalkTown town, List<Person> people)
    {
        var answers = new Dictionary<int, TownCall>();
        if (town.ground == null || town.ground.calls.Count == 0) return answers;
        foreach (var call in town.ground.calls)
        {
            Person best = null;
            float least = MostMetres;
            foreach (var p in people)
            {
                if (p.home == null || answers.ContainsKey(p.index) || !Would(p, call)) continue;
                float work = p.work == null || call.keeps || p.age != AgeBand.Grown ? 0f : (p.work.at - call.stand).magnitude, far = Mathf.Max(work, (p.home.at - call.stand).magnitude) - (call.seated && p.age == AgeBand.Old ? OldNearer : 0f);
                if (far >= least) continue;
                least = far;
                best = p;
            }
            if (best != null) answers[best.index] = call;
        }
        return answers;
    }

    static bool Would(Person p, TownCall call)
    {
        if (p.keeper || p.lodger) return false;
        if (call.keeps) return p.age == AgeBand.Grown;
        return call.doing == Doing.Errand || p.age != AgeBand.Child;
    }
}
