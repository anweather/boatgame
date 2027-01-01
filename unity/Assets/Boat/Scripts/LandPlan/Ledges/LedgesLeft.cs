// What somebody left on the high place behind the pass (699): a boat as long as a forearm, carved with a knife, under a roof of three stones, its bow to the sea. Nothing to take: a thing to look at and to wonder over.
using System.Collections.Generic;
using UnityEngine;

public sealed class LedgesLeft
{
    public const float Long = 0.44f, Wide = 0.13f, High = 0.085f;
    const int Along = 14, Round = 9;

    public readonly List<Vector3> verts = new();
    public readonly List<int> tris = new();

    public static LedgesLeft Of(Vector3 at, Vector2 out_)
    {
        var made = new LedgesLeft();
        Vector3 ahead = new(out_.x, 0f, out_.y), side = new(out_.y, 0f, -out_.x);
        made.Hull(at, ahead, side, 1f, 0f);
        made.Hull(at + Vector3.up * 0.014f, ahead, side, 0.82f, 0.001f);
        made.Bar(at + ahead * 0.03f + Vector3.up * 0.075f, side, 0.052f, 0.008f, ahead);
        made.Bar(at - ahead * 0.09f + Vector3.up * 0.075f, side, 0.045f, 0.008f, ahead);
        made.Bar(at + ahead * 0.05f + Vector3.up * 0.11f, Vector3.up, 0.09f, 0.006f, ahead);
        return made;
    }

    static float Half(float u) => Mathf.Sqrt(Mathf.Max(0f, 1f - Mathf.Pow(Mathf.Abs(u), u > 0f ? 2f : 3.4f)));

    void Hull(Vector3 at, Vector3 ahead, Vector3 side, float share, float lift)
    {
        int first = verts.Count;
        for (int i = 0; i <= Along; i++)
            for (int j = 0; j <= Round; j++)
            {
                float u = i / (float)Along * 2f - 1f, turn = (j / (float)Round - 0.5f) * Mathf.PI, wide = Half(u) * Wide * 0.5f * share, sheer = 0.022f * u * u;
                verts.Add(at + ahead * (u * Long * 0.5f * share) + side * (Mathf.Sin(turn) * wide) + Vector3.up * (High * (1f - Mathf.Cos(turn) * (0.25f + 0.75f * Half(u))) + sheer + lift));
            }
        for (int i = 0; i < Along; i++)
            for (int j = 0; j < Round; j++)
            {
                int a = first + i * (Round + 1) + j, b = a + 1, c = a + Round + 1, d = c + 1;
                tris.AddRange(share == 1f ? new[] { a, c, b, b, c, d } : new[] { a, b, c, b, d, c });
            }
    }

    void Bar(Vector3 at, Vector3 way, float half, float thick, Vector3 ahead)
    {
        int first = verts.Count;
        var other = Vector3.Cross(way, ahead).normalized;
        for (int end = -1; end <= 1; end += 2)
            for (int k = 0; k < 5; k++)
            {
                float turn = k * 2f * Mathf.PI / 5f;
                verts.Add(at + way * (half * end) + (ahead * Mathf.Cos(turn) + other * Mathf.Sin(turn)) * thick);
            }
        for (int k = 0; k < 5; k++)
        {
            int a = first + k, b = first + (k + 1) % 5;
            tris.AddRange(new[] { a, b, a + 5, b, b + 5, a + 5 });
        }
    }
}
