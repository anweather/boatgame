using System.Collections.Generic;
using UnityEngine;

// What a legend leaves on its island's ground as the footprints' drawing takes it (K43, K45): a night's hoofprints (one a step: at a walk the hind hoof comes down in the fore's own print), the rings where it drank and the place it lay, each with its moment from the track's beginning; and the great bird's white streak draped down its crag. Places are round the island's middle on the ground as drawn.
public static class GroundMarks
{
    public const float Print = 0f, Rings = 1f, Lay = 2f, Streak = 3f, Breath = 4f;
    public const float PrintSquare = 0.42f, RingSquare = 2.2f, LayLong = 2.5f, LayWide = 1.7f, Lift = 0.014f, BreathSquare = 0.8f, BreathHigh = 0.1f, WaterWithin = 9f;

    public static PrintQuads Of(HoofTrack track, System.Func<Vector2, float> drawn, System.Func<Vector2, bool> fresh, float pace)
    {
        var quads = new PrintQuads { keepsCorners = true };
        foreach (var p in track.prints)
            if (p.fore) Laid(quads, drawn, p.at, p.forward, PrintSquare, PrintSquare, Lift, p.left, Print, (float)(p.made - track.begins));
        foreach (var p in track.prints)
            if (p.fore) quads.Add(new Vector3(p.at.x, drawn(p.at) + BreathHigh, p.at.y), Vector3.forward, Vector3.up, BreathSquare, BreathSquare, 0f, false, new Color(Breath, 0f, 0f, 1f), new Vector2((float)(p.made - track.begins), 0f));
        if (Drank(track, fresh, out var water)) quads.Add(new Vector3(water.x, drawn(water), water.y), Vector3.forward, Vector3.up, RingSquare, RingSquare, 0.05f, false, new Color(Rings, 0f, 0f, 1f), new Vector2(track.drinksAt / pace, 0f));
        LayAt(track, out var lay, out var way);
        Laid(quads, drawn, lay, way, LayLong, LayWide, 0.03f, false, Lay, track.trail.length / pace + 1f);
        return quads;
    }

    public static bool Drank(HoofTrack track, System.Func<Vector2, bool> fresh, out Vector2 water)
    {
        var from = track.trail.At(track.drinksAt);
        water = from;
        for (float r = 0.5f; r <= WaterWithin; r += 0.5f)
            for (int k = 0; k < 16; k++)
            {
                var to = new Vector2(Mathf.Cos(k * Mathf.PI / 8f), Mathf.Sin(k * Mathf.PI / 8f));
                if (!fresh(from + to * r)) continue;
                water = fresh(from + to * (r + 0.8f)) ? from + to * (r + 0.8f) : from + to * r;
                return true;
            }
        return false;
    }

    public static void LayAt(HoofTrack track, out Vector2 at, out Vector2 way)
    {
        way = track.trail.Heading(track.trail.length, HoofTrack.HeadingOver);
        at = track.trail.At(track.trail.length) + way * (LayLong * 0.35f);
    }

    static void Laid(PrintQuads quads, System.Func<Vector2, float> drawn, Vector2 at, Vector2 way, float length, float width, float lift, bool left, float kind, float time)
    {
        var up = Normal(drawn, at, 0.25f);
        var ahead = Vector3.ProjectOnPlane(new Vector3(way.x, 0f, way.y), up).normalized;
        quads.Add(new Vector3(at.x, drawn(at), at.y), ahead, up, length, width, lift, left, new Color(kind, 0f, 0f, 1f), new Vector2(time, 0f));
    }

    public static Vector3 Normal(System.Func<Vector2, float> drawn, Vector2 at, float over) =>
        new Vector3(drawn(at - new Vector2(over, 0f)) - drawn(at + new Vector2(over, 0f)), 2f * over, drawn(at - new Vector2(0f, over)) - drawn(at + new Vector2(0f, over))).normalized;

    public static PrintQuads Of(RocSigns signs, System.Func<Vector2, float> drawn)
    {
        var quads = new PrintQuads { keepsCorners = true };
        const int Across = 9;
        var side = new Vector2(-signs.down.y, signs.down.x);
        float run = 0f;
        var last = signs.lip - signs.down * 2f;
        float lastHigh = drawn(last);
        int rows = 0;
        for (float s = -2f; s < 60f && run < RocSigns.StreakLong; s += RocSigns.StreakStep, rows++)
        {
            var middle = signs.lip + signs.down * s;
            float high = drawn(middle);
            run += new Vector2((middle - last).magnitude, high - lastHigh).magnitude;
            last = middle;
            lastHigh = high;
            if (high < 0.6f) break;
            for (int i = 0; i < Across; i++)
            {
                var at = middle + side * ((i / (Across - 1f) * 2f - 1f) * signs.Wide(run));
                var up = Normal(drawn, at, 0.5f);
                quads.verts.Add(new Vector3(at.x, drawn(at), at.y) + up * 0.07f);
                quads.corners.Add(Vector3.zero);
                quads.normals.Add(up);
                quads.uvs.Add(new Vector2(i / (Across - 1f), run / RocSigns.StreakLong));
                quads.times.Add(Vector2.zero);
                quads.colors.Add(new Color(Streak, 0f, 0f, 1f));
            }
        }
        for (int j = 0; j + 1 < rows; j++)
            for (int i = 0; i + 1 < Across; i++)
            {
                int k = j * Across + i;
                if (k + Across + 1 >= quads.verts.Count) continue;
                quads.tris.AddRange(new[] { k, k + Across, k + 1, k + 1, k + Across, k + Across + 1 });
            }
        return quads;
    }
}
