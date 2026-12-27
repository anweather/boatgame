using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// How low the home village's eaves, awnings, lamps and beams hang where a player walks, from the shapes it is drawn by: over a grid of small squares round each house the underside of the lowest thing between a stoop and a head's height over the floor or the ground there. What gives way (leaves, flowers, rope) is not in it, nor what hangs so low that one walks round it. The body ducks by it (World/Overhead, OwnDuck). It takes most of a second in the game, so nobody waits for it but feet beside a house: it is made house by house once nobody is held in the dark any more (LowWork.OutOfSight), or there and then if somebody already stands by one.
public sealed class HomeHeadRoom
{
    public const float Cell = 0.1f, Round = 1.5f, Head = 0.12f, Lowest = 1.28f, Highest = 1.9f;

    sealed class Field
    {
        public HomeHut house;
        public Vector2 from;
        public int wide, deep;
        public float[] floor, low;
    }

    readonly List<Field> fields = new();
    readonly Task making;

    public bool Made => making.IsCompleted;

    public HomeHeadRoom(HomeVillagePlan plan, params KitMesh[] drawn)
    {
        foreach (var h in plan.huts) fields.Add(About(h));
        making = LowWork.OutOfSight(() => LowWork.For(0, fields.Count, i => Make(fields[i], plan, drawn)));
    }

    static Field About(HomeHut h)
    {
        float reach = new Vector2(h.wide, h.deep).magnitude * 0.5f + Round;
        int cells = Mathf.CeilToInt(reach * 2f / Cell);
        return new Field { house = h, from = h.at - Vector2.one * reach, wide = cells, deep = cells };
    }

    static void Make(Field f, HomeVillagePlan plan, KitMesh[] drawn)
    {
        var h = f.house;
        f.floor = new float[f.wide * f.deep];
        f.low = new float[f.floor.Length];
        for (int i = 0; i < f.floor.Length; i++)
        {
            var p = f.from + new Vector2(i % f.wide + 0.5f, i / f.wide + 0.5f) * Cell;
            f.floor[i] = h.Outside(p) < (h.raise == HomeRaise.Stilts ? HomeNights.PastTheDeck : 0f) ? h.floor : plan.Ground(p);
            f.low[i] = float.PositiveInfinity;
        }
        foreach (var mesh in drawn)
            foreach (var skin in mesh.skins)
                if (!HomeVillageSolids.GivesWay(skin.look)) Hang(f, skin);
        f.low = Wider(f);
        f.floor = null;
    }

    static void Hang(Field f, KitMesh.Skin skin)
    {
        for (int i = 0; i + 2 < skin.triangles.Count; i += 3) Hang(f, skin.vertices[skin.triangles[i]], skin.vertices[skin.triangles[i + 1]], skin.vertices[skin.triangles[i + 2]]);
    }

    static void Hang(Field f, Vector3 a, Vector3 b, Vector3 c)
    {
        Vector3 lo = Vector3.Min(a, Vector3.Min(b, c)), hi = Vector3.Max(a, Vector3.Max(b, c));
        int x0 = Mathf.Max(0, Mathf.CeilToInt((lo.x - f.from.x) / Cell - 0.5f)), x1 = Mathf.Min(f.wide - 1, Mathf.FloorToInt((hi.x - f.from.x) / Cell - 0.5f));
        int z0 = Mathf.Max(0, Mathf.CeilToInt((lo.z - f.from.y) / Cell - 0.5f)), z1 = Mathf.Min(f.deep - 1, Mathf.FloorToInt((hi.z - f.from.y) / Cell - 0.5f));
        for (int k = 0, n = (x1 - x0 + 1) * (z1 - z0 + 1); x1 >= x0 && z1 >= z0 && k < n; k++)
        {
            int x = x0 + k % (x1 - x0 + 1), z = z0 + k / (x1 - x0 + 1), i = z * f.wide + x;
            float y = At(a, b, c, f.from.x + (x + 0.5f) * Cell, f.from.y + (z + 0.5f) * Cell);
            if (y >= f.floor[i] + Lowest && y <= f.floor[i] + Highest) f.low[i] = Mathf.Min(f.low[i], y);
        }
    }

    static float At(Vector3 a, Vector3 b, Vector3 c, float x, float z)
    {
        float d = (b.z - c.z) * (a.x - c.x) + (c.x - b.x) * (a.z - c.z);
        if (Mathf.Abs(d) < 1e-8f) return float.NaN;
        float u = ((b.z - c.z) * (x - c.x) + (c.x - b.x) * (z - c.z)) / d, v = ((c.z - a.z) * (x - c.x) + (a.x - c.x) * (z - c.z)) / d;
        return u < 0f || v < 0f || u + v > 1f ? float.NaN : u * a.y + v * b.y + (1f - u - v) * c.y;
    }

    static float[] Wider(Field f)
    {
        int n = Mathf.CeilToInt(Head / Cell);
        var low = (float[])f.low.Clone();
        for (int i = 0; i < low.Length; i++)
            for (int k = 0; k < (2 * n + 1) * (2 * n + 1); k++)
            {
                int x = i % f.wide + k % (2 * n + 1) - n, z = i / f.wide + k / (2 * n + 1) - n;
                if (x >= 0 && z >= 0 && x < f.wide && z < f.deep) low[i] = Mathf.Min(low[i], f.low[z * f.wide + x]);
            }
        return low;
    }

    public float Over(Vector3 feet)
    {
        float least = float.PositiveInfinity;
        foreach (var f in fields)
        {
            int x = Mathf.FloorToInt((feet.x - f.from.x) / Cell), z = Mathf.FloorToInt((feet.z - f.from.y) / Cell);
            if (x < 0 || z < 0 || x >= f.wide || z >= f.deep) continue;
            making.Wait();
            float low = f.low[z * f.wide + x];
            if (low > feet.y + 1f) least = Mathf.Min(least, low);
        }
        return least;
    }
}
