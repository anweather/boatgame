using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// A person's shape made of fewer triangles (#562), for a crowd farther off: edges fall in on one of their own two points, the cheapest first by how far the surface moves (quadrics), so every point left still has its own bones and its own way of sitting. Where two colours meet and where a cloth ends is held as a line, the head and the hands count for more than their size, and no face is turned over. Farthest off, Afar: a figure of a few faces in the same colours, as wide in the hat and the skirt as the person it stands for.
public static class PersonLess
{
    const double Edge = 6.0, Head = 7.0, Hair = 11.0, Hand = 3.0, Hat = 4.0, Foot = 4.0;
    const int LeastOnAFoot = 14;

    struct Quadric
    {
        double xx, xy, xz, yy, yz, zz, x, y, z, w;

        public static Quadric Plane(Vector3 n, float d, double by) => new() { xx = by * n.x * n.x, xy = by * n.x * n.y, xz = by * n.x * n.z, yy = by * n.y * n.y, yz = by * n.y * n.z, zz = by * n.z * n.z, x = by * n.x * d, y = by * n.y * d, z = by * n.z * d, w = by * d * d };

        public static Quadric operator +(Quadric a, Quadric b) => new() { xx = a.xx + b.xx, xy = a.xy + b.xy, xz = a.xz + b.xz, yy = a.yy + b.yy, yz = a.yz + b.yz, zz = a.zz + b.zz, x = a.x + b.x, y = a.y + b.y, z = a.z + b.z, w = a.w + b.w };

        public double At(Vector3 p) => p.x * (xx * p.x + 2 * (xy * p.y + xz * p.z + x)) + p.y * (yy * p.y + 2 * (yz * p.z + y)) + p.z * (zz * p.z + 2 * z) + w;
    }

    static double Weight(PersonShape s, int face)
    {
        if (s.parts[face] is PersonPiece.Hat or PersonPiece.Band) return Hat;
        if (s.parts[face] == PersonPiece.Hair) return Hair;
        int bone = s.bones[s.corners[face * 3] * 4];
        return FootOf(bone) >= 0 ? Foot : bone is PersonBones.Head or PersonBones.Neck ? Head : bone >= PersonBones.FirstFinger || bone == PersonBones.Hand(0) || bone == PersonBones.Hand(1) ? Hand : 1.0;
    }

    static int FootOf(int bone) => bone == PersonBones.Foot(0) || bone == PersonBones.Toes(0) ? 0 : bone == PersonBones.Foot(1) || bone == PersonBones.Toes(1) ? 1 : -1;

    static int[] Welded(PersonShape s)
    {
        var first = new Dictionary<(int, int, int), int>();
        var to = new int[s.points.Length];
        for (int i = 0; i < to.Length; i++)
        {
            var p = s.points[i];
            var key = (Mathf.RoundToInt(p.x * 4000f), Mathf.RoundToInt(p.y * 4000f), Mathf.RoundToInt(p.z * 4000f));
            if (!first.TryGetValue(key, out to[i])) first[key] = to[i] = i;
        }
        return to;
    }

