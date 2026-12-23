using UnityEngine;

// The giant bird's outline as a small picture (K43): one wing's half of it, each texel how deep it is inside the outline in half spans (below 0 outside), which the shaders read in place of walking its thirty corners at every pixel (GreatShadow.hlsl), and the shadow laid on the sun's own cookie for what the pipeline lights itself.
public static class RocSquare
{
    public const int Wide = 160, Deep = 144;
    public const float Across = 1.12f, From = -0.54f, Along = 1.008f;

    static float[] made;

    public static float[] Cells
    {
        get
        {
            if (made != null) return made;
            var cells = new float[Wide * Deep];
            for (int j = 0; j < Deep; j++)
                for (int i = 0; i < Wide; i++) cells[j * Wide + i] = RocOutline.Inside(new Vector2((i + 0.5f) / Wide * Across, From + (j + 0.5f) / Deep * Along));
            return made = cells;
        }
    }

    public static float Inside(Vector2 q)
    {
        float x = Mathf.Clamp(Mathf.Abs(q.x) / Across * Wide - 0.5f, 0f, Wide - 1.001f), y = Mathf.Clamp((q.y - From) / Along * Deep - 0.5f, 0f, Deep - 1.001f);
        int i = (int)x, j = (int)y;
        var c = Cells;
        int k = j * Wide + i;
        return Mathf.Lerp(Mathf.Lerp(c[k], c[k + 1], x - i), Mathf.Lerp(c[k + Wide], c[k + Wide + 1], x - i), y - j);
    }
}
