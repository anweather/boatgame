using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The city in the hollow made whole as plain shapes, ready to be kept in a file (HollowKept): its town (HollowTown, the web page's own maker) gathered into the kept towns' cells (TownCell) by look, its small things apart (TownPart.Rooms) for they are drawn close by only, what glows apart, its far shapes plain with a small bright stone for every lamp; cloth given its other side, every face turned out; what a body meets, cloth, leaves, ropes, small things, water and what glows left out, and unseen guards in along bridges and rails of rope; its rock (HollowRockMade); its lamps in their groups, its ladders, its people (HollowFolk).
public sealed class HollowMade
{
    public const float Cell = 32f, Floors = 24f, SparkLeast = 0.2f;

    public readonly List<TownCell> cells = new();
    public readonly List<HollowRockPiece> rock;
    public readonly List<HollowLamp> lamps;
    public readonly List<ClimbLine> ladders = new();
    public readonly IReadOnlyList<TownPerson>[] folk;
    public readonly string took;

    readonly Dictionary<(int x, int y, int z), TownCell> byCell = new();

    public HollowMade(Func<double> clock, float fine = HollowRockMade.Fine)
    {
        double began = clock();
        var said = new List<string>();
        void Took(string what) => said.Add(FormattableString.Invariant($"{what} {clock() - began:0.0}"));
        var solid = new HollowSolid();
        HollowTown.solid = solid;
        HollowShapes near = new(), far = new() { far = true };
        HollowTown.Lay(near);
        HollowTown.Lay(far);
        foreach (var to in new[] { near, far }) Sledges(to);
        Took("town");
        rock = HollowRockMade.Of(solid, fine);
        Took("rock");
        Gather(near.to, near.guards);
        Gather(far.to, null);
        lamps = near.lamps;
        Sparks();
        foreach (var c in cells) TownMade.Grained(c.Of(TownPart.Near));
        foreach (var l in near.ladders) ladders.Add(new ClimbLine(l.foot, l.head, l.head - l.foot is var d && new Vector2(d.x, d.z).magnitude > 0.05f ? d : l.top - l.head, 0.5f, l.stand, l.top));
        folk = HollowFolk.Of(near.stands);
        cells.Sort((a, b) => a.foot.y != b.foot.y ? a.foot.y.CompareTo(b.foot.y) : a.foot.z != b.foot.z ? a.foot.z.CompareTo(b.foot.z) : a.foot.x.CompareTo(b.foot.x));
        Took("cells");
        took = string.Join(", ", said);
    }

    public HollowMade(HollowShapes things)
    {
        rock = new List<HollowRockPiece>();
        folk = Array.Empty<IReadOnlyList<TownPerson>>();
        lamps = things.lamps;
        took = "";
        Gather(things.to, things.guards);
        foreach (var c in cells) TownMade.Grained(c.Of(TownPart.Near));
        cells.Sort((a, b) => a.foot.y != b.foot.y ? a.foot.y.CompareTo(b.foot.y) : a.foot.z != b.foot.z ? a.foot.z.CompareTo(b.foot.z) : a.foot.x.CompareTo(b.foot.x));
    }

    static readonly (string sells, float x, float z, float turn)[] Market = { ("bread", 12.6f, 31.6f, 195f), ("fish", -3.4f, 30.2f, 165f), ("mushroom", 24f, 29.4f, 215f), ("cloth", 17.8f, 29.8f, 230f), ("cress", 10.4f, 14.6f, 350f), ("clay", 2.6f, 31.2f, 160f), ("crystal", 19.4f, 14.8f, 320f) };

    static void Sledges(HollowShapes s)
    {
        for (int i = 0; i < Market.Length; i++)
        {
            var (sells, x, z, turn) = Market[i];
            s.salt = 9100 + i;
            s.In(HollowFrame.Turned(new Vector3(x, HollowPlan.MarketHigh, z), turn), () =>
            {
                HollowThings.Sledge(s, sells);
                s.Stand("sells", 0f, 0f, -0.9f, 0f);
            });
        }
    }

    static string People()
    {
        for (var d = new System.IO.DirectoryInfo(AppContext.BaseDirectory); d != null; d = d.Parent)
            if (System.IO.Path.Combine(d.FullName, "unity", "Assets", "Boat", "People") is var at && System.IO.Directory.Exists(at)) return at;
        return System.IO.Path.Combine("unity", "Assets", "Boat", "People");
    }

    public HollowKept Kept() => new() { rock = rock, ladders = ladders, folk = folk, wardrobe = HollowWardrobe.From(People()), cells = cells.ConvertAll(c => new HollowCell { town = c }) };

    public static int Group(HollowLamp l) => l.inside ? 1 : 2 + Mathf.Clamp(Mathf.FloorToInt((l.at.x + 130f) / 40f), 0, 6) + 7 * Mathf.Clamp(Mathf.FloorToInt((l.at.z + 110f) / 40f), 0, 6);

    TownCell Of(Vector3 p)
    {
        var at = (x: Mathf.FloorToInt(p.x / Cell), y: Mathf.FloorToInt(p.y / Floors), z: Mathf.FloorToInt(p.z / Cell));
        if (byCell.TryGetValue(at, out var c)) return c;
        byCell[at] = c = new TownCell { at = new Vector2Int(at.x + 100 * at.y, at.z), foot = new Vector3((at.x + 0.5f) * Cell, (at.y + 0.5f) * Floors, (at.z + 0.5f) * Cell) };
        cells.Add(c);
        return c;
    }

    static bool Thin(HollowKind k) => k is HollowKind.Cloth or HollowKind.Leaf;

    static bool Met(HollowKind k) => !Thin(k) && k is not (HollowKind.Glow or HollowKind.Rope or HollowKind.Water or HollowKind.Flesh);

    void Gather(HollowMesh m, List<Vector3> guards)
    {
        bool far = guards == null;
        for (int i = 0; i < m.way.Count; i++)
            if (float.IsNaN(m.way[i].x) || m.way[i].sqrMagnitude < 0.01f) m.way[i] = Vector3.up;
        var skins = new Dictionary<(TownCell, TownPart, byte), (KitMesh.Skin skin, Dictionary<int, int> own, Dictionary<int, int> back)>();
        var stood = new Dictionary<TownCell, Stood>();
        for (int t = 0; t < m.tris.Count; t += 3)
        {
            int a = m.tris[t], b = m.tris[t + 1], c = m.tris[t + 2];
            Vector3 p = m.at[a], q = m.at[b], r = m.at[c];
            var cell = Of((p + q + r) / 3f);
            byte look = m.look[a];
            var kind = HollowLook.All[look].kind;
            bool small = m.fine.Contains(t);
            if (!far && Met(kind) && !small)
            {
                if (!stood.TryGetValue(cell, out var s)) stood[cell] = s = new Stood(cell);
                s.Add(p, q, r);
            }
            if (far && kind == HollowKind.Glow) continue;
            var part = far ? TownPart.Plain : kind == HollowKind.Glow ? TownPart.Glows : small ? TownPart.Rooms : TownPart.Near;
            if (!skins.TryGetValue((cell, part, look), out var into))
            {
                skins[(cell, part, look)] = into = (new KitMesh.Skin(HollowLookPaint.Id(HollowLook.All[look]), null, cell.at), new Dictionary<int, int>(), new Dictionary<int, int>());
                cell.Of(part).Add(into.skin);
            }
            bool turned = Vector3.Dot(Vector3.Cross(q - p, r - p), m.way[a] + m.way[b] + m.way[c]) < 0f;
            Lay(into.skin, into.own, m, cell.foot, 1f, a, turned ? c : b, turned ? b : c);
            if (Thin(kind)) Lay(into.skin, into.back, m, cell.foot, -1f, a, turned ? b : c, turned ? c : b);
        }
        for (int t = 0; !far && t < guards.Count; t += 3)
        {
            var cell = Of((guards[t] + guards[t + 1] + guards[t + 2]) / 3f);
            if (!stood.TryGetValue(cell, out var s)) stood[cell] = s = new Stood(cell);
            s.Add(guards[t], guards[t + 1], guards[t + 2]);
        }
        foreach (var s in stood.Values) s.Done();
    }

    static void Lay(KitMesh.Skin into, Dictionary<int, int> own, HollowMesh m, Vector3 foot, float side, int a, int b, int c)
    {
        foreach (int v in new[] { a, b, c })
        {
            if (!own.TryGetValue(v, out int k))
            {
                own[v] = k = into.vertices.Count;
                into.vertices.Add(m.at[v] - foot);
                into.normals.Add(m.way[v] * side);
            }
            into.triangles.Add(k);
        }
    }

    sealed class Stood
    {
        readonly TownCell cell;
        readonly Dictionary<(int x, int y, int z), int> by = new();
        readonly List<Vector3> corners = new();
        readonly List<int> tris = new();

        public Stood(TownCell cell) => this.cell = cell;

        int Corner(Vector3 p)
        {
            p -= cell.foot;
            var key = (x: TownPacked.Lattice(p.x, TownMade.Foothold), y: TownPacked.Lattice(p.y, TownMade.Foothold), z: TownPacked.Lattice(p.z, TownMade.Foothold));
            if (by.TryGetValue(key, out int k)) return k;
            by[key] = k = corners.Count;
            corners.Add(new Vector3(key.x, key.y, key.z) * TownMade.Foothold);
            return k;
        }

        public void Add(Vector3 p, Vector3 q, Vector3 r)
        {
            int a = Corner(p), b = Corner(q), c = Corner(r);
            if (a == b || b == c || c == a) return;
            tris.Add(a);
            tris.Add(b);
            tris.Add(c);
        }

        public void Done()
        {
            cell.solid = corners.ToArray();
            cell.solidTriangles = tris.ToArray();
        }
    }

    static readonly Vector3[] Stone = { Vector3.up, Vector3.right, Vector3.forward, Vector3.left, Vector3.back, Vector3.down };
    static readonly int[] StoneFaces = { 0, 2, 1, 0, 3, 2, 0, 4, 3, 0, 1, 4, 5, 1, 2, 5, 2, 3, 5, 3, 4, 5, 4, 1 };

    void Sparks()
    {
        var by = new Dictionary<(TownCell, string), KitMesh.Skin>();
        foreach (var l in lamps)
        {
            var cell = Of(l.at);
            string look = HollowLookPaint.Id(HollowLook.All[HollowLook.Of(l.g > l.r ? "green lamp" : "flame")]);
            if (!by.TryGetValue((cell, look), out var s)) cell.Of(TownPart.FarGlows).Add(by[(cell, look)] = s = new KitMesh.Skin(look, null, cell.at));
            int first = s.vertices.Count;
            foreach (var p in Stone)
            {
                s.vertices.Add(l.at + p * Mathf.Max(SparkLeast, l.size) - cell.foot);
                s.normals.Add(p);
            }
            foreach (int f in StoneFaces) s.triangles.Add(first + f);
        }
    }
}
