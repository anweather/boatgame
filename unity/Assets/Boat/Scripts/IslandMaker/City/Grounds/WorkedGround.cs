using System;
using System.Collections.Generic;
using UnityEngine;

// A test ground with its earthwork done (C144): another ground's heights with its pads cut and filled (GroundWorks), its cover the ground's own but on the pads (worked earth, as bare as each pad says), on the scars (raw earth, stony at the foot, rock where the cut goes deep or the ground was rock) and over the fills (loose earth); what lay or stood where the ground was worked taken away, and the retaining walls laid as dry stone in courses, battered back, a coping of flat stones over the fill. Drawn at half a metre, so a wall's step and a scar's edge are sharp.
public sealed class WorkedGround : ITestGround
{
    public const float RockBelow = 2.2f, Worked = 0.03f, CourseLow = 0.12f, CourseHigh = 0.3f, StoneShort = 0.35f, StoneLong = 1.1f, FootUnder = 0.18f, CopingHigh = 0.05f, Cope = 0.32f, ScarCell = 0.45f;

    readonly ITestGround ground;
    readonly Func<ITestGround, IEnumerable<EarthPad>> laid;
    readonly Func<float, float, float> worn;
    readonly Func<ITestGround, Func<float, float, float>, KitMesh> built;
    readonly Func<ITestGround, IEnumerable<TestTree>> planted;
    GroundWorks works;

    public WorkedGround(string key, ITestGround ground, Func<ITestGround, IEnumerable<EarthPad>> pads, Func<float, float, float> worn = null, Func<ITestGround, Func<float, float, float>, KitMesh> built = null, Func<ITestGround, IEnumerable<TestTree>> trees = null)
    {
        Key = key;
        this.ground = ground;
        laid = pads;
        this.worn = worn;
        this.built = built;
        planted = trees;
    }

    public KitMesh Built()
    {
        _ = Works;
        return built?.Invoke(ground, Height);
    }

    public string Key { get; }
    public ITestGround Under => ground;
    public GroundWorks Works => works ??= new GroundWorks(ground.Height, (x, z) => GroundWorks.Stands(RockAt(x, z)) * (0.8f + 0.12f * TestGround.Noise(x / 7f, z / 7f, 3151)), laid(ground));
    public float Size => ground.Size;
    public float Water => ground.Water;
    public float WaterAt(float x, float z) => ground.WaterAt(x, z);
    public TestPalette Palette => ground.Palette;
    public float Folded(float v) => ground.Folded(v);
    public float FoldBand => ground.FoldBand;
    public bool Granite => ground.Granite;
    public float Ragged => ground.Ragged;
    public bool Rippled => ground.Rippled;
    public bool Littered => ground.Littered;
    public float MeshStep => 0.5f;

    public float Height(float x, float z) => Works.Height(x, z);

    bool RockAt(float x, float z) => ground.Granite || TestGrounds.LookAt(ground, x, z).rock > 0.5f;

    public TestLook Look(float x, float z, float height, float slope, float hollow)
    {
        var w = Works.At(x, z);
        if (w.OnAPad) return PadLook(x, z, Works.Pads[w.pad].bare, -w.outside, ground.Look(x, z, w.natural, 0f, hollow));
        if (w.Cut > Worked) return ScarLook(x, z, w, ground.Look(x, z, w.natural, slope, hollow));
        if (w.wall) return Turfed(ground.Look(x, z, w.natural, 0f, hollow), 0.25f);
        if (w.Fill > Worked) return Turfed(ground.Look(x, z, w.natural, 0f, hollow), 0.55f + 0.3f * TestGround.Noise(x / 1.5f, z / 1.5f, 3153));
        var look = ground.Look(x, z, height, slope, hollow);
        if (worn == null) return look;
        float wear = worn(x, z);
        if (wear <= 0f) return look;
        float earth = Mathf.Max(look.earth, Mathf.Clamp01(wear * (1f + 0.25f * TestGround.Noise(x / 0.8f, z / 0.8f, 3171))));
        return new TestLook(look.bed, look.mud, look.shingle, Mathf.Min(earth, 1f - look.bed - look.mud - look.shingle - look.rock), look.lush * (1f - 0.7f * wear), look.seeding * (1f - wear), look.rock, look.snow, look.sand);
    }

    static TestLook Turfed(TestLook under, float earth) => new(0f, 0f, 0.05f, Mathf.Clamp01(earth), under.lush * 0.85f, under.seeding);

