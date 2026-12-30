using System;
using UnityEngine;

// The other islands' plants with a drawn edge (#1709, -cut-leaves), each a few cards out of the island's own leaf sheet (Leaves/IslandLeaves.cs) and a trunk in its bark, as tall and as wide as the shape it stands for and with its trunk in the same place, so nothing that is solid, sat on, felled or saved moves: IslandPlantShapes.Make stays the plant every rule reads and every kind with no leafed shape is drawn by. A low plant's leafed shape is wider and stands for several (StandsFor), of which the drawing keeps one.
public static partial class IslandPlantShapes
{
    public static ForestShapes.Shape Leafed(IslandPlant k, int shape, Level level, LeafSheet sheet) => Leafs(k, sheet) ? Trunkless(k, shape, LeafedAfar(k, WindCushion.Own(k, shape), level, sheet)) : null;

    static ForestShapes.Shape LeafedAfar(IslandPlant k, int shape, Level level, LeafSheet sheet)
    {
        ForestShapes.Shape At(Level l) => PlantBrush.Drawn(false, () => LeafedOf(k, shape, l, sheet));
        return level == Level.Whole ? At(level) : LeafedWood.Kept(sheet, At(level), plain => PlantAfarKept.Of($"leafed {k} {shape} {sheet} {(int)level}", plain, () => LeafedWood.Without(sheet, At(Level.Whole))));
    }

    static LeafPicture? Needs(IslandPlant k) => k switch
    {
        IslandPlant.RedPine => LeafPicture.PineCloud,
        IslandPlant.Birch => LeafPicture.Birch,
        IslandPlant.Heather => LeafPicture.Heather,
        IslandPlant.Bilberry => LeafPicture.Bilberry,
        IslandPlant.Bracken => LeafPicture.Bracken,
        IslandPlant.BankMoss or IslandPlant.HangingRoots or IslandPlant.BankLedge or IslandPlant.MossCushion => LeafPicture.Creeper,
        IslandPlant.CottonGrass => LeafPicture.PineBark,
        IslandPlant.ButtressTree or IslandPlant.BrowsedTree => LeafPicture.CanopyDeep,
        IslandPlant.TreeFern => LeafPicture.TreeFern,
        IslandPlant.Taro => LeafPicture.Taro,
        IslandPlant.StiltTree => LeafPicture.Mangle,
        IslandPlant.Nipa => LeafPicture.Nipa,
        IslandPlant.Oak or IslandPlant.Alder or IslandPlant.Willow or IslandPlant.Ash => LeafPicture.Oak,
        IslandPlant.Hawthorn => LeafPicture.May,
        IslandPlant.Gorse => LeafPicture.Gorse,
        IslandPlant.Hibiscus => LeafPicture.Hibiscus,
        IslandPlant.UmbrellaThorn => LeafPicture.ThornFlat,
        IslandPlant.Thornbush or IslandPlant.Saltbush or IslandPlant.RustScrub => LeafPicture.Scrub,
        IslandPlant.SeaFan => LeafPicture.SeaLace,
        IslandPlant.BrushTree => LeafPicture.Pompom,
        IslandPlant.Ohia => LeafPicture.OhiaLeaf,
        IslandPlant.RingFlower => LeafPicture.Flower,
        IslandPlant.BackThicket or IslandPlant.OldThicket => LeafPicture.ThicketLeaf,
        IslandPlant.ManeWeed => LeafPicture.ManeLock,
        _ => null,
    };

    public static bool Leafs(IslandPlant k, LeafSheet sheet) => Needs(k) is { } picture && IslandLeaves.Has(sheet, picture);

    public static (float keeps, float size) StandsFor(IslandPlant k, LeafSheet? sheet) => sheet is not { } on || !Leafs(k, on) ? (1f, 1f) : k switch
    {
        IslandPlant.Heather => (0.55f, 1.3f),
        IslandPlant.Bilberry => (0.5f, 1.25f),
        IslandPlant.BankMoss => (0.6f, 1.2f),
        IslandPlant.Bracken => (0.7f, 1.15f),
        _ => (1f, 1f),
    };

    public static float LeafedTo(Levels to) => to.far >= Tree.far ? Wood.far : to.far;

