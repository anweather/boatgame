using UnityEngine;

// What the white salt city's outdoor works share: their stuffs, their levels and the paving laid on a place.
public static class SaltOutdoors
{
    public const string Block = SaltParts.Block, Pillar = SaltParts.Pillar, Sand = SaltParts.Sand, Palm = SaltParts.Palm, Grey = SaltParts.GreyPalm, Old = SaltParts.Old, Rose = SaltParts.Rose, Pink = SaltParts.Pink, Deep = SaltParts.Deep, Bush = SaltParts.Bush, Frond = SaltParts.Frond, Linen = CityLooks.Linen, Rope = CityLooks.Rope;
    public const float Datum = 10f, Land = SaltGround.Land, Quayside = SaltQuarter.Quayside;

    public static float U(int seed, int k, int salt) => SaltParts.U(seed, k, salt);

    public static void Paving(SaltYard y, float x0, float z0, float x1, float z1, float up, float tile, int seed, bool alongZ, string a = Old, string b = Sand, float gone = 0.015f)
    {
        var s = new SaltParts.Shape(y.r, GrownShown.Whole);
        float across = alongZ ? x1 - x0 : z1 - z0, run = alongZ ? z1 - z0 : x1 - x0;
        int rows = Mathf.Max(1, Mathf.RoundToInt(run / (tile * 0.72f))), columns = Mathf.Max(1, Mathf.RoundToInt(across / tile));
        for (int j = 0; j < rows; j++)
            for (int i = -1; i < columns; i++)
            {
                float shift = j % 2 == 0 ? 0f : 0.5f, u0 = Mathf.Clamp01((i + shift) / columns), u1 = Mathf.Clamp01((i + 1f + shift) / columns);
                if (u1 - u0 < 0.01f) continue;
                float edge = Mathf.Abs((u0 + u1) * 0.5f - 0.5f) * 2f, r = U(seed, i * 57 + j, 8801);
                if (r < gone * (0.3f + edge)) continue;
                Vector2 mid = alongZ ? new Vector2(x0 + across * (u0 + u1) * 0.5f, z0 + run * (j + 0.5f) / rows) : new Vector2(x0 + run * (j + 0.5f) / rows, z0 + across * (u0 + u1) * 0.5f);
                if (Vector2.Distance(mid, SaltGround.Dome) < 5.6f) continue;
                float g = 0.016f, high = up + 0.02f + 0.012f * U(seed, i * 57 + j, 8803), v0 = run * j / rows + g, v1 = run * (j + 1f) / rows - g, c0 = across * u0 + g, c1 = across * u1 - g;
                string look = r > 0.985f ? Rose : r > 0.86f ? Pillar : r < 0.16f + 0.2f * (1f - edge) ? a : b;
                Vector3 P(float c, float v) => alongZ ? y.W(x0 + c, high, z0 + v) : y.W(x0 + v, high, z0 + c);
                s.Face(look, Vector3.up, P(c0, v0), P(c1, v0), P(c1, v1), P(c0, v1));
            }
    }
}
