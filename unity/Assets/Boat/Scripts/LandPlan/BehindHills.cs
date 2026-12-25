// What of an island its own hills hide from an eye (#1647): round the eye the ground is looked along in thin slices and each slice keeps how steeply one must look up to see over all the ground nearer than a distance, taken lower than it is wherever it is not sure (the lowest ground under the slice, a little under that for the coarser grounds drawn far off, nothing at all from ground that is not drawn), and for every eye within Room of the one it was made for, so that a thing said to be hidden is hidden wherever that eye stands. Made on a worker; asked with a thing's box.
using System;
using UnityEngine;

public sealed class HillGround
{
    public const float Under = 0.6f;
    const int Levels = 6;

    readonly float[][] low = new float[Levels][];
    readonly int[] wide = new int[Levels];
    public readonly float half, step, highest;
    public readonly int n;

    public HillGround(float[] heights, int n, float step, float half, Func<int, int, bool> hole = null)
    {
        this.half = half;
        this.step = step;
        this.n = n;
        int q = wide[0] = n - 1;
        var first = low[0] = new float[q * q];
        highest = float.MinValue;
        for (int j = 0; j < q; j++)
            for (int i = 0; i < q; i++)
            {
                int a = j * n + i;
                float least = Mathf.Min(Mathf.Min(heights[a], heights[a + 1]), Mathf.Min(heights[a + n], heights[a + n + 1]));
                highest = Mathf.Max(highest, least);
                first[j * q + i] = hole != null && hole(i, j) ? float.MinValue : least - Under;
            }
        for (int l = 1; l < Levels; l++)
        {
            int was = wide[l - 1], now = wide[l] = (was + 1) / 2;
            var from = low[l - 1];
            var to = low[l] = new float[now * now];
            for (int j = 0; j < now; j++)
                for (int i = 0; i < now; i++)
                {
                    int i1 = Mathf.Min(2 * i + 1, was - 1), j1 = Mathf.Min(2 * j + 1, was - 1);
                    to[j * now + i] = Mathf.Min(Mathf.Min(from[2 * j * was + 2 * i], from[2 * j * was + i1]), Mathf.Min(from[j1 * was + 2 * i], from[j1 * was + i1]));
                }
        }
    }

    public float Lowest(int i, int j) => i < 0 || j < 0 || i >= wide[0] || j >= wide[0] ? float.MinValue : low[0][j * wide[0] + i];

    public float Lowest(float x, float z, float round)
    {
        int l = 0;
        float cell = step;
        while (l < Levels - 1 && cell < 2f * round)
        {
            l++;
            cell *= 2f;
        }
        int w = wide[l], i0 = Mathf.FloorToInt((x - round + half) / cell), i1 = Mathf.FloorToInt((x + round + half) / cell), j0 = Mathf.FloorToInt((z - round + half) / cell), j1 = Mathf.FloorToInt((z + round + half) / cell);
        if (i0 < 0 || j0 < 0 || i1 >= w || j1 >= w) return float.MinValue;
        float least = float.MaxValue;
        for (int j = j0; j <= j1; j++)
            for (int i = i0; i <= i1; i++) least = Mathf.Min(least, low[l][j * w + i]);
        return least;
    }
}

public sealed class BehindHills
{
    public const int Slices = 720;
    public const float First = 8f, Grows = 1.015f, RoomNear = 3f, RoomShare = 0.012f, RoomUp = 1.5f, Margin = 0.001f;

    public readonly Vector3 eye;
    public readonly float room;
    readonly float[] rings;
    readonly float[] over;

    public static float RoomFor(Vector3 eye, float half) => Mathf.Max(RoomNear, RoomShare * (Mathf.Max(Mathf.Abs(eye.x), Mathf.Abs(eye.z)) - half));

    public BehindHills(HillGround ground, Vector3 eye)
    {
        this.eye = eye;
        room = RoomFor(eye, ground.half);
        float far = new Vector2(eye.x, eye.z).magnitude + ground.half * 1.42f;
        float near = Mathf.Max(First + room, Mathf.Max(Mathf.Abs(eye.x), Mathf.Abs(eye.z)) - ground.half - room);
        int count = 2;
        for (float d = near; d < far; d = Further(d)) count++;
        rings = new float[count];
        rings[0] = near;
        for (int k = 1; k < count; k++) rings[k] = Further(rings[k - 1]);
        over = new float[Slices * count];
        float high = eye.y + RoomUp;
        for (int s = 0; s < Slices; s++)
        {
            float a = (s + 0.5f) * 2f * Mathf.PI / Slices, x = Mathf.Sin(a), z = Mathf.Cos(a), best = float.MinValue;
            over[s * count] = best;
            for (int k = 0; k + 1 < count; k++)
            {
                float from = rings[k], d = 0.5f * (from + Further(from)), round = room + d * Mathf.PI / Slices;
                float up = ground.Lowest(eye.x + x * d, eye.z + z * d, round) - high;
                if (up > -1e6f) best = Mathf.Max(best, up / (up > 0f ? d + round : Mathf.Max(1f, d - round)));
                over[s * count + k + 1] = best;
            }
        }
    }

    static float Further(float d) => Mathf.Max(d + 5f, d * Grows);

    public bool Holds(Vector3 at) => new Vector2(at.x - eye.x, at.z - eye.z).sqrMagnitude <= room * room && at.y <= eye.y + RoomUp;

    public bool Moved(Vector3 at) => new Vector2(at.x - eye.x, at.z - eye.z).sqrMagnitude > 0.2f * room * room || at.y > eye.y + 0.5f * RoomUp || at.y < eye.y - 6f;

    public bool Hides(Vector3 lo, Vector3 hi)
    {
        float dx = Mathf.Max(0f, Mathf.Max(lo.x - eye.x, eye.x - hi.x)), dz = Mathf.Max(0f, Mathf.Max(lo.z - eye.z, eye.z - hi.z)), near = Mathf.Sqrt(dx * dx + dz * dz) - room;
        if (near <= rings[0]) return false;
        int k = 0;
        while (k + 1 < rings.Length && rings[k + 1] + 1.42f * (room + Mathf.PI * rings[k + 1] / Slices) <= near) k++;
        if (k == 0) return false;
        float up = hi.y - (eye.y + RoomUp), least = up / near + Margin;
        if (up <= 0f) least = up / (near + 2f * room + (hi - lo).magnitude) + Margin;
        var middle = (lo + hi) * 0.5f;
        float about = Mathf.Atan2(middle.x - eye.x, middle.z - eye.z), off = 0f;
        for (int c = 0; c < 4; c++)
        {
            float a = Mathf.Atan2((c & 1) == 0 ? lo.x - eye.x : hi.x - eye.x, (c & 2) == 0 ? lo.z - eye.z : hi.z - eye.z);
            off = Mathf.Max(off, Mathf.Abs(Mathf.Repeat(a - about + Mathf.PI, 2f * Mathf.PI) - Mathf.PI));
        }
        int s0 = Mathf.FloorToInt((about - off) * Slices / (2f * Mathf.PI)), s1 = Mathf.FloorToInt((about + off) * Slices / (2f * Mathf.PI)), count = rings.Length;
        for (int s = s0; s <= s1; s++)
            if (over[((s % Slices) + Slices) % Slices * count + k] <= least) return false;
        return true;
    }
}
