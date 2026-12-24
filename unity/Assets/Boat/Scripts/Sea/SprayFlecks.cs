using UnityEngine;

// The spray's specks as plain sums (Spray draws them, D12): the crests round the eye a strong wind tears spray, spindrift and a far mist off, a speck torn to fine streaks in a gale, and the rain and rain sheets falling round the eye in the wind; every speck from a fixed scatter (D2). What a hull throws is Spray's, through Thrown.
public sealed class SprayFlecks
{
    public const int Spray = 0, Drops = 1, Sheets = 2, Drift = 3, Torn = 4, Mist = 5;

    public float crestsFrom = 2.4f, reach = 90f, tearsFrom = 3.6f, tearsAll = 1f, mistFrom = 12f, mistAll = 25f;
    public int crestsLooked = 90;
    const float Rounding = 0.001f;
    public bool tornNear;

    public SprayScatter scatter = new(2463534242u);
    float tornShare, rainOwed, sheetOwed;
    uint laidFrom;
    int laidStep;
    Vector3[] lookAt, lookFlow;
    float[] lookHeight;

    public float Next() => scatter.Next();

    public void Forget() => rainOwed = sheetOwed = 0f;

    public void LaidFrom(uint seed) => (laidFrom, laidStep) = (seed, 0);

    void EachItsOwn(int look)
    {
        if (laidFrom != 0u) scatter = new SprayScatter(SprayScatter.Mixed(laidFrom, laidStep, look));
    }

    public void Thrown(ISprayDrawn drawn, Vector3 at, Vector3 velocity, float life, float size, float alpha)
    {
        if (tornNear) SprayTorn.Thrown(this, drawn, at, velocity);
        else if (tornShare > 0f && Next() < tornShare) drawn.Emit(Torn, at, velocity, life * 0.7f, Mathf.Clamp(size * 0.2f, 0.06f, 0.22f), alpha, 0f);
        else drawn.Emit(Spray, at, velocity, life, size, alpha, 0f);
    }

    public static Vector3 RainFall(Vector3 wind, float strength) => Vector3.down * 11f + wind * Mathf.Lerp(0.55f, 1f, Mathf.Clamp01((strength - 4f) / 1.4f));

    public void Crests(ISprayedSea sea, ISprayDrawn drawn, float level, Vector3 eye, Vector3 wind, float strength, float hs, float dt)
    {
        float tearing = Mathf.Clamp01((strength * sea.Gust(eye) - crestsFrom) / (4f - crestsFrom));
        float spindrift = Mathf.Clamp01((strength - 4f) / 1.4f);
        tornShare = Mathf.Clamp01((strength - tearsFrom) / tearsAll);
        int looks = Mathf.RoundToInt(crestsLooked * tearing * (1f + 2f * spindrift) * dt * 60f);
        if (lookAt == null || lookAt.Length < looks)
        {
            lookAt = new Vector3[Mathf.Max(looks, 128)];
            lookHeight = new float[lookAt.Length];
            lookFlow = new Vector3[lookAt.Length];
        }
        laidStep++;
        EachItsOwn(0);
        for (int i = 0; i < looks; i++)
        {
            float a = Next() * Mathf.PI * 2f, r = Mathf.Sqrt(Next()) * reach;
            lookAt[i] = new Vector3(eye.x + Mathf.Cos(a) * r, 0f, eye.z + Mathf.Sin(a) * r);
        }
        if (looks > 0) sea.SampleMany(lookAt, looks, lookHeight, lookFlow);
        float least = hs * (0.5f - 0.2f * tearing), most = looks > 0 ? sea.UndrawnMost(eye, reach) + Rounding : 0f;
        for (int i = 0; i < looks; i++)
        {
            var at = lookAt[i];
            if (lookHeight[i] + most - level < least) continue;
            float h = lookHeight[i] - sea.UndrawnHeight(at);
            var water = lookFlow[i];
            if (h - level < least) continue;
            EachItsOwn(1 + i);
            at.y = h + 0.1f;
            float far = new Vector2(at.x - eye.x, at.z - eye.z).magnitude;
            if (Next() < Mathf.InverseLerp(mistFrom, mistAll, far))
            {
                if (tornNear)
                {
                    SprayTorn.Blown(this, drawn, at, water, wind, tearing + spindrift);
                    continue;
                }
                int wisps = 1 + Mathf.RoundToInt((tearing + spindrift) * 1.5f * Next());
                for (int k = 0; k < wisps; k++)
                    drawn.Emit(Mist, at + new Vector3((Next() - 0.5f) * 3f, Next() * 0.3f, (Next() - 0.5f) * 3f),
                        water * 0.4f + wind * (0.55f + 0.35f * Next()) + Vector3.up * (0.3f + 0.7f * Next()),
                        1.4f + 1.4f * Next(), 0.7f + 1.1f * Next(), 0.07f + 0.07f * Next(), 0f);
                continue;
            }
            int specks = 1 + Mathf.RoundToInt(tearing * 2f * Next());
            for (int k = 0; k < specks; k++)
                Thrown(drawn, at + new Vector3(Next() - 0.5f, Next() * 0.3f, Next() - 0.5f) * 1.5f,
                    water * 0.5f + wind * (0.3f + 0.35f * Next()) + Vector3.up * (0.8f + 2.2f * Next()),
                    0.9f + 1.1f * Next(), (0.8f + 1.8f * Next()) * (1f - 0.6f * spindrift), 0.4f + 0.3f * Next());
            int torn = Mathf.RoundToInt(spindrift * (2f + 5f * Next()));
            for (int k = 0; k < torn; k++)
                drawn.Emit(Drift, at + new Vector3((Next() - 0.5f) * 2.5f, Next() * 0.25f, (Next() - 0.5f) * 2.5f),
                    water * 0.3f + wind * (0.7f + 0.3f * Next()) + Vector3.up * (0.3f + 0.9f * Next()),
                    0.5f + 0.8f * Next(), 0.1f + 0.18f * Next(), 0.3f + 0.3f * Next(), 0f);
        }
    }

    public static float Falling(float rain, float gusting) => rain * Mathf.Clamp(1f + (gusting - 1f) * 1.6f, 0.3f, 2.2f);

    public void Rain(ISprayDrawn drawn, Vector3 eye, Vector3 fall, float falling, float rainDrops, float dt)
    {
        bool land = LandOverhead.Any;
        rainOwed += falling * rainDrops * dt;
        int drops = Mathf.Min((int)rainOwed, 400);
        rainOwed -= drops;
        for (int i = 0; i < drops; i++)
        {
            var at = eye + new Vector3((Next() - 0.5f) * 44f, 4f + Next() * 12f, (Next() - 0.5f) * 44f) - fall * 0.4f;
            if (land && LandOverhead.Dry(at, fall)) continue;
            drawn.Emit(Drops, at, fall, 1.5f, 0.035f + 0.03f * Next(), 0.4f + 0.25f * Next(), 0f);
        }
        sheetOwed += Mathf.Max(0f, falling - 0.4f) * 70f * dt;
        while (sheetOwed >= 1f)
        {
            sheetOwed -= 1f;
            float a = Next() * Mathf.PI * 2f, r = 12f + Next() * 70f;
            var at = eye + new Vector3(Mathf.Cos(a) * r, 6f + Next() * 10f, Mathf.Sin(a) * r) - fall * 0.5f;
            if (land && LandOverhead.Dry(at, fall)) continue;
            drawn.Emit(Sheets, at, fall * 0.9f, 2.2f, 2.5f + 4f * Next(), 0.05f + 0.06f * Next(), 0f);
        }
    }
}
