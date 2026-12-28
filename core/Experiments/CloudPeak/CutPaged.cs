// An island cut in two (brief 421) for its own page (tools/cut-page): `cut-page <folder> <seed> <cut>` writes isle.json and isle.bin: the game's rock a piece at a time (CutCliffs), finer where one comes near; the ground as the game's plan holds it; how high a body stands at every place (CutIsle.StandsOn); the cut's middle and its two walls at the water; where trees, birds' ledges and the ways are; and what CutWind answers at some hundreds of places, for the page's copy of it to be held to.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using UnityEngine;

public sealed class CutPaged
{
    const float StandCell = 1.5f, AlongStep = 1f, TreesApart = 8.5f, Deepest = 40f, High = 440f;

    readonly CutIsle isle;
    readonly CutCliffs rock;
    readonly MemoryStream bytes = new();
    readonly StringBuilder told = new("{");

    CutPaged(int seed, float cut)
    {
        var made = new CutDrawn(seed, cut, Vector2.zero);
        (isle, rock) = (made.isle, made.rock);
    }

    static string N(float v) => v.ToString("0.####", CultureInfo.InvariantCulture);
    static string P(Vector2 p) => $"[{N(p.x)},{N(p.y)}]";
    static string P(Vector3 p) => $"[{N(p.x)},{N(p.y)},{N(p.z)}]";

    void Say(string name, string value) => told.Append(told.Length > 1 ? ",\n" : "\n").Append($"\"{name}\":{value}");

    void Blob<T>(string name, T[] values) where T : struct
    {
        while (bytes.Length % 4 != 0) bytes.WriteByte(0);
        Say(name, $"[{bytes.Length},{values.Length}]");
        bytes.Write(MemoryMarshal.AsBytes<T>(values));
    }

    static ushort Kept(float y) => (ushort)Mathf.Clamp(Mathf.RoundToInt((y + Deepest) / (High + Deepest) * 65535f), 0, 65535);

    bool Finer(CliffKey key)
    {
        var m = key.Middle;
        var flat = new Vector2(m.x, m.z);
        float round = key.Size * 0.8f;
        var (u, v) = isle.In(flat);
        if ((m - isle.stone).magnitude < 26f + round) return true;
        if (key.level == CliffKey.Coarsest) return Mathf.Abs(v) < isle.longHalf + 20f && Mathf.Abs(u - isle.MidAt(v, m.y)) < isle.HalfWide(u, v, m.y) + round * 0.6f && m.y < 45f + round || isle.ravine.Near(flat).off < 16f + round && m.y < isle.RavineFloor(isle.ravine.Near(flat).along) + 40f + round || (flat - isle.landing).magnitude < 90f + round && m.y < 60f + round;
        return (flat - isle.BeachMiddle).magnitude < 24f + round && m.y < 14f + round;
    }

    void Rock()
    {
        var shown = new List<CliffKey>();
        void Take(CliffKey key)
        {
            var under = key.level < CliffKey.Near ? rock.Chunks.Under(key) : Array.Empty<CliffKey>();
            if (under.Length > 0 && Finer(key)) foreach (var k in under) Take(k);
            else shown.Add(key);
        }
        foreach (var key in rock.Chunks.At(CliffKey.Coarsest)) Take(key);
        var pieces = new CliffPiece[shown.Count];
        LowWork.For(0, shown.Count, k => pieces[k] = rock.Piece(shown[k], out _));
        var corners = new List<byte>();
        var tris = new List<ushort>();
        var rows = new List<string>();
        for (int k = 0; k < pieces.Length; k++)
        {
            var p = pieces[k];
            if (p.rock.tris.Length == 0) continue;
            Vector3 lo = p.lo - Vector3.one * 0.01f, size = Vector3.Max(p.hi - p.lo, Vector3.one) + Vector3.one * 0.02f;
            rows.Add($"[{N(lo.x)},{N(lo.y)},{N(lo.z)},{N(size.x)},{N(size.y)},{N(size.z)},{corners.Count / 16},{p.rock.corners.Length},{tris.Count},{p.rock.tris.Length}]");
            for (int c = 0; c < p.rock.corners.Length; c++)
            {
                var at = p.rock.corners[c];
                var way = p.rock.Way(c);
                void Two(float share)
                {
                    int q = Mathf.Clamp(Mathf.RoundToInt(share * 65535f), 0, 65535);
                    corners.Add((byte)(q & 255));
                    corners.Add((byte)(q >> 8));
                }
                Two((at.at.x - lo.x) / size.x);
                Two((at.at.y - lo.y) / size.y);
                Two((at.at.z - lo.z) / size.z);
                Two(0f);
                foreach (float n in new[] { way.x, way.y, way.z, 0f }) corners.Add((byte)Mathf.RoundToInt(n * 127f + 128f));
                corners.AddRange(new[] { at.look.r, at.look.g, at.look.b, at.look.a });
            }
            foreach (int t in p.rock.tris) tris.Add((ushort)t);
        }
        Blob("corners", corners.ToArray());
        Blob("tris", tris.ToArray());
        Say("pieces", $"[{string.Join(",", rows)}]");
        Console.WriteLine($"{rows.Count} pieces, {tris.Count / 3} triangles, {corners.Count / 16} corners");
    }

