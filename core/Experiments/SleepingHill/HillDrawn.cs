// A sleeping hill as the sea bench draws it for one eye (brief 407, tools/hill-bench): its ground fine near the eye and coarse far off, with the caves' openings left out of it, the tarn, the springs' brooks, the dark scrub of its flanks and the heath on its back. The ground's shading is the sea bench's own stand-in, not the game's Land.shader.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;

public sealed partial class HillDrawn
{
    const int Cells = 1024, Bed = 512;
    const float Ground = 0f, Leaf = 1f, Plain = 2f, Falling = 3f, Water = 4f;
    public const float FarFrom = 5200f;

    readonly SleepingHill hill;
    readonly float side;
    readonly Vector2 flat;
    readonly Vector3 eye;
    readonly float yaw, pitch;
    readonly List<float> vertices = new();
    readonly List<uint> triangles = new();

    public HillDrawn(SleepingHill hill, Vector3 eye, float yaw, float pitch)
    {
        (this.hill, this.eye, this.yaw, this.pitch) = (hill, eye, yaw, pitch);
        side = hill.reach * 2f + 200f;
        flat = new Vector2(eye.x, eye.z);
        Grounds();
        Tarn();
        Falls();
        if (flat.magnitude > hill.reach + 3200f) return;
        FarCrowns();
        Gulls();
        if (flat.magnitude > hill.reach + 2500f) return;
        Grows();
        Boulders();
        Stream();
        Caves();
    }

    int Vertex(Vector3 p, Vector3 n, float a, float kind)
    {
        int at = vertices.Count / 8;
        foreach (float f in new[] { p.x, p.y, p.z, n.x, n.y, n.z, a, kind }) vertices.Add(f);
        return at;
    }

    void Face(int a, int b, int c)
    {
        triangles.Add((uint)a);
        triangles.Add((uint)b);
        triangles.Add((uint)c);
    }

    static float Packed(Color c)
    {
        int B(float v) => Mathf.RoundToInt(Mathf.Sqrt(Mathf.Clamp01(v)) * 255f);
        return B(c.r) * 65536 + B(c.g) * 256 + B(c.b);
    }

    public static float Woods(SleepingHill hill, Vector2 p, float h, float slope)
    {
        float up = h / hill.peak, sunk = hill.sinks.Exists(s => (s.at - p).sqrMagnitude < s.reach * s.reach * 0.8f) ? 0.8f : 0f;
        float drift = 0.5f + 0.5f * hill.Rough(p, 210f, 3, 101);
        float low = SleepingHill.Eased(4f, 16f, h) * (1f - SleepingHill.Eased(0.62f, 0.72f, up + 0.25f * (drift - 0.5f)));
        return Mathf.Clamp01(Mathf.Max(low * SleepingHill.Eased(0.32f, 0.52f, drift), sunk * SleepingHill.Eased(3f, 9f, h))) * (1f - SleepingHill.Eased(1f, 1.7f, slope));
    }

    public static float Pavement(SleepingHill hill, Vector2 p, float h) => SleepingHill.Eased(0.1f, 0.3f, hill.Rough(p, 150f, 3, 131)) * SleepingHill.Eased(0.45f, 0.7f, h / hill.peak);

    float Drawn(Vector2 p, float step)
    {
        float h = hill.Height(p, out float inland);
        if (inland < 0f) return h;
        if (hill.InLake(p)) return hill.lakeLevel - 1.6f;
        float brook = hill.SpringOff(p);
        if (brook < 3f) h = Mathf.Lerp(Mathf.Min(h, h * 0.75f), h, SleepingHill.Eased(-0.5f, 3f, brook));
        float slope = hill.Slope(p, 7f), stony = SleepingHill.Eased(0.7f, 1.5f, slope);
        h += stony * (step < 4f ? 1.6f : 3f) * hill.Rough(p, step < 4f ? 8f : 34f, 3, 111) * SleepingHill.Eased(2f, 20f, h);
        if (step < 1f) h += 0.1f * hill.Rough(p, 1.7f, 2, 113) * SleepingHill.Eased(0.6f, 2f, h);
        if (step > 4f) h += Woods(hill, p, h, slope) * (4.6f + 1.6f * hill.Grain(p, 8f, 116));
        return h;
    }

