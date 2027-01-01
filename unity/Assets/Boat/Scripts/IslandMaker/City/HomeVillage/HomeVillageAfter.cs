using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The home village as the great storm leaves it (S10, D8), in its eye and in the morning: the made village (HomeVillageMade) laid again from the ruin's own answer (HomeVillageRuin), each house by its own recipe less what was taken from it (HomeBroken), and what was taken lying where the wind or the sea left it (HomeFallen), nothing through anything else (HomeClear). The rule of where: the first wind carries inland and the wind back after the eye carries to the sea, thatch far, mats less, rafters a little, posts hardly; a third of the thatch the sea has, and leaves along its highest line; the longest houses' roofs come down in one side whole; the rest went over the hill or out to sea and is not found. Every torn thing knows which house it came from (lain). Of what stood between the houses the stones stay, the poles lean, the cloth is gone; the first canoe is off its gate and across the way up; the flame tree stands bare with thatch in its limbs; the palms lie as the ruin fells them. In the village's own frame, as HomeVillageWorks.
public readonly struct HomeLain
{
    public readonly string what;
    public readonly int house;
    public readonly Vector2 a, b;
    public readonly float half;
    public readonly bool second;

    public HomeLain(string what, int house, Vector2 a, Vector2 b, float half, bool second)
    {
        this.what = what;
        this.house = house;
        this.a = a;
        this.b = b;
        this.half = half;
        this.second = second;
    }
}

public sealed class HomeStood
{
    public SettlementBuilding building;
    public HomeBroken broken;
    public KitRecipe recipe;
}

public sealed class HomeVillageAfter : VillageLayer
{
    public const string Key = "home-village-after", EyeKey = "home-village-eye";
    public const int OfTheVillage = -2;
    public const float Wrack = 0.97f, HangsPast = 70f, HangsTo = 96f, FoundThatch = 0.9f, InTheSea = 0.34f, GateFell = 3.1f;
    public const int LitterPieces = 9000;
    const string Said = " after the storm";
    static readonly string[] Same = { "the spring", "coral along the way", "the hillside", "wall feet", "the children's green" };

    const string NoRuin = "the village after the storm has been handed no ruin: HomeIslandGround.Fill first";
    static readonly HandedIn<HomeVillageAfter> morning = new(NoRuin), eye = new(NoRuin);

    public readonly HomeVillageRuin ruin;
    public readonly bool inTheEye;
    public readonly List<HomeStood> stood = new();
    public readonly List<HomeLain> lain = new();
    readonly HomeClear clear, stops;
    public Vector2 Pot { get; private set; }
    readonly HomeFallen fallen;
    readonly IReadOnlyList<(Vector2 foot, float height)> standing;
    readonly Vector2 blows;

    public static readonly MadePlace[] Places = { Place(Key, morning), Place(EyeKey, eye) };

    public static HomeVillageAfter Morning => morning.Value;

    public static HomeVillageAfter Eye => eye.Value;

    static MadePlace Place(string key, HandedIn<HomeVillageAfter> of) =>
        new(key, () => of.Value.Settlement(key), () => of.Ground, new PlaceKit(HomeVillageKit.Kinds.Select(k => KindOf(k, key)).ToArray(), (b, below) => of.Value.Made(b, below), HomeVillageMade.Said, b => new[] { b.household.name })) { ready = () => of.There, people = () => HomeVillageMade.Plan.huts.Sum(h => h.household.People) };

    static string KindOf(string kit, string key) => kit + (key == EyeKey ? " in the eye" : Said);

    public static void Hand(Func<bool, HomeVillageAfter> made, ITestGround drawn, ITestGround drawnInTheEye)
    {
        morning.Hand(() => made(false), drawn);
        eye.Hand(() => made(true), drawnInTheEye);
    }

    HomeVillageAfter(HomeVillagePlan plan, HomeVillageRuin ruin, bool inTheEye, IReadOnlyList<(Vector2 foot, float height)> standing) : base(plan)
    {
        this.ruin = ruin;
        this.inTheEye = inTheEye;
        this.standing = standing ?? Array.Empty<(Vector2, float)>();
        blows = new Vector2(Vector2.Dot(ruin.storm.way, site.Side), Vector2.Dot(ruin.storm.way, site.toSea)).normalized;
        clear = new HomeClear(p => H(p.x, p.y) > 0.25f);
        stops = new HomeClear(p => H(p.x, p.y) > 0.1f);
        fallen = new HomeFallen(H);
    }

    public static HomeVillageAfter Of(HomeVillagePlan plan, HomeVillageRuin ruin, bool inTheEye = false, IReadOnlyList<(Vector2 foot, float height)> standing = null)
    {
        var a = new HomeVillageAfter(plan, ruin, inTheEye, standing);
        a.Lay();
        return a;
    }

    public IReadOnlyList<(KitRecipe recipe, Vector3 corner, float turn)> Between => all;

    bool shapesGone;

    public HomeVillageAfter Shaped() => shapesGone ? Of(plan, ruin, inTheEye, standing) : this;

    public void LetShapesGo()
    {
        shapesGone = true;
        all.Clear();
        all.TrimExcess();
        stood.Clear();
        stood.TrimExcess();
    }

    public SettlementPlan Settlement(string key)
    {
        var made = HomeVillageMade.Settlement(plan);
        var s = new SettlementPlan(key);
        foreach (var b in made.buildings) s.buildings.Add(new SettlementBuilding(b.at, b.front, b.wide, b.deep, b.floor, b.eaves, b.rise, b.wall, b.roof, b.lean, b.chimney, b.seed, b.household, b.walling, KindOf(b.kit, key)));
        s.pads.AddRange(made.pads);
        s.ways.AddRange(made.ways);
        s.decks.AddRange(made.decks);
        s.pieces.AddRange(all);
        return s;
    }

    KitRecipe Made(SettlementBuilding b, Func<Vector2, float> below) => stood.Find(s => s.building.seed == b.seed) is { } s ? s.recipe : HomeVillageKit.Make(b, plan, below, null);

    Vector2 InFrame(SettlementBuilding b, Vector2 way)
    {
        var p = Quaternion.Inverse(Quaternion.Euler(0f, b.Turn, 0f)) * new Vector3(way.x, 0f, way.y);
        return new Vector2(-p.x, -p.z);
    }

