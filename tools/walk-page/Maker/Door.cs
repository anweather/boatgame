using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using UnityEngine;

// The bay inside the Evening Door, for the walk page's place `evening-door`: read from the plain files Door/ writes (told=<folder>), so that the maker needs no code of that branch. Its ground (DoorGround), its homes by the home village's own recipes where the new village stands, the camp's things as they were raised, the ring of rock: squares of it by the way up and the beach as things one can walk on, all the rest as what is only seen (Vista), painted here as the game's own shader paints it (BrokenRock.hlsl, its broad parts); the ship at her anchor. Everything 640 m along both ways from the island's own metres.
public static partial class Program
{
    const string DoorKey = "evening-door";
    const float DoorShift = 640f;

    sealed class DoorTold
    {
        public JsonElement said;
        public string folder;

        public DoorTold(string folder)
        {
            this.folder = folder;
            said = JsonDocument.Parse(File.ReadAllText(Path.Combine(folder, "door.json"))).RootElement;
        }

        public Vector2 At(string name) => Flat(said.GetProperty(name));
        public static Vector2 Flat(JsonElement e) => new(e[0].GetSingle() + DoorShift, e[e.GetArrayLength() - 1].GetSingle() + DoorShift);
        public Vector2[] Line(string name) => said.GetProperty(name).EnumerateArray().Select(Flat).ToArray();
        public static float N(JsonElement e, string name) => e.GetProperty(name).GetSingle();
    }

    sealed class DoorGround : ITestGround
    {
        const int Side = 641;
        const float Step = 2f, UnderRock = -30f, Trod = 7f;
        const int LedgeBefore = 44;
        readonly float[] high = new float[Side * Side], top = new float[Side * Side];
        readonly byte[] kind = new byte[Side * Side], marks = new byte[Side * Side], trod = new byte[Side * Side];
        readonly DoorTold told;
        readonly Vector2 fire;

        static readonly TestPalette colours = new(new Color(0.2f, 0.36f, 0.12f), new Color(0.34f, 0.42f, 0.16f), new Color(0.5f, 0.47f, 0.24f), new Color(0.5f, 0.38f, 0.25f), new Color(0.2f, 0.31f, 0.12f), new Color(0.6f, 0.55f, 0.46f), new Color(0.4f, 0.42f, 0.36f),
            new Color(0.4f, 0.34f, 0.27f), new Color(0.9f, 0.9f, 0.9f), new Color(0.8f, 0.72f, 0.54f));

        public DoorGround(DoorTold told)
        {
            this.told = told;
            fire = told.At("fire");
            using var r = new BinaryReader(File.OpenRead(Path.Combine(told.folder, "ground.bin")));
            for (int k = 0; k < high.Length; k++)
            {
                high[k] = r.ReadSingle();
                top[k] = r.ReadSingle();
                kind[k] = r.ReadByte();
                marks[k] = r.ReadByte();
                trod[k] = r.ReadByte();
            }
            for (int j = 1; j < Side - 1; j++)
                for (int i = 1; i < Side - 1; i++)
                {
                    int k = j * Side + i;
                    if ((marks[k] & 1) != 0 && (marks[k - 1] & 1) != 0 && (marks[k + 1] & 1) != 0 && (marks[k - Side] & 1) != 0 && (marks[k + Side] & 1) != 0) sunk.Add(k);
                }
            var hollow = high.Select((h, k) => h < 6f && top[k] > 40f).ToArray();
            foreach (int k in sunk) high[k] = Mathf.Min(high[k], UnderRock);
            var way = WayUp(told);
            var walked = new List<(Vector2 at, float high)>();
            for (int k = 1; k < way.Length; k++)
                for (int n = Mathf.CeilToInt((way[k] - way[k - 1]).magnitude), i = 0; i < n; i++)
                {
                    var p = Vector2.Lerp(way[k - 1], way[k], i / (float)n);
                    walked.Add((p, Of(p.x, p.y, c => top[c])));
                }
            var even = walked.Select((w, i) => (w.at, high: walked.Skip(Mathf.Max(0, i - 5)).Take(11).Average(o => o.high))).ToArray();
int first = Array.FindIndex(even, w => Of(w.at.x, w.at.y, c => hollow[c] ? 1f : 0f) > 0f);
            overHollow = even.Skip(Mathf.Max(0, first - LedgeBefore)).ToArray();
            for (int k = 0; k < high.Length; k++)
            {
                var p = new Vector2(k % Side, k / Side) * Step;
                if (hollow[k] || OffLine(way, p) >= Trod) continue;
                var (at, up) = even.OrderBy(w => (w.at - p).sqrMagnitude).First();
                float off = (at - p).magnitude;
                high[k] = Mathf.Lerp(up, top[k], Mathf.Clamp01((off - 2.5f) / 4f)) - 0.06f;
            }
        }

        readonly List<int> sunk = new();
        public (Vector2 at, float high)[] overHollow;

        public string Key => DoorKey;
        public float Size => 1280f;
        public float Water => 0f;
        public float WaterAt(float x, float z) => float.NegativeInfinity;
        public float Folded(float v) => v;
        public TestPalette Palette => colours;

