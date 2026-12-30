using System;
using System.Collections.Generic;
using UnityEngine;

// The strokes the castle island's built things are drawn with (#1823), after the user's own shapes.py: faces, boxes, walls with openings, posts, steps, leaning stone; each corner with its normal, its place on its stuff in metres, its colour and its stuff. A frame turns and moves what is drawn after it. What is firm is told to `solids` as it is drawn. Metres, y up.
public sealed partial class CastleShape
{
    public readonly List<Vector3> at = new(), up = new();
    public readonly List<Vector2> on = new();
    public readonly List<Color> colour = new();
    public readonly List<CastleIsleStuff> stuff = new();
    public readonly List<int> tris = new();
    public readonly List<CastleSolid> solids = new();
    Vector3 origin;
    float cos = 1f, sin;
    public bool firm = true;
    public float fitted = 1f;
    public CastleShape fine;
    float eave, sill = -1f;

    public void Weathered(float from, float to) => (sill, eave) = (from, to);

    Color Aged(CastleIsleStuff s, Color c, float y)
    {
        if (s != CastleIsleStuff.Plaster || sill >= eave) return c;
        float dark = Mathf.Lerp(1f, 0.70f, Mathf.Clamp01((y - sill) / (eave - sill)));
        return new Color(c.r * dark, c.g * dark, c.b * Mathf.Lerp(dark, dark * dark, 0.35f), 1f);
    }

    public int Triangles => tris.Count / 3;
    readonly List<(Vector3 low, Vector3 high, float open)> rooms = new();

    public void Room(float x0, float x1, float y0, float y1, float z0, float z1, float open)
    {
        Vector3 a = World(V(x0, y0, z0)), b = World(V(x1, y1, z1)), c = World(V(x0, y0, z1)), d = World(V(x1, y1, z0));
        rooms.Add((Vector3.Min(Vector3.Min(a, b), Vector3.Min(c, d)), Vector3.Max(Vector3.Max(a, b), Vector3.Max(c, d)), open));
    }

    public float Open(int k)
    {
        var p = at[k] + up[k] * 0.22f;
        float open = 1f;
        foreach (var r in rooms)
            if (p.x > r.low.x && p.y > r.low.y && p.z > r.low.z && p.x < r.high.x && p.y < r.high.y && p.z < r.high.z) open = Mathf.Min(open, r.open);
        return open;
    }

    public CastleShape Frame(Vector3 from, float degrees = 0f)
    {
        origin = from;
        cos = Mathf.Cos(degrees * Mathf.Deg2Rad);
        sin = Mathf.Sin(degrees * Mathf.Deg2Rad);
        fine?.Frame(from, degrees);
        return this;
    }

    public Vector3 World(Vector3 p) => origin + Turned(p);

    Vector3 Turned(Vector3 p) => new(p.x * cos - p.z * sin, p.y, p.x * sin + p.z * cos);

    public static Vector3 V(float x, float y, float z) => new(x, y, z);

    public int Corner(Vector3 p, Vector3 n, Vector2 uv, CastleIsleStuff s, Color c)
    {
        at.Add(World(p));
        up.Add(Turned(n).normalized);
        on.Add(uv);
        colour.Add(c);
        stuff.Add(s);
        return at.Count - 1;
    }

    public void Tri(int a, int b, int c)
    {
        bool turned = Vector3.Dot(Vector3.Cross(at[b] - at[a], at[c] - at[a]), up[a] + up[b] + up[c]) < 0f;
        tris.Add(a);
        tris.Add(turned ? c : b);
        tris.Add(turned ? b : c);
    }

