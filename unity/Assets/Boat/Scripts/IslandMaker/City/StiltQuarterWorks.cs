using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The stilt quarter's works and the life laid on them, each a building kit recipe with the place it is laid at (docs/design/studies/city-from-ground/quarters/stilt/plan.md, "The rules things are laid by"): its boardwalks, each rank its own (the quay and the long walk with two pale runs of worn planks down the middle, the rings planks across, a lane narrow, the raft lane two planks end to end), on bents of red mangrove stilts, their slopes laid as steps; lamps, mooring posts with their shell bells, the heron gate, the fish landing's shade; canoes moored at the back of every house, about the market as stalls and at the landing, on the water or on the mud as the tide has it; what is strung over the narrow ways, what dries at the ring's open edges, what stands by a door, the pens and weirs in the mud and, at low water, the shellfish pickers' sledges, baskets and rakes. Nothing is laid on a way's walked middle or before a door. Heights are over the sea at high water.
public sealed partial class StiltQuarterWorks
{
    const string Mangrove = StiltParts.Mangrove, Black = StiltParts.Black, Nipa = StiltParts.Nipa, Shell = StiltParts.Shell, Tannin = StiltParts.Tannin, Wax = StiltParts.Wax, Mat = StiltParts.Mat;
    public const float Chunk = 6f, BentEvery = 2.9f, Datum = 10f, DoorKeep = 1.3f, LampEvery = 11.5f;

    static float U(int seed, int k, int salt) => StiltParts.U(seed, k, salt);

    readonly StiltQuarterPlan plan;

    StiltQuarterWorks(StiltQuarterPlan plan) => this.plan = plan;

    float Mud(float x, float z) => plan.Mud(x, z);

    sealed class Laid
    {
        public readonly KitRecipe recipe;
        public readonly Vector2 at;

        public Laid(string type, Vector2 at, int seed)
        {
            this.at = at;
            recipe = new KitRecipe(StiltQuarterKit.Id, type, BuildingRole.Street, true, 1f, 1f, seed);
        }

        public Vector3 In(Vector2 p, float y) => new(p.x - at.x, y + Datum, p.y - at.y);

        public (KitRecipe, Vector3, float) Placed => (recipe, new Vector3(at.x, -Datum, at.y), 0f);
    }

    public static List<(KitRecipe recipe, Vector3 corner, float turn)> Of(StiltQuarterPlan plan) => new StiltQuarterWorks(plan).All();

    List<(KitRecipe recipe, Vector3 corner, float turn)> All()
    {
        var all = new List<Laid>();
        foreach (var w in plan.ways) all.AddRange(Boards(w));
        all.AddRange(Lamps());
        all.AddRange(Gate());
        all.AddRange(Harbour());
        all.AddRange(Waterfront());
        all.AddRange(Canoes());
        all.AddRange(Stalls());
        all.AddRange(Overhead());
        all.AddRange(Edges());
        all.AddRange(Doors());
        all.AddRange(Gangplanks());
        all.AddRange(Flats());
        all.AddRange(Town());
        return all.Where(l => l.recipe.near.Count + l.recipe.grown.Count > 0).Select(l => l.Placed).ToList();
    }

    bool Covered(StiltWay w, Vector2 p, float past)
    {
        foreach (var o in plan.ways)
        {
            if (o == w) break;
            if (o.Nearest(p, out float s) < o.half - past && Mathf.Abs(o.At(s).level - w.At(Along(w, p)).level) < 0.3f) return true;
        }
        var market = plan.buildings.First(b => b.building.kit == StiltQuarterKit.WaterMarket).building;
        var d = p - market.at;
        return Mathf.Abs(Vector2.Dot(d, market.Across)) < market.wide * 0.5f - past && Mathf.Abs(Vector2.Dot(d, market.front)) < market.deep * 0.5f - past;
    }

    static float Along(StiltWay w, Vector2 p)
    {
        w.Nearest(p, out float s);
        return s;
    }

    void Walked(Laid laid, StiltWay w, float from, float to, int rank, int seed, ref int k)
    {
        const float step = 2f * StiltParts.PlankWide, thick = StiltParts.Board;
        string look = w.kind is StiltWayKind.Low or StiltWayKind.Lane ? CityLooks.StiltBoardsPale : CityLooks.StiltBoards;
        bool Hidden(float s)
        {
            var (at, along, _) = w.At(s);
            var side = new Vector2(-along.y, along.x);
            return Covered(w, at, 0.12f) && Covered(w, at + side * w.half, 0.05f) && Covered(w, at - side * w.half, 0.05f);
        }
        bool Sloped(float s) => Mathf.Abs(w.At(s + 0.4f).level - w.At(s - 0.4f).level) > 0.12f;
        float Level(float s) => w.At(s).level - 0.006f - 0.0025f * rank;
        int planks = Mathf.Max(1, Mathf.RoundToInt((to - from) / step));
        float each = (to - from) / planks, start = Mathf.Floor(TidePaint.Planks * U(seed, (int)from, 5307)) / TidePaint.Planks;
        var skin = new Grown(laid.recipe).Of(look);
        for (int i = 0; i < planks;)
        {
            float s0 = from + i * each;
            if (Hidden(s0 + each * 0.5f))
            {
                i++;
                continue;
            }
            if (Sloped(s0 + each * 0.5f))
            {
                foreach (float s in new[] { s0 + each * 0.25f, s0 + each * 0.75f })
                {
                    var (at, along, level) = w.At(s);
                    float y = Mathf.Min(Mathf.Ceil(level / 0.17f - 0.001f) * 0.17f, Mathf.Max(w.At(s - 0.6f).level, w.At(s + 0.6f).level)) - 0.0025f * rank;
                    laid.recipe.Add(SolidShape.Box, w.kind == StiltWayKind.Low ? StiltParts.Pale : StiltParts.BoardLook(seed, k++, w.kind == StiltWayKind.Lane ? 0.3f : 0.13f), laid.In(at, y - 0.05f), new Vector3(2f * w.half + 0.09f, 0.1f, each * 0.5f - 0.016f), Quaternion.LookRotation(new Vector3(along.x, 0f, along.y), Vector3.up));
                }
                i++;
                continue;
            }
            int run = i;
            while (run < planks && !Hidden(from + (run + 0.5f) * each) && !Sloped(from + (run + 0.5f) * each)) run++;
            int parts = Mathf.Max(1, Mathf.RoundToInt((run - i) * each / 1.2f));
            var p = new Vector3[parts + 1, 4];
            var uv = new Vector2[parts + 1, 4];
            var under = new Vector3[parts + 1, 2];
            var down = new Vector3[parts + 1, 2];
            var underUv = new Vector2[parts + 1, 2];
            for (int a = 0; a <= parts; a++)
            {
                float s = Mathf.Lerp(s0, from + run * each, (float)a / parts), u = start + s / (TidePaint.Planks * TidePaint.Plank);
                var (at, along, _) = w.At(s);
                var side = new Vector2(-along.y, along.x);
                foreach (int c in new[] { 0, 1, 2, 3 })
                {
                    float off = c < 2 ? -w.half - 0.045f : w.half + 0.045f, y = Level(s) - (c is 0 or 3 ? thick : 0f);
                    p[a, c] = laid.In(at + side * off, y);
                    uv[a, c] = new Vector2(u, (off + (c == 0 ? -thick : c == 3 ? thick : 0f)) / TidePaint.PlankRun);
                }
                foreach (int c in new[] { 0, 1 }) (under[a, c], down[a, c], underUv[a, c]) = (p[a, c * 3], Vector3.down, uv[a, c * 3]);
            }
            Flatly(skin, p, uv, parts);
            skin.Painted(under, down, underUv);
            for (int e = 0; e < 2; e++)
            {
                int a = e * parts;
                var way = (p[parts, 1] - p[0, 1]).normalized * (2f * e - 1f);
                skin.Painted(new[,] { { p[a, 0], p[a, 1] }, { p[a, 3], p[a, 2] } }, new[,] { { way, way }, { way, way } }, new[,] { { new Vector2(uv[a, 0].x + 0.004f, uv[a, 0].y), new Vector2(uv[a, 0].x + 0.004f, uv[a, 0].y) }, { new Vector2(uv[a, 0].x + 0.004f, uv[a, 3].y), new Vector2(uv[a, 0].x + 0.004f, uv[a, 3].y) } });
            }
            for (float s = s0 + 0.5f + U(seed, i, 5309); s < from + run * each - 0.4f; s += 1.3f + 2.4f * U(seed, (int)(s * 10f), 5311))
            {
                var (at, along, _) = w.At(s);
                float a = w.half + 0.08f + 0.09f * U(seed, k, 5303), b = w.half + 0.08f + 0.09f * U(seed, k, 5305);
                laid.recipe.Add(SolidShape.Box, w.kind == StiltWayKind.Low ? StiltParts.Pale : StiltParts.BoardLook(seed, k++, 0.3f), laid.In(at + new Vector2(-along.y, along.x) * ((a - b) * 0.5f), Level(s) - 0.03f - thick * 0.3f), new Vector3(a + b, thick * 0.6f, StiltParts.PlankWide - 0.02f), Quaternion.LookRotation(new Vector3(along.x, 0f, along.y), Vector3.up));
            }
            i = run;
        }
    }

