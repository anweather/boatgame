using System.Collections.Generic;
using UnityEngine;

// A few of an ordinary island's plants drawn wherever they are said to be (#1769: the weeds in a city's paving), each list a shape at one level, handed over whole whenever it changes and drawn at once in the islands' own plant material with the numbers IslandPlantStand gives it; only the whole shapes throw a shadow. Whoever fills it says how near a plant is drawn and at what level.
public sealed class IslandPlantsFew
{
    static readonly int TreesId = Shader.PropertyToID("_Trees"), TintId = Shader.PropertyToID("_Tint"), UndersidesId = Shader.PropertyToID("_Undersides"), LeafFlashId = Shader.PropertyToID("_LeafFlash"), BarkedId = Shader.PropertyToID("_Barked"), LitAlikeId = Shader.PropertyToID("_LitAlike"), FootLightId = Shader.PropertyToID("_FootLight");

    sealed class Drawn
    {
        public int slot, level;
        public Mesh mesh;
        public GraphicsBuffer buffer;
        public MaterialPropertyBlock block;
        public readonly List<Matrix4x4> places = new();
    }

    readonly Dictionary<(int slot, int level), Drawn> lists = new();
    readonly Material material;

    public int Count { get; private set; }

    IslandPlantsFew(Material material) => this.material = material;

    public static IslandPlantsFew OfTheIslands() => Islands.Instance != null && Islands.Instance.forestTree != null ? new IslandPlantsFew(Islands.Instance.forestTree) : null;

    public void Clear()
    {
        Count = 0;
        foreach (var d in lists.Values) d.places.Clear();
    }

    public void Add(IslandPlant plant, int shape, int level, in Matrix4x4 place)
    {
        int slot = IslandPlantStand.Slot(plant, shape % Mathf.Max(1, IslandPlantShapes.ShapesOf(plant)));
        if (!lists.TryGetValue((slot, level), out var d))
            lists[(slot, level)] = d = new Drawn { slot = slot, level = level, mesh = PlantStand.Make(IslandPlantStand.ShapesOf(slot)[level], plant + " in the paving, " + level) };
        d.places.Add(place);
        Count++;
    }

    public void HandOver()
    {
        foreach (var d in lists.Values)
        {
            if (d.places.Count == 0) continue;
            if (d.buffer == null || d.buffer.count < d.places.Count)
            {
                d.buffer?.Release();
                d.buffer = new GraphicsBuffer(GraphicsBuffer.Target.Structured, Mathf.NextPowerOfTwo(d.places.Count), 64);
            }
            d.buffer.SetData(d.places);
        }
    }

    public void Draw(Bounds about)
    {
        foreach (var d in lists.Values)
        {
            if (d.places.Count == 0) continue;
            var plant = IslandPlantStand.KindOf(d.slot);
            var shapes = IslandPlantStand.ShapesOf(d.slot);
            var block = d.block ??= new MaterialPropertyBlock();
            block.SetBuffer(TreesId, d.buffer);
            block.SetVector(TintId, IslandPlantStand.Tint);
            block.SetFloat(UndersidesId, 0f);
            block.SetFloat(LitAlikeId, 1f);
            block.SetFloat(BarkedId, 0f);
            block.SetFloat(FootLightId, IslandPlantStand.FootLight);
            block.SetVector(LeafFlashId, PlantStand.Flash);
            LeafGrowthShown.Put(block, shapes[0], LeafGrowth.Of(plant));
            var rp = new RenderParams(StandInFades.Of(material, false)) { shadowCastingMode = d.level == 0 ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off, receiveShadows = true, worldBounds = about, matProps = block };
            CutLeavesStood.Draw("weeds in paving", rp, d.mesh, shapes[d.level], d.places.Count);
        }
    }

    public void Release()
    {
        foreach (var d in lists.Values)
        {
            d.buffer?.Release();
            Object.Destroy(d.mesh);
        }
        lists.Clear();
    }
}
