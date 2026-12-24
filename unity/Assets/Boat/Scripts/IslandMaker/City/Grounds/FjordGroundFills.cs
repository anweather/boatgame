using UnityEngine;

// What lies on the fjord test ground's rock (FjordGround): the scree cones and their chutes, the fan at the fall's foot.
public static partial class FjordGround
{
    static float ConeAt(FjordCone c, float d)
    {
        if (d >= c.toe) return Water - ConeUnder * (d - c.toe);
        return c.top - d * (Repose - c.eases * d);
    }

    public static float ConeDistance(FjordCone c, float x, float z)
    {
        var away = new Vector2(x, z) - c.apex;
        float along = Vector2.Dot(away, c.down);
        float across = c.down.x * away.y - c.down.y * away.x;
        float narrow = 1.15f + 0.25f * TestGround.Noise(along / 40f, c.apex.y / 50f, 631);
        float lobe = 1f + 0.12f * TestGround.Noise(Mathf.Atan2(across, along + 1f) * 3f, c.apex.x / 40f, 632);
        return Mathf.Sqrt(along * along + narrow * narrow * across * across) * lobe;
    }

    static float Chutes(FjordCone c, float x, float z, float d)
    {
        if (d < 8f || d > c.toe) return 0f;
        float sum = 0f;
        var away = new Vector2(x, z) - c.apex;
        for (int k = 0; k < 3; k++)
        {
            float a = (Hash((int)c.apex.x, (int)c.apex.y, 621 + k) * 0.5f + 0.5f) * 6.2832f;
            var along = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            float ahead = Vector2.Dot(away, along);
            if (ahead <= 0f) continue;
            float wander = 3f * TestGround.Noise(ahead / 14f, k, 622);
            float side = Mathf.Abs(along.x * away.y - along.y * away.x + wander);
            float reach = 1f - Ease(Mathf.Clamp01((ahead - c.toe * (0.55f + 0.4f * (Hash(k, (int)c.apex.y, 623) * 0.5f + 0.5f))) / 10f));
            float channel = -1.1f * (1f - Ease(Mathf.Clamp01(side / 2.2f)));
            float levee = 0.45f * Mathf.Exp(-Mathf.Pow((side - 3.5f) / 1.4f, 2f));
            sum += (channel + levee) * reach * Ease(Mathf.Clamp01((d - 8f) / 10f));
        }
        return sum;
    }

    static float Fan(float x, float z)
    {
        var apex = fallLine[fallLine.Length - 1];
        float d = Vector2.Distance(new Vector2(x, z), apex);
        float s = fanTop - FanSlope * d + 0.4f * TestGround.Noise(x / 17f, z / 17f, 581);
        float shore = fanTop / FanSlope;
        if (d > shore) s = Water - FanUnder * (d - shore);
        float sd = Distance(fanStream, new Vector2(x, z), out _, out _);
        s -= StreamDeep * (1f - Ease(Mathf.Clamp01(sd / (StreamHalf + 4f))));
        return s;
    }

    static float Couloir(Vector2[] line, float x, float z, float most)
    {
        var first = line[0];
        var last = line[line.Length - 1];
        float minX = Mathf.Min(first.x, last.x) - 40f, maxX = Mathf.Max(first.x, last.x) + 40f;
        float minZ = Mathf.Min(first.y, last.y) - 60f, maxZ = Mathf.Max(first.y, last.y) + 60f;
        if (x < minX || x > maxX || z < minZ || z > maxZ) return 0f;
        float d = Distance(line, new Vector2(x, z), out float along, out float length);
        float t = along / length;
        float deep = most * Ease(Mathf.Clamp01(t / 0.3f)) * (1f - Ease(Mathf.Clamp01((t - 0.75f) / 0.25f)));
        deep *= 0.8f + 0.4f * (TestGround.Noise(along / 25f, most, 591) * 0.5f + 0.5f);
        float half = 6f + 0.8f * deep;
        if (d >= half) return 0f;
        float v = d / half;
        return deep * (1f - v * v * (3f - 2f * v));
    }
}
