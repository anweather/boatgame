using UnityEngine;

// Dry sand that runs in the wind (#1731), the half Unity holds: each frame how far the wind has carried the pattern's layers, whether the land's shader has it compiled in at all (LooksCompiled.Sand: only while a gust could move the sand and the detail is not low, and for the first few frames a ground stands, behind the dark, so that no first wind stops the game while the card's driver makes that form), and the shelter's map round the eye on the island it stands on, laid again as the eye goes or the wind turns. The rule is RunningSand, the map SandShelter, what stands there RunningSandStepMade.cs.
public sealed partial class RunningSandStep : RaisingStep
{
    static readonly int CarriedId = Shader.PropertyToID("_SandCarried"), ShelterId = Shader.PropertyToID("_SandShelter"), ShelterRectId = Shader.PropertyToID("_SandShelterRect");

    readonly ISea theSea = SeaInScene.Handed;
    readonly SandShelter shelter = new();
    Texture2D map;
    bool runs;
    int readying = LooksCompiled.ReadyFrames;
    RaisedIsland laidFor;

    public override void EveryFrame(Islands islands)
    {
        var sea = theSea.InScene;
        bool few = GrassShells.Few;
        runs = sea != null && RunningSand.Compiled(runs, few, sea.weather.WindSpeed, sea.weather.gusts);
        bool stands = false;
        if (readying > 0)
            foreach (var island in islands.Raised) stands |= island.Stands;
        LooksCompiled.Sand(RunningSand.Readies(ref readying, few, stands) || runs);
        if (runs) Shader.SetGlobalVector(CarriedId, RunningSand.Carried(GameClock.Now));
    }

    public override void Draw(RaisedIsland island, Camera eye)
    {
        if (!runs || eye == null || island.Of<Made>().stands is not { } stands) return;
        var at = new Vector2(eye.transform.position.x, eye.transform.position.z);
        var toward = theSea.InScene.weather.windToward;
        if (toward.sqrMagnitude < 1e-6f || (at - island.plan.centre).magnitude > island.plan.half + SandShelter.Side) return;
        if (laidFor == island && !shelter.Old(at, toward)) return;
        if (laidFor != island && laidFor?.root != null && (at - laidFor.plan.centre).sqrMagnitude < (at - island.plan.centre).sqrMagnitude) return;
        laidFor = island;
        shelter.Lay(at, toward, stands);
        if (map == null) map = RaisedIsland.Map("Sand's shelter", SandShelter.Texels, SandShelter.Texels, TextureFormat.RG16);
        map.SetPixelData(shelter.map, 0);
        map.Apply(false, false);
        Shader.SetGlobalTexture(ShelterId, map);
        Shader.SetGlobalVector(ShelterRectId, shelter.Rect);
    }

    public override void Drop(RaisedIsland island)
    {
        island.Of<Made>().stands = null;
        if (laidFor == island) laidFor = null;
    }

    public override void End(Islands islands)
    {
        runs = false;
        LooksCompiled.Sand(false);
        Shader.SetGlobalVector(ShelterRectId, Vector4.zero);
        RaisedIsland.Destroy(map);
        map = null;
        laidFor = null;
        shelter.laid = false;
    }
}
