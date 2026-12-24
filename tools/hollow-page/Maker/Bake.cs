// The light laid once into every corner of the hollow: each lamp with its shadow, the day that comes in by the hole and the water gate, the Light's spot thrown back from the floor at five moments of its forty minutes, all of it once more off whatever it meets, and how open each corner lies.
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Threading.Tasks;

public sealed class Bake
{
    public const int Moments = 5;
    public static bool dark;

    public readonly Vector3[] lamp, from;
    public readonly float[] open, day;
    public readonly float[][] spot;

    static Vector3 V(UnityEngine.Vector3 v) => new(v.x, v.y, v.z);

    public static float MomentAt(int k) => -17f + 34f * k / (Moments - 1);

    public Bake(HollowMesh m, List<int> solid, List<HollowLamp> lamps, Action<string> said, bool quick, int rock, int rockEnd, List<int> plain, int plainEnd)
    {
        int n = m.at.Count;
        var at = m.at.ToArray();
        var clock = System.Diagnostics.Stopwatch.StartNew();
        var tree = new Tree(at, solid);
        said($"tree of {solid.Count / 3} triangles, {clock.Elapsed.TotalSeconds:0.0} s");
        lamp = new Vector3[n];
        from = new Vector3[n];
        open = new float[n];
        day = new float[n];
        spot = new float[Moments][];
        for (int k = 0; k < Moments; k++) spot[k] = new float[n];
        if (dark) return;
        var lights = new (Vector3 at, Vector3 tint, float much, float clear)[lamps.Count];
        for (int i = 0; i < lamps.Count; i++)
        {
            var l = lamps[i];
            lights[i] = (V(l.at), new Vector3(l.r, l.g, l.b), l.strength, l.size * 1.75f + 0.03f);
        }
        var groups = new Dictionary<(int, int, int), List<int>>();
        for (int i = 0; i < lights.Length; i++)
        {
            var p = lights[i].at;
            var key = ((int)MathF.Floor(p.X / 11f), (int)MathF.Floor(p.Y / 9f), (int)MathF.Floor(p.Z / 11f));
            if (!groups.TryGetValue(key, out var l)) groups[key] = l = new List<int>();
            l.Add(i);
        }
        var heaps = new List<(Vector3 middle, Vector3 sum, int[] own, int strongest)>();
        foreach (var l in groups.Values)
        {
            Vector3 mid = default, sum = default;
            float all = 0f;
            int best = l[0];
            foreach (int i in l)
            {
                mid += lights[i].at * lights[i].much;
                sum += lights[i].tint * lights[i].much;
                all += lights[i].much;
                if (lights[i].much > lights[best].much) best = i;
            }
            heaps.Add((mid / all, sum, l.ToArray(), best));
        }
        var beams = new (Vector3 at, Vector3 way, float share)[Moments][];
        for (int k = 0; k < Moments; k++)
        {
            var toward = V(HollowSun.Toward(MomentAt(k)));
            var list = new List<(Vector3, Vector3, float)>();
            int Points = quick ? 4 : 9;
            for (int i = 0; i < Points; i++)
            {
                float r = HollowSun.MouthRadius * MathF.Sqrt((i + 0.5f) / Points) * 0.95f, a = i * 2.39996f;
                var start = V(HollowSun.Mouth) + new Vector3(MathF.Cos(a) * r, 1f, MathF.Sin(a) * r);
                int met = tree.Met(start, -toward, 600f, false, out float far, out _, out _);
                if (met < 0) continue;
                int t = met * 3;
                Vector3 p = V(at[solid[t]]), q = V(at[solid[t + 1]]), s = V(at[solid[t + 2]]), way = Vector3.Normalize(Vector3.Cross(q - p, s - p));
                if (Vector3.Dot(way, toward) < 0f) way = -way;
                float white = HollowLook.All[m.look[solid[t]]].Mean;
                list.Add((start - toward * far + way * 0.05f, way, white * MathF.PI * HollowSun.MouthRadius * HollowSun.MouthRadius * toward.Y / Points));
            }
            beams[k] = list.ToArray();
            said($"moment {MomentAt(k):0.0}: the spot lies at {HollowSun.Spot(MomentAt(k), 3f)}, {list.Count} points");
        }
        float dull = quick ? 1e-3f : 5e-4f;
        var normals = new Vector3[n];
        for (int i = 0; i < n; i++) normals[i] = V(m.way[i]);
        Parallel.For(0, (n + 511) / 512, part =>
        {
            for (int i = part * 512; i < Math.Min(n, part * 512 + 512); i++)
            {
                var kind = HollowLook.All[m.look[i]].kind;
                bool probe = kind == HollowKind.Day, thin = kind is HollowKind.Cloth or HollowKind.Leaf;
                Vector3 p = V(at[i]), w = normals[i], sum = default, toward = default;
                var start = p + w * 0.045f;
                void One(int l, float share = 1f, Vector3 all = default)
                {
                    var (q, tint, much, clear) = lights[l];
                    var d = q - start;
                    float two = d.LengthSquared(), far = MathF.Sqrt(two), face = Vector3.Dot(d, w) / MathF.Max(far, 1e-4f);
                    float faced = probe ? 0.6f : thin ? MathF.Max(face, 0.55f * MathF.Max(-face, 0f)) + 0.08f : face;
                    if (faced <= 0f) return;
                    var lit = (all == default ? tint * much : all) * (faced / (two + 0.05f));
                    float bright = lit.X + lit.Y + lit.Z;
                    if (bright < dull) return;
                    if (far > clear + 0.02f && tree.Met(thin && face < 0f ? p - w * 0.045f : start, d / far, far - clear, true, out _, out _, out _) >= 0) return;
                    sum += lit;
                    toward += d / MathF.Max(far, 1e-4f) * bright;
                }
                foreach (var (middle, whole, own, strongest) in heaps)
                {
                    float two = Vector3.DistanceSquared(middle, p);
                    if (two < (quick ? 15f * 15f : 23f * 23f)) foreach (int l in own) One(l);
                    else if (probe || Vector3.Dot(middle - p, w) > -6f) One(strongest, 1f, whole);
                }
                lamp[i] = sum;
                from[i] = toward;
                for (int k = 0; k < 4; k++)
                {
                    float a = k * 1.5708f + 0.4f;
                    var q = V(HollowSun.Mouth) + new Vector3(MathF.Cos(a) * 3.6f, -2f, MathF.Sin(a) * 3.6f) - start;
                    float two = q.LengthSquared(), far = MathF.Sqrt(two), face = probe ? 0.6f : Vector3.Dot(q, w) / far;
                    if (face <= 0f || q.Y <= 0f) continue;
                    if (tree.Met(start, q / far, far, true, out _, out _, out _) < 0) day[i] += face * (q.Y / far) * 113f / (two + 30f) * 0.25f / MathF.PI;
                }
                for (int k = 0; k < Moments; k++)
                    foreach (var (q, way, share) in beams[k])
                    {
                        var d = q - start;
                        float two = d.LengthSquared(), far = MathF.Sqrt(two), face = Vector3.Dot(d, w) / MathF.Max(far, 1e-3f), leaves = -Vector3.Dot(d, way) / MathF.Max(far, 1e-3f);
                        if (thin) face = MathF.Abs(face);
                        if (probe) face = 0.6f;
                        if (face <= 0f || leaves <= 0f) continue;
                        if (far > 0.3f && tree.Met(start, d / far, far - 0.12f, true, out _, out _, out _) >= 0) continue;
                        spot[k][i] += share * face * leaves / (MathF.PI * (two + 5f));
                    }
            }
        });
        said($"first light, {clock.Elapsed.TotalSeconds:0.0} s");
        int Round = quick ? 26 : 38;
        var ways = new Vector3[Round];
        for (int i = 0; i < Round; i++)
        {
            float y = 1f - 2f * (i + 0.5f) / Round, r = MathF.Sqrt(1f - y * y), a = i * 2.39996f;
            ways[i] = new Vector3(MathF.Cos(a) * r, y, MathF.Sin(a) * r);
        }
        var lamp2 = new Vector3[n];
        var day2 = new float[n];
        var spot2 = new float[Moments][];
        for (int k = 0; k < Moments; k++) spot2[k] = new float[n];
        for (int bounce = 0; bounce < (quick ? 1 : 2); bounce++)
        {
            var l1 = bounce == 0 ? lamp : (Vector3[])lamp2.Clone();
            var d1 = bounce == 0 ? day : (float[])day2.Clone();
            var s1 = new float[Moments][];
            for (int k = 0; k < Moments; k++) s1[k] = bounce == 0 ? spot[k] : (float[])spot2[k].Clone();
            Parallel.For(0, (n + 511) / 512, part =>
            {
                Span<float> ks = stackalloc float[Moments];
                for (int i = part * 512; i < Math.Min(n, part * 512 + 512); i++)
                {
                    Vector3 w = normals[i], start = V(at[i]) + w * 0.06f, sum = default;
                    float all = 0f, free = 0f, sky = 0f;
                    ks.Clear();
                    bool probe = HollowLook.All[m.look[i]].kind == HollowKind.Day;
                    foreach (var way in ways)
                    {
                        float face = probe ? 0.5f : Vector3.Dot(way, w);
                        if (face <= 0.02f) continue;
                        all += face;
                        int met = tree.Met(start, way, 260f, false, out float far, out float u, out float v);
                        if (met < 0)
                        {
                            free += face;
                            if (way.Y <= 0f) continue;
                            float up = (HollowSun.MouthHigh - start.Y) / way.Y, ox = start.X + way.X * up - HollowSun.Mouth.x, oz = start.Z + way.Z * up - HollowSun.Mouth.z;
                            if (start.Z < -138f || ox * ox + oz * oz < 100f) sky += face;
                            continue;
                        }
                        free += face * Math.Min(1f, far / 2.4f);
                        int t = met * 3, a = solid[t], b = solid[t + 1], c = solid[t + 2];
                        float q = 1f - u - v;
                        var look = HollowLook.All[m.look[a]];
                        var white = new Vector3(look.r, look.g, look.b) * face;
                        var given = l1[a] * q + l1[b] * u + l1[c] * v;
                        float strong = MathF.Max(given.X, MathF.Max(given.Y, given.Z));
                        sum += (strong > 0.9f ? given * (0.9f / strong) : given) * white;
                        float grey = look.Mean * face;
                        sky += (d1[a] * q + d1[b] * u + d1[c] * v) * grey;
                        for (int k = 0; k < Moments; k++) ks[k] += (s1[k][a] * q + s1[k][b] * u + s1[k][c] * v) * grey;
                    }
                    if (all <= 0f) continue;
                    if (bounce == 0) open[i] = free / all;
                    lamp2[i] = sum / all;
                    day2[i] = sky / all;
                    for (int k = 0; k < Moments; k++) spot2[k][i] = ks[k] / all;
                }
            });
            Keep(n, lamp2, day2, spot2);
            said($"bounce {bounce + 1}, {clock.Elapsed.TotalSeconds:0.0} s");
        }
        Smoothed(at, solid, lights, rock, rockEnd);
        Evened(solid, rock, rockEnd);
        Smoothed(at, plain, lights, rockEnd, plainEnd);
        Evened(plain, rockEnd, plainEnd);
        for (int i = 0; i < n; i++)
        {
            float bright = from[i].Length(), rest = extraLamp[i].X + extraLamp[i].Y + extraLamp[i].Z, whole = lamp[i].X + lamp[i].Y + lamp[i].Z;
            var way = bright > 1e-9f ? from[i] / bright : normals[i];
            float sure = whole > 0f ? MathF.Min(1f, bright / whole) * whole / (whole + rest + 1e-9f) : 0f;
            from[i] = way * sure;
            lamp[i] += extraLamp[i];
            day[i] += extraDay[i];
            for (int k = 0; k < Moments; k++) spot[k][i] += extraSpot[k][i];
        }
    }

