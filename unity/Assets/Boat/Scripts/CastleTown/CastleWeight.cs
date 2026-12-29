using System.Collections.Generic;
using UnityEngine;

// What the castle town costs to draw (#1824): its triangles from one place, all the way round, each piece of ground of 64 m at the fineness its distance asks for, and what is only seen from close by in pieces of 16 m. The page draws by these same distances.
public sealed class CastleWeight
{
    public const float Piece = 64f, Small = 16f, HandTo = 24f, NearTo = 48f, MidTo = 170f, FarTo = 950f;

    sealed class Held
    {
        public Vector3 low = Vector3.one * 1e9f, high = Vector3.one * -1e9f;
        public readonly int[] triangles = new int[5];
    }

    readonly Dictionary<(int, int, int), Held> pieces = new();

    public CastleWeight(IReadOnlyList<CastleFace> faces)
    {
        foreach (var f in faces)
        {
            Vector3 mid = (f.a + f.c) * 0.5f;
            if (f.step == CastleGatehouse.Up) continue;
            var key = (Mathf.FloorToInt(mid.x / Size(f.seen)), Mathf.FloorToInt(mid.z / Size(f.seen)), (int)f.seen);
            if (!pieces.TryGetValue(key, out var held)) pieces[key] = held = new Held();
            held.low = Vector3.Min(held.low, f.a);
            held.high = Vector3.Max(held.high, f.c);
            for (int level = 0; level < 5; level++)
                if (((int)f.seen >> level & 1) == 1) held.triangles[level] += f.triangle ? 1 : 2;
        }
    }

    public static float Size(CastleSeen seen) => seen == CastleSeen.Hand ? Small : Piece;

    public static int Level(float metres) => metres < NearTo ? 0 : metres < MidTo ? 1 : metres < FarTo ? 2 : 3;

    public int From(Vector3 eye)
    {
        int sum = 0;
        foreach (var p in pieces.Values)
        {
            float away = Mathf.Max(0f, (new Vector3(Mathf.Clamp(eye.x, p.low.x, p.high.x), Mathf.Clamp(eye.y, p.low.y, p.high.y), Mathf.Clamp(eye.z, p.low.z, p.high.z)) - eye).magnitude);
            sum += p.triangles[Level(away)] + (away < HandTo ? p.triangles[4] : 0);
        }
        return sum;
    }
}
