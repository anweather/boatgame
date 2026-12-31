using System.Collections.Generic;
using UnityEngine;

// The home village alive for a day (#149): the talk's own twenty-four with their days and reasons (TalkTowns.Home, Folk, CityCrowd), each one of the forty people by name (HomeCast), their stays put at their own places (HomePosts) and the ways between them walked, handed to VillageLife, which says what each is doing at any second. The noon at home is spent out of doors, before the house or by the fire; rain and a storm send everybody in, as their days already say.
public sealed class HomeVillageAlive : LiveVillage
{
    public const float AtOnce = 1f, Unwalked = 1.5f, Settles = 2f, NoonFrom = 10.5f, NoonTo = 15.5f, StrollShare = 0.41f, Ambles = 1.15f, Steps = 0.35f, RainSeen = 9f, Hurries = 1.9f, Worth = 15f, Lifted = 0.03f, FloorReach = 0.35f;

    public readonly HomeVillagePlan plan;
    public readonly CityCrowd crowd;
    public List<string> late = new();

    public override Folk Folk => crowd.folk;

    public DaySky sky { get; private set; }

    HomeStormDue due;

    public override HomeStormDue Due => due;

    public System.Func<int, bool> roofed;

    public override void NightLaid() => HomeNights.Lay(this, roofed);

    public override IReadOnlyList<Vector2> Line(Vector2 a, Vector2 b) => crowd.folk.routes.Walk(a, b, true);

    public override float High(Vector2 p) => Ground(plan, p) + Lifted;

    public override Vector2 DoorOf(int who) => crowd.folk.people[who].home.door;

    public override bool Walled(Vector2 p) => plan.huts.Exists(h => h.Outside(p) < 0.35f);

    public override IReadOnlyList<int> LovesRain => new[] { HomeCast.Vikir, HomeCast.Pogok, HomeCast.Kal, HomeCast.Kemu };

    public override IEnumerable<VillageRain.Roof> Roofs() => HomeVillageRoofs.Of(plan);

    VillageTask Task(int who, string id, float u, float v, float turn, string does, string carries, Posture posture = Posture.Stand) => new()
    {
        who = who, id = id, at = plan.site.At(u, v), heading = HomeVillageSite.Compass(turn + plan.site.Facing), does = does, carries = carries, posture = posture,
    };

    List<VillageTask> tasks;

    public const string LidWords = "Let it shout. I have a lid.";

    public override List<VillageTask> RainTasks
    {
        get
        {
            if (tasks != null) return tasks;
            var lid = Task(HomeCast.Ratasen, HomeStorm.Fire, 0.4f, -2f, 350f, "covering the fire", "walking", Posture.Squat);
            (lid.seconds, lid.backSeconds, lid.backAfter, lid.says) = (7f, 6f, 6f, LidWords);
            return tasks = new List<VillageTask>
            {
                lid,
                Task(HomeCast.Nel, HomeStorm.Mats, 3.2f, -3f, 330f, "digging", "carrying rolled mats", Posture.Squat),
                Task(HomeCast.Viri, HomeStorm.Washing, 14f, 10.5f, 180f, "taking down", "carrying rolled mats"),
                Task(HomeCast.Loth, HomeStorm.FlaxHung, -4.8f, 31.6f, 90f, "taking down", "carrying rolled mats"),
                Task(HomeCast.Moralik, HomeStorm.FishRacks, -9f, 19.4f, 0f, "hanging fish", "carrying a basket"),
            };
        }
    }

    public override VillageWatch FogWatch
    {
        get
        {
            var foot = plan.site.BellFoot;
            var at = foot - plan.site.Side * 0.62f - plan.site.toSea * 0.35f;
            return new VillageWatch { who = new[] { HomeCast.Rar, HomeCast.Niloth }, at = at, heading = plan.site.toSea, bell = new Vector3(foot.x, High(foot) + 1.4f, foot.y) };
        }
    }

