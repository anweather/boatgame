using System.Collections.Generic;
using UnityEngine;

// One rock's shape (B82): where it lies, how big and how tilted by its kind, found with a lump of rings round a leaning middle; a column is drawn as that, every other rock as weather leaves its stone (RockForm), every point of its foot just under the ground as drawn; none where its foot would hang, stand in the sea or lie across the washed-up things' line.
public static class RockLump
{
    public const float Sunk = 0.12f, WashedUpClear = 0.25f, FootAbove = 1.2f, Lowest = 0.28f;
    public const float AboveTheSea = 0.6f;

    internal static Vector3 SizeOf(IslandRocks.Kind kind, float a, float b, float c)
    {
        switch (kind)
        {
            case IslandRocks.Kind.Outcrop:
            {
                float wide = Mathf.Lerp(3f, 7f, a * a);
                return new Vector3(wide, wide * Mathf.Lerp(0.6f, 1.1f, b), wide * Mathf.Lerp(0.6f, 0.9f, c));
            }
            case IslandRocks.Kind.Boulder:
            {
                float wide = Mathf.Lerp(1f, 2.6f, a);
                return new Vector3(wide, wide * Mathf.Lerp(0.5f, 0.8f, b), wide * Mathf.Lerp(0.7f, 1f, c));
            }
            case IslandRocks.Kind.Scree:
            {
                float wide = Mathf.Lerp(0.5f, 1.4f, a);
                return new Vector3(wide, wide * Mathf.Lerp(0.45f, 0.7f, b), wide * Mathf.Lerp(0.7f, 1f, c));
            }
            case IslandRocks.Kind.Column:
            {
                float wide = Mathf.Lerp(0.9f, 2f, a);
                return new Vector3(wide, wide * Mathf.Lerp(1.8f, 4.5f, b), wide);
            }
            case IslandRocks.Kind.Block:
            {
                float wide = Mathf.Lerp(1f, 3.4f, a * a);
                return new Vector3(wide, wide * Mathf.Lerp(0.45f, 0.85f, b), wide * Mathf.Lerp(0.55f, 0.95f, c));
            }
            default:
            {
                float wide = Mathf.Lerp(0.35f, 1.5f, a * a);
                return new Vector3(wide, wide * Mathf.Lerp(0.4f, 0.6f, b), wide * Mathf.Lerp(0.7f, 1f, c));
            }
        }
    }

    internal static float TiltOf(IslandRocks.Kind kind) => kind == IslandRocks.Kind.Column ? 0.1f : kind == IslandRocks.Kind.Outcrop ? 0.35f : kind == IslandRocks.Kind.Boulder ? 0.5f : kind == IslandRocks.Kind.Block ? 0.9f : 0.7f;

    readonly struct Form
    {
        public readonly int sides, rings;
        public readonly float rough, lean, swell, narrow, bump;

        public Form(int sides, int rings, float rough, float lean, float swell, float narrow, float bump)
        {
            this.sides = sides;
            this.rings = rings;
            this.rough = rough;
            this.lean = lean;
            this.swell = swell;
            this.narrow = narrow;
            this.bump = bump;
        }

        public float Radius(float up) => 0.5f * (0.88f + swell * Mathf.Sin(Mathf.PI * up)) * (1f - narrow * up * up);
    }

    static Form FormOf(IslandRocks.Kind kind) => kind switch
    {
        IslandRocks.Kind.Outcrop => new Form(7, 4, 0.42f, 0.16f, 0.1f, 0.55f, 0.5f),
        IslandRocks.Kind.Boulder => new Form(8, 3, 0.26f, 0.06f, 0.25f, 0.5f, 0.35f),
        IslandRocks.Kind.Column => new Form(6, 2, 0.06f, 0.04f, 0f, 0.04f, 0.12f),
        IslandRocks.Kind.Block => new Form(5, 1, 0.32f, 0.1f, 0f, 0.18f, 0.45f),
        _ => new Form(6, 2, 0.3f, 0.04f, 0.2f, 0.5f, 0.3f),
    };

