using System.Collections.Generic;
using UnityEngine;

// The grass in the shader (B98), as numbers: the phases of the bands of light and dark that run down the wind over
// the grass, from the game's clock; where grass may stand (not in the village, on its way to the dock (since C149 only where the village's own ground is trodden, cut by the shader through IslandPlan.VillageGround's mask), on the hill
// path or round the shrine, nor where the island's plan says the ground is bare: a city's streets, C38; on the drawn grid, cleared a grid's diagonal wider, since the shells' grass is blended
// between the grid's points and spilled over the path before, B245; but never beside a path the path kit draws, whose verge the shader cuts blade by blade: a made island's grid is 4 m, and seven bare metres lay on each side of its path); thin where a landing is walked on; and the patch of the ground's grid near the view
// that the shells of grass are drawn on, each point with its generated island's look (F42, MadeLooks.Drawn) so the blades
// take the ground's colour.
public static class GrassPlan
{
    public const int Shells = 8;
    public const float Tall = 0.45f, FadeFrom = 12f, Reach = 24f, MovedBy = 6f, BandLength = 9f, Period = 256f;
    public const float Slab = 1f / Shells;
    public const int FewShells = 4;
    public const float FewFadeFrom = 8f, FewReach = 16f;
    public const float FlutterEvery = 1.9f, Lowest = 0.9f, LowestMade = 0.45f, VillageOut = 1.25f, VillageFade = 0.18f, DockAlong = 60f, DockWide = 5f;
    public const float PathFade = 1.2f, TopOut = 1.6f, HighestEye = 120f;
    public static readonly float[] BandSpeeds = { 1.5f, 3f, 6f, 12f };

    public const int Depths = 2, MapWide = 2048;

    public static bool DrawnAt(int layer, bool mapped) => !mapped || layer % Depths == 0;

    public static Vector4 MapPlace(Vector2 local, float reach, float step)
    {
        float half = reach + 2f * step, texel = 2f * half / MapWide;
        return new Vector4(Mathf.Floor((local.x - half) / texel) * texel, Mathf.Floor((local.y - half) / texel) * texel, 0.5f / half, 0.5f / half);
    }

    public sealed class Patch
    {
        public Vector2 centre;
        public Vector3[] verts, normals;
        public Color[] colors;
        public Vector4[] looks;
        public int[] tris;
    }

    public static float Phase(double now, float speed)
    {
        double p = now * speed / BandLength;
        p -= System.Math.Floor(p / Period) * Period;
        return (float)p;
    }

    public static (float, float, float, float) Bands(double now) =>
        (Phase(now, BandSpeeds[0]), Phase(now, BandSpeeds[1]), Phase(now, BandSpeeds[2]), Phase(now, BandSpeeds[3]));

    public static float Flutter(double now)
    {
        double p = now / FlutterEvery;
        return (float)((p - System.Math.Floor(p)) * 2.0 * System.Math.PI);
    }

    public const float GridReach = 1.45f, GreenFrom = 0.25f, GreenSure = 0.03f;

    public static bool GreenEnough(Vector2 asToday, float y) => LandLook.GreenAt(asToday, y, 1f) > GreenFrom - GreenSure;

