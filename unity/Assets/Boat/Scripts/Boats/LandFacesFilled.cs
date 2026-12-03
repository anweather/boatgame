using System.Collections.Generic;
using UnityEngine;

// The game filling the land's faces (R20, as SeaFacesFilled fills the sea's): before the first scene loads, and in the Editor as it loads, every boat (Every<Boat>, each wearing ILandBoat) and the dock's bell that brings an own raft (OwnRafts.Strike). Only this file crosses from the land to the boats.
public static class LandFacesFilled
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
#if UNITY_EDITOR
    [UnityEditor.InitializeOnLoadMethod]
#endif
    static void Fill() => LandFaces.Boats = new BoatsFace();

    sealed class BoatsFace : ILandBoats
    {
        public IReadOnlyList<ILandBoat> All => Every<Boat>.All;
        public bool BellBrings() => OwnRafts.Instance != null && OwnRafts.Instance.Strike() != null;
    }
}
