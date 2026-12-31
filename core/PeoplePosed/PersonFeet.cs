using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The feet of a figure made again in one plain form (#578): the figure's own were thinned from a finely made foot, and what was left of toes and of a boot's nose stood out in points like claws. Here a boot is a last with a round heel, a waist, a wide ball and a round nose, a sole under it a shade darker, and a slope up to the ankle; a bare foot is the same, lower and slimmer, its sandal kept. As long and as wide as the foot it takes the place of, on the same bones, its shin and all else as they were.
public static class PersonFeet
{
    static readonly (float along, float side)[] outline = { (1f, 0f), (0.95f, 0.52f), (0.8f, 0.93f), (0.64f, 1f), (0.36f, 0.74f), (0.08f, 0.68f), (0f, 0.3f) };

    static readonly (float along, float side)[] plain = { (1f, 0.3f), (0.78f, 0.97f), (0.36f, 0.76f), (0.02f, 0.55f) };

    public static PersonShape Mend(PersonShape s, PersonFrame frame, bool near)
    {
        var on = Enumerable.Range(0, s.points.Length).Select(i => Enumerable.Range(i * 4, 4).OrderByDescending(k => s.weights[k]).Select(k => (int)s.bones[k]).First()).ToArray();
        var points = s.points.ToList();
        var bones = s.bones.ToList();
        var weights = s.weights.ToList();
        var gone = new HashSet<int>();
        var corners = new List<int>();
        var planes = new List<int>();
        var colours = new List<Color32>();
        var parts = new List<PersonPiece>();
        int plane = s.planes.Max() + 1;
        float k = frame.share;
        for (int side = 0; side < 2; side++)
        {
            int foot = PersonBones.Foot(side), toes = PersonBones.Toes(side);
            Vector3 ankle = frame.joints[foot], ball = frame.joints[toes];
            float cut = ankle.y * 1.12f;
            var mine = Enumerable.Range(0, s.Triangles).Where(f => Enumerable.Range(f * 3, 3).All(c => on[s.corners[c]] is var b && (b == foot || b == toes || b == PersonBones.Shin(side) && s.points[s.corners[c]].y < cut)) && Enumerable.Range(f * 3, 3).Min(c => s.points[s.corners[c]].y) < cut * 0.86f).ToArray();
            if (mine.Length == 0) continue;
            float Area(int f) => Vector3.Cross(s.points[s.corners[f * 3 + 1]] - s.points[s.corners[f * 3]], s.points[s.corners[f * 3 + 2]] - s.points[s.corners[f * 3]]).magnitude;
            float skin = mine.Where(f => s.parts[f] == PersonPiece.Skin).Sum(Area), all = mine.Sum(Area);
            bool bare = skin > all * 0.18f;
            if (bare && near) continue;
            var old = mine.Where(f => !bare || s.parts[f] == PersonPiece.Skin).ToArray();
            var at = old.SelectMany(f => Enumerable.Range(f * 3, 3)).Select(c => s.points[s.corners[c]]).Where(p => p.y < cut).ToArray();
            var way = new Vector3(ball.x - ankle.x, 0f, ball.z - ankle.z).normalized;
            var across = new Vector3(way.z, 0f, -way.x);
            float Along(Vector3 p) => Vector3.Dot(p - ankle, way);
            float Side(Vector3 p) => Vector3.Dot(p - ankle, across);
            float heel = at.Min(Along), nose = at.Max(Along), left = at.Min(Side), right = at.Max(Side), ground = at.Min(p => p.y), wide = (right - left) * 0.5f * (bare ? 0.94f : 0.9f), middle = (left + right) * 0.5f;
            if (!bare) nose -= 0.006f * k;
            var rim = Enumerable.Range(0, s.points.Length).Where(i => (on[i] == foot || on[i] == PersonBones.Shin(side)) && Mathf.Abs(s.points[i].y - cut) < 0.035f * k && s.points[i].x * ankle.x > 0f).Select(i => s.points[i]).ToArray();
            float back = rim.Length > 3 ? rim.Min(Along) : -0.04f * k, front = rim.Length > 3 ? rim.Max(Along) : 0.05f * k, thick = rim.Length > 3 ? (rim.Max(Side) - rim.Min(Side)) * 0.5f : 0.04f * k, off = rim.Length > 3 ? (rim.Max(Side) + rim.Min(Side)) * 0.5f : 0f;
            foreach (int f in old) gone.Add(f);
            var by = near ? outline : plain;
            var loop = by.Select((o, n) => (o.along, o.side)).Concat(by.Reverse().Where(o => near ? o.side != 0f : true).Select(o => (o.along, -o.side))).ToArray();
            int round = loop.Length, first = points.Count;
            float sole = bare ? 0f : 0.017f * k, top = cut - ground;
            var rows = near
                ? new[] { (0f, 1f, 1f, 0f), (sole, 1f, 1f, 0f), (sole + 0.004f * k, 0.965f, 0.93f, 0f), (top * 0.46f, 0.93f, 0.9f, 0.06f), (top * 0.68f, 0.72f, 0.8f, 0.4f), (top + 0.01f * k, 0f, 0f, 1f) }
                : new[] { (0f, 1f, 1f, 0f), (top * 0.4f, 0.94f, 0.92f, 0.04f), (top + 0.01f * k, 0f, 0f, 1f) };
            foreach (var (high, length, width, leg) in rows)
                foreach (var (a, w) in loop)
                {
                    float u = Mathf.Lerp(heel, nose, a * Mathf.Lerp(1f, length, a)), v = middle + w * wide * width, ru = Mathf.Lerp(back, front, a), rv = off + Mathf.Sign(w) * Mathf.Min(1f, Mathf.Abs(w) * 1.25f) * thick * 0.96f;
                    if (w == 0f) rv = off;
                    var p = new Vector3(ankle.x, ground + high, ankle.z) + way * Mathf.Lerp(u, ru, leg) + across * Mathf.Lerp(v, rv, leg);
                    points.Add(p);
                    float share = leg >= 1f ? 0.35f : Mathf.Clamp01((Along(p) - Along(ball) * 0.86f) / (0.05f * k)) * (1f - leg);
                    byte b = (byte)Mathf.RoundToInt(share * 255f);
                    bones.AddRange(new byte[] { (byte)foot, (byte)(leg >= 1f ? PersonBones.Shin(side) : toes), 0, 0 });
                    weights.AddRange(new byte[] { (byte)(255 - b), b, 0, 0 });
                }
            var (colour, part) = old.GroupBy(f => s.squares[f]).OrderByDescending(g => g.Sum(Area)).Select(g => s.painted[g.Key]).First();
            Color32 Dark(float share) => new((byte)(colour.r * share), (byte)(colour.g * share), (byte)(colour.b * share), 255);
            bool turned = Vector3.Cross(way, across).y > 0f;
            void Face(int a, int b, int c, Color32 of)
            {
                corners.AddRange(turned ? new[] { a, c, b } : new[] { a, b, c });
                planes.Add(plane);
                colours.Add(of);
                parts.Add(part);
            }
            for (int r = 0; r + 1 < rows.Length; r++)
                for (int n = 0; n < round; n++, plane++)
                {
                    int a = first + r * round + n, b = first + r * round + (n + 1) % round, c = b + round, d = a + round;
                    var of = near && !bare && r == 0 ? Dark(0.62f) : colour;
                    Face(a, c, b, of);
                    Face(a, d, c, of);
                }
            for (int n = 1; n + 1 < round; n++) Face(first, first + n, first + n + 1, bare ? colour : Dark(0.55f));
            plane++;
        }
        if (gone.Count == 0) return s;
        var kept = Enumerable.Range(0, s.Triangles).Where(f => !gone.Contains(f)).ToArray();
        var seated = new Vector3[points.Count];
        s.Moved(seated, PersonShape.Seated, 1f);
        return new PersonShape(s.name, points.ToArray(), bones.ToArray(), weights.ToArray(), kept.SelectMany(f => s.corners.Skip(f * 3).Take(3)).Concat(corners).ToArray(), kept.Select(f => s.planes[f]).Concat(planes).ToArray(), kept.Select(f => s.colours[f]).Concat(colours).ToArray(), kept.Select(f => s.parts[f]).Concat(parts).ToArray(), seated);
    }
}
