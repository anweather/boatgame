using UnityEngine;

// The rock pools of the coastal test ground (CoastalGround).
public static partial class CoastalGround
{
    public static bool Pool(float x, float z, out float surface, out float bottom)
    {
        surface = float.NegativeInfinity;
        bottom = float.MaxValue;
        const float cell = 7f;
        int ci = Mathf.FloorToInt(x / cell), cj = Mathf.FloorToInt(z / cell);
        bool any = false;
        for (int dj = -1; dj <= 1; dj++)
            for (int di = -1; di <= 1; di++)
            {
                int i = ci + di, j = cj + dj;
                if (TestGround.Hash(i, j, 651) < 0.05f) continue;
                var at = new Vector2((i + 0.5f + 0.35f * TestGround.Hash(i, j, 652)) * cell, (j + 0.5f + 0.35f * TestGround.Hash(i, j, 653)) * cell);
                float rx = 1.1f + 1.4f * (TestGround.Hash(i, j, 654) * 0.5f + 0.5f), rz = rx * (0.5f + 0.45f * (TestGround.Hash(i, j, 655) * 0.5f + 0.5f));
                float turn = TestGround.Hash(i, j, 656) * Mathf.PI;
                float c = Mathf.Cos(turn), s = Mathf.Sin(turn);
                float dx = x - at.x, dz = z - at.y;
                float wob = 1f + 0.18f * TestGround.Noise(x / 0.9f, z / 0.9f, 657);
                float u = (c * dx + s * dz) / rx * wob, v = (-s * dx + c * dz) / rz * wob;
                float r2 = u * u + v * v;
                if (r2 >= 1f) continue;
                if (!PoolHolds(at, rx, out float rim)) continue;
                float depth = 0.22f + 0.35f * (TestGround.Hash(i, j, 658) * 0.5f + 0.5f);
                float level = rim - 0.035f;
                surface = Mathf.Max(surface, level);
                bottom = Mathf.Min(bottom, level - depth * (1f - r2));
                any = true;
            }
        return any;
    }

    static bool PoolHolds(Vector2 at, float r, out float rim)
    {
        rim = float.MaxValue;
        var middle = Shaped(at.x, at.y);
        if (middle.part != CoastalPart.Platform || middle.edge < 3f || middle.height < Water + 0.12f || middle.height > 1.3f) return false;
        for (int k = 0; k < 8; k++)
        {
            float a = k * Mathf.PI / 4f;
            var p = Shaped(at.x + Mathf.Cos(a) * r * 1.1f, at.y + Mathf.Sin(a) * r * 1.1f);
            if (p.part != CoastalPart.Platform) return false;
            rim = Mathf.Min(rim, p.height);
        }
        return rim > Water + 0.1f;
    }
}
