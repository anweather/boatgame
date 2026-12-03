using System;

// A hull's tuning in the water as one value (R29): Kerner's pressure drag and suction (C_PD1, C_PD2, f_P; C_SD1, C_SD2, f_S) and how much of them the hull feels along and across, the eddies off it as it turns, the slamming, the wave-making drag, its planing cap and the speed wall. Default is the tuning a hull has unless told; Fault names the first number out of its range, and Validated throws on it, so HullWater never steps with a tuning its sums cannot take.
public struct HullWaterParameters
{
    public float slips;
    public float slipsAcross;
    public float pressureLinear;
    public float pressureQuadratic;
    public float pressureFalloff;
    public float suctionLinear;
    public float suctionQuadratic;
    public float suctionFalloff;
    public float eddy;
    public float slamAt;
    public float slamPower;
    public float slamMost;
    public float waterlineLength;
    public float waveDragAtHullSpeed;
    public float referenceSpeed;
    public float dragMass;
    public float planingDrag;
    public float speedWall;

    public const float SlipsAcrossAsAlong = -1f;

    public static HullWaterParameters Default => new HullWaterParameters
    {
        slips = 1f,
        slipsAcross = SlipsAcrossAsAlong,
        pressureLinear = 100f,
        pressureQuadratic = 520f,
        pressureFalloff = 2f,
        suctionLinear = 100f,
        suctionQuadratic = 200f,
        suctionFalloff = 2f,
        eddy = 0.5f,
        slamAt = 160f,
        slamPower = 2f,
        slamMost = 8f,
        waterlineLength = 5f,
        waveDragAtHullSpeed = 0.03f,
        referenceSpeed = 1f,
    };

    public string Fault() =>
        NotAtLeastNothing(nameof(slips), slips) ??
        NotANumber(nameof(slipsAcross), slipsAcross) ??
        NotAtLeastNothing(nameof(pressureLinear), pressureLinear) ??
        NotAtLeastNothing(nameof(pressureQuadratic), pressureQuadratic) ??
        NotOverNothing(nameof(pressureFalloff), pressureFalloff) ??
        NotAtLeastNothing(nameof(suctionLinear), suctionLinear) ??
        NotAtLeastNothing(nameof(suctionQuadratic), suctionQuadratic) ??
        NotOverNothing(nameof(suctionFalloff), suctionFalloff) ??
        NotAtLeastNothing(nameof(eddy), eddy) ??
        NotOverNothing(nameof(slamAt), slamAt) ??
        NotOverNothing(nameof(slamPower), slamPower) ??
        NotAtLeastNothing(nameof(slamMost), slamMost) ??
        NotAtLeastNothing(nameof(waterlineLength), waterlineLength) ??
        NotAtLeastNothing(nameof(waveDragAtHullSpeed), waveDragAtHullSpeed) ??
        NotOverNothing(nameof(referenceSpeed), referenceSpeed) ??
        NotAtLeastNothing(nameof(dragMass), dragMass) ??
        NotAtLeastNothing(nameof(planingDrag), planingDrag) ??
        NotAtLeastNothing(nameof(speedWall), speedWall);

    public HullWaterParameters Validated()
    {
        var fault = Fault();
        if (fault != null) throw new ArgumentOutOfRangeException(nameof(HullWaterParameters), fault);
        return this;
    }

    static bool Finite(float x) => !float.IsNaN(x) && !float.IsInfinity(x);

    static string NotANumber(string name, float x) => Finite(x) ? null : $"{name} is {x}, not a number";

    static string NotAtLeastNothing(string name, float x) => Finite(x) && x >= 0f ? null : $"{name} is {x}: it must be 0 or more";

    static string NotOverNothing(string name, float x) => Finite(x) && x > 0f ? null : $"{name} is {x}: it must be more than 0";
}
