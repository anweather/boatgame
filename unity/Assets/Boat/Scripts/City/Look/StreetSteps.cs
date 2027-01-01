using System.Collections.Generic;
using UnityEngine;

// The steps of a street too steep to walk as a slope (#1783, brief 491: "a lane gets a stair where it would be steeper than 1 in 4"): where a street's line climbs more than StreetGrades.StepsFrom over Shortest metres or more it is laid in steps across its whole width, each a Riser high and as deep as the climb makes it, of slabs of the city's own coping stone (EarthworkLooks), worn as the paving there. Their tops follow the line, and the same steps are held as plain solids (Underfoot), so the feet climb what is drawn. Where a street with no steps lies over ground too coarse to follow it, a plain sloping solid carries the feet at its line (Ramps). Drawn as kit recipes of about Stretch metres.
public sealed class StreetSteps
{
    public const string Name = "street steps";
    public const float Riser = 0.16f, TallestRiser = 0.24f, LeastTread = 0.2f, Stretch = 3f, Shortest = 1.2f, Thick = 0.34f, Over = 0.04f, SlabWide = 1.3f, Inside = 0.06f, Under = 0.02f, Solid = 0.5f, Hangs = 0.12f, RampMost = 14f, RampTurns = 0.9995f, RampLaps = 0.15f;
    public const int SeedFrom = 492;
    const float QuayAge = 0.5f;

    public int steps, flights;
    bool worn;
    CityPlan plan;
    System.Func<Vector2, float> stands;
    public int footSteps;
    public const float FootTread = 0.32f, FootRise = 0.2f, FootLooks = 0.3f, FootMost = 2f, LandingEvery = 1.5f, Landing = 1.1f, LandingRise = 0.95f, WideOnEarth = 0.66f, WideLeast = 2.2f, RailHigh = 0.85f, PostThick = 0.13f, PostEvery = 2.6f, RopeHangs = 0.12f, RopeThick = 0.04f;
    public float metres, steepest;
    public readonly List<(Vector3 centre, Vector3 size, Quaternion turn)> ramps = new();
    readonly List<(Vector3 low, Vector3 high, float half)> walked = new();

    public static StreetSteps Lay(CityPlan plan, CityBlocks blocks, System.Func<Vector2, float> stands = null)
    {
        var laid = new StreetSteps();
        if (plan.theme.afloat || plan.lashed) return laid;
        var city = CityThemes.KitOf(plan.theme);
        var upkeep = new StreetUpkeep(plan);
        var looks = city?.earthwork ?? EarthworkLooks.Plain;
        laid.worn = CityFloors.Earthen(plan);
        laid.plan = plan;
        laid.stands = CityFloors.On ? stands : null;
        if (laid.worn) looks = looks.OnEarth();
        foreach (var s in plan.streets)
            if (s.level && s.way.points.Count > 1 && s.kind != CityStreetKind.Bridge && s.kind != CityStreetKind.Walkway) laid.Along(s, blocks, city?.id, looks, upkeep);
        if (laid.stands != null && (plan.wornEdges || plan.boarded)) laid.OffTheQuay(blocks, city?.id, looks);
        return laid;
    }

    void OffTheQuay(CityBlocks blocks, string kit, EarthworkLooks looks)
    {
        var (from, to) = CityPaving.QuayLine(plan);
        var bare = stands;
        if (plan.boarded) stands = p => Mathf.Max(bare(p), BoardsAt(p));
        var up = (to - from).normalized;
        float top = CityPaving.QuayDeck(0f);
        Vector2 at = from, side = new(up.y, -up.x);
        while ((to - at).magnitude > CityPaving.QuayWide && stands(at - up * FootLooks) > top) at += up * FootLooks;
        Foot(blocks, kit, looks, new EarthworkWear(QuayAge, 1f), at, up, side, CityPaving.QuayWide, top, SeedFrom);
        stands = bare;
    }

    float BoardsAt(Vector2 p)
    {
        float most = float.NegativeInfinity;
        foreach (var s in plan.streets)
            if (s.way.points.Count > 1 && s.way.Nearest(p, out float y) <= s.way.halfWidth) most = Mathf.Max(most, y);
        return most;
    }

