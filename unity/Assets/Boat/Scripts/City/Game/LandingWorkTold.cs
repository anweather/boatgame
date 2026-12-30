using System.Collections.Generic;
using UnityEngine;

// Those who work at a lashed city's landing told where (#1794, brief 570): each has a place of their own at what is landed, hung, weighed or sold on its square (LandingUse), the old at the places one sits; a place nobody of the landing takes goes to somebody of the yard beside it. Whoever is left over and would work on the square with nothing before them works within the yard, and everybody walks round what stands there. Done once on the crowd's worker, after its people are known and before the crowd is made.
public static class LandingWorkTold
{
    public static CrowdPose PoseOf(LandingUse.Does does) => does switch
    {
        LandingUse.Does.Keeps => CrowdPose.Keeping,
        LandingUse.Does.Buys => CrowdPose.Buying,
        LandingUse.Does.Talks => CrowdPose.Standing,
        LandingUse.Does.Sits => CrowdPose.Sitting,
        _ => CrowdPose.AtWork,
    };

    public static void To(Folk folk, CityPlan plan, IslandShape shape)
    {
        var use = LandingUse.Of(plan, shape);
        if (use.posts.Count == 0) return;
        var given = new Dictionary<int, CrowdPost>();
        var old = folk.people.FindAll(p => Here(p, plan) && p.age == AgeBand.Old);
        var grown = folk.people.FindAll(p => Here(p, plan) && p.age != AgeBand.Old);
        var yard = folk.people.FindAll(p => p.work != null && p.work.kind == TalkSpotKind.Yard && p.age != AgeBand.Old && (p.work.at - plan.quay).magnitude < YardNear);
        foreach (var post in use.posts)
        {
            var (first, then) = post.does == LandingUse.Does.Sits ? (old, grown) : (grown, old);
            var from = first.Count > 0 ? first : then.Count > 0 ? then : yard;
            if (from.Count == 0) break;
            given[from[0].index] = new CrowdPost(post.at, (post.toward - post.at).normalized, PoseOf(post.does));
            from.RemoveAt(0);
        }
        var town = folk.town;
        town.standing ??= new CrowdSettings();
        town.standing.worksOff = p => (p - use.square.at).magnitude < use.square.radius + AboutTheSquare;
        foreach (var s in use.stands) Stands(town.ground, s, shape);
        town.standing.worksAt = (p, part) => part.doing == Doing.Work && part.spot != null && part.spot == p.work && given.TryGetValue(p.index, out var post) ? post : null;
    }

    const float YardNear = 90f, AboutTheSquare = 5f, Low = 0.3f;

    static void Stands(TownGround ground, LandingUse.Stand s, IslandShape shape)
    {
        if (ground == null) return;
        var by = Quaternion.Euler(0f, s.turn, 0f);
        foreach (var (centre, size, turn) in LandingKit.Bodies(s, p => shape.Height(p)))
        {
            if (size.y < Low || centre.y - size.y * 0.5f > 1.8f) continue;
            var on = by * centre;
            var front = by * turn * Vector3.forward;
            bool leans = Mathf.Abs(turn.w) < 0.9999f;
            ground.things.Add(new TalkBox { at = s.at + new Vector2(on.x, on.z), front = leans ? Vector2.up : new Vector2(front.x, front.z).normalized, width = leans ? LegRoom : size.x, depth = leans ? LegRoom : size.z, what = s.kind.ToString() });
        }
    }

    const float LegRoom = 0.5f;

    static bool Here(Person p, CityPlan plan) => p.work != null && p.work.kind == TalkSpotKind.Quay && (p.work.at - plan.quay).magnitude < LandingUse.QuayNear;
}