    public override WayGround WaysGround() => TownWayGround.OfHome(plan, 0f);

    public TalkSign SignAt(float hour) => sky != null ? sky.At(hour) : TalkSign.Fair;

    public override bool WetAt(float hour) => base.WetAt(hour) || sky != null && sky.At(hour) is TalkSign.Rain or TalkSign.Storm;

    public MadeApart apart = new();

    public float? wallFrom;

    HomeVillageAlive(HomeVillagePlan plan, CityCrowd crowd, VillageLife life, int day)
    {
        this.plan = plan;
        this.crowd = crowd;
        this.life = life;
        this.day = day;
        secondsAnHour = (float)(crowd.folk.settings.daySeconds / 24.0);
        middle = plan.site.middle;
        hats = System.Array.ConvertAll(HomeCast.All, h => h.hat);
    }

    public static HomeVillageAlive Of(IslandPlan island, PeopleRows rows, IReadOnlyDictionary<string, PersonFrame> frames, int day, DaySky sky = null, System.Func<Vector2, string> nameOf = null, HomeStormDue due = null)
    {
        var plan = HomeVillageLaid.PlanOf(island);
        var town = TalkTowns.Home(island);
        TalkTowns.Sea(town, island.seed, nameOf);
        return Of(plan, Crowd(town, plan), rows, frames, day, sky, due);
    }