    void Grounds()
    {
        float most = side * 0.5f - 24f;
        bool far = flat.magnitude > hill.reach + 4200f;
        var rings = far ? new[] { (0f, 1e6f, 8f, 0f) } : new[] { (0f, 24f, 0.3f, 0f), (23.5f, 110f, 1.2f, 0.03f), (108f, 620f, 4f, 0.2f), (612f, 1e6f, 10f, 0.8f) };
        foreach (var (from, to, step, under) in rings)
        {
            int i0 = Mathf.CeilToInt(Mathf.Max(-most, flat.x - to) / step), i1 = Mathf.FloorToInt(Mathf.Min(most, flat.x + to) / step), j0 = Mathf.CeilToInt(Mathf.Max(-most, flat.y - to) / step), j1 = Mathf.FloorToInt(Mathf.Min(most, flat.y + to) / step);
            if (i1 <= i0 || j1 <= j0) continue;
            int wide = i1 - i0 + 1, deep = j1 - j0 + 1;
            var h = new float[wide * deep];
            Parallel.For(0, deep, j =>
            {
                for (int i = 0; i < wide; i++) h[j * wide + i] = Drawn(new Vector2((i0 + i) * step, (j0 + j) * step), step) - under;
            });
            var index = new int[wide * deep];
            Array.Fill(index, -1);
            int At(int i, int j)
            {
                int k = j * wide + i;
                if (index[k] >= 0) return index[k];
                int l = Mathf.Max(i - 1, 0), r = Mathf.Min(i + 1, wide - 1), d = Mathf.Max(j - 1, 0), u = Mathf.Min(j + 1, deep - 1);
                var n = new Vector3(-(h[j * wide + r] - h[j * wide + l]) / ((r - l) * step), 1f, -(h[u * wide + i] - h[d * wide + i]) / ((u - d) * step)).normalized;
                return index[k] = Vertex(new Vector3((i0 + i) * step, h[k], (j0 + j) * step), n, 0f, Ground);
            }
            for (int j = 0; j < deep - 1; j++)
                for (int i = 0; i < wide - 1; i++)
                {
                    int k = j * wide + i;
                    if (Mathf.Max(Mathf.Max(h[k], h[k + 1]), Mathf.Max(h[k + wide], h[k + wide + 1])) < -14f) continue;
                    var middle = new Vector2((i0 + i + 0.5f) * step, (j0 + j + 0.5f) * step);
                    float off = (middle - flat).magnitude;
                    if (off < from || off > to || Opens(middle, 0.25f * (h[k] + h[k + 1] + h[k + wide] + h[k + wide + 1]) + under)) continue;
                    int a = At(i, j), b = At(i + 1, j), c = At(i, j + 1), e = At(i + 1, j + 1);
                    if (Mathf.Abs(h[k] - h[k + wide + 1]) < Mathf.Abs(h[k + 1] - h[k + wide]))
                    {
                        Face(a, e, b);
                        Face(a, c, e);
                    }
                    else
                    {
                        Face(a, c, b);
                        Face(b, c, e);
                    }
                }
        }
    }

