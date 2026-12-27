using System.Collections.Generic;
using UnityEngine;

// What a town's squares ask of its people (#1790): a counter wants its keeper, a stall its buyers, a spout somebody with a bucket, a seat somebody to sit on it, each a place, the hours and who would do it. Who answers is the nearest who lives by it, one not asked yet before one who is, and nobody more than twice a day or without two hours between, so nobody is added; a keeper leaves other work for it. DayPlanner puts the hour in the person's own day, so rain sends them home as it does everybody, and CityCrowd stands them exactly there.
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
    public const string CarriedLamp = "lamp";
    public const float MostMetres = 170f, OldNearer = 80f, LampFrom = 17.75f, AskedAlready = 60f, Between = 2f;
    public const int MostCalls = 2;

    public static bool HomeWithALamp(TownCall call, float hour) => hour >= LampFrom && hour > (call.from + call.to) * 0.5f;

    public static Dictionary<int, List<TownCall>> Answered(TalkTown town, List<Person> people)
    {
        var answers = new Dictionary<int, List<TownCall>>();
        if (town.ground == null || town.ground.calls.Count == 0) return answers;
        foreach (var call in town.ground.calls)
        {
            Person best = null;
            float least = float.MaxValue;
            foreach (var p in people)
            {
                var own = answers.TryGetValue(p.index, out var given) ? given : null;
                if (p.home == null || !Would(p, call) || own != null && !Room(own, call)) continue;
                float work = p.work == null || call.keeps || p.age != AgeBand.Grown ? 0f : (p.work.at - call.stand).magnitude, away = Mathf.Max(work, (p.home.at - call.stand).magnitude) - (call.seated && p.age == AgeBand.Old ? OldNearer : 0f);
                float far = away + (own != null ? AskedAlready : 0f);
                if (away >= MostMetres || far >= least) continue;
                least = far;
                best = p;
            }
            if (best == null) continue;
            if (!answers.TryGetValue(best.index, out var calls)) answers[best.index] = calls = new List<TownCall>();
            calls.Add(call);
        }
        return answers;
    }

    static bool Room(List<TownCall> own, TownCall call) => own.Count < MostCalls && own.TrueForAll(o => call.from >= o.to + Between || call.to <= o.from - Between);

    static bool Would(Person p, TownCall call)
    {
        if (p.keeper || p.lodger) return false;
        if (call.keeps) return p.age == AgeBand.Grown;
        return call.doing == Doing.Errand || p.age != AgeBand.Child;
    }
}