    public static CityCrowd Crowd(TalkTown town, HomeVillagePlan plan)
    {
        town.habits.strollShare = StrollShare;
        town.standing.posted = (p, part) => PostOf(p.index, part) is { } h ? new CrowdPost(HomePosts.At(plan, h) + Ahead(plan, h) * Before(h), Ahead(plan, h), h.posture is Posture.Stand ? CrowdPose.AtWork : CrowdPose.Sitting) : null;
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
            Doing.Rest when part.spot == null => HomeWhen.Noon,
            Doing.Rest => part.spot.building == TalkTowns.TheLoom ? HomeWhen.Shade : HomeWhen.Morning,
            Doing.Great => HomeWhen.Fire,
            Doing.Home when part.from >= NoonFrom && part.to <= NoonTo => HomeWhen.Noon,
            _ => null,
        };
        if (when is not { } w) return null;
        return HomePosts.Of(who, w) ?? (w == HomeWhen.Shade ? HomePosts.Of(who, HomeWhen.Noon) : null);
    }

    static void Joined(HomeVillagePlan plan, TownRoutes routes, List<LiveStay> stays)
    {
        for (int i = 1; i < stays.Count; i++)
        {
            LiveStay was = stays[i - 1], next = stays[i];
            if (next.from - was.to > AtOnce || next.Walks && was.Walks) continue;
            Vector2 a = was.Walks ? new Vector2(was.path[^1].x, was.path[^1].z) : Foot(was.post), b = next.Walks ? new Vector2(next.path[0].x, next.path[0].z) : Foot(next.post);
            if ((b - a).magnitude < Unwalked) continue;
            var way = Way(plan, HomeNights.Outside(plan, routes, a, b), next.from, Ambles);
            float takes = way.to - way.from, leaves = was.Walks ? was.to : Mathf.Max((was.from + was.to) * 0.5f, next.from - takes);
            if (leaves + takes > (next.Walks ? next.from + 0.01f : next.to - Settles)) continue;
            (way.from, way.to) = (leaves, leaves + takes);
            if (!next.Walks) next.from = way.to;
            if (!was.Walks) was.to = leaves;
            stays.Insert(i++, way);
        }
    }

    public static HomeVillageAlive Of(HomeVillagePlan plan, CityCrowd crowd, PeopleRows rows, IReadOnlyDictionary<string, PersonFrame> frames, int day, DaySky sky = null, HomeStormDue due = null, bool? firstLanding = null, ShelfBook shelf = null)
    {
        var folk = due == null ? null : new HomeStormFolk(plan, crowd.folk.routes, due);
        float hour = (float)(crowd.folk.settings.daySeconds / 24.0);
        var cast = HomeCast.Rows(rows);
        var people = new List<LivePerson>();
        var posts = new Dictionary<HomePost, LivePost>();
        var apart = new MadeApart();
        void Alone(LivePerson one, System.Action lays)
        {
            if (!apart.Try(one.name, lays)) one.stays.Clear();
        }
        void Days(Person p, LivePerson one)
        {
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
        }
        foreach (var p in crowd.folk.people)
        {
            var one = new LivePerson { index = p.index, name = p.name, row = cast[p.index], frame = frames[cast[p.index].model] };
            people.Add(one);
            Alone(one, () =>
            {
                Days(p, one);
                Joined(plan, crowd.folk.routes, one.stays);
            });
        }
        if (firstLanding ?? FirstHour.On) apart.Try("who stands at the dock as the first raft comes in", () => HomeFirstLanding.Lay(plan, crowd.folk, people, day, hour));
        apart.Try("who stays out late", () => HomeEvenings.Late(plan, crowd.folk, people, day, sky, hour));
        shelf ??= ShelfKept.Now.book?.Invoke();
        if (shelf != null) apart.Try("who stops at the crew's wall", () => ShelfVisits.Lay(plan, crowd.folk, people, day, hour, shelf));
        foreach (var one in people)
        {
            var door = crowd.folk.people[one.index].home.door;
            Alone(one, () =>
            {
                if (sky != null) Rained(plan, crowd, one, door, sky, hour);
                folk?.Ready(one, door);
            });
        }
        return new HomeVillageAlive(plan, crowd, new VillageLife(plan.site.seed, people), day) { sky = sky, due = due, late = folk?.late ?? new List<string>(), apart = apart, wallAt = shelf == null || shelf.down ? null : ShelfVisits.PlaceOf(plan), wallFrom = shelf?.LookedAtFrom(day) };
    }

    public static float Ground(HomeVillagePlan plan, Vector2 p) => Ground(plan, p, plan.Ground(p));

    public static float Ground(HomeVillagePlan plan, Vector2 p, float ground)
    {
        var site = plan.site;
        var l = p - site.dockFrom;
        float along = Vector2.Dot(l, site.toSea), across = Mathf.Abs(Vector2.Dot(l, site.Side));
        bool dock = along > -0.5f && along < site.dockLength + HomeVillageSite.HeadLong && across < (along > site.dockLength ? HomeVillageSite.HeadHalfWide : HomeVillageSite.DockWide * 0.5f);
        if (dock) return Mathf.Max(ground, HomeVillageSite.DeckUp);
        var sails = site.Local(p) - site.Local(plan.Piece(HomePieceKind.Loom).at);
        float in_ = Mathf.Min(HomeVillageKit.SailsWide * 0.5f - Mathf.Abs(sails.x), HomeVillageKit.SailsDeep * 0.5f - Mathf.Abs(sails.y));
        return ground + HomePosts.SailFloor * Mathf.Clamp01(in_ / FloorReach);
    }

    public static LivePost PostAt(HomeVillagePlan plan, HomePost h) => Live(plan, h);

    static LivePost Live(HomeVillagePlan plan, HomePost h)
    {
        var at = HomePosts.At(plan, h);
        float ground = h.up > 0f ? plan.Ground(at) + h.up : Ground(plan, at);
        var post = new LivePost { at = new Vector3(at.x, ground, at.y), heading = Ahead(plan, h), seat = h.seat, steady = h.steady, posture = h.posture, acts = h.acts, place = h.place, circle = h.circle, speaks = !h.quiet, teller = h.teller, firstActWith = h.firstActWith, stool = h.stool, roofed = h.up == HomePosts.SailFloor };
        if (!h.ring) return post;
        post.ringRadius = HomePosts.RingRadius;
        post.ringAt = post.at;
        post.ringFrom = h.chaser ? -0.42f : 0f;
        post.chaser = h.chaser;
        return post;
    }

    public static void Rained(HomeVillagePlan plan, CityCrowd crowd, LivePerson one, Vector2 door, DaySky sky, float hour)
    {
        bool Wet(int h) => h >= 0 && h < 24 && sky.signs[h] is TalkSign.Rain or TalkSign.Storm;
        for (int from = 0; from < 24; from++)
        {
            if (!Wet(from) || Wet(from - 1)) continue;
            int until = from;
            while (Wet(until)) until++;
            float begins = WalkedTime.Clock(from) * hour + RainSeen * (0.3f + 0.7f * Seeded.Unit(plan.site.seed, one.index, from)), ends = WalkedTime.Clock(until) * hour;
            var kept = new List<LiveStay>();
            foreach (var s in one.stays)
            {
                bool under = !s.Walks && s.post.roofed && sky.signs[from] == TalkSign.Rain;
                if (under || s.to <= begins || s.from >= ends)
                {
                    kept.Add(s);
                    continue;
                }
                if (s.from >= begins && s.to <= ends) continue;
                if (s.from < begins)
                {
                    var stood = s.Walks ? Along(s, begins) : new Vector2(s.post.Approach.x, s.post.Approach.z);
                    kept.Add(s.Walks ? Cut(plan, s, begins) : new LiveStay { from = s.from, to = begins, post = s.post });
                    kept.Add(Way(plan, crowd.folk.routes.Walk(stood, door, true), begins, Hurries));
                }
                if (s.Walks || s.to <= ends) continue;
                var back = Way(plan, crowd.folk.routes.Walk(door, new Vector2(s.post.Approach.x, s.post.Approach.z), true), ends, Ambles);
                if (back.to > s.to - Worth) continue;
                kept.Add(back);
                kept.Add(new LiveStay { from = back.to, to = s.to, post = s.post });
            }
            kept.Sort((a, b) => a.from.CompareTo(b.from));
            one.stays.Clear();
            one.stays.AddRange(kept);
        }
    }

    public static Vector2 PlaceAt(LiveStay s, float t) => s.Walks ? Along(s, t) : Foot(s.post);

    public static Vector2 Foot(LivePost p) => new Vector2(p.Approach.x, p.Approach.z) + (p.Rings ? p.heading.normalized * p.ringRadius : Vector2.zero);

    public static LiveStay CutAt(HomeVillagePlan plan, LiveStay s, float t) => s.Walks ? Cut(plan, s, t) : new LiveStay { from = s.from, to = t, post = s.post };

    static Vector2 Along(LiveStay s, float t)
    {
        float gone = (t - s.from) * s.Pace;
        for (int i = 1; i < s.along.Length; i++)
            if (s.along[i] >= gone) return new Vector2(s.path[i].x, s.path[i].z);
        return new Vector2(s.path[s.path.Length - 1].x, s.path[s.path.Length - 1].z);
    }

    static LiveStay Cut(HomeVillagePlan plan, LiveStay s, float t)
    {
        int last = 1;
        while (last < s.along.Length - 1 && s.along[last] < (t - s.from) * s.Pace) last++;
        var cut = new LiveStay { from = s.from, to = t, path = new Vector3[last + 1], along = new float[last + 1], going = s.going };
        System.Array.Copy(s.path, cut.path, last + 1);
        System.Array.Copy(s.along, cut.along, last + 1);
        return cut;
    }

    public static LiveStay Way(HomeVillagePlan plan, IReadOnlyList<Vector2> way, float from, float pace, bool straight = false)
    {
        var (path, along) = Laid(plan, way, false, straight);
        return new LiveStay { from = from, to = from + Mathf.Max(0.5f, along[along.Length - 1] / pace), path = path, along = along };
    }

    public static (Vector3[] path, float[] along) Laid(HomeVillagePlan plan, IReadOnlyList<Vector2> way, bool dryShod = false, bool straight = false)
    {
        if (!straight) way = HomeTerraces.Round(plan, way);
        var path = new List<Vector3>();
        void Step(Vector2 p) => path.Add(On(plan, dryShod ? OnTheBoards(plan, p) : p));
        for (int i = 0; i < way.Count; i++)
        {
            if (i > 0)
            {
                int parts = Mathf.CeilToInt((way[i] - way[i - 1]).magnitude / 0.8f);
                for (int k = 1; k < parts; k++) Step(Vector2.Lerp(way[i - 1], way[i], k / (float)parts));
            }
            Step(way[i]);
        }
        if (path.Count == 1) path.Add(path[0]);
        var along = new float[path.Count];
        for (int i = 1; i < along.Length; i++) along[i] = along[i - 1] + new Vector2(path[i].x - path[i - 1].x, path[i].z - path[i - 1].z).magnitude;
        return (path.ToArray(), along);
    }

    static LiveStay Walked(HomeVillagePlan plan, Person p, CrowdStay s, CrowdStay? last, float hour)
    {
        var (path, along) = Laid(plan, s.path, true);
        if (System.Array.Exists(path, p => p.y < DryFoot)) (path, along) = Laid(plan, DownTheDock(plan, s.path), true);
        var stay = new LiveStay { from = s.from * hour, to = s.to * hour, path = path, along = along };
        stay.going = Going(p.index, last, s, stay.Pace);
        return stay;
    }

    static Vector3 On(HomeVillagePlan plan, Vector2 p) => new(p.x, Ground(plan, p) + Lifted, p.y);

    const float OffTheBoards = 2.5f, FromTheEdge = 0.15f, Wades = 0.2f;

    static Vector2 OnTheBoards(HomeVillagePlan plan, Vector2 p)
    {
        var site = plan.site;
        var l = p - site.dockFrom;
        float along = Vector2.Dot(l, site.toSea), across = Vector2.Dot(l, site.Side), half = (along > site.dockLength ? HomeVillageSite.HeadHalfWide : HomeVillageSite.DockWide * 0.5f) - FromTheEdge;
        if (along < 0f || along > site.dockLength + HomeVillageSite.HeadLong + OffTheBoards || Mathf.Abs(across) > half + OffTheBoards || Ground(plan, p) >= Wades) return p;
        return site.dockFrom + site.toSea * Mathf.Min(along, site.dockLength + HomeVillageSite.HeadLong - FromTheEdge) + site.Side * Mathf.Clamp(across, -half, half);
    }

    public const float DryFoot = 0.15f;

    static List<Vector2> DownTheDock(HomeVillagePlan plan, IReadOnlyList<Vector2> way)
    {
        bool OnTheDock(Vector2 p) => plan.site.Local(p) - plan.site.Local(plan.site.dockFrom) is var l && l.y > 0f && Mathf.Abs(l.x) < HomeVillageSite.HeadHalfWide;
        var down = new List<Vector2>(way);
        int first = down.FindIndex(OnTheDock), last = down.FindLastIndex(OnTheDock);
        if (last > first + 1) down.RemoveRange(first + 1, last - first - 1);
        return down;
    }

    static string Going(int who, CrowdStay? from, CrowdStay s, float pace)
    {
        bool child = HomeCast.All[who].mother >= 0, fromWork = from is { } f && f.part.doing == Doing.Work;
        if (child) return pace > 1.9f ? "running away" : "walking";
        if (who == HomeCast.Ratasen && fromWork) return "a jar on the head, going";
        if (!fromWork) return s.part.toward == Doing.Work && who is HomeCast.Rar or HomeCast.Zenogok ? "carrying a basket" : "walking";
        return who switch { HomeCast.Kas or HomeCast.Nel or HomeCast.Moralik or HomeCast.Niloth or HomeCast.Zenogok => "carrying a basket", HomeCast.Loth => "carrying a log", _ => "walking" };
    }
}