    public void Underfoot(CityUnderfoot under)
    {
        foreach (var (low, high, half) in walked) under.Add(new Vector2(low.x, low.z), new Vector2(high.x, high.z), half, low.y, high.y);
    }

    public void Ramps(CityPlan plan, System.Func<Vector2, float> ground)
    {
        if (plan.theme.afloat || plan.lashed || CityFloors.On) return;
        foreach (var s in plan.streets)
        {
            if (!s.level || s.kind == CityStreetKind.Bridge || s.kind == CityStreetKind.Walkway) continue;
            var pts = s.way.points;
            for (int k = 1; k < pts.Count; k++)
            {
                if (Climbs(pts, k) != 0 || !Hung(pts[k - 1], pts[k], s.way.halfWidth, ground)) continue;
                int from = k - 1;
                while (k + 1 < pts.Count && Climbs(pts, k + 1) == 0 && Straight(pts, from, k + 1) && Hung(pts[k], pts[k + 1], s.way.halfWidth, ground)) k++;
                Ramp(pts[from], pts[k], s.way.halfWidth);
            }
        }
    }

    static bool Straight(List<Vector3> pts, int from, int to)
    {
        var way = (pts[to] - pts[from]).normalized;
        return (pts[to] - pts[from]).magnitude < RampMost && Vector3.Dot((pts[from + 1] - pts[from]).normalized, way) > RampTurns && Vector3.Dot((pts[to] - pts[to - 1]).normalized, way) > RampTurns;
    }

    static bool Hung(Vector3 a, Vector3 b, float half, System.Func<Vector2, float> ground)
    {
        var side = new Vector2(b.z - a.z, a.x - b.x).normalized * (half * 0.8f);
        for (float t = 0f; t <= 1f; t += 0.5f)
        {
            var on = Vector3.Lerp(a, b, t);
            var p = new Vector2(on.x, on.z);
            if (on.y - Mathf.Min(ground(p), Mathf.Min(ground(p + side), ground(p - side))) > Hangs) return true;
        }
        return false;
    }

    void Ramp(Vector3 a, Vector3 b, float half)
    {
        var way = b - a;
        if (new Vector2(way.x, way.z).sqrMagnitude < 1e-4f) return;
        var turn = Quaternion.LookRotation(way);
        ramps.Add(((a + b) * 0.5f - turn * Vector3.up * (Solid * 0.5f), new Vector3(half * 2f, Solid, way.magnitude + 2f * RampLaps), turn));
    }

    void Along(CityStreet s, CityBlocks blocks, string kit, EarthworkLooks looks, StreetUpkeep upkeep)
    {
        var pts = s.way.points;
        for (int k = 1; k < pts.Count;)
        {
            int from = k - 1, way = Climbs(pts, k);
            if (way == 0)
            {
                k++;
                continue;
            }
            while (k < pts.Count && Climbs(pts, k) == way) k++;
            var line = pts.GetRange(from, k - from);
            if (way < 0) line.Reverse();
            if (Run(line) >= Shortest) Flight(line, s, blocks, kit, looks, upkeep);
        }
    }

    static int Climbs(List<Vector3> pts, int k)
    {
        float run = new Vector2(pts[k].x - pts[k - 1].x, pts[k].z - pts[k - 1].z).magnitude, rise = pts[k].y - pts[k - 1].y;
        return run > 1e-3f && Mathf.Abs(rise) / run > StreetGrades.StepsFrom + 0.01f ? rise > 0f ? 1 : -1 : 0;
    }

    static float Run(List<Vector3> line)
    {
        float sum = 0f;
        for (int k = 1; k < line.Count; k++) sum += new Vector2(line[k].x - line[k - 1].x, line[k].z - line[k - 1].z).magnitude;
        return sum;
    }