    internal static bool Lay(int seed, IslandRocks.Kind kind, Vector2 local, Vector3 size, Quaternion turn, System.Func<Vector2, float> ground, List<Vector3> verts, List<int> tris, out IslandRocks.Rock rock, float deeper = 0f, RockShape shape = RockShape.Round)
    {
        rock = default;
        float own = Seeded.Unit(seed, 667);
        shape = RockForm.Fitting(shape, size, own);
        var rng = new System.Random(seed);
        var rows = RowsOf(FormOf(kind), rng);
        var crown = rows[rows.Length - 1];
        var top = Mean(crown) + new Vector3(0f, 0.04f + (float)rng.NextDouble() * 0.06f, 0f);
        var bottom = Mean(rows[0]);
        Vector3 Placed(Vector3 p) => turn * Vector3.Scale(p, size);
        float GroundUnder(Vector3 q) => ground(local + new Vector2(q.x, q.z));

        float lift = float.MinValue;
        foreach (var p in rows[0])
        {
            var q = Placed(p);
            lift = Mathf.Max(lift, q.y - GroundUnder(q));
        }
        var centre = Placed(bottom);
        lift = Mathf.Max(lift, centre.y - GroundUnder(centre));
        float y = -lift - Mathf.Min(Sunk, size.y * 0.15f);
        var at = new Vector3(local.x, y, local.y);
        if (!FootHolds(kind, rows[0], Placed, GroundUnder)) return false;
        if (at.y + Placed(top).y - ground(local) < size.y * 0.45f) return false;
        if ((kind == IslandRocks.Kind.Column || kind == IslandRocks.Kind.Block) && at.y + Placed(top).y < AboveTheSea) return false;
        var lowest = Vector3.positiveInfinity;
        foreach (var ring in rows)
            foreach (var p in ring)
            {
                var q = Placed(p);
                if (q.y < lowest.y) lowest = q;
            }
        if (Placed(bottom).y < lowest.y) lowest = Placed(bottom);
        if (Mathf.Abs(at.y + lowest.y - GroundUnder(lowest)) > Lowest) return false;

        at.y -= size.y * deeper;
        int first = verts.Count;
        if (kind == IslandRocks.Kind.Column) Standing(rows, top, bottom, p => at + Placed(p), verts, tris);
        else RockForm.Lay(seed, kind, shape, at, size, turn, ground, verts, tris);
        rock = new IslandRocks.Rock { kind = kind, at = at, size = size, turn = turn, shape = shape, own = own, first = first, count = verts.Count - first };
        return true;
    }

    static void Standing(Vector3[][] rows, Vector3 top, Vector3 bottom, System.Func<Vector3, Vector3> placed, List<Vector3> verts, List<int> tris)
    {
        void Face(Vector3 p0, Vector3 p1, Vector3 p2)
        {
            tris.Add(verts.Count); verts.Add(placed(p0));
            tris.Add(verts.Count); verts.Add(placed(p1));
            tris.Add(verts.Count); verts.Add(placed(p2));
        }
        int sides = rows[0].Length;
        for (int k = 0; k + 1 < rows.Length; k++)
            for (int i = 0; i < sides; i++)
            {
                int j = (i + 1) % sides;
                Face(rows[k][i], rows[k + 1][i], rows[k][j]);
                Face(rows[k][j], rows[k + 1][i], rows[k + 1][j]);
            }
        for (int i = 0; i < sides; i++) Face(rows[rows.Length - 1][i], top, rows[rows.Length - 1][(i + 1) % sides]);
        for (int i = 0; i < sides; i++) Face(rows[0][(i + 1) % sides], bottom, rows[0][i]);
    }

    static Vector3[][] RowsOf(Form form, System.Random rng)
    {
        float R() => (float)rng.NextDouble();
        var leanWay = new Vector2(R() - 0.5f, R() - 0.5f).normalized * form.lean;
        float spin = R() * Mathf.PI * 2f, twist = (R() - 0.5f) * 0.6f;
        var rows = new Vector3[form.rings + 1][];
        for (int k = 0; k <= form.rings; k++)
        {
            float up = k / (float)form.rings;
            var middle = new Vector3(leanWay.x * up * up, up, leanWay.y * up * up);
            float bump = k == 0 ? 0f : form.bump / form.rings;
            var ring = new Vector3[form.sides];
            for (int i = 0; i < form.sides; i++)
            {
                float a = spin + twist * up + (i + (R() - 0.5f) * 0.5f) * Mathf.PI * 2f / form.sides;
                float r = form.Radius(up) * (1f - form.rough * 0.5f + form.rough * R());
                ring[i] = middle + new Vector3(Mathf.Cos(a) * r, k == form.rings ? (R() - 0.5f) * bump * 0.5f : (R() - 0.5f) * bump, Mathf.Sin(a) * r);
            }
            rows[k] = ring;
        }
        return rows;
    }

    static bool FootHolds(IslandRocks.Kind kind, Vector3[] foot, System.Func<Vector3, Vector3> placed, System.Func<Vector3, float> groundUnder)
    {
        float least = kind == IslandRocks.Kind.Stone ? 0.2f : kind == IslandRocks.Kind.Column || kind == IslandRocks.Kind.Block ? RockGround.WaterlineFrom - 0.5f : FootAbove;
        float highest = float.MinValue, low = float.MaxValue;
        foreach (var p in foot)
        {
            float g = groundUnder(placed(p));
            if (g < least) return false;
            highest = Mathf.Max(highest, g);
            low = Mathf.Min(low, g);
        }
        return kind != IslandRocks.Kind.Stone || highest <= IslandPlan.WashedUpAbove - 0.05f || low >= IslandPlan.WashedUpAbove + WashedUpClear;
    }

    static Vector3 Mean(Vector3[] ring)
    {
        var sum = Vector3.zero;
        foreach (var p in ring) sum += p;
        return sum / ring.Length;
    }
}