    public static PersonShape Of(PersonShape s, int most, System.Func<int, bool> stays = null)
    {
        var weld = Welded(s);
        var corners = s.corners.Select(c => weld[c]).ToArray();
        int count = s.points.Length, left = 0;
        var alive = new bool[s.Triangles];
        var round = new List<int>[count];
        var error = new Quadric[count];
        for (int i = 0; i < count; i++) round[i] = new List<int>();
        var beside = new Dictionary<(int, int), List<int>>();
        Vector3 Way(int f) => Vector3.Cross(s.points[corners[f * 3 + 1]] - s.points[corners[f * 3]], s.points[corners[f * 3 + 2]] - s.points[corners[f * 3]]);
        for (int f = 0; f < alive.Length; f++)
        {
            int a = corners[f * 3], b = corners[f * 3 + 1], c = corners[f * 3 + 2];
            if (a == b || b == c || c == a) continue;
            alive[f] = true;
            left++;
            var way = Way(f);
            var n = way.normalized;
            var q = Quadric.Plane(n, -Vector3.Dot(n, s.points[a]), way.magnitude * Weight(s, f));
            for (int k = 0; k < 3; k++)
            {
                int u = corners[f * 3 + k], v = corners[f * 3 + (k + 1) % 3];
                error[u] += q;
                round[u].Add(f);
                var key = (Mathf.Min(u, v), Mathf.Max(u, v));
                if (!beside.TryGetValue(key, out var l)) beside[key] = l = new List<int>();
                l.Add(f);
            }
        }
        foreach (var ((u, v), faces) in beside)
        {
            if (faces.Count == 2 && s.squares[faces[0]] == s.squares[faces[1]]) continue;
            var along = s.points[v] - s.points[u];
            foreach (int f in faces)
            {
                var n = Vector3.Cross(along, Way(f)).normalized;
                var q = Quadric.Plane(n, -Vector3.Dot(n, s.points[u]), along.sqrMagnitude * Edge * Weight(s, f));
                error[u] += q;
                error[v] += q;
            }
        }
        int On(int point) => FootOf(s.bones[point * 4]);
        int Falls(int from, int to)
        {
            int falls = 0;
            foreach (int f in round[from])
                if (alive[f] && (corners[f * 3] == to || corners[f * 3 + 1] == to || corners[f * 3 + 2] == to)) falls++;
            return falls;
        }
        var feet = new int[2];
        for (int f = 0; f < alive.Length; f++)
            if (alive[f] && On(corners[f * 3]) is >= 0 and var side) feet[side]++;
        var stamp = new int[count];
        var due = new SortedSet<(double cost, int from, int to, int a, int b)>();
        void Ask(int u, int v)
        {
            var q = error[u] + error[v];
            double off = 1e-7 * (s.points[u] - s.points[v]).sqrMagnitude;
            due.Add((q.At(s.points[v]) + off, u, v, stamp[u], stamp[v]));
            due.Add((q.At(s.points[u]) + off, v, u, stamp[v], stamp[u]));
        }
        foreach (var (u, v) in beside.Keys) Ask(u, v);
        bool Turns(int from, int to)
        {
            foreach (int f in round[from])
            {
                if (!alive[f] || corners[f * 3] == to || corners[f * 3 + 1] == to || corners[f * 3 + 2] == to) continue;
                var was = Way(f);
                Vector3 P(int k) => s.points[corners[f * 3 + k] == from ? to : corners[f * 3 + k]];
                var now = Vector3.Cross(P(1) - P(0), P(2) - P(0));
                if (Vector3.Dot(was.normalized, now.normalized) < 0.15f || now.magnitude < 1e-7f) return true;
            }
            return false;
        }
        while (left > most && due.Count > 0)
        {
            var next = due.Min;
            due.Remove(next);
            var (_, from, to, a, b) = next;
            if (stamp[from] != a || stamp[to] != b || stays != null && stays(from) || Turns(from, to)) continue;
            if (On(from) is >= 0 and var foot)
            {
                int falls = Falls(from, to);
                if (On(to) != foot || feet[foot] - falls < LeastOnAFoot) continue;
                feet[foot] -= falls;
            }
            foreach (int f in round[from])
            {
                if (!alive[f]) continue;
                bool falls = false;
                for (int k = 0; k < 3; k++) falls |= corners[f * 3 + k] == to;
                if (falls)
                {
                    alive[f] = false;
                    left--;
                    continue;
                }
                for (int k = 0; k < 3; k++)
                    if (corners[f * 3 + k] == from) corners[f * 3 + k] = to;
                round[to].Add(f);
            }
            round[from].Clear();
            round[to].RemoveAll(f => !alive[f]);
            error[to] += error[from];
            stamp[from] = -1;
            stamp[to]++;
            foreach (int near in round[to].SelectMany(f => new[] { corners[f * 3], corners[f * 3 + 1], corners[f * 3 + 2] }).Distinct().Where(o => o != to).ToArray()) Ask(to, near);
        }
        return Kept(s, corners, alive);
    }