    void Flight(List<Vector3> line, CityStreet s, CityBlocks blocks, string kit, EarthworkLooks looks, StreetUpkeep upkeep)
    {
        flights++;
        metres += Run(line);
        float climbed = 0f;
        for (int k = 1; k < line.Count; k++)
        {
            Vector2 a = new(line[k - 1].x, line[k - 1].z), b = new(line[k].x, line[k].z);
            float run = (b - a).magnitude, rise = line[k].y - line[k - 1].y;
            if (run < 0.05f) continue;
            steepest = Mathf.Max(steepest, rise / run);
            int count = Mathf.Max(1, Mathf.Min(Mathf.RoundToInt(rise / Riser), Mathf.Max(Mathf.FloorToInt(run / LeastTread), Mathf.CeilToInt(rise / TallestRiser))));
            var up = (b - a) / run;
            var (age, keep) = upkeep.At(s, (a + b) * 0.5f);
            var wear = new EarthworkWear(age, keep);
            bool hewn = HewnStairs.Is(plan, looks, s);
            float wide = s.way.halfWidth * 2f - (hewn ? 0f : Inside * 2f);
            bool onEarth = worn && !CityFloors.Flagged(plan, s);
            if (onEarth) wide = Mathf.Min(wide, Mathf.Max(WideLeast, wide * WideOnEarth));
            climbed += rise;
            var trod = hewn || s.rank != RoadRank.Major ? null : HillLooks.Of(plan);
            var treads = Treads(run, rise, ref count, onEarth && climbed > LandingEvery || trod != null && climbed > HillTreads.LandingEvery);
            if (treads[^1] > LeastTread * 3f) climbed = 0f;
            int seed = Mathf.FloorToInt(Seeded.Unit(SeedFrom, Mathf.RoundToInt(a.x * 4f), Mathf.RoundToInt(a.y * 4f)) * 1e6f);
            var side = new Vector2(up.y, -up.x);
            var corner = a - side * (wide * 0.5f);
            var made = hewn ? Hewn(kit, looks, wide, rise, treads, HewnStairs.Of(s), seed, onEarth, a, b) : trod != null ? Trodden(kit, looks, trod, wide, rise, treads, seed, a) : Made(kit, looks, wide, rise, treads, wear, seed, onEarth);
            blocks.kits.Add(new CityBlocks.Laid(made, new Vector3(corner.x, line[k - 1].y + (worn && !CityFloors.Flagged(plan, s) ? -StreetBeds.DrawnUnder - Over : CityPaving.Above - Over * 0.75f), corner.y), CityBlocks.Facing(-up), false));
            blocks.held[blocks.kits.Count - 1] = Underfoot(wide, rise, treads);
            steps += count;
            float over = worn && !CityFloors.Flagged(plan, s) ? 0f : CityPaving.Above;
            walked.Add((line[k - 1] + Vector3.up * over, line[k] + Vector3.up * over, wide * 0.5f));
            if (k == 1 && stands != null) Foot(blocks, kit, hewn ? looks.AllHewn() : looks, wear, a, up, side, wide, line[0].y + (worn && !CityFloors.Flagged(plan, s) ? -StreetBeds.DrawnUnder - Over : CityPaving.Above) + rise / count + Over, seed);
        }
    }

    void Foot(CityBlocks blocks, string kit, EarthworkLooks looks, EarthworkWear wear, Vector2 at, Vector2 up, Vector2 side, float wide, float top, int seed)
    {
        float Under(float back) => Mathf.Min(stands(at - up * back), Mathf.Min(stands(at - up * back + side * (wide * 0.3f)), stands(at - up * back - side * (wide * 0.3f))));
        float drop = top - Under(FootLooks);
        int count = 0;
        for (int again = 0; again < 3; again++)
        {
            if (drop > FootMost) return;
            int wanted = Mathf.CeilToInt(drop / FootRise) - 1;
            if (wanted <= count) break;
            count = wanted;
            drop = top - Under(FootLooks + count * FootTread);
        }
        if (count < 1) return;
        float each = drop / (count + 1), run = count * FootTread;
        var from = at - up * run - side * (wide * 0.5f);
        blocks.kits.Add(new CityBlocks.Laid(Made(kit, looks, wide, count * each, Even(run, count), wear, seed + 7, false), new Vector3(from.x, top - (count + 1) * each - Over, from.y), CityBlocks.Facing(-up), false));
        blocks.held[blocks.kits.Count - 1] = Underfoot(wide, count * each, Even(run, count));
        footSteps += count;
        Vector2 low = at - up * run;
        walked.Add((new Vector3(low.x, top - drop, low.y), new Vector3(at.x, top - each, at.y), wide * 0.5f));
    }

