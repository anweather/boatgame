using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// A test ground with its earthwork done (C144): another ground's heights with its pads cut and filled (GroundWorks), its cover the ground's own but on the pads (worked earth, as bare as each pad says), on the scars (raw earth, stony at the foot, rock where the cut goes deep or the ground was rock) and over the fills (loose earth); what lay or stood where the ground was worked taken away, the hillside near the village (within TendedNear to TendedFar of its pads) grazed and worked: where it is not steep its rock, scree and heather give way to grass and soil and its loose stones are cleared, the rock left only where it is too steep to work; the ground inside a house made its floor, a hair over its floor's height (so a cut hillside never bulges through it), bare earth worn dark along the household's trodden ways (ThingPieces.Ways); and the retaining walls laid as dry stone in courses, battered back, coped over the fill as a dry-stone wall is (FieldWalls.Cope). Drawn at half a metre, so a wall's step and a scar's edge are sharp; where a way climbs a retaining wall (its climbs) the wall gives way to a flight of stone steps from its top down to the ground outside it (Flights, FlightStones, C149: no way through a wall): its top steps set into the wall's thickness, the wall's stones cut to its sides, a flight of more than three steps carried out past the face between two cheeks of coursed stone stepping down with it, each step a riser block under a paler worn tread with a nose over it, worn hollow in the middle; a wall low enough (OneStepMost) takes a single deep step.
public sealed partial class WorkedGround : ITestGround
{
    public const float RockBelow = 2.2f, Worked = 0.03f, CourseLow = 0.12f, CourseHigh = 0.28f, StoneShort = 0.25f, StoneLong = 0.8f, FootUnder = 0.3f, FootProud = 0.1f, StainHigh = 0.8f, StainDark = 0.45f, CopingHigh = 0.05f, ScarCell = 0.45f;

    readonly ITestGround ground;
    readonly Func<ITestGround, IEnumerable<EarthPad>> laid;
    readonly Func<float, float, float> worn;
    readonly Func<ITestGround, Func<float, float, float>, KitMesh> built;
    readonly Func<ITestGround, IEnumerable<TestTree>> planted;
    readonly Func<ITestGround, IEnumerable<(Vector2[] line, bool stone, bool closed)>> footed;
    readonly Func<Func<float, float, float>, TestGroundScatter> laidOn;
    readonly Func<ITestGround, IEnumerable<(Vector2[] line, float floor)>> floored;
    readonly Func<IEnumerable<Vector2[]>> trodIndoors;
    readonly Func<IEnumerable<(Vector2[] line, float half)>> climbed;
    readonly bool dryStone;
    List<(int wall, float from, float to)> flights;
    WornLines indoorWays;
    GroundWorks works;
    List<(Vector2[] line, bool stone, bool closed)> feet;
    WornLines contact;