    void Evened(List<int> tris, int first, int end)
    {
        int n = end - first;
        var sum = new Vector3[n];
        var many = new int[n];
        for (int round = 0; round < 4; round++)
        {
            Array.Clear(sum);
            Array.Clear(many);
            for (int t = 0; t < tris.Count; t += 3)
            {
                if (tris[t] < first || tris[t] >= end) continue;
                for (int c = 0; c < 3; c++)
                {
                    int p = tris[t + c] - first;
                    sum[p] += extraLamp[tris[t + (c + 1) % 3]] + extraLamp[tris[t + (c + 2) % 3]];
                    many[p] += 2;
                }
            }
            for (int i = 0; i < n; i++)
                if (many[i] > 0) extraLamp[first + i] = Vector3.Lerp(extraLamp[first + i], sum[i] / many[i], 0.7f);
        }
    }

    void Smoothed(UnityEngine.Vector3[] at, List<int> tris, (Vector3 at, Vector3 tint, float much, float clear)[] lights, int first, int end)
    {
        int n = end - first;
        var much = new float[n];
        Parallel.For(0, n, i =>
        {
            float least = 1e9f;
            foreach (var l in lights) least = MathF.Min(least, Vector3.DistanceSquared(l.at, V(at[first + i])));
            much[i] = Math.Clamp((MathF.Sqrt(least) - 5f) / 8f, 0f, 1f);
        });
        var pairs = new List<(int, int)>();
        for (int t = 0; t < tris.Count; t += 3)
            if (tris[t] >= first && tris[t] < end)
                for (int c = 0; c < 3; c++) pairs.Add((tris[t + c] - first, tris[t + (c + 1) % 3] - first));
        var sum = new Vector3[n];
        var ways = new Vector3[n];
        var skies = new float[n];
        var many = new int[n];
        for (int round = 0; round < 7; round++)
        {
            Array.Clear(sum);
            Array.Clear(ways);
            Array.Clear(skies);
            Array.Clear(many);
            foreach (var (p, q) in pairs)
            {
                sum[p] += lamp[first + q];
                ways[p] += from[first + q];
                skies[p] += day[first + q];
                many[p]++;
            }
            for (int i = 0; i < n; i++)
            {
                if (many[i] == 0) continue;
                float k = 0.7f * much[i];
                lamp[first + i] = Vector3.Lerp(lamp[first + i], sum[i] / many[i], k);
                from[first + i] = Vector3.Lerp(from[first + i], ways[i] / many[i], k);
                day[first + i] += (skies[i] / many[i] - day[first + i]) * k;
            }
        }
    }

    Vector3[] extraLamp;
    float[] extraDay;
    float[][] extraSpot;

    void Keep(int n, Vector3[] l, float[] d, float[][] s)
    {
        extraLamp ??= new Vector3[n];
        extraDay ??= new float[n];
        extraSpot ??= new float[Moments][];
        for (int i = 0; i < n; i++)
        {
            extraLamp[i] += l[i];
            extraDay[i] += d[i];
        }
        for (int k = 0; k < Moments; k++)
        {
            extraSpot[k] ??= new float[n];
            for (int i = 0; i < n; i++) extraSpot[k][i] += s[k][i];
        }
    }
}