    static float[] Even(float run, int count)
    {
        var treads = new float[count];
        for (int k = 0; k < count; k++) treads[k] = run / count;
        return treads;
    }

    public static float[] Treads(float run, float rise, ref int count, bool landing)
    {
        if (!landing || run - Landing < LeastTread * 2f) return Even(run, count);
        int most = Mathf.FloorToInt((run - Landing) / LeastTread) + 1, least = Mathf.CeilToInt(rise / TallestRiser);
        if (least > most || Landing * rise / run > LandingRise) return Even(run, count);
        count = Mathf.Clamp(count, Mathf.Max(2, least), Mathf.Max(2, most));
        var treads = Even(run, count);
        for (int k = 0; k < count - 1; k++) treads[k] = (run - Landing) / (count - 1);
        treads[count - 1] = Landing;
        return treads;
    }

    static void Railed(KitRecipe r, EarthworkLooks looks, float wide, float run, float rise, int seed)
    {
        if (looks.roped != null)
        {
            Roped(r, looks, wide, run, rise, seed);
            return;
        }
        if (looks.boarded == null)
        {
            r.Begin(KitPart.Footing, looks.stone);
            for (float z = 0.3f; z < run; z += 0.85f)
                foreach (float x in new[] { -0.12f, wide + 0.12f })
                {
                    float big = 0.34f + 0.26f * Seeded.Unit(seed, Mathf.RoundToInt(z * 9f), x > 0f ? 1 : 2);
                    if (Seeded.Unit(seed, Mathf.RoundToInt(z * 9f), x > 0f ? 3 : 4) < 0.75f) r.Add(SolidShape.Dome, big > 0.5f ? looks.stone : looks.old, new Vector3(x, rise * z / run + big * 0.12f, z), new Vector3(big, big * 0.8f, big * 0.9f), Quaternion.Euler(0f, 300f * big, 0f));
                }
            return;
        }
        r.Begin(KitPart.Post, looks.boarded);
        int bays = Mathf.Max(1, Mathf.RoundToInt(run / PostEvery));
        foreach (float x in new[] { -0.04f, wide + 0.04f })
        {
            for (int k = 0; k <= bays; k++)
            {
                float z = Mathf.Clamp(run * k / bays, 0.08f, run - 0.08f), y = rise * z / run, tall = RailHigh + 0.22f + 0.08f * Seeded.Unit(seed, k, x > 0f ? 5 : 6);
                r.Add(SolidShape.Round, looks.boarded, new Vector3(x, y + (tall - 0.9f) * 0.5f, z), new Vector3(PostThick, tall + 0.9f, PostThick), Quaternion.identity);
            }
            var turn = Quaternion.Euler(-Mathf.Atan2(rise, run) * Mathf.Rad2Deg, 0f, 0f);
            float lng = Mathf.Sqrt(run * run + rise * rise);
            r.Add(SolidShape.Round, looks.boarded, new Vector3(x, rise * 0.5f + RailHigh, run * 0.5f), new Vector3(0.07f, lng, 0.07f), turn * Quaternion.Euler(90f, 0f, 0f));
            r.Add(SolidShape.Box, looks.boarded, new Vector3(x, rise * 0.5f + 0.02f, run * 0.5f), new Vector3(0.06f, 0.34f, lng), turn);
        }
    }

