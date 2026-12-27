using System;
using System.Collections.Generic;
using UnityEngine;

// The home village's houses as building kit recipes, each made from its hut in the starting village's plan (HomeHut) and the ground under it: the round house (posts and woven mats under a tall bell of thatch, on a ring of coral stones), the long house (its corners round, its roof an upturned hull, on stilts over the slope to the bay or on coral stones), the canoe shed (the same hull roof on open posts), and the sail house over the loom by the fire (the widest roof, all open). Each has its door, its rooms, its hearth or lamp, what hangs in its roof, and one carved thing on its ridge by its trade.
public sealed class HomeStyle
{
    public Func<HomeTrade, string> band, curtain;
    public Func<HomeHut, float> age, soot;
    public bool lined;
    public Action<KitRecipe, HomeRoof> roofed;
    public Action<KitRecipe, HomeVillagePlan, HomeHut, HomeRim> inside;
}

public static class HomeVillageKit
{
    public const string Round = "round house", Long = "long house", Shed = "canoe shed", Sails = "sail house";
    public static readonly string[] Kinds = { Round, Long, Shed, Sails };
    public const float PostsFrom = 0.95f, SailsPost = 0.22f;
    public const float DoorWide = 1.05f, DoorHigh = 1.86f, Corner = 1.15f, Overhang = 0.95f, SailsWide = 8.6f, SailsDeep = 5f, SailsFloor = 0.28f, SailsTop = 2.75f;
    public const int SailsPosts = 14, SailsSeed = 91;

    public static bool Has(string kit) => Array.IndexOf(Kinds, kit) >= 0;

    public static string KindOf(HomeHut h) => h.form switch { HomeForm.Round => Round, HomeForm.Long => Long, _ => Shed };

    static float U(int seed, int k, int salt) => HomeParts.U(seed, k, salt);

    public static string BandOf(HomeTrade t) => t switch
    {
        HomeTrade.Fisher => CityLooks.Indigo,
        HomeTrade.Weaver => CityLooks.Saffron,
        HomeTrade.Grower => CityLooks.LeafLight,
        HomeTrade.Boatwright => CityLooks.DarkWood,
        HomeTrade.NetMender => CityLooks.Coral,
        _ => CityLooks.FlameDeep,
    };

    public static KitRecipe Make(SettlementBuilding b, Func<Vector2, float> below = null) => Make(b, HomeVillageMade.Plan, below, null);

    public static KitRecipe Make(SettlementBuilding b, HomeVillagePlan plan, Func<Vector2, float> below, HomeBroken broken)
    {
        var c = new KitRecipe("plain", b.kit, b.seed < 0 ? BuildingRole.Works : BuildingRole.House, b.seed < 0 || plan.huts[b.seed].form == HomeForm.Shed, 0f, 0f, b.seed) { floor = 0f };
        Func<Vector2, float> under = p => below?.Invoke(new Vector2(b.wide * 0.5f - p.x, b.deep * 0.5f - p.y)) ?? 0f;
        if (b.seed < 0) SailHouse(c, under, broken);
        else
        {
            var h = plan.huts[b.seed];
            if (h.form == HomeForm.Shed) ShedOf(c, plan, h, under, broken);
            else HouseOf(c, plan, h, under, Style, broken);
        }
        return Turned(c, b.wide, b.deep);
    }

    public static KitRecipe House(SettlementBuilding b, HomeVillagePlan plan, HomeStyle style, Func<Vector2, float> below = null)
    {
        var c = new KitRecipe("plain", b.kit, BuildingRole.House, false, 0f, 0f, b.seed) { floor = 0f };
        HouseOf(c, plan, plan.huts[b.seed], p => below?.Invoke(new Vector2(b.wide * 0.5f - p.x, b.deep * 0.5f - p.y)) ?? 0f, style);
        return Turned(c, b.wide, b.deep);
    }

    static readonly HomeStyle Style = new()
    {
        band = BandOf,
        curtain = t => t is HomeTrade.Weaver or HomeTrade.Grower ? CityLooks.Saffron : CityLooks.Indigo,
        age = h => 0.18f + 0.5f * h.age,
        inside = HomeInsides.Lay,
    };

    public static KitRecipe Turned(KitRecipe c, float wide, float deep)
    {
        var r = new KitRecipe(c.city, c.type, c.role, c.open, wide, deep, c.seed) { floor = 0f, sign = c.sign };
        Vector3 At(Vector3 p) => new(wide * 0.5f - p.x, p.y, deep * 0.5f - p.z);
        r.Place(c, wide * 0.5f, deep * 0.5f, 180f, 0f);
        var by = Quaternion.Euler(0f, 180f, 0f);
        var to = new Vector3(wide * 0.5f, 0f, deep * 0.5f);
        foreach (var s in c.within) r.within.Add(s.Moved(by, to, s.part));
        foreach (var s in c.block) r.block.Add(s.Moved(by, to, -1));
        foreach (var p in c.canopies) r.canopies.Add(new KitCanopy(At(p.at), p.reach));
        foreach (var d in c.doors) r.doors.Add(new KitDoor(At(d.at), d.wide, d.high));
        KitRoom Over(KitRoom x) => new(Vector3.Min(At(x.lo), At(x.hi)), Vector3.Max(At(x.lo), At(x.hi)), x.walled, deep * 0.5f - x.face);
        foreach (var x in c.rooms) r.rooms.Add(new KitRoom(Vector3.Min(At(x.lo), At(x.hi)), Vector3.Max(At(x.lo), At(x.hi)), x.walled));
        foreach (var x in c.thresholds) r.thresholds.Add(Over(x));
        return r;
    }

