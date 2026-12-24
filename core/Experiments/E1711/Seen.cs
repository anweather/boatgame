// What the ship hides of the water ahead from the eyes at her wheel, in her bow and in her crow's nest (#1711), by rays: against her plain parts (ShipParts, as #1696 measured), or against every triangle of her as the game draws her now (ShipMade, her sails the game's own cloth, full of a fresh wind).
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class Seen
{
    public const float HalfWide = 25f, Fill = 0.75f, Reach = 45f;

    public static readonly (string name, Vector3 at)[] Eyes =
    {
        ("wheel", ShipPlan.HelmEye),
        ("bow", new Vector3(0.9f, ShipPlan.ForeDeck + ShipPlan.Eye, 12.4f)),
        ("nest", ShipPlan.NestEye),
    };

    public readonly struct Face
    {
        public readonly Vector3 a, ab, ac;
        public readonly string owner;

        public Face(Vector3 a, Vector3 b, Vector3 c, string owner)
        {
            this.a = a;
            ab = b - a;
            ac = c - a;
            this.owner = owner;
        }

        public bool Crosses(Vector3 from, Vector3 way, float far)
        {
            var p = Vector3.Cross(way, ac);
            float det = Vector3.Dot(ab, p);
            if (Mathf.Abs(det) < 1e-9f) return false;
            var t = from - a;
            float u = Vector3.Dot(t, p) / det;
            if (u < 0f || u > 1f) return false;
            var q = Vector3.Cross(t, ab);
            float v = Vector3.Dot(way, q) / det;
            if (v < 0f || u + v > 1f) return false;
            float d = Vector3.Dot(ac, q) / det;
            return d > 0.05f && d < far;
        }
    }

    static Vector3 Braced(ShipPlan.Mast m, float braced, Vector3 p) => Quaternion.Euler(0f, braced, 0f) * (p - new Vector3(0f, 0f, m.z)) + new Vector3(0f, 0f, m.z);

    public static List<Face> Cloth(float set, float braced)
    {
        var all = new List<Face>();
        if (set <= 0f) return all;
        var points = new Vector3[SailShape.Points];
        foreach (var m in ShipPlan.Masts)
        {
            var hang = SailShape.ShipHang(new SailShape.Hang(), m, set, m.diameter * 0.45f);
            SailShape.Shape(points, true, Fill, 0f, 0f, 0f, hang, false);
            Vector3 On(int j, int i)
            {
                var p = points[j * (SailShape.Across + 1) + i];
                return Braced(m, braced, new Vector3(p.z, p.y, m.z + p.x));
            }
            for (int j = 0; j < SailShape.Up; j++)
                for (int i = 0; i < SailShape.Across; i++)
                {
                    all.Add(new Face(On(j, i), On(j, i + 1), On(j + 1, i), $"{m.name}'s sail"));
                    all.Add(new Face(On(j + 1, i + 1), On(j, i + 1), On(j + 1, i), $"{m.name}'s sail"));
                }
        }
        return all;
    }

    public static List<Face> Made(float set, float braced)
    {
        var all = Cloth(set, braced);
        foreach (var p in ShipMade.Pieces(new ShipDress { sailsSet = set > 0f, played = true }))
        {
            if (p.name == ShipMade.RoomsPiece || p.sail && set > 0f || p.name == ShipMade.WheelPiece) continue;
            foreach (var g in p.recipe.grown)
            {
                if (g.within) continue;
                Vector3 At(int k) => p.turns ? Braced(ShipPlan.Masts[p.mast], set > 0f ? braced : 0f, g.vertices[k]) : g.vertices[k];
                for (int t = 0; t < g.triangles.Count; t += 3) all.Add(new Face(At(g.triangles[t]), At(g.triangles[t + 1]), At(g.triangles[t + 2]), p.name));
            }
        }
        return all;
    }

    static readonly int[] Box = { 0, 1, 3, 0, 3, 2, 4, 5, 7, 4, 7, 6, 0, 1, 5, 0, 5, 4, 2, 3, 7, 2, 7, 6, 0, 2, 6, 0, 6, 4, 1, 3, 7, 1, 7, 5 };

    public static List<Face> Plain(float set, float braced)
    {
        var all = Cloth(set, braced);
        foreach (var p in ShipParts.All)
        {
            if (p.kind is BuiltParts.Kind.Ceiling or BuiltParts.Kind.Frame or BuiltParts.Kind.Wheel || set > 0f && p.kind == BuiltParts.Kind.FurledSail) continue;
            var c = new Vector3[8];
            for (int k = 0; k < 8; k++) c[k] = p.at + p.Right * (p.size.x * ((k & 1) - 0.5f)) + p.Up * (p.size.y * ((k >> 1 & 1) - 0.5f)) + p.Forward * (p.size.z * ((k >> 2) - 0.5f));
            for (int t = 0; t < Box.Length; t += 3) all.Add(new Face(c[Box[t]], c[Box[t + 1]], c[Box[t + 2]], $"{p.owner}, {p.kind}"));
        }
        return all;
    }

    public static string Hides(List<Face> ship, Vector3 eye, Vector2 water)
    {
        var to = new Vector3(water.x, ShipPlan.Waterline, water.y) - eye;
        float far = to.magnitude;
        var way = to / far;
        foreach (var f in ship) if (f.Crosses(eye, way, Mathf.Min(far, Reach))) return f.owner;
        return null;
    }

    public static float Share(List<Face> ship, Vector3 eye, float ahead, SortedDictionary<string, int> by = null)
    {
        const int n = 100;
        int seen = 0;
        for (int i = 0; i <= n; i++)
        {
            string hides = Hides(ship, eye, new Vector2(Mathf.Lerp(-HalfWide, HalfWide, i / (float)n), ShipPlan.Bow + ahead));
            if (hides == null) seen++;
            else if (by != null) by[hides] = by.GetValueOrDefault(hides) + 1;
        }
        return seen / (n + 1f);
    }
}