    void Ground()
    {
        float step = CutLand.Step(isle);
        int n = Mathf.RoundToInt(isle.half * 2f / step) + 1;
        var high = new ushort[n * n];
        LowWork.For(0, n, j =>
        {
            for (int i = 0; i < n; i++) high[j * n + i] = Kept(rock.Drawn(i * step - isle.half, j * step - isle.half));
        });
        Say("ground", $"{{\"n\":{n},\"step\":{N(step)}}}");
        Blob("high", high);
        int m = Mathf.FloorToInt(isle.half * 2f / StandCell);
        var stands = new ushort[m * m];
        LowWork.For(0, m, j =>
        {
            for (int i = 0; i < m; i++)
            {
                var p = new Vector2(i * StandCell - isle.half, j * StandCell - isle.half);
                float drawn = rock.Drawn(p.x, p.y);
                stands[j * m + i] = Kept(isle.Off(p) < -150f ? drawn : isle.StandsOn(p, drawn));
            }
        });
        Say("stand", $"{{\"n\":{m},\"step\":{N(StandCell)}}}");
        Blob("stands", stands);
    }

    void Cut()
    {
        int n = Mathf.CeilToInt(isle.longHalf * 1.3f / AlongStep);
        var line = new float[(2 * n + 1) * 4];
        for (int k = 0; k <= 2 * n; k++)
        {
            float v = (k - n) * AlongStep, mid = isle.Mid(v);
            (line[4 * k], line[4 * k + 1], line[4 * k + 2], line[4 * k + 3]) = (mid, Mathf.Min(isle.HalfWide(mid + 1f, v, 1f), isle.HalfWide(mid + 1f, v, 4f)), Mathf.Min(isle.HalfWide(mid - 1f, v, 1f), isle.HalfWide(mid - 1f, v, 4f)), 0.5f * (isle.HalfWide(mid + 1f, v, 4f) + isle.HalfWide(mid - 1f, v, 4f)));
        }
        Say("line", $"{{\"from\":{N(-n * AlongStep)},\"step\":{N(AlongStep)},\"n\":{2 * n + 1}}}");
        Blob("cut", line);
        var wind = new CutWind(isle);
        var asked = new List<string>();
        for (int k = 0; k < 400; k++)
        {
            float U(int c) => Seeded.Unit(421, k, c, 9);
            float v = (U(0) * 2f - 1f) * isle.longHalf * 1.25f;
            var at = isle.At(isle.Mid(v) + (U(1) * 2f - 1f) * 26f, v);
            var open = IslandShape.Compass(U(2) * 360f) * (0.5f + 3f * U(3));
            double now = Math.Round(U(4) * 4000f, 2);
            var got = wind.At(at, open, open, now);
            asked.Add($"[{N(at.x)},{N(at.y)},{N(open.x)},{N(open.y)},{now.ToString(CultureInfo.InvariantCulture)},{N(got.x)},{N(got.y)},{N(wind.Fallen(at, open, now).dark)},{N(wind.Swell(at, open))}]");
        }
        Say("asked", $"[{string.Join(",", asked)}]");
        var falls = Enumerable.Range(0, 600).Select(slot => $"[{N(Seeded.Unit(isle.seed, slot, 0, 4211))},{N(Seeded.Unit(isle.seed, slot, 0, 4212))}]");
        Say("falls", $"[{string.Join(",", falls)}]");
    }

