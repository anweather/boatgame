using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The crown of the city above the clouds as a plan by hand (docs/design/studies/city-from-ground/quarters/peak-crown/plan.md): its pinnacles and what each is for, the houses on them, the ways cut in the rock, the rope bridges, the two stairs that go round a stack, the ferry chair, the nets on the ridges, the basin on the summit. Metres east, up from 2,504 m over the sea, and north.
public enum CrownBridgeKind { Rope, Long }

public sealed class CrownHouse
{
    public string name, use, kit, stack;
    public Vector2 at, front;
    public float wide, deep, floor, eaves, rise;
    public int seed, people;
    public bool hangs;

    public Vector2 Across => new(-front.y, front.x);
    public Vector2 Door => at + front * (deep * 0.5f);
}

public readonly struct CrownWay
{
    public readonly string name;
    public readonly Vector3[] line;
    public readonly float half;
    public readonly bool door;

    public CrownWay(string name, float half, Vector3[] line, bool door = false)
    {
        this.name = name;
        this.half = half;
        this.line = line;
        this.door = door;
    }
}

public readonly struct CrownBridge
{
    public readonly string name;
    public readonly Vector3 from, to;
    public readonly float sag, half;

    public CrownBridge(string name, Vector3 from, Vector3 to, float sag, float half)
    {
        this.name = name;
        this.from = from;
        this.to = to;
        this.sag = sag;
        this.half = half;
    }

    public float Long => Vector2.Distance(new Vector2(from.x, from.z), new Vector2(to.x, to.z));

    public Vector3 At(float u) => Vector3.Lerp(from, to, u) - Vector3.up * (4f * sag * u * (1f - u));
}

public readonly struct CrownStair
{
    public readonly string name;
    public readonly Vector2 middle;
    public readonly float round, wide, from, to, low, high;

    public CrownStair(string name, Vector2 middle, float round, float wide, float from, float to, float low, float high)
    {
        this.name = name;
        this.middle = middle;
        this.round = round;
        this.wide = wide;
        this.from = from;
        this.to = to;
        this.low = low;
        this.high = high;
    }

    public int Treads => Mathf.CeilToInt((high - low) / 0.21f);

    public Vector3 At(float u, float out_ = 0f)
    {
        float a = Mathf.Lerp(from, to, u) * Mathf.Deg2Rad, r = round + out_;
        return new Vector3(middle.x + Mathf.Sin(a) * r, Mathf.Lerp(low, high, u), middle.y + Mathf.Cos(a) * r);
    }
}

public readonly struct CrownNet
{
    public readonly Vector3 from, to;
    public readonly float high;

    public CrownNet(Vector3 from, Vector3 to, float high)
    {
        this.from = from;
        this.to = to;
        this.high = high;
    }
}

public sealed class CrownPlan
{
    public readonly List<CrownStack> stacks = new();
    public readonly List<CrownHouse> houses = new();
    public readonly List<CrownWay> ways = new();
    public readonly List<CrownBridge> bridges = new();
    public readonly List<CrownStair> stairs = new();
    public readonly List<CrownNet> nets = new();
    public readonly List<(Vector2 at, float round, float level)> floors = new();
    public readonly Dictionary<string, List<CrownCut>> cuts = new();
    public Vector3 chairFrom, chairTo, kiteFrom, kiteTo, basin;
    public float basinRound;
    public Vector2 deckAt, deckWay;
    public float deckLevel, deckWide, deckOut;

    public CrownStack Of(string name) => stacks.First(s => s.name == name);
}

public static class PeakCrown
{
    public const string Key = "peak-crown", Sill = "the Sill", Needle = "the Needle", Weavers = "the Looms", Saddle = "the Saddle", Goats = "the Bells", Nets = "the Combs", Shoulder = "the Step", Crown = "the Bowl", Kites = "the Kites", Tooth = "the Far Tooth";
    public const float SeaLevel = -2504f;

    static readonly Lazy<CrownPlan> plan = new(Made);

    public static CrownPlan Plan => plan.Value;