    public static float Clear(IslandPlan plan, Vector2 world, float grid = 0f)
    {
        float clear = 1f;
        if (plan.laid != null ? plan.laid.Grassless(world - plan.centre) : plan.bare != null && plan.bare(world - plan.centre)) return 0f;
        if (plan.made != null)
        {
            var local = world - plan.centre;
            plan.made.UnderAt(local, out float sand);
            if (sand > 0f) return 0f;
            var way = plan.made.WayAt(local);
            if (way.z > PlantedIsland.PathDrawnWide) clear = Mathf.SmoothStep(0f, 1f, (new Vector2(way.x, way.y).magnitude - way.z - 0.15f - grid * GridReach) / PathFade);
        }
        if (plan.planted != null) clear *= plan.planted.GrassLeftByLandings(world - plan.centre);
        if (plan.villageRound > 0f && plan.VillageGround == null)
        {
            var v = world - plan.village;
            float round = plan.villageRound * VillageOut;
            clear = Mathf.Min(clear, Mathf.SmoothStep(0f, 1f, (v.magnitude - round) / (round * VillageFade)));
            float along = Vector2.Dot(v, plan.villageWay);
            float across = (v - plan.villageWay * along).magnitude;
            if (along > 0f && along < DockAlong) clear = Mathf.Min(clear, Mathf.SmoothStep(0f, 1f, (across - DockWide) / 2f));
        }
        if (plan.path != null)
        {
            float top = (world - plan.path.Top).magnitude - HillPath.Pad * TopOut;
            clear = Mathf.Min(clear, Mathf.SmoothStep(0f, 1f, top / 2f));
        }
        if (plan.Places != null) clear = Mathf.Min(clear, plan.Places.Grown(world - plan.centre, PathFade));
        return clear;
    }

    public const float CoarseFrom = 6f;

    public static Vector3 GroundNormal(float[] heights, int n, float step, int i, int j)
    {
        if (step < CoarseFrom) return NormalAt(heights, n, step, i, j);
        var sum = Vector3.zero;
        for (int b = Mathf.Max(j - 2, 0); b <= Mathf.Min(j + 2, n - 1); b++)
            for (int a = Mathf.Max(i - 2, 0); a <= Mathf.Min(i + 2, n - 1); a++) sum += NormalAt(heights, n, step, a, b) / (1f + (a - i) * (a - i) + (b - j) * (b - j));
        return sum.normalized;
    }

    static Vector3 NormalAt(float[] heights, int n, float step, int i, int j)
    {
        int l = Mathf.Max(i - 1, 0), r = Mathf.Min(i + 1, n - 1), d = Mathf.Max(j - 1, 0), u = Mathf.Min(j + 1, n - 1);
        float dx = (heights[j * n + r] - heights[j * n + l]) / ((r - l) * step), dz = (heights[u * n + i] - heights[d * n + i]) / ((u - d) * step);
        return new Vector3(-dx, 1f, -dz).normalized;
    }

    public static Vector3 GroundPoint(float[] heights, int n, float step, float half, int k) => new(-half + k % n * step, heights[k], -half + k / n * step);

    public static Patch Near(IslandPlan plan, float[] heights, Color32[] colors, int n, float step, Vector2 eye, float reach, byte[] sheltered = null, System.Func<int, int, bool> bare = null, FineGround fine = null)
    {
        var b = new Builder();
        b.Build(plan, heights, colors, n, step, eye, reach, fine, bare, sheltered);
        return new Patch { centre = eye, verts = b.verts.ToArray(), normals = b.normals.ToArray(), colors = b.colors.ToArray(), looks = b.looks.ToArray(), tris = b.tris.ToArray() };
    }

    public sealed class Builder
    {
        public readonly List<Vector3> verts = new(), normals = new();
        public readonly List<Color> colors = new();
        public readonly List<Vector4> looks = new();
        public readonly List<int> tris = new();
        public Vector2 centre;
        public float reach;
        const int Rings = 64;
        readonly int[] starts = new int[Rings + 1];
        readonly List<int> ring = new();
        int[] sorted = new int[0];
        readonly Dictionary<int, int> index = new();
        readonly Dictionary<int, float> clear = new();
        IslandPlan plan;
        float[] heights;
        Color32[] colorsAt;
        byte[] sheltered;
        readonly Dictionary<int, bool> green = new();
        Vector2 today;
        int n;
        float step, half;
        System.Func<int, int, bool> bare;