    void Falls()
    {
        foreach (var (from, to) in hill.falls)
        {
            var out_ = new Vector3(to.x - from.x, 0f, to.z - from.z).normalized;
            var side = new Vector3(-out_.z, 0f, out_.x);
            const int Parts = 48;
            int first = vertices.Count / 8;
            for (int k = 0; k <= Parts; k++)
            {
                float t = k / (float)Parts;
                var p = Vector3.Lerp(from, to, t);
                p.y = hill.Height(new Vector2(p.x, p.z)) + 2f;
                foreach (float s in new[] { -1f, 1f }) Vertex(p + out_ * 4f + side * s * Mathf.Lerp(1.5f, 4f, t), out_, Packed(new Color(0.72f, 0.75f, 0.76f)), Plain);
            }
            for (int k = 0; k < Parts; k++)
            {
                Face(first + 2 * k, first + 2 * k + 2, first + 2 * k + 1);
                Face(first + 2 * k + 1, first + 2 * k + 2, first + 2 * k + 3);
            }
        }
    }

    void Tarn()
    {
        const int Round = 64;
        int first = Vertex(new Vector3(hill.lake.x, hill.lakeLevel, hill.lake.y), Vector3.up, 0f, Water);
        float c = Mathf.Cos(hill.lakeTurn), s = Mathf.Sin(hill.lakeTurn);
        for (int k = 0; k <= Round; k++)
        {
            float a = k * 2f * Mathf.PI / Round, x = Mathf.Cos(a) * (hill.lakeLong + 40f), y = Mathf.Sin(a) * (hill.lakeWide + 40f);
            Vertex(new Vector3(hill.lake.x + x * c - y * s, hill.lakeLevel, hill.lake.y + x * s + y * c), Vector3.up, 0f, Water);
        }
        for (int k = 1; k <= Round; k++) Face(first, first + k + 1, first + k);
    }

    void Put(Solid s, Vector3 foot, float high, float turn, Color tint)
    {
        float c = Mathf.Cos(turn), n = Mathf.Sin(turn);
        int first = vertices.Count / 8;
        for (int k = 0; k < s.at.Length; k++)
        {
            var v = s.at[k];
            var m = s.normal[k];
            var col = s.colour[k];
            Vertex(foot + new Vector3(v.x * c + v.z * n, v.y, v.z * c - v.x * n) * high, new Vector3(m.x * c + m.z * n, m.y, m.z * c - m.x * n), Packed(new Color(col.r * tint.r, col.g * tint.g, col.b * tint.b)), s.leaf[k] ? Leaf : Plain);
        }
        foreach (int t in s.tris) triangles.Add((uint)(first + t));
    }

    bool Ahead(Vector2 p, float within) => Mathf.Abs(Mathf.DeltaAngle(yaw, Mathf.Atan2(p.x - flat.x, p.y - flat.y) * Mathf.Rad2Deg)) < within;

    void FarCrowns()
    {
        const float Apart = 6.6f, From = 600f, To = 3300f;
        int n = Mathf.CeilToInt(To / Apart), ei = Mathf.RoundToInt(flat.x / Apart), ej = Mathf.RoundToInt(flat.y / Apart);
        var rows = new List<(Vector3 at, float high, float tone)>[2 * n + 1];
        Parallel.For(0, rows.Length, row =>
        {
            var found = rows[row] = new List<(Vector3, float, float)>();
            int j = ej - n + row;
            for (int i = ei - n; i <= ei + n; i++)
            {
                float U(int k) => Shaping.Unit(i, j, 1300 + k);
                var p = new Vector2(i + 0.8f * U(0), j + 0.8f * U(1)) * Apart;
                float off = (p - flat).magnitude;
                if (off < From || off > To || !Ahead(p, 62f)) continue;
                float h = hill.Height(p);
                if (h < 3f || U(2) > Woods(hill, p, h, hill.Slope(p, 7f)) * 0.95f) continue;
                found.Add((new Vector3(p.x, h, p.y), Mathf.Lerp(3.6f, 8.2f, U(4)) * (1f - 0.35f * h / hill.peak), 0.62f + 0.4f * U(5)));
            }
        });
        foreach (var row in rows)
            foreach (var (at, high, tone) in row)
            {
                float a = Packed(new Color(0.05f, 0.075f, 0.026f) * tone), wide = high * 0.48f;
                int first = Vertex(at + Vector3.up * high, Vector3.up, a, Leaf);
                for (int k = 0; k < 5; k++)
                {
                    float turn = k * 1.2566f + tone * 9f;
                    var way = new Vector3(Mathf.Cos(turn), 0f, Mathf.Sin(turn));
                    Vertex(at + way * wide + Vector3.up * high * 0.55f, (way + Vector3.up * 0.4f).normalized, a, Leaf);
                }
                int foot = Vertex(at, Vector3.down, a, Leaf);
                for (int k = 0; k < 5; k++)
                {
                    Face(first, first + 1 + (k + 1) % 5, first + 1 + k);
                    Face(foot, first + 1 + k, first + 1 + (k + 1) % 5);
                }
            }
    }