    public WorkedGround(string key, ITestGround ground, Func<ITestGround, IEnumerable<EarthPad>> pads, Func<float, float, float> worn = null, Func<ITestGround, Func<float, float, float>, KitMesh> built = null, Func<ITestGround, IEnumerable<TestTree>> trees = null, Func<ITestGround, IEnumerable<(Vector2[] line, bool stone, bool closed)>> footings = null, Func<Func<float, float, float>, TestGroundScatter> stoned = null, Func<ITestGround, IEnumerable<(Vector2[] line, float floor)>> floors = null, Func<IEnumerable<Vector2[]>> indoorWays = null, Func<IEnumerable<(Vector2[] line, float half)>> climbs = null, bool dryStone = true)
    {
        this.dryStone = dryStone;
        climbed = climbs;
        trodIndoors = indoorWays;
        floored = floors;
        footed = footings;
        laidOn = stoned;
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

    public KitMesh Built(KitLevel level)
    {
        _ = Works;
        return built == null ? null : KitMesh.LaidAs(level, () => built(ground, Height));
    }

    public string Key { get; }
    public ITestGround Under => ground;
    public GroundWorks Works => works ??= new GroundWorks(ground.Height, (x, z) => GroundWorks.Stands(RockAt(x, z)) * (0.8f + 0.12f * TestGround.Noise(x / 7f, z / 7f, 3151)), laid(ground));
    public float Size => ground.Size;
    public float Water => ground.Water;
    public float WaterAt(float x, float z) => ground.WaterAt(x, z);
    public TestPalette Palette => Trodden(ground.Palette);

    public const float TroddenDark = 0.55f, TroddenShare = 0.75f;

    public static TestPalette Trodden(TestPalette p)
    {
        if (p.wet.g <= p.wet.r) return p;
        var wet = Color.Lerp(p.wet, new Color(p.earth.r * TroddenDark, p.earth.g * TroddenDark, p.earth.b * TroddenDark), TroddenShare);
        return new TestPalette(p.lush, p.dry, p.seeding, p.earth, wet, p.shingle, p.bed, p.rock, p.snow, p.sand);
    }
    public float Folded(float v) => ground.Folded(v);
    public float FoldBand => ground.FoldBand;
    public bool Granite => ground.Granite;
    public float Ragged => ground.Ragged;
    public bool Rippled => ground.Rippled;
    public bool Littered => ground.Littered;
    public float MeshStep => 0.5f;

    public float Height(float x, float z)
    {
        float h = Works.Height(x, z);
        if (floored == null) return h;
        var floor = FloorUnder(x, z);
        return float.IsNaN(floor) ? h : floor + FloorProud;
    }

    bool RockAt(float x, float z) => ground.Granite || TestGrounds.LookAt(ground, x, z).rock > 0.5f;

    public const float ContactBand = 1.3f, HaloBand = 2.9f, HaloLush = 0.5f, DripReach = 0.75f, DripWet = 0.5f, Underfoot = 0.22f, Hug = 0.72f;

    public List<(Vector2[] line, bool stone, bool closed)> Feet
    {
        get
        {
            if (feet != null) return feet;
            var list = new List<(Vector2[] line, bool stone, bool closed)>();
            if (footed != null) list.AddRange(footed(ground));
            foreach (var w in Works.walls)
            {
                var face = w.outward * (GroundWorks.WallThick - GroundWorks.WallBatter);
                list.Add((new[] { w.from + face, w.to + face }, true, false));
                list.Add((new[] { w.from, w.to }, true, false));
            }
            return feet = list;
        }
    }

    WornLines Contact => contact ??= new WornLines(Feet.ConvertAll(f => (f.closed ? Closed(f.line) : f.line, 0f)));

    static Vector2[] Closed(Vector2[] line)
    {
        var c = new Vector2[line.Length + 1];
        line.CopyTo(c, 0);
        c[line.Length] = line[0];
        return c;
    }

    public TestLook Look(float x, float z, float height, float slope, float hollow)
    {
        var look = Bare(x, z, height, slope, hollow);
        float wear = worn == null ? 0f : worn(x, z);
        if (wear > 0f) look = Trodden(look, wear, x, z);
        return Grounded(look, x, z, wear);
    }

    TestLook Bare(float x, float z, float height, float slope, float hollow)
    {
        var w = Works.At(x, z);
        if (w.OnAPad) return PadLook(x, z, Works.Pads[w.pad].bare, -w.outside, ground.Look(x, z, w.natural, 0f, hollow));
        if (w.Cut > Worked) return ScarLook(x, z, w, ground.Look(x, z, w.natural, slope, hollow));
        if (w.wall) return Turfed(ground.Look(x, z, w.natural, 0f, hollow), 1f);
        if (w.Fill > Worked) return Turfed(ground.Look(x, z, w.natural, 0f, hollow), 0.55f + 0.3f * TestGround.Noise(x / 1.5f, z / 1.5f, 3153));
        return Tend(ground.Look(x, z, height, slope, hollow), x, z, slope);
    }

    static TestLook Trodden(TestLook look, float wear, float x, float z)
    {
        float earth = Mathf.Max(look.earth, Mathf.Clamp01(wear * (1f + 0.25f * TestGround.Noise(x / 0.8f, z / 0.8f, 3171))));
        float gravel = Mathf.Clamp01(wear * (1f - wear) * 3.2f * (0.6f + 0.5f * TestGround.Noise(x / 0.5f, z / 0.5f, 3173)));
        float room = Mathf.Max(0f, 1f - look.bed - look.mud - look.rock);
        float shingle = Mathf.Min(Mathf.Max(look.shingle, gravel * 0.45f), room);
        earth = Mathf.Min(earth, room - shingle);
        return new TestLook(look.bed, look.mud, shingle, earth, look.lush * (1f - 0.7f * wear), look.seeding * (1f - wear), look.rock, look.snow, Mathf.Min(look.sand, Mathf.Max(0f, room - shingle - earth)));
    }

    TestLook Grounded(TestLook look, float x, float z, float wear)
    {
        if (feet == null && footed == null && Works.walls.Count == 0) return look;
        float past = Contact.Past(x, z);
        if (Indoors(new Vector2(x, z))) return IndoorLook(x, z);
        if (past >= HaloBand) return look;
        float clear = Clearing(x, z, past);
        float band = 1f - Mathf.Clamp01((past - 0.1f) / (ContactBand + 0.4f * TestGround.Noise(x / 1.3f, z / 1.3f, 3175)));
        float halo = 1f - Mathf.Clamp01((past - ContactBand * 0.5f) / (HaloBand - ContactBand * 0.5f));
        float damp = band * band;
        float bare = look.earth + look.shingle;
        float mud = Mathf.Min(bare, 0.6f * damp);
        float earth = Mathf.Max(0f, look.earth - mud);
        float lush = Mathf.Max(look.lush, Mathf.Max(damp, Mathf.Lerp(look.lush, 1f, HaloLush * halo)));
        float seeding = Mathf.Max(look.seeding, band * 0.55f * (1f - wear));
        float drip = Mathf.Clamp01(1f - (past - 0.05f) / (DripReach + 0.35f * TestGround.Noise(x / 0.9f, z / 0.9f, 3177)));
        float room = Mathf.Max(0f, 1f - look.bed - look.mud - mud - look.shingle - earth - look.rock - look.snow - look.sand);
        float wet = Mathf.Min(room, DripWet * drip * drip * (0.7f + 0.3f * TestGround.Noise(x / 0.4f, z / 0.4f, 3179)));
        if (past < Underfoot) earth = Mathf.Max(earth, room - wet + earth);
        return Bared(new TestLook(look.bed, look.mud + mud + wet, look.shingle, earth, lush, seeding, look.rock, look.snow, look.sand), clear);
    }

    TestLook IndoorLook(float x, float z)
    {
        float wear = 0f;
        if (trodIndoors != null)
        {
            indoorWays ??= new WornLines(trodIndoors().Select(l => (l, WayHalf)));
            float past = indoorWays.Past(x, z);
            wear = 1f - Mathf.Clamp01((past - 0.15f * TestGround.Noise(x / 0.7f, z / 0.7f, 3211)) / WayReach);
            wear *= wear * (3f - 2f * wear);
        }
        float mud = Mathf.Clamp01(FloorDamp + WayDark * wear * (0.8f + 0.25f * TestGround.Noise(x / 0.35f, z / 0.35f, 3213)));
        return new TestLook(0f, mud, 0f, 1f - mud, 0f, 0f);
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
        foreach (var st in under.stones) if (Untouched(st.at) && !Cleared(st)) s.stones.Add(st);
        foreach (var t in under.tufts) if (Untouched(t.at) && (worn == null || worn(t.at.x, t.at.z) < 0.3f)) s.tufts.Add(t);
        foreach (var t in under.trees) if (Untouched(t.foot, 1.5f)) s.trees.Add(t);
        if (planted != null) s.trees.AddRange(planted(ground));
        if (dryStone)
        {
            s.stones.AddRange(WallStones(Works, Height, Flights));
            s.stones.AddRange(FlightStones(Works, Height, Flights));
        }
        if (laidOn != null)
        {
            var walls = laidOn(Height);
            s.stones.AddRange(walls.stones);
            s.tufts.AddRange(walls.tufts);
        }
        s.stones.AddRange(ScarStones());
        Footed(s);
        Spoil(s.stones);
        s.tufts.RemoveAll(t => Bare(t.at));
        s.stones.RemoveAll(t => !t.laid && Bare(t.at));
        s.trees.RemoveAll(t => Depth(new Vector2(t.foot.x, t.foot.z)) < ClearReach);
        s.stones.RemoveAll(t => Depth(new Vector2(t.at.x, t.at.z)) < (t.laid ? IndoorLaid : IndoorStone));
        return s;
    }

    public const float WallIn = 0.2f, IndoorStone = -0.05f, IndoorLaid = -0.22f;

    public const float ClearFull = 0.35f, ClearReach = 1.9f, ClearRagged = 0.5f, FootClear = 0.6f;

    List<(Vector2 lo, Vector2 hi, Vector2[] line, float turning)> rooms;

    public float Depth(Vector2 p)
    {
        rooms ??= Feet.Where(f => f.closed && f.line.Length >= 3).Select(f => (f.line.Aggregate(Vector2.Min), f.line.Aggregate(Vector2.Max), f.line, Turning(f.line))).ToList();
        float best = float.MaxValue;
        foreach (var (lo, hi, line, turning) in rooms)
        {
            const float reach = ClearReach + ClearRagged + 0.5f;
            if (p.x < lo.x - reach || p.y < lo.y - reach || p.x > hi.x + reach || p.y > hi.y + reach) continue;
            float out_ = float.MinValue;
            for (int i = 0; i < line.Length; i++)
            {
                var a = line[i];
                var e = line[(i + 1) % line.Length] - a;
                float cross = (e.x * (p.y - a.y) - e.y * (p.x - a.x)) / Mathf.Max(e.magnitude, 1e-4f);
                out_ = Mathf.Max(out_, -cross * turning);
            }
            best = Mathf.Min(best, out_);
        }
        return best;
    }

    static float Turning(Vector2[] line)
    {
        float area = 0f;
        for (int i = 0; i < line.Length; i++) area += line[i].x * line[(i + 1) % line.Length].y - line[(i + 1) % line.Length].x * line[i].y;
        return Mathf.Sign(area);
    }

    public bool Indoors(Vector2 p) => Depth(p) < -WallIn;

    bool Bare(Vector3 at) => Clearing(at.x, at.z, Contact.Past(at.x, at.z)) > 0.45f + 0.3f * (0.5f + 0.5f * TestGround.Hash((int)(at.x * 31f), (int)(at.z * 31f), 3197));

    public float Clearing(float x, float z, float past)
    {
        float d = Depth(new Vector2(x, z));
        if (d <= 0f) return 1f;
        float reach = ClearReach + ClearRagged * TestGround.Noise(x / 1.6f, z / 1.6f, 3191);
        float house = d >= reach ? 0f : 1f - Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((d - ClearFull) / Mathf.Max(0.3f, reach - ClearFull)));
        float foot = 1f - Mathf.Clamp01(past / (FootClear * (0.6f + 0.6f * (0.5f + 0.5f * TestGround.Noise(x / 0.8f, z / 0.8f, 3193)))));
        return Mathf.Max(house, foot);
    }