        float Share(byte[] of, float x, float z, Func<byte, float> told) => Of(x, z, k => told(of[k]));

        static float Of(float x, float z, Func<int, float> at)
        {
            float u = Mathf.Clamp(x / Step, 0f, Side - 1.001f), v = Mathf.Clamp(z / Step, 0f, Side - 1.001f);
            int i = (int)u, j = (int)v, k = j * Side + i;
            return Mathf.Lerp(Mathf.Lerp(at(k), at(k + 1), u - i), Mathf.Lerp(at(k + Side), at(k + Side + 1), u - i), v - j);
        }

        public float Height(float x, float z) => Of(x, z, k => high[k]);

        public bool Rocky(Vector2 p) => Share(marks, p.x, p.y, m => m & 1) > 0.2f;

        public TestLook Look(float x, float z, float height, float slope, float hollow)
        {
            float broken = TestGround.Noise(x / 4f, z / 4f, 8451), broad = TestGround.Noise(x / 19f, z / 19f, 8452), fine = TestGround.Noise(x / 0.8f, z / 0.8f, 8453);
            if (height < -0.02f) return new TestLook(0.2f, 0f, 0f, 0f, 0f, sand: 0.8f);
            float sand = Mathf.Clamp01((2.3f + 0.6f * broken + 0.2f * fine - height) / 0.7f), rock = Mathf.Clamp01((slope - 0.62f + 0.2f * broken) / 0.3f), worn = Mathf.Clamp01(Share(trod, x, z, t => t / 255f) * (0.9f + 0.4f * fine));
            sand *= 1f - rock * 0.5f;
            float left = Mathf.Max(0f, 1f - sand - rock), earth = left * worn;
            return new TestLook(0f, 0f, 0f, earth, Mathf.Clamp01(0.62f + 0.3f * broad + 0.2f * broken), 0.12f * Mathf.Clamp01(broad), rock, 0f, sand);
        }

        public TestGroundScatter Scatter()
        {
            var s = new TestGroundScatter();
            int k = 0;
            foreach (var p in told.said.GetProperty("palms").EnumerateArray())
            {
                k++;
                var at = DoorTold.Flat(p.GetProperty("at"));
                float high = DoorTold.N(p, "high"), far = (at - fire).magnitude, u = 0.5f + 0.5f * TestGround.Hash(k, 3, 8463);
                if (far > 260f && u > 0.55f) continue;
                s.trees.Add(new TestTree(new Vector3(at.x, Height(at.x, at.y) - 0.15f, at.y), high, 2.6f + 0.13f * high, high * 0.03f + 0.08f, Mathf.Min(0.3f * high, DoorTold.N(p, "lean") * high * 0.3f), DoorTold.N(p, "turn") * Mathf.Rad2Deg, u, TestTreeKind.Broadleaf, TestSpecies.Palm, 1f));
            }
            foreach (var t in told.said.GetProperty("trees").EnumerateArray())
            {
                k++;
                var at = DoorTold.Flat(t.GetProperty("at"));
                string kind = t.GetProperty("kind").GetString();
                float high = DoorTold.N(t, "high"), far = (at - fire).magnitude, u = 0.5f + 0.5f * TestGround.Hash(k, 5, 8467);
                bool small = kind != "Timber";
                if (far > (small ? 95f : 420f) || Rocky(at) || !small && far > 130f && u > 0.42f) continue;
                float tall = small ? Mathf.Max(0.7f, high) : high * (far > 130f ? 1.25f : 1f);
                s.trees.Add(new TestTree(new Vector3(at.x, Height(at.x, at.y) - 0.1f, at.y), tall, tall * (small ? 1.1f : 0.75f), tall * 0.035f + 0.06f, 0f, 360f * u, u, small ? TestTreeKind.Shrub : TestTreeKind.Broadleaf, u < 0.3f ? TestSpecies.Breadfruit : default, 1f));
            }
            return s;
        }
    }

    static readonly Vector2[] ToTheRim = { new(332.5f, 632.2f), new(337.6f, 631.6f) };

    static Vector2[] WayUp(DoorTold told) => told.Line("wayUp").Concat(ToTheRim).ToArray();

    static DoorTold door;
    static DoorGround doorGround;

    static MadePlace DoorPlace(string folder)
    {
        door = new DoorTold(folder);
        doorGround = new DoorGround(door);
        HomeIslandGround.Fill();
        var home = PlaceList.Find(HomeVillageMade.Key);
        var plan = DoorPlan(home);
        return new MadePlace(DoorKey, () => plan, () => doorGround, home.kit) { glows = home.glows, folk = _ => Array.Empty<PlacePerson>(), column = new PlaceColumn(new Vector3(door.At("fire").x, doorGround.Height(door.At("fire").x, door.At("fire").y) + 1.1f, door.At("fire").y), 1.05f, 84f, 0.05f, 0.78f, 0.3f) };
    }