    bool InCove(Vector2 p)
    {
        if (hill.cape == null || !hill.cape.Near(p)) return false;
        var w = HillCape.InWays(p);
        return w.x > HillCape.ArmsTo - 60f && w.x < HillCape.CoveX && Mathf.Abs(w.y - HillCape.CoveZ) < HillCape.CoveWide + 4f;
    }

    void Boulders()
    {
        const float Apart = 4.2f, Reach = 900f;
        int n = Mathf.CeilToInt(Reach / Apart), ei = Mathf.RoundToInt(flat.x / Apart), ej = Mathf.RoundToInt(flat.y / Apart);
        for (int j = ej - n; j <= ej + n; j++)
            for (int i = ei - n; i <= ei + n; i++)
            {
                float U(int k) => Shaping.Unit(i, j, 1500 + k);
                if (U(2) > 0.16f) continue;
                var p = new Vector2(i + 0.9f * U(0), j + 0.9f * U(1)) * Apart;
                float off = (p - flat).magnitude, h = hill.Height(p);
                bool beach = InCove(p) && h > -0.8f && h < 6f;
                if (off < 6f || off > Reach || !beach && (h < 40f || h > 190f || U(3) > 0.8f || hill.Slope(p, 45f) < 0.9f || hill.Slope(p, 6f) > 1.3f) || beach && (U(3) > 0.3f || Mathf.Abs(HillCape.InWays(p).y - HillCape.CoveZ - 3f) < 7f)) continue;
                float high = beach ? 0.5f + 1.7f * U(4) * U(5) : 1.2f + 6f * U(4) * U(5) * U(6);
                Put(Shapes.Of(Plant.Stone, U(7) < 0.5f ? 0 : 1, off < 60f ? 0 : 1), new Vector3(p.x, h - 0.25f * high, p.y), high, U(8) * 6.283f, new Color(0.9f, 0.86f, 0.75f) * (0.75f + 0.35f * U(9)));
            }
    }

    void Stream()
    {
        if (hill.cape == null) return;
        int first = -1;
        for (float x = HillCape.BarX + 10f; x > HillCape.BarX - 52f; x -= 1.2f)
        {
            float z = HillCape.StreamAt(x), level = Mathf.Min(HillCape.CoveLevel + 0.02f, hill.Height(HillCape.OnIsland(x, z)) + 0.09f);
            int at = vertices.Count / 8;
            foreach (float side in new[] { -1.6f, 1.6f })
            {
                var p = HillCape.OnIsland(x, z + side);
                Vertex(new Vector3(p.x, level, p.y), Vector3.up, x > HillCape.BarX ? 0f : 0.45f, Water);
            }
            if (first >= 0)
            {
                Face(first, first + 1, at);
                Face(first + 1, at + 1, at);
                Face(first, at, first + 1);
                Face(first + 1, at, at + 1);
            }
            first = at;
        }
    }

