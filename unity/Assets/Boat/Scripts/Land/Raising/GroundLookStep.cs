using System.Collections;
using UnityEngine;

public sealed partial class GroundLookStep : RaisingStep
{
    public sealed partial class Made
    {
        public GroundPalette palette;
        public Texture2D layers, shade, village, path, kinds, trodden;
        public Vector4 layersRect, shadeRect, villageRect, pathRect, grownLook;
        public float greenAnywhere, taller = 1f, covers = 1f;
        public UnderfootFloor floor;
    }

    static readonly int PalmShadeId = Shader.PropertyToID("_PalmShade"), PalmShadeRectId = Shader.PropertyToID("_PalmShadeRect");
    static readonly int VillageId = Shader.PropertyToID("_VillageGround"), VillageRectId = Shader.PropertyToID("_VillageGroundRect");
    static readonly int TroddenId = Shader.PropertyToID("_TroddenMap"), TroddenRectId = Shader.PropertyToID("_TroddenRect");
    static readonly int PathNearId = Shader.PropertyToID("_PathNear"), PathNearRectId = Shader.PropertyToID("_PathNearRect"), PathKindsId = Shader.PropertyToID("_PathKinds"), PathFarLookId = Shader.PropertyToID("_PathFarLook");
    static readonly int LayersId = Shader.PropertyToID("_GroundLayers"), LayersRectId = Shader.PropertyToID("_GroundLayersRect"), GrownLookId = Shader.PropertyToID("_GrownLook");
    static readonly int SandId = Shader.PropertyToID("_Sand"), GrassId = Shader.PropertyToID("_Grass"), LushId = Shader.PropertyToID("_Lush"), DryId = Shader.PropertyToID("_Dry");
    static readonly int EarthId = Shader.PropertyToID("_Earth"), RockId = Shader.PropertyToID("_Rock"), WornId = Shader.PropertyToID("_Worn"), WetId = Shader.PropertyToID("_Wet"), ColumnsId = Shader.PropertyToID("_Columns"), WaysWornId = Shader.PropertyToID("_WaysWorn"), GrassLookId = Shader.PropertyToID("_GrassLook"), MadeLookId = Shader.PropertyToID("_MadeLook");

    readonly LandingSandShown landingSand = new();

    public override void EveryFrame(Islands islands)
    {
        if (BeachLook.Shown > 0f) landingSand.Set();
    }

