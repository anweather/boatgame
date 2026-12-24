// The fallen stones' shapes (#1660): thirty six convex blocks made once, a third of them squarish, a third slabs, a third lengths of broken column, each laid many times, turned and sized; a stone in the ring is only a place, a turn, a size and which of them it is.
using System.Linq;
using UnityEngine;

public static class DoorStones
{
    public const int Count = 36;
    public static readonly ConvexRock[] All = Enumerable.Range(0, Count).Select(Made).ToArray();

    static ConvexRock Made(int k)
    {
        float U(int what) => Seeded.Unit(1660, 17000 + what, k);
        ConvexRock body;
        if (k % 3 == 2)
        {
            float high = 0.9f + 1.5f * U(0);
            body = ConvexRock.Box(new Vector3(-1f, -high, -1f), new Vector3(1f, high, 1f));
            int sides = U(1) < 0.4f ? 5 : 6;
            for (int s = 0; s < sides; s++)
            {
                float a = 6.2832f * (s + 0.35f * (U(10 + s) - 0.5f)) / sides;
                body = body.Under(new RockCut(new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)), 0.72f + 0.16f * U(20 + s))) ?? body;
            }
            body = body.Under(new RockCut(new Vector3(U(2) - 0.5f, 2f, U(3) - 0.5f).normalized, high * 0.86f)) ?? body;
        }
        else
        {
            var half = k % 3 == 0 ? new Vector3(1f, 0.75f + 0.3f * U(0), 0.8f + 0.3f * U(1)) : new Vector3(1.3f + 0.4f * U(0), 0.34f + 0.2f * U(1), 0.9f + 0.3f * U(2));
            body = ConvexRock.Box(half * -1f, half);
            for (int s = 0; s < 3; s++)
            {
                var way = new Vector3(U(30 + s) - 0.5f, 0.5f * (U(33 + s) - 0.5f), U(36 + s) - 0.5f).normalized;
                body.Reach(way, out _, out float far);
                body = body.Under(new RockCut(way, far * (0.62f + 0.2f * U(39 + s)))) ?? body;
            }
        }
        for (int s = 0; s < 5; s++)
        {
            var way = new Vector3(U(50 + s) - 0.5f, U(56 + s) - 0.5f, U(62 + s) - 0.5f).normalized;
            body.Reach(way, out _, out float far);
            body = body.Under(new RockCut(way, far * (0.8f + 0.16f * U(68 + s)))) ?? body;
        }
        return body;
    }

    static readonly Vector3[] middles = All.Select(b =>
    {
        b.Volume(out var m);
        return m;
    }).ToArray();

    static readonly float[] volumes = All.Select(b => b.Volume(out _)).ToArray();

    public static Vector3 Middle(int shape) => middles[shape];

    public static float Volume(int shape) => volumes[shape];

    public static int Shape(int key) => (int)(Seeded.Unit(1660, 17090, key) * (Count - 0.001f));

    public static RockPiece Of(int shape, float volume)
    {
        var p = RockPiece.Of(All[shape], shape, 0);
        float by = Mathf.Pow(volume / p.volume, 0.33333f);
        for (int k = 0; k < p.corners.Length; k++) p.corners[k] *= by;
        p.round *= by;
        p.volume = volume;
        return p;
    }
}