    static void Flatly(GrownSkin skin, Vector3[,] p, Vector2[,] uv, int parts)
    {
        foreach (int c in new[] { 0, 1, 2 })
        {
            var points = new Vector3[parts + 1, 2];
            var ways = new Vector3[parts + 1, 2];
            var places = new Vector2[parts + 1, 2];
            var out_ = c == 1 ? Vector3.up : (p[0, c == 0 ? 1 : 2] - p[0, c == 0 ? 2 : 1]).normalized;
            for (int a = 0; a <= parts; a++)
                foreach (int e in new[] { 0, 1 }) (points[a, e], ways[a, e], places[a, e]) = (p[a, c + e], out_, uv[a, c + e]);
            skin.Painted(points, ways, places);
        }
    }

    IEnumerable<Laid> Boards(StiltWay w)
    {
        int rank = plan.ways.IndexOf(w);
        int chunks = Mathf.Max(1, Mathf.RoundToInt(w.Length / Chunk)), seed = w.name.Sum(ch => ch) * 17, k = 0;
        bool runner = w.kind is StiltWayKind.Quay or StiltWayKind.Walk, narrow = w.kind == StiltWayKind.Low;
        float each = w.Length / chunks;
        for (int c = 0; c < chunks; c++)
        {
            var laid = new Laid("boardwalk", w.At((c + 0.5f) * each).at, seed + c);
            var r = laid.recipe;
            float from = c * each, to = (c + 1f) * each;
            r.Begin(KitPart.Decking, Black);
            Walked(laid, w, from, to, rank, seed, ref k);
            if (runner)
                for (int lane = -1; lane <= 1; lane += 2)
                    for (float s = from; s < to - 0.1f; s += 2f)
                    {
                        float e = Mathf.Min(to, s + 1.98f);
                        var p = w.At(s);
                        var q = w.At(e);
                        if (Mathf.Abs(p.level - q.level) > 0.05f || w.kind == StiltWayKind.Walk && (OnAWay(p.at, -0.6f, w) || OnAWay(q.at, -0.6f, w))) continue;
                        var side = new Vector2(-p.along.y, p.along.x);
                        float off = lane * 0.705f + (w.kind == StiltWayKind.Quay ? 0.4f : 0f);
                        Vector3 a = laid.In(p.at + side * off, p.level + 0.012f), b = laid.In(q.at + side * off, q.level + 0.012f);
                        r.Add(SolidShape.Box, CityLooks.StiltBoardsPale, (a + b) * 0.5f, new Vector3((b - a).magnitude, 0.035f, 0.58f), Quaternion.LookRotation(Vector3.Cross(b - a, Vector3.up), Vector3.up));
                    }
            int bents = Mathf.Max(1, Mathf.RoundToInt(each / BentEvery));
            for (int i = 0; i < bents; i++)
            {
                float s = from + (i + 0.5f) * each / bents;
                var (at, along, level) = w.At(s);
                var side = new Vector2(-along.y, along.x);
                if (Covered(w, at, 0.2f)) continue;
                float lid = level - StiltParts.Board - 0.1f;
                r.Begin(KitPart.Beam, Mangrove);
                StiltParts.Bar(r, Mangrove, laid.In(at - side * (w.half + 0.22f), lid), laid.In(at + side * (w.half + 0.22f), lid), 0.18f);
                int across = w.half > 2.5f ? 4 : w.half > 1.5f ? 3 : 2;
                for (int j = 0; j < across; j++)
                {
                    float off = Mathf.Lerp(-w.half + 0.1f, w.half - 0.1f, (float)j / (across - 1)), rake = j == 0 ? -0.16f : j == across - 1 ? 0.16f : 0f;
                    int own = seed + c * 40 + i * 8 + j;
                    Vector2 head = at + side * off, foot = head + side * (rake + 0.12f * (U(own, 1, 5311) - 0.5f)) + along * (0.14f * (U(own, 2, 5311) - 0.5f));
                    StiltParts.Stilt(r, laid.In(foot, Mud(foot.x, foot.y) - 0.35f), laid.In(head, lid), w.half > 2.5f ? 0.26f : 0.19f, Datum, own, (j == 0 || j == across - 1) && U(own, 3, 5311) < 0.35f);
                }
                if (i % 2 == 0 && across > 2) StiltParts.Bar(r, Mangrove, laid.In(at - side * w.half, lid - 0.12f), laid.In(at + side * (w.half * 0.9f), Mathf.Max(0.2f, lid - 1.1f)), 0.1f);
            }
            foreach (float s in new[] { -1f, 1f })
                for (float a = from; a < to - 0.05f; a += 3f)
                {
                    float b = Mathf.Min(to, a + 3f);
                    var p = w.At(a);
                    var q = w.At(b);
                    Vector2 pn = new Vector2(-p.along.y, p.along.x) * (s * (w.half - 0.12f)), qn = new Vector2(-q.along.y, q.along.x) * (s * (w.half - 0.12f));
                    StiltParts.Slat(r, Black, laid.In(p.at + pn, p.level - 0.2f), laid.In(q.at + qn, q.level - 0.2f), 0.13f, 0.18f, Vector3.up);
                }
            yield return laid;
        }
    }