    static SettlementPlan DoorPlan(MadePlace home)
    {
        var plan = new SettlementPlan(DoorKey);
        foreach (var h in door.said.GetProperty("huts").EnumerateArray())
        {
            string name = h.GetProperty("name").GetString();
            var own = home.Plan.buildings.First(b => b.household.name == (home.Plan.buildings.Exists(o => o.household.name == name) ? name : "the walk-in hut"));
            var at = DoorTold.Flat(h.GetProperty("at"));
            float up = own.floor - home.Ground.Height(own.at.x, own.at.y), a = DoorTold.N(h, "door") * Mathf.Deg2Rad;
            plan.buildings.Add(new SettlementBuilding(at, new Vector2(Mathf.Sin(a), Mathf.Cos(a)), own.wide, own.deep, doorGround.Height(at.x, at.y) + Mathf.Max(0.25f, up), own.eaves, own.rise, own.wall, own.roof, false, false, own.seed, new SettlementHousehold("home", name, true, CottageTrade.Fisher, Standing.Middle), VillageWalling.Plank, own.kit));
        }
        foreach (var w in door.said.GetProperty("ways").EnumerateArray()) plan.ways.Add((w.GetProperty("line").EnumerateArray().Select(DoorTold.Flat).ToArray(), DoorTold.N(w, "wide") * 0.5f));
        var fire = home.Plan.pieces.First(p => p.recipe.type == "round the fire");
        var at_ = door.At("fire");
        var middle = HomeVillageMade.Plan.site.middle;
        plan.pieces.Add((fire.recipe, new Vector3(at_.x + fire.corner.x - middle.x, doorGround.Height(at_.x, at_.y) + fire.corner.y - home.Ground.Height(middle.x, middle.y), at_.y + fire.corner.z - middle.y), fire.turn));
        return plan;
    }

    static float OffLine(Vector2[] line, Vector2 p)
    {
        float best = 1e9f;
        for (int k = 1; k < line.Length; k++)
        {
            Vector2 a = line[k - 1], d = line[k] - a;
            best = Mathf.Min(best, (a + d * Mathf.Clamp01(Vector2.Dot(p - a, d) / Mathf.Max(1e-4f, d.sqrMagnitude)) - p).magnitude);
        }
        return best;
    }

    static float RockHash(Vector3 p)
    {
        static float F(float v) => v - Mathf.Floor(v);
        p = new Vector3(F(p.x * 0.1031f), F(p.y * 0.103f), F(p.z * 0.0973f));
        p += Vector3.one * Vector3.Dot(p, new Vector3(p.y, p.x, p.z) + Vector3.one * 33.33f);
        return F((p.x + p.y) * p.z);
    }

    static float RockNoise(Vector3 p)
    {
        var i = new Vector3(Mathf.Floor(p.x), Mathf.Floor(p.y), Mathf.Floor(p.z));
        var f = p - i;
        f = new Vector3(f.x * f.x * (3f - 2f * f.x), f.y * f.y * (3f - 2f * f.y), f.z * f.z * (3f - 2f * f.z));
        float X(float y, float z) => Mathf.Lerp(RockHash(i + new Vector3(0f, y, z)), RockHash(i + new Vector3(1f, y, z)), f.x);
        return Mathf.Lerp(Mathf.Lerp(X(0f, 0f), X(1f, 0f), f.y), Mathf.Lerp(X(0f, 1f), X(1f, 1f), f.y), f.z) * 2f - 1f;
    }

    static float Smooth(float a, float b, float v)
    {
        v = Mathf.Clamp01((v - a) / (b - a));
        return v * v * (3f - 2f * v);
    }