    static TestLook PadLook(float x, float z, float bare, float inside, TestLook under)
    {
        float edge = Mathf.Clamp01((inside + 0.7f * TestGround.Noise(x / 1.8f, z / 1.8f, 3105) + 0.3f * TestGround.Noise(x / 0.6f, z / 0.6f, 3106)) / 1.4f);
        float worn = Mathf.Clamp01(bare * edge * (0.8f + 0.35f * TestGround.Noise(x / 3f, z / 3f, 3101) + 0.15f * TestGround.Noise(x / 0.9f, z / 0.9f, 3103)));
        return new TestLook(0f, 0f, 0.08f * worn, Mathf.Clamp01(worn * 1.2f) * 0.92f, under.lush * 0.6f, under.seeding * (1f - worn));
    }

    static TestLook ScarLook(float x, float z, GroundWorked w, TestLook under)
    {
        float deep = Mathf.Clamp01((w.Cut - RockBelow) / 1.2f + 0.4f * TestGround.Noise(x / 2.5f, z / 2.5f, 3107));
        float rock = Mathf.Max(under.rock, deep);
        float stony = Mathf.Clamp01(0.25f + 0.3f * TestGround.Noise(x / 1.3f, z / 1.3f, 3109)) * (1f - rock);
        float lip = Mathf.Clamp01(1f - w.Cut / 0.35f) * 0.6f;
        return new TestLook(0f, 0f, stony, Mathf.Max(0f, 1f - rock - stony - lip), under.lush, 0f, rock);
    }

    public TestGroundScatter Scatter()
    {
        var under = ground.Scatter();
        var s = new TestGroundScatter();
        foreach (var st in under.stones) if (Untouched(st.at)) s.stones.Add(st);
        foreach (var t in under.tufts) if (Untouched(t.at) && (worn == null || worn(t.at.x, t.at.z) < 0.3f)) s.tufts.Add(t);
        foreach (var t in under.trees) if (Untouched(t.foot, 1.5f)) s.trees.Add(t);
        if (planted != null) s.trees.AddRange(planted(ground));
        s.stones.AddRange(WallStones(Works, Height));
        s.stones.AddRange(ScarStones());
        return s;
    }

    List<TestStone> ScarStones()
    {
        var stones = new List<TestStone>();
        var works = Works;
        foreach (var pad in works.Pads)
        {
            float r = Mathf.Sqrt(pad.wide * pad.wide + pad.deep * pad.deep) * 0.5f + 6f;
            for (float x = Mathf.Floor(pad.centre.x - r); x < pad.centre.x + r; x += ScarCell)
                for (float z = Mathf.Floor(pad.centre.y - r); z < pad.centre.y + r; z += ScarCell)
                {
                    int i = Mathf.RoundToInt(x / ScarCell), j = Mathf.RoundToInt(z / ScarCell);
                    float px = x + ScarCell * 0.45f * TestGround.Hash(i, j, 3161), pz = z + ScarCell * 0.45f * TestGround.Hash(i, j, 3163);
                    var w = works.At(px, pz);
                    bool face = !w.OnAPad && w.Cut > 0.25f;
                    bool foot = w.OnAPad && w.outside > -0.7f && works.At(px + (pad.centre.x - px) * -0.15f, pz + (pad.centre.y - pz) * -0.15f).Cut > 0.3f;
                    if (!face && !foot) continue;
                    if (0.5f + 0.5f * TestGround.Hash(i, j, 3165) > (face ? 0.28f : 0.4f)) continue;
                    float u = 0.5f + 0.5f * TestGround.Hash(i, j, 3167);
                    float size = 0.07f + 0.28f * u * u;
                    stones.Add(new TestStone(new Vector3(px, w.height - size * 0.15f, pz), size, 0.55f + 0.3f * u, 360f * u, 0.5f + 0.5f * TestGround.Hash(i, j, 3169), (i + j * 7) % TestGroundScatter.Shapes));
                }
        }
        return stones;
    }

    bool Untouched(Vector3 at, float slack = 0f)
    {
        var w = Works.At(at.x, at.z);
        if (w.pad >= 0 && w.outside <= slack + 0.3f) return false;
        return Mathf.Abs(w.height - w.natural) < Worked && !w.wall;
    }

