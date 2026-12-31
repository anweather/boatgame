using UnityEngine;
using UnityEngine.Rendering;

// The animals as they stand in the picture (brief 638): whether they do yet, whether a worker still has them in hand, and drawing them, so that the day before's stay in the picture till the new day's are there.
public sealed partial class BeastsDrawn
{
    public bool Stands => mesh != null || look == null;

    public bool Busy => drawing is { IsCompleted: false };

    public void Draw(int layer)
    {
        if (mesh == null || shown.indices == 0) return;
        var rp = new RenderParams(look) { layer = layer, shadowCastingMode = ShadowCastingMode.On, receiveShadows = true, worldBounds = new Bounds(origin, Vector3.one * (herd.round * 2f + 60f)) };
        Graphics.RenderMesh(rp, mesh, 0, Matrix4x4.Translate(origin));
    }
}