    void Gulls()
    {
        for (int k = 0; k < 90; k++)
        {
            float U(int n) => Shaping.Unit(k, 77, 1400 + n);
            float off = Mathf.Lerp(90f, 620f, U(0) * U(0)), turn = (yaw + Mathf.Lerp(-42f, 42f, U(1))) * Mathf.Deg2Rad, up = Mathf.Lerp(6f, 0.34f * off + 14f, U(2)), heads = U(3) * 6.283f, lifts = Mathf.Lerp(-0.12f, 0.3f, U(4));
            var at = new Vector3(eye.x + Mathf.Sin(turn) * off, 0f, eye.z + Mathf.Cos(turn) * off);
            at.y = Mathf.Max(0f, hill.Height(new Vector2(at.x, at.z))) + up;
            Vector3 along = new(Mathf.Sin(heads), 0f, Mathf.Cos(heads)), aside = new(along.z, 0f, -along.x);
            float a = Packed(new Color(0.62f, 0.63f, 0.64f));
            foreach (float s in new[] { -1f, 1f })
            {
                var tip = at + aside * 0.62f * s + Vector3.up * lifts - along * 0.1f;
                int first = Vertex(at + along * 0.2f, Vector3.up, a, Plain);
                Vertex(tip, Vector3.up, a, Plain);
                Vertex(at - along * 0.28f, Vector3.up, a, Plain);
                Face(first, first + 1, first + 2);
                Face(first, first + 2, first + 1);
            }
        }
    }

    void Grows()
    {
        const float Apart = 5.4f, Under = 0.8f, Reach = 620f;
        int n = Mathf.CeilToInt(Reach / Apart), ei = Mathf.RoundToInt(flat.x / Apart), ej = Mathf.RoundToInt(flat.y / Apart);
        for (int j = ej - n; j <= ej + n; j++)
            for (int i = ei - n; i <= ei + n; i++)
            {
                float U(int k) => Shaping.Unit(i, j, 1000 + k);
                var p = new Vector2(i + 0.8f * U(0), j + 0.8f * U(1)) * Apart;
                float off = (p - flat).magnitude, h = hill.Height(p);
                if (off > Reach || off < 5f || h < 3f || Bare(p, 9f)) continue;
                if (U(2) > Woods(hill, p, h, hill.Slope(p, 7f)) * 0.95f) continue;
                var plant = U(3) < 0.7f ? Plant.Dome : U(3) < 0.88f ? Plant.Broadleaf : Plant.Spreading;
                float high = Mathf.Lerp(3.6f, 8.2f, U(4)) * (1f - 0.35f * h / hill.peak), tone = 0.62f + 0.4f * U(5);
                Put(Shapes.Of(plant, plant == Plant.Spreading ? (U(6) < 0.6f ? 0 : 1) : 0, off < 40f ? 0 : off < 150f || plant == Plant.Broadleaf && off < 400f ? 1 : 2), new Vector3(p.x, h - 0.4f, p.y), high, U(7) * 6.283f, (plant == Plant.Broadleaf ? new Color(2.2f, 2.2f, 1.7f) : new Color(1.15f, 1.15f, 0.95f)) * tone);
            }
        int m = Mathf.CeilToInt(44f / Under);
        ei = Mathf.RoundToInt(flat.x / Under);
        ej = Mathf.RoundToInt(flat.y / Under);
        for (int j = ej - m; j <= ej + m; j++)
            for (int i = ei - m; i <= ei + m; i++)
            {
                float U(int k) => Shaping.Unit(i, j, 1100 + k);
                var p = new Vector2(i + 0.9f * U(0), j + 0.9f * U(1)) * Under;
                float off = (p - flat).magnitude, h = hill.Height(p);
                if (off < 1.2f || off > 44f || h < 1.6f || Bare(p, 0.5f) || hill.InLake(p) || hill.Slope(p, 1.5f) > 1f || U(2) > (off < 14f ? 0.9f : 0.45f)) continue;
                if (h > 0.4f * hill.peak && U(8) < 0.03f + 0.3f * Pavement(hill, p, h)) Put(Shapes.Of(Plant.Stone, U(9) < 0.5f ? 0 : 1, off < 16f ? 0 : 1), new Vector3(p.x, h - 0.12f, p.y), 0.18f + 0.5f * U(4) * U(5), U(6) * 6.283f, new Color(0.55f, 0.53f, 0.49f) * (0.8f + 0.3f * U(7)));
                if (Pavement(hill, p, h) > 0.4f) continue;
                bool high = h > 0.55f * hill.peak;
                var plant = high || U(3) < 0.85f ? Plant.Tuft : Plant.Fern;
                var tint = high ? U(3) < 0.35f ? new Color(1.25f, 0.62f, 0.72f) : new Color(1.35f, 1.15f, 0.7f) : new Color(1.2f, 1.25f, 0.8f);
                Put(Shapes.Of(plant, 0, off < 16f ? 0 : 1), new Vector3(p.x, h - 0.05f, p.y), high ? 0.16f + 0.22f * U(4) : 0.22f + 0.4f * U(4), U(6) * 6.283f, tint * (0.6f + 0.45f * U(7)));
            }
    }

