using System.Collections.Generic;
using UnityEngine;

// Sandcastles as numbers (B99), for Sandcastles and its tests: an empty hand scooping on the sand heaps a mound a scoop at a time, up to a low mound's height; a mould let go on a mound tall enough stamps a castle on it; a mould let go on sand heaped as high by hand stamps one there too, standing on the soft sand's own heap (poured); a walker's feet in a castle knock it down to its mound, or to the soft sand under a poured one; water standing on a heap knocks its castle down at once and wears the mound away until it is gone; a castle settles on the sand under it as the waves' run-up takes it away, and slumps past half its tower (L19). A castle knows who stamped it and when, for the contest the sea judges (G6, SandcastleContest); one stamped outside a contest is nobody's, and in a contest a walker's feet knock down only their own (Trample). SandcastleShape makes the mesh of them all.
public struct Heap
{
    public const int Nobody = -1;

    public int id;
    public Vector3 at;
    public float height, yaw, sunk;
    public bool castle, poured;
    public int maker;
    public double stampedAt;
}

public class SandcastleBook
{
    public const float ScoopAdds = 0.06f, Tallest = 0.36f, StampsFrom = 0.18f, PouredFrom = 0.09f, Joins = 0.6f, WashesBy = 0.12f, Gone = 0.02f;
    public const float TowerRadius = 0.15f, TowerTop = 0.12f, TowerHigh = 0.24f, Merlon = 0.06f, Body = 0.25f;
    public const float SettlesBy = 0.005f, SlumpsPast = TowerHigh * 0.5f, FootSinks = 0.03f, SkirtOut = 1.6f;

    public int most = 40;
    public readonly List<Heap> heaps = new();
    public int NextId { get; private set; }
    public int Version { get; private set; }

    public static float Radius(float height) => 0.3f + height * 1.4f;

    public int Find(int id)
    {
        for (int i = 0; i < heaps.Count; i++)
            if (heaps[i].id == id) return i;
        return -1;
    }

    public int Scoop(Vector3 at)
    {
        int near = -1;
        float best = Joins;
        for (int i = 0; i < heaps.Count; i++)
        {
            float d = Flat(heaps[i].at, at);
            if (d < best) { best = d; near = i; }
        }
        if (near >= 0)
        {
            var h = heaps[near];
            if (h.castle || h.height >= Tallest - 1e-4f) return -1;
            h.height = Mathf.Min(Tallest, h.height + ScoopAdds);
            heaps[near] = h;
            Version++;
            return h.id;
        }
        if (heaps.Count >= most) heaps.RemoveAt(0);
        heaps.Add(new Heap { id = NextId, at = at, height = ScoopAdds, maker = Heap.Nobody });
        Version++;
        return NextId++;
    }

    public bool Stamps(int id)
    {
        int i = Find(id);
        return i >= 0 && !heaps[i].castle && heaps[i].height >= StampsFrom;
    }

    public bool Stamp(int id, float yaw) => Stamp(id, yaw, Heap.Nobody, 0.0);

    public bool Stamp(int id, float yaw, int maker, double at)
    {
        if (!Stamps(id)) return false;
        int i = Find(id);
        var h = heaps[i];
        h.castle = true;
        h.yaw = yaw;
        h.maker = maker;
        h.stampedAt = at;
        heaps[i] = h;
        Version++;
        return true;
    }

    public int Pour(Vector3 at, float height, float yaw) => Pour(at, height, yaw, Heap.Nobody, 0.0);

    public int Pour(Vector3 at, float height, float yaw, int maker, double when)
    {
        if (height < PouredFrom) return -1;
        if (heaps.Count >= most) heaps.RemoveAt(0);
        heaps.Add(new Heap { id = NextId, at = at, height = height, yaw = yaw, castle = true, poured = true, maker = maker, stampedAt = when });
        Version++;
        return NextId++;
    }

    public bool Knock(int id)
    {
        int i = Find(id);
        if (i < 0 || !heaps[i].castle) return false;
        if (heaps[i].poured)
        {
            heaps.RemoveAt(i);
            Version++;
            return true;
        }
        var h = heaps[i];
        h.castle = false;
        heaps[i] = h;
        Version++;
        return true;
    }

