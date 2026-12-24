using UnityEngine;

// What the fjord test ground is covered with (FjordGround), read from its forms, its steepness and its water.
public static partial class FjordGround
{
    public static FjordCover Cover(float x, float z)
    {
        float h = Height(x, z);
        return Look(x, z, h, Slope(x, z), Hollow(x, z), Form(x, z));
    }

    public static FjordCover Look(float x, float z, float h, float slope, float hollow, FjordForm form)
    {
        var p = new Vector2(x, z);
        float stream = Mathf.Min(Distance(hangingLine, p, out _, out _), fanStream != null ? Distance(fanStream, p, out _, out _) : 1e9f);
        if (stream < StreamHalf && form != FjordForm.Rock) return FjordCover.Water;
        if (h < Water) return FjordCover.Water;
        float n = TestGround.Noise(x / 11f, z / 11f, 701) + 0.4f * TestGround.Noise(x / 3.5f, z / 3.5f, 702);
        float spray = fallLine != null ? Ease(Mathf.Clamp01(1f - (Vector2.Distance(p, fallLine[fallLine.Length - 1]) - 15f) / 50f)) : 0f;
        switch (form)
        {
            case FjordForm.Flat:
            case FjordForm.Seabed:
            case FjordForm.Plain:
            {
                float river = Distance(riverLine, p, out _, out _);
                float sheltered = Ease(Mathf.Clamp01((river - 35f) / 60f)) * Ease(Mathf.Clamp01((0.6f + TestGround.Noise(x / 45f, z / 45f, 703)) / 0.8f));
                if (form != FjordForm.Plain)
                {
                    if (h < Water + 0.25f) return sheltered > 0.45f ? FjordCover.Mud : FjordCover.Sand;
                    return sheltered > 0.6f ? FjordCover.Mud : n > 0.35f ? FjordCover.Shingle : FjordCover.Sand;
                }
                if (river < RiverHalf(0f, 1f) + 3f + 2f * n) return FjordCover.Shingle;
                if (h < Water + 0.45f) return sheltered > 0.4f ? FjordCover.Mud : FjordCover.Sand;
                if (h < Water + 0.8f || hollow > 0.12f) return sheltered > 0.3f ? (n > -0.1f ? FjordCover.Moss : FjordCover.Mud) : FjordCover.Grass;
                return n > 0.75f ? FjordCover.Moss : FjordCover.Grass;
            }
            case FjordForm.Fan:
            {
                if (stream < StreamHalf + 2.5f) return FjordCover.Shingle;
                if (h < Water + 0.8f) return FjordCover.Shingle;
                if (spray > 0.3f) return FjordCover.Moss;
                return n > 0.3f ? FjordCover.Heather : FjordCover.Grass;
            }
            case FjordForm.Cone:
            {
                if (h < Water + 1.2f) return FjordCover.Shingle;
                float fresh = 0.45f + 0.15f * n;
                if (slope > fresh) return FjordCover.Scree;
                if (slope > fresh - 0.12f) return n > 0f ? FjordCover.Heather : FjordCover.Scree;
                return n > 0.2f ? FjordCover.Heather : n > -0.35f ? FjordCover.Grass : FjordCover.Moss;
            }
            default:
            {
                if (h < Water + 1.5f) return FjordCover.Rock;
                if (spray > 0.2f && slope < 1.6f) return FjordCover.Moss;
                float shade = Downhill(x, z).y;
                if (h > 290f && hollow > 1.5f && shade < -0.2f) return FjordCover.Snow;
                if (slope > 1.25f) return Slabby(x, z) > 0.5f ? FjordCover.Slab : FjordCover.Rock;
                if (slope > 0.85f) return Slabby(x, z) > 0.5f ? FjordCover.Slab : n > 0.35f ? FjordCover.Heather : FjordCover.Rock;
                if (h > 330f) return n > 0.1f ? FjordCover.Rock : n > -0.3f ? FjordCover.Heather : FjordCover.Moss;
                if (hollow > 0.6f) return FjordCover.Moss;
                return n > -0.25f ? FjordCover.Heather : FjordCover.Grass;
            }
        }
    }
}