    static Vector3 V(float x, float z, float y) => new(x, y, z);

    static Vector3 Rim(CrownStack s, float degrees, float level, float past = -0.4f)
    {
        var p = s.On(degrees, past);
        return new Vector3(p.x, level, p.y);
    }

    static float Bearing(Vector2 from, Vector2 to) => Mathf.Atan2(to.x - from.x, to.y - from.y) * Mathf.Rad2Deg;

    static CrownPlan Made()
    {
        var p = new CrownPlan();
        CrownStack S(string name, float x, float z, float round, int seed, float stretch = 1f, float turn = 0f)
        {
            var s = new CrownStack(name, x, z, round, seed, stretch, turn);
            p.stacks.Add(s);
            p.cuts[name] = new List<CrownCut>();
            return s;
        }
        var sill = S(Sill, 250f, 190f, 17f, 31).Terrace(0f, -1f, 9f, 4f).Terrace(8f, 6f, 4f, 4.6f).Terrace(-8f, 7f, 5f, 7.2f).Crag(-2f, 12.5f, 5.5f, 7.5f).Crag(12f, 12f, 3f, 3f);
        var needle = S(Needle, 306f, 172f, 9.6f, 57).Terrace(0f, 0f, 7f, 44f).Crag(-5.5f, -4.5f, 3.4f, 3.2f);
        var weavers = S(Weavers, 318f, 232f, 22f, 73).Terrace(-3f, -14f, 6f, 46f).Terrace(7f, -3f, 8.5f, 52f).Terrace(-4f, 10f, 6f, 57f).Terrace(-14f, 1f, 5f, 54f).Crag(12f, 11f, 6f, 8f).Crag(-13f, -11f, 5f, 7f).Crag(-4.5f, -2f, 3.5f, 3.4f);
        var saddle = S(Saddle, 318f, 278f, 15.5f, 91, 1.95f).Terrace(0f, 0f, 14f, 57f);
        saddle.waist = -0.1f;
        var goats = S(Goats, 322f, 326f, 21f, 113).Terrace(-2f, -13f, 6f, 60f).Terrace(6f, 0f, 8f, 66f).Terrace(-6f, 8f, 7f, 70f).Terrace(-13f, -3f, 5f, 64f).Crag(11f, 13f, 6f, 10f).Crag(-16f, 9f, 4f, 5f).Crag(15f, -11f, 4.5f, 5f);
        var nets = S(Nets, 246f, 282f, 17f, 139, 1.12f, 90f).Terrace(3f, -6f, 7f, 56f).Terrace(-2f, 7f, 7f, 60f).Crag(-10f, -5f, 4.5f, 6f).Crag(-9f, 14f, 4f, 4f);
        var step = S(Shoulder, 286.5f, 354.5f, 9.5f, 151).Terrace(0f, 0f, 9f, 74f);
        step.waist = -0.2f;
        var crown = S(Crown, 258f, 376f, 31f, 167).Terrace(0f, 0f, 31f, 96f).Crag(17f, -17f, 5.5f, 5.5f).Crag(21f, 15f, 4f, 3f);
        crown.waist = 0.06f;
        var kites = S(Kites, 386f, 250f, 17f, 191).Terrace(-5f, 1f, 8f, 50f).Terrace(6f, -5f, 7f, 53f).Crag(4f, 11f, 5f, 8f).Crag(-9f, -11f, 3.4f, 4f);
        var tooth = S(Tooth, 418f, 338f, 11f, 211).Terrace(0f, 0f, 8f, 64f).Crag(5f, 5f, 4f, 5.5f);
        needle.waist = 0.02f;

        p.basin = V(248.2f, 376f, 96f);
        p.basinRound = 20f;

        void House(string name, string use, string kit, CrownStack s, Vector2 at, Vector2 front, float wide, float deep, float floor, float eaves, float rise, int people, bool hangs)
        {
            p.houses.Add(new CrownHouse { name = name, use = use, kit = kit, stack = s.name, at = at, front = front.normalized, wide = wide, deep = deep, floor = floor, eaves = eaves, rise = rise, seed = 400 + p.houses.Count * 37, people = people, hangs = hangs });
        }
        void Nest(string name, string use, CrownStack s, float degrees, float level, float round = 3.1f, float past = 1.15f, int people = 2) => House(name, use, PeakKit.Nest, s, s.On(degrees, past), -s.Way(degrees), round * 2f, round * 2f, level, 2.5f, 2.5f + 0.35f * (round - 3f), people, true);
        void Tower(string name, string use, CrownStack s, float dx, float dz, Vector2 to, float level, float round = 3f, float eaves = 5.2f, int people = 2) => House(name, use, PeakKit.Tower, s, s.at + new Vector2(dx, dz), to - s.at - new Vector2(dx, dz), round * 2f, round * 2f, level, eaves, 2.9f, people, false);
        void Loft(string name, string use, CrownStack s, float degrees, float level, float wide, float deep, float past, float eaves = 3.1f, int people = 0) => House(name, use, PeakKit.Loft, s, s.On(degrees, past + deep * 0.5f), -s.Way(degrees), wide, deep, level, eaves, 1.9f, people, true);
        void Byre(string name, string use, CrownStack s, float dx, float dz, Vector2 to, float level, float wide, float deep) => House(name, use, PeakKit.Byre, s, s.at + new Vector2(dx, dz), to - s.at - new Vector2(dx, dz), wide, deep, level, 2.6f, 1.1f, 0, false);

        Loft("the rope walk", "rope", sill, 212f, 4f, 9f, 5f, -1.2f);
        Nest("the bridge mender's", "rope", sill, 160f, 4f);
        Nest("the porter's", "porter", sill, 62f, 4.4f, 2.9f);
        Tower("the toll woman's", "keeper", sill, -8f, 6.5f, sill.at, 7.2f, 2.9f);
        Tower("the lamp keeper's", "lamps", needle, 3f, -2.4f, needle.at + new Vector2(-0.6f, 2.6f), 44f, 2.7f, 5f, 1);
        Loft("the long loom", "weaver", weavers, 128f, 52f, 9.5f, 5.6f, -0.9f);
        Loft("the dyer's loft", "dyer", weavers, 98f, 52f, 7f, 5f, -0.9f);
        Nest("the spinner's", "weaver", weavers, 158f, 51.6f);
        Nest("the wool comber's", "weaver", weavers, 214f, 46f, 3f);
        Nest("the thread winder's", "weaver", weavers, 252f, 54f, 3.2f);
        Nest("the cloth mother's", "weaver", weavers, 281f, 54f, 3.3f, 1.15f, 3);
        Tower("the pattern keeper's", "weaver", weavers, 1.6f, 1.6f, weavers.at + new Vector2(7f, -3f), 53.2f, 2.9f);
        Tower("the hemmer's", "weaver", weavers, -9.4f, 8.2f, weavers.at + new Vector2(-4f, 10f), 57f, 2.8f, 5f);
        Nest("the saddle house", "inn", saddle, 118f, 57f, 3.9f, 0.9f, 3);
        Nest("the teller's", "teller", saddle, 62f, 57f, 3f);
        Byre("the milking byre", "goats", goats, -5.2f, -15f, goats.at + new Vector2(1f, -15.2f), 60f, 6.4f, 4.6f);
        Byre("the kids' byre", "goats", goats, 12.4f, 6.4f, goats.at + new Vector2(8f, 0f), 66f, 5.4f, 4.4f);
        Tower("the cheese maker's", "cheese", goats, 3.4f, 7.6f, goats.at + new Vector2(6f, 0f), 66.6f, 3.1f);
        Nest("the goat woman's", "goats", goats, 124f, 66f, 3.2f);
        Nest("the bell maker's", "bells", goats, 345f, 70f, 3.1f);
        Nest("the herd boys'", "goats", goats, 262f, 64f, 2.9f);
        Loft("the net loft", "nets", nets, 96f, 56f, 8f, 5.2f, -0.9f);
        Nest("the net mother's", "nets", nets, 158f, 56f, 3.2f);
        Tower("the water keeper's", "water", nets, -5.5f, 3.2f, nets.at + new Vector2(0f, 7f), 60f, 3f);
        Nest("the drop counter's", "water", nets, 20f, 60f, 3f);
        Nest("the float maker's", "nets", nets, 335f, 60f, 3f);
        House("the watchers' house", "watch", PeakKit.Watch, crown, new Vector2(262f, 399.6f), new Vector2(0.25f, -1f), 11f, 11f, 96f, 3.2f, 3.6f, 0, false);
        Nest("the bowl keeper's", "water", crown, 118f, 96f, 3.2f);
        Tower("the oldest watcher's", "watch", crown, 20f, 2f, crown.at + new Vector2(12f, 1f), 96f, 3f);
        Nest("the flag sewer's", "weaver", crown, 158f, 96f, 3f);
        Loft("the kite loft", "kites", kites, 24f, 50.6f, 8.5f, 5.4f, -0.9f, 3.4f);
        Nest("the kite maker's", "kites", kites, 300f, 50f, 3.2f);
        Nest("the string winder's", "kites", kites, 200f, 51.2f, 3f);
        Tower("the wind reader's", "kites", kites, 2.6f, 2.2f, kites.at + new Vector2(-4f, 0f), 51.4f, 2.9f);
        Nest("the paste boiler's", "kites", kites, 62f, 53f, 3f);
        Tower("the larder", "larder", tooth, 1.8f, -2.2f, tooth.at + new Vector2(-4f, 2f), 64f, 3.1f, 5.4f, 0);
        Nest("the larder keeper's", "cheese", tooth, 20f, 64f, 3f, 1.15f, 1);

        void Way(string name, float half, params Vector3[] line) => p.ways.Add(new CrownWay(name, half, line));
        void Bridge(string name, Vector3 a, Vector3 b, float sag, float half = 0.62f) => p.bridges.Add(new CrownBridge(name, a, b, sag, half));

        Vector3 sillOut = Rim(sill, Bearing(sill.at, needle.at), 4f), needleIn = V(0f, 0f, 0f);
        var round = new CrownStair("the two-foot stair", needle.at, 9f, 0.72f, 288f, 690f, 6.2f, 44f);
        p.stairs.Add(round);
        var foot = round.At(0f, 0.05f);
        needleIn = V(foot.x + 2.4f * Mathf.Sin(288f * Mathf.Deg2Rad), foot.z + 2.4f * Mathf.Cos(288f * Mathf.Deg2Rad), 6.2f);
        Bridge("the first bridge", sillOut, needleIn, 1.9f);
        var up = new CrownStair("the bowl's stair", crown.at, 31.9f, 1.25f, 108f, 34f, 74f, 96f);
        p.stairs.Add(up);

        Vector3 needleNorth = Rim(needle, Bearing(needle.at, weavers.at), 44f), loomsSouth = Rim(weavers, Bearing(weavers.at, needle.at), 46f), needleEast = Rim(needle, Bearing(needle.at, kites.at), 44f), kitesSouth = Rim(kites, Bearing(kites.at, needle.at), 50f);
        Bridge("the looms' bridge", needleNorth, loomsSouth, 1.3f);
        Bridge("the long bridge", needleEast, kitesSouth, 4.6f);
        Vector3 loomsEast = Rim(weavers, 72f, 52f), kitesWest = Rim(kites, 262f, 50f), loomsWest = Rim(weavers, 306f, 54f), combsEast = Rim(nets, 124f, 56f), combsNorth = Rim(nets, 62f, 60f), bellsWest = Rim(goats, 238f, 64f), bellsNorth = Rim(goats, 306f, 70f), stepSouth = Rim(step, Bearing(step.at, goats.at), 74f);
        Bridge("the kites' bridge", loomsEast, kitesWest, 1.5f);
        Bridge("the combs' bridge", loomsWest, combsEast, 2.2f);
        Bridge("the high combs' bridge", combsNorth, bellsWest, 2.4f);
        Bridge("the last bridge", bellsNorth, stepSouth, 0.5f);

        Way("the sill", 1.5f, V(250f, 176f, 4f), V(250f, 190f, 4f), sillOut);
        Way("up to the toll", 0.8f, V(250f, 187f, 4f), V(247.2f, 190f, 5.4f), V(245f, 193.6f, 7.2f));
        Way("the needle's head", 0.8f, round.At(1f, -0.7f), V(306.6f, 176.4f, 44f), needleNorth);
        Way("to the long bridge", 0.7f, V(306.6f, 176.4f, 44f), V(311f, 175.5f, 44f), needleEast);
        Way("the looms' street", 1.3f, loomsSouth, V(315f, 217f, 46f), V(319f, 221f, 48.4f), V(324f, 224.5f, 51.4f), V(326f, 228f, 52f), V(322f, 238f, 54.6f), V(315f, 243f, 57f), V(317f, 252f, 57f), V(318f, 264f, 57f), V(318f, 290f, 57f), V(319f, 303f, 58.4f), V(321f, 311f, 60f), V(328f, 317f, 63.4f), V(329f, 325f, 66f), V(323f, 330.5f, 67.8f), V(316f, 334f, 70f), bellsNorth);
        Way("the thread lane", 0.8f, V(315f, 243f, 57f), V(314.6f, 239.4f, 56.5f), V(311.4f, 235.4f, 55.2f), V(306.4f, 234.4f, 54f), V(304f, 236f, 54f), loomsWest);
        Way("the spinners' lane", 0.7f, V(304f, 236f, 54f), V(301.6f, 230f, 54f));
        Way("the kites' lane", 0.9f, V(326f, 228f, 52f), V(333f, 234f, 52f), loomsEast);
        Way("the byres' lane", 0.8f, V(321f, 311f, 60f), V(320.9f, 316.8f, 61.6f), V(314f, 319f, 63f), V(309f, 321.6f, 64f), bellsWest);
        Way("the chair's way", 0.9f, V(329f, 325f, 66f), V(337f, 328f, 66f), Rim(goats, 82f, 66f));
        Way("the combs", 0.9f, combsEast, V(252f, 276f, 56f), V(246f, 280f, 57.6f), V(244f, 288f, 60f), V(252f, 288f, 60f), combsNorth);
        Way("the step", 1.2f, stepSouth, V(286.5f, 354.5f, 74f), up.At(0f, 0.2f));
        Way("round the bowl", 1.1f, up.At(1f, -0.9f), V(271.5f, 397f, 96f), V(273f, 388f, 96f), V(272f, 374f, 96f), V(268.6f, 361f, 96f), V(261f, 352f, 96f));
        Way("the kites", 1.1f, kitesWest, V(380f, 250f, 50f), V(386f, 246f, 51.6f), V(391f, 244.4f, 53f), V(396f, 243f, 53f));
        Way("from the long bridge", 0.8f, kitesSouth, V(379f, 243f, 50f), V(380f, 250f, 50f));
        Way("the tooth", 0.9f, Rim(tooth, 262f, 64f), V(415f, 339f, 64f), V(417.6f, 344f, 64f));

        p.chairFrom = Rim(goats, 82f, 66f, 1.5f);
        p.chairTo = Rim(tooth, 262f, 64f, 1.5f);
        p.deckWay = kites.Way(116f);
        p.deckLevel = 53f;
        p.deckWide = 11f;
        p.deckOut = 9.5f;
        p.deckAt = kites.On(116f, -1.2f);
        p.kiteFrom = V(p.deckAt.x + p.deckWay.x * 7.6f, p.deckAt.y + p.deckWay.y * 7.6f, 54.2f);
        p.kiteTo = Rim(tooth, 200f, 66f, -1f);

        Doors(p);
        Cleared(p);
        Netted(p);
        return p;
    }