    bool ByADoor(Vector2 p, float keep = DoorKeep)
    {
        foreach (var (b, _, _) in plan.buildings)
        {
            var d = p - b.at;
            float x = Vector2.Dot(d, b.Across), z = Vector2.Dot(d, b.front);
            if (Mathf.Abs(x) < b.wide * 0.5f - 0.3f && z > b.deep * 0.5f - 0.2f && z < b.deep * 0.5f + keep) return true;
        }
        return false;
    }

    bool InABuilding(Vector2 p, float past)
    {
        foreach (var (b, _, _) in plan.buildings)
        {
            var d = p - b.at;
            if (Mathf.Abs(Vector2.Dot(d, b.Across)) < b.wide * 0.5f + past && Mathf.Abs(Vector2.Dot(d, b.front)) < b.deep * 0.5f + past) return true;
        }
        return false;
    }

    bool OnAWay(Vector2 p, float past, StiltWay but = null)
    {
        foreach (var w in plan.ways)
            if (w != but && w.Nearest(p, out _) < w.half + past) return true;
        return false;
    }

    IEnumerable<(StiltWay way, float s, int side, Vector2 at, Vector2 out_, float level)> Edge(StiltWay w, float every, float first, float inset)
    {
        int n = 0;
        for (float s = first; s < w.Length - 0.6f; s += every, n++)
        {
            var (at, along, level) = w.At(s);
            foreach (int side in n % 2 == 0 ? new[] { 1, -1 } : new[] { -1, 1 })
            {
                var o = new Vector2(-along.y, along.x) * side;
                yield return (w, s, side, at + o * (w.half - inset), o, level);
            }
        }
    }

    IEnumerable<Laid> Lamps()
    {
        foreach (var w in plan.ways)
        {
            if (w.name is StiltQuarter.Needle or StiltQuarter.Stage or StiltQuarter.KettleCross or StiltQuarter.RainCross or StiltQuarter.MarketDeck or StiltQuarter.MarketSteps) continue;
            bool low = w.kind == StiltWayKind.Low;
            float every = w.kind == StiltWayKind.Walk ? 8f : LampEvery, last = -99f;
            foreach (var (_, s, side, at, o, level) in Edge(w, every * 0.5f, w.name == StiltQuarter.TideWalk ? 6.6f : 3f, 0.08f))
            {
                if (s - last < every - 0.1f || ByADoor(at) || OnAWay(at, 0.3f, w) || InABuilding(at, 0.2f)) continue;
                last = s;
                var laid = new Laid("lamp post", at, (int)(s * 10f) + side);
                StiltParts.LampPost(laid.recipe, laid.In(at, level - 0.3f), low ? 3.15f : 3.3f, new Vector3(-o.x, 0f, -o.y), (int)(s * 10f));
                yield return laid;
            }
        }
    }

    IEnumerable<Laid> Gate()
    {
        var walk = plan.Way(StiltQuarter.LongWalk);
        var (at, along, level) = walk.At(3.2f);
        var side = new Vector2(-along.y, along.x);
        var laid = new Laid("heron gate", at, 91);
        var r = laid.recipe;
        const float high = 5.4f;
        float half = walk.half + 0.1f;
        foreach (float s in new[] { -1f, 1f })
        {
            var foot = at + side * (s * half);
            StiltParts.Bar(r, Mangrove, laid.In(foot, level - 0.4f), laid.In(at + side * (s * (half - 0.35f)), level + high + 0.8f), 0.34f);
            for (int k = 0; k < 3; k++) r.Add(SolidShape.Round, Shell, laid.In(foot - side * (s * 0.12f), level + 1.5f + 0.3f * k), new Vector3(0.44f, 0.1f, 0.44f), Quaternion.identity);
            StiltParts.Bar(r, Mangrove, laid.In(foot - side * (s * 0.2f), level + 3.6f), laid.In(at + side * (s * (half - 1.5f)), level + high), 0.14f);
        }
        StiltParts.Bar(r, Mangrove, laid.In(at - side * (half + 0.7f), level + high + 0.08f), laid.In(at + side * (half + 0.7f), level + high + 0.2f), 0.26f);
        StiltParts.Lettered(r, laid.In(at, level + high - 0.62f), new Vector3(side.x, 0f, side.y), 3.9f, 0.78f, 11, 93);
        foreach (float s in new[] { -1.5f, 1.5f }) StiltParts.Bar(r, CityLooks.Rope, laid.In(at + side * s, level + high + 0.1f), laid.In(at + side * s, level + high - 0.3f), 0.05f);
        StiltParts.Heron(r, laid.In(at + side * 0.3f, level + high + 0.26f), 1.75f, Bearing(side));
        yield return laid;
    }

    static float Bearing(Vector2 way) => Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg;

    void Mooring(Laid laid, Vector2 p, float top, int seed, bool bell)
    {
        var r = laid.recipe;
        StiltParts.Stilt(r, laid.In(p, Mud(p.x, p.y) - 0.5f), laid.In(p + new Vector2(0.06f, 0.04f), top), 0.3f, Datum, seed);
        r.Add(SolidShape.Round, CityLooks.Rope, laid.In(p, top - 0.55f), new Vector3(0.42f, 0.2f, 0.42f), Quaternion.identity);
        r.Add(SolidShape.Round, Shell, laid.In(p, top + 0.02f), new Vector3(0.36f, 0.08f, 0.36f), Quaternion.identity);
        if (!bell) return;
        StiltParts.Bar(r, Mangrove, laid.In(p, top - 0.12f), laid.In(p + new Vector2(0.55f, 0f), top + 0.1f), 0.07f);
        StiltParts.Bar(r, CityLooks.Rope, laid.In(p + new Vector2(0.5f, 0f), top + 0.08f), laid.In(p + new Vector2(0.5f, 0f), top - 0.2f), 0.025f);
        r.Handled(HandWords.ShellBell, () => r.Add(SolidShape.Cone, Shell, laid.In(p + new Vector2(0.5f, 0f), top - 0.34f), new Vector3(0.3f, 0.34f, 0.3f), Quaternion.identity));
    }

    static void Cargo(Laid laid, Vector2 at, float level, int seed)
    {
        var r = laid.recipe;
        for (int k = 0; k < 7; k++)
        {
            float a = 6.283f * U(seed, k, 5321), o = 0.35f + 0.95f * U(seed, k, 5323), s = 0.75f + 0.5f * U(seed, k, 5325);
            var p = laid.In(at + new Vector2(Mathf.Cos(a), Mathf.Sin(a) * 0.6f) * o, level);
            switch ((int)(5f * U(seed, k, 5327)))
            {
                case 0: StiltParts.Basket(r, p, 0.72f * s, 0.5f * s, U(seed, k, 5329) < 0.5f ? Shell : CityLooks.Stockfish, seed + k); break;
                case 1: StiltParts.Jar(r, p, 0.55f * s, 0.8f * s, U(seed, k, 5329) < 0.3f ? Wax : CityLooks.OldPlank, Black, seed + k); break;
                case 2: r.Add(SolidShape.Round, Tannin, p + Vector3.up * (0.19f * s), new Vector3(0.38f * s, 1.15f, 0.38f * s), Quaternion.Euler(90f, 180f * U(seed, k, 5329), 0f)); break;
                case 3: StiltParts.CrabPot(r, p, 0.72f * s, 50f * k, seed + k); break;
                default: r.Add(SolidShape.Box, Mat, p + Vector3.up * (0.2f * s), new Vector3(0.75f * s, 0.4f * s, 0.55f * s), Quaternion.Euler(0f, 180f * U(seed, k, 5329), 0f)); break;
            }
        }
    }