    static TestLook Bared(TestLook look, float c)
    {
        if (c <= 0f) return look;
        float room = Mathf.Max(0f, 1f - look.bed - look.mud - look.shingle - look.rock - look.snow - look.sand);
        return new TestLook(look.bed, look.mud, look.shingle, Mathf.Lerp(look.earth, room, c), look.lush * (1f - c), look.seeding * (1f - c), look.rock, look.snow, look.sand);
    }

    void Footed(TestGroundScatter s)
    {
        int n = 0;
        foreach (var (line, stone, closed) in Feet)
        {
            n++;
            var middle = Vector2.zero;
            foreach (var p in line) middle += p;
            middle /= line.Length;
            float age = 0.5f + 0.5f * TestGround.Hash(n, 7, 3181);
            int count = closed ? line.Length : line.Length - 1;
            for (int k = 0; k < count; k++)
            {
                var a = line[k];
                var b = line[(k + 1) % line.Length];
                float length = Vector2.Distance(a, b);
                if (length < 0.1f) continue;
                var along = (b - a) / length;
                var side = new Vector2(along.y, -along.x);
                if (closed && Vector2.Dot(side, (a + b) * 0.5f - middle) < 0f) side = -side;
                int i = 0;
                for (float d = 0.2f; d < length; d += 0.35f, i++)
                {
                    float u = 0.5f + 0.5f * TestGround.Hash(n * 131 + k, i, 3183);
                    float v = 0.5f + 0.5f * TestGround.Hash(n * 131 + k, i, 3185);
                    var toward = closed || TestGround.Hash(n, i, 3187) > 0f ? side : -side;
                    if (u < Hug)
                    {
                        var p = a + along * (d + 0.3f * v) + toward * (0.12f + 0.3f * v);
                        if (Tucked(p))
                        {
                            var kind = closed ? (v < 0.3f ? TestTuftKind.Nettle : v < 0.5f ? TestTuftKind.Dock : v < 0.6f ? TestTuftKind.Fern : TestTuftKind.Tussock) : (v < 0.18f ? TestTuftKind.Fern : v < 0.3f ? TestTuftKind.Dock : v < 0.42f ? TestTuftKind.Nettle : v < 0.55f ? TestTuftKind.Rush : TestTuftKind.Tussock);
                            float high = kind == TestTuftKind.Nettle ? 0.45f + 0.5f * u : kind == TestTuftKind.Dock ? 0.2f + 0.2f * u : 0.25f + 0.55f * u + (kind == TestTuftKind.Rush ? 0.3f : 0f);
                            float wide = kind == TestTuftKind.Dock ? 0.45f + 0.4f * v : 0.25f + 0.35f * v;
                            s.tufts.Add(new TestTuft(new Vector3(p.x, Height(p.x, p.y), p.y), wide, high, 360f * u, 0.3f + 0.5f * v, kind));
                        }
                    }
                    float fallen = stone ? (closed ? 0.05f : 0.08f + 0.3f * age * age) : 0f;
                    if (v < fallen)
                    {
                        var p = a + along * (d + 0.2f * u) + toward * (0.2f + 0.8f * u * u);
                        if (!Tucked(p)) continue;
                        float size = 0.08f + 0.26f * u * v / Mathf.Max(fallen, 0.01f);
                        size = Mathf.Min(size, 0.4f);
                        s.stones.Add(new TestStone(new Vector3(p.x, Height(p.x, p.y) - size * 0.2f, p.y), size, 0.5f + 0.3f * u, 360f * v, 0.25f + 0.35f * u, TestGroundScatter.Shapes + (i % TestGroundScatter.Slabs), size * (0.6f + 0.3f * v)));
                    }
                }
            }
        }
    }

