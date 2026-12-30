using System.Collections.Generic;
using UnityEngine;

// The trees' trunks as rounds a body cannot pass (L15): each island's palms, screwpines and forest trees laid as short upright rounds on a 4 m grid when it is raised and dropped with it, and a walker, a jumper or a flyer pushed out of any round its body's height meets, so only the rounds of the cell it stands in and its neighbours are ever looked at.
public static class SolidTrunks
{
    public const float Cell = 4f, Room = 0.3f, Low = 0.1f, High = 1.9f, Span = 0.8f;

    public struct Round
    {
        public Vector2 at;
        public float radius, bottom, top;
        public string kind;
        public bool foot;
    }

    public static bool On = true;

    static readonly Dictionary<long, List<Round>> cells = new Dictionary<long, List<Round>>();
    static readonly Dictionary<(object, int), List<(long cell, Round round)>> laid = new Dictionary<(object, int), List<(long, Round)>>();

    public static int Count { get; private set; }

    static long Key(int x, int z) => ((long)x << 32) ^ (uint)z;

    static long KeyOf(Vector2 at) => Key(Mathf.FloorToInt(at.x / Cell), Mathf.FloorToInt(at.y / Cell));

    public static void Add(object owner, int part, Vector3 from, Vector3 to, float radius, string kind, bool rooted = true)
    {
        var way = to - from;
        int pieces = Mathf.Max(1, Mathf.CeilToInt(Mathf.Abs(way.y) / Span));
        for (int i = 0; i < pieces; i++)
        {
            var a = from + way * (i / (float)pieces);
            var b = from + way * ((i + 1) / (float)pieces);
            var mid = (a + b) * 0.5f;
            var flat = new Vector2(b.x - a.x, b.z - a.z).magnitude * 0.5f;
            AddRound(owner, part, new Round { at = new Vector2(mid.x, mid.z), radius = radius + flat, bottom = Mathf.Min(a.y, b.y), top = Mathf.Max(a.y, b.y), kind = kind, foot = rooted && i == 0 });
        }
    }

    public static void AddRound(object owner, int part, Round r)
    {
        long key = KeyOf(r.at);
        if (!cells.TryGetValue(key, out var list)) cells[key] = list = new List<Round>();
        list.Add(r);
        if (!laid.TryGetValue((owner, part), out var mine)) laid[(owner, part)] = mine = new List<(long, Round)>();
        mine.Add((key, r));
        Count++;
    }

    public static void Drop(object owner, int part)
    {
        if (!laid.TryGetValue((owner, part), out var mine)) return;
        foreach (var (key, r) in mine)
            if (cells.TryGetValue(key, out var list))
            {
                int i = list.FindIndex(x => x.at == r.at && x.radius == r.radius && x.bottom == r.bottom && x.top == r.top);
                if (i >= 0)
                {
                    list.RemoveAt(i);
                    Count--;
                }
                if (list.Count == 0) cells.Remove(key);
            }
        laid.Remove((owner, part));
    }

    public static int Fell(string kind, System.Predicate<Vector2> falls)
    {
        int down = 0;
        foreach (var list in cells.Values) down += list.RemoveAll(r => r.kind == kind && falls(World.Of(r.at)));
        Count -= down;
        return down;
    }

    public static int StandAgain(string kind)
    {
        int up = 0;
        foreach (var mine in laid.Values)
            foreach (var (key, r) in mine)
            {
                if (r.kind != kind) continue;
                if (!cells.TryGetValue(key, out var list)) cells[key] = list = new List<Round>();
                if (list.Exists(x => x.at == r.at && x.radius == r.radius && x.bottom == r.bottom && x.top == r.top)) continue;
                list.Add(r);
                up++;
            }
        Count += up;
        return up;
    }

    public static void Clear()
    {
        cells.Clear();
        laid.Clear();
        Count = 0;
    }

    public static Vector3 Out(Vector3 feet, float room = Room, float low = Low, float high = High)
    {
        if (!On || cells.Count == 0) return feet;
        int cx = Mathf.FloorToInt(feet.x / Cell), cz = Mathf.FloorToInt(feet.z / Cell);
        float bottom = feet.y + low, top = feet.y + high;
        for (int round = 0; round < 3; round++)
        {
            bool moved = false;
            for (int dx = -1; dx <= 1; dx++)
                for (int dz = -1; dz <= 1; dz++)
                {
                    if (!cells.TryGetValue(Key(cx + dx, cz + dz), out var list)) continue;
                    foreach (var r in list)
                    {
                        if (r.top < bottom || r.bottom > top) continue;
                        var d = new Vector2(feet.x - r.at.x, feet.z - r.at.y);
                        float clear = r.radius + room, far = d.magnitude;
                        if (far >= clear) continue;
                        var way = far > 1e-4f ? d / far : new Vector2(1f, 0f);
                        feet.x = r.at.x + way.x * clear;
                        feet.z = r.at.y + way.y * clear;
                        moved = true;
                    }
                }
            if (!moved) break;
        }
        return feet;
    }

    public static List<Round> Feet(string kind, int most)
    {
        var found = new List<Round>();
        foreach (var list in cells.Values)
            foreach (var r in list)
                if (r.foot && r.kind == kind && found.Count < most) found.Add(r);
        return found;
    }

    public static int Near(Vector3 at, float within)
    {
        int n = 0, reach = Mathf.CeilToInt(within / Cell);
        int cx = Mathf.FloorToInt(at.x / Cell), cz = Mathf.FloorToInt(at.z / Cell);
        for (int dx = -reach; dx <= reach; dx++)
            for (int dz = -reach; dz <= reach; dz++)
                if (cells.TryGetValue(Key(cx + dx, cz + dz), out var list))
                    foreach (var r in list)
                        if (new Vector2(at.x - r.at.x, at.z - r.at.y).magnitude <= within) n++;
        return n;
    }

    public static List<Round> Within(Vector3 at, float within)
    {
        var found = new List<Round>();
        int reach = Mathf.CeilToInt(within / Cell);
        int cx = Mathf.FloorToInt(at.x / Cell), cz = Mathf.FloorToInt(at.z / Cell);
        for (int dx = -reach; dx <= reach; dx++)
            for (int dz = -reach; dz <= reach; dz++)
                if (cells.TryGetValue(Key(cx + dx, cz + dz), out var list))
                    foreach (var r in list)
                        if (new Vector2(at.x - r.at.x, at.z - r.at.y).magnitude <= within) found.Add(r);
        return found;
    }
}
