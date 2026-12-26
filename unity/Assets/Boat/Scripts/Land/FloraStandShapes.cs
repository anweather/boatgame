using System.Collections.Generic;
using UnityEngine;

// The island flora's kinds in the scene (F60), the half the core holds: which kinds stand, how far each is drawn whole and plain, its shapes made once, and each kind's and shape's slot; drawing them is FloraStand.cs.
public sealed partial class FloraStand
{
    public const float Square = 48f, ShrubWholeTo = 40f, ShrubFarTo = TreeLevels.PlantsHighTo, TreeWholeTo = 140f, TreeFarTo = 2600f;

    public static readonly FloraKind[] Kinds =
    {
        FloraKind.Naupaka, FloraKind.TreeHeliotrope, FloraKind.TropicalAlmond, FloraKind.BeachMahogany,
        FloraKind.Breadfruit, FloraKind.Ti, FloraKind.Croton, FloraKind.RedHibiscus, FloraKind.Frangipani, FloraKind.Banana,
        FloraKind.BirdsNestFern, FloraKind.Ginger, FloraKind.Heliconia, FloraKind.BeachHibiscus, FloraKind.DwarfOhia, FloraKind.Amau, FloraKind.Lichen,
    };

    public static float FootLight(FloraKind k) => ShoreShapes.Covers(k) ? PlantStand.OpenSkyFoot : IslandPlantStand.FootLight;

    public static bool IsTree(FloraKind k) => ShoreFlora.IsTree(k) || GardenShapes.IsTree(k) || ZoneShapes.IsTree(k);

    public static int ShapesOf(FloraKind k) => ZoneShapes.Covers(k) ? ZoneShapes.ShapesOf(k) : GardenShapes.Grows(k) ? GardenShapes.ShapesOf(k) : ShoreShapes.ShapesOf(k);

    public static ForestShapes.Shape Make(FloraKind k, int shape, bool whole) => whole ? Made(k, shape, true) : PlantAfarKept.Of($"flora {k} {shape} 1", Made(k, shape, false), () => Made(k, shape, true));

    static ForestShapes.Shape Made(FloraKind k, int shape, bool whole) => CutLeaves.On && IslandPlantShapes.Cuts(k) ? IslandPlantShapes.CutFlora(k, shape, whole) : ZoneShapes.Covers(k) ? ZoneShapes.Make(k, shape, whole) : GardenShapes.Grows(k) ? GardenShapes.Make(k, shape, whole) : ShoreShapes.Make(k, shape, whole);

    public static float WholeTo(FloraKind k) => IsTree(k) ? TreeWholeTo : ShrubWholeTo;

    public static float FarTo(FloraKind k) => IsTree(k) ? TreeFarTo : ShrubFarTo;

    static (FloraKind kind, int shape, ForestShapes.Shape whole, ForestShapes.Shape plain)[] shapes;
    static readonly object shaping = new();

    public static int SlotOf(FloraKind k, int shape)
    {
        int i = 0;
        foreach (var kind in Kinds)
        {
            if (kind == k) return i + Mathf.Clamp(shape, 0, ShapesOf(k) - 1);
            i += ShapesOf(kind);
        }
        return -1;
    }

    public static int SlotCount => SlotOf(Kinds[Kinds.Length - 1], int.MaxValue) + 1;

    public static void Prepare()
    {
        lock (shaping)
        {
            if (shapes != null) return;
            var list = new List<(FloraKind, int, ForestShapes.Shape, ForestShapes.Shape)>();
            foreach (var k in Kinds)
                for (int s = 0; s < ShapesOf(k); s++) list.Add((k, s, Make(k, s, true), Make(k, s, false)));
            shapes = list.ToArray();
        }
    }
}