    static PersonShape Kept(PersonShape s, int[] corners, bool[] alive)
    {
        var number = new Dictionary<int, int>();
        var from = new List<int>();
        var faces = Enumerable.Range(0, alive.Length).Where(f => alive[f]).ToArray();
        var made = new List<int>();
        foreach (int f in faces)
            for (int k = f * 3; k < f * 3 + 3; k++)
            {
                if (!number.TryGetValue(corners[k], out int at))
                {
                    number[corners[k]] = at = from.Count;
                    from.Add(corners[k]);
                }
                made.Add(at);
            }
        var moved = new Vector3[s.points.Length];
        s.Moved(moved, PersonShape.Seated, 1f);
        byte[] Four(byte[] of) => from.SelectMany(i => new[] { of[i * 4], of[i * 4 + 1], of[i * 4 + 2], of[i * 4 + 3] }).ToArray();
        return new PersonShape(s.name, from.Select(i => s.points[i]).ToArray(), Four(s.bones), Four(s.weights), made.ToArray(), faces.Select(f => s.planes[f]).ToArray(), faces.Select(f => s.colours[f]).ToArray(), faces.Select(f => s.parts[f]).ToArray(), from.Select(i => moved[i]).ToArray()).With(s, number);
    }

    static PersonShape With(this PersonShape less, PersonShape s, Dictionary<int, int> number)
    {
        foreach (var (title, (of, by)) in s.shapes)
        {
            if (title == PersonShape.Seated) continue;
            var kept = Enumerable.Range(0, of.Length).Where(i => number.ContainsKey(of[i])).ToArray();
            less.shapes[title] = (kept.Select(i => number[of[i]]).ToArray(), kept.Select(i => by[i]).ToArray());
        }
        return less;
    }

    public static PersonShape Near(PersonShape s, PersonFrame frame, int most)
    {
        float eyes = frame.EyeAt.y, brow = 0.05f * frame.share;
        bool Brow(int f) => s.parts[f] == PersonPiece.Hair && Enumerable.Range(f * 3, 3).All(c => s.points[s.corners[c]] is var p && Mathf.Abs(p.y - eyes) < brow && p.z > frame.EyeAt.z - brow);
        var face = s.shapes.Where(m => m.Key != PersonShape.Seated).SelectMany(m => m.Value.of).ToHashSet();
        for (int f = 0; f < s.Triangles; f++)
            if (s.parts[f] == PersonPiece.Iris || Brow(f) || s.parts[f] == PersonPiece.Skin && Enumerable.Range(f * 3, 3).All(c => s.bones[s.corners[c] * 4] == PersonBones.Head)) face.UnionWith(Enumerable.Range(f * 3, 3).Select(c => s.corners[c]));
        return Of(s, most, face.Contains);
    }

    static (Color32 colour, PersonPiece part) Most(PersonShape s, System.Func<PersonPiece, Vector3, bool> of, (Color32, PersonPiece) otherwise, bool above = false)
    {
        var sums = new Dictionary<int, float>();
        for (int f = 0; f < s.Triangles; f++)
        {
            Vector3 a = s.points[s.corners[f * 3]], b = s.points[s.corners[f * 3 + 1]], c = s.points[s.corners[f * 3 + 2]];
            if (!of(s.parts[f], (a + b + c) / 3f)) continue;
            var way = Vector3.Cross(b - a, c - a);
            if (above && way.y <= 0f) continue;
            sums.TryGetValue(s.squares[f], out float was);
            sums[s.squares[f]] = was + way.magnitude;
        }
        return sums.Count == 0 ? otherwise : s.painted[sums.OrderByDescending(p => p.Value).ThenBy(p => p.Key).First().Key];
    }

