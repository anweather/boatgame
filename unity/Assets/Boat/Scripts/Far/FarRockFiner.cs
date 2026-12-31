// The broken rock of a wide island in its far shape, on a net some times finer than the rest of it (656): one far point in 22 m makes smooth cones of cliffs that stand in ledges. Each cell of the far net with broken rock at a corner is parted Finer times each way, its points as high as the rock stands, moved to its rims as the net's own are (657), and in the rock's own colour; along a cell that is not parted the points lie on its straight edge, so no gap opens. The corners are laid after the net's own and before what stands on it (ForestFar.Shape.finerCorners), and a shape growing from another (FarGrown) keeps them.
using System.Collections.Generic;
using UnityEngine;

public static class FarRockFiner
{
    public static void Lay(IslandSeen plan, ForestFar.Shape on, int finer) => new Laid(plan, on, finer).Out();

    sealed class Laid
    {
        readonly IslandSeen plan;
        readonly ForestFar.Shape on;
        readonly int finer, n, wide;
        readonly float every;
        readonly bool[] parted;
        readonly Dictionary<int, int> corner = new();
        readonly List<int> at = new();

        public Laid(IslandSeen plan, ForestFar.Shape on, int finer)
        {
            (this.plan, this.on, this.finer, n) = (plan, on, finer, on.n);
            (wide, every) = ((n - 1) * finer + 1, on.step / finer);
            parted = new bool[n * n];
        }

        Vector2 Local(int i, int j) => new(i * every - plan.half, j * every - plan.half);

        Vector2 Local(int k) => k < n * n ? Local(k % n * finer, k / n * finer) : Local(at[k - n * n] % wide, at[k - n * n] / wide);

        bool Rock(int k) => plan.RockShare(Local(k)) > 0f;

        bool Parted(int i, int j) => i >= 0 && j >= 0 && i < n - 1 && j < n - 1 && parted[j * n + i];

        int Corner(int i, int j)
        {
            if (i % finer == 0 && j % finer == 0) return j / finer * n + i / finer;
            int key = j * wide + i;
            if (corner.TryGetValue(key, out int known)) return known;
            at.Add(key);
            return corner[key] = n * n + at.Count - 1;
        }

        bool OnAStraightEdge(int i, int j) => i % finer == 0 && !(Parted(i / finer - 1, j / finer) && Parted(i / finer, j / finer)) || j % finer == 0 && !(Parted(i / finer, j / finer - 1) && Parted(i / finer, j / finer));

        List<int> Cells(out List<int> kept)
        {
            var tris = new List<int>();
            kept = new List<int>();
            for (int t = 0; t < on.tris.Length; t += 3)
            {
                int a = on.tris[t + 1] - n;
                if (parted[a] = Rock(a) || Rock(a + 1) || Rock(a + n) || Rock(a + n + 1)) continue;
                for (int c = 0; c < 3; c++) kept.Add(on.tris[t + c]);
            }
            for (int a = 0; a < parted.Length; a++)
                for (int c = 0; parted[a] && c < finer * finer; c++)
                {
                    int i = a % n * finer + c % finer, j = a / n * finer + c / finer;
                    int p = Corner(i, j), q = Corner(i + 1, j), r = Corner(i, j + 1), s = Corner(i + 1, j + 1);
                    tris.AddRange(new[] { p, r, q, q, r, s });
                }
            return tris;
        }

        public void Out()
        {
            var tris = Cells(out var kept);
            if (tris.Count == 0) return;
            int grid = n * n, all = grid + at.Count;
            System.Array.Resize(ref on.verts, all);
            System.Array.Resize(ref on.normals, all);
            System.Array.Resize(ref on.colors, all);
            LowWork.For(0, at.Count, k => Point(grid + k, at[k] % wide, at[k] / wide));
            Facing(tris, grid);
            var faced = Faced(tris);
            for (int k = grid; k < on.verts.Length; k++) on.highest = Mathf.Max(on.highest, on.verts[k].y);
            (on.finer, on.finerCells, on.finerCorners) = (faced, parted, on.verts.Length - grid);
            kept.AddRange(faced);
            on.tris = kept.ToArray();
        }

        const float FacesFrom = 0.25f, IntoTheRock = 3f, LedgeFrom = 0.78f, LedgeKeeps = 0.35f;

