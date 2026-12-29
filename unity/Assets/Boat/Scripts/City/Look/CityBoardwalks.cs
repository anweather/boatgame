using System.Collections.Generic;
using UnityEngine;

// The walks of boards a great city lays where its streets are low and wet (#1790, brief 503; CityFloors says where): bays of about Bay metres, each level from post to post whatever the ground does under it, its planks across the way on two bearers, its posts down into the mud; where the next bay lies higher or lower a short flight of steps between, no riser over Riser, and one step from its end onto the worn ground. A bay keeps the level of the one before while the ground lets it, so a walk is long level stretches and not a stair. Each bay is a kit recipe, its solids what the feet stand on.
public static class CityBoardwalks
{
    public const string Name = "boards on posts";
    public const float Bay = 3.4f, Over = 0.2f, OverTheSea = 0.7f, Keeps = 0.55f, Meets = 0.9f, Same = 0.12f, Riser = 0.2f, Tread = 0.32f, WideMost = 3.4f, Plank = 0.27f, PlankThick = 0.06f, Bearer = 0.14f, PostThick = 0.18f, Into = 0.5f, Laps = 0.12f, Solid = 0.24f;

    public sealed class Laid
    {
        public int bays, steps;
        public float metres, highest;
        public readonly List<(Vector2 from, Vector2 to, float half, float y)> decks = new();
        public readonly List<(Vector2 from, Vector2 to, float half, float y)> treads = new();

        public string Said() => string.Format(System.Globalization.CultureInfo.InvariantCulture, "boardwalks: {0} bays, {1:0} m, {2} steps, the highest {3:0.0} m over the ground", bays, metres, steps, highest);
    }

    public static Laid Lay(CityPlan plan, CityBlocks blocks, CityUnderfoot underfoot, System.Func<Vector2, float> ground, float sea)
    {
        var laid = new Laid();
        if (!CityFloors.Earthen(plan)) return laid;
        var kit = CityThemes.KitOf(plan.theme);
        foreach (var s in plan.streets)
            foreach (var run in CityFloors.Runs(plan, s, ground))
                if (run.floor == CityFloor.Boards) Walk(laid, kit, blocks, underfoot, run.line, Mathf.Min(WideMost, Mathf.Max(0.8f, s.way.halfWidth) * 2f), ground, sea);
        if (plan.boarded)
            foreach (var a in plan.areas) Place(laid, kit, blocks, underfoot, a, ground, sea);
        return laid;
    }

    public const float StripGap = 0.02f, PastTheEdge = 0.12f;

    public static bool OnBoards(CityPlan plan, Vector2 p) => plan.areas.Exists(a => a.radius > 0f && a.Off(p) < 0f && !(a.form?.InTheWater(p) ?? false)) || plan.streets.Exists(s => s.way.Nearest(p, out _) < s.way.halfWidth);

    static void Place(Laid laid, KitCity kit, CityBlocks blocks, CityUnderfoot underfoot, CityArea a, System.Func<Vector2, float> ground, float sea)
    {
        float round = a.radius > 0f ? a.radius : a.depth * 0.5f;
        if (round < 1f || ground(a.at) > sea + OverTheSea) return;
        if (a.form != null)
        {
            Shaped(laid, kit, blocks, underfoot, a.form, ground, sea);
            return;
        }
        var front = a.front.sqrMagnitude > 1e-6f ? a.front.normalized : Vector2.up;
        var side = new Vector2(front.y, -front.x);
        int strips = Mathf.CeilToInt(round * 2f / WideMost);
        float wide = round * 2f / strips;
        for (int k = 0; k < strips; k++)
        {
            float v = -round + wide * (k + 0.5f), inner = Mathf.Max(0f, Mathf.Abs(v) - wide * 0.5f), half = a.radius > 0f ? Mathf.Sqrt(round * round - inner * inner) : a.width * 0.5f;
            if (half < 1.2f) continue;
            Vector2 from = a.at + front * v - side * half, to = a.at + front * v + side * half;
            Walk(laid, kit, blocks, underfoot, new List<Vector3> { new(from.x, 0f, from.y), new(to.x, 0f, to.y) }, wide - StripGap, ground, sea);
        }
    }