    public static HomeRoof RoofOver(HomeRim walls, float wallTop, float over, float share, float arch, float brow, float age, int seed, bool lined = false)
    {
        var rim = new HomeRim(walls.lx + walls.r + over, walls.lz + walls.r + over, walls.r + over);
        float half = walls.lz + walls.r + over, rise = share * half;
        float drop = HomeRoof.DropOver((half - over + 0.05f) / half, rise);
        var roof = new HomeRoof(rim, wallTop + 0.06f - drop, rise, arch, brow, 1.5f, age, seed);
        if (lined) roof.walled = roof.VAt((half - over - 0.12f) / half);
        return roof;
    }

    public static int SeedOf(HomeHut h) => h.index * 7 + 3;

    public static float WallTop(HomeHut h) => h.Round ? 2.3f : 2.22f;

    public static HomeRim RimOf(HomeHut h) => new(h.wide * 0.5f, h.deep * 0.5f, h.Round ? h.wide * 0.5f : Mathf.Min(Corner, h.deep * 0.5f));

    public static HomeRoof RoofOf(HomeHut h) => RoofOf(h, Style);

    public static HomeRoof RoofOf(HomeHut h, HomeStyle style)
    {
        var roof = RoofOver(RimOf(h), WallTop(h), Overhang, h.Round ? 0.9f : 0.92f, h.Round ? 0f : 0.62f, h.raise == HomeRaise.Stilts ? 0.1f : 0.3f, style.age(h), SeedOf(h), style.lined);
        roof.soot = style.soot?.Invoke(h) ?? 0f;
        return roof;
    }

    public static Func<int, int, HomeBay> BaysOf(HomeHut h)
    {
        int seed = SeedOf(h);
        bool elders = h.household.trade == HomeTrade.Elders;
        return (k, n) =>
        {
            float off = Mathf.Abs((k + 0.5f) / n - 0.5f) * 2f, roll = U(seed, k, 8001);
            if (elders && off > 0.55f) return HomeBay.Open;
            if (off < 0.42f) return roll < 0.16f ? HomeBay.Propped : HomeBay.Shut;
            return roll < 0.34f ? HomeBay.Rolled : roll < 0.62f ? HomeBay.Propped : HomeBay.Shut;
        };
    }

    public static void HouseOf(KitRecipe r, HomeVillagePlan plan, HomeHut h, Func<Vector2, float> under, HomeStyle style, HomeBroken broken = null)
    {
        int seed = SeedOf(h);
        var trade = h.household.trade;
        float w = h.wide * 0.5f, d = h.deep * 0.5f, top = WallTop(h);
        var rim = RimOf(h);
        var roof = RoofOf(h, style);
        roof.broken = broken;
        roof.Lay(r);
        var storm = broken == null ? HomeVillageMade.Storm : HomeStorm.Calm;
        Weighted(r, roof, storm.Put(HomeStorm.Roof(h.index)), under, seed);
        float shut = storm.Put(HomeStorm.Shut(h.index));
        var bays = BaysOf(h);
        style.roofed?.Invoke(r, roof);
        HomeWall.Lay(r, rim, 0f, top, DoorWide, DoorHigh, (k, n) => shut > (k + 0.5f) / n ? HomeBay.Shut : bays(k, n), style.band(trade), seed, broken);
        if (storm.Barred(h.index)) Barred(r, rim);
        else if (broken == null || broken.Furnished) Curtain(r, rim, style.curtain(trade), seed);
        if (h.raise == HomeRaise.Stilts) Stilts(r, plan, h, rim, under, seed, broken);
        else Stones(r, h, rim, under, seed);
        Within(r, plan, h, rim, roof, seed, broken);
        if (broken == null || broken.Furnished) style.inside(r, plan, h, rim);
        if (broken == null || broken.Furnished) Finial(r, roof, trade, seed);
        Entry(r, h, rim);
        if (broken is { Furnished: false })
        {
            r.Block(SolidShape.Box, CityLooks.Drift, new Vector3(-w * 0.95f, -0.2f, -d * 0.95f), new Vector3(w * 0.95f, 0.05f, d * 0.95f));
            for (int k = 0; k < 4; k++) r.Block(SolidShape.Box, CityLooks.Drift, new Vector3((k % 2 * 2 - 1) * w * 0.8f - 0.12f, 0f, (k / 2 * 2 - 1) * d * 0.8f - 0.12f), new Vector3((k % 2 * 2 - 1) * w * 0.8f + 0.12f, top * 0.8f, (k / 2 * 2 - 1) * d * 0.8f + 0.12f));
            return;
        }
        r.Block(SolidShape.Box, CityLooks.Plait, new Vector3(-w * 0.95f, 0f, -d * 0.95f), new Vector3(w * 0.95f, top, d * 0.95f));
        r.Block(h.Round ? SolidShape.Cone : SolidShape.Prism, CityLooks.HomeThatch, new Vector3(-w - Overhang, roof.eaves, -d - Overhang), new Vector3(w + Overhang, roof.eaves + roof.rise, d + Overhang));
    }

