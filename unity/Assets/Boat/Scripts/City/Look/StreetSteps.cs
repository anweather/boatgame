using System.Collections.Generic;
using UnityEngine;

// The steps of a street too steep to walk as a slope (#1783, brief 491: "a lane gets a stair where it would be steeper than 1 in 4"): where a street's line climbs more than StreetGrades.StepsFrom over Shortest metres or more it is laid in steps across its whole width, each a Riser high and as deep as the climb makes it, of slabs of the city's own coping stone (EarthworkLooks), worn as the paving there. Their tops follow the line, and the same steps are held as plain solids (Underfoot), so the feet climb what is drawn. Where a street with no steps lies over ground too coarse to follow it, a plain sloping solid carries the feet at its line (Ramps). Drawn as kit recipes of about Stretch metres.
public sealed class StreetSteps
{
    public const string Name = "street steps";
    public const float Riser = 0.16f, TallestRiser = 0.24f, LeastTread = 0.2f, Stretch = 3f, Shortest = 1.2f, Thick = 0.34f, Over = 0.04f, SlabWide = 1.3f, Inside = 0.06f, Under = 0.02f, Solid = 0.5f, Hangs = 0.12f, RampMost = 14f, RampTurns = 0.9995f, RampLaps = 0.15f;
    public const int SeedFrom = 492;

    public int steps, flights;
    bool worn;
    CityPlan plan;
    System.Func<Vector2, float> stands;
    public int footSteps;
    public const float FootTread = 0.32f, FootRise = 0.2f, FootLooks = 0.3f, FootMost = 2f;
    public float metres, steepest;
    public readonly List<(Vector3 centre, Vector3 size, Quaternion turn)> ramps = new();

    public static StreetSteps Lay(CityPlan plan, CityBlocks blocks, System.Func<Vector2, float> stands = null)
    {
        var laid = new StreetSteps();
        if (plan.theme.afloat) return laid;
        var city = CityThemes.KitOf(plan.theme);
        var upkeep = new StreetUpkeep(plan);
        var looks = city?.earthwork ?? EarthworkLooks.Plain;
        laid.worn = CityFloors.Earthen(plan);
        laid.plan = plan;
        laid.stands = CityFloors.On ? stands : null;
        if (laid.worn) looks = looks.OnEarth();
        foreach (var s in plan.streets)
            if (s.level && s.way.points.Count > 1 && s.kind != CityStreetKind.Bridge && s.kind != CityStreetKind.Walkway) laid.Along(s, blocks, city?.id, looks, upkeep);
        return laid;
    }

    public void Ramps(CityPlan plan, System.Func<Vector2, float> ground)
    {
        if (plan.theme.afloat || CityFloors.On) return;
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
            float wide = s.way.halfWidth * 2f - Inside * 2f;
            int seed = Mathf.FloorToInt(Seeded.Unit(SeedFrom, Mathf.RoundToInt(a.x * 4f), Mathf.RoundToInt(a.y * 4f)) * 1e6f);
            var side = new Vector2(up.y, -up.x);
            var corner = a - side * (wide * 0.5f);
            blocks.kits.Add(new CityBlocks.Laid(Made(kit, looks, wide, run, rise, count, wear, seed), new Vector3(corner.x, line[k - 1].y + (worn && !CityFloors.Flagged(plan, s) ? -StreetBeds.DrawnUnder - Over : CityPaving.Above), corner.y), CityBlocks.Facing(-up), false));
            blocks.held[blocks.kits.Count - 1] = Underfoot(wide, run, rise, count);
            steps += count;
            if (k == 1 && stands != null) Foot(blocks, kit, looks, wear, a, up, side, wide, line[0].y + (worn && !CityFloors.Flagged(plan, s) ? -StreetBeds.DrawnUnder - Over : CityPaving.Above) + rise / count + Over, seed);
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
        blocks.kits.Add(new CityBlocks.Laid(Made(kit, looks, wide, run, count * each, count, wear, seed + 7), new Vector3(from.x, top - (count + 1) * each - Over, from.y), CityBlocks.Facing(-up), false));
        blocks.held[blocks.kits.Count - 1] = Underfoot(wide, run, count * each, count);
        footSteps += count;
    }

