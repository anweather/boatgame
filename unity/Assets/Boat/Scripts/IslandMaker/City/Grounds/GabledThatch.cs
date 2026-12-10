using System.Collections.Generic;
using UnityEngine;

// A cottage's gabled thatch as the starting village's huts have theirs (the user, 2026-12-09: "look at the thatch we already have on the starting village's huts"; ThatchShape): each slope laid in courses of straw from the eave up, each course's lower edge uneven and its lip showing, strands of different lengths hanging past it with gaps the light comes through, longest and thickest at the eave, a ragged verge down each gable; straw shades from a small palette picture (StrawColumns by StrawRows: fresh and old, lit and the lip's shadow), the courses a little lighter or darker each, streaked along their length. Laid in a recipe's frame (x along the ridge, z back, y up) by CottageRoof, carried with the recipe into a KitMesh (KitMesh.thatch) and drawn by the test ground in its tufts' material; the solid body under it stays the recipe's own (the kit's look).
public sealed class GabledThatch
{
    public const int Courses = 5, StrawColumns = 8, StrawRows = 4;
    public const float Body = 0.3f, Proud = 0.02f, Lip = 0.03f, EaveLip = 0.24f, Overlap = 0.12f, Ragged = 0.1f, Column = 0.06f;
    public const float StrandEvery = 0.02f, EaveStrandEvery = 0.009f, StrandFrom = 0.05f, StrandTo = 0.16f, EaveStrandTo = 0.2f, StrandWide = 0.006f, VergeRagged = 0.05f;

    public readonly List<Vector3> vertices = new(), normals = new();
    public readonly List<Vector2> uvs = new();
    public readonly List<int> triangles = new();

    public int Count => vertices.Count;

    public static Vector2 Straw(int column, int row) => new((Mathf.Clamp(column, 0, StrawColumns - 1) + 0.5f) / StrawColumns, (row + 0.5f) / StrawRows);

    static float U(int i, int j, int salt) => 0.5f + 0.5f * TestGround.Hash(i, j, salt);

    public readonly struct Laid
    {
        public readonly float wide, deep, eaves, rise, eave, verge;
        public readonly int seed;
        public readonly bool old;

        public Laid(float wide, float deep, float eaves, float rise, float eave, float verge, int seed, bool old)
        {
            this.wide = wide;
            this.deep = deep;
            this.eaves = eaves;
            this.rise = rise;
            this.eave = eave;
            this.verge = verge;
            this.seed = seed;
            this.old = old;
        }
    }