    static void Roped(KitRecipe r, EarthworkLooks looks, float wide, float run, float rise, int seed)
    {
        r.Begin(KitPart.Post, looks.post);
        int bays = Mathf.Max(1, Mathf.RoundToInt(run / PostEvery));
        foreach (float x in new[] { 0.05f, wide - 0.05f })
        {
            var was = Vector3.zero;
            for (int k = 0; k <= bays; k++)
            {
                float z = Mathf.Clamp(run * k / bays, 0.08f, run - 0.08f), y = rise * z / run, tall = RailHigh + 0.1f + 0.12f * Seeded.Unit(seed, k, x > 0.5f ? 5 : 6);
                var lean = new Vector3(0.06f * (Seeded.Unit(seed, k, x > 0.5f ? 7 : 8) - 0.5f), 0f, 0f);
                KitParts.Beam(r, looks.post, new Vector3(x, y - 0.2f, z), new Vector3(x, y + tall, z) + lean, 0.09f);
                var tied = new Vector3(x, y + tall - 0.08f, z) + lean;
                if (k > 0)
                {
                    var hangs = (was + tied) * 0.5f - Vector3.up * RopeHangs;
                    KitParts.Beam(r, looks.roped, was, hangs, RopeThick);
                    KitParts.Beam(r, looks.roped, hangs, tied, RopeThick);
                }
                was = tied;
            }
        }
    }

    static KitRecipe Begun(string kit, string trodden, float wide, float run, float rise, int seed)
    {
        var r = new KitRecipe(kit, Name, BuildingRole.Street, false, wide, run, seed) { Bones = BoneForm.Plain };
        r.Begin(KitPart.Stair, trodden);
        r.block.Add(new KitSolid(SolidShape.Box, trodden, -1, new Vector3(wide * 0.5f, rise * 0.5f - 0.1f, run * 0.5f), new Vector3(wide, 0.2f, Mathf.Sqrt(run * run + rise * rise)), Quaternion.Euler(-Mathf.Atan2(rise, run) * Mathf.Rad2Deg, 0f, 0f), 0, 0f, BoneForm.Plain));
        return r;
    }

    static KitRecipe Hewn(string kit, EarthworkLooks looks, float wide, float rise, float[] treads, int stair, int seed, bool sided, Vector2 foot, Vector2 head)
    {
        float run = 0f;
        foreach (float t in treads) run += t;
        var r = Begun(kit, looks.hewn, wide, run, rise, seed);
        HewnStairs.Treads(r, looks, wide, rise, treads, stair, seed);
        if (sided && looks.roped != null) HewnStairs.Roped(r, looks, wide, run, rise, stair, foot, head);
        r.Shut("steps up a street: walked on, not entered");
        return r;
    }

    static KitRecipe Trodden(string kit, EarthworkLooks looks, HillLooks hill, float wide, float rise, float[] treads, int seed, Vector2 foot)
    {
        float run = 0f;
        foreach (float t in treads) run += t;
        var r = Begun(kit, hill.worn, wide, run, rise, seed);
        HillTreads.Lay(r, hill, wide, rise, treads, seed, foot);
        r.Shut("steps up a street: walked on, not entered");
        return r;
    }

