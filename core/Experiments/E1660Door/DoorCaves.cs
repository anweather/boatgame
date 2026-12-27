// The caves the sea has eaten into the foot of the Evening Door's cliffs (#1660): where the wall stands in water, every forty metres or so there may be one, a boat's length deep at most, high and narrow with a pointed roof, going straight in from the wall. None by the arch, where a way runs or near the village.
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class DoorCaves
{
    const float Deepest = 11.5f, Apart = 38f, Floor = -3f;

    readonly struct Cave
    {
        public readonly Vector2 at, into;
        public readonly float wide, high, deep, leans;

        public Cave(Vector2 at, Vector2 into, float wide, float high, float deep, float leans) => (this.at, this.into, this.wide, this.high, this.deep, this.leans) = (at, into, wide, high, deep, leans);
    }

    readonly List<Cave> all = new();

    public int Count => all.Count;

    public IEnumerable<Vector2> Mouths => all.Select(c => c.at);

    public DoorCaves(DoorField field)
    {
        var may = new List<(float turn, Vector2 at, Vector2 into, int key)>();
        for (int j = -130; j <= 130; j++)
            for (int i = -130; i <= 130; i++)
            {
                var p = new Vector3(i * 4f, 5f, j * 4f);
                float f = field.Old(p);
                if (Mathf.Abs(f) > 2f || field.big.Kept(p.x, p.z) < 26f) continue;
                if (p.x < -185f && Mathf.Abs(p.z - DoorIsland.DoorNorth) < 92f) continue;
                var n = field.Out(p, 4f);
                var way = new Vector2(n.x, n.z).normalized;
                if (Mathf.Abs(n.y) > 0.45f || field.big.Height(p.x + 9f * way.x, p.z + 9f * way.y) > -0.8f || field.Old(p - new Vector3(way.x, 0f, way.y) * 20f) > -13f) continue;
                int key = (j + 200) * 500 + i;
                may.Add((Seeded.Unit(DoorBake.Seed, 17300, key) - DoorBig.SoftAtTheSea(new Vector2(p.x, p.z)), new Vector2(p.x, p.z) - way * f, -way, key));
            }
        foreach (var (_, at, into, key) in may.OrderBy(m => m.turn).ThenBy(m => m.key))
        {
            if (all.Any(c => (c.at - at).magnitude < Apart)) continue;
            float U(int what) => Seeded.Unit(DoorBake.Seed, 17301 + what, key);
            float soft = DoorBig.SoftAtTheSea(at), big = Mathf.Max(U(0) * U(1), soft * (0.25f + 0.4f * U(1)));
            all.Add(new Cave(at, into, 2.6f + 6.4f * big + 0.8f * U(2), 8f + 22f * big + 3f * U(3), 5f + (Deepest - 5f) * Mathf.Sqrt(U(4)), 0.5f * (U(5) - 0.5f)));
        }
    }

    public float Hollow(Vector3 p)
    {
        if (p.y > 36f || p.y < Floor) return -9f;
        float most = DoorFall.Hollow(p);
        foreach (var c in all)
        {
            float x = p.x - c.at.x, z = p.z - c.at.y;
            if (x * x + z * z > 460f) continue;
            float v = x * c.into.x + z * c.into.y, u = z * c.into.x - x * c.into.y - c.leans * p.y;
            u += 0.7f * Shaping.Noise(p.y / 4f, v / 5f, 1721);
            float t = Mathf.Clamp01(v / c.deep), wide = c.wide * (1.15f - 0.75f * t), side = Mathf.Abs(u) / wide;
            float roof = c.high * (1f - 0.55f * t) * (1f - Mathf.Pow(Mathf.Min(side, 1f), 1.8f)) + 1.1f * Shaping.Noise(p.x / 2.6f, p.z / 2.6f, 1722);
            most = Mathf.Max(most, Mathf.Min((roof - p.y) * 0.6f, Mathf.Min(wide - Mathf.Abs(u), Mathf.Min(0.8f * (c.deep - v), v + 9f))));
        }
        return most;
    }

    public bool Within(Vector3 p, float reach) => p.y < 35f + reach && (DoorFall.Hollow(p) > -9f || all.Any(c => new Vector2(p.x - c.at.x, p.z - c.at.y).magnitude < 21f + reach));

    public void Asked(System.Func<float, float, DoorBody> body, System.Action<string> say)
    {
        foreach (var c in all)
        {
            var b = body(c.at.x, c.at.y);
            int open = 0, heaped = 0, asked = 0;
            for (float v = 0f; v < c.deep * 0.7f; v += 1f)
                for (float y = 1f; y < 0.4f * c.high; y += 1f, asked++)
                {
                    var p = new Vector3(c.at.x + v * c.into.x, y, c.at.y + v * c.into.y);
                    if (!b.Solid(p)) open++;
                    else if (b.Heaped(p)) heaped++;
                }
            say($"a cave at {c.at}, {2f * c.wide:0.0} m wide, {c.high:0.0} high, {c.deep:0.0} deep: {100 * open / asked} in a hundred open, {100 * heaped / asked} under the heap");
        }
    }
}