    IEnumerable<Laid> Waterfront()
    {
        var quay = plan.Way(StiltQuarter.Quay);
        foreach (var (s, high, seed) in new[] { (17.5f, 11.5f, 441), (39f, 9.6f, 442), (62f, 10.6f, 443) })
        {
            var (at, along, level) = quay.At(s);
            var p = at - new Vector2(-along.y, along.x) * (quay.half + 0.05f);
            var laid = new Laid("landing mast", p, seed);
            StiltParts.Stilt(laid.recipe, laid.In(p, Mud(p.x, p.y) - 0.5f), laid.In(p, level), 0.3f, Datum, seed);
            StiltParts.Pennant(laid.recipe, laid.In(p, level - 0.1f), high, new Vector2(0.95f, 0.3f), seed % 2 == 0 ? CityLooks.Madder : Tannin, seed);
            yield return laid;
        }
        var nets = quay.At(21f);
        var drying = new Laid("quay net rack", nets.at, 451);
        {
            var side = new Vector2(-nets.along.y, nets.along.x);
            Vector2 a = nets.at - side * 2.7f - nets.along * 2.6f, b = nets.at - side * 2.7f + nets.along * 2.6f;
            foreach (var p in new[] { a, Vector2.Lerp(a, b, 0.5f), b }) KitParts.Post(drying.recipe, StiltParts.GreyPole, drying.In(p, nets.level - 0.3f), 2.7f, 0.14f);
            StiltParts.Bar(drying.recipe, StiltParts.GreyPole, drying.In(a, nets.level + 2.25f), drying.In(b, nets.level + 2.32f), 0.1f);
            StiltParts.Netted(drying.recipe, drying.In(a, nets.level + 2.25f), drying.In(b, nets.level + 2.3f), 1.75f, 0.1f, 5, 0.3f);
        }
        yield return drying;
        var mend = quay.At(66f);
        var mending = new Laid("canoe on trestles", mend.at, 452);
        {
            var side = new Vector2(-mend.along.y, mend.along.x);
            var at = mend.at - side * 2.35f;
            foreach (float e in new[] { -1.5f, 1.5f })
            {
                var p = at + mend.along * e;
                foreach (float k in new[] { -0.45f, 0.45f }) StiltParts.Bar(mending.recipe, StiltParts.GreyPole, mending.In(p + side * k, mend.level), mending.In(p - side * (k * 0.3f), mend.level + 0.75f), 0.1f);
                StiltParts.Bar(mending.recipe, StiltParts.GreyPole, mending.In(p - side * 0.55f, mend.level + 0.66f), mending.In(p + side * 0.55f, mend.level + 0.66f), 0.1f);
            }
            StiltParts.Canoe(mending.recipe, mending.In(at, mend.level + 0.72f), Bearing(mend.along), 5.6f, 453, true, StiltParts.GreyPole, false);
            for (int k = 0; k < 9; k++) mending.recipe.Add(SolidShape.Box, StiltParts.Pale, mending.In(at + mend.along * (3.2f * (U(454, k, 5321) - 0.5f)) + side * (1.3f * (U(454, k, 5323) - 0.4f)), mend.level + 0.02f), new Vector3(0.16f, 0.03f, 0.07f), Quaternion.Euler(0f, 40f * k, 0f));
        }
        yield return mending;
        foreach (var (x, z, turn, seed) in new[] { (230.6f, 142.7f, 91f, 461), (253.6f, 142.8f, 86f, 462) })
        {
            var p = new Vector2(x, z);
            float y = plan.Afloat(p, 0.3f);
            var laid = new Laid("trading boat", p, seed);
            var r = laid.recipe;
            var by = Quaternion.Euler(0f, turn, 0f);
            Vector3 P(float along, float across, float up) => new Vector3(0f, y + Datum, 0f) + by * new Vector3(across, up, along);
            StiltParts.Canoe(r, laid.In(p, y), turn, 10.5f, seed, true, seed == 461 ? Black : Mangrove, false, 0f, 2.3f);
            foreach (float a in new[] { -2.2f, -0.4f, 1.4f })
                foreach (float c in new[] { -0.75f, 0.75f }) StiltParts.Bar(r, Mangrove, P(a, c, 0.55f), P(a, c * 0.95f, 1.75f), 0.06f);
            const int arcs = 6;
            for (int k = 0; k < arcs; k++)
            {
                float t0 = Mathf.PI * k / arcs, t1 = Mathf.PI * (k + 1f) / arcs;
                Vector3 e0 = P(-0.4f, 0.98f * Mathf.Cos(t0), 1.6f + 0.62f * Mathf.Sin(t0)), e1 = P(-0.4f, 0.98f * Mathf.Cos(t1), 1.6f + 0.62f * Mathf.Sin(t1));
                for (int j = 0; j < 4; j++) StiltParts.Slat(r, (k + j) % 3 == 0 ? StiltParts.OldNipa : StiltParts.GreyNipa, e0 + by * new Vector3(0f, 0f, -1.65f + 1.1f * j), e1 + by * new Vector3(0f, 0f, -1.65f + 1.1f * j), 1.14f, 0.05f, e0 + e1 - 2f * P(-0.4f, 0f, 1.6f));
            }
            for (int k = 0; k < 6; k++)
            {
                var g = P(2.3f + 0.42f * (k % 3), 0.35f * (k / 3 * 2 - 1), 0.42f);
                if (k % 3 == 0) StiltParts.Jar(r, g, 0.46f, 0.66f, k == 0 ? Wax : CityLooks.OldPlank, Black, seed + k);
                else StiltParts.Basket(r, g, 0.5f, 0.4f, k % 2 == 0 ? Shell : Tannin, seed + k);
            }
            StiltParts.Bar(r, Mangrove, P(-4.4f, 0.3f, 0.9f), P(-6.4f, 0.9f, -0.2f), 0.07f);
            StiltParts.Line(r, P(5f, 0f, 1.2f), P(6.4f, 2.6f * (seed == 461 ? -1f : -1f), StiltQuarter.QuayLevel + 0.5f - y), 0.2f, 0.045f, 4);
            yield return laid;
        }
    }