    bool Tucked(Vector2 p)
    {
        if (Height(p.x, p.y) < Water + 0.05f) return false;
        if (worn != null && worn(p.x, p.y) > 0.45f) return false;
        var w = Works.At(p.x, p.y);
        return !w.wall && Contact.Past(p.x, p.y) > 0.08f;
    }

    void Spoil(List<TestStone> stones)
    {
        var works = Works;
        for (int k = 0; k < works.Pads.Count; k++)
        {
            var pad = works.Pads[k];
            for (int side = 0; side < 4; side++)
            {
                var a = pad.Corner(side);
                var b = pad.Corner((side + 1) % 4);
                var mid = (a + b) * 0.5f;
                var outward = (mid - pad.centre).normalized;
                var probe = mid + outward * 1.2f;
                if (works.At(probe.x, probe.y).Cut < SpoilFrom) continue;
                var along = (b - a).normalized;
                float end = TestGround.Hash(k, side, 3191) > 0f ? 1f : -1f;
                var heap = b + (a - b) * (end > 0f ? 0f : 1f) + along * end * 1.6f + outward * 0.4f;
                if (!Tucked(heap)) continue;
                float big = 0.6f + 0.4f * (0.5f + 0.5f * TestGround.Hash(k, side, 3193));
                for (int i = 0; i < SpoilStones; i++)
                {
                    float u = 0.5f + 0.5f * TestGround.Hash(k * 4 + side, i, 3195), v = 0.5f + 0.5f * TestGround.Hash(k * 4 + side, i, 3197);
                    float r = big * 1.3f * Mathf.Sqrt(u);
                    float ang = v * 6.2832f;
                    var p = heap + new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * r;
                    float lift = big * 0.55f * (1f - r / (big * 1.3f));
                    float size = (0.12f + 0.3f * (1f - u)) * big;
                    stones.Add(new TestStone(new Vector3(p.x, Height(p.x, p.y) + lift - size * 0.25f, p.y), size, 0.6f + 0.3f * v, 360f * u, 0.15f + 0.25f * v, i % TestGroundScatter.Shapes));
                }
            }
        }
    }

