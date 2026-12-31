// The hollow's looks (HollowLook) as the kit has them: each one's name among the kit's (Id), the painting and the grain it wears, and how that painting is tinted to its colour; set beside the shared looks (CityLooks, KitGrain).
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class HollowLookPaint
{
    public const string Before = "kit.hollow-";

    public static readonly string[] Ids = HollowLook.All.Select(Id).ToArray();

    public static string Id(HollowLook l) => Before + l.name.Replace(' ', '-');

    public static Color Colour(HollowLook l) => new Color(l.r, l.g, l.b, 1f).gamma;

    public static bool Is(string look) => look.StartsWith(Before);

    public static HollowLook Said(string look) => HollowLook.All[System.Array.IndexOf(Ids, KitMesh.Outdoors(look))];

    public static KitLook Paint(HollowLook l) => l.kind switch
    {
        HollowKind.Wood => l.name == "pole" ? KitLook.Pole : KitLook.WornPlank,
        HollowKind.Cloth or HollowKind.Glow or HollowKind.Flesh or HollowKind.Day => KitLook.Cloth,
        HollowKind.Rope => KitLook.Rope,
        HollowKind.Metal => KitLook.Shell,
        HollowKind.Clay => l.smooth > 0.5f ? KitLook.Shell : KitLook.Earth,
        HollowKind.Leaf => KitLook.Flax,
        HollowKind.Water => KitLook.Resin,
        HollowKind.Straw => KitLook.Thatch,
        _ => KitLook.Stone,
    };

    public static KitStuff Grain(HollowLook l) => l.kind switch
    {
        HollowKind.Wood => GrainPaint.Timber,
        HollowKind.Cloth => GrainPaint.Cloth,
        HollowKind.Plaster => GrainPaint.Lime,
        HollowKind.Rubble => GrainPaint.Laid,
        HollowKind.Straw => GrainPaint.Straw,
        HollowKind.Rock or HollowKind.Flow or HollowKind.Paving => GrainPaint.Stone,
        _ => null,
    };

    static TintRatio Over(HollowLook l)
    {
        Color want = Colour(l), under = KitPalette.SwatchOf(Paint(l)).colour;
        return new TintRatio(want.r / under.r, want.g / under.g, want.b / under.b);
    }

    public static string[] Beside(string[] shared) => shared.Concat(Ids).ToArray();

    public static Dictionary<string, (KitLook paint, TintRatio layer)> Beside(Dictionary<string, (KitLook paint, TintRatio layer)> shared)
    {
        foreach (var l in HollowLook.All) shared[Id(l)] = (Paint(l), Over(l));
        return shared;
    }
}