    static void Doors(CrownPlan p)
    {
        var hewn = p.ways.ToArray();
        foreach (var h in p.houses)
        {
            var door = h.Door + h.front * 0.75f;
            float best = float.MaxValue;
            Vector3 to = default;
            foreach (var w in hewn)
                for (int i = 1; i < w.line.Length; i++)
                {
                    Vector2 a = new(w.line[i - 1].x, w.line[i - 1].z), b = new(w.line[i].x, w.line[i].z), ab = b - a;
                    float t = Mathf.Clamp01(Vector2.Dot(door - a, ab) / Mathf.Max(1e-4f, ab.sqrMagnitude));
                    var q = Vector3.Lerp(w.line[i - 1], w.line[i], t);
                    float d = Vector2.Distance(door, new Vector2(q.x, q.z)) + 1.5f * Mathf.Abs(q.y - h.floor);
                    if (d < best) (best, to) = (d, q);
                }
            var clear = h.Door + h.front * 1.7f;
            p.ways.Add(new CrownWay($"to {h.name}", 0.62f, new[] { to, V(clear.x, clear.y, h.floor), V(h.Door.x, h.Door.y, h.floor) }, true));
        }
    }

    static void Cleared(CrownPlan p)
    {
        foreach (var h in p.houses)
        {
            float round = Mathf.Max(h.wide, h.deep) * 0.5f;
            var cuts = p.cuts[h.stack];
            if (h.kit is PeakKit.Loft or PeakKit.Byre)
            {
                for (int i = -2; i <= 2; i++)
                    for (int j = -1; j <= 1; j++)
                    {
                        var c = h.at + h.Across * (i * h.wide * 0.2f) + h.front * (j * h.deep * 0.24f);
                        float r = h.deep * 0.27f + 0.1f;
                        p.floors.Add((c, r, h.floor - (h.hangs ? 0.5f : 0.12f)));
                        if (h.hangs) cuts.Add(new CrownCut(c, r + 0.1f, h.floor - 0.4f, h.floor + h.eaves));
                    }
                continue;
            }
            p.floors.Add((h.at, round + 0.15f, h.floor - (h.hangs ? 0.45f : 0.1f)));
            if (h.hangs) cuts.Add(new CrownCut(h.at, round + 0.1f, h.floor - 0.35f, h.floor + h.eaves + 0.6f));
        }
        foreach (var s in p.stairs)
        {
            string on = s.middle == p.Of(Needle).at ? Needle : Crown;
            for (float a = 0f; a <= 1.0001f; a += 0.0125f)
            {
                var c = s.At(a, 0.5f);
                if (on == Needle && c.y > s.high - 3.6f) p.floors.Add((new Vector2(c.x, c.z), 1.15f, c.y - 0.3f));
                p.cuts[on].Add(new CrownCut(new Vector2(c.x, c.z), 0.92f, c.y - 0.1f, c.y + 2.25f));
            }
        }
        for (int i = -2; i <= 2; i++)
        {
            var c = p.deckAt + p.deckWay * 1f + new Vector2(-p.deckWay.y, p.deckWay.x) * (i * 2.2f);
            p.floors.Add((c, 1.4f, p.deckLevel - 0.35f));
        }
    }

