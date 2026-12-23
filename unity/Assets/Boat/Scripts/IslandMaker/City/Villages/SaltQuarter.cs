using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The white salt city's landing quarter laid fresh on its own ground (docs/design/studies/city-from-ground/quarters/salt/plan.md): the quay head in deep water and the causeway to the sea gate, the White Way between blank white houses to the market, Hill Street on to the salt hill that closes it, the mirror pans between the market and the great store with the Sky Walk a hand over the brine and the two dry ways round; Shade Lane between house backs, the courts and their green, the rakers' row beside the pans with the boiling and glass houses downwind, and the outer dike with its two gates round it all. Every way has its level and its width by its rank and every building stands beside the way its door opens on. Every choice is written here or a fixed hash of the place, never a seed.
public enum SaltRank { Main, Street, Lane, Dike, Thread }

public sealed class SaltWay
{
    public readonly string name, why;
    public readonly SaltRank rank;
    public readonly float half;
    public readonly Vector2[] line;
    public readonly float[] level;

    public SaltWay(string name, SaltRank rank, float half, string why, params (float x, float z, float level)[] points)
    {
        this.name = name;
        this.rank = rank;
        this.half = half;
        this.why = why;
        line = points.Select(p => new Vector2(p.x, p.z)).ToArray();
        level = points.Select(p => p.level).ToArray();
    }

    public float Length => Enumerable.Range(1, line.Length - 1).Sum(i => Vector2.Distance(line[i - 1], line[i]));

    public (Vector2 at, Vector2 along, float level) At(float s)
    {
        for (int i = 1; i < line.Length; i++)
        {
            float l = Vector2.Distance(line[i - 1], line[i]);
            if (s <= l || i == line.Length - 1)
            {
                float t = Mathf.Clamp01(s / Mathf.Max(1e-4f, l));
                return (Vector2.Lerp(line[i - 1], line[i], t), (line[i] - line[i - 1]).normalized, Mathf.Lerp(level[i - 1], level[i], t));
            }
            s -= l;
        }
        return (line[^1], Vector2.up, level[^1]);
    }

    public float Beside(Vector2 p)
    {
        float best = float.MaxValue;
        for (int i = 1; i < line.Length; i++)
        {
            var ab = line[i] - line[i - 1];
            float t = Vector2.Dot(p - line[i - 1], ab) / Mathf.Max(1e-5f, ab.sqrMagnitude);
            if (t is >= 0f and <= 1f) best = Mathf.Min(best, Vector2.Distance(p, line[i - 1] + ab * t));
        }
        return best;
    }

    public float Off(Vector2 p)
    {
        float best = float.MaxValue;
        for (int i = 1; i < line.Length; i++)
        {
            var ab = line[i] - line[i - 1];
            float t = Mathf.Clamp01(Vector2.Dot(p - line[i - 1], ab) / Mathf.Max(1e-5f, ab.sqrMagnitude));
            best = Mathf.Min(best, Vector2.Distance(p, line[i - 1] + ab * t));
        }
        return best;
    }
}

public sealed class SaltQuarterPlan
{
    public readonly List<SaltWay> ways = new();
    public readonly List<(SettlementBuilding building, string way, int people)> buildings = new();
    public readonly List<TestTree> trees = new();
    public readonly List<(string name, Vector3 foot, Vector3 head)> climbs = new();
    public readonly List<Vector3> lamps = new();
    public readonly List<(string name, Vector2 at)> waters = new();
    public readonly List<(string name, Vector2 at)> plays = new();
    public readonly List<SaltFolk.One> folk = new();

    public SaltWay Way(string name) => ways.Find(w => w.name == name) ?? throw new KeyNotFoundException($"the salt quarter has no way {name}");

    public SettlementBuilding Named(string name) => buildings.Find(b => b.building.household.name == name).building;

    public int People => buildings.Sum(b => b.people);
}

public static class SaltQuarter
{
    public const string Key = "salt-quarter";
    public const float Land = 1.5f, DikeTop = 2.2f, Quayside = 1.6f, Low = 0.42f, Skim = 0.32f;
    public static readonly Vector2 Dome = new(252.5f, 221f);

