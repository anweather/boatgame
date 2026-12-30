using UnityEngine;

public sealed class GrassStep : RaisingStep
{
    readonly ISea theSea = SeaInScene.Handed;

    public sealed class Made
    {
        public GrassShells grass;
    }

    static readonly int GrassBandsId = Shader.PropertyToID("_GrassBands"), GrassSwayId = Shader.PropertyToID("_GrassSway");
    static readonly int SwayBendId = Shader.PropertyToID("_SwayBend"), SwayFlapId = Shader.PropertyToID("_SwayFlap"), SwayPhaseId = Shader.PropertyToID("_SwayPhase");

    public override int RaiseOrder => 40;
    public override int DrawRound => 0;

    public override void Raise(RaisedIsland island)
    {
        var look = island.Of<GroundLookStep.Made>();
        island.Of<Made>().grass = new GrassShells(island.plan, island.heights, island.colorBytes, island.n, island.step, block => GroundLookStep.Shade(block, look), island.fine, island.Of<BrokenCliffsStep.Made>().bare, island.Of<RocksStep.Made>().sheltered);
    }

    public override void EveryFrame(Islands islands)
    {
        double now = GameClock.Now;
        var (b0, b1, b2, b3) = GrassPlan.Bands(now);
        Shader.SetGlobalVector(GrassBandsId, new Vector4(b0, b1, b2, b3));
        var seen = GrassPlan.Seen(GrassShells.Few);
        Shader.SetGlobalVector(GrassSwayId, new Vector4(GrassPlan.Flutter(now), GrassPlan.Tall, seen.fadeFrom, seen.reach));
        var sway = SwayPlan.At(now, theSea.Here ? theSea.Weather.WindSpeed : 0f);
        Shader.SetGlobalVector(SwayBendId, sway.Bend);
        Shader.SetGlobalVector(SwayFlapId, sway.Flap);
        Shader.SetGlobalVector(SwayPhaseId, sway.Phases);
        PlantStand.Flash = PlantStand.FlashOf(sway);
    }

    public override void Draw(RaisedIsland island, Camera eye)
    {
        var material = UnderfootStep.Grass(island, island.owner.grass);
        var grass = island.Of<Made>().grass;
        if (material == null || eye == null || grass == null) return;
        grass.Draw(material, eye, island.root.transform.localToWorldMatrix);
    }

    public override void Drop(RaisedIsland island)
    {
        var g = island.Of<Made>();
        g.grass?.Release();
        g.grass = null;
    }
}
