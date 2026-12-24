using System.Collections.Generic;
using UnityEngine;

// The great storm at home as one machine reads it (S10, behind -storm-over-home), plain: from the seed, the pace's own storm (RuiningStorm) and the world's clock, and nothing else, what stands of the village now, how the fires burn, whether the canoes are hauled up, how hard the wind is on somebody's feet at a place, how high the sea is there, and where whoever it takes wakes up; so two machines, one that joins the morning after and one that loads a save show the same. The ruin is worked out once, on a worker, and its text wins over the sums (RuinKept). Timed sets the signs' length so that it strikes in the afternoon, its height comes in the dark and its eye at midnight, and its people come down at first light.
public sealed class StormOverHome
{
    public const string Flag = "-storm-over-home";
    public static bool On = CommandLine.Has(Flag);

    public const float StrikesAt = 14.3f, LeastSigns = 1.5f, HauledBefore = 1.1f, SmallFrom = 1.9f, SmallFire = 0.4f, MendsFor = 25f, GrowsFor = 240f, MendedFire = 0.3f, OutBefore = 20f, UnderTheHillShare = 0.12f;

    public readonly int seed;
    public readonly HomeVillagePlan plan;
    public readonly HomeVillageRuin ruin;
    public readonly HomeVillageAfter eye, morning;
    readonly float mended, leaves;
    public readonly IReadOnlyList<(int hut, HomeAge age)> guests;

    StormOverHome(int seed, HomeVillagePlan plan, HomeVillageRuin ruin, IReadOnlyList<(Vector2 foot, float height)> standing, IReadOnlyList<(int hut, HomeAge age)> guests)
    {
        this.seed = seed;
        this.plan = plan;
        this.ruin = ruin;
        this.guests = guests;
        eye = HomeVillageAfter.Of(plan, ruin, true, standing);
        morning = HomeVillageAfter.Of(plan, ruin, false, standing);
        leaves = float.PositiveInfinity;
        foreach (var p in ruin.people) leaves = Mathf.Min(leaves, p.leaves);
        var cook = HomeStormLife.Of(ruin, HomeCast.Ratasen);
        var way = morning.Way(cook.door, plan.site.At(HomeMorning.Of(HomeCast.Ratasen)[0].u, HomeMorning.Of(HomeCast.Ratasen)[0].v));
        foreach (var p in ruin.people) Down = Mathf.Max(Down, p.legs[^2].to + HomeStormLife.LooksAtTheHouse);
        mended = cook.legs[^1].from + HomeVillage.Length(way.ToArray()) / HomeStormLife.Walks + MendsFor;
    }

    public static StormOverHome Of(int seed, PaceSettings pace, string text = null, IReadOnlyList<(int hut, HomeAge age)> guests = null)
    {
        var island = IslandPlan.Home(seed);
        var standing = PalmGroves.Place(island, seed).ConvertAll(p => (island.centre + p.Foot, p.height));
        var plan = HomeVillageLaid.PlanOf(island);
        var storm = new HomeRuinStorm { way = RuiningStorm.Way(seed), wind = RuiningStorm.WindSpeed, shape = RuiningStorm.ShapeOf(pace) };
        return new StormOverHome(seed, plan, HomeVillageRuin.Of(plan, storm, standing, text, guests), standing, guests);
    }

    public static PaceSettings Timed(PaceSettings pace, Vector2 home)
    {
        double begun = RuiningStorm.BegunAt(pace), day = pace.DaySeconds, strikes = RuiningStorm.OverheadAt(pace);
        float hour = pace.HourAt(strikes, 0f, home), off = StrikesAt - hour;
        if (off > 12f) off -= 24f;
        if (off < -12f) off += 24f;
        double days = (strikes - begun) / day + off / 24f;
        if (days < LeastSigns) days += 1.0;
        pace[RuiningStorm.RuinSignDays] = (float)days;
        return pace;
    }

    public float Mended => mended;

    public float LeavesFrom => leaves;

    public float Down { get; }

    public const float GoesDownFrom = 11f, GoesDownTo = 17f;

    public bool GoesDown(float since, float hour, bool alongside) => alongside && since >= Down && hour >= GoesDownFrom && hour < GoesDownTo;

    public static bool Hauled(PaceSettings pace, double world) => RuiningStorm.Begun(pace) && RuiningStorm.Since(pace, world) > -HauledBefore * (float)pace.DaySeconds;

    public bool Shows(float since) => since > leaves - 1f;

    public bool Over(float since) => since >= Last;