    IEnumerable<Laid> Harbour()
    {
        var quay = plan.Way(StiltQuarter.Quay);
        for (int k = 0; k < 11; k++)
        {
            var (at, along, level) = quay.At(3f + 7.2f * k);
            var front = at - new Vector2(-along.y, along.x) * (quay.half - 0.15f);
            if (OnAWay(front, 0.2f, quay)) continue;
            var laid = new Laid("mooring post", front, 300 + k);
            Mooring(laid, front, level + (k % 3 == 1 ? 1.75f : 0.95f), 300 + k, k % 3 == 1);
            yield return laid;
        }
        foreach (var (s, off, seed) in new[] { (10.5f, -2.6f, 411), (29.5f, -2.9f, 412), (47.5f, -2.8f, 413), (73.5f, -2.7f, 414), (53f, 2.9f, 415), (14f, 2.2f, 416), (32.2f, -3f, 417) })
        {
            var (at, along, level) = quay.At(s);
            var p = at + new Vector2(-along.y, along.x) * off;
            var laid = new Laid("cargo", p, seed);
            Cargo(laid, p, level, seed);
            yield return laid;
        }
        var jetty = plan.Way(StiltQuarter.Jetty);
        var (head, way, over) = jetty.At(jetty.Length - 3.2f);
        float high = over + Datum;
        var shade = new Laid("fish landing", head, 421);
        var r = shade.recipe;
        var out_ = new Vector2(-way.y, way.x);
        float hw = 2.7f, hl = 3.4f, eaves = high + 2.5f;
        StiltParts.Under(r, -hw, -hl, hw, hl, high, p => Mud(p.x + head.x, p.y + head.y) + Datum, Datum, 423, 2.6f, 0.22f, false, 0.4f);
        StiltParts.Deck(r, -hw, -hl, hw, hl, high, true, 424, 0.25f);
        foreach (float x in new[] { -hw + 0.2f, hw - 0.2f })
            foreach (float z in new[] { -hl + 0.3f, 0f, hl - 0.3f }) KitParts.Post(r, Mangrove, new Vector3(x, high, z), eaves - high, 0.16f);
        foreach (float x in new[] { -hw + 0.2f, hw - 0.2f }) StiltParts.Bar(r, Mangrove, new Vector3(x, eaves, -hl), new Vector3(x, eaves, hl), 0.14f);
        var f = new StiltParts.Roof(true, -hw + 0.2f, hw - 0.2f, -hl + 0.3f, hl - 0.3f, eaves, 2.5f, 0.7f, 0.6f, 0.6f, 0.34f, 1.2f, 0.9f);
        StiltParts.Gabled(r, f, 425, 0.55f);
        r.Begin(KitPart.Beam, Mangrove);
        StiltParts.Bar(r, Mangrove, new Vector3(-hw + 0.2f, eaves - 0.35f, -0.8f), new Vector3(hw - 0.2f, eaves - 0.35f, -0.8f), 0.07f);
        for (int k = 0; k < 11; k++)
            if (Mathf.Abs(-2.2f + 0.44f * k) > 0.7f) StiltParts.Fish(r, new Vector3(-2.2f + 0.44f * k, eaves - 0.38f, -0.8f), 0.5f + 0.35f * U(427, k, 5331), 80f * U(427, k, 5333), k % 3 == 0 ? CityLooks.Smoked : CityLooks.Stockfish);
        StiltParts.Basket(r, new Vector3(-2f, high, 1.7f), 0.85f, 0.45f, CityLooks.Stockfish, 1);
        StiltParts.Basket(r, new Vector3(-1.95f, high, 0.6f), 0.7f, 0.4f, Shell, 2);
        StiltParts.Lamp(r, new Vector3(0f, eaves + 0.9f, 1.4f), 1.1f, 428);
        StiltParts.Ladder(r, new Vector3(hw, high, -1.8f), new Vector3(hw + 0.7f, Datum - 1.5f, -1.8f), 0.8f, Datum, 429);
        yield return shade;
        foreach (var name in new[] { StiltQuarter.RaftLane, StiltQuarter.LampRing })
        {
            var w = plan.Way(name);
            float s = name == StiltQuarter.LampRing ? 2.5f : w.Length - 5f;
            var (tail, along, level) = w.At(s);
            var ahead = new Vector2(-along.y, along.x);
            var ferry = new Laid("ferry post", tail, 440 + (int)s);
            Mooring(ferry, tail + along * 0.8f + ahead * (w.half + 0.3f), level + 1.7f, 440 + (int)s, true);
            StiltParts.Ladder(ferry.recipe, ferry.In(tail + ahead * w.half, level), ferry.In(tail + ahead * (w.half + 0.7f), Mud(tail.x + ahead.x * (w.half + 0.7f), tail.y + ahead.y * (w.half + 0.7f)) - 0.1f), 0.9f, Datum, 441);
            yield return ferry;
        }
        var stage = plan.Way(StiltQuarter.Stage);
        var end = stage.At(stage.Length).at;
        var steps = new Laid("tide stair", end, 431);
        StiltParts.Ladder(steps.recipe, steps.In(end + new Vector2(0f, -0.05f), 0.55f), steps.In(end + new Vector2(0f, -1.7f), -1.75f), 1.6f, Datum, 432);
        foreach (float x in new[] { -1.1f, 1.1f })
        {
            var p = end + new Vector2(x, -0.2f);
            Mooring(steps, p, 2.1f, 433 + (int)(x * 4f), x > 0f);
            for (int k = 0; k < 6; k++) steps.recipe.Add(SolidShape.Round, k % 2 == 0 ? Shell : Black, steps.In(p, -1f + 0.3f * k), new Vector3(0.36f, 0.12f, 0.36f), Quaternion.identity);
        }
        yield return steps;
    }

    Laid Canoe(Vector2 at, float turn, float length, int seed, bool paddles = true)
    {
        float y = plan.Afloat(at, 0.16f);
        bool dry = y > plan.Water - 0.1f;
        var laid = new Laid("canoe", at, seed);
        StiltParts.Canoe(laid.recipe, laid.In(at, y), turn, length, seed, true, U(seed, 4, 5341) < 0.2f ? Mangrove : U(seed, 4, 5341) < 0.4f ? StiltParts.GreyPole : Black, paddles, dry ? 9f * (U(seed, 5, 5343) - 0.5f) * 2f : 0f);
        return laid;
    }

    IEnumerable<Laid> Canoes()
    {
        int n = 0;
        foreach (var (b, _, _) in plan.buildings)
        {
            n++;
            if (b.kit is not (StiltQuarterKit.House or StiltQuarterKit.Raft)) continue;
            float along = Bearing(b.Across), off = b.kit == StiltQuarterKit.Raft ? 0.75f : 1.15f;
            var at = b.at - b.front * (b.deep * 0.5f + off) + b.Across * (0.8f * (U(n, 1, 5351) - 0.5f));
            if (InABuilding(at, 0.35f) || OnAWay(at, 0.6f) || U(n, 2, 5351) < 0.12f) continue;
            var laid = Canoe(at, along + 10f * (U(n, 3, 5351) - 0.5f), 4.6f + 1.2f * U(n, 4, 5351), 500 + n);
            var tie = b.at - b.front * (b.deep * 0.5f - 0.1f) + b.Across * (b.wide * 0.08f);
            var bow = at + b.Across * 2.1f;
            StiltParts.Line(laid.recipe, laid.In(tie, b.floor - 0.1f), laid.In(bow, plan.Afloat(at, 0.16f) + 0.75f), 0.25f, 0.03f, 4);
            yield return laid;
        }
        foreach (var (x, z, turn, length) in new[] { (215f, 141.5f, 78f, 6.4f), (232f, 139.4f, 96f, 5.4f), (217.4f, 134.6f, 12f, 5.2f), (272.6f, 134f, 8f, 5.6f), (260.4f, 137f, 172f, 5.8f), (222f, 209f, 40f, 4.8f), (247.5f, 212.5f, 118f, 5f), (209.4f, 247f, 60f, 5.4f), (226.5f, 252f, 28f, 5f), (197f, 180.5f, 62f, 4.6f), (225f, 179.5f, 76f, 5f), (262f, 170.6f, 40f, 4.8f), (227f, 268.5f, 95f, 5.2f) })
        {
            var at = new Vector2(x, z);
            if (!InABuilding(at, 0.5f)) yield return Canoe(at, turn, length, 600 + (int)(x * 3f + z));
        }
    }