    public override IEnumerable RaiseInParts(RaisedIsland island)
    {
        var turn = InParts.Turn();
        var plan = island.plan;
        var g = island.Of<Made>();
        var shading = island.Shading;
        g.palette = plan.made != null ? GroundPalette.Of(plan.made) : plan.cay != null ? GroundPalette.Cay : GroundPalette.OwnColours(plan.kind) ? GroundPalette.For(plan.kind) : IslandPlantsStep.Home(plan) ? GroundPalette.HomePlanted : null;
        if (g.palette != null) Colour(shading, g.palette, true);
        if (BeachLook.Shown > 0f) shading.SetColor(SandId, BeachSands.For(plan));
        g.greenAnywhere = IslandPlantsStep.Plants(plan) && !IslandPlantsStep.Home(plan) ? 1f : 0f;
        shading.SetFloat(WaysWornId, g.greenAnywhere);
        if (g.greenAnywhere > 0f) (g.taller, g.covers) = (PlantRules.GrassTall(plan.planted.biome), PlantRules.GrassCover(plan.planted.biome));
        if (UnderfootLook.On) Floored(shading, g.floor = UnderfootFloor.Of(plan));
        var layers = island.layers;
        g.layers = RaisedIsland.Map("Ground's layers", layers.width, layers.height, TextureFormat.RGBA32);
        foreach (var _ in InParts.Filled(g.layers, layers.rgba, turn)) yield return null;
        g.layersRect = new Vector4(layers.corner.x, layers.corner.y, layers.Per.x, layers.Per.y);
        island.layers = null;
        shading.SetTexture(LayersId, g.layers);
        shading.SetVector(LayersRectId, g.layersRect);
        g.grownLook = GrownGroundLook.Of(plan);
        shading.SetVector(GrownLookId, g.grownLook);
        var shade = island.shade;
        if (shade != null)
        {
            g.shade = RaisedIsland.Map("Palm shade", shade.width, shade.height, TextureFormat.RG16);
            foreach (var _ in InParts.Filled(g.shade, shade.rg, turn)) yield return null;
            g.shadeRect = new Vector4(shade.corner.x, shade.corner.y, shade.Per.x, shade.Per.y);
            shading.SetTexture(PalmShadeId, g.shade);
            shading.SetVector(PalmShadeRectId, g.shadeRect);
        }
        if (!g.worked) Make(island);
        var village = g.villageMap;
        if (village != null)
        {
            g.village = RaisedIsland.Map("Village ground", village.width, village.height, TextureFormat.RGBA32);
            foreach (var _ in InParts.Filled(g.village, village.rgba, turn)) yield return null;
            g.villageRect = village.Rect;
            shading.SetTexture(VillageId, g.village);
            shading.SetVector(VillageRectId, g.villageRect);
            if (village.trodden is { } trodden)
            {
                g.trodden = RaisedIsland.Map("Trodden ground", trodden.wide, trodden.deep, TextureFormat.RGBA32);
                foreach (var _ in InParts.Filled(g.trodden, trodden.rgba, turn)) yield return null;
                shading.SetTexture(TroddenId, g.trodden);
                shading.SetVector(TroddenRectId, trodden.Rect);
            }
        }
        var pathNear = g.pathNear;
        if (pathNear != null)
        {
            g.path = RaisedIsland.Map("Near the worn paths", pathNear.wide, pathNear.deep, TextureFormat.RGBA32);
            foreach (var _ in InParts.Filled(g.path, pathNear.cells, turn)) yield return null;
            g.pathRect = pathNear.Rect;
            g.kinds = RaisedIsland.Map("The paths' earth", PathNear.Kinds, PathEarthLook.Rows, TextureFormat.RGBA32);
            g.kinds.filterMode = FilterMode.Point;
            foreach (var _ in InParts.Filled(g.kinds, PathEarthLook.Bytes(), turn)) yield return null;
            PathShade(shading, g);
        }
        g.villageMap = null;
        g.pathNear = null;
        g.worked = false;
        Lichen(shading);
        foreach (var part in island.near) part.SetPropertyBlock(shading);
        foreach (var part in island.far) part.SetPropertyBlock(shading);
        PathStonesStep.Shade(island);
        if (plan.made != null)
        {
            var made = new MaterialPropertyBlock();
            island.ground.GetPropertyBlock(made);
            made.SetFloat(MadeLookId, 1f);
            island.ground.SetPropertyBlock(made);
            foreach (var square in island.Of<GroundStep.Made>().squareParts) square.SetPropertyBlock(made);
            island.Of<GroundStep.Made>().farPart.SetPropertyBlock(made);
            if (island.Of<GroundStep.Made>().finePart is { } fine) fine.SetPropertyBlock(made);
            var rocks = island.Of<RocksStep.Made>();
            foreach (var piece in rocks.near) piece.SetPropertyBlock(made);
            if (rocks.farPart != null) rocks.farPart.SetPropertyBlock(made);
        }
        var near = island.near.ToArray();
        var far = island.far.ToArray();
        var lod = island.root.AddComponent<LODGroup>();
        lod.SetLODs(new[] { new LOD(1f, near), new LOD(0.5f, far) });
        lod.RecalculateBounds();
        lod.size = SmallLevels.GroundGroupSizeOf(plan.half);
        SmallStandIns.CrossFades(lod);
        island.owner.Keep(island, new IslandLods { group = lod, near = near, far = far, size = lod.size, sized = true, nearAsSeen = true, nearTo = SmallLevels.GroundNearTo(plan.half), farTo = plan.tall != null ? float.MaxValue : Reach.NearDrawnTo });
    }

    public static void VillageAgain(RaisedIsland island, Made g, byte[] rgba, VillageGroundMap map)
    {
        var was = g.village;
        g.village = RaisedIsland.Map("Village ground", map.width, map.height, TextureFormat.RGBA32);
        g.village.SetPixelData(rgba, 0);
        g.village.Apply(false, true);
        island.Shading.SetTexture(VillageId, g.village);
        var own = new MaterialPropertyBlock();
        foreach (var parts in new[] { island.near, island.far })
            foreach (var part in parts)
            {
                if (part == null) continue;
                part.GetPropertyBlock(own);
                own.SetTexture(VillageId, g.village);
                part.SetPropertyBlock(own);
            }
        RaisedIsland.Destroy(was);
    }