    static void Netted(CrownPlan p)
    {
        void Net(string stack, float from, float to, float past, float level, float high)
        {
            var s = p.Of(stack);
            const float each = 5.2f;
            float arc = Mathf.Abs(to - from) * Mathf.Deg2Rad * s.round;
            int n = Mathf.Max(1, Mathf.RoundToInt(arc / each));
            for (int i = 0; i < n; i++)
            {
                Vector2 a = s.On(Mathf.Lerp(from, to, i / (float)n), past), b = s.On(Mathf.Lerp(from, to, (i + 1f) / n), past);
                p.nets.Add(new CrownNet(V(a.x, a.y, float.IsNaN(level) ? TopAt(p, a) : level), V(b.x, b.y, float.IsNaN(level) ? TopAt(p, b) : level), high));
            }
        }
        Net(Nets, 185f, 262f, -1.6f, float.NaN, 4.2f);
        Net(Nets, 264f, 318f, -1.6f, float.NaN, 4.2f);
        Net(Saddle, 236f, 305f, -1f, float.NaN, 3.6f);
        Net(Goats, 278f, 296f, -1.4f, float.NaN, 4f);
        Net(Crown, 178f, 214f, -1.5f, float.NaN, 4.4f);
        Net(Crown, 322f, 352f, -1.5f, float.NaN, 4.4f);
        Net(Kites, 316f, 352f, -1.3f, float.NaN, 3.8f);
        Net(Tooth, 60f, 150f, -1.2f, float.NaN, 3.6f);
    }