    IEnumerable<Laid> Stalls()
    {
        var market = plan.buildings.First(b => b.building.kit == StiltQuarterKit.WaterMarket).building;
        int n = 0;
        foreach (var (u, side) in new[] { (-0.4f, -1), (-0.19f, -1), (0.24f, -1), (0.41f, -1), (-0.36f, 1), (-0.13f, 1), (0.2f, 1), (0.4f, 1) })
        {
            n++;
            var at = market.at + market.Across * (u * market.wide) + market.front * (side * (market.deep * 0.5f + 0.78f + 0.25f * U(n, 1, 5361)));
            float turn = Bearing(market.Across) + 8f * (U(n, 2, 5361) - 0.5f), y = plan.Afloat(at, 0.16f), length = 4.9f + 0.8f * U(n, 3, 5361);
            var laid = Canoe(at, turn, length, 700 + n, false);
            var r = laid.recipe;
            var by = Quaternion.Euler(0f, turn, 0f);
            Vector3 P(float along, float across, float up) => new Vector3(0f, y + Datum, 0f) + by * new Vector3(across, up, along);
            StiltParts.Slat(r, StiltParts.Pale, P(-1.15f, 0f, 0.53f), P(0.85f, 0f, 0.53f), 0.92f, 0.05f, Vector3.up);
            for (int k = 0; k < 4; k++)
            {
                var p = P(-0.9f + 0.5f * k, 0.16f * (k % 2 * 2 - 1), 0.56f);
                switch ((n + k / 2) % 4)
                {
                    case 0: StiltParts.Jar(r, p, 0.3f, 0.42f, k % 2 == 0 ? Wax : CityLooks.OldPlank, Black, n * 7 + k); break;
                    case 1: StiltParts.Basket(r, p, 0.46f, 0.22f, new[] { CityLooks.Madder, Shell, Nipa, CityLooks.Stockfish }[(n + k) % 4], n * 7 + k); break;
                    case 2: r.Add(SolidShape.Round, k % 2 == 0 ? Tannin : CityLooks.OldLimewash, p + Vector3.up * 0.12f, new Vector3(0.22f, 0.7f, 0.22f), by * Quaternion.Euler(0f, 0f, 90f)); break;
                    default: StiltParts.CrabPot(r, p, 0.42f, 35f * k, n * 7 + k); break;
                }
            }
            if (n % 3 == 1)
            {
                foreach (float a in new[] { 0.75f, 1.75f })
                    foreach (float c in new[] { -0.36f, 0.36f }) StiltParts.Bar(r, Mangrove, P(a, c, 0.4f), P(a, c, 1.65f), 0.045f);
                foreach (float c in new[] { -1f, 1f }) StiltParts.Slat(r, n % 2 == 0 ? Mat : StiltParts.GreyNipa, P(1.25f, 0f, 1.98f), P(1.25f, c * 0.72f, 1.52f), 1.5f, 0.05f, Vector3.up);
            }
            StiltParts.Line(r, P(length * 0.46f, 0f, 0.95f), laid.In(at - market.front * (side * 0.85f) + market.Across * (length * 0.4f), StiltQuarter.MarketLevel), 0.12f, 0.03f, 3);
            yield return laid;
        }
    }

    IEnumerable<Laid> Overhead()
    {
        var lane = plan.Way(StiltQuarter.Needle);
        string[] cloths = { Tannin, CityLooks.OldLimewash, CityLooks.Madder, Tannin };
        int n = 0;
        for (float s = 7.4f; s < lane.Length - 3f; s += 3.3f, n++)
        {
            var (at, along, level) = lane.At(s);
            var side = new Vector2(-along.y, along.x);
            var laid = new Laid("cloth line", at, 800 + n);
            float high = level + 2.95f + 0.35f * U(800, n, 5371), slant = 1.1f * (U(800, n, 5373) - 0.5f);
            Vector3 a = laid.In(at - side * 2.5f - along * slant, high), b = laid.In(at + side * 2.5f + along * slant, high + 0.12f);
            if (n % 3 == 2) StiltParts.Netted(laid.recipe, a, b, 0.75f, 0.3f, n);
            else
            {
                StiltParts.Line(laid.recipe, a, b, 0.16f);
                for (int k = 0; k < 3; k++)
                {
                    if (U(810 + n, k, 5375) < 0.16f) continue;
                    float t0 = 0.12f + 0.27f * k, t1 = t0 + 0.23f;
                    var lower = Vector3.down * (0.64f * t0 * (1f - t0));
                    StiltParts.Hung(laid.recipe, Vector3.Lerp(a, b, t0) + lower, Vector3.Lerp(a, b, t1) + lower, 0.5f + 0.38f * U(810 + n, k, 5377), cloths[(n + k) % 4], n * 5 + k, 0.02f, 3);
                }
            }
            yield return laid;
            if (n % 2 != 1) continue;
            var hung = new Laid("lane lamp", at, 850 + n);
            StiltParts.Line(hung.recipe, hung.In(at - side * 2.2f + along * 1.3f, high - 0.1f), hung.In(at + side * 2.2f + along * 1.3f, high - 0.05f), 0.1f);
            StiltParts.Lamp(hung.recipe, hung.In(at + along * 1.3f + side * 0.42f, high - 0.18f), 0.32f, 850 + n);
            yield return hung;
        }
        var walk = plan.Way(StiltQuarter.LongWalk);
        for (int k = 0; k < 4; k++)
        {
            var (at, along, level) = walk.At(8.5f + 3.5f * k);
            var side = new Vector2(-along.y, along.x);
            var laid = new Laid("banner line", at, 870 + k);
            Vector3 a = laid.In(at - side * 4.6f, level + 5.3f), b = laid.In(at + side * 4.6f, level + 5.1f);
            StiltParts.Line(laid.recipe, a, b, 0.5f, 0.04f, 10);
            for (int j = 0; j < 9; j++)
            {
                float t = (j + 0.7f) / 9.4f;
                var p = Vector3.Lerp(a, b, t) + Vector3.down * (2f * t * (1f - t));
                StiltParts.Slat(laid.recipe, (j + k) % 3 == 0 ? CityLooks.Madder : Tannin, p, p + Vector3.down * (0.55f + 0.2f * U(870 + k, j, 5379)), 0.42f, 0.03f, new Vector3(along.x, 0f, along.y));
            }
            yield return laid;
        }
    }

