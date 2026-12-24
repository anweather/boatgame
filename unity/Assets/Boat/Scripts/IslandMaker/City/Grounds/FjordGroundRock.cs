using UnityEngine;

// The fjord test ground's bare rock (FjordGround): the glacier's trough, its spurs, ledges and slabs, the hanging valley and its notch.
public static partial class FjordGround
{
    public static float Rock(float x, float z, bool worn)
    {
        float ax = Along(Axis, z);
        float d = x - ax;
        bool east = d > 0f;
        float ad = Mathf.Abs(d);
        float reach = (east ? 292f : 305f) + Spurs(z, east ? 501 : 503);
        float rim = (east ? 345f : 405f) + Summits(x, z, east ? 505 : 506);
        float bottom = -90f + 55f * Ease(Mathf.Clamp01((z - 380f) / 260f));
        float t = ad / reach;
        float wall = bottom + (rim - bottom) * Mathf.Pow(t, Power);
        float shoulder = rim + Upland * (ad - reach) + 9f * TestGround.Noise(x / 70f, z / 70f, 507) + 3.5f * TestGround.Noise(x / 23f, z / 23f, 508);
        float rock = SoftMin(wall, shoulder, 40f);
        if (east) rock = SoftMin(rock, Hanging(x, z), 18f);
        float onWall = Ease(Mathf.Clamp01((t - 0.3f) / 0.25f)) * (1f - Ease(Mathf.Clamp01((t - 0.92f) / 0.15f)));
        float slab = Slabby(x, z);
        float ribs = 12f * Ridged(x / 110f, z / 38f, 511) + 5f * TestGround.Noise(x / 45f, z / 15f, 512) + 2f * TestGround.Noise(x / 20f, z / 6f, 515);
        float rough = 1.6f * TestGround.Noise(x / 7f, z / 7f, 513) + 0.5f * TestGround.Noise(x / 2.3f, z / 2.3f, 514);
        rock += onWall * (ribs * (1f - 0.7f * slab) + rough * (1f - 0.85f * slab));
        rock = Ledged(x, z, rock, onWall * (1f - slab));
        if (!worn) return rock;
        if (cones != null)
            foreach (var c in cones) rock -= Couloir(c.couloir, x, z, c.deep);
        rock -= Notch(x, z);
        return rock;
    }

    public static float Slabby(float x, float z)
    {
        float n = TestGround.Noise(x / 90f, z / 90f, 521) + 0.4f * TestGround.Noise(x / 30f, z / 30f, 522);
        return Ease(Mathf.Clamp01((n - 0.15f) / 0.3f));
    }

    public static float Ledged(float x, float z, float h, float on)
    {
        if (on <= 0f) return h;
        const float band = 13f;
        float tilted = h + 9f * TestGround.Noise(x / 95f, z / 95f, 532) + 3f * TestGround.Noise(x / 30f, z / 30f, 534);
        float at = tilted / band;
        int k = Mathf.FloorToInt(at);
        float f = at - k;
        float present = Hash(k, 0, 531) * 0.5f + 0.5f;
        if (present < 0.68f) return h;
        float tread = 0.25f + 0.35f * (Hash(k, 1, 531) * 0.5f + 0.5f);
        float rise = Mathf.Clamp01((f - tread) / (1f - tread));
        float stepped = (k + Mathf.Lerp(rise, Ease(rise), 0.6f)) * band - (tilted - h);
        float pinch = Ease(Mathf.Clamp01((TestGround.Noise(x / 60f, z / 45f, 533 + k) + 0.05f) / 0.35f));
        return Mathf.Lerp(h, stepped, 0.7f * pinch * on);
    }

    public static float Spurs(float z, int salt) => 38f * TestGround.Noise(z / 170f, 3.3f, salt) + 14f * TestGround.Noise(z / 60f, 7.1f, salt + 7) + 5f * TestGround.Noise(z / 23f, 5.5f, salt + 9);

    public static float Summits(float x, float z, int salt) => 45f * Ridged(z / 140f + 0.3f * TestGround.Noise(x / 90f, z / 90f, salt + 5), x / 170f, salt) + 18f * TestGround.Noise(z / 55f, x / 70f, salt + 3) - 15f;

    public static float Ridged(float x, float y, int salt) => 1f - 2f * Mathf.Abs(TestGround.Noise(x, y, salt));

    public static float Hanging(float x, float z)
    {
        float zh = HangingZ(x);
        float across = Mathf.Abs(z - zh);
        float floor = LipHeight + LipRise * (x - 640f) + 2f * TestGround.Noise(x / 40f, z / 40f, 541);
        float wall = floor + 170f * Mathf.Pow(across / 125f, 2.1f);
        return SoftMin(wall, 420f + 0.1f * across, 30f);
    }

    public static float HangingZ(float x) => 362f + 14f * Mathf.Sin(x / 70f + 0.8f) + 5f * TestGround.Noise(x / 30f, 2.5f, 542);

    public static float Notch(float x, float z)
    {
        float cut = 0f;
        var p = new Vector2(x, z);
        float d = Distance(hangingLine, p, out float along, out _);
        float deep = NotchDeep * (1f - Ease(Mathf.Clamp01(along / 110f))) + StreamDeep;
        float half = StreamHalf + 0.9f * deep;
        if (d < half + 8f) cut = Mathf.Max(cut, deep * (1f - Ease(Mathf.Clamp01(d / half))));
        if (fallLine != null)
        {
            float df = Distance(fallLine, p, out float down, out float length);
            float slot = 13f * Ease(Mathf.Clamp01(down / 20f)) * (1f - Ease(Mathf.Clamp01((down - length + 25f) / 25f)));
            float wide = 14f + 6f * Ease(Mathf.Clamp01(down / length));
            if (df < wide) cut = Mathf.Max(cut, slot * (1f - Ease(df / wide)));
        }
        return cut;
    }
}