    static void Shaped(Laid laid, KitCity kit, CityBlocks blocks, CityUnderfoot underfoot, SquareForm f, System.Func<Vector2, float> ground, float sea)
    {
        float half = f.Reach(f.axis), far = f.Reach(-f.axis), whole = half + far;
        int strips = Mathf.CeilToInt(whole / WideMost);
        float wide = whole / strips;
        for (int k = 0; k < strips; k++)
        {
            var mid = f.at + f.axis * (-far + wide * (k + 0.5f));
            Vector2? from = null;
            for (float x = -f.Widest; x <= f.Widest + 0.5f; x += 0.25f)
            {
                var p = mid + f.Across * x;
                bool on = Holds(f, p, wide);
                if (on) from ??= p;
                if (on || from == null) continue;
                var to = mid + f.Across * (x - 0.25f);
                Vector2 start = ToTheEdge(f, from.Value, -f.Across, wide), end = ToTheEdge(f, to, f.Across, wide);
                if ((end - start).magnitude > 1.2f) Walk(laid, kit, blocks, underfoot, new List<Vector3> { new(start.x, 0f, start.y), new(end.x, 0f, end.y) }, wide - StripGap, ground, sea);
                from = null;
            }
        }
    }

    static bool Holds(SquareForm f, Vector2 p, float wide)
    {
        bool any = false;
        for (int k = -2; k <= 2; k++)
        {
            var at = p + f.axis * (wide * 0.24f * k);
            any |= f.Off(at) < 0f && !f.InTheWater(at);
        }
        return any;
    }

    static Vector2 ToTheEdge(SquareForm f, Vector2 inside, Vector2 way, float wide)
    {
        float on = 0f, off = 0.25f;
        for (int k = 0; k < 5; k++)
        {
            float mid = (on + off) * 0.5f;
            if (Holds(f, inside + way * mid, wide)) on = mid;
            else off = mid;
        }
        return inside + way * (on + PastTheEdge);
    }

    static List<Vector2> Paced(List<Vector3> line)
    {
        float all = 0f;
        for (int k = 1; k < line.Count; k++) all += Flat(line[k] - line[k - 1]).magnitude;
        int bays = Mathf.Max(1, Mathf.RoundToInt(all / Bay)), at = 1;
        var paced = new List<Vector2> { Flat(line[0]) };
        float gone = 0f;
        for (int b = 1; b <= bays; b++)
        {
            float want = all * b / bays;
            while (at < line.Count - 1 && gone + Flat(line[at] - line[at - 1]).magnitude < want)
            {
                gone += Flat(line[at] - line[at - 1]).magnitude;
                at++;
            }
            float run = Flat(line[at] - line[at - 1]).magnitude;
            paced.Add(Vector2.Lerp(Flat(line[at - 1]), Flat(line[at]), run > 1e-4f ? (want - gone) / run : 1f));
        }
        return paced;
    }

    static Vector2 Flat(Vector3 p) => new(p.x, p.z);

    static void Walk(Laid laid, KitCity kit, CityBlocks blocks, CityUnderfoot underfoot, List<Vector3> line, float wide, System.Func<Vector2, float> ground, float sea)
    {
        var at = Paced(line);
        int n = at.Count - 1;
        var needs = new float[n];
        for (int k = 0; k < n; k++)
        {
            Vector2 way = (at[k + 1] - at[k]).normalized, side = new Vector2(way.y, -way.x) * (wide * 0.5f);
            float most = float.MinValue;
            for (int t = 0; t <= 4; t++)
                for (int x = -1; x <= 1; x++) most = Mathf.Max(most, ground(Vector2.Lerp(at[k], at[k + 1], t * 0.25f) + side * x));
            needs[k] = Mathf.Max(most + Over, sea + OverTheSea);
            for (int t = 0; t <= 4; t++)
                if (underfoot.On(Vector2.Lerp(at[k], at[k + 1], t * 0.25f), out float crossed) && crossed > needs[k] && crossed - needs[k] < Meets) needs[k] = crossed;
        }
        var levels = new float[n];
        for (int k = 0; k < n; k++)
        {
            levels[k] = needs[k];
            if (k > 0 && levels[k - 1] >= needs[k] - 0.02f && levels[k - 1] - needs[k] < Keeps) levels[k] = levels[k - 1];
        }
        for (int k = 0; k < n; k++) Stand(laid, kit, blocks, underfoot, at[k], at[k + 1], wide, levels[k], k == 0 ? ground(at[0]) : levels[k - 1], k == n - 1 ? ground(at[n]) : levels[k + 1], ground);
    }