    HomeLeft Left(HomeRuined b) => inTheEye ? b.first : b.left;

    public HomeRuined SailHouse { get; private set; }

    void Lay()
    {
        foreach (var b in HomeVillageMade.Settlement(plan).buildings)
        {
            var r = b.seed >= 0 ? ruin.buildings[b.seed] : SailHouse = ruin.Fared(Sails(b));
            if (b.seed < 0 && r.left > HomeLeft.Bare) r.left = r.first = HomeLeft.Bare;
            var broken = new HomeBroken(b.seed + 2, r.first, Left(r), InFrame(b, ruin.storm.way));
            var recipe = HomeVillageKit.Make(b, plan, CottageDress.Below(b, (x, z) => plan.Ground(new Vector2(x, z))), broken);
            recipe.glows.Clear();
            stood.Add(new HomeStood { building = b, broken = broken, recipe = recipe });
            Footprint(b);
        }
        TheTree();
        Works();
        foreach (var p in HomeMorning.All) clear.Take(p.At, 0.45f);
        ThePot();
        foreach (var way in plan.ways)
            if (way.kind == HomeWayKind.Landing) Walked(way.line, 0.5f);
        TheGatesCanoe();
        Canoes();
        Roofs();
        Palms();
        Torn();
        Strand();
        Found();
        Litter();
    }

    HomeHut Sails(SettlementBuilding b) => new()
    {
        index = -1, name = b.household.name, form = HomeForm.Shed, raise = HomeRaise.Footing, walls = HomeWalls.Open, at = b.at, doorTo = site.Facing, wide = b.wide, deep = b.deep, wall = b.eaves, eaves = b.eaves, peak = b.eaves + b.rise, floor = b.floor,
        groundLow = plan.Ground(b.at), groundHigh = plan.Ground(b.at), age = 0.12f, household = new HomeHousehold(),
    };

    void Footprint(SettlementBuilding b)
    {
        if (b.seed < 0)
        {
            var at = L(b.at);
            clear.Take(at - new Vector2(b.wide * 0.5f - 2.2f, 0f), at + new Vector2(b.wide * 0.5f - 2.2f, 0f), b.deep * 0.5f + 0.55f);
            stops.Take(at - new Vector2(b.wide * 0.5f - 2.2f, 0f), at + new Vector2(b.wide * 0.5f - 2.2f, 0f), b.deep * 0.5f + 0.3f);
            return;
        }
        var h = plan.huts[b.seed];
        for (float x = -h.wide * 0.5f - 1f; x <= h.wide * 0.5f + 1f; x += 0.25f)
            for (float z = -h.deep * 0.5f - 1f; z <= h.deep * 0.5f + 1f; z += 0.25f)
            {
                var p = h.World(new Vector2(x, z));
                if (h.Outside(p) < 0.62f) clear.Take(L(p), 0.13f);
                if (h.Outside(p) < 0.3f) stops.Take(L(p), 0.13f);
            }
        if (h.raise == HomeRaise.Stilts) clear.Take(L(h.Door), L(h.stepFoot + (h.stepFoot - h.Door).normalized * 0.7f), 0.75f);
        else clear.Take(L(h.Door), L(h.DoorOut), 0.55f);
    }

    void Walked(Vector2[] line, float half)
    {
        for (int i = 1; i < line.Length; i++) clear.Take(L(line[i - 1]), L(line[i]), half);
    }

    void Stands(KitRecipe r)
    {
        foreach (var s in r.near)
        {
            float most = Mathf.Max(s.size.x, Mathf.Max(s.size.y, s.size.z));
            int n = Mathf.Max(1, Mathf.CeilToInt(most / 0.12f));
            var along = s.turn * (most == s.size.y ? Vector3.up : most == s.size.x ? Vector3.right : Vector3.forward) * most;
            float round = Mathf.Max(0.06f, (s.size.x + s.size.y + s.size.z - most - Mathf.Min(s.size.x, Mathf.Min(s.size.y, s.size.z))) * 0.5f);
            for (int k = 0; k <= n; k++)
            {
                var p = s.at + along * ((float)k / n - 0.5f);
                if (p.y - round < H(p.x, p.z) + 0.6f && p.y + round > H(p.x, p.z)) clear.Take(new Vector2(p.x, p.z), round);
                if (p.y + round > H(p.x, p.z) + 0.34f && p.y - round < H(p.x, p.z) + 1.7f) stops.Take(new Vector2(p.x, p.z), round);
            }
        }
        foreach (var g in r.grown)
            if (g.shown != GrownShown.Plain)
                foreach (var v in g.vertices)
                    if (v.y > H(v.x, v.z) + 0.03f && v.y < H(v.x, v.z) + 0.6f) clear.Take(new Vector2(v.x, v.z), 0.09f);
    }

    KitRecipe Again(KitRecipe was, Func<KitSolid, bool> solid, Func<string, bool> skin, bool stands = true)
    {
        var r = New(was.type);
        r.Begin(KitPart.Post, CityLooks.Drift);
        foreach (var s in was.near)
            if (solid(s)) r.near.Add(s);
        foreach (var g in was.grown)
            if (skin(g.look)) r.grown.Add(g);
        r.rests.AddRange(was.rests);
        if (stands) Stands(r);
        return r;
    }

    float Over(Vector3 p) => p.y - H(p.x, p.z);

    void Works()
    {
        foreach (var (was, _, _) in HomeVillageWorks.Of(plan))
        {
            if (Array.IndexOf(Same, was.type) >= 0) Again(was, s => was.type != "the children's green" || Over(s.at) < 0.75f, l => was.type != "the children's green" || l != CityLooks.GourdSkin, was.type is not ("the hillside" or "wall feet"));
            else if (was.type == "round the fire") RoundTheFire(was);
            else if (was.type == "the stall") Again(was, s => s.look == CityLooks.Drift && s.shape == SolidShape.Round && Over(s.at) < 2f || s.look == CityLooks.Drift && U(Mathf.RoundToInt(s.at.x * 50f), 8801) < 0.6f && Over(s.at) < 1f, _ => false);
            else if (was.type == "the board") Again(was, s => s.look == CityLooks.DarkWood && s.size.y > 1f || s.look == CityLooks.HomeGrey, _ => false);
            else if (was.type == "taro garden") Again(was, s => s.look is CityLooks.Drift or CityLooks.TreeBark && U(Mathf.RoundToInt(s.at.z * 40f), 8803) < 0.55f, _ => false);
        }
        Dock();
        Gate();
        SailWalk();
        Lines();
        Racks();
        Bananas();
        Lamps();
        Yard();
        Taro();
    }

