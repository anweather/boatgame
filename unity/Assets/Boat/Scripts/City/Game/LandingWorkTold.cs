using System.Collections.Generic;
using UnityEngine;

// Those who work at a lashed city's landing told where (#1794, brief 570): each has a place of their own at what is landed, hung, weighed or sold on its square (LandingUse), the old at the places one sits. Who is left over when all places are taken works where the crowd puts them. Done once on the crowd's worker, after its people are known and before the crowd is made.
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
        foreach (var post in use.posts)
        {
            var (first, then) = post.does == LandingUse.Does.Sits ? (old, grown) : (grown, old);
            var from = first.Count > 0 ? first : then;
            if (from.Count == 0) break;
            given[from[0].index] = new CrowdPost(post.at, (post.toward - post.at).normalized, PoseOf(post.does));
            from.RemoveAt(0);
        }
        var town = folk.town;
        town.standing ??= new CrowdSettings();
        town.standing.worksAt = (p, part) => part.doing == Doing.Work && part.spot != null && part.spot == p.work && given.TryGetValue(p.index, out var post) ? post : null;
    }

    static bool Here(Person p, CityPlan plan) => p.work != null && p.work.kind == TalkSpotKind.Quay && (p.work.at - plan.quay).magnitude < LandingUse.QuayNear;
}
