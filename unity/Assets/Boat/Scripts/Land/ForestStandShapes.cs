using System.Collections.Generic;
using UnityEngine;

// The forest island's trees' shapes and shade (B150, B213), the half the core holds: how far they are drawn whole and how far each kind shades the ground, the shade the standing trees cast, and every kind's whole and plain shape made once; laying and drawing them is ForestStand.cs.
public sealed partial class ForestStand
{
    public const float Whole = TreeLevels.ForestWholeTo, Square = TreeLevels.Square, ShadowReach = PalmStand.ShadowReach, FootShade = 1.5f, TimberShade = 6f, ResinShade = 8f, PineShade = 5f, SpruceShade = 3.5f, AspenShade = 3.5f, LowDrawn = TreeLevels.LowGrowthTo, ShrubWhole = TreeLevels.ShrubWholeTo;
    static readonly int Kinds = System.Enum.GetValues(typeof(ForestTrees.Kind)).Length;
    static readonly ForestTrees.Kind[] roofs = { ForestTrees.Kind.Timber, ForestTrees.Kind.Pine, ForestTrees.Kind.Aspen };
    static readonly int Slots = Kinds + (TrueSize.On ? 1 + roofs.Length : 0);

    public static int SlotOf(ForestTrees.Tree t) => TrueSize.On && t.kind == ForestTrees.Kind.Timber && TrueSize.Dead(t.tip.x, t.tip.z) ? Kinds : t.roofed ? Kinds + 1 + System.Array.IndexOf(roofs, t.kind) : (int)t.kind;

    static ForestTrees.Kind KindOf(int slot) => slot < Kinds ? (ForestTrees.Kind)slot : slot == Kinds ? ForestTrees.Kind.Windfall : roofs[slot - Kinds - 1];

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
            var w = new ForestShapes.Shape[Slots];
            var p = new ForestShapes.Shape[Slots];
            for (int k = 0; k < Kinds; k++)
            {
                w[k] = ForestShapes.Of((ForestTrees.Kind)k, true);
                p[k] = ForestShapes.Of((ForestTrees.Kind)k, false);
            }
            if (Slots > Kinds) (w[Kinds], p[Kinds]) = (ForestShapes.Snag(true), ForestShapes.Snag(false));
            for (int k = Kinds + 1; k < Slots; k++) (w[k], p[k]) = (ForestShapes.Roofed(KindOf(k), true), ForestShapes.Roofed(KindOf(k), false));
            plainShapes = p;
            wholeShapes = w;
        }
    }
}
