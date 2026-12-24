using System.Collections.Generic;
using UnityEngine;

// The specks of a whale's breath and of the water off her tail (#1502): square cards, each with four numbers of its own from the fixed hash and whether it is a heavy drop, that WhaleSpout.shader moves, so nothing is stepped and every machine draws the same spout; and what the shader is handed of her: where the breath left her and how long ago, and where her tail's edge was through the last moments, with how much water it had left to shed.
public static class WhaleDrops
{
    public const int Breath = 520, Tail = 1700, TailWas = 12;
    public const float SpoutLasts = 6.6f, TailEvery = 0.35f, TailFrom = 93f, TailTo = 107f, SpoutPixel = 1.5f, BreathHeavy = 0.16f, TailHeavy = 0.35f;

    public static (List<Vector3> own, List<Vector3> more, List<Vector2> corner, List<int> tris) Cards(int count, float heavy)
    {
        var own = new List<Vector3>();
        var more = new List<Vector3>();
        var corner = new List<Vector2>();
        var tris = new List<int>();
        for (int i = 0; i < count; i++)
        {
            var a = new Vector3(Seeded.Unit(1502, i, 0), Seeded.Unit(1502, i, 1), Seeded.Unit(1502, i, 2));
            var b = new Vector3(Seeded.Unit(1502, i, 3), Seeded.Unit(1502, i, 4) < heavy ? 1f : 0f, 0f);
            int first = own.Count;
            foreach (var c in new[] { new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(0f, 1f) })
            {
                own.Add(a);
                more.Add(b);
                corner.Add(c);
            }
            tris.AddRange(new[] { first, first + 1, first + 2, first, first + 2, first + 3 });
        }
        return (own, more, corner, tris);
    }

    public static bool TailSheds(float into) => into > TailFrom && into < TailTo;

    public static float PixelShare(float fovDegrees, float pixelsHigh) => SpoutPixel * 2f * Mathf.Tan(fovDegrees * 0.5f * Mathf.Deg2Rad) / pixelsHigh;

    static readonly WhalePose was = new();

    public static void TailEdge(WhaleGroup g, int member, WhaleVisit visit, double world, float sea, Vector4[] into)
    {
        for (int i = 0; i < TailWas; i++)
        {
            double then = world - i * TailEvery;
            was.Set(g, member, visit, then);
            Vector3 middle = was.Point(14.85f, 0f, 0f), tip = was.Point(14.95f, WhaleShape.FlukeHalf * 0.95f, 0f), centre = was.Point(14.95f, 0f, 0f);
            float clear = Mathf.Clamp01((middle.y - 0.15f) / 0.5f), since = Mathf.Clamp01((was.into - TailFrom) / 2f);
            float dries = was.into < 97f ? 1f : Mathf.Exp(-(was.into - 97f) / 2.6f);
            into[i * 2] = new Vector4(middle.x, middle.y + sea, middle.z, clear * since * dries);
            var out_ = tip - centre;
            into[i * 2 + 1] = new Vector4(out_.x, out_.y, out_.z, 0f);
        }
    }
}