    static Color Painted(Vector3 p, Vector3 n, byte look, float lies)
    {
        static Color C(float r, float g, float b) => new(r, g, b);
        static Color L(Color a, Color b, float t) => Color.Lerp(a, b, Mathf.Clamp01(t));
        static Color M(Color a, float k) => new(a.r * k, a.g * k, a.b * k);
        float fresh = (look & 3) / 3f, tone = (look >> 2 & 7) / 7f, soft = (look & 32) != 0 ? 1f : 0f;
        bool heap = (look & 128) != 0, column = !heap && (look & 64) != 0;
        Vector3 By(float x, float y, float z) => new(p.x / x, p.y / y, p.z / z);
        float broad = RockNoise(By(19f, 26f, 19f)), patch = RockNoise(By(6.5f, 6.5f, 6.5f) + Vector3.one * 4f), up = 1f - Mathf.Abs(n.y);
        Color old = C(0.215f, 0.18f, 0.14f), dark = C(0.07f, 0.061f, 0.052f), pale = C(0.4f, 0.352f, 0.285f), rust = C(0.235f, 0.125f, 0.075f), turf = M(L(C(0.07f, 0.105f, 0.03f), C(0.13f, 0.135f, 0.045f), 0.5f + patch), 1f);
        var c = M(L(old, rust, soft * Mathf.Clamp01(0.5f + 0.4f * broad)), column ? 0.55f + 0.75f * tone : 0.9f + 0.18f * tone);
        c = M(c, 1f + 0.3f * broad + 0.2f * patch + 0.2f * RockNoise(new Vector3(p.x / 120f, (p.y + 0.06f * p.x) / 4.2f, p.z / 120f)));
        if (heap) c = M(L(old, pale, 0.2f), 0.72f + 0.25f * patch);
        float dirty = heap ? 0f : Mathf.Clamp01(0.3f + 1.05f * RockNoise(By(2.3f, 46f, 2.3f)) + 0.5f * broad) * Mathf.Clamp01(1.15f - Mathf.Abs(n.y));
        c = L(c, dark, 0.8f * dirty * (1f - fresh));
        c = L(c, M(pale, 0.88f + 0.24f * tone), fresh * (soft > 0.5f ? 0.35f : 0.8f));
        float moss = Mathf.Clamp01((n.y - 0.12f) * 1.5f + 0.75f * broad + 0.4f * patch - 0.2f) * (1f - fresh) * Smooth(5f, 14f, p.y);
        c = L(c, C(0.105f, 0.115f, 0.045f), (heap ? 0.45f : 0.62f) * moss);
        float grass = Smooth(0.52f, 0.74f, n.y + 0.22f * patch + (heap ? -0.3f + 0.5f * broad : 0f)) * Smooth(4.5f, 9f, p.y) * (1f - 0.95f * fresh);
        c = L(c, turf, grass);
        float colony = heap ? 0f : Mathf.Clamp01(RockNoise(By(31f, 19f, 31f) + Vector3.one * 60f) * 2.6f - 0.95f) * Smooth(14f, 24f, p.y) * Smooth(190f, 120f, p.y), drips = Smooth(0.15f, 0.6f, RockNoise(By(1.5f, 13f, 1.5f) + Vector3.one * 30f));
        c = L(c, C(0.62f, 0.6f, 0.53f), 0.6f * colony * Mathf.Max(drips * Mathf.Clamp01(up * 1.4f), Smooth(0.55f, 0.8f, n.y) * Mathf.Clamp01(0.4f + patch)) * (1f - 0.6f * grass));
        c = M(c, Mathf.Lerp(0.42f, 1.04f, lies));
        float band = 1.9f + 0.7f * patch;
        c = L(c, C(0.013f, 0.013f, 0.012f), 0.95f * (1f - Smooth(band - 0.5f, band + 0.35f, p.y)));
        static float G(float v) => Mathf.Pow(Mathf.Clamp01(v), 1f / 2.2f);
        return new Color(G(c.r), G(c.g), G(c.b));
    }

    sealed class RockSkin
    {
        public Vector3[] at;
        public int[] tris;
        public byte[] look, open;
    }

    static List<Vector2> doorSeenFrom;

