using UnityEngine;

// Boat against boat (D24, B295): the hull strike both ways, each hull holed by the speed it loses to the blow (the closing speed shared out by the two masses, as on a reef: Bilge.HoledBy), the one whose stem took it holed less; the push that drives them apart, on their bodies; and no fight's holes let in more than a full crew bailing takes out (Bilge.FoughtMost), so only the sea finishes a boat.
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
        float shared = aMass * bMass / (aMass + bMass);
        float j = (1f + Bounce) * shared * closing;
        float aLoses = j / aMass, bLoses = j / bMass;
        float aHoled = Bilge.HoledBy(aLoses) * (aStem ? StemHoled : 1f), bHoled = Bilge.HoledBy(bLoses) * (bStem ? StemHoled : 1f);
        return new RamBlow(closing, aLoses, bLoses, aHoled, bHoled, n * j);
    }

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