    public void Write(string folder)
    {
        Directory.CreateDirectory(folder);
        Raw(Path.Combine(folder, "land-vertices.bin"), vertices.ToArray());
        var bytes = new byte[triangles.Count * 4];
        Buffer.BlockCopy(triangles.ToArray(), 0, bytes, 0, bytes.Length);
        File.WriteAllBytes(Path.Combine(folder, "land-triangles.bin"), bytes);
        Pictures(folder);
        var beds = new float[Bed * Bed];
        float cell = side / Bed;
        Parallel.For(0, Bed, j =>
        {
            for (int i = 0; i < Bed; i++) beds[j * Bed + i] = hill.Height(new Vector2((i + 0.5f) * cell - side * 0.5f, (j + 0.5f) * cell - side * 0.5f));
        });
        var (cells, ways) = ShoreField.Make(beds, Bed, cell, true);
        Raw(Path.Combine(folder, "bed.f32"), Laid(cells));
        Raw(Path.Combine(folder, "ways.f32"), Laid(ways));
        string N(float v) => v.ToString("R", CultureInfo.InvariantCulture);
        File.WriteAllText(Path.Combine(folder, "land.json"), $"{{ \"triangles\": {triangles.Count}, \"cells\": {Cells}, \"mips\": 5, \"bed\": {Bed}, \"top\": 1200, \"corner\": [{N(-side * 0.5f)}, {N(-side * 0.5f)}], \"side\": {N(side)}, \"x\": {N(eye.x)}, \"z\": {N(eye.z)}, \"eye\": {N(eye.y)}, \"yaw\": {N(yaw)}, \"pitch\": {N(pitch)}, \"stone\": [0.52, 0.49, 0.42, 0.03], \"stoneDark\": [0.25, 0.235, 0.2, 4], \"rock\": {{ \"_LandRockOld\": [0.45, 0.415, 0.345, 1], \"_LandRockDark\": [0.17, 0.155, 0.13, 1], \"_LandRockFresh\": [0.56, 0.53, 0.45, 1], \"_LandRockSoft\": [0.36, 0.29, 0.2, 1], \"_LandRockTurf\": [0.07, 0.085, 0.03, 1], \"_LandRockLaid\": [4.2, 0.95, 0.004, 0.006], \"_LandRockBedded\": [2.4, 407, 0.6, 1.2], \"_LandRockParted\": [3, 6.4, 1, 3.5], \"_LandRockLined\": [0, 1, 0, 0.3], \"_LandRockWatered\": [0.5, 0, 0.0244, 0.7] }}, \"fire\": [0, 3000, 0, {(hill.cape != null ? 1 : 0)}] }}\n");
    }

    float Steepest(Vector2 p, float slope) => Mathf.Max(slope, 0.8f * Mathf.Max(Mathf.Max(hill.Slope(p + Vector2.right * 5f, 3f), hill.Slope(p - Vector2.right * 5f, 3f)), Mathf.Max(hill.Slope(p + Vector2.up * 5f, 3f), hill.Slope(p - Vector2.up * 5f, 3f))));

