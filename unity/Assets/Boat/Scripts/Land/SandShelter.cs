using System.Collections.Generic;
using UnityEngine;

// What shelters the sand from the wind (#1731, RunningSand): a square map round the eye, a byte for how much of the wind each place loses behind the rocks, logs and huts near it (longest behind what is tall, narrowing downwind) and a byte for the sand that has come to rest there: a tail in the lee and a little against the foot the wind strikes. Plain sums of what stands and the wind's way; made again only when the eye has gone some metres or the wind has turned.
public sealed class SandShelter
{
    public const int Texels = 192;
    public const float Texel = 0.4f, Side = Texels * Texel;
    public const float MovesPast = 10f, TurnsPast = 0.996f, HeightsBehind = 9f, FurthestBehind = 26f, TailHeights = 3.2f, FootReach = 0.55f, Lowest = 0.12f;

    public readonly struct Stands
    {
        public readonly Vector2 at;
        public readonly float round, high;

        public Stands(Vector2 at, float round, float high)
        {
            this.at = at;
            this.round = round;
            this.high = high;
        }
    }

    public readonly byte[] map = new byte[Texels * Texels * 2];
    public Vector2 corner, middle, way;
    public bool laid;

    public Vector4 Rect => new(corner.x, corner.y, 1f / Side, 0f);

    public bool Old(Vector2 eye, Vector2 toward) => !laid || (eye - middle).sqrMagnitude > MovesPast * MovesPast || Vector2.Dot(way, toward.normalized) < TurnsPast;

    public static float Behind(in Stands s) => Mathf.Min(s.high * HeightsBehind, FurthestBehind);

    public void Lay(Vector2 eye, Vector2 toward, List<Stands> stands)
    {
        laid = true;
        middle = eye;
        way = toward.normalized;
        corner = new Vector2(Mathf.Floor(eye.x / Texel) - Texels / 2, Mathf.Floor(eye.y / Texel) - Texels / 2) * Texel;
        System.Array.Clear(map, 0, map.Length);
        for (int k = 0; k < stands.Count; k++)
            if (stands[k].high > Lowest && stands[k].round > 0f) Lay(stands[k]);
    }

    void Lay(in Stands s)
    {
        float behind = Behind(s), reach = s.round + FootReach + Texel;
        Vector2 end = s.at + way * (s.round + behind);
        int i0 = Cell(Mathf.Min(s.at.x, end.x) - reach - corner.x), i1 = Cell(Mathf.Max(s.at.x, end.x) + reach - corner.x);
        int j0 = Cell(Mathf.Min(s.at.y, end.y) - reach - corner.y), j1 = Cell(Mathf.Max(s.at.y, end.y) + reach - corner.y);
        for (int j = Mathf.Max(j0, 1); j <= Mathf.Min(j1, Texels - 2); j++)
            for (int i = Mathf.Max(i0, 1); i <= Mathf.Min(i1, Texels - 2); i++)
            {
                var (shelter, rests) = At(s, way, corner + new Vector2(i + 0.5f, j + 0.5f) * Texel);
                int k = (j * Texels + i) * 2;
                map[k] = (byte)Mathf.Max(map[k], Mathf.RoundToInt(255f * shelter));
                map[k + 1] = (byte)Mathf.Max(map[k + 1], Mathf.RoundToInt(255f * rests));
            }
    }

    static int Cell(float metres) => Mathf.FloorToInt(metres / Texel);

    public static (float shelter, float rests) At(in Stands s, Vector2 way, Vector2 place)
    {
        var d = place - s.at;
        float along = Vector2.Dot(d, way), across = Mathf.Abs(d.x * way.y - d.y * way.x), behind = Behind(s);
        float from = -Mathf.Sqrt(Mathf.Max(s.round * s.round - across * across, 0f));
        float gone = Mathf.Clamp01((along - from) / (s.round + behind));
        float wide = s.round * (1f - 0.55f * gone), edge = 0.25f + 0.35f * s.round * gone;
        float shelter = along < from ? 0f : (1f - Smooth(0.45f, 1f, gone)) * (1f - Smooth(wide - edge, wide + edge, across));
        float tail = Mathf.Min(s.high * TailHeights, 5f), past = Mathf.Clamp01((along - s.round * 0.5f) / (s.round * 0.5f + tail));
        float lee = along < s.round * 0.5f ? 0f : (1f - Smooth(0.35f, 1f, past)) * (1f - Smooth(0.5f, 1f, across / Mathf.Max(s.round * (1f - past), 0.05f)));
        float off = d.magnitude - s.round, struck = Mathf.Clamp01(-along / Mathf.Max(d.magnitude, 0.01f));
        float foot = off < 0f || off > FootReach ? 0f : (1f - off / FootReach) * struck * 0.8f;
        return (shelter, Mathf.Max(lee, foot));
    }

    static float Smooth(float a, float b, float x)
    {
        float t = Mathf.Clamp01((x - a) / (b - a));
        return t * t * (3f - 2f * t);
    }
}