    static KitRecipe Made(string kit, EarthworkLooks looks, float wide, float rise, float[] treads, EarthworkWear wear, int seed, bool sided)
    {
        int count = treads.Length;
        float run = 0f, longest = 0f;
        foreach (float t in treads) (run, longest) = (run + t, Mathf.Max(longest, t));
        string trodden = looks.tread ?? looks.coping;
        var r = Begun(kit, trodden, wide, run, rise, seed);
        float up = rise / count, skirt = Thick + (longest > LeastTread * 3f ? longest * rise / run : 0f), front = 0f;
        var skins = new Dictionary<string, GrownSkin>();
        GrownSkin Skin(string look, GrownShown shown)
        {
            if (skins.TryGetValue(look + shown, out var g)) return g;
            r.grown.Add(g = new GrownSkin(look, shown, false));
            return skins[look + shown] = g;
        }
        for (int k = 0; k < count; k++)
        {
            float x = 0f, top = up * (k + 1) + Over, back = front + treads[k] + Under;
            int slabs = Mathf.Max(1, Mathf.RoundToInt(wide / SlabWide));
            r.Fine();
            for (int j = 0; j < slabs; j++)
            {
                int salt = 49300 + k * 17 + j * 3;
                float to = j == slabs - 1 ? wide : wide * (j + 1 + (Seeded.Unit(seed, salt) - 0.5f) * 0.5f) / slabs, y = top - (1f - wear.upkeep) * 0.05f * Seeded.Unit(seed, salt + 1), end = to - (j == slabs - 1 ? 0f : 0.015f);
                string look = !looks.onEarth && Seeded.Unit(seed, salt + 2) < wear.Green * 0.4f ? looks.mossed : Seeded.Unit(seed, salt + 2) > 0.75f ? looks.onEarth ? looks.old : looks.tread != null ? trodden : looks.stone : trodden;
                if (looks.step != null) look = looks.step;
                if (looks.step != null)
                {
                    float tall = j == 0 || j == slabs - 1 ? skirt : Thick;
                    r.Add(SolidShape.Box, look, new Vector3((x + end) * 0.5f, y - tall * 0.5f, (front + back) * 0.5f), new Vector3(end - x, tall, back - front), Quaternion.identity);
                    x = to;
                    continue;
                }
                var g = Skin(look, GrownShown.Whole);
                EarthworkFace.Quad(g, new Vector3(x, y - Thick, front), new Vector3(x, y, front), new Vector3(end, y, front), new Vector3(end, y - Thick, front));
                if (looks.nose != null) Nosed(Skin(looks.nose, GrownShown.Whole), x, end, y, front);
                EarthworkFace.Quad(g, new Vector3(x, y, front), new Vector3(x, y, back), new Vector3(end, y, back), new Vector3(end, y, front));
                if (j == 0) EarthworkFace.Quad(g, new Vector3(0f, y - skirt, back), new Vector3(0f, y, back), new Vector3(0f, y, front), new Vector3(0f, y - skirt, front));
                if (j == slabs - 1) EarthworkFace.Quad(g, new Vector3(end, y - skirt, front), new Vector3(end, y, front), new Vector3(end, y, back), new Vector3(end, y - skirt, back));
                x = to;
            }
            r.FineTo();
            float high = up * (k + 1) + Over, low = up * k + Over, deep = front + treads[k];
            if (looks.step != null) r.Plain(SolidShape.Box, looks.step, new Vector3(wide * 0.5f, high - Thick * 0.5f, (front + deep) * 0.5f), new Vector3(wide, Thick, treads[k] + Under), Quaternion.identity);
            else
            {
                EarthworkFace.Quad(Skin(looks.old, GrownShown.Plain), new Vector3(0f, low - 0.05f, front), new Vector3(0f, high, front), new Vector3(wide, high, front), new Vector3(wide, low - 0.05f, front));
                if (looks.nose != null) Nosed(Skin(looks.nose, GrownShown.Plain), 0f, wide, high, front);
                EarthworkFace.Quad(Skin(trodden, GrownShown.Plain), new Vector3(0f, high, front), new Vector3(0f, high, deep), new Vector3(wide, high, deep), new Vector3(wide, high, front));
            }
            front = deep;
        }
        if (sided) Railed(r, looks, wide, run, rise, seed);
        r.Shut("steps up a street: walked on, not entered");
        return r;
    }

    public const float NoseDeep = 0.07f, NoseHigh = 0.035f, NoseProud = 0.004f;

    static void Nosed(GrownSkin g, float from, float to, float y, float front)
    {
        float top = y + NoseProud, z = front - NoseProud;
        EarthworkFace.Quad(g, new Vector3(from, y - NoseHigh, z), new Vector3(from, top, z), new Vector3(to, top, z), new Vector3(to, y - NoseHigh, z));
        EarthworkFace.Quad(g, new Vector3(from, top, z), new Vector3(from, top, front + NoseDeep), new Vector3(to, top, front + NoseDeep), new Vector3(to, top, z));
    }

    public static List<(Vector3 centre, Vector3 size, Quaternion turn)> Underfoot(float wide, float rise, float[] treads)
    {
        var solid = new List<(Vector3, Vector3, Quaternion)>();
        float up = rise / treads.Length, front = 0f;
        for (int k = 0; k < treads.Length; k++)
        {
            solid.Add((new Vector3(wide * 0.5f, up * (k + 1) + Over - Solid * 0.5f, front + treads[k] * 0.5f), new Vector3(wide, Solid, treads[k]), Quaternion.identity));
            front += treads[k];
        }
        return solid;
    }
}