    public bool Wash(int i, float seconds, out bool castleFell)
    {
        var h = heaps[i];
        castleFell = h.castle;
        if (h.poured)
        {
            heaps.RemoveAt(i);
            Version++;
            return true;
        }
        h.castle = false;
        h.height -= WashesBy * seconds;
        Version++;
        if (h.height < Gone)
        {
            heaps.RemoveAt(i);
            return true;
        }
        heaps[i] = h;
        return false;
    }

    public int Trample(Vector3 feet, int walker, bool onlyOwn)
    {
        var knock = new List<int>();
        foreach (var h in heaps)
            if (Inside(h, feet) && (!onlyOwn || h.maker == walker)) knock.Add(h.id);
        foreach (int id in knock) Knock(id);
        return knock.Count;
    }

    public bool Settle(int i, float sandTop, out bool slumped) => Settle(i, sandTop, true, out slumped);

    public bool Settle(int i, float sandTop, bool counts, out bool slumped)
    {
        slumped = false;
        var h = heaps[i];
        float top = h.at.y + h.height;
        if (!h.castle || sandTop > top - SettlesBy) return false;
        float drop = top - sandTop;
        if (counts) h.sunk += drop;
        h.height = Mathf.Max(0f, h.height - drop);
        Version++;
        if (h.sunk > SlumpsPast)
        {
            slumped = true;
            if (h.poured || h.height < Gone)
            {
                heaps.RemoveAt(i);
                return true;
            }
            h.castle = false;
        }
        heaps[i] = h;
        return true;
    }

    public static bool Inside(in Heap h, Vector3 feet) => h.castle && Flat(h.at, feet) < TowerRadius + Body && feet.y < h.at.y + h.height + TowerHigh + 0.1f && feet.y > h.at.y - 0.6f;

    public int Castles
    {
        get
        {
            int n = 0;
            foreach (var h in heaps) if (h.castle) n++;
            return n;
        }
    }

    public void Follow(IReadOnlyList<Heap> shared)
    {
        heaps.Clear();
        heaps.AddRange(shared);
        Version++;
    }

    public void Clear()
    {
        heaps.Clear();
        Version++;
    }

    public static float Flat(Vector3 a, Vector3 b) => new Vector2(a.x - b.x, a.z - b.z).magnitude;
}

public static class SandcastleShape
{
    public const int Rings = 6, Round = 24, TowerRound = 16;

    public static float MoundAt(float height, float r)
    {
        float t = Mathf.Clamp01(r / SandcastleBook.Radius(height));
        float u = 1f - t * t;
        return height * u * u;
    }

    public static void Build(List<Heap> heaps, System.Func<Vector2, float> ground, List<Vector3> verts, List<int> tris, System.Func<Heap, bool> moundDrawn = null, System.Func<Heap, Vector2> under = null)
    {
        verts.Clear();
        tris.Clear();
        foreach (var h in heaps)
        {
            if (moundDrawn == null || moundDrawn(h)) Mound(h, ground, verts, tris);
            if (h.castle) Tower(h, under != null ? under(h) : new Vector2(float.NaN, float.NaN), verts, tris);
        }
    }

    static void Mound(in Heap h, System.Func<Vector2, float> ground, List<Vector3> verts, List<int> tris)
    {
        float radius = SandcastleBook.Radius(h.height);
        int top = verts.Count;
        verts.Add(h.at + Vector3.up * h.height);
        for (int ring = 1; ring <= Rings; ring++)
        {
            float r = radius * ring / Rings;
            for (int k = 0; k < Round; k++)
            {
                float a = k * Mathf.PI * 2f / Round;
                var xz = new Vector2(h.at.x + Mathf.Cos(a) * r, h.at.z + Mathf.Sin(a) * r);
                float y = Mathf.Max(ground(xz), h.at.y - 0.3f) - (ring == Rings ? 0.03f : 0f) + MoundAt(h.height, r);
                verts.Add(new Vector3(xz.x, y, xz.y));
            }
        }
        for (int k = 0; k < Round; k++)
        {
            int k1 = (k + 1) % Round;
            tris.Add(top); tris.Add(top + 1 + k1); tris.Add(top + 1 + k);
        }
        for (int ring = 1; ring < Rings; ring++)
        {
            int inner = top + 1 + (ring - 1) * Round, outer = inner + Round;
            for (int k = 0; k < Round; k++)
            {
                int k1 = (k + 1) % Round;
                tris.Add(inner + k); tris.Add(inner + k1); tris.Add(outer + k1);
                tris.Add(inner + k); tris.Add(outer + k1); tris.Add(outer + k);
            }
        }
    }