    void RoundTheFire(KitRecipe was)
    {
        var r = Again(was, s => (new Vector2(s.at.x, s.at.z).magnitude > 1.35f || Over(s.at) < 0.42f) && !(s.look is CityLooks.LeafLight or CityLooks.Leaf or CityLooks.Stockfish) && !(s.look == CityLooks.HomeStraw && Over(s.at) is > 0.7f and < 1.7f) && !OfAMould(s) && !(s.look == CityLooks.FlameDeep && s.shape == SolidShape.Box), l => l is not (CityLooks.HomeFlameLow or CityLooks.HomeFlameHigh));
        r.glows.Clear();
    }

    bool OfAMould(KitSolid s) => plan.pieces.Exists(p => p.kind == HomePieceKind.MouldShelf && (L(p.at) - new Vector2(s.at.x, s.at.z)).magnitude < 1.2f) && s.shape is SolidShape.Cone or SolidShape.Dome;

    void Dock()
    {
        var foot = L(site.dockFrom);
        float v0 = foot.y - 0.5f, v1 = foot.y + site.dockLength, half = HomeVillageSite.DockWide * 0.5f, y = HomeVillageSite.DeckUp, head = v1 + HomeVillageSite.HeadLong, wide = HomeVillageSite.HeadHalfWide;
        var r = New("dock");
        Planks(r, new Vector3(0f, y, v0), new Vector3(0f, y, v1), half * 2f, 0);
        Planks(r, new Vector3(-wide, y, (v1 + head) * 0.5f), new Vector3(wide, y, (v1 + head) * 0.5f), head - v1, 90);
        r.Begin(KitPart.Post, CityLooks.TreeBark);
        int k = 0;
        for (float v = v0 + 1.2f; v < v1; v += 3.1f)
            foreach (float s in new[] { -1f, 1f })
            {
                k++;
                float lean = 0.32f * (U(k, 8811) - 0.35f), up = U(k, 8813) < 0.25f ? 0.02f : 0.55f;
                HomeParts.Bar(r, CityLooks.TreeBark, new Vector3(s * (half + 0.12f), H(s * half, v) - 0.5f, v), new Vector3(s * (half + 0.1f), y + up, v - lean), 0.24f);
            }
        foreach (float s in new[] { -1f, 1f }) HomeParts.Bar(r, CityLooks.TreeBark, new Vector3(s * (half - 0.15f), y - 0.2f, v0), new Vector3(s * (half - 0.15f), y - 0.2f, head), 0.18f);
        foreach (float x in new[] { -wide + 0.15f, 0f, wide - 0.15f })
            foreach (float v in new[] { v1 + 0.15f, head - 0.12f }) HomeParts.Bar(r, CityLooks.TreeBark, new Vector3(x, H(x, v) - 0.4f, v), new Vector3(x + 0.05f, y + (v > v1 + 1f ? 0.5f : 0.2f), v - 0.08f), 0.25f);
        var bell = L(plan.Piece(HomePieceKind.Bell).at);
        foreach (float s in new[] { -0.42f, 0.42f }) KitParts.Post(r, CityLooks.DarkWood, new Vector3(bell.x + s, y, bell.y), 2.15f, 0.13f);
        HomeParts.Bar(r, CityLooks.DarkWood, new Vector3(bell.x - 0.7f, y + 2.1f, bell.y), new Vector3(bell.x + 0.7f, y + 2.1f, bell.y), 0.15f);
        r.Add(SolidShape.Dome, CityLooks.GourdSkin, new Vector3(bell.x, y + 1.72f, bell.y), new Vector3(0.46f, 0.5f, 0.46f), Quaternion.identity);
        r.Add(SolidShape.Smooth, CityLooks.GourdSkin, new Vector3(bell.x, y + 1.7f, bell.y), new Vector3(0.52f, 0.08f, 0.52f), Quaternion.identity);
        HomeParts.Bar(r, CityLooks.Rope, new Vector3(bell.x, y + 2.05f, bell.y), new Vector3(bell.x, y + 1.9f, bell.y), 0.04f, SolidShape.Box);
    }

    public static bool Open(int plank) => 0.5f + 0.5f * KitNoise.Noise(plank * 0.21f, 3.7f, 8815) > 0.56f && plank % 5 != 0 || U(plank, 8817) < 0.07f;

    static void Planks(KitRecipe r, Vector3 from, Vector3 to, float wide, int first)
    {
        r.Begin(KitPart.Decking, CityLooks.Drift);
        var way = to - from;
        float l = way.magnitude;
        way /= l;
        var side = Vector3.Cross(Vector3.up, way);
        int n = Mathf.RoundToInt(l / 0.27f);
        for (int k = 0; k < n; k++)
        {
            if (Open(first + k)) continue;
            var at = from + way * (l * (k + 0.5f) / n) + Vector3.down * 0.05f;
            float askew = U(first + k, 8819) < 0.12f ? 0.1f : 0f;
            StiltParts.Slat(r, U(first + k, 8821) < 0.3f ? CityLooks.HomeGrey : CityLooks.Drift, at - side * (wide * 0.5f) - way * askew, at + side * (wide * 0.5f) + way * askew, l / n * 0.94f - askew, 0.09f, Vector3.up);
        }
    }

