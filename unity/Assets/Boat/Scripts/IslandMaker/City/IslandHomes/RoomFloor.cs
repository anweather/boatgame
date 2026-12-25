using System;
using System.Collections.Generic;
using UnityEngine;

// The floor of one house as its recipe draws it, in small squares in the recipe's own frame: which a body can stand on, which are inside the door, where a mat can still be laid down flat, and the way from a bed to the door round what stands there. Read from the shapes themselves, so whoever furnishes a house says nothing twice.
public sealed class RoomFloor
{
    public const float Cell = 0.1f, Knee = 0.32f, Crown = 1.5f, Shoulder = 0.12f, InDoor = 0.55f, DoorKeep = 0.75f, Between = 0.22f, Upstairs = 1.7f, Through = 40f;

    public readonly struct Mat
    {
        public readonly Vector2 at, along;
        public readonly float wide, length;

        public Mat(Vector2 at, Vector2 along, float wide, float length)
        {
            this.at = at;
            this.along = along;
            this.wide = wide;
            this.length = length;
        }
    }

    static readonly (float wide, float length, float offTheFire, float offTheDoor)[] tries = { (0.86f, 1.9f, 0.95f, DoorKeep), (0.86f, 1.9f, 0.8f, 0.3f), (0.7f, 1.75f, 0.5f, 0.3f), (0.62f, 1.65f, 0.4f, 0f) };

    readonly KitRecipe r;
    readonly int wide, deep;
    readonly float[] top;
    readonly bool[] low, body, inside;

    public Vector3 Door { get; }
    public Vector2 In { get; }
    public int Leaks { get; private set; }

    public RoomFloor(KitRecipe r)
    {
        this.r = r;
        wide = Mathf.CeilToInt(r.frontage / Cell) + 1;
        deep = Mathf.CeilToInt(r.depth / Cell) + 1;
        top = new float[wide * deep];
        low = new bool[top.Length];
        body = new bool[top.Length];
        inside = new bool[top.Length];
        var mesh = KitMesh.Of(r);
        mesh.AddInside(r, Vector3.zero, Quaternion.identity);
        Door = r.doors.Count > 0 ? r.doors[0].at : new Vector3(r.frontage * 0.5f, 0f, 0f);
        var room = r.rooms.Count > 0 ? r.rooms[0].Middle : new Vector3(r.frontage * 0.5f, 0f, r.depth * 0.5f);
        In = Door.z < room.z ? Vector2.up : Vector2.down;
        Array.Fill(top, Door.y);
        foreach (var k in mesh.skins) Read(k.vertices, k.triangles);
        Flood();
    }

    int Of(Vector2 p) => Mathf.Clamp(Mathf.FloorToInt(p.y / Cell), 0, deep - 1) * wide + Mathf.Clamp(Mathf.FloorToInt(p.x / Cell), 0, wide - 1);

    static Vector2 Flat(Vector3 v) => new(v.x, v.z);

    Vector2 At(int c) => new((c % wide + 0.5f) * Cell, (c / wide + 0.5f) * Cell);

    bool InTheDoor(Vector2 p) => Mathf.Abs(p.x - Door.x) < 0.36f && Mathf.Abs(p.y - Door.z) < InDoor;

    void Read(List<Vector3> v, List<int> t)
    {
        for (int i = 0; i + 2 < t.Count; i += 3)
        {
            Vector3 a = v[t[i]], ab = v[t[i + 1]] - a, ac = v[t[i + 2]] - a;
            if (Mathf.Min(a.y, Mathf.Min(a.y + ab.y, a.y + ac.y)) > Door.y + Crown || Mathf.Max(a.y, Mathf.Max(a.y + ab.y, a.y + ac.y)) < Door.y - 0.2f) continue;
            int n = Mathf.Max(1, Mathf.CeilToInt(Mathf.Max(ab.magnitude, Mathf.Max(ac.magnitude, (ab - ac).magnitude)) / (Cell * 0.6f)));
            for (int j = 0; j <= n; j++)
                for (int k = 0; k <= n - j; k++) Put(a + ab * (j / (float)n) + ac * (k / (float)n));
        }
    }

