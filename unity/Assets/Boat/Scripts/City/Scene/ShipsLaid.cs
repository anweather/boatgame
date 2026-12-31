using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// A city of ships' bodies (ShipsMade, #1794) worked into what is drawn and stood on, off the main thread: each body in its own frame, whole near by with its rooms only from close to, plain further off, and its solid as the villages have theirs (her sides with the doors and gangways cut in them, nothing a hand's breadth thick, no rope or cloth; on a hulk grown over the turf), so that a body can be moved and everything of it goes along; the panes of her lanterns and ports apart, for they shine at night; the ships are seen plain as far as a city's houses are, the decks and what hangs between not so far. Beside them what the rest of the city asks: the ships as buildings laid, with their doors and rooms (CityBlocks.kits, drawn here and not there), what feet stand on, and the lamps and posts.
public sealed class ShipsLaid
{
    public const float RoomsTo = 16f, ShipWholeTo = 60f, ThingWholeTo = 90f, ThingsTo = StandIns.CityPlain, ShipsTo = StandIns.CityBlockTo, Lift = 0.02f, HighLamp = 3f, GlowOver = 0.012f, FeltFrom = 0.4f, BoxedUnder = 0.9f;

    public sealed class Levels
    {
        public ShipBody body;
        public readonly KitMesh.Skin lit = new(CityLooks.Window);
        public readonly KitMesh rooms = new(), whole = new() { leavesApart = true }, plain = new() { plain = true, plainBones = true, leavesWithin = true, leavesApart = true };
        public Vector3[] solid;
        public int[] solidTriangles;
        public Vector3 lo, hi;

        public bool Ship => body.kind is ShipBodyKind.Ship or ShipBodyKind.Dock;
        public float WholeTo => Ship ? ShipWholeTo : ThingWholeTo;
        public float PlainTo => Ship ? ShipsTo : ThingsTo;
        public Vector3 Middle => body.at + body.turn * ((lo + hi) * 0.5f);
    }

    public readonly ShipsMade made;
    public readonly List<Levels> bodies = new();

    public ShipsLaid(ShipsMade made, bool grained)
    {
        this.made = made;
        var laid = new Levels[made.bodies.Count];
        LowWork.For(0, laid.Length, k => laid[k] = Worked(made.bodies[k], grained, made));
        bodies.AddRange(laid);
    }

    static Levels Worked(ShipBody b, bool grained, ShipsMade made)
    {
        var l = new Levels { body = b };
        Solid(l, made.met);
        if (made.stepped(b, l.solid, l.solidTriangles)) Solid(l, made.met);
        foreach (var q in b.parts)
        {
            l.whole.Add(q.recipe, q.corner, q.turn, q.mirrored);
            l.plain.Add(q.recipe, q.corner, q.turn, q.mirrored);
        }
        for (int i = l.whole.skins.Count - 1; i >= 0; i--)
        {
            if (!l.whole.skins[i].look.EndsWith(KitMesh.Indoors)) continue;
            l.rooms.skins.Add(l.whole.skins[i]);
            l.whole.skins.RemoveAt(i);
        }
        if (grained)
        {
            KitGrain.LaidAll(l.whole);
            KitGrain.LaidAll(l.rooms);
        }
        foreach (var s in l.whole.skins)
        {
            if (s.look != made.glows) continue;
            int first = l.lit.vertices.Count;
            for (int i = 0; i < s.vertices.Count; i++)
            {
                l.lit.vertices.Add(s.vertices[i] + s.normals[i] * GlowOver);
                l.lit.normals.Add(s.normals[i]);
            }
            foreach (int t in s.triangles) l.lit.triangles.Add(first + t);
        }
        (l.lo, l.hi) = (Vector3.one * float.MaxValue, Vector3.one * float.MinValue);
        foreach (var s in l.whole.skins)
            foreach (var v in s.vertices) (l.lo, l.hi) = (Vector3.Min(l.lo, v), Vector3.Max(l.hi, v));
        return l;
    }

    static void Solid(Levels l, System.Func<string, bool> met)
    {
        IEnumerable<KitMesh.Skin> As(KitLevel level, System.Func<string, bool> of) => KitMesh.LaidAs(level, () =>
        {
            var m = KitMesh.Made();
            m.leavesApart = true;
            foreach (var q in l.body.parts) m.Add(q.recipe, q.corner, q.turn, q.mirrored);
            return m;
        }).skins.Where(s => of(KitMesh.Outdoors(s.look)));
        var skins = As(TownMade.SolidGrown, met);
        if (l.body.GrownOver) skins = skins.Concat(As(TownMade.Solid, look => look == CityLooks.Grass));
        var at = new Dictionary<(int, int, int), int>();
        var corners = new List<Vector3>();
        var triangles = new List<int>();
        foreach (var s in skins)
        {
            var of = new int[s.vertices.Count];
            for (int i = 0; i < of.Length; i++)
            {
                var p = s.vertices[i];
                var key = (Mathf.RoundToInt(p.x / TownMade.Foothold), Mathf.RoundToInt(p.y / TownMade.Foothold), Mathf.RoundToInt(p.z / TownMade.Foothold));
                if (at.TryGetValue(key, out of[i])) continue;
                at[key] = of[i] = corners.Count;
                corners.Add(p);
            }
            for (int t = 0; t + 2 < s.triangles.Count; t += 3)
            {
                int a = of[s.triangles[t]], b = of[s.triangles[t + 1]], c = of[s.triangles[t + 2]];
                if (a == b || b == c || c == a) continue;
                triangles.Add(a);
                triangles.Add(b);
                triangles.Add(c);
            }
        }
        (l.solid, l.solidTriangles) = Felt(corners, triangles);
    }