    static readonly Dictionary<string, (Vector2 a, Vector2 b, float ya, float yb, float half)[]> waysOf = new();

    static (Vector2 a, Vector2 b, float ya, float yb, float half)[] WaysOn(CrownPlan p, CrownStack s)
    {
        lock (waysOf)
        {
            if (waysOf.TryGetValue(s.name, out var made)) return made;
            return waysOf[s.name] = p.ways.SelectMany(w => Enumerable.Range(1, w.line.Length - 1).Select(i => (new Vector2(w.line[i - 1].x, w.line[i - 1].z), new Vector2(w.line[i].x, w.line[i].z), w.line[i - 1].y, w.line[i].y, w.half)))
                .Where(w => Mathf.Min(Vector2.Distance(w.Item1, s.at), Vector2.Distance(w.Item2, s.at)) < s.round * 1.3f + 3f).ToArray();
        }
    }

    public static float TopOf(CrownPlan p, CrownStack s, Vector2 at)
    {
        var floors = p.floors.Where(f => Vector2.Distance(f.at, at) < f.round + 1f).ToList();
        float h = CrownRock.HeightOn(s, at, floors, WaysOn(p, s));
        if (s.name != Crown) return h;
        float in_ = p.basinRound - Vector2.Distance(at, new Vector2(p.basin.x, p.basin.z));
        if (in_ > 0f) return p.basin.y - 0.16f - 1.1f * Mathf.Clamp01((in_ - 0.25f) / 5f);
        return in_ > -1.4f ? Mathf.Lerp(p.basin.y + 0.03f, h, Mathf.Clamp01((-in_ - 0.7f) / 0.7f)) : h;
    }

