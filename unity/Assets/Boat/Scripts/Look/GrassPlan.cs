using System.Collections.Generic;
using UnityEngine;

// The grass in the shader (B98), as numbers: the phases of the bands of light and dark that run down the wind over
// the grass, from the game's clock; where grass may stand (not in the village, on its way to the dock, on the hill
// path or round the shrine, nor where the island's plan says the ground is bare: a city's streets, C38; on the drawn grid, cleared a grid's diagonal wider, since the shells' grass is blended
// between the grid's points and spilled over the path before, B245); and the patch of the ground's grid near the view
// that the shells of grass are drawn on, each point with its generated island's look (F42, MadeLooks.Drawn) so the blades
// take the ground's colour.
public static class GrassPlan
{
    public const int Shells = 8;
    public const float Tall = 0.45f, FadeFrom = 12f, Reach = 24f, MovedBy = 6f, BandLength = 9f, Period = 256f;
    public const float Slab = 1f / Shells;
    public const int FewShells = 4;
    public const float NearFrom = 14f;
    public const string SettingAsked = "-grass-setting";
    public const float FlutterEvery = 1.9f, Lowest = 0.9f, VillageOut = 1.25f, VillageFade = 0.18f, DockAlong = 60f, DockWide = 5f;
    public const float PathFade = 1.2f, TopOut = 1.6f, HighestEye = 120f;
    public static readonly float[] BandSpeeds = { 1.5f, 3f, 6f, 12f };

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

    public const float GridReach = 1.45f;

    public static float Clear(IslandPlan plan, Vector2 world, float grid = 0f)
    {
        float clear = 1f;
        if (plan.bare != null && plan.bare(world - plan.centre)) return 0f;
        if (plan.made != null)
        {
            var local = world - plan.centre;
            plan.made.UnderAt(local, out float sand);
            if (sand > 0f) return 0f;
            var way = plan.made.WayAt(local);
            if (way.z > 0f) clear = Mathf.SmoothStep(0f, 1f, (new Vector2(way.x, way.y).magnitude - way.z - 0.15f - grid * GridReach) / PathFade);
        }
        if (plan.villageRound > 0f)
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
        return clear;
    }

    public static Vector3 GroundNormal(float[] heights, int n, float step, int i, int j)
    {
        int l = Mathf.Max(i - 1, 0), r = Mathf.Min(i + 1, n - 1), d = Mathf.Max(j - 1, 0), u = Mathf.Min(j + 1, n - 1);
        float dx = (heights[j * n + r] - heights[j * n + l]) / ((r - l) * step), dz = (heights[u * n + i] - heights[d * n + i]) / ((u - d) * step);
        return new Vector3(-dx, 1f, -dz).normalized;
    }

    public static Vector3 GroundPoint(float[] heights, int n, float step, float half, int k) => new(-half + k % n * step, heights[k], -half + k / n * step);

    public static Patch Near(IslandPlan plan, float[] heights, Color32[] colors, int n, float step, Vector2 eye, float reach)
    {
        var b = new Builder();
        b.Build(plan, heights, colors, n, step, eye, reach);
        return new Patch { centre = eye, verts = b.verts.ToArray(), normals = b.normals.ToArray(), colors = b.colors.ToArray(), looks = b.looks.ToArray(), tris = b.tris.ToArray() };
    }

    public sealed class Builder
    {
        public readonly List<Vector3> verts = new(), normals = new();
        public readonly List<Color> colors = new();
        public readonly List<Vector4> looks = new();
        public readonly List<int> tris = new();
        public Vector2 centre;
        readonly Dictionary<int, int> index = new();
        readonly Dictionary<int, float> clear = new();
        IslandPlan plan;
        float[] heights;
        Color32[] colorsAt;
        int n;
        float step, half;

        public void Build(IslandPlan plan, float[] heights, Color32[] colorsAt, int n, float step, Vector2 eye, float reach)
        {
            this.plan = plan;
            this.heights = heights;
            this.colorsAt = colorsAt;
            this.n = n;
            this.step = step;
            half = plan.half;
            centre = eye;
            verts.Clear();
            normals.Clear();
            colors.Clear();
            looks.Clear();
            tris.Clear();
            index.Clear();
            clear.Clear();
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
                    int a = j * n + i, b = a + 1, c = a + n, d = c + 1;
                    if (ClearAt(a) <= 0f && ClearAt(b) <= 0f && ClearAt(c) <= 0f && ClearAt(d) <= 0f) continue;
                    int ta = Take(a), tb = Take(b), tc = Take(c), td = Take(d);
                    tris.Add(ta); tris.Add(tc); tris.Add(tb);
                    tris.Add(tb); tris.Add(tc); tris.Add(td);
                }
        }

        float ClearAt(int k)
        {
            if (!clear.TryGetValue(k, out float c))
            {
                var p = GroundPoint(heights, n, step, half, k);
                c = p.y < Lowest ? 0f : Clear(plan, plan.centre + new Vector2(p.x, p.z), step);
                clear[k] = c;
            }
            return c;
        }

        Vector4 LookAt(int k)
        {
            if (plan.made == null) return Vector4.zero;
            var p = GroundPoint(heights, n, step, half, k);
            var c = MadeLooks.Drawn(plan.made, new Vector2(p.x, p.z), out _, out _);
            return new Vector4(c.r, c.g, c.b, c.a);
        }

        int Take(int k)
        {
            if (index.TryGetValue(k, out int at)) return at;
            at = verts.Count;
            verts.Add(GroundPoint(heights, n, step, half, k));
            normals.Add(GroundNormal(heights, n, step, k % n, k / n));
            Color c = colorsAt[k];
            colors.Add(new Color(c.r, c.g, c.b, ClearAt(k)));
            looks.Add(LookAt(k));
            index[k] = at;
            return at;
        }
    }

    public static GrassSetting SettingFrom(string[] args)
    {
        int at = System.Array.IndexOf(args, SettingAsked);
        if (at < 0 || at + 1 >= args.Length) return GrassSetting.Today;
        return args[at + 1] switch
        {
            "half" => GrassSetting.HalfShells,
            "far-half" => GrassSetting.FarHalf,
            "top-near" => GrassSetting.TopNear,
            _ => GrassSetting.Today,
        };
    }

    public static bool Split(GrassSetting setting) => setting == GrassSetting.FarHalf || setting == GrassSetting.TopNear;

    public static void SplitNear(List<Vector3> verts, List<int> tris, Vector2 local, List<int> near, List<int> far)
    {
        near.Clear();
        far.Clear();
        float within = NearFrom * NearFrom;
        for (int t = 0; t < tris.Count; t += 3)
        {
            var mid = (verts[tris[t]] + verts[tris[t + 1]] + verts[tris[t + 2]]) / 3f;
            var to = ((new Vector2(mid.x, mid.z) - local).sqrMagnitude <= within) ? near : far;
            to.Add(tris[t]); to.Add(tris[t + 1]); to.Add(tris[t + 2]);
        }
    }

    public static bool Moved(Patch patch, Vector2 eye) => patch == null || (patch.centre - eye).sqrMagnitude > MovedBy * MovedBy;

    public static bool Moved(Vector2 centre, Vector2 eye) => (centre - eye).sqrMagnitude > MovedBy * MovedBy;
}