        struct Face
        {
            public Vector3 way;
            public Vector3 colour;
            public float wide;
        }

        int[] Faced(List<int> tris)
        {
            var faced = tris.ToArray();
            var mass = plan.RockMasses();
            var of = new (uint, bool)?[faced.Length / 3];
            var faces = new Dictionary<(uint, bool), Face>();
            for (int f = 0; f < of.Length; f++)
            {
                Vector3 p = on.verts[faced[3 * f]], q = on.verts[faced[3 * f + 1]], r = on.verts[faced[3 * f + 2]], middle = (p + q + r) / 3f, way = Vector3.Cross(q - p, r - p);
                if (plan.RockShare(new Vector2(middle.x, middle.z)) < FacesFrom) continue;
                float wide = way.magnitude;
                var key = (mass(middle - way * (IntoTheRock / wide)), way.y > LedgeFrom * wide);
                of[f] = key;
                faces.TryGetValue(key, out var face);
                for (int c = 0; c < 3; c++) face.colour += Of(on.colors[faced[3 * f + c]]) * wide / 3f;
                faces[key] = new Face { way = face.way + way, colour = face.colour, wide = face.wide + wide };
            }
            int first = on.verts.Length;
            List<Vector3> verts = new(on.verts), normals = new(on.normals);
            List<Color> colors = new(on.colors);
            var laid = new Dictionary<(int, (uint, bool)), int>();
            for (int k = 0; k < faced.Length; k++)
            {
                if (of[k / 3] is not { } key) continue;
                if (!laid.TryGetValue((faced[k], key), out int corner))
                {
                    corner = laid[(faced[k], key)] = verts.Count;
                    var face = faces[key];
                    var colour = face.colour / face.wide;
                    if (key.Item2) colour = Vector3.Lerp(Of(plan.RockLedge), colour, LedgeKeeps);
                    verts.Add(on.verts[faced[k]]);
                    normals.Add(face.way.normalized);
                    colors.Add(new Color(colour.x, colour.y, colour.z, on.colors[faced[k]].a));
                }
                faced[k] = corner;
            }
            (on.verts, on.normals, on.colors) = (verts.ToArray(), normals.ToArray(), colors.ToArray());
            if (plan.RockEvened > 0f) FarRockEvened.Lay(on, faced, k => of[k] is { Item2: false }, first, plan.RockEvened);
            return faced;
        }

        static Vector3 Of(Color c) => new(c.r, c.g, c.b);

        void Point(int k, int i, int j)
        {
            if (OnAStraightEdge(i, j))
            {
                bool along = j % finer == 0;
                int a = j / finer * n + i / finer, b = along ? a + 1 : a + n;
                float u = (along ? i % finer : j % finer) / (float)finer;
                (on.verts[k], on.colors[k]) = (Vector3.Lerp(on.verts[a], on.verts[b], u), Color.Lerp(on.colors[a], on.colors[b], u));
                return;
            }
            Vector2 local = Local(i, j), aside = plan.RockAside(local);
            float high = Mathf.Max(plan.Shape(plan.centre + local, out _, out _, out _), ForestFar.Under);
            on.verts[k] = new Vector3(local.x + aside.x, high, local.y + aside.y);
            on.colors[k] = plan.RockFar(local, plan.MadeFar(local, 0.92f + 0.16f * ForestFar.Mottle(plan.seed, local.x, local.y)));
        }

        void Facing(List<int> tris, int grid)
        {
            var sum = new Vector3[on.verts.Length];
            for (int t = 0; t < tris.Count; t += 3)
            {
                Vector3 p = on.verts[tris[t]], way = Vector3.Cross(on.verts[tris[t + 1]] - p, on.verts[tris[t + 2]] - p);
                for (int c = 0; c < 3; c++) sum[tris[t + c]] += way;
            }
            for (int k = 0; k < sum.Length; k++)
            {
                if (sum[k] == Vector3.zero || k < grid && on.normals[k].y > 0.95f) continue;
                float wall = 1f + IslandFar.WallsUpright * plan.RockShare(Local(k));
                on.normals[k] = new Vector3(sum[k].x * wall, sum[k].y, sum[k].z * wall).normalized;
            }
        }
    }
}