    static void Stand(Laid laid, KitCity kit, CityBlocks blocks, CityUnderfoot underfoot, Vector2 a, Vector2 b, float wide, float y, float before, float after, System.Func<Vector2, float> ground)
    {
        float run = (b - a).magnitude;
        if (run < 0.4f) return;
        Vector2 way = (b - a) / run, side = new(way.y, -way.x);
        float low = float.MaxValue;
        foreach (float t in new[] { 0f, 0.5f, 1f })
            foreach (float x in new[] { -0.5f, 0.5f }) low = Mathf.Min(low, ground(a + way * (run * t) + side * (wide * x)));
        float foot = low - Into;
        int seed = Mathf.FloorToInt(Seeded.Unit(5031, Mathf.RoundToInt(a.x * 4f), Mathf.RoundToInt(a.y * 4f)) * 1e6f);
        var r = Made(kit, run, wide, y - foot, before - y, after - y, seed, (x, z) => underfoot.On(a + way * z + side * (x - wide * 0.5f), out float known) && Mathf.Abs(known - y) < Same, out var solid);
        var corner = a - side * (wide * 0.5f);
        blocks.kits.Add(new CityBlocks.Laid(r, new Vector3(corner.x, foot, corner.y), CityBlocks.Facing(-way), false));
        blocks.held[blocks.kits.Count - 1] = solid;
        laid.bays++;
        laid.metres += run;
        laid.highest = Mathf.Max(laid.highest, y - low);
        laid.decks.Add((a, b, wide * 0.5f, y));
        underfoot.Add(a, b, wide * 0.5f, y);
        int rises = solid.Count - 1;
        laid.steps += rises;
        for (int k = 1; k <= rises; k++)
        {
            var c = solid[k];
            var mid = a + way * c.centre.z;
            laid.treads.Add((mid - way * (c.size.z * 0.5f), mid + way * (c.size.z * 0.5f), wide * 0.5f, foot + c.centre.y + c.size.y * 0.5f));
            underfoot.Add(laid.treads[^1].from, laid.treads[^1].to, wide * 0.5f, laid.treads[^1].y);
        }
    }

