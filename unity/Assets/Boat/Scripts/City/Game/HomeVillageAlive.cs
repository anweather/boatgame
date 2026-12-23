using System.Collections.Generic;
using UnityEngine;

// The home village alive for a day (#149): the talk's own twenty-four with their days and reasons (TalkTowns.Home, Folk, CityCrowd), each one of the forty people by name (HomeCast), their stays put at their own places (HomePosts) and the ways between them walked, handed to VillageLife, which says what each is doing at any second. The noon at home is spent out of doors, before the house or by the fire; rain and a storm send everybody in, as their days already say.
public sealed class HomeVillageAlive
{
    public const float NoonFrom = 10.5f, NoonTo = 15.5f, StrollShare = 0.41f, Ambles = 1.15f, Steps = 0.35f, Lifted = 0.03f, FloorReach = 0.35f;

    public readonly HomeVillagePlan plan;
    public readonly CityCrowd crowd;
    public readonly VillageLife life;
    public readonly int day;
    public readonly float secondsAnHour;

    public Folk Folk => crowd.folk;

    HomeVillageAlive(HomeVillagePlan plan, CityCrowd crowd, VillageLife life, int day)
    {
        this.plan = plan;
        this.crowd = crowd;
        this.life = life;
        this.day = day;
        secondsAnHour = (float)(crowd.folk.settings.daySeconds / 24.0);
    }

    public static HomeVillageAlive Of(IslandPlan island, PeopleRows rows, IReadOnlyDictionary<string, PersonFrame> frames, int day, DaySky sky = null)
    {
        var plan = HomeVillageLaid.PlanOf(island);
        return Of(plan, Crowd(TalkTowns.Home(island), plan), rows, frames, day, sky);
    }

    public static CityCrowd Crowd(TalkTown town, HomeVillagePlan plan)
    {
        town.habits.strollShare = StrollShare;
        town.standing.posted = (p, part) => PostOf(p.index, part) is { } h ? new CrowdPost(plan.site.At(h.u, h.v) + Ahead(plan, h) * Before(h), Ahead(plan, h), h.posture is Posture.Stand ? CrowdPose.AtWork : CrowdPose.Sitting) : null;
        return new CityCrowd(new Folk(town), town.standing);
    }

    static float Before(HomePost h) => h.ring ? HomePosts.RingRadius : new LivePost { posture = h.posture }.Approach.z;

    static Vector2 Ahead(HomeVillagePlan plan, HomePost h) => HomeVillageSite.Compass(h.turn + plan.site.Facing);

    public static HomePost PostOf(int who, DayPart part)
    {
        if (who >= HomeCast.Count || part.Walking) return null;
        HomeWhen? when = part.doing switch
        {
            Doing.Work => part.from < 12f ? HomeWhen.Morning : HomeWhen.After,
            Doing.Play => part.from < 12.5f ? HomeWhen.Play : HomeWhen.PlayLate,
            Doing.Rest => part.spot != null ? HomeWhen.Shade : HomeWhen.Noon,
            Doing.Great => HomeWhen.Fire,
            Doing.Home when part.from >= NoonFrom && part.to <= NoonTo => HomeWhen.Noon,
            _ => null,
        };
        if (when is not { } w) return null;
        return HomePosts.Of(who, w) ?? (w == HomeWhen.Shade ? HomePosts.Of(who, HomeWhen.Noon) : null);
    }

    public static HomeVillageAlive Of(HomeVillagePlan plan, CityCrowd crowd, PeopleRows rows, IReadOnlyDictionary<string, PersonFrame> frames, int day, DaySky sky = null)
    {
        float hour = (float)(crowd.folk.settings.daySeconds / 24.0);
        var cast = HomeCast.Rows(rows);
        var people = new List<LivePerson>();
        var posts = new Dictionary<HomePost, LivePost>();
        foreach (var p in crowd.folk.people)
        {
            var one = new LivePerson { index = p.index, name = p.name, row = cast[p.index], frame = frames[cast[p.index].model] };
            CrowdStay? last = null;
            foreach (var s in crowd.Stays(p, day, sky))
            {
                if (s.path != null)
                {
                    var walk = Walked(plan, p, s, last, hour);
                    if (walk.Metres < Steps) continue;
                    float leaves = Mathf.Max(walk.from, walk.to - walk.Metres / Ambles);
                    if (one.stays.Count > 0 && one.stays[one.stays.Count - 1].to > walk.from - 1f) one.stays[one.stays.Count - 1].to = leaves;
                    walk.from = leaves;
                    one.stays.Add(walk);
                    continue;
                }
                last = s;
                if (PostOf(p.index, s.part) is not { } h) continue;
                if (!posts.TryGetValue(h, out var post)) posts[h] = post = Live(plan, h);
                if (one.stays.Count > 0 && one.stays[one.stays.Count - 1].post == post) one.stays[one.stays.Count - 1].to = s.to * hour;
                else one.stays.Add(new LiveStay { from = s.from * hour, to = s.to * hour, post = post });
            }
            people.Add(one);
        }
        return new HomeVillageAlive(plan, crowd, new VillageLife(plan.site.seed, people), day);
    }