    void Gate()
    {
        var r = New("canoe gate");
        float at = HomeVillageWorks.GateAt, top = H(0f, at) + HomeVillageWorks.GateHigh;
        for (int s = -1; s <= 1; s += 2)
        {
            float u = s * HomeVillageWorks.GateHalf, g = H(u, at), high = s < 0 ? top + 0.75f : g + 2.3f;
            var foot = new Vector3(u * 1.06f, g - 0.6f, at);
            var end = new Vector3(u + blows.x * 0.35f, high, at + blows.y * (s < 0 ? 0.5f : 0.2f));
            HomeParts.Bar(r, CityLooks.DarkWood, foot, end, 0.42f);
            if (s > 0)
                for (int k = 0; k < 5; k++) HomeParts.Bar(r, CityLooks.HomeStraw, end + HomeParts.Way(72f * k) * 0.13f - Vector3.up * 0.06f, end + HomeParts.Way(72f * k) * 0.1f + Vector3.up * (0.15f + 0.25f * U(k, 8823)), 0.13f, SolidShape.Cone);
            for (int k = 0; k < (s < 0 ? 7 : 3); k++) r.Add(SolidShape.Round, k % 3 == 1 ? CityLooks.FlameDeep : k % 3 == 0 ? CityLooks.Coral : CityLooks.Saffron, Vector3.Lerp(foot, end, (1.1f + 0.62f * k) / (end - foot).magnitude), new Vector3(0.5f, k % 3 == 1 ? 0.2f : 0.09f, 0.5f), Quaternion.FromToRotation(Vector3.up, (end - foot).normalized));
            HomeParts.Boulders(r, d => new Vector3(u * 1.04f, g, at) + HomeParts.Way(d / 0.55f * Mathf.Rad2Deg) * 0.55f, 3.4f, 0.36f, 21 + s);
        }
        Stands(r);
    }

    void TheGatesCanoe()
    {
        var r = New("the gate's canoe across the way");
        float v = HomeVillageWorks.GateAt + blows.y * GateFell, turn = 74f;
        var way = HomeParts.Way(turn);
        float bow = H(way.x * 2.9f + 0.4f, v + way.z * 2.9f), stern = H(-way.x * 2.9f + 0.4f, v - way.z * 2.9f);
        var c = new KitRecipe("plain", "canoe", BuildingRole.Street, true, 0f, 0f, 1);
        HomeParts.Canoe(c, Vector3.zero, 0f, 7.4f, 9, CityLooks.FlameDeep, false, false);
        Tilted(r, c, new Vector3(0.4f, (bow + stern) * 0.5f + 0.14f, v), Quaternion.Euler(0f, turn, 0f) * Quaternion.Euler(Mathf.Atan2(stern - bow, 5.8f) * Mathf.Rad2Deg, 0f, 24f));
        Lies(r, "the village's first canoe", OfTheVillage, new Vector2(0.4f, v), turn, 7.6f, 0.62f, false);
    }

    void Lies(KitRecipe r, string what, int house, Vector2 at, float turn, float length, float half, bool second)
    {
        var way = HomeVillageSite.Compass(turn) * Mathf.Max(0f, length * 0.5f - half);
        clear.Take(at - way, at + way, half);
        stops.Take(at - way, at + way, half);
        lain.Add(new HomeLain(what, house, at - way, at + way, half, second));
        _ = r;
    }

    bool Lay(string what, int house, bool second, ref Vector2 at, ref float turn, float length, float half, float within, int seed)
    {
        if (!clear.Near(ref at, ref turn, length, half, within, seed)) return false;
        var way = HomeVillageSite.Compass(turn) * Mathf.Max(0f, length * 0.5f - half);
        lain.Add(new HomeLain(what, house, at - way, at + way, half, second));
        if (half >= 0.6f && what != "thatch") stops.Take(at - way, at + way, half * 0.85f);
        return true;
    }

    void SailWalk()
    {
        var r = New("sail walk");
        for (int k = 0; k < HomeVillageWorks.WalkPoles.Length; k++)
            foreach (float s in new[] { -1f, 1f })
            {
                int own = k * 2 + (s > 0f ? 1 : 0);
                float v = HomeVillageWorks.WalkPoles[k], share = U(own, 8831), high = share < 0.35f ? 0.6f + share : share < 0.6f ? 2.2f : 4.2f;
                var foot = G(s * HomeVillageWorks.WalkHalf, v, -0.4f);
                var head = foot + new Vector3(blows.x * 0.18f * high + s * 0.05f * high, high, blows.y * (0.08f + 0.2f * U(own, 8833)) * high);
                HomeParts.Bar(r, CityLooks.Drift, foot, head, 0.16f);
                HomeParts.Boulders(r, d => G(s * HomeVillageWorks.WalkHalf, v) + HomeParts.Way(d / 0.28f * Mathf.Rad2Deg) * 0.28f, 1.7f, 0.24f, 60 + own);
                if (high < 4f) continue;
                HomeParts.Bar(r, CityLooks.Rope, head, head + new Vector3(0.1f * s, -2.6f, blows.y * 0.35f), 0.03f, SolidShape.Box);
                if (own % 3 != 1) continue;
                var g = new Grown(r);
                g.Leaf(4, 7, (i, j) => head + new Vector3(s * 0.06f, -0.1f, 0f) + new Vector3(blows.x, 0f, blows.y) * (0.9f * i / 4f * (1f - 0.1f * j)) + Vector3.down * (2.5f * j / 7f + 0.7f * i / 4f * (1f - j / 7f)) + new Vector3(0.1f * Mathf.Sin(i * 2f + j), 0f, 0.05f * Mathf.Cos(j * 1.7f)), CityLooks.Pandanus, CityLooks.OldPlait);
            }
        Stands(r);
    }

    void Lines()
    {
        var r = New("the family's line");
        Vector3 a = G(11.6f, 10.4f, 2.1f), b = G(16.8f, 8.7f, 2.1f);
        foreach (var p in new[] { a, b }) HomeParts.Bar(r, CityLooks.Drift, p + Vector3.down * 2.3f, p + Vector3.up * 0.1f + new Vector3(blows.x, 0f, blows.y) * 0.4f, 0.1f);
        HomeParts.Bar(r, CityLooks.Rope, a + new Vector3(blows.x, -0.05f, blows.y) * 0.38f, G(12.4f, 8.3f, 0.04f), 0.03f, SolidShape.Box);
        Stands(r);
    }

