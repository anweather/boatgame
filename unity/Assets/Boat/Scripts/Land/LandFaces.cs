using System.Collections.Generic;
using UnityEngine;

// The land's faces on the boats above it (R20, as the sea's SeaFaces): every boat here, what the land does with one (stows the raft at the start, lays it and the canoe on the sea, puts things aboard, ties a tow, fits a sail), and the dock's bell that brings a raft. The game fills them once its assemblies load, before any scene (Boats/LandFacesFilled), and Boat wears ILandBoat; each play session begins unfilled (R31), and the boats read unfilled throw. The land names nothing of the boats but their plain plans.
public static class LandFaces
{
    static ILandBoats boats;

    public static bool Filled => boats != null;

    public static void Fill(ILandBoats boats) => LandFaces.boats = boats ?? throw new System.ArgumentNullException(nameof(boats));

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void Reset() => boats = null;

    public static ILandBoats Boats => boats ?? throw new System.InvalidOperationException("LandFaces.Boats is read before the game filled it (Boats/LandFacesFilled.Fill); a test that reset the faces fills them again");

    public static IReadOnlyList<ILandBoat> BoatsHere => Boats.All;

    public static bool Gone(object one) => one == null || (one is Object thing && thing == null);
}

public interface ILandBoats
{
    IReadOnlyList<ILandBoat> All { get; }
    bool BellBrings();
    Transform WreckLog(Transform parent, float thick, float length) => null;
    Transform BrokenPlank(Transform parent, float length, float wide, float thick, int plank) => null;
    Transform RolledSail(Transform parent, float spar, float rolled, float rolledLong, float rolledAt) => null;
    Transform CrossLashing(Transform parent, Vector3 at, float beam, Vector3 logAt, float log) => null;
    Transform FlaxBundle(Transform parent, float wide, float high, float length) => null;
    Transform ResinLump(Transform parent, float size) => null;
    Transform SailRoll(Transform parent, float thick, float length) => null;
    Transform ClothStrip(Transform parent, Vector3 size) => null;
}

public interface ILandBoat
{
    string name { get; }
    Transform transform { get; }
    GameObject gameObject { get; }
    bool isActiveAndEnabled { get; }
    void GetComponentsInChildren<T>(List<T> results);
    Component Deck { get; }
    Material RopeLook { get; }
    BoatDesign design { get; }
    bool remote { get; }
    bool ownRaft { get; }
    bool stowedAtStart { get; }
    bool IsTheRaft { get; }
    bool Lashed { get; }
    bool LashedAtStart { get; }
    ISharedBoat Shared { get; }
    Rigidbody Body { get; }
    float Floor { get; }
    Vector3 MastFoot { get; }
    bool Stowed { get; }
    bool MastBroken { get; }
    SailCloth Cloth { get; }
    bool HasSail { get; }
    float SailSet { get; set; }
    float SailArea { get; }
    Bollard TiedTo { get; }
    List<Loose> Cargo { get; }
    void Stow(bool stow);
    void Spare(bool aboard);
    void BreakMast();
    void StepMast();
    void SetSails(float set);
    void Fit(SailCloth cloth);
    void TakeInAnchors();
    void ShowTie(Bollard post, float length);
    Vector3 Floating(ISeaLevel sea, Vector3 at);
    Quaternion Level(ISeaLevel sea, Vector3 at, Quaternion turned);
    void LayOnSeaAgain();
    void Jump(Vector3 to, Quaternion turned);
    void Jumped();
}
