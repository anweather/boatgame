// The skin of the plank walk's cliff for its page (brief 700): a net over the rock, finest round the walk, cut open where the niche and the hollow are and joined to rooms hewn behind; the turf on its top; stacks standing in the sea; each corner with how open it lies, how near a crack, and how much grows on it.
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public sealed class CliffSkin
{
    public readonly List<Vector3> at = new(), normal = new();
    public readonly List<Vector4> look = new();
    public readonly List<int> tris = new();
    readonly SeaCliff rock;
    readonly PlankLine line;
    readonly PlankWalk walk;

    public CliffSkin(SeaCliff rock, PlankLine line, PlankWalk walk)
    {
        (this.rock, this.line, this.walk) = (rock, line, walk);
        Wall();
        Room(walk.niche, 0.94f, 3);
        Room(walk.hollow, 1.5f, 4);
        Stack(new Vector2(118f, 34f), 7f, 31f, 1);
        Stack(new Vector2(141f, 12f), 11f, 46f, 2);
        Stack(new Vector2(96f, 58f), 4.2f, 9f, 3);
        Stack(new Vector2(42f, 52f), 3.4f, 2.6f, 4);
        Stack(new Vector2(-3f, 41f), 2.6f, 1.5f, 5);
    }

    static List<float> Rungs(float from, float to, Func<float, float> every)
    {
        var all = new List<float>();
        for (float v = from; v < to; v += every(v)) all.Add(v);
        all.Add(to);
        return all;
    }

    void Wall()
    {
        var along = Rungs(SeaCliff.From, SeaCliff.To, s => s < -36f || s > 100f ? 0.9f : s < -8f || s > walk.length + 5f ? 0.4f : 0.14f);
        var ups = Rungs(-34f, 40f, v => Mathf.Abs(v - 0.6f) < 3f ? 0.13f : Mathf.Abs(v - 0.6f) < 8f ? 0.26f : 0.42f);
        int n = along.Count, m = ups.Count, back = 6;
        var place = new Vector3[n * (m + back)];
        var crack = new float[n * m];
        var off = new float[n * m];
        var ys = new float[n * m];
        Parallel.For(0, n, i =>
        {
            float s = along[i], mid = Mathf.Lerp(SeaCliff.High, walk.Up(Mathf.Clamp(s, 0f, walk.length)), Mathf.Clamp01((s + 5f) / 5f) * Mathf.Clamp01((walk.length + 9f - s) / 9f)), top = SeaCliff.Top(s);
            for (int j = 0; j < m; j++)
            {
                float v = ups[j], y = v < 8f ? mid + v : Mathf.Lerp(mid + 8f, top, (v - 8f) / 32f);
                if (v < -8f) y = Mathf.Lerp(mid - 8f, -7f, (-8f - v) / 26f);
                ys[j * n + i] = y;
                off[j * n + i] = rock.Face(s, y, out float c);
                crack[j * n + i] = c;
                place[j * n + i] = line.Place(s, y, off[j * n + i]);
            }
        });
        var inland = new Vector2(-0.72f, -0.69f);
        for (int i = 0; i < n; i++)
            for (int k = 0; k < back; k++)
            {
                float far = k == 0 ? 0.35f : k == 1 ? 1.1f : k == 2 ? 3f : k == 3 ? 8f : k == 4 ? 20f : 48f, lift = k == 0 ? 0.32f : k == 1 ? 0.55f : 0.6f + 0.09f * far;
                var rim = place[(m - 1) * n + i];
                var o = line.Seaward(along[i]);
                var way = k < 2 ? -o : (inland * 1.2f - o * 0.4f).normalized;
                place[(m + k) * n + i] = new Vector3(rim.x + way.x * far, rim.y + lift + 0.5f * SeaCliff.Noise(rim.x / 7f + k, rim.z / 7f, 21), rim.z + way.y * far);
            }
        Snap(walk.niche, along, ys, off, place, n, m);
        Snap(walk.hollow, along, ys, off, place, n, m);
        var open = Open(off, n, m);
        int first = at.Count;
        for (int j = 0; j < m + back; j++)
            for (int i = 0; i < n; i++)
            {
                Vector3 across = place[j * n + Mathf.Min(i + 1, n - 1)] - place[j * n + Mathf.Max(i - 1, 0)], over = place[Mathf.Min(j + 1, m + back - 1) * n + i] - place[Mathf.Max(j - 1, 0) * n + i];
                at.Add(place[j * n + i]);
                normal.Add(Vector3.Cross(across, over).normalized);
                bool turf = j >= m;
                float green = turf ? 1f : Greens(along[i], ys[j * n + i], off[j * n + i], normal[^1]);
                look.Add(new Vector4(turf ? 1f : open[j * n + i], turf ? 1f : Mathf.Clamp01(crack[j * n + i] / 0.5f), green, 0f));
            }
        for (int j = 0; j < m + back - 1; j++)
            for (int i = 0; i < n - 1; i++)
            {
                if (j < m - 1)
                {
                    float s = (along[i] + along[i + 1]) * 0.5f, y = (ys[j * n + i] + ys[(j + 1) * n + i]) * 0.5f;
                    if (walk.Cut(s, y, out _)) continue;
                }
                int a = first + j * n + i;
                tris.AddRange(new[] { a, a + 1, a + n + 1, a, a + n + 1, a + n });
            }
        for (int k = 0; k < tris.Count; k += 3)
        {
            Vector3 f = Vector3.Cross(at[tris[k + 1]] - at[tris[k]], at[tris[k + 2]] - at[tris[k]]);
            if (Vector3.Dot(f, normal[tris[k]]) < 0f) (tris[k + 1], tris[k + 2]) = (tris[k + 2], tris[k + 1]);
        }
    }

    static float Greens(float s, float y, float off, Vector3 n)
    {
        float shoulder = SeaCliff.Shoulder(s, y);
        float green = shoulder > off - 0.02f ? Mathf.Clamp01((y - 3.5f + 4f * SeaCliff.Noise(s / 4f, y / 4f, 22)) / 5f) * Mathf.Clamp01((n.y - 0.18f) / 0.2f) : 0f;
        return Mathf.Max(green, 0.6f * Mathf.Clamp01((n.y - 0.4f) / 0.3f) * Mathf.Clamp01((y - 9f) / 6f));
    }

    void Snap(PlankRoom room, List<float> along, float[] ys, float[] off, Vector3[] place, int n, int m)
    {
        for (int j = 0; j < m; j++)
            for (int i = 0; i < n; i++)
            {
                float x = along[i] - room.along, y = ys[j * n + i] - room.up;
                if (Mathf.Abs(x) > room.half + 0.3f || y < -0.3f || y > room.high + 0.3f) continue;
                var here = new Vector2(x, y);
                Vector2 best = default;
                float least = 0.105f;
                for (int k = 0; k < 400; k++)
                {
                    var q = Rim(room, k / 400f);
                    float d = (q - here).magnitude;
                    if (d < least) (least, best) = (d, q);
                }
                if (least < 0.105f) place[j * n + i] = line.Place(room.along + best.x, room.up + best.y, rock.Face(room.along + best.x, room.up + best.y));
            }
    }

    static float[] Open(float[] off, int n, int m)
    {
        var all = new float[off.Length];
        Parallel.For(0, m, j =>
        {
            for (int i = 0; i < n; i++)
            {
                float here = off[j * n + i], shut = 0f, whole = 0f;
                foreach (int r in new[] { 1, 2, 4, 8, 14 })
                    for (int k = 0; k < 8; k++)
                    {
                        int a = Mathf.Clamp(i + (int)Mathf.Round(r * Mathf.Cos(k * 0.785f)), 0, n - 1), b = Mathf.Clamp(j + (int)Mathf.Round(r * Mathf.Sin(k * 0.785f)), 0, m - 1);
                        float rises = (off[b * n + a] - here) / (0.15f * r), up = b > j ? 1.3f : 0.8f;
                        shut += up * Mathf.Clamp01(rises / (1f + rises));
                        whole += up;
                    }
                all[j * n + i] = Mathf.Clamp01(1f - 1.5f * shut / whole);
            }
        });
        return all;
    }

    static Vector2 Rim(PlankRoom room, float t)
    {
        if (t < 0.25f) return new Vector2(-room.half + 2f * room.half * t * 4f, 0f);
        if (t < 0.42f) return new Vector2(room.half, 0.55f * room.high * (t - 0.25f) / 0.17f);
        if (t > 0.83f) return new Vector2(-room.half, 0.55f * room.high * (1f - t) / 0.17f);
        float turn = 3.1415927f * (t - 0.42f) / 0.41f;
        return new Vector2(room.half * Mathf.Cos(turn), room.high * (0.55f + 0.45f * Mathf.Sin(turn)));
    }

    void Room(PlankRoom room, float swells, int salt)
    {
        const int round = 72;
        int rings = Mathf.CeilToInt(room.deep / 0.14f), first = at.Count;
        for (int r = 0; r <= rings + 4; r++)
        {
            float d = Mathf.Min(room.deep, room.deep * r / rings), shut = r > rings ? 1f - (r - rings) * 0.25f : 1f, wide = Mathf.Lerp(1f, swells, Mathf.Clamp01((d - 0.25f) / 0.5f)) * (1f - 0.12f * Mathf.Pow(d / room.deep, 6f));
            for (int k = 0; k <= round; k++)
            {
                var q = Rim(room, (float)(k % round) / round);
                float x = q.x * wide * shut * (r == 0 ? 1.07f : 1f), y = r > rings ? Mathf.Lerp(room.high * 0.45f, q.y, shut) : q.y * (r == 0 ? 1.03f : 1f), hewn = 0.05f * (SeaCliff.Noise(x * 3f + d * 4f, y * 3.5f, 70 + salt) + 0.7f * SeaCliff.Noise(d * 9f + x * 6f, y * 8f, 74 + salt)) * (q.y < 0.02f ? 0.25f : 1f);
                float s = room.along + x * (1f + hewn), up = room.up + (q.y < 0.02f ? 0.055f : 0f) + y + hewn * 0.6f, face = rock.Face(room.along + q.x, room.up + q.y);
                face = Mathf.Lerp(face - 0.03f, rock.Face(room.along, room.up + 0.4f), Mathf.Clamp01(d / 0.6f));
                if (r == 0) face = Mathf.Min(face, rock.Face(room.along + q.x * 1.1f, room.up + q.y * 1.05f) - 0.02f);
                if (r == 0 && q.y < 0.02f) face = walk.Inner(room.along + q.x) + 0.06f;
                at.Add(line.Place(s, up, face - d - hewn * 0.7f));
                normal.Add(Vector3.zero);
                look.Add(new Vector4(Mathf.Lerp(0.8f, 0.13f, Mathf.Clamp01(d / (1.1f + room.half))), 0.5f + 0.5f * SeaCliff.Noise(s * 5f, up * 5f, 77), 0f, 1f));
            }
        }
        int from = tris.Count;
        var inside = line.Place(room.along, room.up + room.high * 0.5f, rock.Face(room.along, room.up + 0.4f) - room.deep * 0.5f);
        for (int r = 0; r < rings + 4; r++)
            for (int k = 0; k < round; k++)
            {
                int a = first + r * (round + 1) + k;
                tris.AddRange(new[] { a, a + 1, a + round + 2, a, a + round + 2, a + round + 1 });
            }
        for (int k = from; k < tris.Count; k += 3)
        {
            Vector3 p = at[tris[k]], f = Vector3.Cross(at[tris[k + 1]] - p, at[tris[k + 2]] - p);
            if (Vector3.Dot(f, new Vector3(inside.x - p.x, inside.y - p.y, inside.z - p.z)) < 0f)
            {
                (tris[k + 1], tris[k + 2]) = (tris[k + 2], tris[k + 1]);
                f = -f;
            }
            for (int c = 0; c < 3; c++) normal[tris[k + c]] += f;
        }
        for (int r = 0; r <= rings + 4; r++)
        {
            int a = first + r * (round + 1);
            normal[a] = normal[a + round] = normal[a] + normal[a + round];
        }
        for (int k = first; k < at.Count; k++) normal[k] = normal[k].normalized;
    }

    void Stack(Vector2 middle, float wide, float tall, int salt)
    {
        int round = Mathf.Clamp((int)(wide * 14f), 40, 160), rows = Mathf.Clamp((int)(tall * 3f), 10, 110), first = at.Count;
        float R(int k, float y)
        {
            float turn = 6.2831853f * (k % round) / round, x = Mathf.Cos(turn) * wide, z = Mathf.Sin(turn) * wide, high = Mathf.Clamp01((y + 3f) / (tall + 3f));
            float slabs = rock.Face(60f + 9f * salt + (k % round < round / 2 ? k % round : round - k % round) * 6.28f * wide / round, y + 20f * salt) * 0.55f;
            return wide * (1.12f - (tall < 5f ? 0.75f : 0.5f) * high * high - 0.1f * high) * (1f + 0.34f * SeaCliff.Noise(x / wide * 1.4f + salt * 7f + y * 0.03f, z / wide * 1.4f + y * 0.05f, 30)) + 1.7f * slabs * Mathf.Min(1f, wide / 5f) * (tall < 5f ? 1f : Mathf.Min(1f, tall / 12f)) - 0.9f * Mathf.Exp(-(y - 1f) * (y - 1f) / 4f) * Mathf.Min(1f, tall / 12f);
        }
        for (int j = 0; j <= rows + 3; j++)
        {
            float t = Mathf.Min(1f, (float)j / rows), shut = j > rows ? 1f - (j - rows) / 3f : 1f;
            for (int k = 0; k <= round; k++)
            {
                float turn = 6.2831853f * k / round, slant = tall * (1f + (tall < 5f ? 0.45f : 0.1f) * Mathf.Sin(turn + salt)), y = Mathf.Lerp(-6f, slant, t), r = R(k, y) * shut;
                at.Add(new Vector3(middle.x + 0.09f * y * Mathf.Sin(salt * 2.1f) + Mathf.Cos(turn) * r, j > rows ? Mathf.Lerp(tall * 1.03f + 0.4f, y, shut) : y, middle.y + Mathf.Sin(turn) * r));
                normal.Add(Vector3.zero);
                look.Add(new Vector4(0.9f, 0.6f + 0.4f * SeaCliff.Noise(turn * wide, y, 78), j > rows && tall > 8f ? 0.8f : 0f, 0f));
            }
        }
        int from = tris.Count;
        for (int j = 0; j < rows + 3; j++)
            for (int k = 0; k < round; k++)
            {
                int a = first + j * (round + 1) + k;
                tris.AddRange(new[] { a, a + round + 2, a + 1, a, a + round + 1, a + round + 2 });
            }
        for (int k = from; k < tris.Count; k += 3)
        {
            Vector3 p = at[tris[k]], f = Vector3.Cross(at[tris[k + 1]] - p, at[tris[k + 2]] - p);
            for (int c = 0; c < 3; c++) normal[tris[k + c]] += f;
        }
        for (int j = 0; j <= rows + 3; j++)
        {
            int a = first + j * (round + 1);
            normal[a] = normal[a + round] = normal[a] + normal[a + round];
        }
        for (int k = first; k < at.Count; k++) normal[k] = normal[k].normalized;
    }
}
