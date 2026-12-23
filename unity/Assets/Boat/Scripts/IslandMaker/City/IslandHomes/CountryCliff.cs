using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The people of the cliff of birds on islands that have no cliff (HomesHand). So they built one. Each house is a piece of cliff: the city's bowed white front with its door (RookeryLandingKit), and behind it a stack of ledges as high as they could pile it, streaked white, turfed on top, with birds on every ledge, for birds come to a ledge as cats come to a lap. One lives inside the rock as at home, in rooms cut round. The old and the boats have round turf huts with stones hung on the roof ropes. Everybody is still roped when they go up; there is a rope lift over a drop of two metres, and it is kept oiled.
public sealed class CountryCliff : CountryHand
{
    public const string Crag = "country crag house", Hut = "country turf hut";
    public static readonly string[] Kinds = { Crag, Hut };
    const float Aside = 0.6f, Behind = 0.9f;
    const string White = RookeryParts.White, Black = RookeryParts.Black, Deep = RookeryParts.Deep, Bare = RookeryParts.Bare, Streak = RookeryParts.Streak, Straw = RookeryParts.Straw, Turf = RookeryParts.Turf, Scrub = RookeryParts.Scrub, Yolk = RookeryParts.Yolk;

    public override string People => "cliff";
    public override string Country => "the people of the cliff of birds";
    public override (string name, string shown)[] Goods { get; } = new[] { ("eggs in ash", "0"), ("feather quilts", "1"), ("split herring", "2"), ("down for pillows", "3") };
    static readonly string[] makers = { "egg counter", "quilter", "salter", "down sorter" };
    public override string[] Finds { get; } = new[] { "a blown egg with a name in it, on a ledge no bird uses", "a ring of white stones where somebody feeds one lame gull", "a climbing rope with nine splices, hung up for good" };
    public override PersonDress Dress => PersonDress.Coat;
    public override string[] Cloths { get; } = { CityLooks.Linen, CityLooks.BoneHide, CityLooks.OldOchre, CityLooks.Linen, CityLooks.DarkHide, CityLooks.Cloth };
    public override PlaceGlow[] Glows { get; } = { new(CityLooks.LampFlame, 0.6f, 1.5f), new(CityLooks.OilPane, 0.16f, 0.3f, ball: 0f, body: 0.4f), new(CityLooks.Ember, 0.15f), new(CityLooks.HomeFlameHigh, 0.94f, 0.5f, burns: true) };
    public override PlaceKit Kit { get; } = Kept(Kinds, Make);
    protected override string[] Planks { get; } = { CityLooks.OldPlank, CityLooks.WornPlank, CityLooks.OldLog };
    protected override string Beast => "a goose";
    protected override string Edging => "a dry wall";
    protected override int Herd => 7;

    static readonly Dictionary<string, string> trades = new()
    {
        ["egg counter"] = "the egg counter's house",
        ["quilter"] = "the quilter's house",
        ["salter"] = "the salter's house",
        ["down sorter"] = "the quilter's house",
        ["rope walker"] = "the rope walker's house",
        ["net mender"] = "the net mender's house",
        ["basket weaver"] = "the basket weaver's house",
        ["oil presser"] = "the oil woman's house",
        ["climber"] = "the climber's house",
        ["garden digger"] = "the digger's house",
        ["skua watcher"] = "the skua watcher's house",
        ["old egg-taker"] = "the first egg-taker's house",
    };

    static string RoomOf(string name)
    {
        foreach (var (trade, room) in trades)
            if (name.Contains($" {trade}")) return room;
        return "the widow's hut";
    }

    static bool Dark_(string biome) => biome is "cone" or "ashgarden" or "organ" or "birdmount" or "moor" or "rust" or "geode";
    static bool Dry(string biome) => biome is "salt" or "glass" or "thorn" or "dryreef" or "ice" or "whalefall";

    protected override void Restuffed(KitRecipe r, string biome) => Turned(r, biome);

    static void Turned(KitRecipe r, string biome)
    {
        bool dark = Dark_(biome), dry = Dry(biome);
        if (dark && !dry) return;
        CountryLooks.Turned(r, look => look switch
        {
            RookeryParts.Black => dark ? look : CityLooks.Slate,
            RookeryParts.Burrow => dry ? CityLooks.EarthFloor : look,
            CityLooks.CliffTurf => dry ? CityLooks.HomeGrey : look,
            RookeryParts.Straw => dry ? CityLooks.HomeStraw : look,
            _ => look,
        });
    }