    public static void Entry(KitRecipe r, HomeHut h, HomeRim rim)
    {
        float d = h.deep * 0.5f, body = KitRecipe.Body + 0.08f, w = h.wide * 0.5f, in_ = h.Round ? 0.66f : 1f;
        r.Door(0f, DoorWide, DoorHigh, d, 0f);
        r.Threshold(new Vector3(-DoorWide * 0.5f + 0.1f, 0f, d * in_ - body - 0.1f), new Vector3(DoorWide * 0.5f - 0.1f, DoorHigh, d), d);
        r.Room(new Vector3(-w * in_ + body, 0f, -d * in_ + body), new Vector3(w * in_ - body, DoorHigh, d * in_ - body));
    }

    public static void Curtain(KitRecipe r, HomeRim rim, string cloth, int seed)
    {
        var g = new Grown(r);
        float side = U(seed, 3, 8011) < 0.5f ? -1f : 1f, z = rim.lz + rim.r + 0.05f;
        g.Leaf(6, 5, (i, j) =>
        {
            float u = i / 6f, v = j / 5f, gather = Mathf.Lerp(1f, 0.42f, Mathf.Sin(Mathf.PI * Mathf.Clamp01(v * 1.15f)));
            return new Vector3(side * (0.5f - 0.46f * u * gather), DoorHigh - 0.02f - v * 1.55f, z + 0.05f * Mathf.Sin(u * 13f + v * 3f));
        }, cloth);
        r.Add(SolidShape.Round, CityLooks.Coral, new Vector3(side * 0.42f, 0.95f, z + 0.05f), new Vector3(0.1f, 0.1f, 0.1f), Quaternion.identity);
    }

    static void Barred(KitRecipe r, HomeRim rim)
    {
        float z = rim.lz + rim.r + 0.04f;
        r.Begin(KitPart.Panel, CityLooks.Drift);
        for (int k = 0; k < 5; k++) StiltParts.Slat(r, k % 2 == 0 ? CityLooks.Drift : CityLooks.WornPlank, new Vector3(-0.44f + 0.22f * k, 0.02f, z), new Vector3(-0.44f + 0.22f * k, DoorHigh - 0.02f, z), 0.21f, 0.05f, Vector3.forward);
        foreach (float y in new[] { 0.55f, 1.35f }) HomeParts.Bar(r, CityLooks.DarkWood, new Vector3(-0.72f, y, z + 0.08f), new Vector3(0.72f, y, z + 0.08f), 0.1f);
    }

    public static void Weighted(KitRecipe r, HomeRoof roof, float share, Func<Vector2, float> under, int seed)
    {
        if (share <= 0f) return;
        var g = new Grown(r);
        float round = roof.rim.length;
        int fronds = Mathf.RoundToInt(round / 1.05f), trunks = Mathf.RoundToInt(round / 4.6f);
        for (int k = 0; k < fronds; k++)
        {
            int own = k * 7 % fronds;
            if (share < (k + 0.5f) / fronds) break;
            float run = round * (own + 0.5f * U(seed, own, 8701)) / fronds, low = 0.02f + 0.3f * (k % 3) * 0.5f;
            HomeVillageWorks.Frond(r, g, (t, w) => roof.At(run + w * (1.15f - 0.6f * t), Mathf.Lerp(low + 0.62f, low, t), 0.12f + 0.05f * (k % 2)), seed * 31 + own);
        }
        for (int k = 0; k < trunks; k++)
        {
            if (share < (k + 1f) / trunks) break;
            float run = round * (k + 0.35f) / trunks;
            HomeParts.Bar(r, k % 2 == 0 ? CityLooks.LeafLight : CityLooks.OldPlait, roof.At(run, 0.8f, 0.24f), roof.At(run, 0.36f, 0.24f), 0.24f);
            HomeParts.Bar(r, k % 2 == 0 ? CityLooks.LeafLight : CityLooks.OldPlait, roof.At(run, 0.38f, 0.24f), roof.At(run, 0.04f, 0.24f), 0.26f);
            var eave = roof.At(run, 0f, 0.16f);
            var foot = new Vector3(eave.x * 1.08f, 0f, eave.z * 1.08f);
            foot.y = under(new Vector2(foot.x, foot.z)) + 0.1f;
            HomeParts.Bar(r, CityLooks.Rope, roof.At(run, 0.8f, 0.2f), eave, 0.05f, SolidShape.Box);
            HomeParts.Bar(r, CityLooks.Rope, eave, foot, 0.05f, SolidShape.Box);
            HomeParts.Stone(r, foot, new Vector3(0.34f, 0.26f, 0.3f), 50f * k, 880 + k, CityLooks.OldCoral);
        }
    }