    static (List<Part> stood, Vista seen, Vista coarse) DoorRocks()
    {
        Vector3 fire = At(door.At("fire")), landing = At(door.At("landing"));
        Vector3 At(Vector2 p) => new(p.x, Mathf.Max(0f, doorGround.Height(p.x, p.y)) + 1.7f, p.y);
        var way = WayUp(door);
        float Off(Vector2 p, float round) => OffLine(way, p) - round;
        var beach = new List<Vector3> { fire, landing, At(door.At("camp")), At(new Vector2(landing.x + 10f, landing.z + 90f)), At(new Vector2(landing.x + 10f, landing.z - 90f)), new(landing.x - 60f, 1.6f, landing.z) };
        var eyes = new List<Vector3>(beach);
        for (int k = 0; k < way.Length; k += 3) eyes.Add(At(way[k]) + Vector3.up * 6f);
        eyes.Add(At(way[^1]) + Vector3.up * 4f);
        var parts = new List<Part>();
        Vista seen = new(), coarse = new();
        int near = 0;
        using var r = new BinaryReader(File.OpenRead(Path.Combine(door.folder, "rock.bin")));
        Vector3 Read() => new(r.ReadSingle(), r.ReadSingle(), r.ReadSingle());
        var shift = new Vector3(DoorShift, 0f, DoorShift);
        for (int n = r.ReadInt32(); n > 0; n--)
        {
            bool columns = r.ReadBoolean();
            var skins = new RockSkin[3];
            for (int l = 0; l < 3; l++)
            {
                int corners = r.ReadInt32(), faces = r.ReadInt32();
                skins[l] = new RockSkin { at = new Vector3[corners], tris = new int[faces * 3] };
                for (int k = 0; k < corners; k++) skins[l].at[k] = Read() + shift;
                for (int k = 0; k < faces * 3; k++) skins[l].tris[k] = r.ReadInt32();
                skins[l].look = r.ReadBytes(faces);
                skins[l].open = r.ReadBytes(corners);
            }
            var fine = skins[0];
            if (fine.at.Length == 0) continue;
            Vector3 lo = fine.at.Aggregate(Vector3.Min), hi = fine.at.Aggregate(Vector3.Max), mid = (lo + hi) * 0.5f;
            bool walked = fine.at.Any(p => Off(new Vector2(p.x, p.z), 13f) < 0f && p.y > doorGround.Height(p.x, p.z) - 4f && p.y < doorGround.Height(p.x, p.z) + 16f) || beach.Any(e => new Vector2(mid.x - e.x, mid.z - e.z).magnitude < 60f);
            IEnumerable<(Vector3 a, Vector3 b, Vector3 c, Vector3 n, Color own, Color ca, Color cb, Color cc)> Faces(RockSkin s)
            {
                for (int t = 0; t < s.look.Length; t++)
                {
                    int i = s.tris[t * 3], j = s.tris[t * 3 + 1], k = s.tris[t * 3 + 2];
                    Vector3 a = s.at[i], b = s.at[j], c = s.at[k], m = (a + b + c) / 3f, n = Vector3.Cross(b - a, c - a).normalized;
                    if (m.y < -3f) continue;
                    Color Tint(int v) => Painted(Vector3.Lerp(s.at[v], m, 0.35f) - shift, n, s.look[t], s.open[v] / 255f);
                    yield return (a, b, c, n, Painted(m - shift, n, s.look[t], (s.open[i] + s.open[j] + s.open[k]) / 765f), Tint(i), Tint(j), Tint(k));
                }
            }
            if (walked)
            {
                var foot = new Vector3(mid.x, lo.y, mid.z);
                var levels = skins.Select(s =>
                {
                    var soup = new Soup();
                    foreach (var f in Faces(s))
                    {
                        static float Q(float v) => Mathf.Round(v * 28f) / 28f;
                        var tint = new Color(Q(f.own.r), Q(f.own.g), Q(f.own.b));
                        soup.Add(f.a - foot, f.b - foot, f.c - foot, Look($"rock {tint.r:0.000} {tint.g:0.000} {tint.b:0.000}", tint), 0);
                    }
                    return soup;
                }).ToArray();
                near += levels[0].Triangles;
                parts.Add(new Part { corner = foot, turn = Quaternion.identity, name = "rock", levels = levels, fine = true });
                continue;
            }
            float off = beach.Min(e => (Vector3.Max(lo, Vector3.Min(hi, e)) - e).magnitude);
            void Told(Vista to, int level)
            {
                foreach (var f in Faces(skins[level]))
                {
                    var m = (f.a + f.b + f.c) / 3f;
                    if (eyes.Exists(e => Vector3.Dot(f.n, e - m) > 0f)) to.Add(f.a, f.b, f.c, f.ca, f.cb, f.cc);
                }
                foreach (var f in Faces(skins[2]))
                {
                    var m = (f.a + f.b + f.c) / 3f;
                    if (m.y > 0f && !eyes.Exists(e => Vector3.Dot(f.n, e - m) > 0f)) to.Add(f.a, f.b, f.c, f.ca, f.cb, f.cc);
                }
            }
            bool arch = columns && mid.x < DoorShift - 200f;
            int own = arch || off < 170f ? 0 : off < 520f ? 1 : 2;
            Told(seen, own);
            Told(coarse, Mathf.Min(2, arch && off < 620f ? 1 : own + 1));
        }
        if (Ledge(parts) is { } ledge)
        {
            parts.Add(ledge);
            parts.Add(HighPlace());
        }
        Console.WriteLine($"maker: the ring: {parts.Count} squares to walk by, {near} faces; {seen.Triangles} only seen, {coarse.Triangles} on a phone");
        int shapes = r.ReadInt32();
        var stone = new Soup[shapes];
        for (int s = 0; s < shapes; s++)
        {
            var at = new Vector3[r.ReadInt32()];
            for (int k = 0; k < at.Length; k++) at[k] = Read();
            var faces = new int[r.ReadInt32()];
            for (int k = 0; k < faces.Length; k++) faces[k] = r.ReadInt32();
            stone[s] = new Soup();
            int look = Look("rock 0.470 0.430 0.380", new Color(0.47f, 0.43f, 0.38f));
            for (int k = 0; k + 2 < faces.Length; k += 3) stone[s].Add(at[faces[k]], at[faces[k + 1]], at[faces[k + 2]], look, 0);
        }
        int kept = 0;
        for (int n = r.ReadInt32(); n > 0; n--)
        {
            var at = Read() + shift;
            var turn = new Quaternion(r.ReadSingle(), r.ReadSingle(), r.ReadSingle(), r.ReadSingle());
            float size = r.ReadSingle();
            int shape = r.ReadByte();
            r.ReadBoolean();
            var p = new Vector2(at.x, at.z);
            bool close = Off(p, 9f) < 0f && Off(p, 3f) > 0f || beach.Any(e => new Vector2(p.x - e.x, p.y - e.z).magnitude < 80f);
            if (!close || size < 0.45f || at.y < -1f || kept > 900) continue;
            kept++;
            parts.Add(new Part { corner = at, turn = turn, size = size, name = "stones", fine = true, levels = new[] { stone[shape], size > 1.2f ? stone[shape] : new Soup(), new Soup() } });
        }
        Console.WriteLine($"maker: {kept} fallen stones");
        return (parts, seen, coarse);
    }