    static KitRecipe Make(SettlementBuilding h, Func<Vector2, float> below)
    {
        bool hut = h.kit == Hut;
        float aside = hut ? 0.1f : Aside, wide = h.wide - 2f * aside, deep = h.deep - (hut ? 0.1f : Behind);
        var home = new SettlementHousehold(RoomOf(h.household.name), h.household.name, true, CottageTrade.Fisher, h.eaves > 4f ? Standing.High : Standing.Low, h.household.people);
        var own = new SettlementBuilding(h.at, h.front, wide, deep, h.floor, h.eaves, h.rise, h.wall, h.roof, U(h.seed, 1, 11301) < 0.6f, !hut, h.seed, home, h.walling, hut ? RookeryLandingKit.NestHut : RookeryLandingKit.GalleryHouse);
        var r = RookeryLandingKit.Make(own, _ => -0.06f).Shifted(V(aside, 0f, 0f), h.kit, h.wide, h.deep);
        if (!hut) Rock(r, h);
        KitRoomed.Light(r, CityLooks.Linen);
        foreach (var room in r.storeys)
        {
            var (lo, hi) = (room.lo, room.hi);
            room.lo = V(aside + 0.2f, lo.y - 0.15f, 0.2f);
            room.hi = V(h.wide - aside - 0.2f, Mathf.Max(hi.y, lo.y + 2.6f), h.deep);
            (lo, hi) = (V(room.lo.x, lo.y, lo.z), V(room.hi.x, hi.y, hi.z));
            room.small.Add((V((lo.x + hi.x) * 0.5f, lo.y + 1.8f, (lo.z + hi.z) * 0.5f), hut ? 0.22f : 0.3f, CityLooks.LampFlame));
            room.lamp ??= V((lo.x + hi.x) * 0.5f, lo.y + 1.9f, (lo.z + hi.z) * 0.5f);
            room.small.Add((V(lo.x * 0.25f + hi.x * 0.75f, lo.y + 1.2f, hi.z - 0.5f), 0.18f, CityLooks.LampFlame));
        }
        if (h.household.lived) BoneSkin.Smoke(r, hut ? V(h.wide * 0.5f, h.eaves + h.rise + 0.2f, h.deep * 0.5f) : V(aside + 0.2f + 0.16f * wide, h.eaves + 1.6f, 1.8f), 0.7f);
        r.block.Clear();
        r.Block(SolidShape.Box, hut ? Straw : White, V(aside, 0f, 0.4f), V(h.wide - aside, h.eaves + (hut ? h.rise : 0.8f), h.deep));
        Turned(r, h.wall.Substring(8));
        return r;
    }

    const int Around = 20;

    static Vector3 OnRock(float t, float grow, float y, float mid, float half, float z0, float z1)
    {
        float a = Mathf.PI * (1f - t), c = Mathf.Cos(a), s = Mathf.Sin(a);
        return new Vector3(mid + Mathf.Sign(c) * Mathf.Pow(Mathf.Abs(c), 0.42f) * (half + grow), y, z0 + Mathf.Pow(Mathf.Max(0f, s), 0.5f) * (z1 - z0 + grow));
    }