        public void Build(IslandPlan plan, float[] heights, Color32[] colorsAt, int n, float step, Vector2 eye, float reach, FineGround fine = null, System.Func<int, int, bool> bare = null, byte[] sheltered = null)
        {
            this.plan = plan;
            this.reach = reach;
            this.heights = heights;
            this.colorsAt = colorsAt;
            this.sheltered = sheltered;
            this.n = n;
            this.step = step;
            this.bare = bare;
            half = plan.half;
            today = plan.Grown == null ? Vector2.zero : plan.AnchorShift;
            centre = eye;
            verts.Clear();
            normals.Clear();
            colors.Clear();
            looks.Clear();
            tris.Clear();
            index.Clear();
            clear.Clear();
            green.Clear();
            var local = eye - plan.centre;
            int i0 = Mathf.Max(0, Mathf.FloorToInt((local.x - reach + half) / step));
            int i1 = Mathf.Min(n - 2, Mathf.CeilToInt((local.x + reach + half) / step));
            int j0 = Mathf.Max(0, Mathf.FloorToInt((local.y - reach + half) / step));
            int j1 = Mathf.Min(n - 2, Mathf.CeilToInt((local.y + reach + half) / step));
            float within = (reach + step) * (reach + step);
            for (int j = j0; j <= j1; j++)
                for (int i = i0; i <= i1; i++)
                {
                    var middle = new Vector2(-half + (i + 0.5f) * step, -half + (j + 0.5f) * step);
                    if ((middle - local).sqrMagnitude > within) continue;
                    if (fine != null && fine.Holds(i, j) || bare != null && bare(i, j)) continue;
                    int a = j * n + i, b = a + 1, c = a + n, d = c + 1;
                    if (ClearAt(a) <= 0f && ClearAt(b) <= 0f && ClearAt(c) <= 0f && ClearAt(d) <= 0f) continue;
                    Grows(a, c, b);
                    Grows(b, c, d);
                }
            if (fine != null) Fine(fine, local, reach + step);
            NearestFirst(local, reach + 2f * step);
        }

        void NearestFirst(Vector2 local, float farthest)
        {
            System.Array.Clear(starts, 0, starts.Length);
            ring.Clear();
            for (int t = 0; t < tris.Count; t += 3)
            {
                var middle = (verts[tris[t]] + verts[tris[t + 1]] + verts[tris[t + 2]]) / 3f;
                int at = Mathf.Min(Rings - 1, (int)((new Vector2(middle.x, middle.z) - local).magnitude / farthest * Rings));
                ring.Add(at);
                starts[at + 1] += 3;
            }
            for (int r = 1; r <= Rings; r++) starts[r] += starts[r - 1];
            if (sorted.Length < tris.Count) sorted = new int[tris.Count * 2];
            for (int t = 0; t < tris.Count; t += 3)
            {
                int to = starts[ring[t / 3]];
                starts[ring[t / 3]] = to + 3;
                for (int c = 0; c < 3; c++) sorted[to + c] = tris[t + c];
            }
            for (int k = 0; k < tris.Count; k++) tris[k] = sorted[k];
        }

        void Fine(FineGround fine, Vector2 local, float within)
        {
            var kept = new Dictionary<int, int>();
            bool Near(int k) => (new Vector2(fine.verts[k].x, fine.verts[k].z) - local).sqrMagnitude < within * within;
            int Taken(int k)
            {
                if (kept.TryGetValue(k, out int at)) return at;
                kept[k] = at = verts.Count;
                var v = fine.verts[k];
                var world = plan.centre + new Vector2(v.x, v.z);
                verts.Add(v);
                normals.Add(fine.normals[k]);
                var c = fine.colors[k];
                colors.Add(new Color(c.r, c.g, 0f, v.y < Lowest ? 0f : Clear(plan, world, fine.step / fine.k) * (1f - fine.grassless[k]) * MadeLooks.GrassLeft(plan.made, new Vector2(v.x, v.z))));
                var m = plan.made == null ? Color.clear : MadeLooks.Bladed(plan.made, new Vector2(v.x, v.z));
                looks.Add(new Vector4(m.r, m.g, m.b, m.a));
                return at;
            }
            for (int t = 0; t < fine.tris.Length; t += 3)
            {
                if (!Near(fine.tris[t])) continue;
                for (int c = 0; c < 3; c++) tris.Add(Taken(fine.tris[t + c]));
            }
        }

