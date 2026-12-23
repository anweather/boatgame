using UnityEngine;

// A plant's green from where it stands (experiment #1123, -plant-green, off by default), on the grown home island only: the ground's wetness (the plan's own, on a grid WetStep apart) and the salt near the shore (1 at the water, 0 by SaltReach inland) turn a plant's colour within its kind's own range, bluer and darker where it is wet, olive and lighter where it is dry, paler and greyer by the salt as far as the kind feels it (FloraTint.salt), with a small grain from the place. A place's three shares ride in the two numbers of its matrix's bottom row that nothing else reads (Placed: the hue's step and the greying in m32, the brightness in m33), and Boat/Forest Tree reads them there. The forest's trees, whose own colours turn no hue, take the bush's range while it is on (a fern the fern's). Off, no ground is measured and every place is as it was.
public sealed class PlantGreen
{
    public const string Flag = "-plant-green";
    public static bool On = CommandLine.Has(Flag);

    public const float WetMiddle = 0.5f, WetSpan = 0.25f, HueByWet = 0.38f, ToneByWet = 0.3f, Grain = 0.12f, ToneBySalt = 0.25f, GreyBySalt = 0.3f, GreyByDry = 0.15f;
    public const float SaltReach = 60f, WetStep = 16f;
    public const int HueSteps = 255, GrainsAMetre = 10;

    public readonly struct Shares
    {
        public readonly float hue, tone, grey;

        public Shares(float hue, float tone, float grey)
        {
            this.hue = hue;
            this.tone = tone;
            this.grey = grey;
        }
    }

    readonly int seed, across, wetAcross;
    readonly float half, step;
    readonly Vector2 centre;
    readonly float[] wet;
    readonly byte[] salt;

    PlantGreen(IslandPlan plan, float[] heights, int n, float step)
    {
        seed = plan.seed;
        centre = plan.centre;
        half = plan.half;
        across = n;
        this.step = step;
        int cells = wetAcross = Mathf.CeilToInt(2f * half / WetStep) + 2;
        wet = new float[cells * cells];
        var grown = plan.Grown;
        GridRows.Each(cells, j =>
        {
            for (int i = 0; i < cells; i++) wet[j * cells + i] = grown.Wetness(centre + new Vector2(-half + i * WetStep, -half + j * WetStep));
        });
        salt = SaltOf(heights, n, step);
    }

    public static PlantGreen Of(IslandPlan plan, float[] heights, int n, float step) => On && plan.Grown != null ? Measured(plan, heights, n, step) : null;

    public static PlantGreen Measured(IslandPlan plan, float[] heights, int n, float step) => new PlantGreen(plan, heights, n, step);

    public float WetAt(Vector2 local)
    {
        float x = (local.x + half) / WetStep, y = (local.y + half) / WetStep;
        int i = Mathf.Clamp((int)x, 0, wetAcross - 2), j = Mathf.Clamp((int)y, 0, wetAcross - 2);
        float fx = Mathf.Clamp01(x - i), fy = Mathf.Clamp01(y - j);
        int k = j * wetAcross + i;
        return Mathf.Lerp(Mathf.Lerp(wet[k], wet[k + 1], fx), Mathf.Lerp(wet[k + wetAcross], wet[k + wetAcross + 1], fx), fy);
    }

    public float SaltAt(Vector2 local)
    {
        int i = Mathf.Clamp(Mathf.RoundToInt((local.x + half) / step), 0, across - 1), j = Mathf.Clamp(Mathf.RoundToInt((local.y + half) / step), 0, across - 1);
        return salt[j * across + i] / 255f;
    }

    public Shares At(Vector2 local, float saltFelt)
    {
        int gx = Mathf.RoundToInt(local.x * GrainsAMetre), gy = Mathf.RoundToInt(local.y * GrainsAMetre);
        return Rule(WetAt(local), SaltAt(local) * saltFelt, Seeded.Unit(seed, gx, gy, 1123), Seeded.Unit(seed, gx, gy, 1124));
    }

    public static Shares Rule(float wet, float salt, float grainHue, float grainTone)
    {
        float side = Mathf.Clamp((wet - WetMiddle) / WetSpan, -1f, 1f);
        float hue = 0.5f + HueByWet * side + Grain * (2f * grainHue - 1f);
        float tone = 0.5f - ToneByWet * side + Grain * (2f * grainTone - 1f) + ToneBySalt * salt;
        return new Shares(Mathf.Clamp01(hue), Mathf.Clamp01(tone), GreyBySalt * salt + GreyByDry * Mathf.Max(-side, 0f));
    }

    public Matrix4x4 Placed(Matrix4x4 place, float saltFelt)
    {
        var s = At(new Vector2(place.m03, place.m23) - centre, saltFelt);
        place.m32 = Mathf.Round(s.hue * HueSteps) + s.grey;
        place.m33 = s.tone;
        return place;
    }

    public static Shares Held(Matrix4x4 place)
    {
        float step = Mathf.Floor(place.m32);
        return new Shares(step / HueSteps, place.m33, place.m32 - step);
    }

    public static Vector4 TintOf(ForestTrees.Kind kind)
    {
        var like = FloraPalette.Of(kind == ForestTrees.Kind.Fern ? FloraKind.Fern : FloraKind.Bush).tint;
        return new Vector4(like.hueFrom, like.hueTo, FloraPalette.BrightLeast, FloraPalette.BrightMost);
    }

    static byte[] SaltOf(float[] heights, int n, float step)
    {
        float aside = step, corner = step * 1.41421356f;
        var d = new float[n * n];
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                int k = j * n + i;
                float v = heights[k] <= 0f ? 0f : SaltReach;
                if (i > 0) v = Mathf.Min(v, d[k - 1] + aside);
                if (j > 0) v = Mathf.Min(v, d[k - n] + aside);
                if (i > 0 && j > 0) v = Mathf.Min(v, d[k - n - 1] + corner);
                if (i < n - 1 && j > 0) v = Mathf.Min(v, d[k - n + 1] + corner);
                d[k] = v;
            }
        var salt = new byte[n * n];
        for (int j = n - 1; j >= 0; j--)
            for (int i = n - 1; i >= 0; i--)
            {
                int k = j * n + i;
                float v = d[k];
                if (i < n - 1) v = Mathf.Min(v, d[k + 1] + aside);
                if (j < n - 1) v = Mathf.Min(v, d[k + n] + aside);
                if (i < n - 1 && j < n - 1) v = Mathf.Min(v, d[k + n + 1] + corner);
                if (i > 0 && j < n - 1) v = Mathf.Min(v, d[k + n - 1] + corner);
                d[k] = v;
                salt[k] = (byte)Mathf.RoundToInt(255f * (1f - Eased(v / SaltReach)));
            }
        return salt;
    }

    static float Eased(float t) => t * t * (3f - 2f * t);
}
