using UnityEngine;

// A plant's crown and how much light its leaves let through (#1122, LeafGrowth), handed to Boat/Forest Tree for the draw of one kind.
public static class LeafGrowthShown
{
    static readonly int CrownId = Shader.PropertyToID("_LeafCrown"), LetsId = Shader.PropertyToID("_LeafLets");

    public static void Put(MaterialPropertyBlock block, ForestShapes.Shape whole, (float lets, float wax, bool twoFaced) kind)
    {
        if (LeafLight.Strength <= 0f) return;
        var crown = LeafGrowth.Of(whole, kind.lets, kind.wax, kind.twoFaced);
        block.SetVector(CrownId, crown.at);
        block.SetVector(LetsId, crown.lets);
    }
}