    public static GabledThatch Of(Laid l)
    {
        var g = new GabledThatch();
        float half = l.deep * 0.5f, a = Mathf.Atan2(l.rise, half);
        float slope = (half + l.eave) / Mathf.Cos(a);
        int row = l.old ? 2 : 0;
        for (int side = 0; side < 2; side++)
        {
            float sign = side == 0 ? -1f : 1f;
            var down = new Vector3(0f, -Mathf.Sin(a), sign * Mathf.Cos(a));
            var outward = new Vector3(0f, Mathf.Cos(a), sign * Mathf.Sin(a));
            var ridge = new Vector3(0f, l.eaves + l.rise, half);
            int salt = l.seed * 7 + side * 131;
            Vector3 At(float x, float d, float proud) => ridge + Vector3.right * x + down * d + outward * proud;
            float x0 = -l.verge, x1 = l.wide + l.verge;
            int columns = Mathf.Max(2, Mathf.CeilToInt((x1 - x0) / Column));
            for (int c = 0; c < Courses; c++)
            {
                float low = slope * (1f - (float)c / Courses), high = Mathf.Max(0f, slope * (1f - (c + 1f) / Courses) - Overlap);
                float proud = Body + 0.01f + Proud * c;
                float lip = c == 0 ? EaveLip : Lip + Proud;
                int tone = 1 + Mathf.FloorToInt(U(c, salt, 1501) * (StrawColumns - 2));
                var lows = new Vector3[columns + 1];
                var lipped = new Vector3[columns + 1];
                for (int i = 0; i <= columns; i++)
                {
                    float x = Mathf.Lerp(x0, x1, (float)i / columns);
                    float ragged = Ragged * (TestGround.Hash(i, salt + c, 1503) * 0.6f + 0.4f * Mathf.Sin(x * 2.3f + c + side));
                    float d = low + ragged - (c == 0 ? 0f : 0.02f);
                    lows[i] = At(x, d, proud);
                    lipped[i] = lows[i] - outward * lip + down * (c == 0 ? 0.04f : 0.01f);
                }
                for (int i = 0; i < columns; i++)
                {
                    float xa = Mathf.Lerp(x0, x1, (float)i / columns), xb = Mathf.Lerp(x0, x1, (i + 1f) / columns);
                    int streak = Mathf.Clamp(tone + (U(i, salt + c, 1505) < 0.3f ? -1 : U(i, salt + c, 1505) > 0.75f ? 1 : 0), 0, StrawColumns - 1);
                    g.Quad(lows[i], lows[i + 1], At(xb, high, proud), At(xa, high, proud), outward, Straw(streak, row), Straw(streak, row));
                    g.Quad(lipped[i], lipped[i + 1], lows[i + 1], lows[i], (down * 0.6f + outward * 0.4f).normalized, Straw(streak, row), Straw(streak, row));
                }
                float every = c == 0 ? EaveStrandEvery : StrandEvery * (1f + 0.2f * c);
                int strands = Mathf.FloorToInt((x1 - x0) / every);
                for (int k = 0; k < strands; k++)
                {
                    float x = x0 + (k + U(k, salt + c, 1507)) * every;
                    int i = Mathf.Clamp(Mathf.FloorToInt((x - x0) / (x1 - x0) * columns), 0, columns - 1);
                    float t = (x - Mathf.Lerp(x0, x1, (float)i / columns)) / ((x1 - x0) / columns);
                    var root = Vector3.Lerp(lipped[i], lipped[i + 1], t) + outward * (lip * 0.4f * U(k, salt + c, 1509));
                    float length = Mathf.Lerp(StrandFrom, c == 0 ? EaveStrandTo : StrandTo, U(k, salt + c, 1511) * U(k, salt + c, 1513) * 1.3f);
                    var hang = (down * Mathf.Lerp(0.2f, 0.9f, U(k, salt + c, 1515)) + Vector3.down * (c == 0 ? 1.2f : 0.5f)).normalized;
                    float wide = StrandWide * Mathf.Lerp(0.6f, 1.4f, U(k, salt + c, 1517)) * (c == 0 ? 1.25f : 1f);
                    int shade = Mathf.Clamp(tone + (U(k, salt + c, 1519) > 0.5f ? 1 : -1), 0, StrawColumns - 1);
                    g.Strand(root, hang * length, Vector3.right * wide, outward, Straw(shade, row + 1), Straw(shade, row));
                }
            }
            foreach (float end in new[] { x0, x1 })
            {
                float facing = end < l.wide * 0.5f ? -1f : 1f;
                int pieces = Mathf.CeilToInt(slope / Column);
                for (int j = 0; j < pieces; j++)
                {
                    float da = slope * j / pieces, db = slope * (j + 1f) / pieces;
                    float ra = VergeRagged * TestGround.Hash(j, salt, 1521) * facing, rb = VergeRagged * TestGround.Hash(j + 1, salt, 1521) * facing;
                    float top = Body + 0.01f + Proud * (Courses - 1) * (1f - da / slope);
                    var na = At(end + ra, da, top);
                    var nb = At(end + rb, db, top);
                    var ua = At(end + ra * 0.5f, da, 0.02f);
                    var ub = At(end + rb * 0.5f, db, 0.02f);
                    g.Quad(ua, ub, nb, na, Vector3.right * facing, Straw(2, row + 1), Straw(3, row));
                    if (U(j, salt, 1523) < 0.6f)
                    {
                        var root = Vector3.Lerp(ua, ub, 0.5f);
                        g.Strand(root, (Vector3.down + Vector3.right * facing * 0.3f).normalized * Mathf.Lerp(StrandFrom, StrandTo, U(j, salt, 1525)), down * StrandWide, Vector3.right * facing, Straw(2, row + 1), Straw(3, row));
                    }
                }
            }
        }
        return g;
    }

    void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 n, Vector2 lowUv, Vector2 highUv)
    {
        int first = vertices.Count;
        vertices.Add(a); vertices.Add(b); vertices.Add(c); vertices.Add(d);
        for (int q = 0; q < 4; q++) normals.Add(n);
        uvs.Add(lowUv); uvs.Add(lowUv); uvs.Add(highUv); uvs.Add(highUv);
        var face = Vector3.Cross(b - a, d - a);
        bool keep = Vector3.Dot(face, n) >= 0f;
        if (keep)
        {
            triangles.Add(first); triangles.Add(first + 1); triangles.Add(first + 3);
            triangles.Add(first + 1); triangles.Add(first + 2); triangles.Add(first + 3);
        }
        else
        {
            triangles.Add(first); triangles.Add(first + 3); triangles.Add(first + 1);
            triangles.Add(first + 1); triangles.Add(first + 3); triangles.Add(first + 2);
        }
    }

    void Strand(Vector3 root, Vector3 hang, Vector3 across, Vector3 n, Vector2 rootUv, Vector2 tipUv)
    {
        var tip = root + hang;
        Quad(root - across * 0.5f, root + across * 0.5f, tip + across * 0.3f, tip - across * 0.3f, n, rootUv, tipUv);
        Quad(root + across * 0.5f, root - across * 0.5f, tip - across * 0.3f, tip + across * 0.3f, -n, rootUv, tipUv);
    }

    public void Add(GabledThatch g, Vector3 corner, Quaternion turn, float mirrorFrontage)
    {
        bool mirrored = !float.IsNaN(mirrorFrontage);
        int first = vertices.Count;
        for (int i = 0; i < g.vertices.Count; i++)
        {
            var p = g.vertices[i];
            var n = g.normals[i];
            if (mirrored)
            {
                p.x = mirrorFrontage - p.x;
                n.x = -n.x;
            }
            vertices.Add(corner + turn * p);
            normals.Add(turn * n);
            uvs.Add(g.uvs[i]);
        }
        for (int i = 0; i < g.triangles.Count; i += 3)
        {
            triangles.Add(first + g.triangles[i]);
            triangles.Add(first + (mirrored ? g.triangles[i + 2] : g.triangles[i + 1]));
            triangles.Add(first + (mirrored ? g.triangles[i + 1] : g.triangles[i + 2]));
        }
    }
}
