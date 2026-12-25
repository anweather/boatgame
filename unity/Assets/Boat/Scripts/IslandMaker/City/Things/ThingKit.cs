using System.Collections.Generic;

// The furniture kit (C146): one plain recipe for each kind of household thing, in three or four variations (sound, worn, mended, made another way or missing a piece); `Make` gives a variation's parts, the same every time.
public sealed class ThingWay
{
    public readonly string tells;
    public readonly ThingWear wear;
    public readonly int form;
    public readonly System.Action<ThingBuild, int> make;

    public ThingWay(string tells, ThingWear wear, int form, System.Action<ThingBuild, int> make)
    {
        this.tells = tells;
        this.wear = wear;
        this.form = form;
        this.make = make;
    }

    public static ThingWay[] Of(System.Action<ThingBuild, int> make, params (string tells, ThingWear wear)[] forms)
    {
        var ways = new ThingWay[forms.Length];
        for (int i = 0; i < forms.Length; i++) ways[i] = new ThingWay(forms[i].tells, forms[i].wear, i, make);
        return ways;
    }
}

public static class ThingKit
{
    static readonly Dictionary<ThingKind, ThingWay[]> Ways = Gather();

    static Dictionary<ThingKind, ThingWay[]> Gather()
    {
        var ways = new Dictionary<ThingKind, ThingWay[]>();
        ThingFurniture.Into(ways);
        ThingStores.Into(ways);
        ThingTools.Into(ways);
        ThingToys.Into(ways);
        ThingYard.Into(ways);
        HomeThingKit.Into(ways);
        return ways;
    }

    public static bool Has(ThingKind kind) => Ways.ContainsKey(kind);

    public static int Variations(ThingKind kind) => Ways[kind].Length;

    public static string Tells(ThingKind kind, int variation) => Ways[kind][Wrap(kind, variation)].tells;

    public static bool CanBackOntoWall(ThingKind kind) => kind == ThingKind.Bench;

    static int Wrap(ThingKind kind, int variation)
    {
        int n = Ways[kind].Length;
        return ((variation % n) + n) % n;
    }

    public static ThingRecipe Make(ThingKind kind, int variation, bool wall = false)
    {
        var way = Ways[kind][Wrap(kind, variation)];
        bool backed = wall && CanBackOntoWall(kind);
        var recipe = new ThingRecipe(kind, way.form, backed, backed ? way.tells + ", set with its back to a wall" : way.tells, way.wear);
        way.make(new ThingBuild(recipe), way.form);
        return recipe;
    }

    public static IEnumerable<ThingRecipe> Every()
    {
        foreach (var kind in ThingKinds.All)
        {
            for (int v = 0; v < Variations(kind); v++) yield return Make(kind, v);
            if (CanBackOntoWall(kind))
                for (int v = 0; v < Variations(kind); v++) yield return Make(kind, v, true);
        }
    }
}
