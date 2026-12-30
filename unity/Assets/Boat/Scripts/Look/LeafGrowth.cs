using System.Collections.Generic;
using UnityEngine;

// How each kind of plant lets light through its leaves (#1122, LeafLight): how much (thin broad leaves and petals most, needles and wool little, wood and shells none), how much its wax gleams toward a low sun, and its crown, a ball or a flattened one round its leaves, so that what hangs deep in it stays dark; and, for a tree's crown, how much of the sun its own solid clumps let by in the shadow map, where our crowns are lumps and a real one is leaves (the shader asks how big it stands, so a bush has none; one more than that for a leaf made of two faces, the vane, whose sunny one would shade the other); the crown measured once from the shape's own leaves, those the wind moves by themselves.
public static class LeafGrowth
{
    public const float Broad = 1f, Frond = 0.8f, Tree = 0.7f, Fern = 0.85f, Blade = 0.8f, Stiff = 0.4f, Fleshy = 0.25f, Needles = 0.15f, None = 0f, Waxy = 0.5f;
    public const float OwnShade = 0.6f;
    const float Middle = 0.9f;

    public readonly struct Crown
    {
        public readonly Vector4 at, lets;

        public Crown(Vector4 at, Vector4 lets)
        {
            this.at = at;
            this.lets = lets;
        }
    }

    static readonly Dictionary<ForestShapes.Shape, Crown> known = new();

    public static Crown Of(ForestShapes.Shape shape, float lets, float wax = 0f, bool twoFaced = false)
    {
        lock (known)
        {
            if (known.TryGetValue(shape, out var crown)) return crown;
            return known[shape] = Measured(shape, lets, wax, twoFaced);
        }
    }

    static Crown Measured(ForestShapes.Shape shape, float lets, float wax, bool twoFaced)
    {
        Vector3 low = Vector3.one * float.MaxValue, high = Vector3.one * float.MinValue;
        var leaves = new List<Vector3>();
        for (int i = 0; i < shape.verts.Count && i < shape.sway.Count; i++)
        {
            if (shape.sway[i].y <= 0f) continue;
            leaves.Add(shape.verts[i]);
            low = Vector3.Min(low, shape.verts[i]);
            high = Vector3.Max(high, shape.verts[i]);
        }
        if (leaves.Count == 0 || lets <= 0f) return default;
        var middle = (low + high) * 0.5f;
        var outs = leaves.ConvertAll(v => new Vector2(v.x - middle.x, v.z - middle.z).magnitude);
        outs.Sort();
        float wide = Mathf.Max(outs[(int)((outs.Count - 1) * Middle)], 0.02f);
        return new Crown(new Vector4(middle.x, middle.y, middle.z, wide), new Vector4(lets, wax, Mathf.Max((high.y - low.y) * 0.5f, 0.02f), twoFaced ? 1f + OwnShade : OwnShade));
    }

    public static (float lets, float wax, bool twoFaced) Of(FloraKind k) => k switch
    {
        FloraKind.Banana or FloraKind.Ti or FloraKind.Heliconia or FloraKind.Ginger or FloraKind.BeachHibiscus => (Broad, 0f, false),
        FloraKind.Breadfruit => (Tree, Waxy, false),
        FloraKind.CoconutPalm => (Frond, Waxy, false),
        FloraKind.BeachMahogany => (Stiff, Waxy, false),
        FloraKind.Naupaka or FloraKind.Screwpine or FloraKind.RedMangrove or FloraKind.SeaPurslane => (Stiff, 0f, false),
        FloraKind.TreeHeliotrope or FloraKind.Lichen or FloraKind.Ironwood => (Needles, 0f, false),
        FloraKind.Fern or FloraKind.BirdsNestFern or FloraKind.Amau or FloraKind.Uluhe => (Fern, 0f, false),
        FloraKind.SeaGrassTuft or FloraKind.PiliGrass or FloraKind.SeaGrassMeadow => (Blade, 0f, false),
        _ => (Tree, 0f, false),
    };

    public static (float lets, float wax, bool twoFaced) Of(ForestTrees.Kind k) => k switch
    {
        ForestTrees.Kind.Pine or ForestTrees.Kind.Spruce => (Needles, 0f, false),
        ForestTrees.Kind.Aspen or ForestTrees.Kind.Sapling => (Broad, 0f, false),
        ForestTrees.Kind.Fern => (Fern, 0f, false),
        ForestTrees.Kind.Windfall => (None, 0f, false),
        _ => (Tree, 0f, false),
    };

