using UnityEngine;

public sealed class GroundLookStep : RaisingStep
{
    public sealed class Made
    {
        public GroundPalette palette;
        public Texture2D layers, shade, village, ways, path;
        public Vector4 layersRect, shadeRect, villageRect, pathRect;
    }

    static readonly int PalmShadeId = Shader.PropertyToID("_PalmShade"), PalmShadeRectId = Shader.PropertyToID("_PalmShadeRect");
    static readonly int VillageId = Shader.PropertyToID("_VillageGround"), VillageRectId = Shader.PropertyToID("_VillageGroundRect"), VillageWaysId = Shader.PropertyToID("_VillageWays");
    static readonly int PathNearId = Shader.PropertyToID("_PathNear"), PathNearRectId = Shader.PropertyToID("_PathNearRect"), PathNearLookId = Shader.PropertyToID("_PathNearLook");
    static readonly int LayersId = Shader.PropertyToID("_GroundLayers"), LayersRectId = Shader.PropertyToID("_GroundLayersRect");
    static readonly int SandId = Shader.PropertyToID("_Sand"), GrassId = Shader.PropertyToID("_Grass"), LushId = Shader.PropertyToID("_Lush"), DryId = Shader.PropertyToID("_Dry");
    static readonly int EarthId = Shader.PropertyToID("_Earth"), RockId = Shader.PropertyToID("_Rock"), WornId = Shader.PropertyToID("_Worn"), WetId = Shader.PropertyToID("_Wet"), ColumnsId = Shader.PropertyToID("_Columns"), GrassLookId = Shader.PropertyToID("_GrassLook"), MadeLookId = Shader.PropertyToID("_MadeLook");

    public override int RaiseOrder => 30;

    public override void Raise(RaisedIsland island)
    {
        var plan = island.plan;
        var g = island.Of<Made>();
        var shading = island.shading;
        g.palette = plan.made != null ? GroundPalette.Of(plan.made) : GroundPalette.OwnColours(plan.kind) ? GroundPalette.For(plan.kind) : null;
        if (g.palette != null) Colour(shading, g.palette, true);
        var layers = island.layers;
        g.layers = RaisedIsland.Map("Ground's layers", layers.width, layers.height, TextureFormat.RGBA32);
        g.layers.SetPixelData(layers.rgba, 0);
        g.layers.Apply(false, true);
        g.layersRect = new Vector4(layers.corner.x, layers.corner.y, layers.Per.x, layers.Per.y);
        island.layers = null;
        shading.SetTexture(LayersId, g.layers);
        shading.SetVector(LayersRectId, g.layersRect);
        var shade = island.shade;
        if (shade != null)
        {
            g.shade = RaisedIsland.Map("Palm shade", shade.width, shade.height, TextureFormat.RG16);
            g.shade.SetPixelData(shade.rg, 0);
            g.shade.Apply(false, true);
            g.shadeRect = new Vector4(shade.corner.x, shade.corner.y, shade.Per.x, shade.Per.y);
            shading.SetTexture(PalmShadeId, g.shade);
            shading.SetVector(PalmShadeRectId, g.shadeRect);
        }
        var village = plan.VillageGround;
        if (village != null)
        {
            g.village = RaisedIsland.Map("Village ground", village.width, village.height, TextureFormat.RGBA32);
            g.village.SetPixelData(village.rgba, 0);
            g.village.Apply(false, true);
            g.villageRect = village.Rect;
            shading.SetTexture(VillageId, g.village);
            shading.SetVector(VillageRectId, g.villageRect);
            if (village.ways != null)
            {
                g.ways = RaisedIsland.Map("Village ways", village.width, village.height, TextureFormat.RGBA32);
                g.ways.SetPixelData(village.ways, 0);
                g.ways.Apply(false, true);
                shading.SetTexture(VillageWaysId, g.ways);
            }
        }
        var pathNear = PathNear.Of(plan);
        if (pathNear != null)
        {
            g.path = RaisedIsland.Map("Near the hill path", pathNear.wide, pathNear.deep, TextureFormat.R8);
            g.path.SetPixelData(pathNear.cells, 0);
            g.path.Apply(false, true);
            g.pathRect = new Vector4(pathNear.corner.x, pathNear.corner.y, pathNear.Per.x, pathNear.Per.y);
            PathShade(shading, g);
        }
        foreach (var part in island.near) part.SetPropertyBlock(shading);
        foreach (var part in island.far) part.SetPropertyBlock(shading);
        if (plan.made != null)
        {
            var made = new MaterialPropertyBlock();
            island.ground.GetPropertyBlock(made);
            made.SetFloat(MadeLookId, 1f);
            island.ground.SetPropertyBlock(made);
            island.Of<GroundStep.Made>().farPart.SetPropertyBlock(made);
            var rocks = island.Of<RocksStep.Made>();
            if (rocks.near != null) rocks.near.SetPropertyBlock(made);
            if (rocks.farPart != null) rocks.farPart.SetPropertyBlock(made);
        }
        var near = island.near.ToArray();
        var far = island.far.ToArray();
        var lod = island.root.AddComponent<LODGroup>();
        lod.SetLODs(new[] { new LOD(1f, near), new LOD(0.5f, far) });
        lod.RecalculateBounds();
        lod.size = SmallLevels.GroundGroupSize;
        SmallStandIns.CrossFades(lod);
        island.owner.Keep(island, new IslandLods { group = lod, near = near, far = far, size = lod.size, sized = true, nearAsSeen = true, nearTo = Reach.GroundNear, farTo = plan.tall != null ? float.MaxValue : Reach.NearDrawnTo });
    }

    public static void Shade(MaterialPropertyBlock block, Made g)
    {
        block.SetTexture(LayersId, g.layers);
        block.SetVector(LayersRectId, g.layersRect);
        if (g.shade != null) block.SetTexture(PalmShadeId, g.shade);
        block.SetVector(PalmShadeRectId, g.shadeRect);
        if (g.path != null) PathShade(block, g);
        if (g.ways != null)
        {
            block.SetTexture(VillageWaysId, g.ways);
            block.SetVector(VillageRectId, g.villageRect);
        }
        if (g.palette != null) Colour(block, g.palette, false);
    }

    public override void Drop(RaisedIsland island)
    {
        var g = island.Of<Made>();
        RaisedIsland.Destroy(g.shade);
        RaisedIsland.Destroy(g.village);
        RaisedIsland.Destroy(g.ways);
        RaisedIsland.Destroy(g.path);
        RaisedIsland.Destroy(g.layers);
    }

    static void PathShade(MaterialPropertyBlock block, Made g)
    {
        block.SetTexture(PathNearId, g.path);
        block.SetVector(PathNearRectId, g.pathRect);
        block.SetVector(PathNearLookId, new Vector4(PathNear.Range, HillPath.Worn, 0f, 0f));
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
    }

    static readonly int LitterId = Shader.PropertyToID("_Litter"), LitterShareId = Shader.PropertyToID("_LitterShare");
}
