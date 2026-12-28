// The water over the city under the sea in numbers (briefs 316, 329 and 361), the one place they are said: the game's shaders read them from City/Game/Shaders/DeepNumbers.hlsl and the page from tools/deep-page/page/water.js, both written by tools/deep-page/numbers.mjs. What is left of each colour straight down and along a look is the game's clear water's own (Shaders/UnderClear.hlsl: ClearFalls, ClearLost), and along a look clearer over a reef's edge.
using UnityEngine;

public static class DeepWater
{
    public static readonly Vector3 FallsDown = new(0.24f, 0.048f, 0.026f), TakesAlong = new(0.3f, 0.075f, 0.045f);
    public const float Clearer = 0.4f;

    public static readonly (string name, float value)[] Told =
    {
        (nameof(Clearer), Clearer), ("SeenTo", 110f), ("AirEnds", 14f),
        ("SkyGain", 1.7f), ("SkyLeast", 0.08f), ("SkyMost", 1.4f), ("SkyCurve", 0.72f), ("SkyFromBelow", 0.76f), ("SunFades", 60f), ("LampGain", 4f),
        ("ShaftsFrom", 12f), ("ShaftsWhole", 26f), ("ShaftsLeast", 0.6f), ("ShaftsMost", 1.5f),
        ("SunRed", 2.6f), ("SunGreen", 2.8f), ("SunBlue", 3.7f), ("ShaftsSharp", 2.65f), ("ShaftsRare", 3.3f), ("ShaftsTo", 5f), ("ShaftsLand", 2.5f), ("ShaftsSoft", 0.7f), ("ShaftsDots", 1.6f), ("ReachUnit", 0.0125f), ("ReachSpread", 0.25f),
        ("ShineSun", 1.6f), ("ShineRound", 0.35f), ("ShineSharp", 40f),
        ("VeilMuch", 1.5f), ("VeilSkyLeast", 0.03f), ("VeilSun", 0.5f), ("VeilShafts", 0.85f), ("VeilUnderRock", 4.5f), ("VeilOpenFrom", 0.1f), ("VeilOpenWhole", 0.6f), ("VeilLamps", 4.1f), ("VeilLampRed", 0.0105f), ("VeilLampGreen", 0.0165f), ("VeilLampBlue", 0.0195f),
        ("FaceWindow", 0.6614f), ("FaceLeans", 0.13f), ("FaceSky", 1.15f), ("FaceSun", 0.16f), ("FaceMirrors", 0.12f),
        ("GlowLevel", 1.6f), ("GlowToward", 1.8f), ("HaloMuch", 0.55f), ("HaloWide", 1.2f), ("HaloGrows", 0.07f), ("BallWide", 1.35f), ("BallMuch", 1.1f),
        ("FedFrom", -34.5f), ("FedWhole", -38.5f), ("FedNear", 0.12f),
    };

    public static Vector3 Left(float depth)
    {
        float d = Mathf.Max(0f, depth);
        return new Vector3(Mathf.Exp(-d * FallsDown.x), Mathf.Exp(-d * FallsDown.y), Mathf.Exp(-d * FallsDown.z));
    }

    public static Vector3 Through(float metres)
    {
        float m = Mathf.Max(0f, metres) * Clearer;
        return new Vector3(Mathf.Exp(-TakesAlong.x * m), Mathf.Exp(-TakesAlong.y * m), Mathf.Exp(-TakesAlong.z * m));
    }
}
