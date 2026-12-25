using UnityEngine;

// Boat against boat (D24, B295): the hull strike both ways, each hull holed by the speed it loses to the blow (the closing speed shared out by the two masses, as on a reef: Bilge.HoledBy), the one whose stem took it holed less; the push that drives them apart, on their bodies; and no fight's holes let in more than a full crew bailing takes out (Bilge.FoughtMost), so only the sea finishes a boat. HoledOn is one side's own share, for a boat that hears of the blow alone (Unity's collision, where the physics has already pushed them apart).
public readonly struct RamBlow
{
    public readonly float closing, aLoses, bLoses, aHoled, bHoled;
    public readonly Vector3 impulse;

    public RamBlow(float closing, float aLoses, float bLoses, float aHoled, float bHoled, Vector3 impulse)
    {
        this.closing = closing;
        this.aLoses = aLoses;
        this.bLoses = bLoses;
        this.aHoled = aHoled;
        this.bHoled = bHoled;
        this.impulse = impulse;
    }

    public bool Struck => closing > 0f;
}

public static class Ramming
{
    public const float Bounce = 0.3f;
    public const float StemHoled = 0.5f;
    public const float StemReach = 0.3f;

    public static bool AtTheStem(BoatDesign d, Vector3 local) => local.z > d.length * (0.5f - StemReach * 0.5f);

    public static RamBlow Of(float aMass, Vector3 aVelocity, bool aStem, float bMass, Vector3 bVelocity, bool bStem, Vector3 aToB)
    {
        var n = aToB.normalized;
        float closing = Vector3.Dot(aVelocity - bVelocity, n);
        if (closing <= 0f || aMass <= 0f || bMass <= 0f) return default;
        float j = Push(aMass, bMass, closing);
        float aLoses = j / aMass, bLoses = j / bMass;
        return new RamBlow(closing, aLoses, bLoses, Holes(aLoses, aStem), Holes(bLoses, bStem), n * j);
    }

    static float Push(float mass, float otherMass, float closing) => (1f + Bounce) * mass * otherMass / (mass + otherMass) * closing;

    static float Holes(float loses, bool stem) => Bilge.HoledBy(loses) * (stem ? StemHoled : 1f);

    public static float Loses(float mass, float otherMass, float closing) =>
        closing <= 0f || mass <= 0f || otherMass <= 0f ? 0f : Push(mass, otherMass, closing) / mass;

    public static float HoledOn(float mass, float otherMass, float closing, bool stem) => Holes(Loses(mass, otherMass, closing), stem);

    public static RamBlow Strike(IBody a, BoatDesign aDesign, Bilge aBilge, IBody b, BoatDesign bDesign, Bilge bBilge, Vector3 at, Vector3 aToB, float dt)
    {
        var aLocal = a.InverseTransformDirection(at - a.Position);
        var bLocal = b.InverseTransformDirection(at - b.Position);
        var blow = Of(a.Mass, a.GetPointVelocity(at), AtTheStem(aDesign, aLocal), b.Mass, b.GetPointVelocity(at), AtTheStem(bDesign, bLocal), aToB);
        if (!blow.Struck) return blow;
        a.AddForceAtPosition(-blow.impulse / dt, at);
        b.AddForceAtPosition(blow.impulse / dt, at);
        aBilge?.Fought(blow.aHoled);
        bBilge?.Fought(blow.bHoled);
        return blow;
    }
}
