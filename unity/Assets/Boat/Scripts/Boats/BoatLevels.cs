using System.Collections.Generic;
using UnityEngine;

// A boat's stand-ins as numbers (F48, D53, docs/design/lod-standins.md S3): the lines in metres a boat is drawn whole (to WholeTo), plain (to PlainTo) and as its block (to BlockTo, the shown island's line), past which the far field draws the block to the horizon or the haze (FarShapes.Thing); and the two cheaper shapes made from the boat's own parts, faceted, each corner carrying a paint (an index into the stand-ins' palette). The hull from its plan (HullPlan.Shell), its sides raised to the ship's castles and rails (ShipParts.SideTop) and its deck set down inside them, its ends shut; the ship's masts, yards, furled sails, bowsprit, nest, flags and walls from her parts list (ShipParts.All) as boxes, round ones squared and a part made of many (a wall's boards, the nest's rim) one box; the block the same hull coarser with no deck inside, a box a mast (its round lengths) and a box a mast's furled sails; a sail drawn from both sides lit as if facing up, since the cloth's own shader lets the sun through it. BoatStandIns adds the sails and the other boats' parts as drawn and makes the meshes; BoatLevelsTests (core) hold the budgets: the ship plain at most PlainMost triangles, her block at most BlockMost.
public static class BoatLevels
{
    public const float WholeTo = 150f, PlainTo = 600f, BlockTo = 2500f, FadeSeconds = 0.5f;
    public const float LeastShare = 1e-5f, MostShare = 0.99f;
    public const int PlainMost = 3000, BlockMost = 200;
    public const int PlainStations = 16, PlainSection = 3, BlockStations = 6, BlockSection = 2;
    public const float OpenDeckDown = 0.35f, Flat = 1e-6f;

    public sealed class Shape
    {
        public readonly List<Vector3> vertices = new List<Vector3>();
        public readonly List<Vector3> normals = new List<Vector3>();
        public readonly List<int> paints = new List<int>();
        public readonly List<int> triangles = new List<int>();
        public int Triangles => triangles.Count / 3;

        public void Clear()
        {
            vertices.Clear();
            normals.Clear();
            paints.Clear();
            triangles.Clear();
        }

        public void Triangle(Vector3 a, Vector3 b, Vector3 c, int paint) => Triangle(a, b, c, paint, Vector3.zero);

        public void Triangle(Vector3 a, Vector3 b, Vector3 c, int paint, Vector3 lit)
        {
            var n = Vector3.Cross(b - a, c - a);
            if (n.sqrMagnitude < Flat) return;
            n = lit.sqrMagnitude > 0f ? lit : n.normalized;
            int i = vertices.Count;
            vertices.Add(a); vertices.Add(b); vertices.Add(c);
            normals.Add(n); normals.Add(n); normals.Add(n);
            paints.Add(paint); paints.Add(paint); paints.Add(paint);
            triangles.Add(i); triangles.Add(i + 1); triangles.Add(i + 2);
        }

        public void Facing(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 outward, int paint)
        {
            if (Vector3.Dot(Vector3.Cross(b - a, c - a) + Vector3.Cross(c - a, d - a), outward) < 0f) (b, d) = (d, b);
            Triangle(a, b, c, paint);
            Triangle(a, c, d, paint);
        }

        public void BothSides(Vector3 a, Vector3 b, Vector3 c, Vector3 d, int paint, Vector3 lit)
        {
            Triangle(a, b, c, paint, lit);
            Triangle(a, c, d, paint, lit);
            Triangle(a, c, b, paint, lit);
            Triangle(a, d, c, paint, lit);
        }

        public void Box(Vector3 at, Quaternion turn, Vector3 size, int paint)
        {
            var r = turn * Vector3.right * (size.x * 0.5f);
            var u = turn * Vector3.up * (size.y * 0.5f);
            var f = turn * Vector3.forward * (size.z * 0.5f);
            Side(at + r, u, f, r, paint);
            Side(at - r, u, f, -r, paint);
            Side(at + u, r, f, u, paint);
            Side(at - u, r, f, -u, paint);
            Side(at + f, r, u, f, paint);
            Side(at - f, r, u, -f, paint);
        }

        void Side(Vector3 middle, Vector3 a, Vector3 b, Vector3 outward, int paint) =>
            Facing(middle - a - b, middle + a - b, middle + a + b, middle - a + b, outward, paint);