    void Racks()
    {
        var r = New("drying fish");
        for (int k = 0; k < 2; k++)
        {
            float v = 20.4f + 1.5f * k;
            for (int j = 0; j < 3; j++)
            {
                float u = -11.6f + 2.7f * j;
                if (U(k * 3 + j, 8841) < 0.4f) continue;
                foreach (float s in new[] { -0.35f, 0.35f }) HomeParts.Bar(r, CityLooks.Drift, G(u + s, v, -0.2f), G(u - s * 0.3f, v + 0.3f * blows.y, 1.9f), 0.08f);
            }
        }
        foreach (var s in plan.shore)
        {
            if (s.kind != HomeShoreKind.NetRack) continue;
            var at = L(s.at);
            var way = HomeParts.Way(Turn(s.turn));
            for (int k = -1; k <= 1; k++)
            {
                float u = at.x + way.x * s.lng * 0.5f * k, v = at.y + way.z * s.lng * 0.5f * k;
                float high = U(k + s.name.Length, 8843) < 0.5f ? 0.5f : 1.8f;
                HomeParts.Bar(r, CityLooks.Drift, G(u, v, -0.4f), G(u, v, high) + new Vector3(blows.x, 0f, blows.y) * (0.22f * high), 0.12f);
            }
        }
        Stands(r);
    }

    void Bananas()
    {
        var r = New("bananas");
        int k = 0;
        foreach (var (u, v, h) in new[] { (10.6f, -16.8f, 3.6f), (11.7f, -15.7f, 2.9f), (-18f, -5.4f, 3.7f), (-19.3f, -6.6f, 3f), (19.7f, 1.6f, 3.8f), (20.7f, 3f, 3.1f), (19.5f, 5.2f, 3.3f), (12.4f, 11.4f, 3.4f), (13.3f, 12.7f, 2.8f), (-13.6f, 11.6f, 3.2f), (14.6f, 23.2f, 3.4f), (9.2f, 19.2f, 2.6f) })
        {
            var foot = new Vector2(u, v);
            float turn = Mathf.Atan2(blows.x, blows.y) * Mathf.Rad2Deg + 60f * (U(k, 8851) - 0.5f);
            for (int t = 0; t < 12; t++)
            {
                float way = turn + (t % 2 == 0 ? 1f : -1f) * 15f * ((t + 1) / 2);
                var end = foot + HomeVillageSite.Compass(way) * (h * 0.95f);
                if (!clear.Free(foot + HomeVillageSite.Compass(way) * 0.5f, end, 0.4f)) continue;
                fallen.Banana(r, foot, way, h, 200 + k);
                clear.Take(foot, end, 0.5f);
                break;
            }
            k++;
        }
    }

    void Lamps()
    {
        var r = New("lamp posts");
        int k = 0;
        foreach (var (u, v) in new[] { (-3.9f, 8.9f), (7.6f, 6.6f), (9.4f, -19.2f), (13.2f, 27.6f), (-13.3f, -3f) })
        {
            var lean = new Vector3(blows.x, 0f, blows.y) * (0.5f * U(k, 8861)) + new Vector3(0.12f * (U(k, 8863) - 0.5f), 0f, 0f);
            var foot = G(u, v, -0.3f);
            var head = G(u, v, 2.3f) + lean;
            HomeParts.Bar(r, CityLooks.Drift, foot, head, 0.13f);
            if (k++ % 2 == 0) HomeParts.Bar(r, CityLooks.Drift, head + Vector3.down * 0.15f, head + new Vector3(0.5f, 0.05f, -0.3f), 0.07f);
        }
        var bench = G(HomeLived.Bench(plan).x, HomeLived.Bench(plan).y);
        StiltParts.Slat(r, CityLooks.Drift, bench + new Vector3(-1.2f, 0.42f, 0f), bench + new Vector3(1.2f, 0.42f, 0f), 0.42f, 0.08f, Vector3.up);
        r.Rest(bench + Vector3.up * 0.46f, 0f, RestPose.Seat, 2);
        foreach (float s in new[] { -0.9f, 0.9f }) HomeParts.Stone(r, bench + new Vector3(s, 0.1f, 0f), new Vector3(0.24f, 0.27f, 0.22f), 30f, 81, CityLooks.Coral);
        Stands(r);
    }

    void Yard()
    {
        var r = New("canoe yard");
        var at = L(plan.Piece(HomePieceKind.CanoeYard).at);
        HomeParts.Bar(r, CityLooks.TreeBark, G(at.x + 3f, at.y - 5.6f, 0.24f), G(at.x + 3.6f, at.y - 0.6f, 0.24f), 0.5f, SolidShape.Smooth);
        HomeParts.Fire(r, G(at.x - 5.6f, at.y - 1.4f), 0.9f, 25, false);
        var cook = G(HomeVillageWorks.Cook.x, HomeVillageWorks.Cook.y);
        r = New("the family's fire");
        HomeParts.Fire(r, cook, 0.8f, 41, false);
        r.Add(SolidShape.Dome, CityLooks.Soot, cook + new Vector3(0.75f, 0.17f, 0.1f), new Vector3(0.52f, 0.34f, 0.52f), Quaternion.Euler(100f, 40f, 0f));
        Stands(r);
    }

    void Taro()
    {
        var r = New("taro garden");
        for (int i = 0; i < 6; i++)
            for (int j = 0; j < 4; j++)
                if (U(i * 4 + j, 8871) < 0.7f) HomeParts.Taro(r, G(-0.4f + 1.05f * i + 0.25f * U(i * 9 + j, 8171), -22.8f + 1.15f * j + 0.3f * U(i * 7 + j, 8173), -0.02f), 0.3f + 0.25f * U(i * 5 + j, 8175), i * 11 + j);
    }

    void TheTree()
    {
        var t = HomeVillageWorks.Tree;
        var foot = G(t.x, t.y);
        var (recipe, _) = HomeFlameTree.Make(p => H(t.x + p.x, t.y + p.y) - foot.y, stripped: blows);
        var world = site.At(t.x, t.y);
        all.Add((recipe, new Vector3(world.x, foot.y, world.y), site.Facing));
        clear.Take(t, 1.9f);
        stops.Take(t, 1.7f);
        for (int k = 0; k < 9; k++) clear.Take(t, t + HomeVillageSite.Compass(40f * k + 8f) * 3.4f, 0.22f);
        var r = New("caught in the tree");
        int caught = 0;
        foreach (var (limb, share) in new[] { (0, 0.7f), (1, 0.95f), (2, 0.6f), (3, 0.85f), (4, 0.75f), (5, 0.98f), (6, 0.55f) }) HomeFallen.Caught(r, foot + HomeFlameTree.OnLimb(limb, share) + Vector3.up * 0.2f, 0.75f + 0.5f * U(limb, 8881), caught++ % 3 == 1 ? CityLooks.HomeGrey : CityLooks.HomeThatch, 700 + limb);
        var rope = foot + HomeFlameTree.OnLimb(4, 0.88f);
        HomeParts.Bar(r, CityLooks.Rope, rope, new Vector3(rope.x, H(rope.x, rope.z) + 0.5f, rope.z), 0.035f, SolidShape.Box);
        Petals();
    }