    public static readonly (string name, float x0, float z0, float x1, float z1, int pink)[] Pans =
    {
        ("the first pan", 147f, 159f, 173f, 203.4f, 1), ("the back pan", 175.4f, 159f, 205.6f, 203.4f, 2),
        ("the old pan", 147f, 208f, 173f, 251f, 3), ("the shop pan", 175.4f, 208f, 211.4f, 251f, 2),
        ("the west pan", 147f, 257.6f, 178f, 296f, 2), ("the rakers' pan", 181f, 284.4f, 234.4f, 299f, 1),
        ("the south mirror", 266f, 210f, 329f, 224.6f, 2), ("the north mirror", 266f, 227.4f, 329f, 251.6f, 3),
        ("the cone pan", 247f, 263f, 300f, 299f, 0), ("the flock's pan", 336f, 159f, 383f, 200f, 3),
        ("the wide pan", 303f, 283f, 383f, 330f, 1), ("the far pan", 285f, 334f, 383f, 377f, 2),
        ("the smoke pan", 147f, 343f, 205f, 377f, 3),
    };

    public const string Quay = "the Quay Head", Causeway = "the Causeway", GatePass = "the Sea Gate", White = "the White Way", MarketPlace = "the Market", HillStreet = "Hill Street", Weighers = "Weighers' Way", Mirror = "Mirror Walk", SkyWalk = "the Sky Walk", PalmStreet = "Palm Street", Shade = "Shade Lane", Dyers = "Dyers' Street", Mid = "the Long Thread", Salters = "Salters' Dike", Row = "Rakers' Row", Smoke = "Smoke Dike", Yard = "the Salt Yard", Foot = "Hill Foot Way", GreenStep = "Green Step", Loading = "the Loading Yard", Outer = "the Outer Dike", EastRoad = "East Dike Road", BackThread = "the Back Thread";