        public void Bounds(Vector3 min, Vector3 max, int paint) => Box((min + max) * 0.5f, Quaternion.identity, max - min, paint);
    }

    public static float Share(float size, float metres, float fieldOfView, float bias) =>
        Mathf.Clamp(size * bias / (Mathf.Max(metres, 0.01f) * 2f * Mathf.Tan(fieldOfView * 0.5f * Mathf.Deg2Rad)), LeastShare, MostShare);

    public static float Metres(float size, float share, float fieldOfView, float bias) =>
        size * bias / (Mathf.Max(share, 1e-9f) * 2f * Mathf.Tan(fieldOfView * 0.5f * Mathf.Deg2Rad));

    public static float SailHigh(BoatDesign d) => Mathf.Sqrt(d.sailArea / Mathf.Max(1, d.masts)) * (d.squareSail ? 1f : 1.25f);

    public struct Paints
    {
        public int hull, wet, deck;
        public float waterline;
    }

    public static void Hull(Shape s, BoatDesign d, int stations, int section, System.Func<float, float> top, System.Func<float, float> deck, Paints paint, Vector3 at, Quaternion turn)
    {
        var (shell, _) = HullPlan.Shell(d, stations, section);
        int ring = section * 2 + 1;
        var rings = new Vector3[stations + 1][];
        var decks = new float[stations + 1];
        for (int st = 0; st <= stations; st++)
        {
            var port = shell[st * ring];
            var starboard = shell[st * ring + ring - 1];
            float z = port.z, gunwale = port.y;
            float up = top != null ? Mathf.Max(top(z), gunwale) : gunwale;
            decks[st] = deck != null ? Mathf.Min(deck(z), up) : up;
            var r = new Vector3[ring + 2];
            r[0] = new Vector3(port.x, up, z);
            for (int j = 0; j < ring; j++) r[j + 1] = shell[st * ring + j];
            r[ring + 1] = new Vector3(starboard.x, up, z);
            rings[st] = r;
        }
        Vector3 Put(Vector3 p) => at + turn * p;
        int Painted(float y) => y < paint.waterline ? paint.wet : paint.hull;
        for (int st = 0; st < stations; st++)
        {
            Vector3[] a = rings[st], b = rings[st + 1];
            float low = float.MaxValue;
            foreach (var p in a) low = Mathf.Min(low, p.y);
            float axis = (a[0].y + low) * 0.5f;
            for (int k = 0; k + 1 < a.Length; k++)
            {
                var mid = (a[k] + a[k + 1] + b[k] + b[k + 1]) * 0.25f;
                bool side = k == 0 || k == a.Length - 2;
                var outward = side ? new Vector3(mid.x, 0f, 0f) : new Vector3(mid.x, mid.y - axis, 0f);
                s.Facing(Put(a[k]), Put(a[k + 1]), Put(b[k + 1]), Put(b[k]), turn * outward, Painted(mid.y));
            }
            float da = decks[st], db = decks[st + 1];
            Vector3 pa = a[0], pb = b[0], sa = a[a.Length - 1], sb = b[b.Length - 1];
            if (pa.y - da > 0.05f || pb.y - db > 0.05f)
            {
                s.Facing(Put(pa), Put(new Vector3(pa.x, da, pa.z)), Put(new Vector3(pb.x, db, pb.z)), Put(pb), turn * Vector3.right, paint.hull);
                s.Facing(Put(sa), Put(new Vector3(sa.x, da, sa.z)), Put(new Vector3(sb.x, db, sb.z)), Put(sb), turn * Vector3.left, paint.hull);
            }
            s.Facing(Put(new Vector3(pa.x, da, pa.z)), Put(new Vector3(sa.x, da, sa.z)), Put(new Vector3(sb.x, db, sb.z)), Put(new Vector3(pb.x, db, pb.z)), turn * Vector3.up, paint.deck);
        }
        End(s, rings[0], -1f, Put, turn, paint.hull);
        End(s, rings[stations], 1f, Put, turn, paint.hull);
    }

