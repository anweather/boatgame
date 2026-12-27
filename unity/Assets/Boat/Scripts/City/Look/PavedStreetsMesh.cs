using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The meshes of a great city's paved streets: a ribbon laid over the ground or at its street's own level, close-set by whatever it meets and round a bend and every two metres elsewhere, its verge sunk into the ground; a square in rings; a kerb a finger's breadth over both. What lies under another piece sinks under it, and is left out where nothing of it could be seen. The plain streets it takes the place of are taken away, and the walls of its raised sides laid again along its own rounded line, and the worn earth and the walls under it brought down so that nothing shows through (Replaces).
public sealed partial class PavedStreets
{
    float Height(Piece p, Vector2 at, float along)
    {
        if (p.level == null) return Mathf.Max(ground(at), p.top);
        int k = Array.BinarySearch(p.along, along);
        if (k < 0) k = ~k;
        k = Mathf.Clamp(k, 1, p.along.Length - 1);
        return Mathf.Lerp(p.level[k - 1], p.level[k], Mathf.Clamp01((along - p.along[k - 1]) / Mathf.Max(1e-6f, p.along[k] - p.along[k - 1])));
    }

    struct Set
    {
        public Vector3 at;
        public Vector4 lies, way;
        public bool hidden;
    }

    void Mesh(Block b)
    {
        if (b.kerb != null) KerbMesh(b);
        else if (b.piece.square) SquareMesh(b);
        else RibbonMesh(b);
    }

    Set Put(Piece piece, Vector2 p, float along, float y, Vector2 local, Vector2 row, bool sinks = true)
    {
        var found = About(p);
        float under = Under(piece, p, along, found), walls = FromWalls(p);
        var here = At(p);
        var mean = PavingLaid.Mean(here);
        if (sinks && under > 0.1f) y -= Hidden;
        return new Set { at = new Vector3(p.x, y, p.y), lies = new Vector4(here.edge, mean.earth, mean.green, mean.age), way = new Vector4(local.x, local.y, row.x, row.y), hidden = under > 0.3f || walls < -0.4f };
    }

    static int Spokes(float half) => Mathf.Max(24, Mathf.CeilToInt(2f * Mathf.PI * half / 1.2f));

    void Rows(Piece p)
    {
        if (p.square) return;
        int count = p.line.Length;
        var fine = new bool[count];
        for (int k = 0; k < count; k++)
            foreach (float t in new[] { -p.half, 0f, p.half })
                foreach (var h in About(p.line[k] + p.Side(k) * t)) fine[k] |= h.piece != p && h.edge > -FineWithin && h.edge < FineWithin;
        p.rows = new List<int> { 0 };
        for (int k = 1; k < count; k++)
        {
            int last = p.rows[p.rows.Count - 1];
            if (k == count - 1 || fine[k] || k + 1 < count && fine[k + 1] || p.along[k] - p.along[last] >= Coarse - 0.01f || Vector2.Dot(p.way[k], p.way[last]) < 0.99f) p.rows.Add(k);
        }
    }

    static readonly Vector2[] Ways = { new(1f, 0f), new(0.7f, 0.7f), new(0f, 1f), new(-0.7f, 0.7f), new(-1f, 0f), new(-0.7f, -0.7f), new(0f, -1f), new(0.7f, -0.7f) };

    float Clear(Vector2 p)
    {
        float own = ground(p), most = 0f;
        foreach (var w in Ways) most = Mathf.Max(most, ground(p + w * (0.5f * CityPaving.AcrossEvery)) - 0.5f * (own + ground(p + w * CityPaving.AcrossEvery)));
        return own + Mathf.Min(most, 0.4f);
    }

    public void Replaces(CityPaving paving)
    {
        foreach (var s in Paves) paving.skins.Remove(s);
        if (paving.skins.Remove(CityPaving.Surface.Wall)) Walls(paving);
        foreach (var skin in paving.skins.Values) LieUnder(skin);
    }