    void Pictures(string folder)
    {
        var soft = new float[Cells * Cells * 4];
        var cover = new float[Cells * Cells * 4];
        Parallel.For(0, Cells, j =>
        {
            for (int i = 0; i < Cells; i++)
            {
                var p = new Vector2((i + 0.5f) / Cells - 0.5f, (j + 0.5f) / Cells - 0.5f) * side;
                float h = hill.Height(p), slope = hill.Slope(p, 7f), wood = Woods(hill, p, h, slope), mottle = hill.Rough(p, 95f, 3, 121), up = h / hill.peak, wide = hill.Rough(p, 420f, 2, 125);
                var turf = Color.Lerp(new Color(0.085f, 0.098f, 0.034f), new Color(0.082f, 0.077f, 0.035f), SleepingHill.Eased(0.42f, 0.85f, up + 0.25f * wide));
                turf = Color.Lerp(turf, new Color(0.075f, 0.043f, 0.047f), 0.75f * SleepingHill.Eased(0.05f, 0.45f, mottle) * SleepingHill.Eased(0.45f, 0.8f, up));
                turf = Color.Lerp(turf, new Color(0.024f, 0.036f, 0.016f), wood);
                turf *= 1f + 0.3f * mottle;
                float sand = h < (InCove(p) ? 6.5f : 2.6f) && h > -3f ? 1f : 0f;
                turf = Color.Lerp(turf, new Color(0.3f, 0.28f, 0.23f), sand);
                int k = (j * Cells + i) * 4;
                (soft[k], soft[k + 1], soft[k + 2], soft[k + 3]) = (turf.r, turf.g, turf.b, Mathf.Lerp(0.95f, 0.55f, wood));
                (cover[k], cover[k + 1], cover[k + 2], cover[k + 3]) = (Mathf.Max(SleepingHill.Eased(0.62f, 1.15f, Steepest(p, slope) + 0.22f * mottle) * (1f - 0.7f * wood), h > 0f ? 0.85f * Pavement(hill, p, h) : 0f), sand, 1f - wood, 0f);
            }
        });
        Halved(Path.Combine(folder, "soft.f32"), soft);
        Halved(Path.Combine(folder, "cover.f32"), cover);
    }

    static void Halved(string file, float[] top)
    {
        using var f = File.Create(file);
        int n = Cells;
        for (int m = 0; m < 5; m++)
        {
            var bytes = new byte[top.Length * 4];
            Buffer.BlockCopy(top, 0, bytes, 0, bytes.Length);
            f.Write(bytes);
            int half = n / 2;
            var next = new float[half * half * 4];
            for (int j = 0; j < half; j++)
                for (int i = 0; i < half; i++)
                    for (int c = 0; c < 4; c++) next[(j * half + i) * 4 + c] = 0.25f * (top[(2 * j * n + 2 * i) * 4 + c] + top[(2 * j * n + 2 * i + 1) * 4 + c] + top[((2 * j + 1) * n + 2 * i) * 4 + c] + top[((2 * j + 1) * n + 2 * i + 1) * 4 + c]);
            top = next;
            n = half;
        }
    }

    static float[] Laid(Unity.Mathematics.float4[] v)
    {
        var f = new float[v.Length * 4];
        for (int k = 0; k < v.Length; k++) (f[k * 4], f[k * 4 + 1], f[k * 4 + 2], f[k * 4 + 3]) = (v[k].x, v[k].y, v[k].z, v[k].w);
        return f;
    }

    static void Raw(string file, float[] data)
    {
        var bytes = new byte[data.Length * 4L];
        Buffer.BlockCopy(data, 0, bytes, 0, bytes.Length);
        File.WriteAllBytes(file, bytes);
    }
}