    public static List<TestStone> WallStones(GroundWorks works, Func<float, float, float> height)
    {
        var stones = new List<TestStone>();
        int salt = 0;
        foreach (var wall in works.walls)
        {
            salt++;
            float length = wall.Length;
            if (length < 0.3f) continue;
            var dir = (wall.to - wall.from) / length;
            float yaw = Mathf.Atan2(-dir.y, dir.x) * Mathf.Rad2Deg;
            float lowest = float.MaxValue;
            for (float s = 0f; s <= length; s += 0.5f) lowest = Mathf.Min(lowest, Foot(wall, height, s));
            float y = lowest;
            int row = 0;
            while (y < wall.top - CopingHigh)
            {
                float s = -StoneLong * (0.5f + 0.5f * TestGround.Hash(row, salt, 3113));
                int k = 0;
                while (s < length)
                {
                    int id = row * 131 + k;
                    float u = 0.5f + 0.5f * TestGround.Hash(id, salt, 3115);
                    float size = Mathf.Lerp(StoneShort, StoneLong, u * u);
                    float course = Mathf.Lerp(CourseLow, CourseHigh, 0.5f + 0.5f * TestGround.Hash(id, salt, 3111)) * (0.75f + 0.35f * u);
                    float at = s + size * 0.5f;
                    float wander = 0.05f * TestGround.Noise(at / 1.7f, row, 3131 + salt);
                    float mid = y + course * 0.5f + wander;
                    float foot = Foot(wall, height, Mathf.Clamp(at, 0f, length));
                    float over = mid + course * 0.5f - (wall.top - CopingHigh);
                    if (over > 0f)
                    {
                        course -= over;
                        mid -= over * 0.5f;
                    }
                    if (course > 0.06f && at > -0.2f && at < length + 0.2f && mid + course * 0.5f > foot - FootUnder)
                    {
                        float tone = 0.5f + 0.5f * TestGround.Hash(id, salt, 3117);
                        bool through = TestGround.Hash(id, salt, 3133) > 0.82f;
                        float depth = through ? 0.95f : 0.45f + 0.2f * tone;
                        float face = GroundWorks.WallThick - GroundWorks.WallBatter * Mathf.Max(0f, mid - foot) + (through ? 0.05f : 0.015f * TestGround.Hash(id, salt, 3135));
                        var p = wall.from + dir * at + wall.outward * (face - depth * 0.5f);
                        float turn = yaw + 3f * TestGround.Hash(id, salt, 3119);
                        int shape = TestGroundScatter.Shapes + (int)((0.5f + 0.5f * TestGround.Hash(id, salt, 3121)) * TestGroundScatter.Slabs) % TestGroundScatter.Slabs;
                        stones.Add(Slab(p, mid, size * 0.98f, course, depth, turn, tone, shape));
                        if (TestGround.Hash(id, salt, 3137) > 0.35f)
                        {
                            float pin = 0.09f + 0.06f * tone;
                            var q = wall.from + dir * (s + size) + wall.outward * (face - 0.12f);
                            stones.Add(Slab(q, mid + course * (0.25f * TestGround.Hash(id, salt, 3139)), pin * 1.6f, pin, 0.22f, turn + 20f, 1f - tone, shape));
                        }
                    }
                    s += size;
                    k++;
                }
                y += Mathf.Lerp(CourseLow, CourseHigh, 0.5f + 0.5f * TestGround.Hash(row, salt, 3141)) * 0.92f;
                row++;
            }
            float c = 0f;
            int n = 0;
            while (c < length)
            {
                float u = 0.5f + 0.5f * TestGround.Hash(n, salt, 3127);
                float thick = 0.1f + 0.12f * u;
                float at = c + thick * 0.5f;
                float tone = 0.5f + 0.5f * TestGround.Hash(n, salt, 3129);
                float high = Cope * (0.75f + 0.5f * (0.5f + 0.5f * TestGround.Hash(n, salt, 3145)));
                float face = GroundWorks.WallThick - GroundWorks.WallBatter * Mathf.Max(0f, wall.top - Foot(wall, height, Mathf.Clamp(at, 0f, length)));
                var p = wall.from + dir * at + wall.outward * (face - 0.3f);
                stones.Add(Slab(p, wall.top - CopingHigh + high * 0.5f, thick, high, 0.5f + 0.1f * tone, yaw + 6f * TestGround.Hash(n, salt, 3143), tone, TestGroundScatter.Shapes + n % TestGroundScatter.Slabs));
                c += thick * 1.02f + 0.015f;
                n++;
            }
        }
        return stones;
    }

    static TestStone Slab(Vector2 p, float mid, float length, float high, float deep, float turn, float tone, int shape) =>
        new(new Vector3(p.x, mid + high * 0.35f, p.y), length, high / length, turn, tone, shape, deep);

    static float Foot(RetainingWall wall, Func<float, float, float> height, float along)
    {
        var dir = (wall.to - wall.from).normalized;
        var p = wall.from + dir * along + wall.outward * (GroundWorks.WallThick + 0.3f);
        int i = Mathf.Clamp(Mathf.RoundToInt(along / GroundWorks.EdgeStep), 0, wall.before.Length - 1);
        return Mathf.Min(height(p.x, p.y), wall.before[i]);
    }
}
