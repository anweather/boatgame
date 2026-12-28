using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The meshes of a great city's paved streets: a ribbon laid over the ground or at its street's own level, close-set by whatever it meets and round a bend and every two metres elsewhere, its verge sunk into the ground; a square in rings; a kerb a finger's breadth over both. What lies under another piece sinks under it, and is left out where nothing of it could be seen. The plain streets it takes the place of are taken away, and the walls of its raised sides laid again along its own rounded line, and the worn earth and the walls under it brought down so that nothing shows through (Replaces).
public sealed partial class PavedStreets
{
    float Height(Piece p, Vector2 at, float along)
    {
        if (p.level == null) return Mathf.Max(ground(at), p.Top(at));
        int k = Array.BinarySearch(p.along, along);
        if (k < 0) k = ~k;
        k = Mathf.Clamp(k, 1, p.along.Length - 1);
        return Mathf.Lerp(p.level[k - 1], p.level[k], Mathf.Clamp01((along - p.along[k - 1]) / Mathf.Max(1e-6f, p.along[k] - p.along[k - 1])));
    }

    float Topped(in Hit h, Vector2 p) => Height(h.piece, p, h.along) + (h.piece.square ? SquareOver : 0f);

    void Meets(Piece p)
    {
        int count = p.line.Length;
        var apart = new float[count];
        var met = new bool[count];
        for (int k = 0; k < count; k++)
        {
            var over = Above(p, p.line[k], p.along[k]);
            if (over.piece == null || over.edge < -0.1f) continue;
            apart[k] = Topped(over, p.line[k]) - p.level[k];
            met[k] = Mathf.Abs(apart[k]) < Passes;
        }
        var eased = new float[count];
        for (int k = 0; k < count; k++)
        {
            if (met[k])
            {
                eased[k] = apart[k];
                continue;
            }
            foreach (int way in new[] { -1, 1 })
                for (int j = k + way; j >= 0 && j < count && Mathf.Abs(p.along[j] - p.along[k]) < Eases * Passes; j += way)
                {
                    if (!met[j]) continue;
                    float t = 1f - Mathf.Clamp01(Mathf.Abs(p.along[j] - p.along[k]) / Mathf.Max(EasesLeast, Eases * Mathf.Abs(apart[j])));
                    eased[k] += apart[j] * t * t * (3f - 2f * t);
                    break;
                }
        }
        for (int k = 0; k < count; k++) p.level[k] += eased[k];
    }

    struct Set
    {
        public Vector3 at;
        public Vector4 lies, way;
        public bool hidden;
    }

    Set[,] Sets(Block b) => b.kerb != null ? KerbSets(b) : b.piece.square ? SquareSets(b) : RibbonSets(b);

    Set Put(Piece piece, Vector2 p, float along, float y, Vector2 local, Vector2 row, bool sinks = true)
    {
        var found = About(p);
        float under = Under(piece, p, along, found), walls = FromWalls(p);
        var here = At(p, found, walls);
        var mean = PavingLaid.Mean(here);
        var owner = Owner(found);
        bool anothers = owner.piece != null && owner.piece != piece;
        if (sinks && under > 0.1f)
        {
            float over = anothers ? y - Topped(owner, p) - Over : 0f;
            y -= Hidden + (over > Hidden * 0.5f ? over : 0f);
        }
        return new Set { at = new Vector3(p.x, y, p.y), lies = new Vector4(here.edge, mean.earth, mean.green, mean.age), way = new Vector4(local.x, local.y, row.x, row.y), hidden = under > 0.3f && anothers && owner.edge > 0.3f || walls < -0.4f };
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
        if (partly) return;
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

    Set[,] RibbonSets(Block b)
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
        return sets;
    }

    public const float RunsOut = 1.3f, RunsOutMost = 1.1f;