    public static void Stones(KitRecipe r, HomeHut h, HomeRim rim, Func<Vector2, float> under, int seed)
    {
        float low = 0f;
        foreach (float s in new[] { 0f, 0.25f, 0.5f, 0.75f }) low = Mathf.Min(low, under(Flat(rim.At(rim.length * s, 0f, 0.4f))));
        float out_ = 0.36f;
        var ring = new HomeRim(rim.lx + rim.r + out_, rim.lz + rim.r + out_, rim.r + out_);
        for (int row = 0; row * 0.24f < -low + 0.12f; row++)
        {
            int own = row;
            HomeParts.Boulders(r, s => Drop(ring.At(s + 0.3f * own, 0f, 0.05f * own), Mathf.Min(-0.16f - 0.22f * own, under(Flat(ring.At(s, 0f))) + 0.06f)), ring.length, 0.42f, seed + row);
        }
        var g = new Grown(r);
        g.Sheet(40, 1, (i, j) => j == 0 ? ring.At(ring.length * (i % 40) / 40f, -0.03f, -0.05f) : new Vector3(0f, -0.02f, 0f), (_, _) => CityLooks.OldCoral, true, true);
        float drop = -under(new Vector2(0f, h.deep * 0.5f + 0.8f));
        if (drop > 0.16f)
        {
            r.Begin(KitPart.Stair, CityLooks.Coral);
            CapGrowth.Boulder(g, new Vector3(0f, -drop, h.deep * 0.5f + 0.78f), new Vector3(0.62f, drop * 0.62f, 0.34f), 4f, seed + 50, CityLooks.Coral);
        }
    }

    static Vector2 Flat(Vector3 p) => new(p.x, p.z);

    static Vector3 Drop(Vector3 p, float y) => new(p.x, y, p.z);

    public static void Stilts(KitRecipe r, HomeVillagePlan plan, HomeHut h, HomeRim rim, Func<Vector2, float> under, int seed, HomeBroken broken = null)
    {
        float w = h.wide * 0.5f, d = h.deep * 0.5f;
        r.Begin(KitPart.Post, CityLooks.Drift);
        for (int k = 0; k < h.posts.Count; k++)
        {
            var p = h.Local(h.posts[k]);
            float g = under(p);
            HomeParts.Bar(r, CityLooks.TreeBark, new Vector3(p.x + 0.1f * (U(seed, k, 8021) - 0.5f), g - 0.35f, p.y), new Vector3(p.x, -0.16f, p.y), 0.2f + 0.05f * U(seed, k, 8023));
            r.Add(SolidShape.Dome, CityLooks.OldCoral, new Vector3(p.x, g + 0.05f, p.y), new Vector3(0.52f, 0.24f, 0.46f), Quaternion.Euler(0f, 70f * k, 0f));
        }
        foreach (float z in new[] { -d + 0.2f, 0f, d - 0.2f }) HomeParts.Bar(r, CityLooks.TreeBark, new Vector3(-w - 0.45f, -0.24f, z), new Vector3(w + 0.45f, -0.24f, z), 0.17f);
        r.Begin(KitPart.Decking, CityLooks.Drift);
        int n = Mathf.RoundToInt((2f * d + 1f) / 0.24f);
        for (int k = 0; k < n; k++)
        {
            if (broken != null && broken.Board(k, n))
            {
                broken.Takes(HomePart.Board, CityLooks.Drift, h.wide * 0.5f);
                continue;
            }
            float z = -d - 0.4f + (k + 0.5f) * (2f * d + 0.85f) / n, half = w + 0.32f + 0.08f * U(seed, k, 8025);
            if (Mathf.Abs(z) > d - 0.4f) half -= 0.35f * Mathf.InverseLerp(d - 0.4f, d + 0.45f, Mathf.Abs(z));
            StiltParts.Slat(r, U(seed, k, 8027) < 0.2f ? CityLooks.WornPlank : CityLooks.Drift, new Vector3(-half, -0.09f, z), new Vector3(half, -0.09f, z), 0.225f, 0.165f, Vector3.up);
        }
        var foot = h.Local(h.stepFoot);
        float low = under(foot), run = foot.y - d + 0.3f, z0 = d + 0.45f, z1 = Mathf.Max(foot.y + 0.25f, z0 + 0.4f);
        r.Begin(KitPart.Stair, CityLooks.Drift);
        int steps = Mathf.Max(2, Mathf.RoundToInt(-low / 0.26f));
        for (int k = 1; k < steps; k++)
        {
            float t = (float)k / steps;
            StiltParts.Slat(r, CityLooks.WornPlank, new Vector3(-0.58f, -0.05f + (low + 0.05f) * t, Mathf.Lerp(z0, z1, t)), new Vector3(0.58f, -0.05f + (low + 0.05f) * t, Mathf.Lerp(z0, z1, t)), 0.27f, 0.08f, Vector3.up);
        }
        foreach (float s in new[] { -0.62f, 0.62f })
        {
            HomeParts.Bar(r, CityLooks.Drift, new Vector3(s, -0.1f, z0 - 0.05f), new Vector3(s, low - 0.1f, z1 + 0.05f), 0.12f);
            HomeParts.Bar(r, CityLooks.Drift, new Vector3(s, low, z1 + 0.02f), new Vector3(s * 1.05f, 0.75f, z0 + 0.02f), 0.09f);
        }
        _ = run;
    }