    void Walls(CityPaving paving)
    {
        paving.walled = 0f;
        foreach (var p in all.Where(p => p.level != null))
        {
            var line = p.rows.ConvertAll(k => p.line[k]);
            var level = p.rows.ConvertAll(k => p.level[k]);
            paving.Side(line, level, ground, -p.half, CityPaving.Surface.Wall, 0f);
            paving.Side(line, level, ground, p.half, CityPaving.Surface.Wall, 0f);
        }
    }

    void LieUnder(CityPaving.Skin skin)
    {
        for (int k = 0; k < skin.Count; k++)
        {
            var v = skin.vertices[k];
            float edge = At(new Vector2(v.x, v.z)).edge;
            if (skin.surface == CityPaving.Surface.Wall) skin.vertices[k] = v + Vector3.down * (edge > 0.15f ? WallUnder : 0.03f);
            else if (edge > 0f) skin.vertices[k] = v + Vector3.down * (edge > EarthUnderFrom ? CityPaving.SoftSink : Over);
        }
    }

    static List<float> Across(float half)
    {
        var a = new List<float> { -half - Skirt, -half - Ledge };
        int n = Mathf.Max(1, Mathf.CeilToInt(half * 2f / CityPaving.AcrossEvery));
        for (int k = 0; k <= n; k++) a.Add(-half + 2f * half * k / n);
        a.Add(half + Ledge);
        a.Add(half + Skirt);
        return a;
    }

    void RibbonMesh(Block b)
    {
        var p = b.piece;
        var across = Across(p.half);
        int wide = across.Count;
        var rows = p.rows;
        var sets = new Set[rows.Count, wide];
        for (int r = 0; r < rows.Count; r++)
        {
            int k = rows[r];
            var side = p.Side(k);
            for (int c = 0; c < wide; c++) sets[r, c] = Laid(b, k, side, across[c]);
        }
        Grid(sets, false);
    }

    Set Laid(Block b, int k, Vector2 side, float t)
    {
        var p = b.piece;
        float out_ = Mathf.Abs(t) - p.half;
        bool foot = out_ > Ledge + 0.01f;
        var q = p.line[k] + side * t;
        float own = ground(q), y;
        if (p.level == null) y = foot ? own + Sunk : Clear(q) + Over;
        else if (out_ <= 0.01f) y = p.level[k] + Over;
        else if (own < p.level[k] - 0.2f)
        {
            q = p.line[k] + side * (Mathf.Sign(t) * (p.half + 0.02f));
            y = p.level[k] + Over - (foot ? 0.1f : 0.002f);
        }
        else y = foot ? own + Sunk : Mathf.Max(p.level[k] + Over, own + Over * 0.5f);
        return Put(p, q, p.along[k], y, b.from + new Vector2(t, p.along[k]), side);
    }

    void SquareMesh(Block b)
    {
        var p = b.piece;
        int rings = Mathf.Max(1, Mathf.CeilToInt(p.half / CityPaving.JointRing)), spokes = Spokes(p.half);
        var sets = new Set[rings + 3, spokes + 1];
        var row = new Vector2(p.way[0].y, -p.way[0].x);
        for (int r = 0; r < rings + 3; r++)
            for (int j = 0; j <= spokes; j++)
            {
                float away = r <= rings ? p.half * r / rings : p.half + (r == rings + 1 ? Ledge : Skirt), a = 2f * Mathf.PI * (j % spokes) / spokes;
                var off = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * away;
                var q = p.line[0] + off;
                float own = ground(q), y = r > rings + 1 ? own + Sunk : Mathf.Max(Clear(q) + SquareOver, p.top) + Over;
                sets[r, j] = Put(p, q, 0f, y, b.from + new Vector2(Vector2.Dot(off, row), Vector2.Dot(off, p.way[0])), row);
            }
        Grid(sets, true);
    }

