using UnityEngine;

// The home island's plants' kinds and shapes (B212), the half the core holds: each kind's square, reach and looks (small, under the open sky, shadowless, its flora), the beach's and inland plants' kinds as the stand's, how a wind flicks the leaves over, and every kind's shape made once; drawing them is PlantStand.cs.
public sealed partial class PlantStand
{
    public enum Kind { Vine, SeaGrass, Driftwood, Weed, Shells, Bush, FloweringBush, Screwpine, Fern, Thicket, FallenPalm, RottenPalm }

    public const float Square = 48f, Low = TreeLevels.PlantsLowTo, High = TreeLevels.PlantsHighTo, WholeTo = 45f, MiddleTo = 110f, AfarTo = 500f;
    public const int MiddleFaces = 280, AfarFaces = 150;
    public const float OpenSkyFoot = 1f;
    public const float FlashCalm = 0.055f, FlashGale = 0.095f, Glossiest = 0f;

    public static Vector4 Flash;

    public static Vector4 FlashOf(SwayPlan.Now wind) => new Vector4(Mathf.Clamp01((wind.flapSlow + wind.flapFast - FlashCalm) / (FlashGale - FlashCalm)), wind.slowPhase, 0f, 0f);
    const int Forms = 3;
    static readonly int Kinds = System.Enum.GetValues(typeof(Kind)).Length;

    public static bool Small(Kind k) => k == Kind.Vine || k == Kind.SeaGrass || k == Kind.Weed || k == Kind.Shells || k == Kind.Fern;

    public static bool UnderOpenSky(Kind k) => k <= Kind.Shells;

    public static bool Shadowless(Kind k) => Small(k) || k == Kind.Bush || k == Kind.FloweringBush || k == Kind.Thicket;

    public static bool SeenAfar(Kind k) => InMiddle(k) || (k is Kind.Bush or Kind.FloweringBush or Kind.Screwpine) && PlantAfarKept.Has(FormOf(k), out _);

    public static bool InMiddle(Kind k) => k == Kind.Thicket && !TreeLevels.Off;

    public static string FormOf(Kind k) => $"plant {k} 0 1";

    public static ForestShapes.Shape Afar(Kind k, ForestShapes.Shape whole) => InMiddle(k) ? PlantAfar.Seen(whole, AfarFaces) : PlantAfarKept.Of(FormOf(k), whole, () => whole);

    public static ForestShapes.Shape Middle(ForestShapes.Shape whole) => PlantAfar.Seen(whole, MiddleFaces);

    public static FloraKind? Flora(Kind k) => k switch
    {
        Kind.Vine => FloraKind.MorningGlory,
        Kind.SeaGrass => FloraKind.SeaGrassTuft,
        Kind.Bush => FloraKind.Bush,
        Kind.FloweringBush => FloraKind.FloweringBush,
        Kind.Screwpine => FloraKind.Screwpine,
        Kind.Fern => FloraKind.Fern,
        Kind.Thicket => FloraKind.Thicket,
        _ => null,
    };

    public static Kind Of(BeachPlants.Kind k) => (Kind)(int)k;

    public static Kind Of(InlandPlants.Kind k) => k switch
    {
        InlandPlants.Kind.Bush => Kind.Bush,
        InlandPlants.Kind.FloweringBush => Kind.FloweringBush,
        InlandPlants.Kind.Screwpine => Kind.Screwpine,
        InlandPlants.Kind.Fern => Kind.Fern,
        _ => Kind.Thicket,
    };

    static ForestShapes.Shape gloryClosedShape;
    static ForestShapes.Shape[] shapes;
    static readonly object shaping = new();
    static readonly string[] Names = { "Vine", "Sea grass", "Driftwood", "Weed", "Shells", "Bush", "Flowering bush", "Screwpine", "Fern", "Thicket", "Fallen palm", "Rotten palm" };

    static ForestShapes.Shape[] WithAfar(ForestShapes.Shape[] near)
    {
        var all = new ForestShapes.Shape[Kinds * Forms];
        near.CopyTo(all, 0);
        for (int k = 0; k < Kinds; k++)
        {
            if (SeenAfar((Kind)k)) all[Kinds + k] = Afar((Kind)k, near[k]);
            if (InMiddle((Kind)k)) (all[Kinds + k], all[2 * Kinds + k]) = (Middle(near[k]), all[Kinds + k]);
        }
        return all;
    }

    public static void Prepare()
    {
        lock (shaping)
        {
            shapes ??= WithAfar(new[]
            {
                CutLeaves.On ? IslandPlantShapes.CutGlory(true) : ShoreShapes.Make(FloraKind.MorningGlory, 0, true), CutLeaves.On ? IslandPlantShapes.CutSeaTuft() : PlantShapes.SeaGrass(), DriftwoodShape.Make(), CutLeaves.On ? IslandPlantShapes.CutWeed() : PlantShapes.Weed(), PlantShapes.Shells(),
                PlantShapes.Bush(false), PlantShapes.Bush(true), PlantShapes.Screwpine(), PlantShapes.Fern(), PlantShapes.Thicket(),
                PlantShapes.FallenPalm(false), PlantShapes.FallenPalm(true),
            });
            gloryClosedShape ??= CutLeaves.On ? IslandPlantShapes.CutGlory(false) : ShoreShapes.GloryClosed();
        }
    }
}
