using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using UnityEngine;

// The starting cay, for the walk page's place `the-cay`: read from the plain files Cay/ writes (told=<folder>), so that the maker needs no code of that branch. Its ground, its palms, the wreck, the camp, the broken coral and the raft's frame as things one can walk among, home on the horizon as what is only seen, its smoke, and where the sea breaks. Everything 160 m along both ways from the cay's own middle; z is the way to the smoke.
public static partial class Program
{
    const string CayKey = "the-cay";

    sealed class CayGround : ITestGround
    {
        readonly float[] high;
        readonly int side;
        readonly float step;
        readonly JsonElement said;

        static readonly TestPalette colours = new(new Color(0.3f, 0.42f, 0.17f), new Color(0.46f, 0.49f, 0.24f), new Color(0.6f, 0.56f, 0.34f), new Color(0.6f, 0.52f, 0.38f), new Color(0.5f, 0.45f, 0.34f), new Color(0.72f, 0.68f, 0.58f), new Color(0.62f, 0.62f, 0.5f),
            new Color(0.42f, 0.39f, 0.34f), new Color(0.9f, 0.9f, 0.9f), new Color(0.86f, 0.78f, 0.6f));

        public CayGround(string folder, JsonElement said)
        {
            this.said = said;
            side = said.GetProperty("side").GetInt32();
            step = said.GetProperty("step").GetSingle();
            using var r = new BinaryReader(File.OpenRead(Path.Combine(folder, "ground.bin")));
            high = Enumerable.Range(0, side * side).Select(_ => r.ReadSingle()).ToArray();
        }

        public string Key => CayKey;
        public float Size => 320f;
        public float Water => 0f;
        public float WaterAt(float x, float z) => float.NegativeInfinity;
        public float Folded(float v) => v;
        public TestPalette Palette => colours;

        public float Height(float x, float z)
        {
            float u = Mathf.Clamp(x / step, 0f, side - 1.001f), v = Mathf.Clamp(z / step, 0f, side - 1.001f);
            int i = (int)u, j = (int)v, k = j * side + i;
            return Mathf.Lerp(Mathf.Lerp(high[k], high[k + 1], u - i), Mathf.Lerp(high[k + side], high[k + side + 1], u - i), v - j);
        }

        public TestLook Look(float x, float z, float height, float slope, float hollow)
        {
            float broken = TestGround.Noise(x / 4f, z / 4f, 8921), broad = TestGround.Noise(x / 13f, z / 13f, 8922), fine = TestGround.Noise(x / 0.8f, z / 0.8f, 8923);
            float own = z - Size * 0.5f, coral = Mathf.Clamp01((-own - 13f + 5f * broken) / 7f) * Mathf.Clamp01((2.1f - height) / 0.8f), grown = Mathf.Clamp01((height - 1.62f + 0.35f * broken + 0.25f * broad) / 0.5f) * Mathf.Clamp01((24f - Mathf.Abs(own + 4f)) / 9f) * (1f - coral);
            if (height < -0.05f) return new TestLook(Mathf.Clamp01(0.1f + 0.5f * coral), 0f, 0.4f * coral, 0f, 0f, sand: 1f - 0.4f * coral);
            return new TestLook(0f, 0f, 0.75f * coral, grown * Mathf.Clamp01(0.25f + 0.4f * fine) * 0.5f, Mathf.Clamp01(0.45f + 0.4f * broad), 0.25f * grown, 0f, 0f, (1f - coral * 0.75f) * (1f - grown));
        }