    static void End(Shape s, Vector3[] r, float way, System.Func<Vector3, Vector3> put, Quaternion turn, int paint)
    {
        var centre = Vector3.zero;
        foreach (var p in r) centre += p;
        centre /= r.Length;
        var outward = turn * new Vector3(0f, 0f, way);
        for (int k = 0; k < r.Length; k++)
        {
            Vector3 a = put(centre), b = put(r[k]), c = put(r[(k + 1) % r.Length]);
            if (Vector3.Dot(Vector3.Cross(b - a, c - a), outward) < 0f) (b, c) = (c, b);
            s.Triangle(a, b, c, paint);
        }
    }

    public static float ShipDeck(float z) => z <= ShipPlan.Break ? ShipPlan.WheelDeck : z >= ShipPlan.Forecastle ? ShipPlan.ForeDeck : ShipPlan.MainDeck;

    public static float OpenDeck(BoatDesign d, float z) => HullPlan.TopAt(d, z) - (d.deckBelow > 0f ? d.deckBelow : d.depth * OpenDeckDown);

    public static int MastOf(string owner)
    {
        foreach (var m in ShipPlan.Masts) if (m.name == owner) return m.index;
        return 0;
    }

    public static void ShipHull(Shape s, bool plain, Paints paint) =>
        Hull(s, BoatDesign.Ship, plain ? PlainStations : BlockStations, plain ? PlainSection : BlockSection, ShipParts.SideTop, plain ? ShipDeck : null, paint, Vector3.zero, Quaternion.identity);

    public static void ShipRig(Shape s, bool plain, System.Func<KitLook, int> paintOf, System.Func<int, bool> furled)
    {
        var merged = new Dictionary<string, (Vector3 min, Vector3 max, KitLook look)>();
        foreach (var p in global::ShipParts.All)
        {
            switch (p.kind)
            {
                case global::BuiltParts.Kind.Mast:
                    if (plain) s.Box(p.at, p.turn, p.size, paintOf(p.look));
                    else if (p.shape == global::BuiltParts.Shape.Round) Merge(merged, "mast " + p.owner, p, KitLook.Pole);
                    break;
                case global::BuiltParts.Kind.FurledSail:
                    if (!furled(MastOf(p.owner))) break;
                    if (plain) s.Box(p.at, p.turn, p.size, paintOf(p.look));
                    else Merge(merged, "furled " + p.owner, p, p.look);
                    break;
                case global::BuiltParts.Kind.Yard:
                case global::BuiltParts.Kind.Bowsprit:
                case global::BuiltParts.Kind.Flag:
                case global::BuiltParts.Kind.NestFloor:
                    if (plain) s.Box(p.at, p.turn, p.size, paintOf(p.look));
                    break;
                case global::BuiltParts.Kind.NestRim:
                case global::BuiltParts.Kind.Wall:
                    if (plain && p.at.y > ShipPlan.MainDeck) Merge(merged, p.owner, p, p.look);
                    break;
            }
        }
        foreach (var m in merged.Values) s.Bounds(m.min, m.max, paintOf(m.look));
    }

    static void Merge(Dictionary<string, (Vector3 min, Vector3 max, KitLook look)> merged, string key, global::BuiltParts.Part p, KitLook look)
    {
        var corners = p.Corners();
        Vector3 min = corners[0], max = corners[0];
        foreach (var c in corners)
        {
            min = Vector3.Min(min, c);
            max = Vector3.Max(max, c);
        }
        if (merged.TryGetValue(key, out var had)) merged[key] = (Vector3.Min(had.min, min), Vector3.Max(had.max, max), had.look);
        else merged[key] = (min, max, look);
    }

    public static void Sail(Shape s, Vector3 footFore, Vector3 footAft, Vector3 headFore, Vector3 headAft, Vector3 belly, Vector3 up, int paint, bool plain)
    {
        if (!plain)
        {
            s.BothSides(footFore, footAft, headAft, headFore, paint, up);
            return;
        }
        Vector3 midFore = (footFore + headFore) * 0.5f, midAft = (footAft + headAft) * 0.5f;
        Vector3 footMid = (footFore + footAft) * 0.5f + belly * 0.5f, headMid = (headFore + headAft) * 0.5f + belly * 0.5f, middle = (midFore + midAft) * 0.5f + belly;
        s.BothSides(footFore, footMid, middle, midFore, paint, up);
        s.BothSides(footMid, footAft, midAft, middle, paint, up);
        s.BothSides(midFore, middle, headMid, headFore, paint, up);
        s.BothSides(middle, midAft, headAft, headMid, paint, up);
    }
}
