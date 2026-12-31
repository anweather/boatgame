using UnityEngine;

// The tones of a living land's ground (IslandGroundCovers.Lived) worked out once a cell of it and read between cells (#1807), for the ground asks at more than a million points: each cell keeps how much of the ground's own colour is left and what is laid over it, which is all a row of blends comes to. Made on the island's worker, over all its cores.
public sealed class LivedTones
{
    readonly GrownLand grown;
    readonly float[] own;
    readonly Color[] laid;

    public LivedTones(string biome, int seed, GrownLand grown, ILivingGround living, System.Func<Vector2, IslandGround> lookAt)
    {
        this.grown = grown;
        (own, laid) = (new float[grown.grown.Length], new Color[grown.grown.Length]);
        GridRows.Each(grown.high, j =>
        {
            for (int i = 0; i < grown.wide; i++)
            {
                var p = grown.from + new Vector2(i, j) * grown.cell;
                int c = j * grown.wide + i;
                own[c] = 1f;
                var here = living.At(p);
                if (!here.any) continue;
                var look = lookAt(p);
                if (!IslandGroundCovers.Earthy(look)) look = IslandGround.Low;
                laid[c] = IslandGroundCovers.Lived(biome, seed, look, Color.black, p, here);
                own[c] = IslandGroundCovers.Lived(biome, seed, look, Color.white, p, here).r - laid[c].r;
            }
        });
    }

    public Color At(IslandGround look, Color colour, Vector2 p)
    {
        if (!IslandGroundCovers.Earthy(look)) return colour;
        float x = (p.x - grown.from.x) / grown.cell, y = (p.y - grown.from.y) / grown.cell;
        if (x < 0f || y < 0f || x >= grown.wide - 1 || y >= grown.high - 1) return colour;
        int i = (int)x, j = (int)y, c = j * grown.wide + i;
        float u = x - i, v = y - j, a = (1f - u) * (1f - v), b = u * (1f - v), d = (1f - u) * v, e = u * v;
        float left = own[c] * a + own[c + 1] * b + own[c + grown.wide] * d + own[c + grown.wide + 1] * e;
        Color q = laid[c], r = laid[c + 1], s = laid[c + grown.wide], t = laid[c + grown.wide + 1];
        return new Color(colour.r * left + q.r * a + r.r * b + s.r * d + t.r * e, colour.g * left + q.g * a + r.g * b + s.g * d + t.g * e, colour.b * left + q.b * a + r.b * b + s.b * d + t.b * e, colour.a);
    }
}
