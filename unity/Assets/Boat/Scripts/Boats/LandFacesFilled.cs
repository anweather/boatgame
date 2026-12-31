using System.Collections.Generic;
using UnityEngine;

// The game filling the land's faces (R20, as SeaFacesFilled fills the sea's): once the game's assemblies load, after the face's reset and before any scene (R31), and in the Editor as it loads, every boat (Every<Boat>, each wearing ILandBoat) and the dock's bell that brings an own raft (OwnRafts.Strike), and the lamp's look and its place on the raft's pole. Only this file crosses from the land to the boats.
public static class LandFacesFilled
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
#if UNITY_EDITOR
    [UnityEditor.InitializeOnLoadMethod]
#endif
    public static void Fill() => LandFaces.Fill(new BoatsFace());

    sealed class BoatsFace : ILandBoats
    {
        public IReadOnlyList<ILandBoat> All => Every<Boat>.All;
        public bool BellBrings(int player) => OwnRafts.Instance != null && OwnRafts.Instance.Strike(OwnRafts.KeyOf(player)) != null;
        public void DrawTheLamp(Transform lamp) => FoundLampLight.Draw(lamp);
        public Vector3? LampHangsAt(ILandBoat boat) => boat is Boat b && RaftMadeShown.WaitsForALamp(b) ? RaftMade.LampAt : null;
    }
}