    static Part Ledge(List<Part> rocks)
    {
        var line = doorGround.overHollow;
        if (line.Length < 4) return null;
        var tops = rocks.SelectMany(p => p.levels[0].corners.Select(c => c + p.corner)).Where(c => line.Any(w => (w.at - new Vector2(c.x, c.z)).sqrMagnitude < 9f)).ToList();
        var up = line.Select(w => tops.Where(c => (w.at - new Vector2(c.x, c.z)).sqrMagnitude < 1.7f && c.y < w.high + 0.9f).Select(c => c.y).DefaultIfEmpty(w.high).Max()).ToArray();
        for (int turn = 0; turn < 2; turn++) up = up.Select((_, i) => up.Skip(Mathf.Max(0, i - 2)).Take(5).Max()).ToArray();
        for (int turn = 0; turn < 3; turn++) up = up.Select((_, i) => up.Skip(Mathf.Max(0, i - 3)).Take(7).Average()).ToArray();
        for (int i = 1; i < up.Length; i++) up[i] = Mathf.Max(up[i], up[i - 1] - 0.6f * (line[i].at - line[i - 1].at).magnitude);
        for (int i = up.Length - 2; i >= 0; i--) up[i] = Mathf.Max(up[i], up[i + 1] - 0.6f * (line[i].at - line[i + 1].at).magnitude);
        highPlace = new Vector3(341.2f, up[^1] + 0.12f, 631.2f);
        bool Clear(Vector3 c) => !(new Vector2(c.x - highPlace.x, c.z - highPlace.z).magnitude < HighWide + 0.5f && c.y > highPlace.y - 0.7f && c.y < highPlace.y + 5f) && !Enumerable.Range(0, line.Length).Any(i => c.y > up[i] + 0.06f && c.y < up[i] + 2.7f && (line[i].at - new Vector2(c.x, c.z)).sqrMagnitude < 1.7f * 1.7f);
        foreach (var p in rocks.Where(p => p.name == "rock" && line.Any(w => (w.at - new Vector2(p.corner.x, p.corner.z)).sqrMagnitude < 2500f)))
            for (int l = 0; l < 2; l++)
            {
                var own = p.levels[l];
p.levels[l] = own.Split(t =>
                {
                    var m = (own.corners[own.triangles[t * 3]] + own.corners[own.triangles[t * 3 + 1]] + own.corners[own.triangles[t * 3 + 2]]) / 3f + p.corner;
                    return Enumerable.Range(0, line.Length).Any(i => Mathf.Abs(m.y - up[i]) < 9f && (line[i].at - new Vector2(m.x, m.z)).sqrMagnitude < 49f) || (new Vector2(m.x - highPlace.x, m.z - highPlace.z).magnitude < HighWide + 3f && Mathf.Abs(m.y - highPlace.y) < 9f) ? 1.1f : 0f;
                }, 5);
                var cut = p.levels[l];
                p.levels[l] = cut.Where(t => Clear((cut.corners[cut.triangles[t * 3]] + cut.corners[cut.triangles[t * 3 + 1]] + cut.corners[cut.triangles[t * 3 + 2]]) / 3f + p.corner) && Enumerable.Range(0, 3).All(k => Clear(cut.corners[cut.triangles[t * 3 + k]] + p.corner)));
            }
        var foot = new Vector3(line[0].at.x, up.Min() - 1f, line[0].at.y);
        var s = new Soup();
        int[] looks = { Look("rock 0.430 0.380 0.310", new Color(0.43f, 0.38f, 0.31f)), Look("rock 0.390 0.350 0.290", new Color(0.39f, 0.35f, 0.29f)) };
        Vector3 At(int i, float side, float down)
        {
            Vector2 a = line[Mathf.Max(0, i - 2)].at, b = line[Mathf.Min(line.Length - 1, i + 2)].at, w = (b - a).normalized, p = line[i].at + new Vector2(w.y, -w.x) * (side * (1.75f + 0.35f * TestGround.Hash(i, side > 0f ? 3 : 4, 8801)));
            return new Vector3(p.x, up[i] + 0.04f - down, p.y) - foot;
        }
        for (int i = 1; i < line.Length; i++)
        {
            int look = looks[i / 3 % 2];
            void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d)
            {
                s.Add(a, b, c, look, 0);
                s.Add(a, c, d, look, 0);
            }
            Quad(At(i - 1, -1f, 0f), At(i, -1f, 0f), At(i, 1f, 0f), At(i - 1, 1f, 0f));
            Quad(At(i - 1, 1f, 0f), At(i, 1f, 0f), At(i, 1f, 1.6f), At(i - 1, 1f, 1.6f));
            Quad(At(i, -1f, 0f), At(i - 1, -1f, 0f), At(i - 1, -1f, 1.6f), At(i, -1f, 1.6f));
        }
        return new Part { corner = foot, turn = Quaternion.identity, name = "rock", levels = new[] { s, s, new Soup() }, fine = true };
    }

    const float HighWide = 5.6f;
    static Vector3 highPlace;

    static float HighRim(float a) => HighWide * (0.86f + 0.09f * Mathf.Sin(a * 2f + 0.7f) + 0.06f * Mathf.Sin(a * 5f + 2f));

    static float HighTurf(float x, float z)
    {
        float far = new Vector2(x - highPlace.x, z - highPlace.z).magnitude;
        return highPlace.y - 0.012f * far * far + 0.07f * TestGround.Noise(x / 2.1f, z / 2.1f, 8811);
    }

    static object Lawn()
    {
        const int side = 25;
        const float step = 0.5f;
        float x0 = highPlace.x - step * (side / 2), z0 = highPlace.z - step * (side / 2);
        float[] heights = new float[side * side], grass = new float[side * side];
        for (int k = 0; k < side * side; k++)
        {
            float x = x0 + k % side * step, z = z0 + k / side * step, dx = x - highPlace.x, dz = z - highPlace.z, far = Mathf.Sqrt(dx * dx + dz * dz), rim = HighRim(Mathf.Atan2(dz, dx));
            heights[k] = R(HighTurf(x, z));
            float worn = Smooth(0.5f, 1.5f, new Vector2(x - HighSeat.x - 0.7f, (z - HighSeat.z) * 0.7f).magnitude), trod = Smooth(0.3f, 1f, Mathf.Abs(dz - 0.5f - 0.6f * Smooth(-3f, 0f, dx)) + (dx > 2.2f ? 9f : 0f));
            grass[k] = R(Mathf.Clamp01((rim - 0.35f - far) / 0.6f) * worn * trod * (0.7f + 0.3f * TestGround.Noise(x / 1.3f, z / 1.3f, 8812)));
        }
        return new { x = R(x0), z = R(z0), step, wide = side, heights, grass };
    }

    static Vector3 HighSeat => new(highPlace.x + 2.7f, 0f, highPlace.z - 0.6f);

    static Part HighPlace()
    {
        var s = new Soup();
        var bare = new Soup();
        int[] turf = { Look("turf 0.300 0.360 0.150", new Color(0.3f, 0.36f, 0.15f)), Look("turf 0.310 0.365 0.155", new Color(0.31f, 0.365f, 0.155f)), Look("turf 0.340 0.340 0.180", new Color(0.34f, 0.34f, 0.18f)) };
        int[] stone = { Look("rock 0.430 0.380 0.310", new Color(0.43f, 0.38f, 0.31f)), Look("rock 0.390 0.350 0.290", new Color(0.39f, 0.35f, 0.29f)) };
        const int sides = 32, rings = 6;
        Vector3 On(int r, int k)
        {
            float a = 6.2832f * (k % sides) / sides, far = HighRim(a) * r / rings, x = highPlace.x + Mathf.Cos(a) * far, z = highPlace.z + Mathf.Sin(a) * far;
            return new Vector3(x - highPlace.x, HighTurf(x, z) - highPlace.y, z - highPlace.z);
        }
        Vector3 Under(int k, float down, float out_)
        {
            var p = On(rings, k);
            float more = 1f + out_ + 0.09f * TestGround.Hash(k % sides, (int)(down * 10f), 8813);
            return new Vector3(p.x * more, p.y - down * (1f + 0.25f * TestGround.Hash(k % sides, 7, 8814)), p.z * more);
        }
        foreach (var to in new[] { s, bare })
            for (int k = 0; k < sides; k++)
            {
                for (int r = 0; r < rings; r++)
                {
                    Vector3 a = On(r, k), b = On(r, k + 1), c = On(r + 1, k + 1), d = On(r + 1, k), m = (a + b + c + d) * 0.25f + highPlace;
                    float worn = new Vector2(m.x - HighSeat.x - 0.7f, (m.z - HighSeat.z) * 0.7f).magnitude;
                    int look = worn < 1f || r == rings - 1 && k % 3 == 0 ? turf[2] : turf[(k * 5 + r * 3) % 7 < 4 ? 0 : 1];
                    to.Add(a, c, b, look, Soup.Curved);
                    to.Add(a, d, c, look, Soup.Curved);
                }
                float[] downs = { 0.02f, 0.5f, 1.5f, 3f }, outs = { 0.01f, 0.07f, 0.03f, -0.12f };
                for (int l = 1; l < downs.Length; l++)
                {
                    Vector3 a = Under(k, downs[l - 1], outs[l - 1]), b = Under(k + 1, downs[l - 1], outs[l - 1]), c = Under(k + 1, downs[l], outs[l]), d = Under(k, downs[l], outs[l]);
                    to.Add(a, c, b, stone[(k + l) % 2], 0);
                    to.Add(a, d, c, stone[(k + l) % 2], 0);
                }
            }
        foreach (var to in new[] { s, bare }) Seat(to);
        Console.WriteLine($"maker: the place over the arch: {highPlace}, its seat {HighSeat.x:0.00} {HighTurf(HighSeat.x, HighSeat.z) + 0.41f:0.00} {HighSeat.z:0.00}, {s.Triangles} faces");
        return new Part { corner = highPlace, turn = Quaternion.identity, name = "the high place", levels = new[] { s, bare, bare }, fine = true };
    }

    static void Seat(Soup s)
    {
        int rough = Look("rock 0.460 0.420 0.350", new Color(0.46f, 0.42f, 0.35f)), worn = Look("rock 0.580 0.540 0.460", new Color(0.58f, 0.54f, 0.46f)), moss = Look("rock 0.360 0.370 0.220", new Color(0.36f, 0.37f, 0.22f));
        Vector2[] section = { new(-0.62f, -0.3f), new(-0.6f, 0.55f), new(-0.52f, 1.02f), new(-0.36f, 1f), new(-0.24f, 0.7f), new(-0.17f, 0.46f), new(0.08f, 0.41f), new(0.27f, 0.43f), new(0.36f, 0.36f), new(0.42f, -0.3f) };
        const int stations = 13;
        const float half = 1.05f;
        float foot = HighTurf(HighSeat.x, HighSeat.z) - highPlace.y;
        Vector3 On(int j, int i)
        {
            float side = -half + 2f * half * j / (stations - 1), end = Mathf.Abs(side) / half, sat = Mathf.Exp(-Mathf.Pow((Mathf.Abs(side) - 0.42f) / 0.2f, 2f));
            var p = section[i];
            float up = p.y, on = p.x;
            if (i is >= 1 and <= 4) up *= 1f - 0.3f * Mathf.Pow(end, 4f) + 0.05f * TestGround.Hash(j, i, 8815);
            if (i is 5 or 6 or 7) up += 0.1f * Mathf.Pow(end, 6f) - 0.045f * sat;
            if (i is 8 or 9) on -= 0.1f * Mathf.Pow(end, 4f) - 0.02f * TestGround.Hash(j, i, 8816);
            if (i == 0 || i == 1) on += 0.06f * TestGround.Hash(j, i, 8817);
            return new Vector3(HighSeat.x - highPlace.x + on, foot + up, HighSeat.z - highPlace.z + side + 0.03f * TestGround.Hash(j, i, 8818));
        }
        for (int j = 1; j < stations; j++)
            for (int i = 1; i < section.Length; i++)
            {
                int look = i is 6 or 7 or 8 && j > 1 && j < stations - 1 ? worn : i is 2 or 3 && (j * 3 + i) % 4 != 0 ? moss : rough;
                byte kind = i is 6 or 7 or 8 ? Soup.Curved : (byte)0;
                Vector3 a = On(j - 1, i - 1), b = On(j - 1, i), c = On(j, i), d = On(j, i - 1);
                s.Add(a, c, b, look, kind);
                s.Add(a, d, c, look, kind);
            }
        foreach (int j in new[] { 0, stations - 1 })
            for (int i = 2; i < section.Length; i++)
            {
                Vector3 a = On(j, 0), b = On(j, i - 1), c = On(j, i);
                s.Add(a, j == 0 ? b : c, j == 0 ? c : b, rough, 0);
            }
    }

    static Part DoorRaised()
    {
        var s = new Soup();
        var fire = door.At("fire");
        var foot = new Vector3(fire.x, 0f, fire.y);
        using var r = new BinaryReader(File.OpenRead(Path.Combine(door.folder, "raised.bin")));
        void Some(int look, bool flame)
        {
            for (int n = r.ReadInt32(); n > 0; n -= 3)
            {
                Vector3 P() => new Vector3(r.ReadSingle() + DoorShift, r.ReadSingle(), r.ReadSingle() + DoorShift) - foot;
                Vector3 a = P(), b = P(), c = P();
                if (new Vector2(a.x, a.z).magnitude > 4.4f) s.Add(a, b, c, look, 0);
            }
        }
        for (int k = r.ReadInt32(); k > 0; k--)
        {
            string look = KitMesh.Outdoors(r.ReadString());
            Some(Look(look), false);
        }
        Some(Look("the thatch", new Color(0.62f, 0.52f, 0.34f)), false);
        return new Part { corner = foot, turn = Quaternion.identity, name = "the camp and the yards", levels = Levels(s) };
    }

    static List<Part> DoorShip()
    {
        var at = door.At("anchorage");
        var d = new ShipDress { sailsSet = false, braced = 8f };
        var turn = Quaternion.Euler(0f, 74f, 0f);
        var corner = new Vector3(at.x + 26f, -ShipPlan.Waterline, at.y + 34f);
        var all = new List<Part>();
        foreach (var p in ShipMade.Pieces(d).Where(p => p.name != "rooms"))
        {
            var foot = p.mast < 0 ? Vector3.zero : new Vector3(0f, 0f, ShipPlan.Masts[p.mast].z);
            var own = p.turns ? Quaternion.Euler(0f, d.braced, 0f) : Quaternion.identity;
            var m = new KitMesh();
            m.Add(p.recipe, Vector3.zero, Quaternion.identity, false);
            all.Add(new Part { recipe = p.recipe, corner = corner + turn * (foot - own * foot), turn = turn * own, name = "the ship", fine = true, levels = Levels(SoupOf(m), false, 3f) });
            shipLit.Add((p.recipe, corner + turn * (foot - own * foot), turn * own, false));
        }
        return all;
    }
}
