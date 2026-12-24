using UnityEngine;

// How near a worked ground's houses its cover is kept (WorkedGround): grazed, trodden and cleared of the smaller stones, less with every metre away.
public sealed partial class WorkedGround
{
    public const float TendedNear = 22f, TendedFar = 55f, TendedCell = 2f, SteepFrom = 0.6f, SteepTo = 0.95f, HillFrom = 0.08f, HillTo = 0.2f, ClearedBelow = 2f;
    float[] tended;
    Vector2 tendedFrom;
    int tendedWide, tendedDeep;

    public float Tended(float x, float z)
    {
        if (tended == null) Tend();
        int i = Mathf.FloorToInt((x - tendedFrom.x) / TendedCell), j = Mathf.FloorToInt((z - tendedFrom.y) / TendedCell);
        if (i < 0 || j < 0 || i >= tendedWide || j >= tendedDeep) return 0f;
        float d = tended[j * tendedWide + i] + 9f * TestGround.Noise(x / 17f, z / 17f, 3201);
        float t = Mathf.Clamp01((TendedFar - d) / (TendedFar - TendedNear));
        return t * t * (3f - 2f * t);
    }

    void Tend()
    {
        var pads = Works.Pads;
        var lo = new Vector2(float.MaxValue, float.MaxValue);
        var hi = new Vector2(float.MinValue, float.MinValue);
        foreach (var p in pads)
        {
            float r = Mathf.Max(p.wide, p.deep) + TendedFar + 10f;
            lo = Vector2.Min(lo, p.centre - Vector2.one * r);
            hi = Vector2.Max(hi, p.centre + Vector2.one * r);
        }
        if (pads.Count == 0)
        {
            tended = new float[0];
            return;
        }
        tendedFrom = lo;
        tendedWide = Mathf.CeilToInt((hi.x - lo.x) / TendedCell);
        tendedDeep = Mathf.CeilToInt((hi.y - lo.y) / TendedCell);
        var grid = new float[tendedWide * tendedDeep];
        for (int j = 0; j < tendedDeep; j++)
            for (int i = 0; i < tendedWide; i++)
            {
                var c = lo + new Vector2((i + 0.5f) * TendedCell, (j + 0.5f) * TendedCell);
                float best = float.MaxValue;
                foreach (var p in pads) best = Mathf.Min(best, p.Outside(c));
                grid[j * tendedWide + i] = best;
            }
        tended = grid;
    }

    float Kept(float x, float z, float slope)
    {
        float steep = Mathf.Clamp01((slope - SteepFrom) / (SteepTo - SteepFrom));
        float hill = Mathf.Clamp01((slope - HillFrom) / (HillTo - HillFrom));
        return Tended(x, z) * (1f - steep) * hill;
    }

    TestLook Tend(TestLook look, float x, float z, float slope)
    {
        float t = Kept(x, z, slope);
        if (t <= 0f) return look;
        float patch = Mathf.Clamp01(0.5f + 0.9f * TestGround.Noise(x / 4f, z / 4f, 3203));
        return new TestLook(look.bed, look.mud * (1f - 0.5f * t), look.shingle * (1f - 0.9f * t), look.earth * (1f - 0.6f * t) + 0.14f * t * patch, Mathf.Lerp(look.lush, 0.6f, t), look.seeding, look.rock * (1f - t), look.snow, look.sand);
    }

    float SlopeAt(float x, float z)
    {
        float dx = ground.Height(x + 1f, z) - ground.Height(x - 1f, z), dz = ground.Height(x, z + 1f) - ground.Height(x, z - 1f);
        return Mathf.Sqrt(dx * dx + dz * dz) * 0.5f;
    }

    bool Cleared(TestStone st) => st.size < ClearedBelow && Kept(st.at.x, st.at.z, SlopeAt(st.at.x, st.at.z)) > 0.45f;
}