    public static SaltQuarterPlan Make(ISettlementGround ground)
    {
        var p = new SaltQuarterPlan();
        float l = Land, q = Quayside, o = DikeTop;
        void Way(string name, SaltRank rank, float half, string why, params (float, float, float)[] line) => p.ways.Add(new SaltWay(name, rank, half, why, line));
        Way(Quay, SaltRank.Main, 9.4f, "where deep water is: boats come no nearer", (206f, 72f, q), (274f, 72f, q));
        Way(Causeway, SaltRank.Main, 4.4f, "from the quay to the gate over the shallows", (240f, 81f, q), (240f, 149f, l));
        Way(GatePass, SaltRank.Main, 2.6f, "the one way in from the sea", (240f, 148f, l), (240f, 160f, l));
        Way(White, SaltRank.Main, 4.6f, "the gate to the market", (240f, 159f, l), (240f, 205f, l));
        Way(MarketPlace, SaltRank.Main, 17f, "where every main way meets", (241.6f, 220.6f, l), (246.4f, 220.6f, l));
        Way(HillStreet, SaltRank.Main, 3.9f, "the market to the salt hill, down which the salt comes", (240f, 236f, l), (240f, 304f, l));
        Way(Weighers, SaltRank.Main, 3.3f, "the way of the goods, from the hill to the store", (240f, 257f, l), (333f, 257f, l));
        Way(Mirror, SaltRank.Street, 3f, "the market to the store by the water, for those who are not carrying", (252f, 206.4f, l), (330.6f, 206.4f, l));
        Way(SkyWalk, SaltRank.Thread, 1.25f, "straight over the brine from the market to the store's great door", (263.2f, 226f, l), (265.4f, 226f, l), (268.6f, 226f, Skim), (326.4f, 226f, Skim), (329.6f, 226f, l), (330.8f, 226f, l));
        Way(PalmStreet, SaltRank.Street, 2.7f, "the courts' own street, from the White Way to the green", (244f, 173.8f, l), (300f, 173.8f, l));
        Way(Shade, SaltRank.Lane, 1f, "the cool way from the gate to the market, between house backs", (238f, 157.6f, l), (221.6f, 157.6f, l), (221.6f, 182.2f, l), (220.1f, 184.4f, l), (220.1f, 205f, l));
        Way(Dyers, SaltRank.Street, 2.4f, "the market to the west pans", (207f, 206.2f, l), (231f, 206.2f, l));
        Way(Mid, SaltRank.Thread, 1.1f, "the rakers' way out among the pans", (207.4f, 205.7f, l), (205.6f, 205.7f, l), (202.6f, 205.7f, Low), (149.7f, 205.7f, Low), (146.5f, 205.7f, l), (145f, 205.7f, l));
        Way(Salters, SaltRank.Dike, 1.9f, "Hill Street to the west dike, between the pans", (236.6f, 254.2f, l), (145f, 254.2f, l));
        Way(Row, SaltRank.Street, 2.3f, "the rakers' own street, from Hill Street to their green", (236.8f, 272f, l), (190f, 272f, l));
        Way(Smoke, SaltRank.Dike, 2.4f, "the salt yard to the boiling house and the glass house, downwind", (209f, 304.6f, l), (150f, 304.6f, l));
        Way(Yard, SaltRank.Main, 5.4f, "at the hill's foot: where the salt is shot down, basketed and counted", (210f, 306.6f, l), (270f, 306.6f, l));
        Way(Foot, SaltRank.Lane, 1.9f, "round the hill to the land gate and the dunes", (270f, 306.6f, l), (276.4f, 311f, l), (279f, 330f, l), (279f, 389f, l));
        Way(GreenStep, SaltRank.Lane, 1.6f, "Palm Street through the green to the mirror", (299f, 173.8f, l), (315.6f, 173.8f, l), (315.6f, 205f, l));
        Way(Loading, SaltRank.Main, 5.6f, "where the store takes the salt in", (333f, 255f, l), (377f, 255f, l));
        Way(EastRoad, SaltRank.Street, 1.9f, "behind the store, from the loading yard to the dike", (382f, 255f, l), (382f, 202f, l), (333.6f, 202f, l));
        Way(BackThread, SaltRank.Thread, 0.95f, "out to the back pans' gates", (174.2f, 205.7f, Low), (174.2f, 162.1f, Low), (174.2f, 159f, l), (174.2f, 157f, l));
        Way(Outer, SaltRank.Dike, 1.7f, "round the whole quarter: the watch walks it", (229f, 153f, o), (141f, 153f, o), (141f, 383f, o), (270f, 383f, o));
        Way(Outer + ", east", SaltRank.Dike, 1.7f, "round the whole quarter: the watch walks it", (251f, 153f, o), (389f, 153f, o), (389f, 383f, o), (288f, 383f, o));

        void Put(string kit, string way, Vector2 streetMid, Vector2 front, float wide, float deep, string use, string name, Standing standing, int people, float eaves, float rise, bool mirrored = false, bool brine = false, float floor = float.NaN)
        {
            front = front.normalized;
            var at = streetMid - front * (deep * 0.5f);
            int seed = 9001 + Mathf.RoundToInt(at.x * 11f) * 17 + Mathf.RoundToInt(at.y * 7f);
            var house = new SettlementHousehold(use, name, people != 0, use.StartsWith("raker") ? CottageTrade.Fisher : CottageTrade.Farmer, standing);
            var b = new SettlementBuilding(at, front, wide, deep, float.IsNaN(floor) ? Land + SaltQuarterKit.Under : floor, eaves, rise, SaltParts.Block, SaltParts.Sand, brine, false, Mathf.Abs(seed), house, VillageWalling.Limewash, kit, mirrored);
            p.buildings.Add((b, way, people < 0 ? SaltRooms.People(b) : people));
        }
        void Court(string way, float x, float z, Vector2 front, float wide, float deep, string use, string name, Standing standing, bool tall, float tower, bool mirrored = false, bool brine = false) => Put(SaltQuarterKit.House, way, new(x, z), front, wide, deep, use, name, standing, -1, tall ? 6f : 3.3f, tower * 1.18f, mirrored, brine);
        Vector2 e = Vector2.right, w = Vector2.left, n = Vector2.up, s = Vector2.down;
        Court(White, 235f, 165.2f, e, 11f, 12.4f, "gate keeper", "the gate keeper's", Standing.Middle, false, 8.6f, true);
        Court(White, 235f, 176.4f, e, 11f, 12.4f, "lamp maker", "the lamp maker's", Standing.High, true, 11.2f);
        Court(White, 235f, 189.2f, e, 9.4f, 13.9f, "water steward", "the water steward's", Standing.High, false, 10.4f, true);
        Court(White, 235f, 198.8f, e, 9.4f, 13.9f, "baker", "the old baker's", Standing.Middle, true, 9.8f);
        Court(Shade, 220.6f, 165f, e, 10.6f, 12.4f, "rope twister", "the rope twister's", Standing.Middle, false, 7.9f, false, true);
        Court(Shade, 220.6f, 176f, e, 11f, 12.4f, "midwife", "the midwife's", Standing.Middle, false, 9.2f, true, true);
        Court(Shade, 219.1f, 189.2f, e, 9.4f, 12.4f, "flock reader", "the flock reader's", Standing.Middle, true, 10.6f, false, true);
        Court(Shade, 219.1f, 198.8f, e, 9.4f, 12.4f, "mat weaver", "the mat weaver's", Standing.Middle, false, 8.2f, true, true);
        Court(White, 245f, 165.2f, w, 11.4f, 12.4f, "chief weigher", "the chief weigher's", Standing.High, true, 12.4f);
        Court(White, 245f, 182.3f, w, 11.2f, 12.4f, "teacher", "the teacher's", Standing.Middle, false, 9f, true);
        Court(PalmStreet, 264f, 171f, n, 11.2f, 12.4f, "tile maker", "the tile maker's", Standing.Middle, false, 8.4f);
        Court(PalmStreet, 275.6f, 171f, n, 11.4f, 12.4f, "date grower", "the date grower's", Standing.Middle, true, 10.2f, true);
        Court(PalmStreet, 287.4f, 171f, n, 11.6f, 12.4f, "salt carver", "the salt carver's", Standing.Middle, false, 9.4f);
        Court(PalmStreet, 267.6f, 176.6f, s, 11f, 12.5f, "crystal grower", "the crystal grower's", Standing.Middle, false, 8.8f, true);
        Court(PalmStreet, 279f, 176.6f, s, 11.2f, 12.5f, "rope twister", "the widow twister's", Standing.Low, false, 7.6f);
        Court(PalmStreet, 290.8f, 176.6f, s, 11.8f, 12.5f, "midwife", "the young midwife's", Standing.Middle, true, 11f, true);
        Court(Mirror, 270.2f, 203f, n, 12f, 13.6f, "pan keeper", "the pan keeper's", Standing.High, true, 13.2f);
        Court(Mirror, 282.6f, 203f, n, 12.2f, 13.6f, "barge captain", "the barge captain's", Standing.High, true, 11.8f, true);
        Court(Mirror, 294.8f, 203f, n, 11.6f, 13.6f, "crystal grower", "the crystal master's", Standing.High, false, 10.8f);
        Court(Mirror, 306.8f, 203f, n, 11.8f, 13.6f, "chief weigher", "the old weigher's", Standing.High, true, 12.6f, true);
        void Market_(float x, float z, Vector2 front, float wide, float deep, string use, string name, bool tall, float tower, bool mirrored = false) => Put(SaltQuarterKit.Shop, MarketPlace, new(x, z), front, wide, deep, use, name, Standing.Middle, use == SaltQuarterKit.Inn ? 4 : -1, tall ? 6f : 3.3f, tower * 1.15f, mirrored);
        Market_(253.4f, 203f, n, 16.4f, 14.4f, SaltQuarterKit.Inn, "the inn", true, 12f);
        Market_(225f, 214f, e, 9.6f, 12.8f, SaltQuarterKit.Dyer, "the dyer's", false, 8.8f);
        Market_(225f, 223.8f, e, 9.6f, 12.8f, SaltQuarterKit.Salter, "the salter's", true, 11.6f, true);
        Market_(225f, 233.6f, e, 9.6f, 12.8f, SaltQuarterKit.DateSeller, "the date seller's", false, 9.4f);
        Market_(251.6f, 238.2f, s, 10f, 12.8f, "glass seller", "the glass seller's", true, 10.8f);
        Market_(229.6f, 238.6f, s, 10f, 12.8f, "baker", "the market baker's", false, 9.2f, true);
        string[] north = { "the first rakers'", "the drummers'", "the shrimpers'", "the tall rakers'", "the shell rakers'", "the last rakers'" }, south = { "the net rakers'", "the twins'", "the old rakers'", "the singers'", "the stilt rakers'" };
        for (int k = 0; k < 6; k++) Put(SaltQuarterKit.Vault, Row, new(231.6f - 4.86f * k, 274.4f), s, 4.7f, 8.9f, $"raker {k}", north[k], Standing.Low, -1, 1f, 3.4f, k % 2 == 1, true);
        for (int k = 0; k < 5; k++) Put(SaltQuarterKit.Vault, Row, new(230.4f - 4.9f * k - (k > 2 ? 1.6f : 0f), 269.6f), n, 4.7f, 8.9f, $"raker {k + 6}", south[k], Standing.Low, -1, 1f, 3.4f, k % 2 == 0);
        Put(SaltQuarterKit.Works, Quay, new(230.6f, 69f), e, 10f, 27.6f, SaltQuarterKit.Salting, "the salting house", Standing.Middle, 0, 2.5f, 4f, floor: q + 0.18f);
        Put(SaltQuarterKit.Works, Smoke, new(170f, 308.2f), s, 9.4f, 13f, SaltQuarterKit.Boiling, "the boiling house", Standing.Low, 0, 1.9f, 4f, brine: true);
        Put(SaltQuarterKit.Works, Smoke, new(188.4f, 309f), s, 10.6f, 10.6f, SaltQuarterKit.GlassHouse, "the glass house", Standing.Middle, 0, 2.6f, 5f);
        Put(SaltQuarterKit.Works, Loading, new(347f, 261.4f), s, 11.4f, 16.4f, SaltQuarterKit.Barn, "the salt barn", Standing.Middle, 0, 7f, 1f);
        Put(SaltQuarterKit.Gate, GatePass, new(240f, 149.8f), s, 17f, 8f, SaltQuarterKit.SeaGate, "the sea gate", Standing.High, 1, 10.6f, 19.6f, floor: l + 0.16f);
        Put(SaltQuarterKit.Gate, Foot, new(279f, 380.4f), s, 9f, 5.4f, SaltQuarterKit.LandGate, "the land gate", Standing.Middle, 0, 6f, 10.6f);
        Put(SaltQuarterKit.Cistern, MarketPlace, new(Dome.x, Dome.y - 5.6f), s, 11.2f, 11.2f, "cistern", "the sweet cistern", Standing.High, 0, 3.1f, 6f);
        Put(SaltQuarterKit.Store, SkyWalk, new(331f, 226f), w, SaltStore.Wide, SaltStore.Deep, "store", "the great salt store", Standing.High, 0, SaltStore.One, 30f);

        foreach (var (b, _, _) in p.buildings)
        {
            if (SaltQuarterKit.CourtTree(b) is { } t)
            {
                var foot = CottageDress.World(b, new Vector3(b.mirrored ? b.wide - t.at.x : t.at.x, 0.17f, t.at.z));
                bool palm = SaltParts.U(b.seed, 5, 8213) < 0.4f;
                p.trees.Add(palm ? new TestTree(foot, 5.4f + 2f * SaltParts.U(b.seed, 6, 8213), 1.75f, 0.2f, 0.35f, 360f * SaltParts.U(b.seed, 7, 8213), 0.5f, TestTreeKind.Broadleaf, TestSpecies.Palm, 3f) : new TestTree(foot, t.high, t.crown, 0.13f, 0f, SaltParts.U(b.seed, 8, 8213) * 6f, 0.25f + 0.5f * SaltParts.U(b.seed, 9, 8213), TestTreeKind.Broadleaf, TestSpecies.Alder, 1.6f));
            }
            if (b.kit != SaltQuarterKit.Vault) continue;
            Vector3 World(Vector3 v) => CottageDress.World(b, new Vector3(b.mirrored ? b.wide - v.x : v.x, v.y, v.z));
            p.climbs.Add((b.household.name, World(SaltRooms.LadderFoot(b)), World(SaltRooms.LadderHead(b))));
        }
        void PalmAt(float x, float z, float high, int k) => p.trees.Add(new TestTree(new Vector3(x, ground.Height(x, z) - 0.05f, z), high, 2.6f, 0.26f, 0.5f + 0.9f * SaltParts.U(k, 1, 8651), 360f * SaltParts.U(k, 2, 8651), SaltParts.U(k, 3, 8651), TestTreeKind.Broadleaf, TestSpecies.Palm, 5f));
        foreach (var (x, z, high) in new[] { (301.6f, 161f, 10f), (307f, 166.6f, 12.4f), (313.4f, 160.6f, 9f), (327.6f, 163.4f, 11.6f), (329f, 174f, 9.6f), (324f, 184f, 13f), (302.4f, 183.6f, 11f), (308.4f, 180f, 8.6f), (263.6f, 237f, 8.6f), (227.6f, 209f, 9.4f), (247f, 209.4f, 8f), (185.6f, 279f, 8f), (199.6f, 262f, 9.4f), (333.6f, 251.4f, 0f), (296f, 301.6f, 8.4f), (299.6f, 269.8f, 0f), (246.6f, 252.6f, 7.6f), (160f, 299.6f, 7.4f), (380f, 270f, 9.4f), (367f, 274f, 11f), (323f, 272f, 10f), (312f, 268f, 8f), (318f, 278f, 11.4f), (232f, 400f, 9f), (300f, 404f, 11f), (306f, 398f, 8f), (262f, 410f, 10f) })
            if (high > 0f) PalmAt(x, z, high, (int)(x * 3f + z));
        p.waters.Add(("the sweet cistern", Dome));
        p.waters.Add(("the lane well", new Vector2(220.2f, 183.3f)));
        p.waters.Add(("the green's trough", new Vector2(303.8f, 176.4f)));
        p.waters.Add(("the rakers' well", new Vector2(204.6f, 266.6f)));
        p.plays.Add(("the palm green", new Vector2(317f, 171f)));
        p.plays.Add(("the rakers' green", new Vector2(192f, 268f)));
        return p;
    }