    static void Tower(in Heap h, Vector2 under, List<Vector3> verts, List<int> tris)
    {
        float top = h.at.y + h.height;
        if (!float.IsNaN(under.x)) top = Mathf.Min(top, under.x);
        float foot = top - SandcastleBook.FootSinks, head = top + SandcastleBook.TowerHigh;
        float lowR = SandcastleBook.TowerRadius, highR = SandcastleBook.TowerTop;
        int side = verts.Count;
        for (int k = 0; k <= TowerRound; k++)
        {
            float a = k * Mathf.PI * 2f / TowerRound + h.yaw * Mathf.Deg2Rad;
            var d = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            verts.Add(new Vector3(h.at.x, foot, h.at.z) + d * lowR);
            verts.Add(new Vector3(h.at.x, head, h.at.z) + d * highR);
        }
        for (int k = 0; k < TowerRound; k++)
        {
            int a = side + k * 2;
            tris.Add(a); tris.Add(a + 1); tris.Add(a + 3);
            tris.Add(a); tris.Add(a + 3); tris.Add(a + 2);
        }
        if (!float.IsNaN(under.y) && under.y < foot - 0.01f)
        {
            int skirt = verts.Count;
            for (int k = 0; k <= TowerRound; k++)
            {
                float a = k * Mathf.PI * 2f / TowerRound + h.yaw * Mathf.Deg2Rad;
                var d = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                verts.Add(new Vector3(h.at.x, foot + SandcastleBook.FootSinks, h.at.z) + d * lowR);
                verts.Add(new Vector3(h.at.x, under.y - SandcastleBook.FootSinks, h.at.z) + d * (lowR * SandcastleBook.SkirtOut));
            }
            for (int k = 0; k < TowerRound; k++)
            {
                int a = skirt + k * 2;
                tris.Add(a + 1); tris.Add(a); tris.Add(a + 2);
                tris.Add(a + 1); tris.Add(a + 2); tris.Add(a + 3);
            }
        }
        int cap = verts.Count;
        verts.Add(new Vector3(h.at.x, head, h.at.z));
        for (int k = 0; k <= TowerRound; k++)
        {
            float a = k * Mathf.PI * 2f / TowerRound + h.yaw * Mathf.Deg2Rad;
            verts.Add(new Vector3(h.at.x, head, h.at.z) + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * highR);
        }
        for (int k = 0; k < TowerRound; k++)
        {
            tris.Add(cap); tris.Add(cap + 2 + k); tris.Add(cap + 1 + k);
        }
        var turn = Quaternion.Euler(0f, -h.yaw, 0f);
        for (int m = 0; m < 4; m++)
        {
            var d = Quaternion.Euler(0f, m * 90f + 45f, 0f) * turn * Vector3.forward;
            var middle = new Vector3(h.at.x, head + SandcastleBook.Merlon * 0.5f, h.at.z) + d * (highR - SandcastleBook.Merlon * 0.5f);
            Box(middle, Quaternion.LookRotation(d, Vector3.up), SandcastleBook.Merlon, verts, tris);
        }
    }

    static void Box(Vector3 middle, Quaternion turn, float size, List<Vector3> verts, List<int> tris)
    {
        float s = size * 0.5f;
        var axes = new[] { turn * Vector3.right, turn * Vector3.up, turn * Vector3.forward };
        for (int f = 0; f < 6; f++)
        {
            var n = axes[f % 3] * (f < 3 ? 1f : -1f);
            var u = axes[(f + 1) % 3];
            var v = axes[(f + 2) % 3];
            var c = middle + n * s;
            var p0 = c + (-u - v) * s;
            var p1 = c + (-u + v) * s;
            var p2 = c + (u + v) * s;
            var p3 = c + (u - v) * s;
            int b = verts.Count;
            if (Vector3.Dot(Vector3.Cross(p1 - p0, p2 - p0), n) > 0f) { verts.Add(p0); verts.Add(p1); verts.Add(p2); verts.Add(p3); }
            else { verts.Add(p0); verts.Add(p3); verts.Add(p2); verts.Add(p1); }
            tris.Add(b); tris.Add(b + 1); tris.Add(b + 2);
            tris.Add(b); tris.Add(b + 2); tris.Add(b + 3);
        }
    }
}