    IEnumerable<Set[,]> RunOut(Block b)
    {
        var p = b.piece;
        if (p.square || b.kerb != null || p.level == null) yield break;
        for (int end = 0; end < 2; end++)
        {
            int k = end == 0 ? 0 : p.line.Length - 1, from = end == 0 ? 0 : b.sets.GetLength(0) - 1, wide = b.sets.GetLength(1);
            var ahead = p.way[k] * (end == 0 ? -1f : 1f);
            var foot = p.line[k] + ahead * (Ledge + Skirt);
            float drop = p.level[k] - ground(foot);
            if (drop > RunsOutMost || Owner(About(p.line[k] + ahead * Ledge)).piece != null) continue;
            var sets = new Set[3, wide];
            for (int c = 0; c < wide; c++)
            {
                sets[0, c] = b.sets[from, c];
                var at = new Vector2(sets[0, c].at.x, sets[0, c].at.z);
                for (int r = 1; r < 3; r++)
                {
                    float out_ = r == 1 ? Ledge : Skirt + RunsOut * Mathf.Max(0f, drop);
                    var q = at + ahead * out_;
                    float own = ground(q), y = r == 1 ? Mathf.Max(own + Over * 0.5f, sets[0, c].at.y - Mathf.Max(0f, drop) * 0.12f) : own + Sunk;
                    sets[r, c] = Put(p, q, p.along[k], y, new Vector2(sets[0, c].way.x, sets[0, c].way.y + (end == 0 ? -0.05f : 0.05f) * r), new Vector2(sets[0, c].way.z, sets[0, c].way.w), false);
                    sets[r, c].lies.x = -0.2f - 0.4f * r;
                    sets[r, c].hidden = false;
                }
            }
            yield return sets;
        }
    }

    const float TuckedFrom = 0.06f, TuckedBy = 0.3f;
    const int TuckedOver = 2;

    float Beside(Piece p, int k, Vector2 side, float hand)
    {
        float sum = 0f;
        int n = 0;
        for (int j = Mathf.Max(0, k - TuckedOver); j <= Mathf.Min(p.line.Length - 1, k + TuckedOver); j++, n++) sum += ground(p.line[j] + side * (hand * (p.half + Ledge))) - p.level[j];
        return p.level[k] + sum / n;
    }