    public static (float lets, float wax, bool twoFaced) Of(IslandPlant k) => k switch
    {
        IslandPlant.Vane => (Broad, 0f, true),
        IslandPlant.Taro or IslandPlant.Raincup or IslandPlant.Hibiscus or IslandPlant.FanTree => (Broad, 0f, false),
        IslandPlant.Poppy or IslandPlant.Daisy or IslandPlant.Bluebell or IslandPlant.Foxglove or IslandPlant.SpiderLily or IslandPlant.Orchid or IslandPlant.FireLily or IslandPlant.TideLily or IslandPlant.Lampbell or IslandPlant.Thrift => (Broad, 0f, false),
        IslandPlant.Bracken or IslandPlant.TreeFern => (Fern, 0f, false),
        IslandPlant.MeadowGrass or IslandPlant.DryGrass or IslandPlant.Tussock or IslandPlant.Marram or IslandPlant.CottonGrass => (Blade, 0f, false),
        IslandPlant.Nipa => (Frond, Waxy, false),
        IslandPlant.Heather or IslandPlant.Bilberry or IslandPlant.ScurvyGrass or IslandPlant.TreeMallow => (Stiff, 0f, false),
        IslandPlant.Gorse or IslandPlant.RedPine or IslandPlant.SeaKale or IslandPlant.MossCushion or IslandPlant.MossLog => (Needles, 0f, false),
        IslandPlant.Aloe or IslandPlant.Candelabra or IslandPlant.Stoneflower => (Fleshy, 0f, false),
        IslandPlant.Anthill or IslandPlant.Bough or IslandPlant.Sarsen or IslandPlant.Flint or IslandPlant.Tumbleweed or IslandPlant.DeadThorn or IslandPlant.RedStones or IslandPlant.Cradle or IslandPlant.Burrow
            or IslandPlant.WhiteStones or IslandPlant.GreyStones or IslandPlant.Husks or IslandPlant.CloudHarp or IslandPlant.BreathingRoots or IslandPlant.ColumnStumps or IslandPlant.CinderStones or IslandPlant.Cairn
            or IslandPlant.StepLog or IslandPlant.LaidBranch => (None, 0f, false),
        IslandPlant.Breadfruit or IslandPlant.TallBreadfruit => (Tree, Waxy, false),
        IslandPlant.Ironwood or IslandPlant.Saltbush or IslandPlant.FoamLichen or IslandPlant.GlowMoss or IslandPlant.BankMoss => (Needles, 0f, false),
        IslandPlant.Pandanus or IslandPlant.DwarfWillow or IslandPlant.BrushTree or IslandPlant.Ohia or IslandPlant.RustScrub or IslandPlant.HideWeed or IslandPlant.ManeWeed => (Stiff, 0f, false),
        IslandPlant.TeaBush => (Stiff, Waxy, false),
        IslandPlant.Bamboo or IslandPlant.BambooStand or IslandPlant.SwordGrass or IslandPlant.LilacGrass or IslandPlant.DuneGrass => (Blade, 0f, false),
        IslandPlant.WallFern => (Fern, 0f, false),
        IslandPlant.WoodFern => (Fern, 0f, false),
        IslandPlant.Ginger or IslandPlant.RedGinger or IslandPlant.VergeFlower or IslandPlant.RingFlower or IslandPlant.Fireweed or IslandPlant.Banana or IslandPlant.AirKelp => (Broad, 0f, false),
        IslandPlant.DatePalm => (Frond, Waxy, false),
        IslandPlant.Alder or IslandPlant.Willow or IslandPlant.Ash or IslandPlant.OldThicket => (Tree, 0f, false),
        IslandPlant.WaterLily => (Fleshy, Waxy, false),
        IslandPlant.Glasswort or IslandPlant.NightCactus or IslandPlant.KelpHeap => (Fleshy, 0f, false),
        IslandPlant.SeatStone or IslandPlant.PickingPole or IslandPlant.FallenFruit or IslandPlant.RowWater or IslandPlant.SaltPillar or IslandPlant.SaltRidges or IslandPlant.CrustedThorn or IslandPlant.Gypsum or IslandPlant.DesertRose
            or IslandPlant.IceBlock or IslandPlant.SnowTail or IslandPlant.FrostFern or IslandPlant.IceWindow or IslandPlant.LightningTree or IslandPlant.GlassPipes or IslandPlant.FusedSlabs or IslandPlant.Obsidian or IslandPlant.SulphurVent
            or IslandPlant.WarmPools or IslandPlant.IronBeard or IslandPlant.BandedStone or IslandPlant.NailStone or IslandPlant.WhaleRibs or IslandPlant.Backbone or IslandPlant.BoneCrust or IslandPlant.JawGate or IslandPlant.Barnacle
            or IslandPlant.GiantHair or IslandPlant.HideScale or IslandPlant.BreathingHole or IslandPlant.ShutEye or IslandPlant.BrainCoral or IslandPlant.Staghorn or IslandPlant.TableCoral or IslandPlant.SeaFan or IslandPlant.RainClam
            or IslandPlant.GiantCap or IslandPlant.SmallCaps or IslandPlant.Puffball or IslandPlant.ShelfStump or IslandPlant.BambooLitter or IslandPlant.Pinnacle or IslandPlant.WindFlutes or IslandPlant.Amethyst or IslandPlant.GeodeEgg
            or IslandPlant.CrystalCrust or IslandPlant.EggSeat or IslandPlant.Strewn or IslandPlant.StrewnMore or IslandPlant.StormLeft or IslandPlant.BankLedge or IslandPlant.HangingRoots or IslandPlant.WetStreak or IslandPlant.Icicles
            or IslandPlant.Hearth or IslandPlant.WindWall or IslandPlant.Seat or IslandPlant.MossBoulder => (None, 0f, false),
        _ => (Tree, 0f, false),
    };
}