    public float Last
    {
        get
        {
            float last = 0f;
            foreach (var b in ruin.buildings)
                foreach (float t in new[] { b.goesAt, b.worseAt })
                    if (!float.IsInfinity(t)) last = Mathf.Max(last, t);
            return Mathf.Max(last, ruin.storm.shape.SecondTo) + 1f;
        }
    }

    public HomeLeft LeftOf(int house, float since) => house < 0 ? since > ruin.storm.shape.PushFrom(1) ? HomeLeft.Bare : HomeLeft.Whole : ruin.buildings[house].At(since);

    public int ShownOf(int house, float since)
    {
        var left = LeftOf(house, since);
        if (house < 0) return left == HomeLeft.Whole ? 0 : since >= ruin.storm.shape.EyeTo ? 2 : 1;
        var b = ruin.buildings[house];
        return since >= ruin.storm.shape.EyeTo && (b.left == b.first || since >= b.worseAt) ? 2 : left == HomeLeft.Whole && b.goesAt > since ? 0 : 1;
    }

    public float Fire(float since, float signDays, double daySeconds, bool lit)
    {
        float usual = lit ? 1f : 0f;
        if (since < -SmallFrom * (float)daySeconds) return usual;
        if (since < leaves - OutBefore) return usual * SmallFire;
        _ = signDays;
        if (since < mended) return 0f;
        return Mathf.Max(usual, Mathf.Lerp(MendedFire, 1f, (since - mended) / GrowsFor) * (lit ? 1f : 0.6f));
    }

    public bool HearthBurns(Vector2 at, float since)
    {
        foreach (var h in plan.huts)
            if (h.Outside(at) < 0.6f) return !Shows(since) || since > mended && ruin.buildings[h.index].Roofed;
        return true;
    }

    public Vector2 Blows(Vector2 at, in RuiningStorm.Now now)
    {
        if (!now.on || now.since < 0f || now.since > now.shape.Over) return Vector2.zero;
        var here = RuiningStorm.HereAt(at, now);
        float up = plan.Ground(at), hill = HomeVillageRuin.HillLee(plan.Ground, at, up + 1f, here.way), homes = 0f;
        foreach (var b in ruin.buildings)
        {
            if (b.At(now.since) >= HomeLeft.Bare) continue;
            var off = at - b.hut.at;
            float behind = Vector2.Dot(off, here.way), aside = Mathf.Abs(Vector2.Dot(off, new Vector2(here.way.y, -here.way.x))), half = Mathf.Max(b.hut.wide, b.hut.deep) * 0.5f;
            if (behind > 0f && behind < half + 7f && aside < half) homes = Mathf.Max(homes, HomeVillageRuin.HomesHide * (1f - behind / (half + 7f)));
        }
        float crest = HomeVillageRuin.Crest(plan.Ground, at, here.way);
        return here.way * (RuiningStorm.WindSpeed * here.blow * (1f - HomeVillageRuin.HillHides * hill) * (1f - homes) * crest);
    }

    public float SeaOver(Vector2 at, float since) => Mathf.Max(0f, ruin.SeaAt(since) - plan.Ground(at));

    public (Vector2 at, float facing) UnderTheHill
    {
        get
        {
            var up = ruin.people[0].up;
            var at = HomeVillage.Along(up, 1f - UnderTheHillShare);
            var toward = ruin.refuge - at;
            return (at, Mathf.Atan2(toward.x, toward.y) * Mathf.Rad2Deg);
        }
    }

    public static List<HomeShore> HauledUp(HomeVillagePlan plan)
    {
        var up = new List<HomeShore>();
        foreach (var s in plan.shore)
        {
            var c = new HomeShore { kind = s.kind, name = s.name, hut = s.hut, at = s.at, turn = s.turn, lng = s.lng, wide = s.wide, ground = s.ground, upturned = s.upturned };
            up.Add(c);
            if (s.kind != HomeShoreKind.Canoe || s.hut == HomeVillageData.Boatwright) continue;
            for (float d = 0f; d < 14f; d += 0.25f)
            {
                var at = s.at - plan.site.toSea * d;
                bool clear = plan.huts.TrueForAll(h => h.Outside(at) > s.lng * 0.5f + 0.5f) && up.TrueForAll(o => o == c || (o.at - at).magnitude > 2.4f) && plan.ways.TrueForAll(w => w.Distance(at) > w.wide * 0.5f + 0.9f);
                if (!clear) continue;
                c.at = at;
                if (plan.Ground(at) > HomeVillageRuin.SeaReach + 1.1f) break;
            }
            c.ground = plan.Ground(c.at);
        }
        return up;
    }
}