    void Petals()
    {
        var r = New("petals");
        var g = new Grown(r) { shown = GrownShown.Whole };
        for (int k = 0; k < 2600; k++)
        {
            float a = 360f * U(k, 7951), d = 13f * Mathf.Sqrt(U(k, 7953)), gone = 26f * U(k, 8891) * U(k, 8892);
            var p = HomeVillageWorks.Tree + HomeVillageSite.Compass(a) * d + blows * gone;
            if (H(p.x, p.y) < 0.4f || plan.huts.Exists(h => h.Outside(site.At(p.x, p.y)) < 0.1f)) continue;
            float s = 0.035f + 0.04f * U(k, 7955);
            var turn = Quaternion.Euler(0f, 360f * U(k, 7959), 0f);
            var at = G(p.x, p.y, 0.022f);
            Vector3 u = turn * Vector3.right * s, v = turn * Vector3.forward * (s * 0.7f);
            var skin = g.Of(U(k, 7963) < 0.42f ? CityLooks.FlameDeep : U(k, 7963) < 0.6f ? CityLooks.Flame : U(k, 7963) < 0.8f ? CityLooks.Leaf : CityLooks.DryLeaf);
            HomeParts.Face(skin, at - u, at + v, at + u, Vector3.up);
            HomeParts.Face(skin, at - u, at + u, at - v, Vector3.up);
        }
    }

    void Canoes()
    {
        foreach (var s in ruin.strewn)
        {
            if (s.board) continue;
            var own = plan.shore.Find(x => x.name == s.name);
            var at = L(s.at);
            float turn = Turn(s.turn);
            int seed = s.name.Length;
            if (own.kind == HomeShoreKind.Canoe)
            {
                bool rigged = own.lng > 5.5f && own.hut != HomeVillageData.Boatwright && !own.upturned, over = own.upturned || seed % 3 == 0 && !rigged;
                float half = rigged ? 1.3f : 0.6f;
                if (!Lay(s.name, own.hut, false, ref at, ref turn, own.lng + 0.3f, half, 14f, seed)) continue;
                var r = New(s.name);
                var way = HomeParts.Way(turn);
                float bow = H(at.x + way.x * own.lng * 0.4f, at.y + way.z * own.lng * 0.4f), stern = H(at.x - way.x * own.lng * 0.4f, at.y - way.z * own.lng * 0.4f);
                var c = new KitRecipe("plain", "canoe", BuildingRole.Street, true, 0f, 0f, 1);
                HomeParts.Canoe(c, Vector3.zero, 0f, own.lng, seed, over ? null : own.hut == HomeVillageData.FisherPair ? CityLooks.Saffron : own.hut == HomeVillageData.Boatwright ? CityLooks.FlameDeep : CityLooks.Indigo, false, rigged, over ? 180f : 0f);
                float roll = over || rigged ? 0f : 26f * (seed % 2 == 0 ? 1f : -1f);
                Tilted(r, c, new Vector3(at.x, Mathf.Max((bow + stern) * 0.5f, H(at.x, at.y)) + (over ? 0.62f : roll != 0f ? 0.12f : 0.02f), at.y), Quaternion.Euler(0f, turn, 0f) * Quaternion.Euler(Mathf.Atan2(stern - bow, own.lng * 0.8f) * Mathf.Rad2Deg, 0f, roll));
            }
            else if (own.kind == HomeShoreKind.NetRack && Lay(s.name, own.hut, false, ref at, ref turn, own.lng, 0.75f, 10f, seed)) fallen.Net(New(s.name), at, turn, own.lng * 0.92f, 1.3f, seed);
        }
    }

    string Name(int house) => house < 0 ? "the sail house" : plan.huts[house].name;

    void Roofs()
    {
        foreach (var s in stood)
        {
            if (!s.broken.Down || s.building.seed < 0) continue;
            var h = plan.huts[s.building.seed];
            if (h.form != HomeForm.Long) continue;
            var blew = s.broken.Second ? -blows : blows;
            float along = Turn(h.doorTo) + 90f, length = h.wide * 0.62f, deep = 2.7f;
            var at = L(h.at) + blew * (h.deep * 0.5f + 3.2f);
            float turn = along + 24f * (U(h.index, 8901) - 0.5f);
            for (float share = 1f; share > 0.5f; share -= 0.16f)
            {
                var p = at;
                float t = turn;
                if (!Lay("a side of its roof", h.index, s.broken.Second, ref p, ref t, length * share + 0.9f, deep * 0.5f + 0.5f, 7f, h.index)) continue;
                fallen.RoofSide(New("the roof of " + h.name), p, t + 90f, length * share, deep, h.age, 900 + h.index);
                break;
            }
        }
    }

    void Palms()
    {
        var r = New("palms down");
        int k = 0;
        foreach (var p in ruin.palms)
        {
            k++;
            if (inTheEye && p.second) continue;
            var foot = L(p.foot);
            if (plan.huts.Exists(h => h.Outside(p.foot) < 1f) || clear.Taken(foot)) continue;
            float turn = Turn(p.turn);
            bool lies = false;
            for (int t = 0; t < 11 && !lies; t++)
            {
                float way = turn + (t % 2 == 0 ? 1f : -1f) * 7f * ((t + 1) / 2);
                var on = HomeVillageSite.Compass(way);
                if (!clear.Free(foot, foot + on * p.height, 0.3f) || !clear.Free(foot + on * p.height, foot + on * (p.height + 0.3f), 1.1f)) continue;
                fallen.Palm(r, foot, way, p.height, k, true);
                clear.Take(foot, foot + on * p.height, 0.34f);
                clear.Take(foot + on * p.height, 1.5f);
                lain.Add(new HomeLain("a palm", OfTheVillage, foot, foot + on * p.height, 0.3f, p.second));
                lies = true;
            }
            if (lies) continue;
            fallen.Palm(r, foot, turn, p.height, k, false);
            clear.Take(foot, 0.35f);
        }
        r = New("caught in the palms");
        int hung = 0;
        foreach (var (foot, height) in standing.OrderBy(p => (p.foot - site.middle).sqrMagnitude))
        {
            float off = (foot - site.middle).magnitude;
            if (off < HangsPast || off > HangsTo || height < 6f || Vector2.Dot((L(foot)).normalized, blows) < 0.1f || hung >= 9) continue;
            var at = L(foot);
            if (U(hung + (int)off, 8911) < 0.4f) continue;
            HomeFallen.Caught(r, G(at.x, at.y, height * 0.9f), 0.8f + 0.5f * U(hung, 8913), hung % 3 == 0 ? CityLooks.HomeGrey : CityLooks.HomeThatch, 730 + hung);
            hung++;
        }
    }