    public void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, CastleIsleStuff s, Color col, Vector3 look)
    {
        var n = Vector3.Cross(c - a, d - b);
        n = n.sqrMagnitude > 1e-12f ? n.normalized : look;
        if (Vector3.Dot(n, look) < 0f) n = -n;
        Vector3 along = (b - a).sqrMagnitude > 1e-10f ? (b - a).normalized : (c - d).normalized, over = Vector3.Cross(n, along);
        int k = at.Count;
        float size = s == CastleIsleStuff.Stone ? fitted : 1f;
        foreach (var p in new[] { a, b, c, d }) Corner(p, n, new Vector2(Vector3.Dot(p, along), Vector3.Dot(p, over)) * size, s, Aged(s, col, p.y));
        Tri(k, k + 1, k + 2);
        Tri(k, k + 2, k + 3);
    }

    public void Placed(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Rect cell, CastleIsleStuff s, Color col, Vector3 look)
    {
        var n = Vector3.Cross(c - a, d - b).normalized;
        if (Vector3.Dot(n, look) < 0f) n = -n;
        int k = at.Count;
        Corner(a, n, new Vector2(cell.x, cell.y), s, col);
        Corner(b, n, new Vector2(cell.x + cell.wide, cell.y), s, col);
        Corner(c, n, new Vector2(cell.x + cell.wide, cell.y + cell.high), s, col);
        Corner(d, n, new Vector2(cell.x, cell.y + cell.high), s, col);
        Tri(k, k + 1, k + 2);
        Tri(k, k + 2, k + 3);
    }

    public const float ClothThick = 0.006f;

    public void Hung(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Rect cell, CastleIsleStuff s, Color col)
    {
        var n = Vector3.Cross(c - a, d - b).normalized * (ClothThick * 0.5f);
        foreach (int side in new[] { 1, -1 }) Placed(a + n * side, b + n * side, c + n * side, d + n * side, cell, s, col, n * side);
    }

    public readonly struct Rect
    {
        public readonly float x, y, wide, high;
        public Rect(float x, float y, float wide, float high) => (this.x, this.y, this.wide, this.high) = (x, y, wide, high);
    }

    public void Triangle(Vector3 a, Vector3 b, Vector3 c, CastleIsleStuff s, Color col, Vector3 look)
    {
        var n = Vector3.Cross(b - a, c - a).normalized;
        if (Vector3.Dot(n, look) < 0f) n = -n;
        Vector3 along = (b - a).normalized, over = Vector3.Cross(n, along);
        int k = at.Count;
        foreach (var p in new[] { a, b, c }) Corner(p, n, new Vector2(Vector3.Dot(p, along), Vector3.Dot(p, over)), s, col);
        Tri(k, k + 1, k + 2);
    }

    public CastleSolid Solid(float x0, float x1, float y0, float y1, float z0, float z1, float rise = 0f)
    {
        var m = World(V((x0 + x1) * 0.5f, y1, (z0 + z1) * 0.5f));
        var s = new CastleSolid { x = m.x, z = m.z, halfX = (x1 - x0) * 0.5f, halfZ = (z1 - z0) * 0.5f, cos = cos, sin = sin, low = origin.y + y0, high = origin.y + y1, rise = rise };
        solids.Add(s);
        return s;
    }

    [Flags] public enum Sides { Top = 1, Bottom = 2, East = 4, West = 8, North = 16, South = 32, Round = 60, Lid = 61, All = 63 }

    public void Box(float x0, float x1, float y0, float y1, float z0, float z1, CastleIsleStuff s, Color c, Sides sides = Sides.All, bool? held = null)
    {
        if ((sides & Sides.Top) != 0) Quad(V(x0, y1, z0), V(x1, y1, z0), V(x1, y1, z1), V(x0, y1, z1), s, c, Vector3.up);
        if ((sides & Sides.Bottom) != 0) Quad(V(x0, y0, z0), V(x1, y0, z0), V(x1, y0, z1), V(x0, y0, z1), s, c, Vector3.down);
        if ((sides & Sides.East) != 0) Quad(V(x1, y0, z0), V(x1, y0, z1), V(x1, y1, z1), V(x1, y1, z0), s, c, Vector3.right);
        if ((sides & Sides.West) != 0) Quad(V(x0, y0, z0), V(x0, y0, z1), V(x0, y1, z1), V(x0, y1, z0), s, c, Vector3.left);
        if ((sides & Sides.North) != 0) Quad(V(x0, y0, z1), V(x1, y0, z1), V(x1, y1, z1), V(x0, y1, z1), s, c, Vector3.forward);
        if ((sides & Sides.South) != 0) Quad(V(x0, y0, z0), V(x1, y0, z0), V(x1, y1, z0), V(x0, y1, z0), s, c, Vector3.back);
        if (held ?? firm) Solid(x0, x1, y0, y1, z0, z1);
    }

    public readonly struct Hole
    {
        public readonly float mid, wide, sill, high;
        public Hole(float mid, float wide, float sill, float high) => (this.mid, this.wide, this.sill, this.high) = (mid, wide, sill, high);
        public bool Door => sill < 0.3f;
    }

    public void Wall(bool alongX, float line, float from, float to, float y0, float y1, float thick, CastleIsleStuff s, Color c, params Hole[] holes)
    {
        Array.Sort(holes, (a, b) => a.mid.CompareTo(b.mid));
        void Part(float a, float b, float low, float high, Sides ends)
        {
            if (b - a < 0.01f || high - low < 0.01f) return;
            if (alongX) Box(a, b, low, high, line - thick * 0.5f, line + thick * 0.5f, s, c, ends | Sides.North | Sides.South);
            else Box(line - thick * 0.5f, line + thick * 0.5f, low, high, a, b, s, c, (Sides)((int)(ends & Sides.East) << 2 | (int)(ends & Sides.West) << 2) | (ends & Sides.Lid & ~Sides.Round) | (ends & Sides.Bottom) | Sides.East | Sides.West);
        }
        float at = from;
        foreach (var h in holes)
        {
            Part(at, h.mid - h.wide * 0.5f, y0, y1, Sides.East | (at == from ? Sides.West : 0) | Sides.Top);
            Part(h.mid - h.wide * 0.5f, h.mid + h.wide * 0.5f, y0, y0 + h.sill, Sides.Top);
            Part(h.mid - h.wide * 0.5f, h.mid + h.wide * 0.5f, y0 + h.sill + h.high, y1, Sides.Bottom | Sides.Top);
            at = h.mid + h.wide * 0.5f;
        }
        Part(at, to, y0, y1, Sides.East | Sides.West | Sides.Top);
    }

    public void Bars(bool alongX, float line, Hole h, float y0, Color c, int many = 5, float thick = 0.07f)
    {
        bool was = firm;
        firm = false;
        for (int k = 0; k < many; k++)
        {
            float m = h.mid + ((k + 0.5f) / many - 0.5f) * h.wide, low = y0 + h.sill, high = low + h.high;
            if (alongX) Box(m - thick * 0.5f, m + thick * 0.5f, low, high, line - thick * 0.5f, line + thick * 0.5f, CastleIsleStuff.Wood, c, Sides.Round);
            else Box(line - thick * 0.5f, line + thick * 0.5f, low, high, m - thick * 0.5f, m + thick * 0.5f, CastleIsleStuff.Wood, c, Sides.Round);
        }
        firm = was;
        if (!firm) return;
        if (alongX) Solid(h.mid - h.wide * 0.5f, h.mid + h.wide * 0.5f, y0 + h.sill, y0 + h.sill + h.high, line - 0.05f, line + 0.05f);
        else Solid(line - 0.05f, line + 0.05f, y0 + h.sill, y0 + h.sill + h.high, h.mid - h.wide * 0.5f, h.mid + h.wide * 0.5f);
    }

    public void Tube(Vector3[] line, float[] thick, int sides, CastleIsleStuff s, Color c, bool capped = false)
    {
        int first = at.Count;
        float run = 0f;
        for (int k = 0; k < line.Length; k++)
        {
            var way = (line[Mathf.Min(k + 1, line.Length - 1)] - line[Mathf.Max(k - 1, 0)]).normalized;
            var a = Vector3.Cross(way, Mathf.Abs(way.y) < 0.9f ? Vector3.up : Vector3.right).normalized;
            var b = Vector3.Cross(a, way);
            if (k > 0) run += (line[k] - line[k - 1]).magnitude;
            for (int i = 0; i <= sides; i++)
            {
                float t = i * 2f * Mathf.PI / sides;
                var n = a * Mathf.Cos(t) + b * Mathf.Sin(t);
                Corner(line[k] + n * thick[k], n, new Vector2(run, t * thick[k]), s, c);
            }
        }
        int wide = sides + 1;
        for (int k = 0; k + 1 < line.Length; k++)
            for (int i = 0; i < sides; i++)
            {
                int p = first + k * wide + i;
                Tri(p, p + 1, p + wide + 1);
                Tri(p, p + wide + 1, p + wide);
            }
        if (!capped) return;
        foreach (int k in new[] { 0, line.Length - 1 })
        {
            var look = (k == 0 ? line[0] - line[1] : line[k] - line[k - 1]).normalized;
            int mid = Corner(line[k], look, Vector2.zero, s, c), ring = at.Count;
            for (int i = 0; i <= sides; i++)
            {
                int from = first + k * wide + i;
                at.Add(at[from]);
                up.Add(Turned(look));
                on.Add(on[from]);
                colour.Add(c);
                stuff.Add(s);
            }
            for (int i = 0; i < sides; i++) Tri(mid, ring + i, ring + i + 1);
        }
    }

    public void Post(float x, float z, float y0, float y1, float r, CastleIsleStuff s, Color c, int sides = 8, float top = -1f, bool held = true)
    {
        Tube(new[] { V(x, y0, z), V(x, y1, z) }, new[] { r, top < 0f ? r : top }, sides, s, c, true);
        if (held) Solid(x - r * 0.9f, x + r * 0.9f, y0, y1, z - r * 0.9f, z + r * 0.9f);
    }

    public void Stairs(float x0, float x1, float z0, float z1, float low, float high, CastleIsleStuff s, Color c, float each = 0.2f, bool open = false)
    {
        int n = Mathf.Max(1, Mathf.CeilToInt(Mathf.Abs(high - low) / each));
        float run = (x1 - x0) / n, rise = (high - low) / n;
        for (int k = 0; k < n; k++)
        {
            float a = x0 + run * k, b = a + run, y = low + rise * (k + 1);
            Quad(V(a - (open ? run * 0.12f : 0f), y, z0), V(b, y, z0), V(b, y, z1), V(a - (open ? run * 0.12f : 0f), y, z1), s, c, Vector3.up);
            if (open)
            {
                Quad(V(a - run * 0.12f, y - 0.06f, z0), V(a - run * 0.12f, y - 0.06f, z1), V(a - run * 0.12f, y, z1), V(a - run * 0.12f, y, z0), s, c * 0.9f, V(-run, 0f, 0f));
                Quad(V(a, y - 0.06f, z0), V(b, y - 0.06f, z0), V(b, y - 0.06f, z1), V(a, y - 0.06f, z1), s, c * 0.8f, Vector3.down);
            }
            else Quad(V(a, y - rise, z0), V(a, y - rise, z1), V(a, y, z1), V(a, y, z0), s, c * 0.94f, V(-run, 0f, 0f));
        }
        if (open)
            foreach (float z in new[] { z0, z1 })
                foreach (float w in new[] { -0.04f, 0.04f }) Quad(V(x0, low - 0.1f, z + w), V(x1, high - 0.32f, z + w), V(x1, high + 0.04f, z + w), V(x0, low + rise + 0.04f, z + w), s, c * 0.85f, V(0f, 0f, w));
        else
            foreach (float z in new[] { z0, z1 }) Quad(V(x0, low - 0.4f, z), V(x1, low - 0.4f, z), V(x1, high, z), V(x0, low + rise, z), s, c, V(0f, 0f, z == z0 ? -1f : 1f));
        if (!firm) return;
        if (x1 > x0) Solid(x0, x1, open ? low - 0.4f : low - 1f, low, z0, z1, high - low);
        else Solid(x1, x0, open ? low - 0.4f : low - 1f, high, z0, z1, low - high);
    }

    public void Doorsteps(float x, float half, float z0, float z1, float low, float high)
    {
        int n = Mathf.Max(1, Mathf.CeilToInt((high - low) / 0.22f));
        for (int k = 0; k < n; k++) Box(x - half, x + half, low - 0.6f, low + (high - low) * (k + 1f) / n, Mathf.Lerp(z0, z1, k / (float)n), z1, CastleIsleStuff.Rock, CastleColours.Granite, Sides.Top | Sides.South | Sides.East | Sides.West);
    }

    public void Rail(Vector3 from, Vector3 to, float high, CastleIsleStuff s, Color c, float each = 1.1f, float thick = 0.05f)
    {
        float l = (to - from).magnitude;
        int n = Mathf.Max(1, Mathf.RoundToInt(l / each));
        for (int k = 0; k <= n; k++)
        {
            var p = Vector3.Lerp(from, to, k / (float)n);
            Tube(new[] { p, p + Vector3.up * (high + (k == 0 || k == n ? 0.12f : 0f)) }, new[] { thick, thick }, 4, s, c, k == 0 || k == n);
        }
        foreach (float h in new[] { high, high * 0.5f }) Tube(new[] { from + Vector3.up * h, to + Vector3.up * h }, new[] { thick * 0.9f, thick * 0.9f }, 4, s, c);
        if (!firm) return;
        Vector3 a = World(from), b = World(to), d = b - a;
        float flat = Mathf.Sqrt(d.x * d.x + d.z * d.z);
        solids.Add(new CastleSolid { x = (a.x + b.x) * 0.5f, z = (a.z + b.z) * 0.5f, halfX = flat * 0.5f, halfZ = 0.06f, cos = d.x / flat, sin = d.z / flat, low = Mathf.Min(a.y, b.y) - 0.1f, high = a.y + high, rise = b.y - a.y });
    }

    public void Add(CastleShape other)
    {
        int first = at.Count;
        at.AddRange(other.at);
        up.AddRange(other.up);
        on.AddRange(other.on);
        colour.AddRange(other.colour);
        stuff.AddRange(other.stuff);
        foreach (int t in other.tris) tris.Add(first + t);
        solids.AddRange(other.solids);
        rooms.AddRange(other.rooms);
    }
}