    static float BeamsTo(HomeHut h) => h.Round ? 0.47f : 0.5f;

    public static void Within(KitRecipe r, HomeVillagePlan plan, HomeHut h, HomeRim rim, HomeRoof roof, int seed, HomeBroken broken = null)
    {
        r.Within = true;
        r.Begin(KitPart.Floor, CityLooks.OldPlait);
        var g = new Grown(r) { within = true };
        int rows = 7, n = 32;
        g.Sheet(n, rows, (i, j) => { var p = rim.At(rim.length * (i % n) / n, 0.012f, -0.08f); return new Vector3(p.x * (1f - (float)j / rows), 0.012f, p.z * (1f - (float)j / rows)); }, (i, j) => (i / 4 + j) % 2 == 0 ? CityLooks.Pandanus : CityLooks.OldPlait, true, true, broken is not { Down: true } ? null : (i, j) => h.raise == HomeRaise.Stilts || KitNoise.Noise(i * 0.35f + seed, j * 0.8f, 8647) > 0.05f - 0.05f * j);
        r.Within = false;
        float beam = h.wide * 0.32f, y = 2.28f;
        if (broken is { Down: true })
        {
            if (h.HasHearth) HomeParts.Fire(r, new Vector3(0f, 0.01f, 0f), 0.72f, seed, false);
            return;
        }
        r.Begin(KitPart.Beam, CityLooks.DarkWood);
        foreach (float z in new[] { -h.deep * 0.2f, h.deep * 0.2f }) HomeParts.Bar(r, CityLooks.DarkWood, new Vector3(-h.wide * BeamsTo(h), y, z), new Vector3(h.wide * BeamsTo(h), y, z), 0.13f);
        if (h.Round) foreach (float x in new[] { -beam, beam }) HomeParts.Bar(r, CityLooks.DarkWood, new Vector3(x, y + 0.12f, -h.deep * 0.4f), new Vector3(x, y + 0.12f, h.deep * 0.4f), 0.11f);
        if (h.HasHearth) HomeParts.Fire(r, new Vector3(0f, 0.01f, 0f), 0.72f, seed, broken == null, 0.5f);
        if (broken is { Framed: true }) return;
        HomeParts.Lamp(r, new Vector3(h.wide * 0.18f, y, -h.deep * 0.2f), 0.42f, seed, 1f);
        if (!h.Round)
        {
            HomeParts.Lamp(r, new Vector3(-h.wide * 0.28f, y, h.deep * 0.2f), 0.4f, seed + 1, 1f);
            if (HomeHouseholds.Eats(plan, h) is { } eats) Meal(r, h, new Vector3(eats.x, 0.02f, eats.y));
        }
        r.Begin(KitPart.Tub, CityLooks.GourdSkin);
        for (int k = 0; k < 3; k++)
        {
            var hang = new Vector3(-h.wide * 0.3f + 0.24f * k, y, -h.deep * 0.2f);
            HomeParts.Bar(r, CityLooks.Rope, hang, hang + Vector3.down * (0.3f + 0.1f * k), 0.02f, SolidShape.Box);
            r.Add(SolidShape.Dome, CityLooks.GourdSkin, hang + Vector3.down * (0.42f + 0.1f * k), new Vector3(0.22f, 0.26f, 0.22f), Quaternion.Euler(180f, 0f, 0f));
            r.Add(SolidShape.Cone, CityLooks.GourdSkin, hang + Vector3.down * (0.36f + 0.1f * k), new Vector3(0.14f, 0.18f, 0.14f), Quaternion.identity);
        }
    }

    static void Meal(KitRecipe r, HomeHut h, Vector3 mat)
    {
        new Grown(r).Leaf(3, 2, (i, j) => mat + new Vector3(-0.75f + 0.5f * i, 0.01f * ((i + j) % 2), -0.5f + 0.5f * j), h.household.trade == HomeTrade.Fisher && h.household.children > 0 ? CityLooks.Saffron : CityLooks.Indigo);
        for (int k = 0; k < h.household.People + 1; k++) r.Add(SolidShape.Dome, k == 0 ? CityLooks.GourdSkin : CityLooks.DarkWood, mat + (k == 0 ? Vector3.zero : HomeParts.Way(360f * k / h.household.People) * 0.42f) + Vector3.up * 0.07f, new Vector3(k == 0 ? 0.42f : 0.24f, k == 0 ? 0.18f : 0.11f, k == 0 ? 0.42f : 0.24f), Quaternion.Euler(180f, 0f, 0f));
        r.Add(SolidShape.Dome, CityLooks.Coral, mat + Vector3.up * 0.13f, new Vector3(0.32f, 0.16f, 0.32f), Quaternion.identity);
    }

