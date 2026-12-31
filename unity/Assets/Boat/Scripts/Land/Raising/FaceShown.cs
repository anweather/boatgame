using System.Collections.Generic;
using UnityEngine;

// The material an island's ground is drawn with (662): the land's own, but where the island's broken cliffs are pale beds (-city-rock) the copy of it that paints steep bare ground as those cliffs are painted (LAND_FACED, Shaders/RockFaced.hlsl), made once and kept, its numbers handed to the shaders as the island is raised.
public static class FaceShown
{
    public const string Word = "LAND_FACED";

    static readonly Dictionary<Material, Material> copies = new();
    static readonly int OldId = Shader.PropertyToID("_FacedOld"), DarkId = Shader.PropertyToID("_FacedDark"), FreshId = Shader.PropertyToID("_FacedFresh"), SoftId = Shader.PropertyToID("_FacedSoft"), TurfId = Shader.PropertyToID("_FacedTurf");
    static readonly int LaidId = Shader.PropertyToID("_FacedLaid"), BeddedId = Shader.PropertyToID("_FacedBedded"), PartedId = Shader.PropertyToID("_FacedParted"), LinedId = Shader.PropertyToID("_FacedLined"), WateredId = Shader.PropertyToID("_FacedWatered");
    static readonly int LowId = Shader.PropertyToID("_FacedLow"), HighId = Shader.PropertyToID("_FacedHigh"), WayId = Shader.PropertyToID("_FacedWay");

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Begins() => copies.Clear();

    public static Material Land(RaisedIsland island)
    {
        var land = island.owner.material;
        var cliffs = island.Of<BrokenCliffsStep.Made>();
        if (JoinedRock.LayersIn(cliffs.rock) is not { } layers || layers.page != LayerPage.PaleBeds) return land;
        Hand(cliffs.look, layers);
        if (copies.TryGetValue(land, out var known) && known != null) return known;
        var copy = new Material(land) { name = land.name + ", its faces rock", hideFlags = HideFlags.DontSave };
        copy.EnableKeyword(Word);
        return copies[land] = copy;
    }

    static void Hand(CliffLook look, StoneLayers layers)
    {
        Shader.SetGlobalVector(OldId, look.old);
        Shader.SetGlobalVector(DarkId, look.dark);
        Shader.SetGlobalVector(FreshId, look.fresh);
        Shader.SetGlobalVector(SoftId, look.soft);
        Shader.SetGlobalVector(TurfId, look.turf);
        Shader.SetGlobalVector(LaidId, layers.Laid);
        Shader.SetGlobalVector(BeddedId, layers.Bedded);
        Shader.SetGlobalVector(PartedId, layers.Parted);
        Shader.SetGlobalVector(LinedId, layers.Lined);
        Shader.SetGlobalVector(WateredId, layers.Watered);
        Shader.SetGlobalVector(LowId, layers.page.masses.Sizes);
        Shader.SetGlobalVector(HighId, layers.page.masses.Leaning);
        Shader.SetGlobalVector(WayId, layers.page.masses.Rounding);
    }
}
