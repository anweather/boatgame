using System.Collections.Generic;
using UnityEngine;

// The steps of a street too steep to walk as a slope (#1783, brief 491: "a lane gets a stair where it would be steeper than 1 in 4"): where a street's line climbs more than StreetGrades.StepsFrom over Shortest metres or more it is laid in steps across its whole width, each a Riser high and as deep as the climb makes it, of slabs of the city's own coping stone (EarthworkLooks), worn as the paving there. Their tops follow the line, so the ground under them stays the slope the feet walk on (they have no collider of their own). Drawn as kit recipes of about Stretch metres.
public sealed class StreetSteps
{
    public const string Name = "street steps";
    public const float Riser = 0.16f, TallestRiser = 0.24f, LeastTread = 0.2f, Stretch = 3f, Shortest = 1.2f, Thick = 0.34f, Over = 0.04f, SlabWide = 1.3f, Inside = 0.06f, Under = 0.02f, Solid = 0.5f;
    public const int PaintedEvery = 3;
    public const int SeedFrom = 492;

    public int steps, flights;
    public float metres, steepest;

    public static StreetSteps Lay(CityPlan plan, CityBlocks blocks)
    {
        var laid = new StreetSteps();
        if (plan.theme.afloat) return laid;
        var city = CityThemes.KitOf(plan.theme);
        var upkeep = new StreetUpkeep(plan);
        foreach (var s in plan.streets)
            if (s.level && s.way.points.Count > 1 && s.kind != CityStreetKind.Bridge && s.kind != CityStreetKind.Walkway) laid.Along(s, blocks, city?.id, city?.earthwork ?? EarthworkLooks.Plain, upkeep);
        return laid;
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
            blocks.kits.Add(new CityBlocks.Laid(Made(kit, looks, wide, run, rise, count, wear, seed), new Vector3(corner.x, line[k - 1].y + CityPaving.Above, corner.y), CityBlocks.Facing(-up), false));
            blocks.held[blocks.kits.Count - 1] = Underfoot(wide, run, rise, count);
            steps += count;
        }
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
                string look = Seeded.Unit(seed, salt + 2) < wear.Green * 0.4f ? looks.mossed : Seeded.Unit(seed, salt + 2) > 0.75f ? looks.stone : looks.coping;
                var g = Skin(look, GrownShown.Whole);
                EarthworkFace.Quad(g, new Vector3(x, y - Thick, front), new Vector3(x, y, front), new Vector3(end, y, front), new Vector3(end, y - Thick, front));
                EarthworkFace.Quad(g, new Vector3(x, y, front), new Vector3(x, y, back), new Vector3(end, y, back), new Vector3(end, y, front));
                if (j == 0) EarthworkFace.Quad(g, new Vector3(0f, y - Thick, back), new Vector3(0f, y, back), new Vector3(0f, y, front), new Vector3(0f, y - Thick, front));
                if (j == slabs - 1) EarthworkFace.Quad(g, new Vector3(end, y - Thick, front), new Vector3(end, y, front), new Vector3(end, y, back), new Vector3(end, y - Thick, back));
                x = to;
            }
            if (k % PaintedEvery != 0) continue;
            int next = Mathf.Min(count, k + PaintedEvery);
            float high = up * next + Over, low = up * k + Over, deep = tread * next;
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