    void Put(Vector3 p)
    {
        int x = Mathf.FloorToInt(p.x / Cell), z = Mathf.FloorToInt(p.z / Cell);
        if (x < 0 || z < 0 || x >= wide || z >= deep) return;
        int c = z * wide + x;
        float up = p.y - Door.y;
        if (up is > -0.05f and < 0.12f) top[c] = Mathf.Max(top[c], p.y);
        if (up is >= 0.12f and < Crown) low[c] = true;
        if (up is < Knee or > Crown || InTheDoor(Flat(p))) return;
        int reach = Mathf.CeilToInt(Shoulder / Cell);
        for (int i = Mathf.Max(0, x - reach); i <= Mathf.Min(wide - 1, x + reach); i++)
            for (int j = Mathf.Max(0, z - reach); j <= Mathf.Min(deep - 1, z + reach); j++)
                if (new Vector2(i - x, j - z).magnitude * Cell <= Shoulder) body[j * wide + i] = true;
    }

    void Flood()
    {
        int from = Of(Flat(Door) + In * InDoor);
        var open = new Queue<int>();
        body[from] = false;
        inside[from] = true;
        open.Enqueue(from);
        while (open.Count > 0)
            foreach (int n in Beside(open.Dequeue()))
            {
                if (inside[n] || body[n] || Vector2.Dot(At(n) - Flat(Door), In) < Cell) continue;
                int x = n % wide, z = n / wide;
                if (x == 0 || z == 0 || x == wide - 1 || z == deep - 1)
                {
                    Leaks++;
                    continue;
                }
                inside[n] = true;
                open.Enqueue(n);
            }
    }

    IEnumerable<int> Beside(int c)
    {
        int x = c % wide, z = c / wide;
        if (x > 0) yield return c - 1;
        if (x < wide - 1) yield return c + 1;
        if (z > 0) yield return c - wide;
        if (z < deep - 1) yield return c + wide;
    }

    public float High(Vector2 p) => top[Of(p)];

    public bool Free(Vector2 p) => inside[Of(p)];

    bool FitsAt(Vector2 middle, Vector2 along, List<Mat> laid, (float wide, float length, float offTheFire, float offTheDoor) t)
    {
        var side = new Vector2(along.y, -along.x);
        float lowest = float.MaxValue, highest = float.MinValue;
        int rows = Mathf.FloorToInt(t.length / Cell + 0.01f) + 1, cols = Mathf.FloorToInt(t.wide / Cell + 0.01f) + 1;
        for (int i = 0; i < rows * cols; i++)
        {
            var p = middle + along * (i / cols * Cell - t.length * 0.5f) + side * (i % cols * Cell - t.wide * 0.5f);
            if (p.x < 0f || p.y < 0f || p.x > r.frontage || p.y > r.depth) return false;
            int c = Of(p);
            if (low[c] || !inside[c] && !body[c]) return false;
            lowest = Mathf.Min(lowest, top[c]);
            highest = Mathf.Max(highest, top[c]);
            if ((p - Flat(Door) - In * InDoor).magnitude < t.offTheDoor || NearAFire(p, t.offTheFire) || laid.Exists(m => On(m, p))) return false;
        }
        return highest - lowest < 0.08f;
    }

    static bool On(Mat m, Vector2 p) => Mathf.Abs(Vector2.Dot(p - m.at, m.along)) < m.length * 0.5f + 0.05f && Mathf.Abs(Vector2.Dot(p - m.at, new Vector2(m.along.y, -m.along.x))) < m.wide * 0.5f + Between;

    bool NearAFire(Vector2 p, float within)
    {
        foreach (var f in Fires()) if ((p - f).magnitude < within) return true;
        return false;
    }

    IEnumerable<Vector2> Fires()
    {
        if (r.fire is { } own) yield return Flat(own);
        foreach (var s in r.storeys)
            if (s.fire is { } f && f.y < Door.y + Upstairs) yield return Flat(f);
    }

    public List<Mat> Mats(int many)
    {
        var laid = new List<Mat>();
        foreach (var rest in r.rests)
            if (rest.lying && rest.at.y < Door.y + Upstairs) laid.Add(new Mat(Flat(rest.at), Flat(rest.Way), 0.7f, 1.8f));
        int had = laid.Count;
        foreach (var t in tries)
            while (laid.Count < had + many && Best(laid, t) is { } next) laid.Add(next);
        return laid.GetRange(had, laid.Count - had);
    }