        void Grows(int a, int b, int c)
        {
            if (!GreenAt(a) && !GreenAt(b) && !GreenAt(c)) return;
            tris.Add(Take(a));
            tris.Add(Take(b));
            tris.Add(Take(c));
        }

        bool GreenAt(int k)
        {
            if (plan.made != null) return true;
            if (!green.TryGetValue(k, out bool grows))
            {
                var p = GroundPoint(heights, n, step, half, k);
                green[k] = grows = GreenEnough(new Vector2(p.x, p.z) - today, p.y);
            }
            return grows;
        }

        float ClearAt(int k)
        {
            if (!clear.TryGetValue(k, out float c))
            {
                var p = GroundPoint(heights, n, step, half, k);
                c = p.y < (plan.made != null ? LowestMade : Lowest) || ByBare(k) ? 0f : Clear(plan, plan.centre + new Vector2(p.x, p.z), step) * MadeLooks.GrassLeft(plan.made, new Vector2(p.x, p.z));
                clear[k] = c;
            }
            return c;
        }

        bool ByBare(int k)
        {
            if (bare == null) return false;
            for (int c = 0; c < 4; c++)
            {
                int i = k % n - (c & 1), j = k / n - (c >> 1);
                if (i >= 0 && j >= 0 && i < n - 1 && j < n - 1 && bare(i, j)) return true;
            }
            return false;
        }

        Vector4 LookAt(int k)
        {
            if (plan.made == null) return Vector4.zero;
            var p = GroundPoint(heights, n, step, half, k);
            var c = MadeLooks.Bladed(plan.made, new Vector2(p.x, p.z));
            return new Vector4(c.r, c.g, c.b, c.a);
        }

        int Take(int k)
        {
            if (index.TryGetValue(k, out int at)) return at;
            at = verts.Count;
            verts.Add(GroundPoint(heights, n, step, half, k));
            normals.Add(GroundNormal(heights, n, step, k % n, k / n));
            Color c = colorsAt[k];
            colors.Add(new Color(c.r, c.g, sheltered != null ? sheltered[k] / 255f : 0f, ClearAt(k)));
            looks.Add(LookAt(k));
            index[k] = at;
            return at;
        }
    }

    public const float ShelterFrom = 0.3f, ShelterTo = 2.6f;

    public static byte[] Sheltered(IReadOnlyList<IslandRocks.Rock> rocks, int n, float step, float half)
    {
        var near = new byte[n * n];
        foreach (var r in rocks)
        {
            float round = 0.5f * Mathf.Max(r.size.x, r.size.z), reach = round + ShelterTo;
            int i0 = Mathf.Max(0, Mathf.CeilToInt((r.at.x - reach + half) / step)), i1 = Mathf.Min(n - 1, Mathf.FloorToInt((r.at.x + reach + half) / step));
            int j0 = Mathf.Max(0, Mathf.CeilToInt((r.at.z - reach + half) / step)), j1 = Mathf.Min(n - 1, Mathf.FloorToInt((r.at.z + reach + half) / step));
            for (int j = j0; j <= j1; j++)
                for (int i = i0; i <= i1; i++)
                {
                    float off = new Vector2(-half + i * step - r.at.x, -half + j * step - r.at.z).magnitude - round;
                    byte b = (byte)(255f * Mathf.Clamp01((ShelterTo - off) / (ShelterTo - ShelterFrom)) * Mathf.Clamp01(r.size.y / 1.2f));
                    near[j * n + i] = System.Math.Max(near[j * n + i], b);
                }
        }
        return near;
    }

    public static bool FewAt(int detail) => detail == 0;

    public static (float fadeFrom, float reach) Seen(bool few) => few ? (FewFadeFrom, FewReach) : (FadeFrom, Reach);

    public static bool Moved(Patch patch, Vector2 eye) => patch == null || (patch.centre - eye).sqrMagnitude > MovedBy * MovedBy;

    public static bool Moved(Vector2 centre, Vector2 eye) => (centre - eye).sqrMagnitude > MovedBy * MovedBy;
}