    static ForestShapes.Shape LeafedOf(IslandPlant k, int shape, Level level, LeafSheet sheet) => k switch
    {
        IslandPlant.RedPine => ShorePine(shape, level, sheet),
        IslandPlant.Birch => LeafedBirch(shape, level, sheet),
        IslandPlant.Heather => Tuffet(14900 + shape * 43, level, sheet, LeafPicture.Heather, 0.78f, 0.5f, 7, 4, 2),
        IslandPlant.Bilberry => Tuffet(15300 + shape * 47, level, sheet, LeafPicture.Bilberry, 0.72f, 0.46f, 7, 4, 2),
        IslandPlant.Bracken => LeafedBracken(shape, level, sheet),
        IslandPlant.BankMoss => BankCreeper(shape, level, sheet),
        IslandPlant.HangingRoots => LeafedRoots(shape, level, sheet),
        IslandPlant.BankLedge => LeafedLedge(shape, level, sheet),
        IslandPlant.CottonGrass => LeafedCotton(shape, level, sheet),
        IslandPlant.MossCushion => Tuffet(16100 + shape * 59, level, sheet, LeafPicture.Creeper, 0.72f, 0.3f, 6, 4, 2),
        IslandPlant.ButtressTree => GreatTree(shape, level, sheet),
        IslandPlant.BrowsedTree => BrowsedGreatTree(shape, level, sheet),
        IslandPlant.TreeFern => LeafedTreeFern(shape, level, sheet),
        IslandPlant.Taro => LeafedTaro(shape, level),
        IslandPlant.StiltTree => LeafedStilt(shape, level, sheet),
        IslandPlant.Nipa => LeafedNipa(shape, level, sheet),
        IslandPlant.Oak => LeafedOak(shape, level, sheet),
        IslandPlant.Alder => LeafedAlder(shape, level, sheet),
        IslandPlant.Willow => LeafedWillow(shape, level, sheet),
        IslandPlant.Ash => LeafedOak(shape, level, sheet, AshDye),
        IslandPlant.Hawthorn => LeafedHawthorn(shape, level, sheet),
        IslandPlant.Gorse => Tuffet(1700 + shape * 43, level, sheet, LeafPicture.Gorse, 1.05f, 1.15f, 9, 5, 3),
        IslandPlant.Hibiscus => LeafedHibiscus(shape, level, sheet),
        IslandPlant.UmbrellaThorn => LeafedUmbrella(shape, level, sheet),
        IslandPlant.SeaFan => LacedFan(shape, level, sheet),
        IslandPlant.BrushTree => LeafedBrushTree(shape, level, sheet),
        IslandPlant.Ohia => LeafedOhia(shape, level, sheet),
        IslandPlant.RingFlower => LeafedRing(shape, level, sheet),
        IslandPlant.BackThicket => LeafedBackThicket(shape, level, sheet),
        IslandPlant.OldThicket => LeafedOldThicket(shape, level, sheet),
        IslandPlant.ManeWeed => LeafedMane(shape, level, sheet),
        _ => Tuffet((int)k * 311 + shape * 47, level, sheet, k == IslandPlant.Saltbush ? LeafPicture.ScrubGrey : LeafPicture.Scrub, 0.95f, 0.95f, 8, 5, 3),
    };

    static ForestShapes.Shape Tuffet(int seed, Level level, LeafSheet sheet, LeafPicture picture, float reach, float high, int whole, int low, int far)
    {
        var l = new LeafBrush(seed, sheet);
        var b = l.b;
        var lit = LeafBrush.Under(V(0f, high * 0.2f, 0f), V(reach, high, reach), 0.35f, 0.9f);
        int cards = By(level, whole, low, far);
        float off = b.U() * 6.28f;
        for (int k = 0; k < cards; k++)
        {
            float a = off + k * 2.39996f, r = level == Level.Far ? 0f : reach * 0.5f * Mathf.Sqrt((k + 0.3f) / cards), tilt = level == Level.Far ? 0.05f : 0.25f + 0.55f * r / reach;
            var w = V(Mathf.Sin(a), 0f, Mathf.Cos(a));
            float tall = high * b.U(0.95f, 1.25f), wide = reach * By(level, 105, 135, 205) * 0.01f * b.U(0.9f, 1.1f);
            l.Card(picture, w * r - V(0f, 0.05f, 0f), Vector3.up + w * tilt, level == Level.Far ? V(Mathf.Cos(k * Mathf.PI / cards + off), 0f, Mathf.Sin(k * Mathf.PI / cards + off)) : w + V(b.U(-0.6f, 0.6f), 0.2f, b.U(-0.6f, 0.6f)), tall, wide, lit, 0.1f, 0.35f, level == Level.Whole);
        }
        return l.Done(0.15f);
    }

    static Vector3 Round(float a) => V(Mathf.Sin(a), 0f, Mathf.Cos(a));
}