    IEnumerable<Laid> Edges()
    {
        int n = 0;
        foreach (var name in new[] { StiltQuarter.LampRing, StiltQuarter.Kettle, StiltQuarter.NetLane, StiltQuarter.CrabLane, StiltQuarter.TideWalk, StiltQuarter.ShellWalk, StiltQuarter.WorksWalk, StiltQuarter.DuckLane, StiltQuarter.GardenWalk })
        {
            var w = plan.Way(name);
            foreach (var (_, s, side, at, o, level) in Edge(w, 4.6f, 2.4f, 0.16f))
            {
                n++;
                var along = new Vector2(-o.y, o.x);
                Vector2 a = at - along * 1.9f, b = at + along * 1.9f;
                bool shut = false;
                foreach (var p in new[] { a, at, b }) shut |= ByADoor(p, 1.6f) || InABuilding(p + o * 0.7f, 0.5f) || OnAWay(p, 0.5f, w) || OnAWay(p + o * 1.2f, 0.2f, w);
                if (shut) continue;
                var laid = new Laid("ring edge", at, 900 + n);
                var r = laid.recipe;
                Vector3 pa = laid.In(a, level), pb = laid.In(b, level);
                float pick = U(900 + n, 1, 5381);
                if (Kept(at + o)) continue;
                if (name is StiltQuarter.TideWalk or StiltQuarter.ShellWalk or StiltQuarter.DuckLane || name == StiltQuarter.GardenWalk && n % 3 != 0)
                {
                    StiltParts.Rail(r, pa, pb, 0.95f, n);
                    yield return laid;
                    continue;
                }
                if (pick < 0.3f || name == StiltQuarter.NetLane && pick < 0.75f)
                {
                    foreach (var p in new[] { pa, pb }) KitParts.Post(r, StiltParts.GreyPole, p - Vector3.up * 0.3f, 2.45f, 0.13f);
                    StiltParts.Bar(r, StiltParts.GreyPole, pa + Vector3.up * 2f, pb + Vector3.up * 2.08f, 0.09f);
                    StiltParts.Netted(r, pa + Vector3.up * 2f, pb + Vector3.up * 2.05f, 1.35f, 0.12f, n);
                }
                else if (pick < 0.5f)
                {
                    foreach (var p in new[] { pa, pb }) KitParts.Post(r, StiltParts.GreyPole, p - Vector3.up * 0.3f, 2.3f, 0.12f);
                    StiltParts.Bar(r, StiltParts.GreyPole, pa + Vector3.up * 1.92f, pb + Vector3.up * 1.92f, 0.08f);
                    for (int k = 0; k < 3; k++) StiltParts.Hung(r, Vector3.Lerp(pa, pb, 0.06f + 0.31f * k) + Vector3.up * 1.9f, Vector3.Lerp(pa, pb, 0.32f + 0.31f * k) + Vector3.up * 1.9f, 1f + 0.35f * U(n, k, 5383), new[] { Tannin, CityLooks.Madder, CityLooks.OldLimewash }[(n + k) % 3], n + k, 0.03f, 4);
                }
                else if (pick < 0.72f)
                {
                    foreach (var p in new[] { pa, pb }) KitParts.Post(r, StiltParts.GreyPole, p - Vector3.up * 0.3f, 1.95f, 0.12f);
                    foreach (float y in new[] { 0.95f, 1.6f }) StiltParts.Bar(r, StiltParts.GreyPole, pa + Vector3.up * y, pb + Vector3.up * y, 0.06f);
                    for (int k = 0; k < 8; k++) StiltParts.Fish(r, Vector3.Lerp(pa, pb, 0.08f + 0.12f * k) + Vector3.up * (k % 2 == 0 ? 1.58f : 0.93f), 0.38f + 0.16f * U(n, k, 5385), Bearing(o) + 30f * U(n, k, 5387), U(n, k, 5389) < 0.4f ? CityLooks.Smoked : CityLooks.Stockfish);
                }
                else if (pick < 0.88f) StiltParts.Rail(r, pa, pb, 0.9f, n);
                else
                {
                    r.Begin(KitPart.Plank, StiltParts.Pale);
                    StiltParts.Slat(r, StiltParts.Pale, Vector3.Lerp(pa, pb, 0.2f) + Vector3.up * 0.44f, Vector3.Lerp(pa, pb, 0.8f) + Vector3.up * 0.44f, 0.42f, 0.08f, Vector3.up);
                    foreach (float t in new[] { 0.28f, 0.72f }) r.Add(SolidShape.Box, Mangrove, Vector3.Lerp(pa, pb, t) + Vector3.up * 0.2f, new Vector3(0.34f, 0.4f, 0.14f), Quaternion.Euler(0f, Bearing(along), 0f));
                    StiltParts.CrabPot(r, Vector3.Lerp(pa, pb, 0.95f), 0.6f, 20f, n);
                }
                yield return laid;
            }
        }
    }

    IEnumerable<Laid> Doors()
    {
        int n = 0;
        foreach (var (b, _, _) in plan.buildings)
        {
            n++;
            if (b.kit != StiltQuarterKit.House) continue;
            float hand = U(n, 1, 5391) < 0.5f ? -1f : 1f;
            var at = b.at + b.front * (b.deep * 0.5f - (StiltQuarterKit.Tall(b) ? StiltQuarterKit.StepRun : 0f) - 0.75f) + b.Across * (hand * (b.wide * 0.5f - 0.6f));
            var laid = new Laid("porch things", at, 1000 + n);
            var r = laid.recipe;
            string use = b.household.use;
            Vector3 P(float across, float in_) => laid.In(at - b.Across * (hand * across) - b.front * in_, b.floor);
            if (use.Contains("net") || use == "fisher")
            {
                r.Add(SolidShape.Dome, Tannin, P(0.15f, 0.1f) + Vector3.up * 0.17f, new Vector3(0.95f, 0.36f, 0.8f), Quaternion.identity);
                for (int k = 0; k < 4; k++) r.Add(SolidShape.Round, k % 2 == 0 ? Shell : StiltParts.Pale, P(-0.05f + 0.13f * k, 0.12f * (k % 3)) + Vector3.up * 0.33f, new Vector3(0.12f, 0.1f, 0.12f), Quaternion.Euler(30f * k, 0f, 0f));
            }
            else if (use.Contains("pot") || use.Contains("smoker"))
                for (int k = 0; k < 3; k++) StiltParts.CrabPot(r, P(k == 2 ? 0.3f : 0.65f * k, 0f) + Vector3.up * (k == 2 ? 0.4f : 0f), 0.64f, 33f * k, n + k);
            else if (use.Contains("candle") || use.Contains("hive") || use.Contains("lamp"))
                for (int k = 0; k < 3; k++) StiltParts.Jar(r, P(0.48f * k, 0.12f * (k % 2)), 0.4f, 0.55f, k == 1 ? CityLooks.OldPlank : Wax, Black, n + k);
            else if (use.Contains("canoe") || use.Contains("driver") || use.Contains("cutter") || use.Contains("carver"))
                for (int k = 0; k < 4; k++) StiltParts.Bar(r, k % 2 == 0 ? Mangrove : Black, P(-0.05f + 0.06f * (k % 2), 0.12f * k) + Vector3.up * (0.05f + 0.09f * (k % 2)), P(1.05f + 0.25f * U(n, k, 5393), 0.12f * k) + Vector3.up * (0.05f + 0.09f * (k % 2)), 0.09f);
            else
            {
                StiltParts.Basket(r, P(0f, 0f), 0.62f, 0.44f, new[] { CityLooks.Madder, Shell, Tannin }[n % 3], n);
                StiltParts.Basket(r, P(0.6f, 0.15f), 0.46f, 0.3f, null, n + 1);
            }
            if (!StiltQuarterKit.SideOn(b))
            {
                float eaves = b.floor + b.eaves + 0.45f;
                var inner = b.at + b.front * (b.deep * 0.5f - (StiltQuarterKit.Tall(b) ? StiltQuarterKit.StepRun : 0f) - 0.5f);
                if (U(n, 5, 5395) < 0.55f)
                    for (int k = 0; k < 5; k++) StiltParts.Slat(r, k % 2 == 0 ? Mat : CityLooks.Smoked, laid.In(inner + b.Across * (-0.8f + 0.4f * k), eaves - 0.45f), laid.In(inner + b.Across * (-0.8f + 0.4f * k), eaves - 0.45f - 0.3f - 0.14f * U(n, k, 5397)), 0.13f, 0.08f, Vector3.right);
            }
            yield return laid;
        }
    }

