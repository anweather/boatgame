using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using UnityEngine;

// A strange island for the walk page (`ash-garden`, `cap-wood`, `whale-bones`), or home's hill (`home-hill`, told by Hill/, the village below it laid coarse): read from the plain files Isle/ writes (told=<folder>), so that the maker needs no code of that branch. Its ground in the colours it was told, its rocks as things one can walk among, where the sea breaks round it, and what somebody left there (IsleThings). Its plants go past the maker as they are (page/flora.js).
public interface IColoured
{
    (Color colour, float grass) ColourAt(float x, float z);
    (float x0, float z0, float x1, float z1) Box { get; }
}

public static partial class Program
{
    sealed class IsleGround : ITestGround, IColoured
    {
        readonly float[] high;
        readonly byte[] fine, wide;
        readonly int side, fineWide, fineDeep, wideWide;
        readonly float step, fineStep, wideStep, fineX, fineZ;

        static readonly TestPalette colours = new(default, default, default, default, default, default, default, default, default, default);

        public IsleGround(string key, string folder, JsonElement said)
        {
            Key = key;
            side = said.GetProperty("side").GetInt32();
            step = said.GetProperty("step").GetSingle();
            Size = said.GetProperty("size").GetSingle();
            var f = said.GetProperty("fine");
            (fineX, fineZ, fineWide, fineDeep, fineStep) = (f.GetProperty("x").GetSingle(), f.GetProperty("z").GetSingle(), f.GetProperty("wide").GetInt32(), f.GetProperty("deep").GetInt32(), f.GetProperty("step").GetSingle());
            (wideWide, wideStep) = (said.GetProperty("whole").GetProperty("wide").GetInt32(), said.GetProperty("whole").GetProperty("step").GetSingle());
            var bytes = File.ReadAllBytes(Path.Combine(folder, "ground.bin"));
            high = new float[side * side];
            Buffer.BlockCopy(bytes, 0, high, 0, bytes.Length);
            fine = File.ReadAllBytes(Path.Combine(folder, "fine.bin"));
            wide = File.ReadAllBytes(Path.Combine(folder, "wide.bin"));
        }

        public string Key { get; }
        public float Size { get; }
        public float Water => 0f;
        public float WaterAt(float x, float z) => float.NegativeInfinity;
        public float Folded(float v) => v;
        public TestPalette Palette => colours;
        public TestLook Look(float x, float z, float height, float slope, float hollow) => default;
        public TestGroundScatter Scatter() => new();
        public (float x0, float z0, float x1, float z1) Box => (fineX, fineZ, fineX + (fineWide - 1) * fineStep, fineZ + (fineDeep - 1) * fineStep);

        public float Height(float x, float z)
        {
            float u = Mathf.Clamp(x / step, 0f, side - 1.001f), v = Mathf.Clamp(z / step, 0f, side - 1.001f);
            int i = (int)u, j = (int)v, k = j * side + i;
            return Mathf.Lerp(Mathf.Lerp(high[k], high[k + 1], u - i), Mathf.Lerp(high[k + side], high[k + side + 1], u - i), v - j);
        }

        public (Color colour, float grass) ColourAt(float x, float z)
        {
            var b = Box;
            bool near = x >= b.x0 && z >= b.z0 && x <= b.x1 && z <= b.z1;
            int i = near ? Mathf.RoundToInt((x - fineX) / fineStep) : Mathf.Clamp(Mathf.RoundToInt(x / wideStep), 0, wideWide - 1), j = near ? Mathf.RoundToInt((z - fineZ) / fineStep) : Mathf.Clamp(Mathf.RoundToInt(z / wideStep), 0, wideWide - 1), k = (j * (near ? fineWide : wideWide) + i) * 4;
            var of = near ? fine : wide;
            return (new Color(of[k] / 255f, of[k + 1] / 255f, of[k + 2] / 255f), of[k + 3] / 255f);
        }
    }

    static JsonElement isle;
    static string isleFolder;

    static MadePlace IslePlace(string key, string folder)
    {
        isleFolder = folder;
        isle = JsonDocument.Parse(File.ReadAllText(Path.Combine(folder, "isle.json"))).RootElement;
        var ground = new IsleGround(key, folder, isle);
        var shore = isle.GetProperty("shore").EnumerateArray().Select(p => new Vector2(p[0].GetSingle(), p[1].GetSingle())).ToArray();
        bool hill = key == HomeHill;
        if (hill) HomeIslandGround.Fill();
        return new MadePlace(key, () => hill ? PlaceList.Find(HomeVillageMade.Key).Plan : new SettlementPlan(key), () => ground, PlaceList.Find(HomeVillageMade.Key).kit)
        {
            ways = () => isle.GetProperty("trail").EnumerateArray().Select((r, i) => ($"path {i}", r.EnumerateArray().Select(p => new Vector2(p[0].GetSingle(), p[2].GetSingle())).ToArray(), 0.55f)),
            folk = _ => Array.Empty<PlacePerson>(), surf = shore.Length == 0 ? null : () => new[] { (Smooth(shore), 1.5f) },
        };
    }

    const string HomeHill = "home-hill";

    static Vector2[] Smooth(Vector2[] ring)
    {
        var out_ = ring;
        for (int round = 0; round < 2; round++) out_ = out_.Select((p, i) => (out_[(i + out_.Length - 1) % out_.Length] + p * 2f + out_[(i + 1) % out_.Length]) * 0.25f).ToArray();
        return out_.Append(out_[0]).ToArray();
    }

    const float RockCell = 11f;

    static IEnumerable<Part> IsleRocks(ITestGround ground)
    {
        Vector3 Foot((int x, int z) cell) => new((cell.x + 0.5f) * RockCell, Mathf.Round(ground.Height((cell.x + 0.5f) * RockCell, (cell.z + 0.5f) * RockCell)), (cell.z + 0.5f) * RockCell);
        static float Q(float v) => Mathf.Round(Mathf.Clamp01(v) * 24f) / 24f;
        var cells = new Dictionary<(int, int), Soup>();
        using var r = new BinaryReader(File.OpenRead(Path.Combine(isleFolder, "rocks.bin")));
        Vector3 V() => new(r.ReadSingle(), r.ReadSingle(), r.ReadSingle());
        while (r.BaseStream.Position < r.BaseStream.Length)
        {
            Vector3 a = V(), b = V(), c = V(), n = V(), own = V();
            var key = (Mathf.FloorToInt((a.x + b.x + c.x) / (3f * RockCell)), Mathf.FloorToInt((a.z + b.z + c.z) / (3f * RockCell)));
            if (!cells.TryGetValue(key, out var s)) cells[key] = s = new Soup();
            var foot = Foot(key);
            var tint = new Color(Q(own.x), Q(own.y), Q(own.z));
            bool turned = Vector3.Dot(Vector3.Cross(b - a, c - a), n) < 0f;
            s.Add(a - foot, (turned ? c : b) - foot, (turned ? b : c) - foot, Look($"rock {tint.r:0.000} {tint.g:0.000} {tint.b:0.000}", tint), 0);
        }
        foreach (var (key, s) in cells) yield return new Part { corner = Foot(key), turn = Quaternion.identity, name = "rock", levels = Levels(s) };
    }
}
