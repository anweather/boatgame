using Unity.Mathematics;

// The wash's tongues on the sand as the sea's shader draws them (SeaWaves.hlsl's WashReach and SurfSheet, the same sums): here it reaches three times as far as the plain sheet everything floats on (Surf.Sheet), there hardly at all, over the sand alone. More says how much higher the drawn water stands for it, so the line across the view (Underwater.LineFor) lies on the water that is drawn: a great wave's run up the beach stands on the tongues, a hand's breadth or two over the plain sheet.
public static class WashTongues
{
    public const float LobeSpan = 6f, Lobes = 2.2f, Least = 0.15f, OtherWash = 2048f, SandFrom = 0.15f, SandOver = 0.3f;
    const float Same = 1e-4f;

    static float Hash(float2 cell, float wash)
    {
        float x = math.frac(cell.x * 0.1031f), y = math.frac(cell.y * 0.1030f), z = math.frac(wash * 0.0973f);
        float all = x * (y + 33.33f) + y * (z + 33.33f) + z * (x + 33.33f);
        return math.frac((x + all + y + all) * (z + all));
    }

    public static float Noise(float2 at, float wash)
    {
        float2 i = math.floor(at), f = at - i;
        float u = f.x * f.x * (3f - 2f * f.x), v = f.y * f.y * (3f - 2f * f.y);
        float near = math.lerp(Hash(i, wash), Hash(i + new float2(1f, 0f), wash), u), far = math.lerp(Hash(i + new float2(0f, 1f), wash), Hash(i + new float2(1f, 1f), wash), u);
        return math.lerp(near, far, v) * 2f - 1f;
    }

    public static float Reach(float2 footFromCorner, float wash)
    {
        float2 at = footFromCorner / LobeSpan;
        return math.max(1f + Lobes * (0.7f * Noise(at, wash) + 0.3f * Noise(at * 2.3f + 17f, wash + 101f)), Least);
    }

    static float Rush(float2 foot, float phase, float count, float wobble, float ashore) =>
        Surf.Rush(phase, wobble) * math.lerp(1f, Reach(foot, count + System.MathF.Floor(phase + wobble - 0.25f)), ashore);

    static float Ashore(float4 here, float level) => math.clamp((here.x - level + SandFrom) / SandOver, 0f, 1f);

    public static float Sheet(in SurfBed bed, float2 world, float h0, in SurfSea s)
    {
        float4 here = bed.At(world);
        float runUp = math.min(Surf.RunUpPerHeight * math.clamp(here.z / Surf.BreakDepthPerHeight, 0f, h0), Surf.HighestRunUp);
        float wobble = Surf.Wobble(world), ashore = Ashore(here, s.level);
        float2 foot = world + bed.WayAt(world) * here.w - bed.corner;
        float rush = math.lerp(Rush(foot, s.phaseA, s.washA, wobble, ashore), Rush(foot, s.phaseB, s.washB + OtherWash, wobble, ashore), s.blend);
        return runUp * rush - Surf.SheetFalls * math.max(here.w, 0f) - 0.2f * math.max(-here.w - 15f, 0f);
    }

    public static bool On(in SurfBed bed, float2 world, in SurfSea s) => bed.present && s.on && Ashore(bed.At(world), s.level) > 0f;

    public static float More(in SurfBed bed, float2 world, float h0, in SurfSea s, float stands)
    {
        if (!On(bed, world, s)) return 0f;
        float drawn = Sheet(bed, world, h0, s), plain = Surf.Sheet(bed.At(world), world, h0, s, 0f);
        return stands > plain + Same ? math.max(drawn - stands, 0f) : drawn - plain;
    }
}