    public static void Finial(KitRecipe r, HomeRoof roof, HomeTrade trade, int seed)
    {
        if (roof.rim.lx < 0.3f) return;
        float x = roof.rim.lx * 0.82f + 0.2f, y = roof.eaves + roof.rise + 0.35f;
        foreach (float s in new[] { -1f, 1f })
        {
            var foot = new Vector3(s * x, y - 0.35f, 0f);
            HomeParts.Bar(r, CityLooks.DarkWood, foot, foot + new Vector3(s * 0.3f, 0.85f, 0f), 0.1f);
            var at = foot + new Vector3(s * 0.32f, 0.95f, 0f);
            if (trade == HomeTrade.Boatwright) StiltParts.Slat(r, CityLooks.HomeStraw, at, at + new Vector3(s * 0.12f, 0.6f, 0f), 0.2f, 0.05f, Vector3.right, SolidShape.Box);
            else
            {
                StiltParts.Slat(r, CityLooks.Coral, at + new Vector3(-s * 0.28f, 0f, 0f), at + new Vector3(s * 0.26f, 0.06f, 0f), 0.2f, 0.07f, Vector3.forward, SolidShape.Round);
                r.Add(SolidShape.Prism, CityLooks.Coral, at + new Vector3(-s * 0.38f, 0f, 0f), new Vector3(0.3f, 0.2f, 0.05f), Quaternion.Euler(0f, 0f, s * 90f));
            }
        }
        _ = seed;
    }

    public static float ShedTop(HomeHut h) => HomeVillage.ShedEaves(h) - h.floor + 0.35f;

    static HomeRim ShedRim(HomeHut h) => new(h.deep * 0.5f, h.wide * 0.5f, Mathf.Min(0.9f, h.wide * 0.5f));

    public static HomeRoof ShedRoof(HomeHut h) => RoofOver(ShedRim(h), ShedTop(h), 0.8f, 1.05f, 0.45f, 0f, 0.62f, 41);

    public static HomeRim SailsRim => new(SailsWide * 0.5f, SailsDeep * 0.5f, SailsDeep * 0.45f);

    public static HomeRoof SailsRoof() => RoofOver(SailsRim, SailsTop, 1.05f, 0.82f, 1.15f, 0.35f, 0.12f, SailsSeed);

    public static void ShedOf(KitRecipe r, HomeVillagePlan plan, HomeHut h, Func<Vector2, float> under, HomeBroken broken = null)
    {
        float w = h.wide * 0.5f, d = h.deep * 0.5f, top = ShedTop(h);
        var rim = ShedRim(h);
        var c = new KitRecipe("plain", "hull roof", BuildingRole.Works, true, 0f, 0f, r.seed);
        var roof = ShedRoof(h);
        roof.broken = broken;
        roof.Lay(c);
        if (broken is { Down: true })
        {
            Posts(r, h, under, top, broken);
            return;
        }
        HomeParts.Ring(c, CityLooks.Drift, rim, top, 0.14f);
        Finial(c, roof, HomeTrade.Boatwright, 5);
        if (broken == null) Weighted(c, roof, HomeVillageMade.Storm.Put(HomeStorm.Roof(h.index)), p => under(new Vector2(p.y, -p.x)), 41);
        r.Place(c, 0f, 0f, 90f, 0f);
        foreach (var s in c.within) r.within.Add(s.Moved(Quaternion.Euler(0f, 90f, 0f), Vector3.zero, s.part));
        foreach (var k in c.canopies) r.canopies.Add(new KitCanopy(new Vector3(k.at.z, k.at.y, -k.at.x), k.reach));
        for (int k = 0; k < h.posts.Count; k++)
        {
            var p = h.Local(h.posts[k]);
            float g = under(p);
            HomeParts.Bar(r, CityLooks.TreeBark, new Vector3(p.x, g - 0.3f, p.y), new Vector3(p.x, top, p.y), 0.19f);
            r.Add(SolidShape.Round, CityLooks.Rope, new Vector3(p.x, top - 0.1f, p.y), new Vector3(0.26f, 0.16f, 0.26f), Quaternion.identity);
        }
        for (int k = 0; k < 5; k++)
        {
            float z = Mathf.Lerp(-d + 0.8f, d - 0.5f, k / 4f), y = under(new Vector2(0f, z));
            HomeParts.Bar(r, CityLooks.Drift, new Vector3(-w * 0.62f, y + 0.05f, z), new Vector3(w * 0.62f, y + 0.05f, z), 0.16f);
        }
        foreach (float s in new[] { -1f, 1f })
            for (int k = 0; k < 3; k++) StiltParts.Slat(r, k == 1 ? CityLooks.HomeStraw : CityLooks.Drift, new Vector3(s * (w - 0.1f), top - 0.35f - 0.18f * k, -d + 0.4f), new Vector3(s * (w - 0.1f), top - 0.35f - 0.18f * k, d - 1.2f - 0.6f * k), 0.13f, 0.05f, Vector3.right);
        HomeParts.Lamp(r, new Vector3(0f, top - 0.05f, d - 0.6f), 0.5f, 77, 1.1f);
        r.Block(SolidShape.Prism, CityLooks.HomeGrey, new Vector3(-w - 0.8f, roof.eaves, -d - 0.8f), new Vector3(w + 0.8f, roof.eaves + roof.rise, d + 0.8f), 90f);
    }