    public static void Shade(MaterialPropertyBlock block, Made g)
    {
        block.SetTexture(LayersId, g.layers);
        block.SetVector(LayersRectId, g.layersRect);
        block.SetVector(GrownLookId, g.grownLook);
        if (g.shade != null) block.SetTexture(PalmShadeId, g.shade);
        block.SetVector(PalmShadeRectId, g.shadeRect);
        if (g.path != null) PathShade(block, g);
        if (g.floor != null) block.SetVector(FloorStrewnId, g.floor.Strewn);
        if (g.palette != null)
        {
            Colour(block, g.palette, false);
            block.SetVector(GrassLookId, new Vector4(g.palette.grassTall * g.taller, g.palette.grassCover * g.covers, g.greenAnywhere, 0f));
        }
    }

    public override void Drop(RaisedIsland island)
    {
        var g = island.Of<Made>();
        RaisedIsland.Destroy(g.shade);
        RaisedIsland.Destroy(g.village);
        RaisedIsland.Destroy(g.path);
        RaisedIsland.Destroy(g.kinds);
        RaisedIsland.Destroy(g.trodden);
        RaisedIsland.Destroy(g.layers);
    }

    static void PathShade(MaterialPropertyBlock block, Made g)
    {
        block.SetTexture(PathNearId, g.path);
        block.SetVector(PathNearRectId, g.pathRect);
        block.SetTexture(PathKindsId, g.kinds);
        block.SetVector(PathFarLookId, new Vector4(PathFar.From, PathFar.Till, PathFar.Over, PathFar.Soft));
    }

    static readonly int FloorStrewnId = Shader.PropertyToID("_FloorStrewn"), FloorOpenId = Shader.PropertyToID("_FloorOpen"), FloorLitterId = Shader.PropertyToID("_FloorLitter"), FloorPaleId = Shader.PropertyToID("_FloorPale"), FloorGreenId = Shader.PropertyToID("_FloorGreen"), FloorEarthId = Shader.PropertyToID("_FloorEarth");

    static void Floored(MaterialPropertyBlock block, UnderfootFloor floor)
    {
        block.SetVector(FloorStrewnId, floor.Strewn);
        block.SetVector(FloorOpenId, floor.Open);
        block.SetColor(FloorLitterId, floor.litter);
        block.SetColor(FloorPaleId, floor.pale);
        block.SetColor(FloorGreenId, floor.green);
        block.SetColor(FloorEarthId, floor.earth);
    }

    static void Colour(MaterialPropertyBlock block, GroundPalette palette, bool ground)
    {
        block.SetColor(GrassId, palette.grass);
        block.SetColor(LushId, palette.lush);
        block.SetColor(DryId, palette.dry);
        block.SetColor(EarthId, palette.earth);
        if (!ground)
        {
            block.SetVector(GrassLookId, new Vector4(palette.grassTall, palette.grassCover, 0f, 0f));
            return;
        }
        block.SetColor(SandId, palette.sand);
        block.SetColor(RockId, palette.rock);
        block.SetColor(WornId, palette.worn);
        block.SetFloat(WetId, palette.wet);
        block.SetFloat(ColumnsId, palette.columns);
        block.SetColor(LitterId, palette.litter);
        block.SetFloat(LitterShareId, palette.litterShare);
        block.SetFloat(LitterUnderId, palette.litterUnder);
    }

    static readonly int LitterId = Shader.PropertyToID("_Litter"), LitterShareId = Shader.PropertyToID("_LitterShare"), LitterUnderId = Shader.PropertyToID("_LitterUnder");
    static readonly int LichenId = Shader.PropertyToID("_Lichen"), LichenPaleId = Shader.PropertyToID("_LichenPale"), LichenBrightId = Shader.PropertyToID("_LichenBright");

    static void Lichen(MaterialPropertyBlock block)
    {
        var lichen = FloraPalette.Of(FloraKind.Lichen);
        block.SetVector(LichenId, lichen.mid);
        block.SetVector(LichenPaleId, lichen.sunlit);
        block.SetVector(LichenBrightId, lichen.Form(0f));
    }
}
