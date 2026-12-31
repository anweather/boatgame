using System;
using UnityEngine;

// An island's coast on the valley isle (#1720, -valley-coast, off): the 5e game's file is nearly a square with three straight sides, which a crew's chart would show everybody. Shored gives the same ground with its shore drawn in to bays and out to capes and its corners rounded, by moving where each cell is read from; the valley, the five circles the isle's places stand in, its two streams and the spit before its landing are read from where they were, so nothing that stands there moves. The file itself is never changed.
public sealed partial class IsleFileGround
{
    public const string CoastFlag = "-valley-coast";

    public static bool Coast => CommandLine.Has(CoastFlag);

    const int CoastStep = 8;
    const float ValleyKept = 452f, ValleyFades = 150f, CircleKept = 4f, CircleFades = 150f, Ripples = 20f;

    readonly struct Pull
    {
        public readonly Vector2 at, by;
        public readonly float reach;

        public Pull(float east, float north, float byEast, float byNorth, float reach)
        {
            at = new Vector2(east, north);
            by = new Vector2(byEast, byNorth);
            this.reach = reach;
        }
    }

    static readonly Pull[] Pulls =
    {
        new Pull(-1130f, 1130f, -270f, 250f, 620f), new Pull(230f, 1130f, 0f, 280f, 460f), new Pull(620f, 1190f, -30f, -110f, 420f), new Pull(-280f, 1160f, 0f, -70f, 330f),
        new Pull(-1150f, 135f, -230f, 0f, 380f), new Pull(-1180f, 640f, 55f, 0f, 360f), new Pull(-1160f, -420f, 60f, 20f, 380f), new Pull(-1130f, -1130f, -250f, -270f, 600f),
        new Pull(-480f, -1160f, 0f, 40f, 360f), new Pull(-140f, -1130f, 0f, -150f, 300f), new Pull(1130f, 1120f, 200f, 200f, 560f), new Pull(1130f, 690f, 130f, 0f, 320f),
        new Pull(1150f, 330f, -70f, -10f, 320f), new Pull(1080f, -170f, 170f, -150f, 330f), new Pull(330f, -1000f, 170f, -190f, 330f),
    };

    public static readonly (Vector2 middle, Vector2 half)[] KeptRound =
    {
        (new Vector2(-810f, 595f), new Vector2(190f, 390f)), (new Vector2(-285f, 825f), new Vector2(300f, 190f)), (new Vector2(795f, 390f), new Vector2(200f, 175f)),
        (new Vector2(-865f, -430f), new Vector2(200f, 500f)), (new Vector2(-445f, -795f), new Vector2(255f, 270f)),
    };

    static readonly (Vector2 from, Vector2 to, float kept, float fades)[] KeptAlong =
    {
        (new Vector2(434f, -90f), new Vector2(830f, 90f), 60f, 150f), (new Vector2(0f, -430f), new Vector2(0f, -1130f), 50f, 120f), (new Vector2(300f, -300f), new Vector2(560f, -380f), 150f, 150f),
    };

    static float Smooth(float t)
    {
        float u = Mathf.Clamp01(t);
        return u * u * (3f - 2f * u);
    }

    public static float Moves(Vector2 p)
    {
        float moves = Smooth((Mathf.Max(Mathf.Abs(p.x), Mathf.Abs(p.y)) - ValleyKept) / ValleyFades);
        foreach (var (middle, half) in KeptRound)
        {
            var d = p - middle;
            float past = (new Vector2(d.x / half.x, d.y / half.y).magnitude - 1f) * Mathf.Min(half.x, half.y);
            moves *= Smooth((past - CircleKept) / CircleFades);
        }
        foreach (var (from, to, kept, fades) in KeptAlong)
        {
            var way = to - from;
            float t = Mathf.Clamp01(Vector2.Dot(p - from, way) / way.sqrMagnitude);
            moves *= Smooth(((p - from - way * t).magnitude - kept) / fades);
        }
        return moves;
    }

    static float Wave(Vector2 p, float east, float north, float a, float b) => Mathf.Sin(p.x / east + a) * Mathf.Sin(p.y / north + b);

    public static Vector2 ReadFrom(Vector2 p)
    {
        float moves = Moves(p);
        if (moves <= 0f) return p;
        var by = Ripples * new Vector2(Wave(p, 61f, 83f, 0.7f, 2.1f) + 0.6f * Wave(p, 97f, 53f, 3.9f, 1.2f), Wave(p, 79f, 57f, 4.4f, 0.3f) + 0.6f * Wave(p, 49f, 103f, 1.8f, 5.2f));
        foreach (var pull in Pulls)
        {
            float near = 1f - (p - pull.at).sqrMagnitude / (pull.reach * pull.reach);
            if (near > 0f) by += pull.by * (near * near);
        }
        return p + by * moves;
    }

    public IsleFileGround AsItLies(bool gentler = false) => Coast ? Shored().Eased(gentler) : Eased(gentler);

    public IsleFileGround Shored()
    {
        int across = (w + CoastStep - 1) / CoastStep + 1, down = (h + CoastStep - 1) / CoastStep + 1;
        var by = new Vector2[across * down];
        for (int j = 0; j < down; j++)
            for (int i = 0; i < across; i++)
            {
                var p = Middle(i * CoastStep, j * CoastStep);
                by[j * across + i] = ReadFrom(p) - p;
            }
        var high = new short[heights.Length];
        var look = new byte[looks.Length];
        int most = int.MinValue, least = int.MaxValue;
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                int k = y * w + x;
                var moved = Between(by, across, x, y);
                if (moved == Vector2.zero) (high[k], look[k]) = (heights[k], looks[k]);
                else
                {
                    var from = Middle(x, y) + moved;
                    var f = Around(from);
                    high[k] = (short)Mathf.RoundToInt(f.Mix(heights[f.a], heights[f.b], heights[f.c], heights[f.d]));
                    look[k] = looks[At(Mathf.FloorToInt(from.x / cell + w * 0.5f), Mathf.FloorToInt(h * 0.5f - from.y / cell))];
                }
                most = Math.Max(most, high[k]);
                least = Math.Min(least, high[k]);
            }
        return new IsleFileGround(w, h, cell, unit, most, least, high, look, palette);
    }

    static Vector2 Between(Vector2[] by, int across, int x, int y)
    {
        int i = x / CoastStep, j = y / CoastStep, a = j * across + i;
        float u = x % CoastStep / (float)CoastStep, v = y % CoastStep / (float)CoastStep;
        return Vector2.Lerp(Vector2.Lerp(by[a], by[a + 1], u), Vector2.Lerp(by[a + across], by[a + across + 1], u), v);
    }
}