    void KerbMesh(Block b)
    {
        var p = b.piece;
        var row = PavingPattern.Bounds(how, new Vector2Int(b.x + 1, b.y + 1));
        float half = KerbWide * 0.5f, deep = row.max.y - row.min.y;
        int count = b.rows.Count;
        var sets = new Set[count, 4];
        for (int n = 0; n < count; n++)
        {
            int k = b.rows[n];
            var side = new Vector2(b.kerbWay[k].y, -b.kerbWay[k].x);
            var hit = About(b.kerb[k]).Find(h => h.piece == p);
            for (int c = 0; c < 4; c++)
            {
                float t = c == 0 ? -half - 0.02f : c == 1 ? -half : c == 2 ? half : half + 0.02f;
                var q = b.kerb[k] + side * t;
                float y = (p.level == null ? Mathf.Max(Clear(q) + (p.square ? SquareOver : 0f), p.top) : Height(p, q, hit.piece == null ? 0f : hit.along)) + Over + (c is 0 or 3 ? -0.05f : KerbOver);
                var local = b.from + new Vector2(b.kerbAlong[k] * b.scale, (half - Mathf.Clamp(t, -half, half)) / KerbWide * deep);
                var set = Put(p, q, hit.along, y, local, b.kerbWay[k], false);
                set.hidden = false;
                set.lies.x = Mathf.Max(set.lies.x, 0.3f);
                sets[n, c] = set;
            }
        }
        Grid(sets, false);
    }

    void Grid(Set[,] sets, bool turned)
    {
        int rows = sets.GetLength(0), wide = sets.GetLength(1);
        var normals = new Vector3[rows, wide];
        Vector3 At(int r, int c) => sets[r, c].at;
        void Face(int r0, int c0, int r1, int c1, int r2, int c2)
        {
            var n = Vector3.Cross(At(r1, c1) - At(r0, c0), At(r2, c2) - At(r0, c0));
            if (n.y < 0f) n = -n;
            normals[r0, c0] += n;
            normals[r1, c1] += n;
            normals[r2, c2] += n;
        }
        for (int r = 0; r + 1 < rows; r++)
            for (int c = 0; c + 1 < wide; c++)
            {
                Face(r, c, r + 1, c, r, c + 1);
                Face(r, c + 1, r + 1, c, r + 1, c + 1);
            }
        var kept = new Dictionary<(Cut, int, int), int>();
        void Tri(int r0, int c0, int r1, int c1, int r2, int c2)
        {
            var m = (At(r0, c0) + At(r1, c1) + At(r2, c2)) / 3f;
            var n = Vector3.Cross(At(r1, c1) - At(r0, c0), At(r2, c2) - At(r0, c0));
            if (n.sqrMagnitude < 1e-10f) return;
            var key = (Mathf.FloorToInt(m.x / Tile), Mathf.FloorToInt(m.z / Tile));
            if (!tiles.TryGetValue(key, out var cut)) tiles[key] = cut = new Cut();
            int One(int r, int c)
            {
                if (kept.TryGetValue((cut, r, c), out int at)) return at;
                kept[(cut, r, c)] = at = cut.corners.Count;
                var s = sets[r, c];
                cut.corners.Add(new Corner { at = s.at, normal = normals[r, c].sqrMagnitude > 1e-12f ? normals[r, c].normalized : Vector3.up, lies = s.lies, way = s.way });
                return at;
            }
            int a = One(r0, c0), b = One(r1, c1), d = One(r2, c2);
            if (n.y < 0f) (b, d) = (d, b);
            cut.triangles.Add(a);
            cut.triangles.Add(b);
            cut.triangles.Add(d);
        }
        for (int r = 0; r + 1 < rows; r++)
            for (int c = 0; c + 1 < wide; c++)
            {
                if (sets[r, c].hidden && sets[r + 1, c].hidden && sets[r, c + 1].hidden && sets[r + 1, c + 1].hidden) continue;
                Tri(r, c, r + 1, c, r, c + 1);
                Tri(r, c + 1, r + 1, c, r + 1, c + 1);
            }
    }
}