    void Torn()
    {
        int own = 0;
        foreach (var s in stood)
        {
            int house = s.building.seed;
            var centre = L(s.building.at);
            float reach = Mathf.Max(s.building.wide, s.building.deep) * 0.5f;
            var r = New("torn from " + Name(house));
            int thatch = 0, straw = 0;
            foreach (var t in s.broken.taken)
            {
                own++;
                if (t.part == HomePart.Thatch)
                {
                    thatch++;
                    if (U(own, 8921) > FoundThatch || U(own, 8923) < InTheSea) continue;
                    if (straw-- > 0) continue;
                    straw = U(own, 8925) < 0.4f ? 1 : 0;
                }
                else if (U(own, 8927) < 0.26f) continue;
                var blew = t.second ? -blows : blows;
                float far = t.part switch { HomePart.Thatch => 1.4f + 25f * Mathf.Pow(U(own, 8931), 2.2f), HomePart.Mat => 1.5f + 15f * Mathf.Pow(U(own, 8931), 1.6f), HomePart.Post => 0.8f + 3f * U(own, 8931), HomePart.Board => 1.5f + 9f * U(own, 8931), _ => 1f + 8f * Mathf.Pow(U(own, 8931), 1.7f) };
                var aside = new Vector2(blew.y, -blew.x);
                var at = centre + blew * (reach * 0.75f + far) + aside * ((U(own, 8933) - 0.5f) * (2f * reach + 0.5f * far));
                float wind = Mathf.Atan2(blew.x, blew.y) * Mathf.Rad2Deg, turn = wind + (U(own, 8935) - 0.5f) * (t.part == HomePart.Thatch ? 70f : 110f) + (t.part is HomePart.Rafter or HomePart.Board && U(own, 8937) < 0.4f ? 90f : 0f);
                if (t.part == HomePart.Thatch)
                {
                    float size = straw > 0 ? 1.45f : 1f, length = size * (0.8f + 0.8f * U(own, 8939)), wide = size * (0.5f + 0.35f * U(own, 8941));
                    if (Lay("thatch", house, t.second, ref at, ref turn, length * 1.25f, wide * 0.6f, 4.5f, own)) fallen.Drift(r, at, turn, length, wide, 0.09f + 0.1f * U(own, 8943), t.look, own);
                }
                else if (t.part == HomePart.Mat)
                {
                    if (t.length < 0.7f) continue;
                    if (Lay("a wall mat", house, t.second, ref at, ref turn, 1.7f, 0.55f, 5f, own)) fallen.Mat(r, at, turn, 1.6f, Mathf.Min(1.05f, t.length), t.look, own);
                }
                else if (t.part == HomePart.Board)
                {
                    if (Lay("a floor board", house, t.second, ref at, ref turn, t.length, 0.14f, 5f, own)) fallen.Board(r, at, turn, t.length, 0.22f, t.look);
                }
                else if (t.length > 0.35f && Lay(t.part == HomePart.Post ? "a post" : "a rafter", house, t.second, ref at, ref turn, t.length + 0.2f, 0.09f, 5f, own)) fallen.Pole(r, at, turn, t.length, t.part == HomePart.Post ? 0.13f : 0.08f, t.look, own);
            }
            for (int k = 0; k < Mathf.RoundToInt(thatch * InTheSea); k++) wrackOf.Add(house);
        }
    }

    readonly List<int> wrackOf = new();

    void Strand()
    {
        var r = New("the sea's highest line");
        var line = new List<(Vector2 at, float turn)>();
        for (float u = -40f; u < 46f; u += 0.5f)
            for (float v = 46f; v > -14f; v -= 0.25f)
                if (H(u, v) < HomeVillageRuin.SeaReach * Wrack && H(u, v - 0.25f) >= HomeVillageRuin.SeaReach * Wrack)
                {
                    line.Add((new Vector2(u, v), 0f));
                    break;
                }
        for (int k = 0; k + 1 < line.Count; k++)
        {
            var d = line[k + 1].at - line[k].at;
            line[k] = (line[k].at, d.magnitude > 4f ? 0f : Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg);
        }
        int own = 0;
        foreach (var s in ruin.strewn)
        {
            if (!s.board) continue;
            own++;
            var at = L(s.at);
            float turn = Turn(s.turn), length = Mathf.Min(2.4f, s.lng);
            if (Lay("a board of the dock", OfTheVillage, false, ref at, ref turn, length, 0.16f, 6f, own)) fallen.Board(r, at, turn, length, 0.25f, own % 4 == 0 ? CityLooks.HomeGrey : CityLooks.Drift);
        }
        foreach (var (at, turn) in line) wrack.Add((site.At(at.x, at.y), turn + site.Facing));
        if (line.Count == 0) return;
        var order = wrackOf.Select((h, k) => (h, roll: U(k, 8949))).OrderBy(x => x.roll).Select(x => x.h).ToList();
        for (int k = 0; k < wrackOf.Count; k++)
        {
            int house = order[k];
            var (at, turn) = line[Mathf.Min(line.Count - 1, (int)(U(k, 8951) * line.Count))];
            at.y += 0.9f * (U(k, 8953) - 0.35f);
            float length = 0.9f + 1.3f * U(k, 8955), wide = 0.35f + 0.25f * U(k, 8957);
            turn += 24f * (U(k, 8959) - 0.5f);
            if (Lay("thatch", house, false, ref at, ref turn, length * 1.25f, wide * 0.62f, 1.6f, 3000 + k)) fallen.Drift(r, at, turn, length, wide, 0.07f + 0.07f * U(k, 8961), k % 4 == 1 ? CityLooks.SeaWeed : CityLooks.HomeGrey, 3000 + k);
        }
    }

