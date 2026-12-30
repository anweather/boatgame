using UnityEngine;

// A plant's crown and how much light its leaves let through (#1122, LeafGrowth), handed to Boat/Forest Tree for the draw of one kind.
public static class LeafGrowthShown
{
    static readonly int CrownId = Shader.PropertyToID("_LeafCrown"), LetsId = Shader.PropertyToID("_LeafLets");

    public static (Vector4 crown, Vector4 lets)? Of(ForestShapes.Shape whole, (float lets, float wax, bool twoFaced) kind)
    {
        if (LeafLight.Strength <= 0f) return null;
        var crown = LeafGrowth.Of(whole, kind.lets, kind.wax, kind.twoFaced);
        return (crown.at, crown.lets);
    }

    public static void Put(MaterialPropertyBlock block, ForestShapes.Shape whole, (float lets, float wax, bool twoFaced) kind)
    {
        if (Of(whole, kind) is not { } crown) return;
        block.SetVector(CrownId, crown.crown);
        block.SetVector(LetsId, crown.lets);
    }
}