    Mat? Best(List<Mat> laid, (float wide, float length, float offTheFire, float offTheDoor) t)
    {
        Mat? best = null;
        float most = float.MinValue;
        int cols = Mathf.CeilToInt((r.frontage - 0.5f) / Cell), rows = Mathf.CeilToInt((r.depth - 0.5f) / Cell);
        for (int i = 0; i < cols * rows * 4; i++)
        {
            int k = i % 4;
            var along = k switch { 0 => Vector2.right, 1 => Vector2.up, 2 => new Vector2(0.7071f, 0.7071f), _ => new Vector2(0.7071f, -0.7071f) };
            var at = new Vector2(0.5f + i / 4 / rows * Cell, 0.5f + i / 4 % rows * Cell);
            float score = (at - Flat(Door)).magnitude - (k > 1 ? 1.5f : 0f) + (OffAWall(at, along, t.wide) ? 0f : 0.6f);
            if (score <= most || !FitsAt(at, along, laid, t)) continue;
            most = score;
            best = new Mat(at, Vector2.Dot(Flat(Door) - at, along) < 0f ? -along : along, t.wide, t.length);
        }
        return best;
    }

    bool OffAWall(Vector2 at, Vector2 along, float across)
    {
        var side = new Vector2(along.y, -along.x) * (across * 0.5f + 0.2f);
        return !body[Of(at + side)] && !body[Of(at - side)];
    }

    public List<Vector3> ToTheDoor(Vector3 bed)
    {
        var line = new List<Vector3>();
        var from = Flat(bed);
        if (bed.y > Door.y + Upstairs)
        {
            if (Ladder(bed) is not { } l) return null;
            line.Add(bed);
            line.Add(l.head);
            line.Add(l.foot);
            from = Flat(l.foot);
        }
        var cells = Way(Of(from), Of(Flat(Door) + In * InDoor));
        var way = new List<Vector2> { from };
        foreach (int c in cells) way.Add(At(c));
        way.Add(Flat(Door) + In * InDoor);
        for (int at = line.Count > 0 ? 1 : 0; at < way.Count;)
        {
            line.Add(new Vector3(way[at].x, High(way[at]), way[at].y));
            int next = at + 1;
            for (int k = way.Count - 1; k > next; k--)
                if (Clear(way[at], way[k]))
                {
                    next = k;
                    break;
                }
            at = next;
        }
        line.Add(new Vector3(Door.x, Door.y, Door.z));
        return line;
    }

    (Vector3 foot, Vector3 head)? Ladder(Vector3 bed)
    {
        (Vector3 foot, Vector3 head)? best = null;
        float near = float.MaxValue;
        void Try(Vector3 foot, Vector3 head)
        {
            if (foot.y > head.y) (foot, head) = (head, foot);
            if (foot.y > Door.y + 0.6f || Mathf.Abs(head.y - bed.y) > 1.2f || Vector3.Distance(head, bed) >= near) return;
            near = Vector3.Distance(head, bed);
            best = (foot, head);
        }
        foreach (var (foot, head, _) in r.ladders) Try(foot, head);
        foreach (var c in r.climbs)
            if (c.treads.Count > 1) Try(c.treads[0], c.treads[^1]);
        return best;
    }

    bool Clear(Vector2 a, Vector2 b)
    {
        int n = Mathf.CeilToInt((b - a).magnitude / (Cell * 0.5f));
        for (int k = 1; k < n; k++)
            if (!inside[Of(Vector2.Lerp(a, b, k / (float)n))]) return false;
        return true;
    }

    List<int> Way(int from, int to)
    {
        var least = new float[wide * deep];
        var by = new int[least.Length];
        Array.Fill(least, float.PositiveInfinity);
        Array.Fill(by, -1);
        var open = new WayFinder.Heap();
        least[from] = 0f;
        open.Push(from, 0f);
        while (open.Count > 0)
        {
            int c = open.Pop(out float far);
            if (c == to) break;
            if (far > least[c] + 1e-4f) continue;
            for (int k = 0; k < 9; k++)
            {
                int x = c % wide + k % 3 - 1, z = c / wide + k / 3 - 1;
                if (k == 4 || x < 0 || z < 0 || x >= wide || z >= deep) continue;
                int n = z * wide + x;
                float now = least[c] + (inside[n] ? 1f : Through) * (k % 2 == 0 ? 1.4142f : 1f);
                if (now >= least[n]) continue;
                (least[n], by[n]) = (now, c);
                open.Push(n, now);
            }
        }
        var cells = new List<int>();
        for (int c = to; c >= 0 && c != from; c = by[c]) cells.Insert(0, c);
        return cells;
    }
}