        public TestGroundScatter Scatter()
        {
            var s = new TestGroundScatter();
            int k = 0;
            foreach (var p in said.GetProperty("palms").EnumerateArray())
            {
                k++;
                var at = p.GetProperty("at");
                float tall = p.GetProperty("high").GetSingle(), x = at[0].GetSingle() + Size * 0.5f, z = at[2].GetSingle() + Size * 0.5f;
                s.trees.Add(new TestTree(new Vector3(x, Height(x, z) - 0.12f, z), tall, 2.4f + 0.16f * tall, tall * 0.03f + 0.08f, Mathf.Min(0.3f * tall, p.GetProperty("lean").GetSingle()), p.GetProperty("turn").GetSingle() * Mathf.Rad2Deg, 0.5f + 0.5f * TestGround.Hash(k, 3, 8924), TestTreeKind.Broadleaf, TestSpecies.Palm, 1f));
            }
            return s;
        }
    }

    static JsonElement cay;
    static string cayFolder;

    static MadePlace CayPlace(string folder)
    {
        cayFolder = folder;
        cay = JsonDocument.Parse(File.ReadAllText(Path.Combine(folder, "cay.json"))).RootElement;
        var ground = new CayGround(folder, cay);
        float half = ground.Size * 0.5f;
        var smoke = cay.GetProperty("smoke").EnumerateArray().Select(v => v.GetSingle()).ToArray();
        return new MadePlace(CayKey, () => new SettlementPlan(CayKey), () => ground, PlaceList.Find(HomeVillageMade.Key).kit)
        {
            folk = _ => Array.Empty<PlacePerson>(), column = new PlaceColumn(new Vector3(smoke[0] + half, smoke[1], smoke[2] + half), 5f, 150f, 0.12f, 0.75f, 0f),
            surf = () => new[] { (cay.GetProperty("breaks").EnumerateArray().Select(p => new Vector2(p[0].GetSingle() + half, p[1].GetSingle() + half)).ToArray(), 2.4f) },
        };
    }

    static (List<Part> stood, Vista home) CayThings(ITestGround ground)
    {
        float half = ground.Size * 0.5f;
        var shift = new Vector3(half, 0f, half);
        static float Q(float v, float steps) => Mathf.Round(Mathf.Clamp01(v) * steps) / steps;
        IEnumerable<(Vector3 a, Vector3 b, Vector3 c, Vector3 n, Color own)> Read(string file)
        {
            using var r = new BinaryReader(File.OpenRead(Path.Combine(cayFolder, file)));
            Vector3 V() => new(r.ReadSingle(), r.ReadSingle(), r.ReadSingle());
            while (r.BaseStream.Position < r.BaseStream.Length)
            {
                Vector3 a = V() + shift, b = V() + shift, c = V() + shift, n = V();
                var own = V();
                yield return Vector3.Dot(Vector3.Cross(b - a, c - a), n) < 0f ? (a, c, b, n, new Color(own.x, own.y, own.z)) : (a, b, c, n, new Color(own.x, own.y, own.z));
            }
        }
        var stood = new List<Part>();
        foreach (var cell in Read("things.bin").GroupBy(f => (Mathf.FloorToInt((f.a.x + f.b.x + f.c.x) / 36f), Mathf.FloorToInt((f.a.z + f.b.z + f.c.z) / 36f))))
        {
            var foot = new Vector3((cell.Key.Item1 + 0.5f) * 12f, 0f, (cell.Key.Item2 + 0.5f) * 12f);
            var s = new Soup();
            foreach (var f in cell)
            {
                var tint = new Color(Q(f.own.r, 28f), Q(f.own.g, 28f), Q(f.own.b, 28f));
                s.Add(f.a - foot, f.b - foot, f.c - foot, Look($"rock {tint.r:0.000} {tint.g:0.000} {tint.b:0.000}", tint), 0);
            }
            stood.Add(new Part { corner = foot, turn = Quaternion.identity, name = "what lies there", levels = Levels(s) });
        }
        var home = Vista.Of(Read("home.bin").Select(f => (f.a, f.b, f.c, new Color(Q(f.own.r, 12f), Q(f.own.g, 12f), Q(f.own.b, 12f)))), 2.2f);
        Console.WriteLine($"maker: the cay: {stood.Sum(p => p.levels[0].Triangles)} faces lie there, {home.Triangles} of home");
        return (stood, home);
    }
}
