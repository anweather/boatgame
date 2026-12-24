// The hollow's looks (HollowLook) as the kit has them: each one's name among the kit's (Id), the painting and the grain it wears, and how that painting is tinted to its colour; set beside the shared looks (CityLooks, KitGrain).
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public readonly partial struct HollowLook
{
    public const string Before = "kit.hollow-";

    public static readonly string[] Ids = All.Select(l => l.Id).ToArray();

    public string Id => Before + name.Replace(' ', '-');

    public Color Colour => new Color(r, g, b, 1f).gamma;

    public static bool Is(string look) => look.StartsWith(Before);

    public static HollowLook Said(string look) => All[System.Array.IndexOf(Ids, KitMesh.Outdoors(look))];

    public KitLook Paint => kind switch
    {
        HollowKind.Wood => name == "pole" ? KitLook.Pole : KitLook.WornPlank,
        HollowKind.Cloth or HollowKind.Glow or HollowKind.Flesh or HollowKind.Day => KitLook.Cloth,
        HollowKind.Rope => KitLook.Rope,
        HollowKind.Metal => KitLook.Shell,
        HollowKind.Clay => smooth > 0.5f ? KitLook.Shell : KitLook.Earth,
        HollowKind.Leaf => KitLook.Flax,
        HollowKind.Water => KitLook.Resin,
        HollowKind.Straw => KitLook.Thatch,
        _ => KitLook.Stone,
    };

    public KitStuff Grain => kind switch
    {
        HollowKind.Wood => GrainPaint.Timber,
        HollowKind.Cloth => GrainPaint.Cloth,
        HollowKind.Plaster => GrainPaint.Plaster,
        HollowKind.Straw => GrainPaint.Straw,
        HollowKind.Rock or HollowKind.Flow or HollowKind.Rubble or HollowKind.Paving => GrainPaint.Stone,
        _ => null,
    };

    TintRatio Over
    {
        get
        {
            Color want = Colour, under = KitPalette.SwatchOf(Paint).colour;
            return new TintRatio(want.r / under.r, want.g / under.g, want.b / under.b);
        }
    }

    public static string[] Beside(string[] shared) => shared.Concat(Ids).ToArray();

    public static Dictionary<string, (KitLook paint, TintRatio layer)> Beside(Dictionary<string, (KitLook paint, TintRatio layer)> shared)
    {
        foreach (var l in All) shared[l.Id] = (l.Paint, l.Over);
        return shared;
    }
}