    static void Posts(KitRecipe r, HomeHut h, Func<Vector2, float> under, float top, HomeBroken broken)
    {
        for (int k = 0; k < h.posts.Count; k++)
        {
            var p = h.Local(h.posts[k]);
            var (share, lean) = broken.Post(k);
            float g = under(p);
            HomeParts.Bar(r, CityLooks.TreeBark, new Vector3(p.x, g - 0.3f, p.y), new Vector3(p.x + lean.x * top, g + (top - g) * share, p.y + lean.y * top), 0.19f);
            if (share < HomeBroken.WholePost) broken.Takes(HomePart.Post, CityLooks.TreeBark, (top - g) * (1f - share));
        }
        for (int k = 0; k < 5; k++)
        {
            float z = Mathf.Lerp(-h.deep * 0.5f + 0.8f, h.deep * 0.5f - 0.5f, k / 4f), y = under(new Vector2(0f, z));
            if (k != 1) HomeParts.Bar(r, CityLooks.Drift, new Vector3(-h.wide * 0.31f, y + 0.05f, z), new Vector3(h.wide * 0.31f, y + 0.05f, z), 0.16f);
        }
        r.Block(SolidShape.Box, CityLooks.TreeBark, new Vector3(-h.wide * 0.5f, 0f, -h.deep * 0.5f), new Vector3(-h.wide * 0.5f + 0.2f, top * 0.7f, -h.deep * 0.5f + 0.2f));
    }