    IEnumerable<Laid> Gangplanks()
    {
        foreach (var (b, way, _) in plan.buildings)
        {
            if (b.kit != StiltQuarterKit.Raft) continue;
            var lane = plan.Way(way);
            var door = b.at + b.front * (b.deep * 0.5f) + b.Across * ((b.mirrored ? -1f : 1f) * StiltQuarterKit.RaftDoor(b));
            lane.Nearest(door, out float s);
            Vector2 from = door + b.front * (StiltQuarter.RaftOff + 0.35f), to = door - b.front * 0.75f;
            var laid = new Laid("gangplank", door, 1050 + (int)(s * 3f));
            Vector3 a = laid.In(from, lane.At(s).level + 0.05f), c = laid.In(to, b.floor + 0.04f), across = new Vector3(b.Across.x, 0f, b.Across.y);
            foreach (float k in new[] { -0.17f, 0.17f }) StiltParts.Slat(laid.recipe, StiltParts.Pale, a + across * k, c + across * k, 0.32f, 0.06f, Vector3.up);
            for (int k = 1; k < 7; k++) StiltParts.Slat(laid.recipe, StiltParts.GreyPole, Vector3.Lerp(a, c, k / 7f) - across * 0.34f + Vector3.up * 0.045f, Vector3.Lerp(a, c, k / 7f) + across * 0.34f + Vector3.up * 0.045f, 0.06f, 0.04f, Vector3.up);
            yield return laid;
        }
    }

    IEnumerable<Laid> Flats()
    {
        int n = 0;
        foreach (var (x, z, turn, reach) in new[] { (152f, 190f, 30f, 6f), (322f, 196f, 200f, 5.5f), (262f, 238f, 150f, 5f), (181f, 252f, 80f, 5f), (326f, 172f, 330f, 4.5f) })
        {
            n++;
            var at = new Vector2(x, z);
            var laid = new Laid("fish weir", at, 1100 + n);
            foreach (float s in new[] { -1f, 1f })
                for (int k = 0; k < 16; k++)
                {
                    float a = (turn + s * 33f) * Mathf.Deg2Rad;
                    var p = at + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * (0.35f + reach * k / 15f);
                    if (OnAWay(p, 0.3f) || InABuilding(p, 0.3f)) continue;
                    float g = Mud(p.x, p.y);
                    KitParts.Post(laid.recipe, k % 4 == 0 ? Mangrove : Black, laid.In(p, g - 0.3f), 0.3f + 0.55f - g + 0.4f * U(n, k + (s > 0f ? 40 : 0), 5401), 0.08f);
                }
            yield return laid;
        }
        foreach (var (x, z, turn) in new[] { (205f, 199f, 40f), (188f, 172f, 200f), (246f, 172f, 120f), (270f, 212f, 310f), (168f, 130f, 100f), (320f, 144f, 250f), (216f, 246f, 20f), (252f, 206f, 80f), (178f, 214f, 160f) })
        {
            n++;
            var p = new Vector2(x, z);
            float g = Mud(p.x, p.y);
            if (g < plan.Water - 0.28f || InABuilding(p, 0.2f) || OnAWay(p, 0.1f)) continue;
            var laid = new Laid("heron", p, 1200 + n);
            StiltParts.Heron(laid.recipe, laid.In(p, g), 1.15f, turn, n % 3 == 0 ? CityLooks.Dulled : Shell);
            yield return laid;
        }
        if (plan.Water > -0.5f) yield break;
        foreach (var (x, z, turn) in new[] { (226f, 196.5f, 60f), (244f, 210.5f, 200f), (206f, 180f, 120f), (201f, 169f, 20f), (230f, 141.5f, 90f), (192f, 184f, 250f), (260f, 200f, 160f), (212f, 215f, 40f), (305f, 204f, 70f) })
        {
            n++;
            var at = new Vector2(x, z);
            if (InABuilding(at, 0.4f) || Mud(x, z) < plan.Water + 0.03f) continue;
            var laid = new Laid("pickers' things", at, 1300 + n);
            var r = laid.recipe;
            var by = Quaternion.Euler(0f, turn, 0f);
            float g = Mud(x, z) + 0.05f;
            Vector3 P(float a, float b, float y) => new Vector3(0f, g + y + Datum, 0f) + by * new Vector3(b, 0f, a);
            StiltParts.Slat(r, StiltParts.Pale, P(-0.9f, 0f, 0.02f), P(0.75f, 0f, 0.02f), 0.55f, 0.05f, Vector3.up);
            StiltParts.Slat(r, StiltParts.Pale, P(0.75f, 0f, 0.02f), P(1.1f, 0f, 0.3f), 0.55f, 0.05f, Vector3.up);
            StiltParts.Basket(r, P(-0.3f, 0f, 0.05f), 0.52f, 0.34f, Shell, n);
            StiltParts.Basket(r, P(-1.4f, 0.9f, -0.04f), 0.44f, 0.3f, n % 2 == 0 ? Tannin : Shell, n + 1);
            StiltParts.Bar(r, Mangrove, P(0.3f, 0.75f, 0f), P(-1.2f, 0.62f, 0.08f), 0.045f);
            for (int k = 0; k < 5; k++) StiltParts.Bar(r, Mangrove, P(0.3f, 0.55f + 0.1f * k, 0.02f), P(0.52f, 0.55f + 0.1f * k, -0.02f), 0.025f);
            for (int k = 0; k < 14; k++)
            {
                float s = 0.62f * k;
                r.Add(SolidShape.Box, Black, P(1.6f + s, 0.13f * (k % 2 * 2 - 1) + 0.3f * Mathf.Sin(s), 0.0f) + Vector3.up * (Mud(x + (by * new Vector3(0f, 0f, 1.6f + s)).x, z + (by * new Vector3(0f, 0f, 1.6f + s)).z) + 0.012f - g), new Vector3(0.13f, 0.02f, 0.27f), by);
            }
            yield return laid;
        }
    }
}