    public static float TopAt(CrownPlan p, Vector2 at)
    {
        float best = float.NegativeInfinity;
        foreach (var s in p.stacks)
        {
            var off = at - s.at;
            float far = off.magnitude;
            if (far > s.round * 1.4f || far > s.Rim(far > 1e-3f ? off / far : Vector2.up)) continue;
            best = Mathf.Max(best, TopOf(p, s, at));
        }
        return best;
    }

    public static SettlementPlan Settlement()
    {
        var p = Plan;
        var v = new SettlementPlan(Key);
        foreach (var h in p.houses)
            v.buildings.Add(new SettlementBuilding(h.at, h.front, h.wide, h.deep, h.floor, h.eaves, h.rise, CityLooks.CliffWorn, CityLooks.GreyLog, false, false, h.seed, new SettlementHousehold(h.use, h.name, h.people > 0, default, Standing.Middle, h.people), VillageWalling.Rubble, h.kit));
        foreach (var w in p.ways)
            if (!w.door) v.ways.Add((w.line.Select(q => new Vector2(q.x, q.z)).ToArray(), w.half));
        foreach (var b in p.bridges)
            v.decks.Add((Enumerable.Range(0, 25).Select(k => b.At(k / 24f)).Select(q => new Vector2(q.x, q.z)).ToArray(), b.half, Enumerable.Range(0, 25).Select(k => b.At(k / 24f).y).ToArray()));
        foreach (var s in p.stairs) v.decks.Add((Enumerable.Range(0, 61).Select(k => s.At(k / 60f)).Select(q => new Vector2(q.x, q.z)).ToArray(), s.wide * 0.5f, Enumerable.Range(0, 61).Select(k => s.At(k / 60f).y).ToArray()));
        foreach (var (recipe, corner) in PeakWorks.All(p)) v.pieces.Add((recipe, corner, 0f));
        return v;
    }
}