    public const float SpoilFrom = 0.7f;
    public const int SpoilStones = 22;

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

    public IReadOnlyList<(int wall, float from, float to)> Flights => flights ??= MadeFlights();

    List<(int wall, float from, float to)> MadeFlights()
    {
        var made = new List<(int wall, float from, float to)>();
        if (climbed == null) return made;
        var ways = new List<(Vector2[] line, float half)>(climbed());
        for (int w = 0; w < Works.walls.Count; w++)
        {
            var wall = Works.walls[w];
            float length = wall.Length;
            if (length < 0.3f) continue;
            var dir = (wall.to - wall.from) / length;
            foreach (var (line, half) in ways)
            {
                var walked = WaysThroughWalls.Walked(line);
                for (int k = 1; k < walked.Count; k++)
                {
                    if (!WaysThroughWalls.Crosses(walked[k - 1], walked[k], wall.from, wall.to, out var at)) continue;
                    var step = (walked[k] - walked[k - 1]).normalized;
                    float sin = Mathf.Abs(dir.x * step.y - dir.y * step.x);
                    float least = Mathf.Max(FlightLeast, half + FlightClear);
                    float open = Mathf.Min(least / Mathf.Max(0.5f, sin), least + FlightSlantMost);
                    float mid = Vector2.Dot(at - wall.from, dir);
                    made.Add((w, Mathf.Max(0f, mid - open), Mathf.Min(length, mid + open)));
                }
            }
        }
        made.Sort((a, b) => a.wall != b.wall ? a.wall.CompareTo(b.wall) : a.from.CompareTo(b.from));
        var joined = new List<(int wall, float from, float to)>();
        foreach (var f in made)
        {
            int last = joined.Count - 1;
            if (last >= 0 && joined[last].wall == f.wall && f.from <= joined[last].to + FlightApartLeast) joined[last] = (f.wall, joined[last].from, Mathf.Max(joined[last].to, f.to));
            else joined.Add(f);
        }
        return joined;
    }
}
