using UnityEngine;

// What frost has drawn on the tundra ground: the polygons between ice wedges, the net they lie on, the frost boils.
public static class TundraFrost
{
    public static float Polygons(float x, float z, float lowness, out float trough, out float centre, out int cell, out Vector2 seed, out float inner, out float sharp)
    {
        float older = Mathf.Clamp01(TestGround.Patch(x, z, 75f, 621) * 1.15f);
        float edge = Net(x, z, TundraGround.PolygonCell, 601, out cell, out seed, out float crack, out float across);
        bool second = crack < edge;
        float d = second ? crack : edge;
        inner = d;
        float faint = 0.45f + 0.55f * TestGround.Patch(x, z, 70f, 642);
        float strength = (second ? 0.6f + 0.25f * older : 1f) * (0.85f + 0.3f * (0.5f + 0.5f * TestGround.Hash(cell, 3, 631))) * faint;
        sharp = faint;
        float middle = Mathf.Clamp01((across - 8f) / 20f);
        float low = -0.32f * (1f - TundraGround.Ease(Mathf.Clamp01(d / 1f))) + 0.34f * Mathf.Exp(-TundraGround.Sq((d - 1.7f) / 0.85f)) - (0.14f + 0.12f * middle) * TundraGround.Ease(Mathf.Clamp01((d - 2.6f) / 3.5f));
        float high = -0.62f * (1f - TundraGround.Ease(Mathf.Clamp01(d / 2.6f))) + (0.14f + 0.12f * middle) * TundraGround.Ease(Mathf.Clamp01((d - 1.5f) / 7f));
        trough = (1f - TundraGround.Ease(Mathf.Clamp01(d / 2.2f))) * strength;
        centre = TundraGround.Ease(Mathf.Clamp01((d - 3f) / 3.5f));
        return Mathf.Lerp(high, low, lowness) * strength;
    }

    public static float Net(float x, float z, float size, int salt, out int cell, out Vector2 seed, out float crack, out float across)
    {
        float wx = x + 0.12f * size * TestGround.Noise(x / (size * 1.3f), z / (size * 1.3f), salt + 1) + 0.04f * size * TestGround.Noise(x / (size * 0.35f), z / (size * 0.35f), salt + 3);
        float wz = z + 0.12f * size * TestGround.Noise(x / (size * 1.3f), z / (size * 1.3f), salt + 2) + 0.04f * size * TestGround.Noise(x / (size * 0.35f), z / (size * 0.35f), salt + 4);
        var p = new Vector2(wx, wz);
        int ci = Mathf.FloorToInt(wx / size), cj = Mathf.FloorToInt(wz / size);
        var points = new Vector2[25];
        int n = 0, best = 0, bi = 0, bj = 0;
        float nearest = float.MaxValue;
        for (int dj = -2; dj <= 2; dj++)
            for (int di = -2; di <= 2; di++)
            {
                int i = ci + di, j = cj + dj;
                if (TestGround.Hash(i, j, salt + 9) > 0.62f) continue;
                var q = new Vector2((i + 0.5f + 0.48f * TestGround.Hash(i, j, salt)) * size, (j + 0.5f + 0.48f * TestGround.Hash(i, j, salt + 7)) * size);
                float dd = (q - p).sqrMagnitude;
                if (dd < nearest) { nearest = dd; best = n; bi = i; bj = j; }
                points[n++] = q;
            }
        var a = points[best];
        cell = bi * 7919 + bj;
        seed = a;
        float edge = float.MaxValue, far = 0f;
        for (int k = 0; k < n; k++)
        {
            if (k == best) continue;
            var b = points[k];
            var ab = b - a;
            float len = ab.magnitude;
            if (len > 3f * size) continue;
            edge = Mathf.Min(edge, Vector2.Dot(p - (a + b) * 0.5f, -ab / len));
            far = Mathf.Max(far, len);
        }
        float nearestOther = float.MaxValue;
        for (int k = 0; k < n; k++) if (k != best) nearestOther = Mathf.Min(nearestOther, (points[k] - a).magnitude);
        across = nearestOther;
        float older = Mathf.Clamp01(TestGround.Patch(a.x, a.y, 75f, 621) * 1.15f);
        float split = 0.5f + 0.5f * TestGround.Hash(bi, bj, salt + 11);
        float chance = Mathf.Clamp01(0.25f + 0.55f * older + 0.5f * Mathf.Clamp01((across - 18f) / 12f));
        crack = float.MaxValue;
        if (split < chance)
        {
            float turn = Mathf.PI * (0.5f + 0.5f * TestGround.Hash(bi, bj, salt + 12));
            var along = new Vector2(Mathf.Cos(turn), Mathf.Sin(turn));
            var normal = new Vector2(-along.y, along.x);
            var o1 = a + along * (0.25f * size * TestGround.Hash(bi, bj, salt + 13)) + normal * (0.2f * size * TestGround.Hash(bi, bj, salt + 14));
            float s1 = Vector2.Dot(p - o1, normal);
            crack = Mathf.Abs(s1);
            if (split < chance * 0.45f)
            {
                var o2 = o1 + along * (0.3f * size * TestGround.Hash(bi, bj, salt + 15));
                float s2 = Vector2.Dot(p - o2, along);
                if (s1 * TestGround.Hash(bi, bj, salt + 16) > 0f) crack = Mathf.Min(crack, Mathf.Abs(s2));
            }
        }
        return Mathf.Max(0f, edge);
    }

    public static float Boil(float x, float z, float dry, out float rise)
    {
        const float size = 6.5f;
        rise = 0f;
        int ci = Mathf.FloorToInt(x / size), cj = Mathf.FloorToInt(z / size);
        float most = 0f;
        for (int dj = -1; dj <= 1; dj++)
            for (int di = -1; di <= 1; di++)
            {
                int i = ci + di, j = cj + dj;
                if (TestGround.Hash(i, j, 651) * 0.5f + 0.5f > 0.7f * dry * TestGround.Patch(i * size, j * size, 28f, 656)) continue;
                var q = new Vector2((i + 0.5f + 0.4f * TestGround.Hash(i, j, 652)) * size, (j + 0.5f + 0.4f * TestGround.Hash(i, j, 653)) * size);
                float u = 0.5f + 0.5f * TestGround.Hash(i, j, 654);
                float radius = 0.5f + 1.4f * u * u;
                float r = Vector2.Distance(new Vector2(x, z), q) / radius * (1f + 0.15f * TestGround.Noise(x / 0.6f, z / 0.6f, 655));
                if (r >= 1.2f) continue;
                float on = 1f - TundraGround.Ease(Mathf.Clamp01((r - 0.75f) / 0.35f));
                if (on > most) { most = on; rise = 0.07f * (1f - r * r) * on; }
            }
        return most;
    }
}
