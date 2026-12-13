using System.Collections.Generic;
using UnityEngine;

// The game filling the land's faces (R20, as SeaFacesFilled fills the sea's): once the game's assemblies load, after the face's reset and before any scene (R31), and in the Editor as it loads, every boat (Every<Boat>, each wearing ILandBoat) and the dock's bell that brings an own raft (OwnRafts.Strike). Only this file crosses from the land to the boats.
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
        public bool BellBrings() => OwnRafts.Instance != null && OwnRafts.Instance.Strike() != null;
        public Transform WreckLog(Transform parent, float thick, float length) => PartsDrawn.Draw(parent, "Hewn log", WreckParts.Log(thick, length), BuildingKit.Of(KitLook.Log));
        public Transform BrokenPlank(Transform parent, float length, float wide, float thick, int plank) => PartsDrawn.Draw(parent, "Broken plank", WreckParts.BrokenPlank(length, wide, thick, plank), BuildingKit.Of(KitLook.WornPlank));
        public Transform CrossLashing(Transform parent, Vector3 at, float beam, Vector3 logAt, float log) => PartsDrawn.Draw(parent, "Lashing", WreckParts.CrossLashing(at, beam, logAt, log), BuildingKit.Of(KitLook.Rope));
        public Transform FlaxBundle(Transform parent, float wide, float high, float length) => PartsDrawn.Draw(parent, "Bundle", CarriedParts.FlaxBundle(wide, high, length), BuildingKit.Of(KitLook.Flax));
        public Transform ResinLump(Transform parent, float size) => PartsDrawn.Draw(parent, "Lump", CarriedParts.ResinLump(size), BuildingKit.Of(KitLook.Resin));
        public Transform SailRoll(Transform parent, float thick, float length) => PartsDrawn.Draw(parent, "Roll", CarriedParts.SailRoll(thick, length), BuildingKit.Of(KitLook.Cloth));
        public Transform ClothStrip(Transform parent, Vector3 size) => PartsDrawn.Draw(parent, "Strip", CarriedParts.ClothStrip(size), BuildingKit.Of(KitLook.Cloth));
        public Transform RolledSail(Transform parent, float spar, float rolled, float rolledLong, float rolledAt) => PartsDrawn.Draw(parent, "Spar and rolled sail", WreckParts.RolledSail(spar, rolled, rolledLong, rolledAt), BuildingKit.Of(KitLook.Log));
    }
}