    public static PersonShape Afar(PersonShape s, PersonFrame frame, bool loaded)
    {
        float hip = frame.joints[PersonBones.Thigh(0)].y, knee = frame.joints[PersonBones.Shin(0)].y, neck = frame.joints[PersonBones.Neck].y, crown = frame.markAt[(int)BodyMark.Crown].y + frame.joints[PersonBones.Head].y, arm = Mathf.Abs(frame.joints[PersonBones.UpperArm(0)].x);
        bool Body(Vector3 p) => Mathf.Abs(p.x) < arm * 1.15f;
        float Wide(float from, float to, float least) => Mathf.Max(least, s.points.Where(p => p.y > from && p.y < to && Body(p)).Select(p => new Vector2(p.x, p.z * 1.1f).magnitude).DefaultIfEmpty(0f).OrderBy(r => r).ToArray() is var all ? all[(int)(all.Length * 0.8f)] : 0f);
        var skin = Most(s, (part, _) => part == PersonPiece.Skin, (new Color32(150, 105, 75, 255), PersonPiece.Skin));
        var top = Most(s, (part, p) => p.y > hip * 1.12f && p.y < neck && part != PersonPiece.Skin && part != PersonPiece.Hair, skin);
        var low = Most(s, (part, p) => p.y > knee && p.y < hip && part != PersonPiece.Skin, top);
        var shin = Most(s, (part, p) => p.y < knee * 0.85f && p.y > knee * 0.2f, skin);
        var hair = Most(s, (part, _) => part == PersonPiece.Hair, skin);
        var hat = loaded ? hair : Most(s, (part, _) => part == PersonPiece.Hat, hair, true);
        bool Head(int i) => s.bones[i * 4] == PersonBones.Head && (!loaded || s.points[i].y < crown + 0.02f);
        var points = new List<Vector3>();
        var on = new List<(int, int)>();
        var corners = new List<int>();
        var planes = new List<int>();
        var colours = new List<Color32>();
        var parts = new List<PersonPiece>();
        void Ring(float high, float round, float deep, int a, int b)
        {
            for (int i = 0; i < 4; i++)
            {
                float w = Mathf.PI * (0.5f * i + 0.25f);
                points.Add(new Vector3(Mathf.Cos(w) * round, high, Mathf.Sin(w) * round * deep));
                on.Add((a, b));
            }
        }
        void Face(int a, int b, int c, int plane, (Color32 colour, PersonPiece part) look)
        {
            corners.AddRange(new[] { a, c, b });
            planes.Add(plane);
            colours.Add(look.colour);
            parts.Add(look.part);
        }
        void Sides(int from, int to, (Color32, PersonPiece) look)
        {
            for (int i = 0; i < 4; i++)
            {
                int j = (i + 1) % 4;
                Face(from + i, from + j, to + j, i, look);
                Face(from + i, to + j, to + i, i, look);
            }
        }
        int l = PersonBones.Shin(0), r = PersonBones.Shin(1);
        float shins = Wide(knee * 0.3f, knee * 0.8f, 0.09f), hem = Wide(knee, hip * 0.9f, 0.12f), waist = Wide(hip, hip * 1.15f, 0.12f), chest = Wide(hip * 1.35f, neck * 0.96f, 0.13f);
        Ring(0f, shins * 0.8f, 0.7f, l, r);
        Ring(knee * 0.95f, hem, 0.8f, l, r);
        Ring(hip * 1.05f, waist, 0.75f, PersonBones.Hips, PersonBones.Spine);
        Ring(Mathf.Lerp(hip, neck, 0.8f), chest * 1.15f, 0.7f, PersonBones.UpperChest, PersonBones.UpperChest);
        Ring(neck, 0.05f * frame.share, 1f, PersonBones.UpperChest, PersonBones.Neck);
        Sides(0, 4, shin);
        Sides(4, 8, low);
        Sides(8, 12, top);
        Sides(12, 16, top);
        var middle = frame.EyeAt;
        float big = crown - middle.y, brim = s.points.Where((_, i) => Head(i)).Select(p => new Vector2(p.x, p.z).magnitude).DefaultIfEmpty(0.1f).Max();
        int head = points.Count;
        Ring(middle.y - big * 0.8f, big * 0.55f, 1f, PersonBones.Head, PersonBones.Head);
        Ring(middle.y + big * 0.3f, big * 0.85f, 1f, PersonBones.Head, PersonBones.Head);
        Sides(head, head + 4, skin);
        int cap = points.Count;
        Ring(middle.y + big * 0.3f, Mathf.Clamp(brim, big * 0.95f, 0.34f), 1f, PersonBones.Head, PersonBones.Head);
        points.Add(new Vector3(0f, Mathf.Max(crown, s.points.Where((_, i) => Head(i)).Max(p => p.y)), 0f));
        on.Add((PersonBones.Head, PersonBones.Head));
        for (int i = 0; i < 4; i++) Face(cap + 4, cap + i, cap + (i + 1) % 4, 30 + i, hat);
        var bones = on.SelectMany(b => new[] { (byte)b.Item1, (byte)b.Item2, (byte)0, (byte)0 }).ToArray();
        var weights = on.SelectMany(b => b.Item1 == b.Item2 ? new byte[] { 255, 0, 0, 0 } : new byte[] { 128, 127, 0, 0 }).ToArray();
        return new PersonShape(s.name, points.ToArray(), bones, weights, corners.ToArray(), planes.ToArray(), colours.ToArray(), parts.ToArray(), new Vector3[points.Count]);
    }
}