    public static float Ground(HomeVillagePlan plan, Vector2 p)
    {
        var site = plan.site;
        var l = p - site.dockFrom;
        float along = Vector2.Dot(l, site.toSea), across = Mathf.Abs(Vector2.Dot(l, site.Side));
        bool dock = along > -0.5f && along < site.dockLength + HomeVillageSite.HeadLong && across < (along > site.dockLength ? HomeVillageSite.HeadHalfWide : HomeVillageSite.DockWide * 0.5f);
        float ground = plan.Ground(p);
        if (dock) return Mathf.Max(ground, HomeVillageSite.DeckUp);
        var sails = site.Local(p) - site.Local(plan.Piece(HomePieceKind.Loom).at);
        float in_ = Mathf.Min(HomeVillageKit.SailsWide * 0.5f - Mathf.Abs(sails.x), HomeVillageKit.SailsDeep * 0.5f - Mathf.Abs(sails.y));
        return ground + HomePosts.SailFloor * Mathf.Clamp01(in_ / FloorReach);
    }

    static LivePost Live(HomeVillagePlan plan, HomePost h)
    {
        var at = plan.site.At(h.u, h.v);
        float ground = h.up > 0f ? plan.Ground(at) + h.up : Ground(plan, at);
        var post = new LivePost { at = new Vector3(at.x, ground, at.y), heading = Ahead(plan, h), seat = h.seat, steady = h.steady, posture = h.posture, acts = h.acts, place = h.place, circle = h.circle, speaks = !h.quiet, teller = h.teller, roofed = h.up == HomePosts.SailFloor };
        if (!h.ring) return post;
        post.ringRadius = HomePosts.RingRadius;
        post.ringAt = new Vector3(plan.site.middle.x, plan.Ground(plan.site.middle), plan.site.middle.y);
        post.ringFrom = h.chaser ? -0.42f : 0f;
        post.chaser = h.chaser;
        return post;
    }

    static LiveStay Walked(HomeVillagePlan plan, Person p, CrowdStay s, CrowdStay? last, float hour)
    {
        var path = new List<Vector3>();
        for (int i = 0; i < s.path.Count; i++)
        {
            if (i > 0)
            {
                int parts = Mathf.CeilToInt((s.path[i] - s.path[i - 1]).magnitude / 0.8f);
                for (int k = 1; k < parts; k++) path.Add(On(plan, Vector2.Lerp(s.path[i - 1], s.path[i], k / (float)parts)));
            }
            path.Add(On(plan, s.path[i]));
        }
        if (path.Count == 1) path.Add(path[0]);
        var along = new float[path.Count];
        for (int i = 1; i < along.Length; i++) along[i] = along[i - 1] + new Vector2(path[i].x - path[i - 1].x, path[i].z - path[i - 1].z).magnitude;
        var stay = new LiveStay { from = s.from * hour, to = s.to * hour, path = path.ToArray(), along = along };
        stay.going = Going(p.index, last, s, stay.Pace);
        return stay;
    }

    static Vector3 On(HomeVillagePlan plan, Vector2 p) => new(p.x, Ground(plan, p) + Lifted, p.y);

    static string Going(int who, CrowdStay? from, CrowdStay s, float pace)
    {
        bool child = HomeCast.All[who].mother >= 0, fromWork = from is { } f && f.part.doing == Doing.Work;
        if (child) return pace > 1.9f ? "running away" : "walking";
        if (who == HomeCast.Ratasen && fromWork) return "a jar on the head, going";
        if (!fromWork) return s.part.toward == Doing.Work && who is HomeCast.Rar or HomeCast.Zenogok ? "carrying a basket" : "walking";
        return who switch { HomeCast.Kas or HomeCast.Nel or HomeCast.Moralik or HomeCast.Niloth or HomeCast.Zenogok => "carrying a basket", HomeCast.Loth => "carrying a log", _ => "walking" };
    }
}