    static KitRecipe Made(KitCity kit, float run, float wide, float high, float before, float after, int seed, System.Func<float, float, bool> covered, out List<(Vector3 centre, Vector3 size, Quaternion turn)> solid)
    {
        var looks = kit.earthwork;
        string post = looks.boarded ?? CityLooks.Log;
        var r = new KitRecipe(kit.id, Name, BuildingRole.Street, false, wide, run, seed) { Bones = BoneForm.Plain };
        float U(int k) => Seeded.Unit(seed, 50300 + k);
        solid = new List<(Vector3, Vector3, Quaternion)> { (new Vector3(wide * 0.5f, high - Solid * 0.5f, run * 0.5f), new Vector3(wide, Solid, run + Laps * 2f), Quaternion.identity) };
        r.Begin(KitPart.Decking, looks.stone);
        r.Plain(SolidShape.Box, looks.old, new Vector3(wide * 0.5f, high - PlankThick * 0.5f, run * 0.5f), new Vector3(wide, PlankThick, run + Laps), Quaternion.identity);
        r.block.Add(new KitSolid(SolidShape.Box, looks.old, -1, new Vector3(wide * 0.5f, high - 0.1f, run * 0.5f), new Vector3(wide, 0.2f, run), Quaternion.identity, 0, 0f, BoneForm.Plain));
        r.Fine();
        int planks = Mathf.Max(2, Mathf.RoundToInt((run + Laps) / Plank));
        float each = (run + Laps) / planks;
        for (int k = 0; k < planks; k++)
        {
            var (x0, x1) = Bare(covered, wide, -Laps * 0.5f + k * each, each);
            if (x1 <= x0) continue;
            float past = 0.06f * U(k), short_ = 0.06f * U(k + 60);
            string look = U(k + 120) < 0.5f ? looks.old : U(k + 120) < 0.6f ? looks.mossed : looks.stone;
            r.Add(SolidShape.Box, look, new Vector3((x0 + x1 + past - short_) * 0.5f, high - PlankThick * 0.5f + 0.008f * (U(k + 180) - 0.7f), -Laps * 0.5f + (k + 0.5f) * each), new Vector3(x1 - x0 + past + short_ - 0.06f, PlankThick, each - 0.018f), Quaternion.Euler(0f, 1.1f * (U(k + 240) - 0.5f), 0f));
        }
        r.FineTo();
        foreach (float x in new[] { wide * 0.14f, wide * 0.86f })
        {
            r.Add(SolidShape.Box, looks.stone, new Vector3(x, high - PlankThick - Bearer * 0.5f, run * 0.5f), new Vector3(0.12f, Bearer, run + Laps), Quaternion.identity);
            float head = high - PlankThick + (U(x > wide * 0.5f ? 301 : 302) < 0.22f ? 0.75f : 0f), out_ = head > high ? x < wide * 0.5f ? -0.02f : wide + 0.02f : x;
            r.Add(SolidShape.Round, post, new Vector3(out_, head * 0.5f, 0.1f), new Vector3(PostThick, head, PostThick), Quaternion.identity);
        }
        Steps(r, looks, wide, high, before, 0f, 1f, solid);
        Steps(r, looks, wide, high, after, run, -1f, solid);
        r.Shut("a walk of boards: walked on, not entered");
        return r;
    }

    const int AcrossAPlank = 12;

    static (float from, float to) Bare(System.Func<float, float, bool> covered, float wide, float z, float each)
    {
        float from = wide, to = 0f;
        for (int i = 0; i <= AcrossAPlank; i++)
        {
            float x = wide * i / AcrossAPlank;
            if (covered(x, z + each * 0.1f) && covered(x, z + each * 0.5f) && covered(x, z + each * 0.9f)) continue;
            from = Mathf.Min(from, x - wide / AcrossAPlank);
            to = Mathf.Max(to, x + wide / AcrossAPlank);
        }
        return (Mathf.Max(0f, from), Mathf.Min(wide, to));
    }

    static void Steps(KitRecipe r, EarthworkLooks looks, float wide, float high, float rise, float end, float into, List<(Vector3 centre, Vector3 size, Quaternion turn)> solid)
    {
        if (rise <= Riser + 0.02f) return;
        int n = Mathf.CeilToInt(rise / Riser) - 1;
        float up = rise / (n + 1);
        for (int k = 1; k <= n; k++)
        {
            float z = end + into * Tread * (n - k + 0.5f), top = high + up * k;
            r.Add(SolidShape.Box, looks.old, new Vector3(wide * 0.5f, top - PlankThick * 0.5f, z), new Vector3(wide - 0.1f, PlankThick, Tread + 0.03f), Quaternion.identity);
            r.Add(SolidShape.Box, looks.stone, new Vector3(wide * 0.5f, top - PlankThick - up * 0.5f, z - into * -Tread * 0.45f), new Vector3(wide - 0.2f, up, 0.05f), Quaternion.identity);
            solid.Add((new Vector3(wide * 0.5f, top - up * 0.5f, z), new Vector3(wide, up, Tread), Quaternion.identity));
        }
    }
}
