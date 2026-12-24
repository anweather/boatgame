using System.Threading.Tasks;
using UnityEngine;

// The loose things near the eye raised (#1709, -ground-underfoot): laid round the eye on a worker, again when it has moved UnderfootBits.MovedBy, as one mesh drawn once with the plants' material and once with the island's own sheet of leaves where that is held; nothing is laid or drawn at the menu's low detail. The step also says each frame whether the ground's word is compiled in (LooksCompiled).
public sealed partial class UnderfootStep : RaisingStep
{
    public sealed partial class Made
    {
        public Mesh mesh;
        public Vector2 middle;
        public Task<ForestShapes.Shape> laying;
        public Vector2 layingAt;
        public GraphicsBuffer place;
        public MaterialPropertyBlock block;
        public bool cut, solid;
    }

    static readonly int TreesId = Shader.PropertyToID("_Trees"), TintId = Shader.PropertyToID("_Tint"), UndersidesId = Shader.PropertyToID("_Undersides"), BarkedId = Shader.PropertyToID("_Barked"), LitAlikeId = Shader.PropertyToID("_LitAlike"), FootLightId = Shader.PropertyToID("_FootLight");

    public override void EveryFrame(Islands islands) => LooksCompiled.Underfoot(UnderfootLook.Drawn(Settings.Detail));

    public override void Draw(RaisedIsland island, Camera eye)
    {
        var g = island.Of<Made>();
        var material = island.owner.forestTree;
        if (g.bits == null || eye == null || material == null || !island.shown || !UnderfootLook.Drawn(Settings.Detail)) return;
        var origin = island.root.transform.position;
        var at = eye.transform.position - origin;
        var here = new Vector2(at.x, at.z);
        float edge = island.plan.half + UnderfootBits.Reach;
        if (Mathf.Abs(here.x) > edge || Mathf.Abs(here.y) > edge || at.y > GrassPlan.HighestEye) return;
        if (g.laying is { IsCompleted: true }) Taken(g, origin);
        else if (g.laying == null && (g.place == null || (here - g.middle).sqrMagnitude > UnderfootBits.MovedBy * UnderfootBits.MovedBy))
        {
            var bits = g.bits;
            g.layingAt = here;
            g.laying = Task.Run(() => bits.Round(here));
        }
        if (g.mesh == null) return;
        var bounds = g.mesh.bounds;
        var rp = new RenderParams(material) { shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off, receiveShadows = true, worldBounds = new Bounds(bounds.center + origin, bounds.size), matProps = g.block };
        if (g.solid) Graphics.RenderMeshPrimitives(rp, g.mesh, 0, 1);
        if (!g.cut || g.bits.sheet is not { } sheet || IslandLeavesDrawn.For(sheet, 0f) is not { } leaves) return;
        rp.material = leaves;
        Graphics.RenderMeshPrimitives(rp, g.mesh, 1, 1);
    }

    static void Taken(Made g, Vector3 origin)
    {
        var shape = g.laying.Result;
        g.laying = null;
        g.middle = g.layingAt;
        RaisedIsland.Destroy(g.mesh);
        g.mesh = shape.tris.Count > 0 ? PlantStand.Make(shape, "Underfoot") : null;
        g.solid = shape.CutFrom > 0;
        g.cut = shape.Cut;
        if (g.place != null) return;
        g.place = new GraphicsBuffer(GraphicsBuffer.Target.Structured, 1, 64);
        g.place.SetData(new[] { Matrix4x4.Translate(origin) });
        g.block = new MaterialPropertyBlock();
        g.block.SetBuffer(TreesId, g.place);
        g.block.SetVector(TintId, new Vector4(0f, 0f, 1f, 1f));
        g.block.SetFloat(UndersidesId, 0f);
        g.block.SetFloat(LitAlikeId, 1f);
        g.block.SetFloat(BarkedId, 0f);
        g.block.SetFloat(FootLightId, 1f);
    }

    public override void Drop(RaisedIsland island)
    {
        var g = island.Of<Made>();
        g.laying?.Wait();
        g.laying = null;
        RaisedIsland.Destroy(g.mesh);
        g.mesh = null;
        g.place?.Release();
        g.place = null;
    }
}