    static KitRecipe Made(string kit, EarthworkLooks looks, float wide, float run, float rise, int count, EarthworkWear wear, int seed)
    {
        var r = new KitRecipe(kit, Name, BuildingRole.Street, false, wide, run, seed) { Bones = BoneForm.Plain };
        r.Begin(KitPart.Stair, looks.coping);
        float tread = run / count, up = rise / count;
        r.block.Add(new KitSolid(SolidShape.Box, looks.coping, -1, new Vector3(wide * 0.5f, rise * 0.5f - 0.1f, run * 0.5f), new Vector3(wide, 0.2f, Mathf.Sqrt(run * run + rise * rise)), Quaternion.Euler(-Mathf.Atan2(rise, run) * Mathf.Rad2Deg, 0f, 0f), 0, 0f, BoneForm.Plain));
        var skins = new Dictionary<string, GrownSkin>();
        GrownSkin Skin(string look, GrownShown shown)
        {
            if (skins.TryGetValue(look + shown, out var g)) return g;
            r.grown.Add(g = new GrownSkin(look, shown, false));
            return skins[look + shown] = g;
        }
        for (int k = 0; k < count; k++)
        {
            float x = 0f, top = up * (k + 1) + Over, front = tread * k, back = tread * (k + 1) + Under;
            int slabs = Mathf.Max(1, Mathf.RoundToInt(wide / SlabWide));
            for (int j = 0; j < slabs; j++)
            {
                int salt = 49300 + k * 17 + j * 3;
                float to = j == slabs - 1 ? wide : wide * (j + 1 + (Seeded.Unit(seed, salt) - 0.5f) * 0.5f) / slabs, y = top - (1f - wear.upkeep) * 0.05f * Seeded.Unit(seed, salt + 1), end = to - (j == slabs - 1 ? 0f : 0.015f);
                string look = !looks.onEarth && Seeded.Unit(seed, salt + 2) < wear.Green * 0.4f ? looks.mossed : Seeded.Unit(seed, salt + 2) > 0.75f ? looks.onEarth ? looks.old : looks.stone : looks.coping;
                var g = Skin(look, GrownShown.Whole);
                EarthworkFace.Quad(g, new Vector3(x, y - Thick, front), new Vector3(x, y, front), new Vector3(end, y, front), new Vector3(end, y - Thick, front));
                EarthworkFace.Quad(g, new Vector3(x, y, front), new Vector3(x, y, back), new Vector3(end, y, back), new Vector3(end, y, front));
                if (j == 0) EarthworkFace.Quad(g, new Vector3(0f, y - Thick, back), new Vector3(0f, y, back), new Vector3(0f, y, front), new Vector3(0f, y - Thick, front));
                if (j == slabs - 1) EarthworkFace.Quad(g, new Vector3(end, y - Thick, front), new Vector3(end, y, front), new Vector3(end, y, back), new Vector3(end, y - Thick, back));
                x = to;
            }
            float high = up * (k + 1) + Over, low = up * k + Over, deep = tread * (k + 1);
            EarthworkFace.Quad(Skin(looks.old, GrownShown.Plain), new Vector3(0f, low - 0.05f, front), new Vector3(0f, high, front), new Vector3(wide, high, front), new Vector3(wide, low - 0.05f, front));
            EarthworkFace.Quad(Skin(looks.coping, GrownShown.Plain), new Vector3(0f, high, front), new Vector3(0f, high, deep), new Vector3(wide, high, deep), new Vector3(wide, high, front));
        }
        r.Shut("steps up a street: walked on, not entered");
        return r;
    }

    public static List<(Vector3 centre, Vector3 size, Quaternion turn)> Underfoot(float wide, float run, float rise, int count)
    {
        var solid = new List<(Vector3, Vector3, Quaternion)>();
        float tread = run / count, up = rise / count;
        for (int k = 0; k < count; k++) solid.Add((new Vector3(wide * 0.5f, up * (k + 1) + Over - Solid * 0.5f, tread * (k + 0.5f)), new Vector3(wide, Solid, tread), Quaternion.identity));
        return solid;
    }
}
