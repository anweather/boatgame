using System.Collections.Generic;
using UnityEngine;

// The forest island's trees' shapes and shade (B150, B213), the half the core holds: how far they are drawn whole and how far each kind shades the ground, the shade the standing trees cast, and every kind's whole and plain shape made once; laying and drawing them is ForestStand.cs.
public sealed partial class ForestStand
{
    public const float Whole = TreeLevels.ForestWholeTo, Square = TreeLevels.Square, ShadowReach = PalmStand.ShadowReach, FootShade = 1.5f, TimberShade = 6f, ResinShade = 8f, PineShade = 5f, SpruceShade = 3.5f, AspenShade = 3.5f, LowDrawn = TreeLevels.LowGrowthTo, ShrubWhole = TreeLevels.ShrubWholeTo;
    static readonly int Kinds = System.Enum.GetValues(typeof(ForestTrees.Kind)).Length;

    public static bool Shades(ForestTrees.Kind kind) => !ForestTrees.Low(kind) || kind == ForestTrees.Kind.Sapling;

    public static List<PalmPlan.Standing> Shade(List<ForestTrees.Tree> trees)
    {
        var shade = new List<PalmPlan.Standing>();
        foreach (var t in trees)
        {
            if (!ForestTrees.Standing(t.kind)) continue;
            shade.Add(new PalmPlan.Standing
            {
                foot = new Vector2(t.foot.x, t.foot.z),
                crown = new Vector2(t.tip.x, t.tip.z),
                footReach = t.Across * FootShade,
                crownReach = t.kind switch { ForestTrees.Kind.Resin => ResinShade, ForestTrees.Kind.Pine => PineShade, ForestTrees.Kind.Spruce => SpruceShade, ForestTrees.Kind.Aspen => AspenShade, _ => TimberShade },
            });
        }
        return shade;
    }

    public const int SolidTrunksForest = 0;

    static ForestShapes.Shape[] wholeShapes, plainShapes;
    static readonly object shaping = new();

    public static void Prepare()
    {
        lock (shaping)
        {
            if (wholeShapes != null) return;
            var w = new ForestShapes.Shape[Kinds];
            var p = new ForestShapes.Shape[Kinds];
            for (int k = 0; k < Kinds; k++)
            {
                w[k] = ForestShapes.Of((ForestTrees.Kind)k, true);
                p[k] = ForestShapes.Of((ForestTrees.Kind)k, false);
            }
            plainShapes = p;
            wholeShapes = w;
        }
    }
}