    public static SettlementPlan Settlement(SaltQuarterPlan plan)
    {
        var v = new SettlementPlan(Key);
        foreach (var b in plan.buildings) v.buildings.Add(b.building);
        foreach (var w in plan.ways)
        {
            v.ways.Add((w.line, w.half));
            v.decks.Add((w.line, w.half, w.level));
        }
        v.pieces.AddRange(SaltQuarterWorks.Of(plan));
        plan.folk.AddRange(SaltFolk.Of(plan));
        return v;
    }

    public static List<string> Clashes(SaltQuarterPlan plan)
    {
        var found = new List<string>();
        static (float x0, float z0, float x1, float z1) Box(SettlementBuilding b)
        {
            bool along = Mathf.Abs(b.front.y) > 0.5f;
            float hx = (along ? b.wide : b.deep) * 0.5f, hz = (along ? b.deep : b.wide) * 0.5f;
            return (b.at.x - hx, b.at.y - hz, b.at.x + hx, b.at.y + hz);
        }
        for (int i = 0; i < plan.buildings.Count; i++)
        {
            var b = plan.buildings[i].building;
            var a = Box(b);
            for (int j = i + 1; j < plan.buildings.Count; j++)
            {
                var o = Box(plan.buildings[j].building);
                if (a.x0 < o.x1 - 0.02f && o.x0 < a.x1 - 0.02f && a.z0 < o.z1 - 0.02f && o.z0 < a.z1 - 0.02f) found.Add($"{b.household.name} stands in {plan.buildings[j].building.household.name}");
            }
            foreach (var pan in Pans)
                if (a.x0 < pan.x1 && pan.x0 < a.x1 && a.z0 < pan.z1 && pan.z0 < a.z1) found.Add($"{b.household.name} stands in {pan.name}");
            if (b.kit is SaltQuarterKit.Gate or SaltQuarterKit.Cistern) continue;
            if (b.household.use == SaltQuarterKit.Salting) continue;
            foreach (var w in plan.ways)
            {
                float into = 0f;
                for (float u = 0f; u <= 1f; u += 0.05f)
                    for (float t = 0f; t <= 1f; t += 0.05f) into = Mathf.Max(into, w.half - w.Beside(new Vector2(Mathf.Lerp(a.x0, a.x1, u), Mathf.Lerp(a.z0, a.z1, t))));
                if (into > 0.3f && !(w.name == MarketPlace && b.kit == SaltQuarterKit.Shop)) found.Add($"{b.household.name} stands {into:0.0} m into {w.name}");
            }
        }
        return found;
    }
}