    void Grown()
    {
        int m = Mathf.CeilToInt(isle.half / TreesApart), wide = 2 * m + 1;
        var stood = new float[wide * wide][];
        LowWork.For(0, wide * wide, k =>
        {
            int i = k % wide, j = k / wide;
            float U(int c) => Seeded.Unit(isle.seed, i, j, 7000 + c);
            var p = new Vector2(i - m + 0.85f * U(0), j - m + 0.85f * U(1)) * TreesApart;
            if (Mathf.Abs(p.x) > isle.half - 20f || Mathf.Abs(p.y) > isle.half - 20f || isle.Off(p) < -110f) return;
            float h = rock.Drawn(p.x, p.y), x = rock.Drawn(p.x + 3f, p.y) - rock.Drawn(p.x - 3f, p.y), z = rock.Drawn(p.x, p.y + 3f) - rock.Drawn(p.x, p.y - 3f), slope = Mathf.Sqrt(x * x + z * z) / 6f;
            float low = Mathf.Clamp01((isle.TopAt(p) - h - 8f) / 14f), clumps = Mathf.Clamp01(0.5f + 1.3f * isle.Lumps(p.x / 95f, 7f, p.y / 95f, 50) + 0.5f * isle.Lumps(p.x / 28f, 7f, p.y / 28f, 51));
            float wood = Mathf.Clamp01((h - 3f) / 4f) * (1f - Mathf.Clamp01((slope - 0.95f) / 0.5f)) * Mathf.Lerp(0.6f * clumps, 0.6f + 0.4f * clumps, low);
            if (h < 2.8f || U(2) > wood || isle.ravine.Near(p).off < 3f || (p - isle.landing).magnitude < 14f || (p - isle.BeachMiddle).magnitude < 26f || rock.Changed(p.x, p.y)) return;
            float kind = U(3) < 0.5f ? 0f : U(3) < 0.75f ? 1f : 2f;
            stood[k] = new[] { p.x, h, p.y, kind == 0f ? Mathf.Lerp(8f, 15f, U(4)) : Mathf.Lerp(5f, 9.5f, U(4)), kind, U(5) };
        });
        var trees = stood.Where(t => t != null).ToArray();
        Blob("trees", trees.SelectMany(t => t).ToArray());
        var ledges = new List<float>();
        for (int k = 0; k < 6000 && ledges.Count < 700 * 3; k++)
        {
            float U(int c) => Seeded.Unit(isle.seed, k, c, 7100);
            float v = (U(0) * 2f - 1f) * isle.longHalf * 0.9f, y = 9f + 150f * U(1) * U(1), hand = U(2) < 0.5f ? 1f : -1f, u = isle.MidAt(v, y);
            float w = isle.HalfWide(u + hand, v, y);
            for (float o = w - 6f; o < w + 16f; o += 0.5f)
            {
                var p = isle.At(u + hand * o, v);
                var at = new Vector3(p.x, y, p.y);
                if (isle.Rock(at) <= 0f) continue;
                float up = y;
                while (up < y + 9f && isle.Rock(new Vector3(p.x, up, p.y)) > 0f) up += 0.25f;
                if (up < y + 8.5f) ledges.AddRange(new[] { p.x, up, p.y });
                break;
            }
        }
        Blob("ledges", ledges.ToArray());
        Console.WriteLine($"{trees.Length} trees, {ledges.Count / 3} birds");
    }

    void Things()
    {
        Say("seed", isle.seed.ToString());
        foreach (var (name, v) in new[] { ("bearing", isle.bearing), ("half", isle.half), ("high_", isle.high), ("peak", isle.peak), ("longHalf", isle.longHalf), ("wideHalf", isle.wideHalf), ("beachAt", isle.beachAt), ("stoneAt", isle.stoneAt), ("stoneHigh", isle.stoneHigh), ("side", isle.side), ("dip", CutIsle.Dip), ("deepest", Deepest), ("highest", High) }) Say(name, N(v));
        Say("along", P(isle.along));
        Say("across", P(isle.across));
        Say("stone", P(isle.stone));
        Say("turning", P(isle.cleft.First));
        Say("landing", P(isle.landing));
        Say("inland", P((isle.valleys[0].Along(isle.valleys[0].Length * 0.5f) - isle.landing).normalized));
        Say("beach", P(isle.BeachMiddle));
        Say("top", P(isle.top));
        Say("tint", $"[{N(isle.tint.r)},{N(isle.tint.g)},{N(isle.tint.b)}]");
        Say("ravine", $"[{string.Join(",", Enumerable.Range(0, 41).Select(k => P(isle.ravine.Along(isle.ravine.Length * k / 40f))))}]");
        var open = Enumerable.Range(0, 600).Select(k => isle.bearing - 30f + 0.1f * k).Where(a => isle.SeenThrough(a, 0.62f * isle.high)).ToList();
        Say("opens", $"[{N(open.First())},{N(open.Last())}]");
    }

    public static int Write(string folder, int seed, float cut)
    {
        var made = new CutPaged(seed, cut);
        made.Things();
        made.Rock();
        made.Ground();
        made.Cut();
        made.Grown();
        Directory.CreateDirectory(folder);
        File.WriteAllText(Path.Combine(folder, "isle.json"), made.told.Append("\n}\n").ToString());
        File.WriteAllBytes(Path.Combine(folder, "isle.bin"), made.bytes.ToArray());
        Console.WriteLine($"{made.bytes.Length / 1048576.0:0.0} MB");
        return 0;
    }
}
