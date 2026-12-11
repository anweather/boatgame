using System.Collections.Generic;
using UnityEngine;

// The village's stand-ins as numbers (F50, D53, docs/design/lod-standins.md S5): the lines in metres from its fire where it goes from whole to plain (WholeTo), plain to block (PlainTo) and is let go (BlockTo, the island's own hand-over, where the far shape covers it), each change a cross-fade over FadeSeconds as a boat's (BoatLevels), its LODGroup sized GroupSize, small enough that a line's share of the screen stays under one in a view narrowed to a few degrees; the huts' and the shelter's thatch, drawn many at a time by the kit, is frayed (whole) through the plain level and cross-faded at RoofsWholeTo to a plain cone in the same straw (ThatchShape.Plain), let go with the block at BlockTo, by a dither band in each roof's place (WholeRoofs, PlainRoofs, as the trees', TreeLevels). The plain keeps a part whose longest side is PlainLongest or more and whose next is PlainThinnest or more (Kept), a round part as a prism of a few sides (SidesFor); the block is a hut's wall as a prism, the shelter's posts as boxes, the dock's walk and head as boxes and the clearing as a disc, each laid by the same call that lays the whole (Village). Shape is a mesh's corners, normals and paint coordinates, flat-faced and outward. Off (and -no-village-standins) draws the village as before: every part its own, the thatch to 600 m.
public static class VillageLevels
{
    public const string OffFlag = "-no-village-standins";
    public static bool Off = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), OffFlag) >= 0;

    public const float WholeTo = 300f, PlainTo = 600f, BlockTo = 2500f, RoofsWholeTo = PlainTo, FadeSeconds = 0.5f;
    public const float PlainLongest = 0.5f, PlainThinnest = 0.06f, WideRound = 1f, Below = 0.999f;
    public const float LeastShare = 1e-5f, MostShare = 0.99f, UnmergedLeast = 0.01f, GroupSize = 2f;
    public const int PlainSides = 6, WideSides = 16, BlockSides = 8;

    public enum Level { Whole, Plain, Block, None }

    public static Level At(float metres) => metres < WholeTo ? Level.Whole : metres < PlainTo ? Level.Plain : metres < BlockTo ? Level.Block : Level.None;

    public static bool RoofsWhole(float metres) => metres < RoofsWholeTo;

    public static float Share(float size, float metres, float fieldOfView, float bias) =>
        Mathf.Clamp(size * bias / (Mathf.Max(metres, 0.01f) * 2f * Mathf.Tan(fieldOfView * 0.5f * Mathf.Deg2Rad)), LeastShare, MostShare);

    public static float Toward(float share, bool wanted, float seconds)
    {
        float goal = wanted ? 1f : 0f;
        if (Off || seconds < 0f) return goal;
        return Mathf.MoveTowards(share, goal, seconds / FadeSeconds);
    }

    public static Vector2 WholeRoofs(float shown, float whole) => TreeLevels.Whole(shown, whole);

    public static Vector2 PlainRoofs(float shown, float whole) => TreeLevels.Plain(shown, whole);

    public static bool Kept(Vector3 size)
    {
        float a = Mathf.Abs(size.x), b = Mathf.Abs(size.y), c = Mathf.Abs(size.z);
        float longest = Mathf.Max(a, Mathf.Max(b, c)), least = Mathf.Min(a, Mathf.Min(b, c));
        return longest >= PlainLongest && a + b + c - longest - least >= PlainThinnest;
    }

    public static int SidesFor(float radius) => radius >= WideRound ? WideSides : PlainSides;

    public sealed class Shape
    {
        public readonly List<Vector3> vertices = new List<Vector3>();
        public readonly List<Vector3> normals = new List<Vector3>();
        public readonly List<Vector2> uvs = new List<Vector2>();
        public readonly List<int> triangles = new List<int>();

        public int Triangles => triangles.Count / 3;

        public void Add(Shape other)
        {
            int at = vertices.Count;
            vertices.AddRange(other.vertices);
            normals.AddRange(other.normals);
            uvs.AddRange(other.uvs);
            foreach (int t in other.triangles) triangles.Add(at + t);
        }

        public void Clear()
        {
            vertices.Clear();
            normals.Clear();
            uvs.Clear();
            triangles.Clear();
        }

        public void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 outward)
        {
            var n = Vector3.Cross(b - a, c - a);
            if (n.sqrMagnitude < 1e-12f) n = Vector3.Cross(c - a, d - a);
            bool flip = Vector3.Dot(n, outward) < 0f;
            n = (flip ? -n : n).normalized;
            int at = vertices.Count;
            vertices.Add(a); vertices.Add(b); vertices.Add(c); vertices.Add(d);
            for (int i = 0; i < 4; i++) normals.Add(n);
            uvs.Add(new Vector2(0f, 0f)); uvs.Add(new Vector2(1f, 0f)); uvs.Add(new Vector2(1f, 1f)); uvs.Add(new Vector2(0f, 1f));
            if (flip)
            {
                triangles.Add(at); triangles.Add(at + 2); triangles.Add(at + 1);
                triangles.Add(at); triangles.Add(at + 3); triangles.Add(at + 2);
            }
            else
            {
                triangles.Add(at); triangles.Add(at + 1); triangles.Add(at + 2);
                triangles.Add(at); triangles.Add(at + 2); triangles.Add(at + 3);
            }
        }

        public void Triangle(Vector3 a, Vector3 b, Vector3 c, Vector3 outward)
        {
            var n = Vector3.Cross(b - a, c - a);
            bool flip = Vector3.Dot(n, outward) < 0f;
            n = (flip ? -n : n).normalized;
            int at = vertices.Count;
            vertices.Add(a); vertices.Add(b); vertices.Add(c);
            for (int i = 0; i < 3; i++) normals.Add(n);
            uvs.Add(new Vector2(0f, 0f)); uvs.Add(new Vector2(1f, 0f)); uvs.Add(new Vector2(0.5f, 1f));
            triangles.Add(at);
            triangles.Add(flip ? at + 2 : at + 1);
            triangles.Add(flip ? at + 1 : at + 2);
        }

        public void Box(Vector3 middle, Vector3 halfX, Vector3 halfY, Vector3 halfZ)
        {
            Side(middle + halfX, halfY, halfZ, halfX);
            Side(middle - halfX, halfY, halfZ, -halfX);
            Side(middle + halfY, halfX, halfZ, halfY);
            Side(middle - halfY, halfX, halfZ, -halfY);
            Side(middle + halfZ, halfX, halfY, halfZ);
            Side(middle - halfZ, halfX, halfY, -halfZ);
        }

        public void Box(Vector3 middle, Quaternion turn, Vector3 size) =>
            Box(middle, turn * new Vector3(size.x * 0.5f, 0f, 0f), turn * new Vector3(0f, size.y * 0.5f, 0f), turn * new Vector3(0f, 0f, size.z * 0.5f));

        void Side(Vector3 middle, Vector3 a, Vector3 b, Vector3 outward) =>
            Quad(middle - a - b, middle + a - b, middle + a + b, middle - a + b, outward);

        public void Round(Vector3 foot, Vector3 top, Vector3 acrossX, Vector3 acrossZ, int sides)
        {
            var axis = top - foot;
            var ring = new Vector3[sides];
            for (int k = 0; k < sides; k++)
            {
                float a = 2f * Mathf.PI * k / sides;
                ring[k] = acrossX * Mathf.Cos(a) + acrossZ * Mathf.Sin(a);
            }
            for (int k = 0; k < sides; k++)
            {
                var p = ring[k];
                var q = ring[(k + 1) % sides];
                Quad(foot + p, foot + q, top + q, top + p, p + q);
            }
            for (int k = 1; k < sides - 1; k++)
            {
                Triangle(top + ring[0], top + ring[k], top + ring[k + 1], axis);
                Triangle(foot + ring[0], foot + ring[k], foot + ring[k + 1], -axis);
            }
        }

        public void Round(Vector3 foot, Vector3 top, float radius, int sides)
        {
            var axis = (top - foot).normalized;
            var x = Vector3.Cross(axis, Mathf.Abs(axis.y) < 0.9f ? Vector3.up : Vector3.right).normalized * radius;
            var z = Vector3.Cross(x, axis).normalized * radius;
            Round(foot, top, x, z, sides);
        }

        public void Disc(Vector3 middle, float radius, float thick, int sides) =>
            Round(middle - Vector3.up * (thick * 0.5f), middle + Vector3.up * (thick * 0.5f), new Vector3(radius, 0f, 0f), new Vector3(0f, 0f, radius), sides);
    }

    public static void Hut(Shape wall, HutPlan.Hut h) =>
        wall.Round(h.middle, h.middle + Vector3.up * h.wall, new Vector3(h.r, 0f, 0f), new Vector3(0f, 0f, h.r), BlockSides);
}
