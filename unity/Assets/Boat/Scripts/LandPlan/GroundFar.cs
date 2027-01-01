using UnityEngine;

// The ground's colours as an island far off shows them (#1709), worked out as the land's shader does (Land.shader, GroundLayers.hlsl) from the same layers and the same palette, at the far shape's own points: sand, grass lush and dry, earth where it is steep or worn, bare rock, fallen leaves and shade under the crowns. What the shader makes finer than a far point is taken at its mean.
public static class GroundFar
{
    public const float SlopeOver = 3f, Middling = 0.5f, SandMean = 0.95f, CrownShades = 0.12f, SkyShare = 0.5f, Fallen = 0.2f;

    static float Smooth(float a, float b, float x)
    {
        float t = Mathf.Clamp01((x - a) / (b - a));
        return t * t * (3f - 2f * t);
    }

    static Color Scaled(Color c, float r, float g, float b) => new(c.r * r, c.g * g, c.b * b, 1f);

    public const float CliffFrom = 0.12f, CliffWhole = 0.4f;
    public static readonly Color ForestCliff = new(0.125f, 0.132f, 0.142f);

    public static Color[] Forest(IslandPlan plan, int worldSeed, float[] heights, float[] rock, float[] cover, int n, float step) => Of(plan, worldSeed, GroundPalette.Forest, ForestCliff, heights, System.Array.ConvertAll(rock, r => Smooth(CliffFrom, CliffWhole, r)), cover, n, step);

    public static Color[] Home(IslandPlan plan, int worldSeed, float[] heights, float[] rock, float[] cover, int n, float step) => Of(plan, worldSeed, GroundPalette.HomePlanted, null, heights, rock, cover, n, step);

    static Color[] Of(IslandPlan plan, int worldSeed, GroundPalette worn, Color? cliff, float[] heights, float[] rock, float[] cover, int n, float step)
    {
        var layers = GroundLayers.Make(heights, n, step, plan.half, GroundLayers.WeatherFrom(worldSeed), plan.seed, plan.AnchorShift, GrownGroundLook.WetOf(plan));
        plan.planted?.home?.Coloured(layers, p => plan.Height(plan.centre + p));
        var palette = new Linear(worn, cliff);
        var grown = GrownGroundLook.Of(plan);
        var all = new Color[n * n];
        LowWork.For(0, n, j =>
        {
            for (int i = 0; i < n; i++)
            {
                int k = j * n + i;
                var local = new Vector2(-plan.half + i * step, -plan.half + j * step);
                if (heights[k] <= -1f) all[k] = Scaled(palette.sand, SandMean, SandMean, SandMean);
                else all[k] = At(palette, layers.rgba, k, grown, local, heights[k], Upright(plan, local), rock[k], cover[k]);
            }
        });
        return all;
    }

    static float Upright(IslandPlan plan, Vector2 local)
    {
        var at = plan.centre + local;
        float dx = plan.Height(at + new Vector2(SlopeOver, 0f)) - plan.Height(at - new Vector2(SlopeOver, 0f)), dz = plan.Height(at + new Vector2(0f, SlopeOver)) - plan.Height(at - new Vector2(0f, SlopeOver));
        return new Vector3(-dx / (2f * SlopeOver), 1f, -dz / (2f * SlopeOver)).normalized.y;
    }

    readonly struct Linear
    {
        public readonly Color sand, grass, lush, dry, earth, rock, litter;
        public readonly float litterShare, litterUnder;

        public Linear(GroundPalette p, Color? cliff)
        {
            (sand, grass, lush, dry, earth, rock, litter) = (p.sand.linear, p.grass.linear, p.lush.linear, p.dry.linear, p.earth.linear, cliff ?? p.rock.linear, p.litter.linear);
            (litterShare, litterUnder) = (p.litterShare, p.litterUnder);
        }
    }

    static Color At(in Linear p, byte[] layers, int k, Vector4 grown, Vector2 local, float y, float upright, float rockMark, float cover)
    {
        var q = local - new Vector2(grown.z, grown.w);
        float patchy = LandLook.Noise(q * 0.06f), mid = LandLook.Noise(q * 0.085f), near = LandLook.Noise(q * 0.21f);
        float steeper = GrownGroundLook.SteeperAt(grown, y), under = cover * CrownShades;
        float green = Smooth(1.7f, 3.6f, y + (patchy - 0.5f) * 2.2f) * Smooth(0.45f, 0.62f, upright + steeper);
        float hollow = layers[k * 4] / 255f, dries = layers[k * 4 + 1] / 255f, patch = layers[k * 4 + 2] / 255f, bareSpot = layers[k * 4 + 3] / 255f;
        float lush = Mathf.Clamp01(hollow * 0.9f + under * 2.6f + (patch - 0.5f) * 0.6f + (mid - 0.5f) * 0.4f + (near - 0.5f) * 0.35f);
        float dry = 0.9f * Smooth(0.3f, 0.9f, dries * 0.9f + (0.5f - patch) * 0.5f + (mid - 0.5f) * 0.7f + (near - 0.5f) * 0.35f - lush * 0.6f);
        float earth = Mathf.Clamp01(Mathf.Max(0.85f * (1f - Smooth(0.68f, 0.86f, upright + steeper + (mid - 0.5f) * 0.06f)), bareSpot * Smooth(0.3f, 0.55f, Middling * 0.4f + near * 0.6f)));
        float tone = mid * 0.5f + near * 0.3f + Middling * 0.2f;
        var turf = Color.Lerp(Color.Lerp(p.grass, p.lush, lush), p.dry, dry) * (0.78f + 0.44f * tone);
        turf = Color.Lerp(turf, p.earth, earth);
        turf = Color.Lerp(turf, Scaled(p.lush, 0.8f, 0.85f, 0.8f), Smooth(0.58f, 0.72f, LandLook.Noise(q * 0.16f)) * 0.55f * (1f - dry) * (1f - earth));
        var c = Color.Lerp(p.sand * SandMean, p.earth * 0.95f, grown.y * Smooth(4f, 9f, y));
        c = Color.Lerp(c, turf, green);
        c = Color.Lerp(c, Scaled(p.litter, 0.97f, 0.95f, 0.92f), p.litterShare * (1f - dry) * Mathf.Lerp(1f, Fallen * cover, p.litterUnder) * green);
        c = Color.Lerp(c, p.rock, Mathf.Max(rockMark, (1f - Smooth(0.42f, 0.58f, upright + steeper)) * Smooth(0.3f, 1.2f, y)));
        c *= 1f - under * SkyShare;
        c.a = 1f;
        return c;
    }
}