    void Found()
    {
        var r = New("found in the morning");
        int k = 0;
        foreach (var s in stood)
        {
            if (s.broken.Furnished || s.building.seed < 0) continue;
            var h = plan.huts[s.building.seed];
            var blew = s.broken.Second ? -blows : blows;
            for (int n = 0; n < 3; n++)
            {
                k++;
                var at = L(h.at) + blew * (h.deep * 0.5f + 1.5f + 5f * U(k, 8971)) + new Vector2(blew.y, -blew.x) * (6f * (U(k, 8973) - 0.5f));
                float turn = 360f * U(k, 8975);
                if (!Lay(n == 0 ? "a pot" : n == 1 ? "a basket" : "a gourd", h.index, s.broken.Second, ref at, ref turn, 0.8f, 0.36f, 5f, k)) continue;
                if (n == 0) fallen.RainPot(r, at, 0.8f + 0.2f * U(k, 8977), k % 2 == 0 ? CityLooks.OldPlait : CityLooks.GourdSkin);
                else if (n == 1) Basket(r, G(at.x, at.y), turn, 0.44f, k);
                else r.Add(SolidShape.Dome, CityLooks.GourdSkin, G(at.x, at.y, 0.1f), new Vector3(0.3f, 0.2f, 0.3f), Quaternion.Euler(0f, turn, 0f));
            }
        }
        foreach (var s in stood)
        {
            if (!s.broken.Down || s.building.seed < 0 || plan.huts[s.building.seed].form == HomeForm.Shed) continue;
            var h = plan.huts[s.building.seed];
            float up = h.floor;
            var bed = L(h.World(new Vector2(h.wide * 0.18f, -h.deep * 0.16f)));
            var g = new Grown(r);
            if (h.raise != HomeRaise.Stilts) g.Leaf(5, 3, (i, j) => new Vector3(bed.x - 0.8f + 0.32f * i, up + 0.03f + 0.07f * U(h.index * 9 + i * 4 + j, 8981), bed.y - 0.45f + 0.3f * j), h.index % 2 == 0 ? CityLooks.Indigo : CityLooks.Saffron, CityLooks.OldPlait);
        }
    }

    void Litter()
    {
        var r = New("straw and leaves");
        var g = new Grown(r) { shown = GrownShown.Whole };
        string[] looks = { CityLooks.HomeThatch, CityLooks.HomeGrey, CityLooks.HomeStraw, CityLooks.DryLeaf, CityLooks.LeafDeep, CityLooks.HomeDark };
        var from = stood.FindAll(s => s.broken.taken.Exists(t => t.part == HomePart.Thatch));
        for (int k = 0; k < LitterPieces && from.Count > 0; k++)
        {
            var s = from[k % from.Count];
            var blew = s.broken.Second && k % 3 != 0 ? -blows : blows;
            float off = 30f * Mathf.Pow(U(k, 9001), 1.8f);
            var p = L(s.building.at) + blew * (off - 2f) + new Vector2(blew.y, -blew.x) * ((U(k, 9003) - 0.5f) * (9f + 0.7f * off));
            if (H(p.x, p.y) < 0.35f || plan.huts.Exists(h => h.Outside(site.At(p.x, p.y)) < 0.05f)) continue;
            float half = 0.1f + 0.2f * U(k, 9005), wide = 0.014f + 0.02f * U(k, 9007), turn = Mathf.Atan2(blew.x, blew.y) * Mathf.Rad2Deg + 110f * (U(k, 9009) - 0.5f);
            var way = HomeVillageSite.Compass(turn);
            var side = new Vector3(way.y, 0f, -way.x) * wide;
            Vector3 a = G(p.x - way.x * half, p.y - way.y * half, 0.025f), b = G(p.x + way.x * half, p.y + way.y * half, 0.03f);
            var skin = g.Of(looks[(int)(U(k, 9011) * looks.Length * 0.999f)]);
            HomeParts.Face(skin, a - side, b, a + side, Vector3.up);
        }
    }

    void ThePot()
    {
        Vector2 whole = new(-3.75f, -2.65f);
        float round = 0f;
        if (!Lay("the pot by the fire", OfTheVillage, false, ref whole, ref round, 0.8f, 0.4f, 3f, 1)) return;
        fallen.RainPot(New("the pot by the fire"), whole, 1.05f, CityLooks.OldPlait);
        Pot = whole;
        stops.Take(whole, 0.4f);
    }

    public List<Vector2> Way(Vector2 from, Vector2 to)
    {
        var way = stops.Way(L(from), L(to), 0.28f);
        way[0] = L(from);
        way[^1] = L(to);
        return way.ConvertAll(p => site.At(p.x, p.y));
    }

    readonly List<(Vector2 at, float turn)> wrack = new();

    public IReadOnlyList<(Vector2 at, float turn)> SeasLine => wrack;

    public Vector2? Room(Vector2 world, float turn, float length, float half, float within, int seed)
    {
        var at = L(world);
        float way = turn - site.Facing;
        return clear.Near(ref at, ref way, length, half, within, seed) ? site.At(at.x, at.y) : null;
    }

    public void LiesToo(Vector2 a, Vector2 b, float half)
    {
        clear.Take(L(a), L(b), half);
        stops.Take(L(a), L(b), half);
    }

    public bool Walkable(Vector2 world, float body = 0.2f) => stops.Open(L(world), body);

    static void Basket(KitRecipe r, Vector3 at, float turn, float wide, int seed)
    {
        var g = new Grown(r) { at = at + Vector3.up * (wide * 0.46f), turn = Quaternion.Euler(0f, turn, 0f) * Quaternion.Euler(86f, 0f, 0f) };
        HomeParts.Lathe(g, Vector3.zero, new[] { new Vector2(0.01f, 0f), new Vector2(0.36f, 0.01f), new Vector2(0.46f, 0.3f), new Vector2(0.44f, 0.7f), new Vector2(0.41f, 0.7f), new Vector2(0.42f, 0.3f), new Vector2(0.33f, 0.05f), new Vector2(0.01f, 0.04f) }, wide, 14, seed % 2 == 0 ? CityLooks.Pandanus : CityLooks.Plait);
    }
}