    static (Vector3[] corners, int[] triangles) Felt(List<Vector3> corners, List<int> triangles)
    {
        var of = Pieces(corners.Count, triangles);
        var pieces = new Dictionary<int, (Vector3 lo, Vector3 hi, int triangles)>();
        for (int i = 0; i < corners.Count; i++) pieces[of[i]] = pieces.TryGetValue(of[i], out var p) ? (Vector3.Min(p.lo, corners[i]), Vector3.Max(p.hi, corners[i]), 0) : (corners[i], corners[i], 0);
        for (int t = 0; t < triangles.Count; t += 3) pieces[of[triangles[t]]] = (pieces[of[triangles[t]]].lo, pieces[of[triangles[t]]].hi, pieces[of[triangles[t]]].triangles + 1);
        var kept = new List<Vector3>();
        var its = new List<int>();
        var place = new int[corners.Count];
        for (int i = 0; i < corners.Count; i++)
        {
            var (lo, hi, sides) = pieces[of[i]];
            float across = Mathf.Max(hi.x - lo.x, hi.y - lo.y, hi.z - lo.z);
            bool boxed = across < BoxedUnder && sides > Box.Length / 3;
            if (boxed && across >= FeltFrom && i == of[i]) Boxed(kept, its, lo, hi);
            place[i] = boxed || across < FeltFrom ? -1 : kept.Count;
            if (place[i] >= 0) kept.Add(corners[i]);
        }
        foreach (int c in triangles)
            if (place[c] >= 0) its.Add(place[c]);
        return (kept.ToArray(), its.ToArray());
    }

    static readonly int[] Box = { 0, 2, 1, 1, 2, 3, 4, 5, 6, 5, 7, 6, 0, 1, 4, 1, 5, 4, 2, 6, 3, 3, 6, 7, 0, 4, 2, 2, 4, 6, 1, 3, 5, 3, 7, 5 };

    static void Boxed(List<Vector3> corners, List<int> triangles, Vector3 lo, Vector3 hi)
    {
        int first = corners.Count;
        for (int k = 0; k < 8; k++) corners.Add(new Vector3((k & 1) == 0 ? lo.x : hi.x, (k & 2) == 0 ? lo.y : hi.y, (k & 4) == 0 ? lo.z : hi.z));
        foreach (int c in Box) triangles.Add(first + c);
    }

    static int[] Pieces(int count, List<int> triangles)
    {
        var up = new int[count];
        for (int i = 0; i < count; i++) up[i] = i;
        int Top(int i)
        {
            while (up[i] != i) i = up[i] = up[up[i]];
            return i;
        }
        for (int t = 0; t < triangles.Count; t += 3)
        {
            int a = Top(triangles[t]);
            up[Top(triangles[t + 1])] = a;
            up[Top(triangles[t + 2])] = a;
        }
        for (int i = 0; i < count; i++) up[i] = Top(i);
        return up;
    }

    public void LetMakingGo()
    {
        foreach (var b in made.bodies)
            foreach (var part in b.parts) part.recipe.LetGrownGo();
    }

    public float Off(Vector2 p)
    {
        float best = float.MaxValue;
        foreach (var l in bodies)
        {
            var d = Quaternion.Inverse(l.body.turn) * new Vector3(p.x - l.body.at.x, 0f, p.y - l.body.at.z);
            float x = Mathf.Max(l.lo.x - d.x, d.x - l.hi.x), z = Mathf.Max(l.lo.z - d.z, d.z - l.hi.z);
            best = Mathf.Min(best, new Vector2(Mathf.Max(0f, x), Mathf.Max(0f, z)).magnitude);
            if (best <= 0f) return 0f;
        }
        return best;
    }

    public void As(CityBlocks blocks, CityUnderfoot underfoot)
    {
        foreach (var d in made.walked) underfoot.Add(d.from, d.to, d.half, d.up + Lift, d.upTo + Lift);
        foreach (var b in made.bodies)
        {
            if (b.plot == null) continue;
            var q = b.parts[0];
            Vector3 corner = b.at + b.turn * q.corner;
            var turn = b.turn * q.turn;
            blocks.apart.Add(q.recipe);
            blocks.kits.Add(new CityBlocks.Laid(q.recipe, corner, turn, q.mirrored, b.plot));
            foreach (var r in q.recipe.rooms)
            {
                if (!r.walled || r.lo.y > 0.6f) continue;
                Vector2 At(float x, float z) => KitOnGround.Placed(q.recipe, corner, b.plot.front, q.mirrored, x, z);
                float mid = (r.lo.x + r.hi.x) * 0.5f;
                Vector2 near = At(mid, r.lo.z), end = At(mid, r.hi.z);
                blocks.floors.Add((b.plot.Building, (near + end) * 0.5f, b.plot.front, r.hi.x - r.lo.x, r.hi.z - r.lo.z));
                underfoot.Add(near, end, (r.hi.x - r.lo.x) * 0.5f, corner.y + r.lo.y);
            }
        }
    }
}
