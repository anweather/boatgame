using System.Collections.Generic;
using UnityEngine;

// The castle island's woods as they are seen from far out at sea (#1823), before the island is raised: every tree a crown of eight faces, dark pines, green leaves and the pale cherries, joined to the castle's far shape.
public static class CastleFarWoods
{
    public const float Low = 0.3f, Wider = 1.25f;
    static readonly Color pine = new(0.13f, 0.19f, 0.10f), leaf = new(0.20f, 0.28f, 0.11f), bloom = new(0.88f, 0.72f, 0.75f), bud = new(0.62f, 0.36f, 0.38f), cane = new(0.30f, 0.38f, 0.15f);

    static Color? Of(CastleIsleTree t) => t switch
    {
        CastleIsleTree.BlackPine or CastleIsleTree.RedPine => pine,
        CastleIsleTree.Glossy or CastleIsleTree.Camphor or CastleIsleTree.Oak => leaf,
        CastleIsleTree.WildCherry or CastleIsleTree.Cherry or CastleIsleTree.CherryTall or CastleIsleTree.OldCherry => bloom,
        CastleIsleTree.CherryBud => bud,
        CastleIsleTree.Bamboo => cane,
        _ => null,
    };

    public static FarRock With(FarRock castle, CastleIsleWoods woods) => With(castle, woods.all);

    public static FarRock With(FarRock castle, IEnumerable<CastleIsleWoods.Stand> woods)
    {
        var at = new List<Vector3>(castle.at);
        var ways = new List<Vector3>(castle.ways);
        var colours = new List<Color>(castle.colours);
        var tris = new List<int>(castle.tris);
        foreach (var s in woods)
        {
            if (s.when == CastleIsleWoods.Before || Of(s.tree) is not { } c) continue;
            float high = CastlePlants.High(s.tree) * s.size, wide = CastlePlants.Wide(s.tree) * s.size * 0.5f * Wider, bright = 1f + 0.18f * s.tone;
            int first = at.Count;
            void Corner(Vector3 off, Vector3 way, float light)
            {
                at.Add(s.at + off);
                ways.Add(way.normalized);
                colours.Add(new Color(c.r * bright * light, c.g * bright * light, c.b * bright * light, 0f));
            }
            Corner(new Vector3(0f, high, 0f), Vector3.up, 1.1f);
            Corner(new Vector3(0f, high * Low, 0f), Vector3.down, 0.55f);
            for (int k = 0; k < 4; k++)
            {
                float a = s.turn + k * Mathf.PI * 0.5f;
                var round = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                Corner(round * wide + new Vector3(0f, high * (0.62f + 0.08f * (k % 2)), 0f), round + Vector3.up * 0.5f, 0.9f);
            }
            for (int k = 0; k < 4; k++)
            {
                int p = first + 2 + k, q = first + 2 + (k + 1) % 4;
                tris.AddRange(new[] { first, q, p, first + 1, p, q });
            }
        }
        return new FarRock { at = at.ToArray(), ways = ways.ToArray(), colours = colours.ToArray(), tris = tris.ToArray(), bare = castle.bare };
    }
}
