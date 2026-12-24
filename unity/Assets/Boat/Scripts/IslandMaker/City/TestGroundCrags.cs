using UnityEngine;

// The crags and the ridge over the test ground's hillside (TestGround), and the rock and scree about them.
public static partial class TestGround
{
    public static float Rock01(float x, float z)
    {
        float most = 0f;
        for (int c = 0; c < Crags.Length; c++)
        {
            var (_, high, lip, back) = CragAt(c, x, z);
            if (high <= 0f) continue;
            float slabs = CragRim * Mathf.Clamp01(0.6f + 1.4f * TestGround.Noise(x / 4f, z / 4f, 175) + 0.6f * TestGround.Noise(x / 1.6f, z / 1.6f, 176));
            float bare = Ease(Mathf.Clamp01((lip + CragLedge * 1.4f + CragFace * 0.8f) / 0.6f)) * (1f - Ease(Mathf.Clamp01((lip - CragFace * 0.55f - slabs) / 0.5f)));
            most = Mathf.Max(most, Mathf.Clamp01(bare * Mathf.Clamp01(high / 2.5f)));
        }
        return most;
    }

    public static float Scree01(float x, float z)
    {
        float most = 0f;
        for (int c = 0; c < Crags.Length; c++)
        {
            var (across, high, lip, _) = CragAt(c, x, z);
            if (high <= 0f || lip > 0f) continue;
            float reach = 1.2f * high * (0.7f + 0.5f * Mathf.Clamp01(0.5f + TestGround.Noise(across / 6f, c, 177)));
            most = Mathf.Max(most, (1f - Ease(Mathf.Clamp01((-lip - CragFace * 0.5f) / reach))) * Mathf.Clamp01(high / 3f));
        }
        return most;
    }

    static float Crag(float x, float z)
    {
        float sum = 0f;
        for (int c = 0; c < Crags.Length; c++)
        {
            var (across, high, lip, back) = CragAt(c, x, z);
            var (_, half, most, _) = Crags[c];
            float behind = Mathf.Max(back, 0f);
            float narrows = half * (1f - 0.5f * Mathf.Clamp01(behind / (2.5f * CragBench)));
            float bench = most * (1f - Ease(Mathf.Clamp01((Mathf.Abs(across) / narrows - 0.4f) / 0.6f)));
            float lipped = Mathf.Exp(-behind / CragLip);
            float ledge = CragLedge * (0.6f + 0.8f * (0.5f + 0.5f * TestGround.Noise(across / 5f, c, 191)));
            float tier = 0.35f + 0.3f * (0.5f + 0.5f * TestGround.Noise(across / 11f, c, 192));
            float face = tier * Ease(Mathf.Clamp01((lip + ledge) / CragFace + 0.5f)) + (1f - tier) * Ease(Mathf.Clamp01(lip / CragFace + 0.5f));
            float top = high * lipped + bench * (Mathf.Exp(-behind / CragBench) - lipped);
            float talus = 0.22f * high * Mathf.Exp(-Mathf.Max(-back, 0f) / (0.9f * most));
            sum += face * Mathf.Max(top, 0f) + (1f - face) * talus;
        }
        return sum;
    }

    static (float across, float high, float lip, float back) CragAt(int c, float x, float z)
    {
        var (at, half, high, facing) = Crags[c];
        float a = facing * Mathf.Deg2Rad;
        var down = new Vector2(Mathf.Sin(a), Mathf.Cos(a));
        var side = new Vector2(down.y, -down.x);
        var rel = new Vector2(x, z) - at;
        float s = Vector2.Dot(rel, side), d = -Vector2.Dot(rel, down);
        if (Mathf.Abs(s) > half * 1.5f || d < -3f * high - 10f || d > CragBench * 6f) return (s, 0f, d, d);
        float ends = 1f - Ease(Mathf.Clamp01((Mathf.Abs(s) / half - 0.55f + 0.2f * TestGround.Noise(s / 9f, c, 181)) / 0.45f));
        float tall = high * ends * (0.75f + 0.4f * (0.5f + 0.5f * TestGround.Noise(s / 8f, c, 183)));
        float bow = 0.012f * s * s / half;
        float joint = Mathf.Floor(s / CragJoint + 0.6f * TestGround.Noise(d / 6f, c, 188));
        float jag = 2.2f * TestGround.Noise(s / 7f, c, 185) + 0.9f * TestGround.Noise(s / 2.6f, c, 186) + 0.35f * TestGround.Noise(s / 0.9f, d / 1.5f, 187) + 1.1f * Hash((int)joint, c, 189);
        return (s, Mathf.Max(0f, tall), d + bow + jag, d + bow);
    }

    internal static float RockNear(float x, float z)
    {
        float most = 0f;
        for (int c = 0; c < Crags.Length; c++)
        {
            var (across, _, _, back) = CragAt(c, x, z);
            var (_, half, high, _) = Crags[c];
            float reach = back < 0f ? -back / (3.5f * high) : back / (2.5f * CragBench);
            float along = 1f - Ease(Mathf.Clamp01((Mathf.Abs(across) / half - 0.9f) / 0.4f));
            most = Mathf.Max(most, (1f - Ease(Mathf.Clamp01(reach))) * along);
        }
        return most;
    }

    static float Ridge(float z) => RidgeRise * Mathf.Exp(-Sq((z - RidgeAt) / RidgeWide));

    static float Beyond(float z)
    {
        float u = z - FallFrom;
        if (u <= -FallKnee) return 0f;
        float fall = FallSlope * (u < FallKnee ? (u + FallKnee) * (u + FallKnee) / (4f * FallKnee) : u);
        return FallMost * (1f - Mathf.Exp(-fall / FallMost));
    }
}
