using System.Collections.Generic;
using UnityEngine;

// What is drawn of an island's run-off (#1748): one mesh for the whole island, in its own frame, a ribbon a thin fall and a ribbon a stream (where it is seen, its corners saying how plainly: a rill on the sand springs up over its first metres and ends where the sea begins, a river fades over its last reach), each corner naming the row (RunOffNow.rows) that says how much runs there now, so nothing is made again as the water comes and goes. The same few triangles stand before the island itself and before its far shape. Shaders/RunOff.shader draws it.
public sealed class RunOffShape
{
    public const float Off = 0.6f, StreamEvery = 9f, Springs = 3f, WaterFrom = -0.12f, WaterTo = 0.1f, Fastest = 17f, StripsTo = 60f, Wanders = 3.2f, WanderEvery = 31f;
    const float Gravity = 9.81f;

    public readonly List<Vector3> at = new(), outward = new();
    public readonly List<Vector4> corner = new(), more = new();
    public readonly List<int> tris = new();
    public int fallTriangles;

    public static RunOffShape Of(RunOffGround ground)
    {
        var s = new RunOffShape();
        for (int k = 0; k < ground.falls.Count; k++) s.Fall(ground.falls[k], k);
        s.fallTriangles = s.tris.Count / 3;
        for (int k = 0; k < ground.streams.Count; k++) s.Stream(ground.streams[k], RunOffGround.MostFalls + k);
        return s;
    }

    public static float Aged(float drop)
    {
        float reaches = Fastest * Fastest / (2f * Gravity);
        return drop < reaches ? Mathf.Sqrt(2f * Mathf.Max(drop, 0f) / Gravity) : Fastest / Gravity + (drop - reaches) / Fastest;
    }

    static float Grain(int row) => row * 0.618034f % 1f;

    static float Sways(int row, float along) => 0.65f * Mathf.Sin(along / WanderEvery + 6.283f * Grain(row)) + 0.35f * Mathf.Sin(2.7f * along / WanderEvery + 17f * Grain(row));

    void Fall(GullyFall f, int row)
    {
        float along = 0f, whole = 0f;
        for (int k = 1; k < f.at.Count; k++) whole += (f.at[k] - f.at[k - 1]).magnitude;
        for (int k = 0; k < f.at.Count; k++)
        {
            Vector3 run = f.at[Mathf.Min(k + 1, f.at.Count - 1)] - f.at[Mathf.Max(k - 1, 0)], out_ = new(run.x, 0f, run.z);
            out_ = out_.sqrMagnitude > 1e-6f ? out_.normalized : Vector3.forward;
            if (k > 0) along += (f.at[k] - f.at[k - 1]).magnitude;
            var aside = new Vector3(-out_.z, 0f, out_.x) * (Wanders * Mathf.Min(1f, along / WanderEvery) * Sways(row, along));
            Pair(f.at[k] + (out_ + Vector3.up) * Off + aside, out_, new Vector4(0f, along, Aged(f.at[0].y - f.at[k].y), 0f), new Vector4(row, along / Mathf.Max(whole, 1f), Grain(row), 0f), k > 0);
        }
    }

    void Stream(GullyStream s, int row)
    {
        if (!s.Seen) return;
        float along = 0f;
        var was = s.at[s.seenFrom];
        bool begun = false;
        for (int k = s.seenFrom; k < s.at.Count; k++)
        {
            float step = (s.at[k] - was).magnitude;
            if (begun && !s.bedless && k < s.at.Count - 1 && step < StreamEvery) continue;
            along += step;
            was = s.at[k];
            Vector3 run = s.at[Mathf.Min(k + 1, s.at.Count - 1)] - s.at[Mathf.Max(k - 1, s.seenFrom)];
            float flat = Mathf.Max(new Vector2(run.x, run.z).magnitude, 0.01f);
            Pair(s.at[k], new Vector3(-run.z, 0f, run.x) / flat, new Vector4(0f, along, Mathf.Max(0f, -run.y / flat), 1f + Shown(s, k, along)), new Vector4(row, s.bedless ? 1f : 0f, Grain(row), s.half[k]), begun);
            begun = true;
        }
    }

    static float Shown(GullyStream s, int k, float along) => s.bedless ? Mathf.Clamp01(along / Springs) * Mathf.Clamp01((s.at[k].y - WaterFrom) / (WaterTo - WaterFrom)) : k < s.at.Count - 1 ? 1f : 0f;

    void Pair(Vector3 p, Vector3 way, Vector4 c, Vector4 m, bool joined)
    {
        int first = at.Count;
        for (int side = -1; side <= 1; side += 2)
        {
            at.Add(p);
            outward.Add(way);
            c.x = side;
            corner.Add(c);
            more.Add(m);
        }
        if (joined) tris.AddRange(new[] { first - 2, first, first - 1, first - 1, first, first + 1 });
    }
}