    static void SailHouse(KitRecipe r, Func<Vector2, float> under, HomeBroken broken = null)
    {
        const int seed = SailsSeed;
        const float top = SailsTop;
        float w = SailsWide * 0.5f, d = SailsDeep * 0.5f;
        var rim = SailsRim;
        var roof = SailsRoof();
        roof.broken = broken;
        roof.Lay(r);
        if (broken == null || broken.Furnished) Finial(r, roof, HomeTrade.Weaver, seed);
        if (broken == null) Weighted(r, roof, HomeVillageMade.Storm.Put(HomeStorm.Roof(HomeStorm.SailHouse)), under, seed);
        const int n = SailsPosts;
        for (int k = 0; k < n; k++)
        {
            float s = rim.length * (k + PostsFrom) / n;
            var foot = rim.At(s, 0f);
            if (broken != null && broken.Post(k) is var (share, lean) && (share < HomeBroken.WholePost || lean.sqrMagnitude > 0f))
            {
                HomeParts.Bar(r, CityLooks.TreeBark, new Vector3(foot.x, -SailsFloor - 0.2f, foot.z), new Vector3(foot.x + lean.x * top, top * share, foot.z + lean.y * top), SailsPost);
                if (share < HomeBroken.WholePost) broken.Takes(HomePart.Post, CityLooks.TreeBark, top * (1f - share));
                continue;
            }
            KitParts.Post(r, CityLooks.TreeBark, new Vector3(foot.x, -SailsFloor - 0.2f, foot.z), top + SailsFloor + 0.2f, SailsPost);
            for (int b = 0; b < 3; b++) r.Add(SolidShape.Round, b == 1 ? CityLooks.Saffron : CityLooks.Rope, new Vector3(foot.x, top - 0.28f - 0.11f * b, foot.z), new Vector3(0.28f, 0.09f, 0.28f), Quaternion.identity);
        }
        if (broken is not { Down: true }) HomeParts.Ring(r, CityLooks.Drift, rim, top, 0.16f);
        var ring = new HomeRim(w + 0.4f, d + 0.4f, d * 0.9f + 0.4f);
        HomeParts.Boulders(r, s => ring.At(s, -0.2f), ring.length, 0.46f, seed);
        var g = new Grown(r);
        g.Sheet(44, 4, (i, j) => { var p = ring.At(ring.length * (i % 44) / 44f, 0f, -0.1f); return new Vector3(p.x * (1f - j / 4f), -0.02f, p.z * (1f - j / 4f)); }, (i, j) => (i / 5 + j) % 2 == 0 ? CityLooks.Pandanus : CityLooks.OldPlait, true, true);
        r.Begin(KitPart.Beam, CityLooks.DarkWood);
        if (broken is not { Down: true }) foreach (float x in new[] { -2.4f, 0f, 2.4f }) HomeParts.Bar(r, CityLooks.DarkWood, new Vector3(x, top - 0.02f, -d), new Vector3(x, top - 0.02f, d), 0.16f);
        foreach (float x in new[] { -0.85f, 0.85f }) KitParts.Post(r, CityLooks.DarkWood, new Vector3(x, -0.02f, 0f), 1.9f, 0.1f);
        foreach (float y in new[] { 0.45f, 1.85f }) HomeParts.Bar(r, CityLooks.DarkWood, new Vector3(-1f, y, 0f), new Vector3(1f, y, 0f), 0.09f);
        if (broken is { Furnished: false })
        {
            Chest(r, new Vector3(-3.3f, -0.01f, 0.35f), 62f);
            r.Room(new Vector3(-w * 0.6f, 0f, d * 0.2f), new Vector3(w * 0.6f, 2f, d * 0.75f), false);
            r.Block(SolidShape.Box, CityLooks.TreeBark, new Vector3(-w, top - 0.1f, -d), new Vector3(w, top + 0.1f, -d + 0.2f));
            return;
        }
        g.Leaf(6, 5, (i, j) => new Vector3(Mathf.Lerp(-0.74f, 0.74f, i / 6f), Mathf.Lerp(0.5f, 1.3f, j / 5f), 0.01f), CityLooks.Pandanus);
        g.Leaf(6, 1, (i, j) => new Vector3(Mathf.Lerp(-0.74f, 0.74f, i / 6f), 0.82f + 0.12f * j, 0.03f), CityLooks.Saffron);
        for (int k = 0; k < 22; k++) HomeParts.Bar(r, CityLooks.Linen, new Vector3(-0.73f + 0.0695f * k, 1.3f, 0.01f), new Vector3(-0.73f + 0.0695f * k, 1.84f, 0.01f), 0.012f, SolidShape.Box);
        HomeParts.Sail(r, new Vector3(-3.5f, top - 0.15f, -d * 0.55f), new Vector3(-1.4f, top - 0.15f, -d * 0.75f), new Vector3(-2.5f, 0.5f, -d * 0.62f), 0.05f, CityLooks.Pandanus, CityLooks.Saffron, 3);
        for (int k = 0; k < 4; k++) HomeParts.Bar(r, k == 2 ? CityLooks.Saffron : CityLooks.Pandanus, new Vector3(2f, 0.13f + 0.2f * (k / 2), -d * 0.62f + 0.24f * (k % 2)), new Vector3(3.4f, 0.13f + 0.2f * (k / 2), -d * 0.5f + 0.24f * (k % 2)), 0.21f);
        HomeParts.Bar(r, CityLooks.DarkWood, new Vector3(-0.1f, top - 0.08f, -d * 0.2f), new Vector3(3.3f, top - 0.08f, -d * 0.2f), 0.06f);
        for (int k = 0; k < 5; k++) StiltParts.Hung(r, new Vector3(1.2f + 0.42f * k, top - 0.08f, -d * 0.2f), new Vector3(1.2f + 0.42f * k + 0.3f, top - 0.08f, -d * 0.2f), 0.55f + 0.2f * U(seed, k, 8041), k % 2 == 0 ? CityLooks.LeafLight : CityLooks.HomeStraw, seed + k, 0.02f, 4);
        HomeParts.Basket(r, new Vector3(-1.7f, 0f, 0.4f), 0.5f, 0.36f, CityLooks.LeafLight, 5);
        HomeParts.Basket(r, new Vector3(1.75f, 0f, 0.7f), 0.42f, 0.32f, CityLooks.Saffron, 6);
        foreach (float x in new[] { -2.4f, 2.4f }) HomeParts.Lamp(r, new Vector3(x, top - 0.05f, d * 0.6f), 0.4f, (int)x + 9, 1.15f);
        Chest(r, new Vector3(-3.3f, -0.01f, 0.35f), 62f);
        r.Room(new Vector3(-w * 0.6f, 0f, d * 0.2f), new Vector3(w * 0.6f, 2f, d * 0.75f), false);
        r.Block(SolidShape.Prism, CityLooks.HomeThatch, new Vector3(-w - 0.8f, roof.eaves, -d - 0.8f), new Vector3(w + 0.8f, roof.eaves + roof.rise, d + 0.8f));
        _ = under;
    }

    public static void Chest(KitRecipe r, Vector3 at, float turn)
    {
        var by = Quaternion.Euler(0f, turn, 0f);
        r.Begin(KitPart.Tub, CityLooks.DarkWood);
        r.Add(SolidShape.Box, CityLooks.DarkWood, at + Vector3.up * 0.28f, new Vector3(0.95f, 0.44f, 0.5f), by);
        r.Add(SolidShape.Box, CityLooks.TreeBark, at + Vector3.up * 0.53f, new Vector3(1.03f, 0.08f, 0.57f), by);
        foreach (float s in new[] { -0.3f, 0.3f }) r.Add(SolidShape.Box, CityLooks.Rope, at + by * new Vector3(s, 0f, 0f) + Vector3.up * 0.3f, new Vector3(0.07f, 0.56f, 0.6f), by);
        for (int k = 0; k < 7; k++) r.Add(SolidShape.Dome, CityLooks.Coral, at + by * new Vector3(-0.3f + 0.1f * k, 0f, 0.26f) + Vector3.up * 0.3f, new Vector3(0.06f, 0.05f, 0.09f), by * Quaternion.Euler(90f, 0f, 0f));
    }
}
