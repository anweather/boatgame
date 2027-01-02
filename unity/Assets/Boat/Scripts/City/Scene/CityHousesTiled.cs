using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// A great city's buildings gathered into tiles of BonesTile metres and each tile's shapes made from their recipes on workers: whole, plain, a block far off and what is walked into; no Unity object is touched (CityHouses draws them).
public static partial class CityHouses
{
    public const float BonesTile = 64f;
    public const string WholeLevel = "Whole", PlainLevel = "Plain", BlockLevel = "Block";

    public sealed class HouseTile
    {
        public Vector3 at;
        public readonly KitMesh whole = new() { leavesApart = true }, plain = new() { plain = true, plainBones = true, leavesWithin = true, leavesApart = true }, block = new() { plain = true, plainBones = true, leavesWithin = true, leavesApart = true }, walkedInto = new() { plainBones = true, leavesApart = true };
        public readonly HashSet<CityPlot> plots = new();
        public System.Action makeSeen, makeNear;
        public float half;
        public int kits;
        public bool works, open;
    }

    public sealed class Tiled
    {
        public readonly List<HouseTile> tiles = new();
        public CityAfar afar;
        public System.Action shapedLater;
        public int thinned;
    }

    static bool NearOnly(KitRecipe r) => r.role == BuildingRole.Furniture && BoneWall.Part(r.type) == null && r.type != BoneFieldWall.Name;

    static bool OwnShape(KitRecipe r) => r.type == BoneFieldWall.Name && r.block.Count > 0;

    const float WorksLeast = 0.12f;
    const int WorksPainted = 2;

    public static Tiled TilesOf(CityBlocks blocks, bool grained = false, string folder = null, string shipped = null)
    {
        var made = new Tiled();
        var tiles = new Dictionary<(bool, int, int), HouseTile>();
        var kitsOf = new List<List<(CityBlocks.Laid laid, int afar)>>();
        var asked = new List<CityAfar.Asked>();
        foreach (var k in blocks.kits)
        {
            if (blocks.apart.Contains(k.recipe)) continue;
            bool works = EarthworksLaid.Is(k.recipe);
            float wide = works ? EarthworksLaid.Tile : BonesTile;
            var key = (works, Mathf.FloorToInt(k.corner.x / wide), Mathf.FloorToInt(k.corner.z / wide));
            if (!tiles.TryGetValue(key, out var t))
            {
                tiles[key] = t = new HouseTile { works = works };
                made.tiles.Add(t);
                kitsOf.Add(new List<(CityBlocks.Laid, int)>());
            }
            bool nearOnly = works || OwnShape(k.recipe) || NearOnly(k.recipe);
            kitsOf[made.tiles.IndexOf(t)].Add((k, nearOnly ? -1 : asked.Count));
            if (!HillTies.Is(k.recipe))
            {
                t.at += k.corner;
                t.kits++;
            }
            if (nearOnly) made.thinned += works || OwnShape(k.recipe) ? 0 : k.recipe.near.Count;
            else asked.Add(new CityAfar.Asked(k.recipe, k.plot != null || k.recipe.type == BoneFieldWall.Name));
        }
        made.afar = CityAfarKept.Toned(asked, folder, shipped, out var shaped);
        void Afar(int i)
        {
            foreach (var (k, afar) in kitsOf[i])
                if (afar >= 0) made.afar.Lay(afar, made.tiles[i].block, k.corner, k.turn, k.mirrored);
        }
        if (shaped != null) made.shapedLater = () =>
        {
            shaped();
            LowWork.For(0, made.tiles.Count, Afar);
        };
        for (int i = 0; i < made.tiles.Count; i++)
        {
            int at = i;
            Readied(made, made.tiles[i], kitsOf[i], grained, shaped == null ? () => Afar(at) : null);
        }
        return made;
    }

    static void Readied(Tiled made, HouseTile t, List<(CityBlocks.Laid laid, int afar)> kits, bool grained, System.Action afarFirst)
    {
        t.at /= Mathf.Max(1, t.kits);
        foreach (var (k, _) in kits)
        {
            t.half = Mathf.Max(t.half, new Vector2(k.corner.x - t.at.x, k.corner.z - t.at.z).magnitude);
            t.open |= k.WalkedInto;
            if (k.plot != null) t.plots.Add(k.plot);
        }
        t.makeSeen = () =>
        {
            lock (kits)
            {
                afarFirst?.Invoke();
                Seen(made, t, kits, grained);
            }
        };
        t.makeNear = () => { lock (kits) Near(t, kits, grained); };
    }

    static void Seen(Tiled made, HouseTile t, List<(CityBlocks.Laid laid, int afar)> kits, bool grained)
    {
        var walls = grained && !t.works ? made.afar.WidestWalls(kits.Where(k => k.afar >= 0).Select(k => k.afar)) : null;
        foreach (var (k, afar) in kits)
        {
            if (t.works || OwnShape(k.recipe))
            {
                t.plain.Add(k.recipe, k.corner, k.turn, k.mirrored);
                t.block.AddBlock(k.recipe, k.corner, k.turn, k.mirrored);
            }
            if (afar >= 0) made.afar.Plain(afar, t.plain, k.corner, k.turn, k.mirrored, walls);
        }
        if (walls != null) CityAfar.WallsPainted(t.plain, walls);
        if (!grained || !t.works) return;
        GrainWidest.Laid(t.plain.skins, WorksLeast, WorksPainted);
        GrainWidest.Laid(t.block.skins, WorksLeast, 1);
    }

    static void Near(HouseTile t, List<(CityBlocks.Laid laid, int afar)> kits, bool grained)
    {
        foreach (var (k, _) in kits)
        {
            if (k.WalkedInto) t.walkedInto.Add(k.recipe, k.corner, k.turn, k.mirrored);
            t.whole.Add(k.recipe, k.corner, k.turn, k.mirrored);
        }
        if (!grained) return;
        KitGrain.LaidAll(t.whole);
        KitGrain.LaidAll(t.walkedInto);
    }
}
