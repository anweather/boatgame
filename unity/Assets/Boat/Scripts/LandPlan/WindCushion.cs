using System.Collections.Generic;
using UnityEngine;

// A wood in the wind is one closed cushion (#1745, WindPruned; GLOSSARY: wind cushion): where the wind keeps trees low their crowns close into one thick roof, low at the seaward edge and rising inland, no trunk to be seen and no ground between. What a tree loses in height it gains in breadth (Broader), its crown stays at least half as high as it is wide (Thick), what stands under the crown is sunk in the ground (sunk), and the roof lies along the slope (tilt), as if shorn. A few old ones stand out of it bent, as every tree does on rock, on a crest and on a cape's last metres (Alone): there they say where the wind comes from. Beside a way and where a sight is kept open a tree stays as WindPruned made it. Only broad and needled crowns close; a palm, a screwpine or a tree fern bends alone.
public static class WindCushion
{
    public const float From = 0.8f, Whole = 0.62f, Broader = 1.5f, Thick = 0.55f, Rises = 0.1f, SteepestTilt = 1.3f;
    public const float OldOnes = 0.94f, OldOnesOut = 0.6f, CapeShore = 10f, CapeBlown = 0.35f, CrestReach = 22f, CrestFalls = 0.3f, Rock = 1.75f, FromAWay = 5f;
    public const float FillFrom = 0.45f, FillEvery = 5.4f, FillOver = 7f, FillReach = 5f, HiddenFrom = 0.5f, LowCrown = 2.2f, LowWide = 0.48f, LowHigh = 0.44f;

    static readonly Dictionary<IslandPlant, float> under = new()
    {
        [IslandPlant.HillTree] = 0.5f, [IslandPlant.Candlenut] = 0.48f, [IslandPlant.Breadfruit] = 0.4f, [IslandPlant.Ironwood] = 0.3f, [IslandPlant.ButtressTree] = 0.55f, [IslandPlant.Bamboo] = 0.35f,
        [IslandPlant.Oak] = 0.35f, [IslandPlant.Hawthorn] = 0.35f, [IslandPlant.Birch] = 0.35f, [IslandPlant.RedPine] = 0.55f,
    };

    public static float Under(IslandPlant kind) => under.TryGetValue(kind, out float share) ? share : 0f;

    static readonly PlantRule lowHillTrees = new() { kind = IslandPlant.HillTree, shapes = 3, every = FillEvery, room = 0.8f, crown = 4.9f, tall = 15.5f, size = new Vector2(0.75f, 1.05f), steepest = 1.6f, fromAWay = FillOver, sunk = 0.12f };

    public static PlantRule Filler(string biome) => biome == HomePlanted.Biome ? lowHillTrees : null;

    static int Shapes(IslandPlant kind) => kind switch { IslandPlant.HillTree => 5, IslandPlant.Candlenut => 3, IslandPlant.Bamboo => 2, _ => 0 };

    public static int Stood(PlantedPiece p) => Shapes(p.kind) is > 0 and var own && p.shape >= own ? p.shape - own : p.shape;

    static byte Roofed(IslandPlant kind, byte shape) => Shapes(kind) is > 0 and var own && shape < Mathf.Min(own, 3) ? (byte)(shape + own) : shape;

    public static float Closed(float kept) => PlantFields.Step(From, Whole, kept);

    public static bool Alone(float own, float blown, float ashore, bool crest, float slope)
    {
        bool out_ = crest || slope > Rock || ashore < CapeShore && blown > CapeBlown;
        return own > (out_ ? OldOnesOut : OldOnes);
    }

    public static bool OnACrest(System.Func<Vector2, float> height, Vector2 p, float h)
    {
        for (int k = 0; k < 4; k++)
        {
            float a = k * Mathf.PI / 4f;
            var to = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * CrestReach;
            if (h - Mathf.Max(height(p + to), height(p - to)) > CrestFalls * CrestReach) return true;
        }
        return false;
    }

    public static Vector2 Tilt(Vector2 rise, Vector2 wind, float blown, float closed)
    {
        float steep = rise.magnitude;
        if (steep > SteepestTilt) rise *= SteepestTilt / steep;
        return rise * closed - wind.normalized * (Mathf.Lerp(WindPruned.Rises, Rises, closed) * blown);
    }

    public static PlantedPiece Of(PlantedPiece p, float tall, float crown, float under, Vector2 rise, Vector2 wind, float closed)
    {
        float top = tall * p.high, broad = Mathf.Lerp(1f, Broader, closed), thick = Mathf.Max(top, crown * p.size * broad * 2f * Thick);
        p.size *= broad;
        p.high = Mathf.Lerp(p.high, Mathf.Max(p.high, thick / ((1f - under) * tall)), closed);
        p.sunk = tall * p.high - top;
        if (p.sunk > tall * p.high * under * 0.7f)
        {
            if (p.kind == IslandPlant.HillTree && p.shape is (3 or 4))
            {
                p.shape -= 3;
                p.size *= LowWide;
                p.high *= LowHigh;
            }
            p.shape = Roofed(p.kind, p.shape);
        }
        p.tilt = Tilt(rise, wind, p.blown, closed);
        return p;
    }
}