    Set Laid(Block b, int k, Vector2 side, float t)
    {
        var p = b.piece;
        float out_ = Mathf.Abs(t) - p.half;
        bool foot = out_ > Ledge + 0.01f;
        var q = p.line[k] + side * t;
        float own = ground(q), y, tucked = 0f;
        if (p.level == null) y = foot ? own + Sunk : Clear(q) + Over;
        else if (out_ <= 0.01f) y = p.level[k] + Over;
        else
        {
            tucked = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(TuckedFrom, TuckedBy, p.level[k] - Beside(p, k, side, Mathf.Sign(t))));
            q = p.line[k] + side * Mathf.Lerp(t, Mathf.Sign(t) * (p.half + 0.02f), tucked);
            y = Mathf.Lerp(foot ? own + Sunk : Mathf.Max(p.level[k] + Over, own + Over * 0.5f), p.level[k] + Over - (foot ? 0.1f : 0.002f), tucked);
        }
        if (p.level != null && !foot)
        {
            var over = Above(p, q, p.along[k]);
            float apart = over.piece == null ? 9f : Topped(over, q) + Over - y;
            if (Mathf.Abs(apart) < Passes) y += apart * Mathf.Clamp01(1f + over.edge / Mouths);
        }
        return Put(p, q, p.along[k], y, b.from + new Vector2(Mathf.Lerp(t, Mathf.Sign(t) * (p.half + (foot ? 0.1f : 0.02f)), tucked), p.along[k]), side);
    }

    Set[,] SquareSets(Block b)
    {
        var p = b.piece;
        int rings = Mathf.Max(1, Mathf.CeilToInt(p.half / CityPaving.JointRing)), spokes = p.shelf != null ? SquareShelf.Bearings : Spokes(p.half);
        var sets = new Set[rings + 3, spokes + 1];
        var row = new Vector2(p.way[0].y, -p.way[0].x);
        for (int r = 0; r < rings + 3; r++)
            for (int j = 0; j <= spokes; j++)
            {
                float a = 2f * Mathf.PI * (j % spokes) / spokes, reach = p.Rim(new Vector2(Mathf.Cos(a), Mathf.Sin(a))), away = r <= rings ? reach * r / rings : reach + (r == rings + 1 ? Ledge : Skirt);
                var off = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * away;
                var q = p.line[0] + off;
                float own = ground(q), y = r > rings + 1 ? own + Sunk : Mathf.Max(Clear(q) + SquareOver, p.Top(q)) + Over;
                float drop = r > rings + 1 ? Mathf.Max(p.Top(q), Clear(q)) - own : 0f;
                var lies = drop > TuckedBy ? off * ((reach + Ledge - Mathf.Min(drop, reach)) / away) : off;
                sets[r, j] = Put(p, q, 0f, y, b.from + new Vector2(Vector2.Dot(lies, row), Vector2.Dot(lies, p.way[0])), row);
            }
        return sets;
    }

    Set[,] KerbSets(Block b)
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
            var about = About(b.kerb[k]);
            int own = Of(about, p);
            var hit = own < 0 ? default : about[own];
            for (int c = 0; c < 4; c++)
            {
                float t = c == 0 ? -half - 0.02f : c == 1 ? -half : c == 2 ? half : half + 0.02f;
                var q = b.kerb[k] + side * t;
                float y = (p.level == null ? Mathf.Max(Clear(q) + (p.square ? SquareOver : 0f), p.Top(q)) : Height(p, q, hit.piece == null ? 0f : hit.along)) + Over + (c is 0 or 3 ? -0.05f : KerbOver);
                var local = b.from + new Vector2(b.kerbAlong[k] * b.scale, (half - Mathf.Clamp(t, -half, half)) / KerbWide * deep);
                var set = Put(p, q, hit.along, y, local, b.kerbWay[k], false);
                set.hidden = false;
                set.lies.x = Mathf.Max(set.lies.x, 0.3f);
                sets[n, c] = set;
            }
        }
        return sets;
    }

    static float Drawn(Block b, Vector2 off, out Vector2 slope)
    {
        var p = b.piece;
        int rows = b.sets.GetLength(0), wide = b.sets.GetLength(1), r, c;
        float down, over;
        if (p.square)
        {
            var row = new Vector2(p.way[0].y, -p.way[0].x);
            var turned = row * off.x + p.way[0] * off.y;
            float away = off.magnitude, rim = p.Rim(turned), ring = rim / (rows - 3);
            float round = Mathf.Repeat(Mathf.Atan2(turned.y, turned.x) / (2f * Mathf.PI), 1f) * (wide - 1);
            r = away >= rim ? rows - 3 : Mathf.Min(rows - 4, (int)(away / ring));
            down = away >= rim ? Mathf.Clamp01((away - rim) / Ledge) : away / ring - r;
            c = Mathf.Min(wide - 2, (int)round);
            over = round - c;
        }
        else
        {
            r = 0;
            for (int low = 0, high = rows - 2; low <= high;)
            {
                int mid = (low + high) / 2;
                if (p.along[p.rows[mid]] <= off.y)
                {
                    r = mid;
                    low = mid + 1;
                }
                else high = mid - 1;
            }
            float from = p.along[p.rows[r]], to = p.along[p.rows[r + 1]];
            down = Mathf.Clamp01((off.y - from) / Mathf.Max(1e-6f, to - from));
            var across = Across(p.half);
            c = 0;
            while (c < wide - 2 && across[c + 1] <= off.x) c++;
            over = Mathf.Clamp01((off.x - across[c]) / (across[c + 1] - across[c]));
        }
        bool first = down + over <= 1f;
        Vector3 at = b.sets[first ? r : r + 1, first ? c : c + 1].at, below = b.sets[r + 1, c].at - at, beside = b.sets[r, c + 1].at - at;
        var up = Vector3.Cross(below, beside);
        slope = Mathf.Abs(up.y) > 1e-5f ? Vector2.ClampMagnitude(new Vector2(-up.x / up.y, -up.z / up.y), 1.2f) : Vector2.zero;
        return first ? at.y + below.y * down + beside.y * over : at.y + below.y * (1f - over) + beside.y * (1f - down);
    }

    public const float Within = 0.05f;

    public bool Top(Vector2 p, out float y)
    {
        y = 0f;
        var best = Owner(About(p));
        if (best.piece == null || FromWalls(p) < WallClear || !drawnOn.TryGetValue(best.piece, out var on)) return false;
        y = Drawn(on, Off(best, p), out _);
        return true;
    }

    public IEnumerable<(Vector2 at, float apart)> Meetings()
    {
        var of = blocks.Where(b => b.kerb == null).ToDictionary(b => b.piece);
        foreach (var b in of.Values.Where(b => !b.piece.square))
            for (int r = 0; r < b.sets.GetLength(0); r++)
                for (int c = 2; c < b.sets.GetLength(1) - 2; c++)
                {
                    var at = b.sets[r, c].at;
                    var p = new Vector2(at.x, at.z);
                    float along = b.piece.along[b.piece.rows[r]];
                    var over = Above(b.piece, p, along);
                    if (over.piece == null || over.edge < -0.3f || over.edge > 0.1f || FromWalls(p) < 0f || b.piece.level == null) continue;
                    yield return (p, at.y - Drawn(of[over.piece], Off(over, p), out _));
                }
    }

    Hit Above(Piece piece, Vector2 p, float along)
    {
        var mine = new Hit { piece = piece, along = along };
        var most = new Hit { edge = -9f };
        foreach (var h in About(p))
            if (h.piece != piece && h.edge > most.edge && Wins(h, mine)) most = h;
        return most;
    }

    static Vector2 Off(in Hit h, Vector2 p)
    {
        var o = h.piece;
        if (o.square) return new Vector2(Vector2.Dot(p - o.line[0], new Vector2(o.way[0].y, -o.way[0].x)), Vector2.Dot(p - o.line[0], o.way[0]));
        int k = Mathf.Max(1, SetAt(o.along, h.along));
        return new Vector2(Vector2.Dot(p - o.line[k], o.Side(k)), h.along);
    }

    static int SetAt(float[] along, float s)
    {
        int low = 1, high = along.Length - 1;
        while (low < high)
        {
            int mid = (low + high) / 2;
            if (along[mid] < s) low = mid + 1;
            else high = mid;
        }
        return low;
    }

    void Grid(Set[,] sets)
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
        var kept = new Dictionary<Cut, int[]>();
        Cut cut = null;
        int[] mine = null;
        var held = (int.MinValue, int.MinValue);
        void Tri(int r0, int c0, int r1, int c1, int r2, int c2)
        {
            var m = (At(r0, c0) + At(r1, c1) + At(r2, c2)) / 3f;
            var n = Vector3.Cross(At(r1, c1) - At(r0, c0), At(r2, c2) - At(r0, c0));
            if (n.sqrMagnitude < 1e-10f) return;
            var key = (Mathf.FloorToInt(m.x / Tile), Mathf.FloorToInt(m.z / Tile));
            if (key != held)
            {
                held = key;
                if (!tiles.TryGetValue(key, out cut)) tiles[key] = cut = new Cut();
                if (!kept.TryGetValue(cut, out mine)) kept[cut] = mine = new int[rows * wide];
            }
            int One(int r, int c)
            {
                int at = mine[r * wide + c] - 1;
                if (at >= 0) return at;
                at = cut.corners.Count;
                mine[r * wide + c] = at + 1;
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
