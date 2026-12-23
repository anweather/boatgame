using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// A kept town's door leaves and small goods lifted out of its drawn cells, so a hand can move them (-town-hands): every triangle that lies whole within a leaf as it stands open, or within a good, is taken out of the cell's near shapes, its rooms and its solids, and kept as that thing's own shape: a leaf's in its hinge's frame, shut along z, a good's about its middle, a loaf in a basket the loaf's own. Without the hands nothing is lifted and the town is drawn as it was.
public sealed class TownLeaf
{
    public readonly List<KitMesh.Skin> skins = new();

    public int Triangles => skins.Sum(s => s.Triangles);
}

public sealed class TownLeaves
{
    public const float Slack = 0.025f, Snug = 0.008f, Square = 1f;

    readonly struct Box
    {
        public readonly TownLeaf into;
        public readonly Vector3 at, lo, hi;
        public readonly Quaternion turn;

        public Box(TownLeaf into, Vector3 at, float yaw, Vector3 lo, Vector3 hi, float slack)
        {
            this.into = into;
            this.at = at;
            turn = Quaternion.Euler(0f, -yaw, 0f);
            this.lo = lo - Vector3.one * slack;
            this.hi = hi + Vector3.one * slack;
        }

        public float Holding => (hi.x - lo.x) * (hi.y - lo.y) * (hi.z - lo.z);

        public Vector3 Local(Vector3 p) => turn * (p - at);

        public bool Holds(Vector3 p)
        {
            var q = Local(p);
            return q.x >= lo.x && q.x <= hi.x && q.y >= lo.y && q.y <= hi.y && q.z >= lo.z && q.z <= hi.z;
        }
    }

    public readonly TownLeaf[] doors, goods;
    readonly Dictionary<Vector2Int, List<Box>> near = new();

    public TownLeaves(TownHands hands, List<TownCell> cells)
    {
        doors = hands.doors.Select(_ => new TownLeaf()).ToArray();
        goods = hands.goods.Select(_ => new TownLeaf()).ToArray();
        for (int i = 0; i < doors.Length; i++)
        {
            var d = hands.doors[i];
            if (d.Opens) Add(new Box(doors[i], d.hinge, d.Yaw(1f), new Vector3(d.near, 0f, 0f), new Vector3(d.far, d.high, d.wide), Slack), d.Middle(1f), d.wide * 0.5f);
        }
        for (int i = 0; i < goods.Length; i++)
        {
            var g = hands.goods[i];
            if (g.Taken) Add(new Box(goods[i], g.at, g.turn, g.size * -0.5f, g.size * 0.5f, Snug), g.at, new Vector2(g.size.x, g.size.z).magnitude * 0.5f);
        }
        foreach (var c in cells)
        {
            foreach (var part in new[] { TownPart.Near, TownPart.Rooms, TownPart.Glows })
                foreach (var s in c.Of(part)) Lift(s, c.foot);
            Lift(c);
        }
    }

    static Vector2Int Of(Vector3 p) => new(Mathf.FloorToInt(p.x / Square), Mathf.FloorToInt(p.z / Square));

    void Add(Box b, Vector3 middle, float round)
    {
        Vector2Int lo = Of(middle - Vector3.one * (round + Slack)), hi = Of(middle + Vector3.one * (round + Slack));
        for (int x = lo.x; x <= hi.x; x++)
            for (int z = lo.y; z <= hi.y; z++)
            {
                if (!near.TryGetValue(new(x, z), out var list)) near[new(x, z)] = list = new List<Box>();
                int at = list.FindIndex(q => q.Holding > b.Holding);
                list.Insert(at < 0 ? list.Count : at, b);
            }
    }

    bool Within(Vector3 a, Vector3 b, Vector3 c, out Box box)
    {
        box = default;
        if (!near.TryGetValue(Of(a), out var list)) return false;
        foreach (var q in list)
            if (q.Holds(a) && q.Holds(b) && q.Holds(c))
            {
                box = q;
                return true;
            }
        return false;
    }

    void Lift(KitMesh.Skin s, Vector3 foot)
    {
        var left = new List<int>(s.triangles.Count);
        int soft = s.soft.Count > 0 ? s.soft[0].from : int.MaxValue, before = 0;
        var put = new Dictionary<(TownLeaf, int), int>();
        for (int t = 0; t + 2 < s.triangles.Count; t += 3)
        {
            int a = s.triangles[t], b = s.triangles[t + 1], c = s.triangles[t + 2];
            if (!Within(s.vertices[a] + foot, s.vertices[b] + foot, s.vertices[c] + foot, out var box))
            {
                left.Add(a);
                left.Add(b);
                left.Add(c);
                continue;
            }
            if (t < soft) before += 3;
            var skin = box.into.skins.Find(k => k.look == s.look);
            if (skin == null) box.into.skins.Add(skin = new KitMesh.Skin(s.look));
            foreach (int v in new[] { a, b, c })
            {
                if (!put.TryGetValue((box.into, v), out int at))
                {
                    put[(box.into, v)] = at = skin.vertices.Count;
                    skin.vertices.Add(box.Local(s.vertices[v] + foot));
                    skin.normals.Add(box.turn * s.normals[v]);
                    if (s.Painted) GrownSkin.Lay(skin.uvs, at, s.UvOf(v));
                }
                skin.triangles.Add(at);
            }
        }
        if (left.Count == s.triangles.Count) return;
        s.triangles.Clear();
        s.triangles.AddRange(left);
        if (soft == int.MaxValue) return;
        s.soft.Clear();
        if (soft - before < left.Count) s.soft.Add((soft - before, left.Count));
    }

    void Lift(TownCell c)
    {
        var left = new List<int>(c.solidTriangles.Length);
        for (int t = 0; t + 2 < c.solidTriangles.Length; t += 3)
        {
            Vector3 p = c.solid[c.solidTriangles[t]] + c.foot, q = c.solid[c.solidTriangles[t + 1]] + c.foot, r = c.solid[c.solidTriangles[t + 2]] + c.foot;
            if (Within(p, q, r, out _)) continue;
            for (int k = 0; k < 3; k++) left.Add(c.solidTriangles[t + k]);
        }
        if (left.Count < c.solidTriangles.Length) c.solidTriangles = left.ToArray();
    }
}
