using System.Collections.Generic;
using UnityEngine;

// A wood in the wind is one closed cushion (#1745, WindPruned; GLOSSARY: wind cushion): where the wind keeps trees low their crowns close into one thick roof, low at the seaward edge and rising inland, no trunk to be seen and no ground between. What a tree loses in height it gains in breadth (Broader), its crown stays at least half as high as it is wide (Thick), what stands under the crown is sunk in the ground (sunk), and the roof lies along the slope (tilt), as if shorn. A few old ones stand out of it bent, as every tree does on rock, on a crest and on a cape's last metres (Alone): there they say where the wind comes from. Beside a way and where a sight is kept open a tree stays as WindPruned made it. Only broad and needled crowns close; a palm, a screwpine or a tree fern bends alone.
public static class WindCushion
{
    public const float From = 0.8f, Whole = 0.62f, BlownFrom = 0.4f, BlownWhole = 0.6f, Broader = 1.5f, Thick = 0.55f, Rises = 0.1f, SteepestTilt = 1.6f;
    public const float EdgeReach = 10f, EdgeOfAWood = 14f, WoodBroader = 1.7f, EdgeBreaks = 1.1f, ShoreLeans = 1.3f, OldOnes = 0.86f, OldOnesOut = 0.15f, OldTaller = 2.8f, OldLeans = 0.4f, CapeShore = 12f, CapeBlown = 0.35f, CrestReach = 22f, CrestFalls = 0.16f, Rock = 2.2f, FromAWay = 5f;
    public const float FillFrom = 0.38f, FillEvery = 4.2f, FillOver = 7f, FillReach = 7f, HiddenFrom = 0.5f, FillsAtLeast = 0.67f, LowCrown = 2.2f, Buried = 0.7f, LowWide = 0.48f, LowHigh = 0.44f;

    static readonly Dictionary<IslandPlant, float> under = new()
    {
        [IslandPlant.HillTree] = 0.52f, [IslandPlant.Candlenut] = 0.5f, [IslandPlant.Breadfruit] = 0.4f, [IslandPlant.Ironwood] = 0.3f, [IslandPlant.ButtressTree] = 0.42f, [IslandPlant.Bamboo] = 0.35f,
        [IslandPlant.Oak] = 0.42f, [IslandPlant.Hawthorn] = 0.48f, [IslandPlant.Birch] = 0.35f, [IslandPlant.RedPine] = 0.55f,
    };

    public static float Under(IslandPlant kind) => under.TryGetValue(kind, out float share) ? share : 0f;

    static readonly PlantRule lowHillTrees = new() { kind = IslandPlant.HillTree, shapes = 3, every = FillEvery, room = 0.8f, crown = 4.9f, tall = 15.5f, size = new Vector2(0.86f, 1.12f), steepest = 1.6f, fromAWay = FillOver, sunk = 0.12f };

    public static PlantRule Filler(string biome) => biome == HomePlanted.Biome ? lowHillTrees : null;

    static int Shapes(IslandPlant kind) => kind switch { IslandPlant.HillTree => 5, IslandPlant.Candlenut => 3, IslandPlant.Bamboo => 2, _ => 0 };

    public static bool IsRoof(IslandPlant kind, int shape) => Shapes(kind) is > 0 and var own && shape >= own;

    public static int Stood(PlantedPiece p) => IsRoof(p.kind, p.shape) ? p.shape - Shapes(p.kind) : p.shape;

    static byte Roofed(IslandPlant kind, byte shape) => Shapes(kind) is > 0 and var own && shape < Mathf.Min(own, 3) ? (byte)(shape + own) : shape;

    public static float Closed(float kept, float blown) => Mathf.Max(PlantFields.Step(From, Whole, kept), PlantFields.Step(BlownFrom, BlownWhole, blown));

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

    public static (float under, float reach) Wood(ForestTrees.Kind kind) => kind switch
    {
        ForestTrees.Kind.Timber => (0.66f, 0.25f),
        ForestTrees.Kind.Pine => (0.74f, 0.22f),
        ForestTrees.Kind.Aspen => (0.6f, 0.21f),
        _ => default,
    };

    public static float Reach(ForestTrees.Tree t) => t.sunk > 0f ? Wood(t.kind).reach * WoodBroader * t.height / t.kept : 0f;

    public static ForestTrees.Tree Of(ForestTrees.Tree t, Vector2 rise, Vector2 wind, bool crest)
    {
        var (under, reach) = Wood(t.kind);
        float closed = t.blown > 0f ? Closed(t.kept, t.blown) : 0f;
        if (under <= 0f || closed <= 0f || TrueSize.Dead(t.tip.x, t.tip.z) || Alone(WindGrown.Own(t.Local), t.blown, float.MaxValue, crest, rise.magnitude)) return t;
        float was = t.height / t.kept, thick = Mathf.Max(t.height, was * reach * WoodBroader * 2f * Thick);
        t.broad = Mathf.Lerp(1f, WoodBroader / Mathf.Sqrt(t.kept), closed);
        t.sunk = Mathf.Lerp(0f, Mathf.Max(t.height, thick / (1f - under)) - t.height, closed);
        t.roofed = t.sunk > (t.height + t.sunk) * under * Buried;
        t.tilt = Tilt(rise, wind, t.blown, closed);
        return t;
    }

    public static bool OnAnEdge(System.Func<Vector2, float> height, Vector2 p, float h, float reach)
    {
        for (int k = 0; k < 8; k++)
        {
            float a = k * Mathf.PI / 4f;
            var to = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * reach;
            float on = height(p + to), back = height(p - to);
            if (Mathf.Min(on, back) < 0f || 2f * h - on - back > EdgeBreaks * reach) return true;
        }
        return false;
    }

    public static Vector2 Bent(float blown, Vector2 wind) => blown <= WindPruned.Unfelt ? Vector2.zero : -wind.normalized * (ShoreLeans * blown);

    static float Gentler(float back, float on) => back * on <= 0f ? 0f : Mathf.Abs(back) < Mathf.Abs(on) ? back : on;

    public static Vector2 Rise(System.Func<Vector2, float> height, Vector2 p, float h)
    {
        const float far = 6f;
        float Along(Vector2 way) => Gentler((h - height(p - way * far)) / far, (height(p + way * far) - h) / far);
        return new Vector2(Along(new Vector2(1f, 0f)), Along(new Vector2(0f, 1f)));
    }

    public static PlantedPiece Old(PlantedPiece p, float high, Vector2 wind)
    {
        p.high = Mathf.Min(high, p.high * OldTaller);
        var toward = -wind.normalized * (OldLeans * p.blown);
        p.up = new Vector3(p.up.x / p.up.y + toward.x, 1f, p.up.z / p.up.y + toward.y).normalized;
        return p;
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
        if (p.sunk > tall * p.high * under * Buried)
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