    static void Stacked(Grown g, int seed, float mid, float half, float z0, float z1, float front, float back, int courses, float lean, int birds, bool capped = true, float shoulder = float.NaN)
    {
        float High(int i) => Mathf.Lerp(front, back, Mathf.Pow(Mathf.Sin(Mathf.PI * i / Around), 0.8f)) * (0.95f + 0.1f * U(seed, i / 2, 11311));
        float Grow(int j) => -lean * j + 0.12f * (U(seed, j, 11313) - 0.5f);
        Vector3 P(int i, int j, bool top)
        {
            float jag = 0.16f * (U(seed + i * 7, j, 11315) - 0.5f), y = j + (top ? 1 : 0) == 0 ? -0.5f : High(i) * (j + (top ? 1f : 0f) + 0.16f * (U(seed, i / 3 + j * 9, 11317) - 0.5f)) / courses;
            return OnRock(i / (float)Around, Grow(j) + jag, y, mid, half, z0, z1);
        }
        string Of(int i, int j)
        {
            float u = U(seed + i / 2, j, 11319);
            return j >= courses - 1 ? u < 0.75f ? White : Streak : u < 0.44f ? White : u < 0.74f ? Streak : u < 0.93f ? Bare : Deep;
        }
        void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, string look)
        {
            foreach (var (u, v, w) in new[] { (a, b, c), (a, c, d), (a, c, b), (a, d, c) }) g.Facet(u, v, w, look);
        }
        Vector3 Out(int i, int j, float by, float down)
        {
            var p = P(i, j, true);
            var way = new Vector3(p.x - mid, 0f, p.z - (z0 + z1) * 0.5f).normalized;
            return p + way * by - Vector3.up * down;
        }
        float Jut(int i, int j) => U(seed + i / 3, j, 11333) < 0.24f ? 0.05f : 0.2f + 0.2f * U(seed + i, j, 11335);
        for (int j = 0; j < courses; j++)
            for (int i = 0; i < Around; i++)
            {
                Vector3 a = P(i, j, false), b = P(i + 1, j, false), c = P(i + 1, j, true), d = P(i, j, true);
                if (j > 0) (a.y, b.y) = (P(i, j - 1, true).y - 0.03f, P(i + 1, j - 1, true).y - 0.03f);
                var m = Vector3.Lerp(Vector3.Lerp(a, b, 0.5f), Vector3.Lerp(d, c, 0.5f), 0.5f) + (Out(i, j, 1f, 0f) - P(i, j, true)) * (0.12f * U(seed + i, j, 11337));
                foreach (var (u, v) in new[] { (a, b), (b, c), (c, d), (d, a) }) g.Facet(u, v, m, Of(i, j));
                if (j == courses - 1) continue;
                float o0 = Jut(i, j), o1 = Jut(i + 1, j);
                Vector3 e = P(i, j + 1, false), f = P(i + 1, j + 1, false);
                (e.y, f.y) = (d.y, c.y);
                g.shown = GrownShown.Whole;
                Quad(Out(i, j, o0, 0.11f), Out(i + 1, j, o1, 0.11f), Out(i + 1, j, o1, 0f), Out(i, j, o0, 0f), i % 4 == 1 ? White : Black);
                Quad(Out(i, j, -0.1f, 0.11f), Out(i + 1, j, -0.1f, 0.11f), Out(i + 1, j, o1, 0.11f), Out(i, j, o0, 0.11f), Deep);
                g.shown = GrownShown.Always;
                Quad(Out(i, j, o0, 0f), Out(i + 1, j, o1, 0f), f + (f - c).normalized * 0.12f, e + (e - d).normalized * 0.12f, White);
            }
        if (!float.IsNaN(shoulder))
            for (int j = 0; j < courses; j++)
                foreach (int i in new[] { 0, Around })
                {
                    Vector3 a = P(i, j, false), b = P(i, j, true);
                    float x = i == 0 ? mid - shoulder : mid + shoulder;
                    Quad(a, new Vector3(x, a.y, z0 + 0.2f), new Vector3(x, b.y, z0 + 0.2f), b, Of(i / 2, j));
                }
        for (int k = 0; k < birds; k++)
        {
            int i = 1 + (int)((Around - 2) * U(seed, k, 11321)), j = 1 + (int)((courses - 1.01f) * U(seed, k, 11323));
            var at = Out(i, j - 1, 0.16f, -0.02f);
            var way = at - new Vector3(mid, at.y, (z0 + z1) * 0.5f);
            RookeryBirds.Standing(g, at, Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg + 70f * (U(seed, k, 11325) - 0.5f), 0.85f, seed + k, U(seed, k, 11327) < 0.5f);
        }
        if (!capped) return;
        const int rows = 5;
        Vector3 Top(int i, int k)
        {
            Vector3 a = P(i, courses - 1, true), b = P(Around - i, courses - 1, true);
            float t = k / (float)rows;
            return Vector3.Lerp(a, b, t) + Vector3.up * (0.45f * Mathf.Sin(Mathf.PI * t) * (0.7f + 0.5f * U(seed + i, k, 11329)) - (k is 0 or rows ? 0.02f : 0f));
        }
        for (int i = 0; i < Around / 2; i++)
        {
            for (int k = 0; k < rows; k++)
            {
                string look = U(seed + i, k, 11331) < 0.6f ? Turf : Straw;
                g.Facet(Top(i, k), Top(i, k + 1), Top(i + 1, k + 1), look);
                g.Facet(Top(i, k), Top(i + 1, k + 1), Top(i + 1, k), look);
            }
            foreach (int k in new[] { 0, rows }) RookeryParts.Tuft(g, Top(i, k) + Vector3.up * 0.08f, new Vector3(0f, -0.4f, 0f), 0.16f, Straw);
            if (i % 2 == 1) RookeryParts.Tuft(g, Top(i, 2 + i % 2), new Vector3(0.05f, 0.42f, 0.05f), 0.12f, Straw);
        }
    }

    static void Rock(KitRecipe r, SettlementBuilding h)
    {
        bool tall = h.eaves > 4f;
        var g = new Grown(r) { thrifty = true };
        Stacked(g, Mathf.Abs(h.seed) % 9973, h.wide * 0.5f, h.wide * 0.5f - 0.2f, 1.45f, h.deep - 0.25f, h.eaves + 0.45f, h.eaves + (tall ? 2.4f : 2.1f), tall ? 11 : 7, 0.035f, tall ? 13 : 9, true, h.wide * 0.5f - Aside - 0.35f);
    }

    public override List<HomesLot> Lots(HomesKind kind, int homes, int seed)
    {
        var lots = new List<HomesLot>();
        HomesLot House(string trade, int k, bool tall = false)
        {
            var l = new HomesLot { kit = Crag, form = tall ? "tall crag house" : "crag house", trade = trade, wide = 2f * Aside + (tall ? 6.2f : 5.6f) + 0.3f * U(seed, k, 11341), deep = Behind + (tall ? 6.7f : 6.2f), high = tall ? 5.7f : 3.05f };
            HomesHands.Household(l, seed, k);
            return l;
        }
        HomesLot Round(string trade, int k, HomesPart part = HomesPart.Home)
        {
            float wide = 5f + 0.4f * U(seed, k, 11343);
            var l = new HomesLot { kit = Hut, form = "turf hut", trade = trade, part = part, wide = wide, deep = wide, high = 2.35f };
            if (part == HomesPart.Home) HomesHands.Household(l, seed, k);
            return l;
        }
        string first = makers[Good(seed, makers.Length)];
        var order = trades.Keys.Take(11).Where(t => t != first).OrderBy(t => U(seed, t.Length * 13 + t[1], 11345)).ToList();
        if (kind == HomesKind.Farmstead)
        {
            var main = House(first, 0, true);
            main.grown = 2;
            main.children = Mathf.Max(1, main.children);
            main.old = 0;
            lots.Add(main);
            lots.Add(Round("goose hut", 1, HomesPart.Barn));
            if (homes > 3)
            {
                lots.Add(Round("old egg-taker", 2));
                lots[^1].grown = lots[^1].children = 0;
                lots[^1].old = U(seed, 2, 11347) < 0.5f ? 2 : 1;
            }
            lots.Add(Round(HomesLot.BoatHouse, 4, HomesPart.Work));
            return lots;
        }
        for (int k = 0; k < homes; k++) lots.Add(k == 2 ? Round("old egg-taker", k) : House(k == 0 ? first : order[k % order.Count], k, k % 4 == 0));
        lots.Insert(Mathf.Min(3, lots.Count), Round(kind == HomesKind.Hamlet ? "egg store" : HomesLot.BoatHouse, 20, HomesPart.Work));
        if (kind == HomesKind.Village) lots.Add(Round("goose hut", 21, HomesPart.Barn));
        return lots;
    }

    public override SettlementBuilding Building(HomesHouse h, int seed, string biome) => new(h.at, h.front, h.lot.wide, h.lot.deep, h.floor, h.lot.high, h.lot.kit == Hut ? 1.45f : 1.2f, $"country {biome}", Turf, false, false, seed, new SettlementHousehold(h.lot.form, h.lot.called, h.lot.part == HomesPart.Home, CottageTrade.Fisher, h.lot.standing, h.lot.People), VillageWalling.Rubble, h.lot.kit);

    protected override void Well(KitRecipe r, int seed)
    {
        var g = new Grown(r) { thrifty = true };
        for (int row = 0; row < 3; row++)
            for (int k = 0; k < 10; k++)
            {
                float a = 36f * (k + 0.5f * (row % 2));
                r.Add(SolidShape.Box, row == 2 ? White : U(seed + row, k, 11351) < 0.5f ? Black : Deep, Quaternion.Euler(0f, a, 0f) * V(0f, 0.02f + 0.28f * row, 0.98f), V(0.6f, 0.27f, 0.36f), Quaternion.Euler(0f, a, 0f));
            }
        r.Add(SolidShape.Round, CityLooks.FreshWater, V(0f, 0.4f, 0f), V(1.7f, 0.05f, 1.7f), Quaternion.identity);
        foreach (float s in new[] { -1f, 1f }) RookeryParts.Pole(g, V(s * 1.15f, -0.2f, 0f), V(s * 0.15f, 2.7f, 0f), 0.08f, seed + (int)s);
        RookeryParts.Lashed(g, V(0f, 2.5f, 0f), 0.16f);
        RookeryParts.Line(g, V(0f, 2.5f, 0f), V(0.05f, 1.15f, 0f), 0f, 0.022f, 1);
        RookeryParts.Basket(g, V(0.05f, 0.78f, 0f), 0.36f, seed, null);
        RookeryBirds.Standing(g, V(0.7f, 0.74f, 0.7f), 60f, 0.8f, seed);
    }

    protected override void Lamp(KitRecipe r, int seed, float high)
    {
        var g = new Grown(r) { thrifty = true };
        for (int k = 0; k < 9; k++) r.Add(SolidShape.Box, k % 3 == 1 ? Black : White, V(0.03f * KitNoise.Hash(seed, k, 11353), -0.1f + 0.4f * k, 0f), V(0.86f - 0.05f * k, 0.41f, 0.8f - 0.05f * k), Quaternion.Euler(0f, 12f * KitNoise.Hash(seed, k, 11355), 0f));
        RookeryParts.OilBowl(r, g, V(0f, 3.25f, 0f), high - 3.9f, 1.7f);
        RookeryBirds.Standing(g, V(0.28f, 3.28f, -0.2f), 200f, 0.8f, seed);
    }

    protected override void Boat(KitRecipe r, int seed)
    {
        r.Place(RookeryLandingWorks.Boat(2 * (seed % 40) + 1, U(seed, 1, 11357) < 0.3f), 0.5f, 0.5f, 0f, 0f);
        var g = new Grown(r) { thrifty = true };
        foreach (float s in new[] { -1f, 1f }) RookeryParts.Pole(g, V(s * 1.25f, -0.25f, 0.3f), V(s * 0.72f, 0.62f, 0.25f), 0.05f, seed);
    }

    protected override void Fire(KitRecipe r, int seed)
    {
        var g = new Grown(r) { thrifty = true };
        for (int k = 0; k < 9; k++) RookeryParts.Boulder(g, V(0.74f * Mathf.Cos(0.698f * k), 0.1f, 0.74f * Mathf.Sin(0.698f * k)), V(0.42f, 0.34f, 0.36f), seed + k, k % 3 == 0 ? White : Black);
        BoneHomes.Flame(r, V(0f, 0.08f, 0f), 0.58f, seed);
        foreach (float s in new[] { -1f, 1f }) RookeryParts.Pole(g, V(s * 1f, -0.2f, 0f), V(s * 0.9f, 1.4f, 0f), 0.045f, seed + (int)s);
        RookeryParts.Pole(g, V(-1f, 1.34f, 0f), V(1f, 1.36f, 0f), 0.035f, seed);
        r.Add(SolidShape.Round, CityLooks.Soot, V(0f, 0.92f, 0f), V(0.48f, 0.34f, 0.48f), Quaternion.identity);
        BoneSkin.Smoke(r, V(0f, 1.5f, 0f), 0.8f);
    }

    protected override void Bench(KitRecipe r, int seed) => RookeryLandingWorks.Seat(r, new Grown(r), seed);

    protected override void Stall(KitRecipe r, int seed, string goods) => r.Place(RookeryLandingWorks.StallOf(4 * (seed % 20) + int.Parse(goods)), 0.5f, 0.5f, 0f, 0f);

    protected override void Rack(KitRecipe r, int seed, float length)
    {
        for (int k = 0; k < Mathf.RoundToInt(length / 2.3f); k++)
        {
            var one = new KitRecipe(People, "a rack", BuildingRole.Street, true, 0f, 0f, seed + k);
            var g = new Grown(one) { thrifty = true };
            if ((seed + k) % 2 == 0) RookeryLandingWorks.Birds(one, g, 4 * (seed % 9));
            else RookeryLandingWorks.Feathers(one, g, seed % 83);
            r.Place(one, 0f, 1.1f + 2.3f * k, 90f, 0f);
        }
    }

    protected override void Row(KitRecipe r, int seed, float wide, int crop)
    {
        r.Box(CityLooks.EarthFloor, V(-wide * 0.5f, -0.05f, -0.24f), V(wide * 0.5f, 0.12f, 0.24f));
        for (float a = -wide * 0.5f + 0.35f; a < wide * 0.5f - 0.1f; a += 0.52f) r.Add(crop == 1 ? SolidShape.Pyramid : SolidShape.Dome, crop == 2 ? CityLooks.Leafage : CityLooks.LeafLight, V(a, 0.24f, 0f), V(0.5f, 0.42f + 0.16f * U(seed, (int)(a * 9f), 11359), 0.46f), Quaternion.Euler(0f, 60f * a, 0f));
    }

    protected override void Edge(KitRecipe r, int seed, Vector3 to)
    {
        float turn = Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg, long_ = new Vector2(to.x, to.z).magnitude;
        var by = Quaternion.Euler(0f, turn, 0f);
        for (int row = 0; row < 3; row++)
            for (int k = 0; k < 3; k++)
            {
                float z = long_ * (k + 0.5f) / 3f;
                r.Add(SolidShape.Box, row == 2 && U(seed, k, 11361) < 0.6f ? White : (row + k) % 2 == 0 ? Black : Deep, by * V(0.03f * KitNoise.Hash(seed, row * 3 + k, 11363), -0.02f + 0.24f * row + to.y * z / long_, z), V(0.36f - 0.05f * row, 0.25f, long_ / 3f + 0.03f), by * Quaternion.Euler(0f, 5f * KitNoise.Hash(seed, row * 3 + k, 11365), 0f));
            }
    }

    protected override void Animal(KitRecipe r, int seed) => RookeryBirds.Standing(new Grown(r), Vector3.zero, 0f, 1f, seed % 97);

    protected override void Fuel(KitRecipe r, int seed)
    {
        var g = new Grown(r) { thrifty = true };
        if (seed % 3 == 0) RookeryLandingWorks.Sacks(r, g, seed % 71);
        else RookeryLandingWorks.Cleit(r, g, seed % 71);
    }

    protected override void Line(KitRecipe r, int seed)
    {
        var g = new Grown(r) { thrifty = true };
        foreach (float x in new[] { -1.45f, 1.45f }) RookeryParts.Pole(g, V(x, -0.3f, 0f), V(x, 2.15f, 0f), 0.05f, seed);
        RookeryParts.Line(g, V(-1.45f, 2.08f, 0f), V(1.45f, 2.08f, 0f), 0.08f, 0.018f, 5);
        RookeryParts.Quilt(g, V(-1.25f, 2.02f, 0f), V(0.1f, 2f, 0f), 1.1f, seed);
        RookeryParts.Hung(g, V(0.4f, 2f, 0f), V(1.2f, 2.03f, 0f), 0.85f, seed % 2 == 0 ? CityLooks.Linen : CityLooks.OldOchre, seed);
    }

    protected override void Find(KitRecipe r, int seed)
    {
        var g = new Grown(r) { thrifty = true };
        RookeryParts.Boulder(g, V(0f, 0.18f, 0f), V(0.9f, 0.6f, 0.75f), seed, Black);
        RookeryParts.EggAt(g, V(0.05f, 0.55f, 0f), 0.13f);
        for (int k = 0; k < 7; k++) RookeryParts.Boulder(g, V(0.8f * Mathf.Cos(0.9f * k), 0.04f, 0.8f * Mathf.Sin(0.9f * k)), V(0.2f, 0.14f, 0.2f), k, White);
    }

    protected override void ByTheHouse(HomesLaying l, HomesHouse h, float side, Func<Action<KitRecipe, int>, Action<KitRecipe, int>> own)
    {
        float w = h.lot.wide * 0.5f, d = h.lot.deep * 0.5f, turn = HomesLaying.Heading(h.front);
        bool nets = h.lot.trade is "net mender" or HomesLot.BoatHouse;
        l.Loose(nets ? "nets" : "a yard thing", h.Spot(-side * (w + (nets ? 1.4f : 0.9f)), d * 0.4f), turn + 90f * side, nets ? 1.3f : 0.8f, own((r, s) =>
        {
            var g = new Grown(r) { thrifty = true };
            if (nets) RookeryLandingWorks.NetFrame(r, g, s % 61);
            else if (h.lot.trade is "climber" or "rope walker") RookeryLandingWorks.Coils(r, g, s % 61);
            else RookeryLandingWorks.BasketsOf(r, g, s % 61);
        }), true, false, 12);
    }

    protected override (string name, float half, float high)? Gate => ("the little stacks", 1.7f, 4.4f);

    protected override void GateMade(KitRecipe r, int seed, float half, float high)
    {
        var g = new Grown(r) { thrifty = true };
        foreach (int s in new[] { -1, 1 }) Stack(g, V(s * (half + 0.75f), 0f, 0f), 0.7f, high * (s < 0 ? 1f : 0.8f), seed % 71 + s, 4);
        RookeryParts.Line(g, V(-half - 0.4f, high * 0.8f, 0f), V(half + 0.4f, high * 0.72f, 0f), 0.4f, 0.025f, 8);
        for (int k = 1; k < 10; k++) RookeryParts.Tuft(g, V(Mathf.Lerp(-half - 0.4f, half + 0.4f, k / 10f), high * (0.8f - 0.008f * k) - 1.6f * k / 10f * (1f - k / 10f), 0f), V(0.02f, -0.42f, 0.04f), 0.1f, k % 3 == 0 ? Yolk : RookeryParts.Feather);
    }

    static void Stack(Grown g, Vector3 foot, float round, float high, int seed, int birds)
    {
        int courses = Mathf.Max(4, Mathf.RoundToInt(high / 0.75f));
        const int sides = 9;
        Vector3 P(int i, int j, bool top)
        {
            float a = Round * (i % sides) / sides, out_ = round * (1f - 0.42f * j / courses) * (0.9f + 0.24f * U(seed + i % sides, j, 11371));
            return foot + new Vector3(Mathf.Cos(a) * out_, j + (top ? 1 : 0) == 0 ? -0.6f : high * (j + (top ? 1 : 0)) / courses, Mathf.Sin(a) * out_);
        }
        for (int j = 0; j < courses; j++)
            for (int i = 0; i < sides; i++)
            {
                float u = U(seed + i, j, 11373);
                string look = j > courses - 3 ? White : u < 0.36f ? White : u < 0.66f ? Streak : u < 0.9f ? Bare : Deep;
                Vector3 a = P(i, j, false), b = P(i + 1, j, false), c = P(i + 1, j, true), d = P(i, j, true), n0 = j == courses - 1 ? foot + Vector3.up * (high + 0.25f) : P(i, j + 1, false), n1 = j == courses - 1 ? n0 : P(i + 1, j + 1, false);
                if (j < courses - 1) (n0.y, n1.y) = (d.y, c.y);
                g.Facet(a, c, b, look);
                g.Facet(a, d, c, look);
                g.Facet(d, n1, c, j == courses - 1 ? Turf : White);
                if (j < courses - 1) g.Facet(d, n0, n1, White);
            }
        for (int k = 0; k < birds; k++)
        {
            int j = 1 + (int)((courses - 1.01f) * U(seed, k, 11375)), i = (int)(sides * U(seed, k, 11377));
            var at = Vector3.Lerp(P(i, j - 1, true), P(i, j, false) + Vector3.up * 0f, 0.4f);
            at.y = P(i, j - 1, true).y + 0.02f;
            RookeryBirds.Standing(g, at, 90f - 360f * i / sides, 0.85f, seed + k, k % 2 == 0);
        }
        RookeryBirds.Standing(g, foot + Vector3.up * (high + 0.24f), 40f * seed, 0.95f, seed);
    }

    protected override void Own(HomesLaying l, Func<Action<KitRecipe, int>, Action<KitRecipe, int>> own)
    {
        var laid = l.laid;
        bool farm = laid.home.kind == HomesKind.Farmstead;
        var first = laid.houses[0];
        l.Put("the birds coming home", first.at, 0f, (r, s) =>
        {
            var g = new Grown(r) { thrifty = true };
            for (int k = 0; k < (farm ? 9 : 16); k++)
            {
                float a = 137.5f * k, off = 3f + 2.2f * Mathf.Sqrt(k) * 1.6f;
                RookeryBirds.Flying(g, IslandShape.Compass(a) is var way ? new Vector3(way.x * off, 9.5f + 5f * U(s, k, 11381), way.y * off) : default, a + 100f, 1.15f, s % 97 + k);
            }
        });
        if (farm) l.Loose("a small stack", laid.middle + laid.Lee * 11f, 0f, 1.1f, own((r, s) => Stack(new Grown(r) { thrifty = true }, Vector3.zero, 1f, 3.6f, s % 71, 4)), false, false, 60);
        else l.Loose("a play frame", laid.middle + laid.Lee * 12f, 30f, 2f, own((r, s) => RookeryLandingWorks.PlayFrame(r, new Grown(r) { thrifty = true }, 2.8f, 2.6f, s % 71)), false, false, 60);
    }

    public override HomesOdd Brow { get; } = new() { name = "the stack they built", told = "a stack of the sea, forty paces of ledges, built stone by stone on the brow of a hill that never had one: the birds came in the ninth year", high = 12f, reach = 2.9f, make = (r, seed) => Stack(new Grown(r) { thrifty = true }, Vector3.zero, 2.6f, 11.5f, seed % 71, 14) };

    public override IReadOnlyList<HomesOdd> Odd { get; } = new HomesOdd[]
    {
        new() { name = "the lift that goes nowhere", told = "a rope lift over a drop of two metres, oiled every spring: each child is let down in it on its seventh birthday, before everybody, and comes up grown", place = HomesPlace.Heart, high = 5f, reach = 2.1f, make = (r, seed) =>
        {
            var g = new Grown(r) { thrifty = true };
            foreach (float s in new[] { -1f, 1f }) foreach (float z in new[] { -1f, 1f }) RookeryParts.Pole(g, V(s * 1.45f, -0.3f, z * 1.2f), V(s * 0.3f, 4.7f, z * 0.2f), 0.1f, seed + (int)(s * 3f + z));
            RookeryParts.Pole(g, V(-0.9f, 4.55f, 0f), V(0.9f, 4.6f, 0f), 0.12f, seed);
            RookeryParts.Pole(g, V(0f, 4.6f, -0.9f), V(0f, 4.7f, 0.9f), 0.09f, seed + 7);
            RookeryParts.Lashed(g, V(0f, 4.6f, 0f), 0.24f);
            for (int k = 0; k < 4; k++) RookeryParts.Line(g, V(0f, 4.5f, 0f), V(0.42f * Mathf.Cos(1.571f * k + 0.78f), 2.05f, 0.42f * Mathf.Sin(1.571f * k + 0.78f)), 0f, 0.022f, 1);
            RookeryParts.Basket(g, V(0f, 1.35f, 0f), 1.15f, seed, null);
            RookeryParts.Quilt(g, V(-0.5f, 2.1f, -0.5f), V(0.35f, 2.1f, -0.52f), 0.5f, seed);
            RookeryLandingWorks.Coil(g, V(1.3f, 0f, -0.6f), 0.36f);
        } },
        new() { name = "the wall of ledges", told = "a wall that holds nothing up and keeps nothing out: forty ledges on it, and a waiting list", place = HomesPlace.Height, high = 5.4f, reach = 2.4f, make = (r, seed) =>
        {
            var g = new Grown(r) { thrifty = true };
            Stacked(g, seed % 71, 0f, 2.1f, -0.4f, 0.55f, 4.2f, 5.2f, 7, 0.05f, 14);
            for (int row = 0; row < 6; row++) r.Add(SolidShape.Box, row % 2 == 0 ? White : Black, V(0f, 0.35f + 0.7f * row, -0.3f), V(4.1f - 0.1f * row, 0.72f, 0.4f), Quaternion.identity);
        } },
        new() { name = "the gannet that points home", told = "a gannet cut from driftwood on a pole: it turns with the wind, and once a day, they say, it turns against it", place = HomesPlace.Shore, high = 5.2f, reach = 1.3f, make = (r, seed) =>
        {
            var g = new Grown(r) { thrifty = true };
            for (int k = 0; k < 5; k++) RookeryParts.Boulder(g, V(0.5f * Mathf.Cos(1.26f * k), 0.12f, 0.5f * Mathf.Sin(1.26f * k)), V(0.6f, 0.5f, 0.55f), k, k % 2 == 0 ? White : Black);
            RookeryParts.Pole(g, V(0f, -0.3f, 0f), V(0.06f, 4.6f, 0f), 0.11f, seed);
            RookeryBirds.Flying(g, V(0.06f, 4.85f, 0f), 30f, 2.4f, 3);
        } },
        new() { name = "the egg that is left", told = "a stone bowl with one egg in it: of every hundred taken one is put back here, and by morning it is always gone", place = HomesPlace.Heart, high = 1.4f, reach = 1.4f, make = (r, seed) =>
        {
            var g = new Grown(r) { thrifty = true };
            for (int k = 0; k < 3; k++) r.Add(SolidShape.Box, k == 1 ? White : Black, V(0f, 0.12f + 0.34f * k, 0f), V(1.3f - 0.3f * k, 0.35f, 1.3f - 0.3f * k), Quaternion.Euler(0f, 14f * k, 0f));
            g.Tube(new[] { V(0f, 0.98f, 0f), V(0f, 1.02f, 0f), V(0f, 1.2f, 0f), V(0f, 1.18f, 0f), V(0f, 1.08f, 0f) }, t => t < 0.6f ? 0.3f + 0.35f * t : 0.42f - 0.5f * (t - 0.6f), 12, (_, _) => Deep);
            RookeryParts.EggAt(g, V(0f, 1.2f, 0f), 0.2f);
            for (int k = 0; k < 12; k++) RookeryParts.Boulder(g, V(1.15f * Mathf.Cos(0.5236f * k), 0.04f, 1.15f * Mathf.Sin(0.5236f * k)), V(0.24f, 0.18f, 0.22f), k, White);
        } },
    };
}
