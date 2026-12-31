// The people of the near village and of the new village looked at over a whole day by plain sums, as VillageOverADay looks at home's: at every half hour who stands in the sea, in a wall or off the ground, who sits before a step and holds a thing into a wall, and every metre of every way walked. Both villages stand on one island that is the same in every world: the near one is asked on another day under another world's sky each time, the new one with another crew, that landed another day and brought other timber.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public sealed class OtherVillagesOverADay
{
    const float Dry = 0.05f, Shoulder = 0.15f, InTheWall = -0.1f, OffTheGround = 0.45f, FeetHang = 0.35f, Reach = 0.55f, ALook = 0.1f, ADoorway = 1.3f, OnTheFloor = 0.15f, OnTheSteps = 0.75f, ReefFrom = 130f, ToTheRaft = 3.5f;
    const double DaySeconds = 1200.0;

    static readonly float hour = (float)(PeopleSettings.Default.daySeconds / 24.0);
    static readonly Lazy<WayGround> nearGround = new(() => new NearVillageAlive(AsAPlayerStarts.Near.Plan, IslandPlan.NearIsleCentre, StartedWorld.rows, StartedWorld.frames, hour).WaysGround());
    static readonly Lazy<NewHomeLaid> newHome = new(HandedIn);

    readonly LiveVillage village;
    readonly HomeVillagePlan plan;
    readonly Vector2 at;
    readonly Func<HomeHut, float, bool> stands;
    readonly List<DayFault> found = new();
    readonly HashSet<(string, string)> said = new();

    OtherVillagesOverADay(LiveVillage village, HomeVillagePlan plan, Vector2 at, Func<HomeHut, float, bool> stands) => (this.village, this.plan, this.at, this.stands) = (village, plan, at, stands);

    static NewHomeLaid HandedIn()
    {
        var d = new DirectoryInfo(AppContext.BaseDirectory);
        while (!Directory.Exists(Path.Combine(d.FullName, "unity", "Assets", "StreamingAssets", EveningDoorHanded.FolderName))) d = d.Parent;
        string folder = Path.Combine(d.FullName, "unity", "Assets", "StreamingAssets", EveningDoorHanded.FolderName);
        var isle = EveningDoorHanded.Read(folder, DoorRock.Read(folder));
        var laid = NewHomeLaid.HandIn(isle, EveningDoorHanded.Ground(isle));
        NewHomeFeet.On(laid.Plan);
        return laid;
    }

    public static List<DayFault> Near(int number)
    {
        int day = number % 60;
        var centre = IslandPlan.NearIsleCentre;
        var plan = AsAPlayerStarts.Near.Plan;
        var village = new NearVillageAlive(plan, centre, StartedWorld.rows, StartedWorld.frames, hour, day, DaySky.Fair(), number);
        VillageDay.Lay(village, VillageSky.Of(number, World.Of(village.middle), day, TalkSettings.Default, Pace.Settings), nearGround.Value);
        village.NightLaid();
        if (number % 2 == 0) village.Meet((7f + number % 13) * hour);
        return new OtherVillagesOverADay(village, plan, centre, (_, _) => true).Looked();
    }

    public static List<DayFault> New(int number)
    {
        float U(int k) => Seeded.Unit(number, k, 58901);
        double landed = (0.3 + 0.4 * U(1)) * DaySeconds;
        var deeds = new RisingDeeds();
        int first = number % 3 == 0 ? RisingDeeds.All : 1 + (int)(U(2) * 510f);
        deeds.Land(landed, first);
        if (first != RisingDeeds.All && U(3) < 0.7f) deeds.Land(landed + (1.0 + Math.Floor(5.0 * U(4))) * DaySeconds, ~first & 511);
        for (int k = 0; k < 8; k++) deeds.Bring(landed + (k + 1) * DaySeconds, (int)(U(5 + k) * 5f));
        int day = number % 45;
        var laid = newHome.Value.Plan;
        var village = new NewHomeAlive(laid, deeds, day * DaySeconds, EveningDoorPlace.Centre, StartedWorld.rows, StartedWorld.frames, hour, world: number, today: day);
        village.NightLaid();
        return new OtherVillagesOverADay(village, laid.village, EveningDoorPlace.Centre, (h, t) => village.At(village.HourAt(t)).things.Exists(o => o.which == h.index && o.kind is RisingKind.Home or RisingKind.CanoeShed && o.Whole)).Looked();
    }

    List<DayFault> Looked()
    {
        foreach (var p in village.life.people)
        {
            for (int half = 0; half < 48; half++)
            {
                float t = village.SecondsAt(half * 0.5f);
                var n = village.life.Now(p, t);
                if (n.seen && !n.walks && !n.stay.Walks && !n.stay.post.abed) Stands(p, n, t);
            }
            foreach (var s in p.stays)
                if (s.Walks && !s.rides && !s.climbs) Walks(p, s);
        }
        return found;
    }

    static Vector2 Flat(Vector3 p) => new(p.x, p.z);

    void Bad(string kind, string who, string what)
    {
        if (said.Add((kind, who))) found.Add(new DayFault(kind, who, what));
    }

    float High(Vector2 p) => plan.Ground(p - at);

    bool WadedTo(Vector2 p) => village is NearVillageAlive && plan.site.Local(p - at) is var l && (l.y > ReefFrom || (l - NearDays.Beached).magnitude < ToTheRaft);

    bool AtHome(LivePerson p, Vector3 on) => plan.huts.Exists(h => h.Outside(Flat(on) - at) < 0f && Mathf.Abs(on.y - h.floor) < OnTheFloor && (h.DoorOut + at - village.DoorOf(p.index)).magnitude < ADoorway);

    HomeHut WallAt(Vector2 p, float room, float t) => plan.huts.Find(h => h.form != HomeForm.Shed && h.Outside(p - at) < room && stands(h, t));

    string At(float t, Vector2 p) => FormattableString.Invariant($"at {village.HourAt(t):0.0} h, {plan.site.Local(p - at)}");

    void Stands(LivePerson p, LiveNow n, float t)
    {
        var post = n.stay.post;
        var here = Flat(n.at);
        string where = $"{post.place} {At(t, here)}";
        bool atSea = post.place != null && post.place.StartsWith("reef"), high = post.place == "the roof";
        if (n.at.y < Dry && !atSea) Bad("somebody in the sea", p.name, where);
        if (high || post.roofed || atSea) return;
        if (Mathf.Abs(n.at.y - High(here)) > OffTheGround) Bad("somebody off the ground", p.name, $"{n.at.y - High(here):0.0} m, {where}");
        if (WallAt(here, Shoulder, t) is { } hut) Bad("somebody in a wall", p.name, $"{hut.name}, {where}");
        float under = High(Flat(post.Approach)) - High(here);
        if (post.posture is Posture.Seat && Mathf.Abs(under) > FeetHang) Bad("a seat on uneven ground", p.name, $"the ground before it {under:0.0} m, {where}");
        if (n.act != null && n.act.thing != PersonThing.None && WallAt(here + post.heading.normalized * Reach, 0f, t) is { } wall) Bad("a thing held into a wall", p.name, $"{wall.name}, {where}");
    }

    void Walks(LivePerson p, LiveStay s)
    {
        for (int i = 1; i < s.path.Length; i++)
        {
            int parts = Mathf.Max(1, Mathf.CeilToInt((s.path[i] - s.path[i - 1]).magnitude / ALook));
            float was = High(Flat(s.path[i - 1]));
            for (int k = 1; k <= parts; k++)
            {
                var on = Vector3.Lerp(s.path[i - 1], s.path[i], k / (float)parts);
                var here = Flat(on);
                float t = Mathf.Lerp(s.from, s.to, i / (float)s.path.Length), high = High(here);
                string where = $"{s.going} {At(t, here)}";
                if (AtHome(p, on) || plan.huts.Exists(h => HomeWay.Segment(here - at, h.Door, h.DoorOut) < OnTheSteps))
                {
                    was = high;
                    continue;
                }
                if (on.y < Dry && !WadedTo(here)) Bad("a way through the sea", p.name, where);
                if (WallAt(here, InTheWall, t) is { } hut && (here - village.DoorOf(p.index)).magnitude > ADoorway) Bad("a way through a house", p.name, $"{hut.name}, {where}");
                if (Mathf.Abs(on.y - high) > OffTheGround) Bad("a way off the ground", p.name, $"{on.y - high:0.0} m, {where}");
                if (Mathf.Abs(high - was) > OffTheGround) Bad("a way over a step", p.name, $"{high - was:0.0} m, {where}");
                was = high;
            }
        }
    }
}
