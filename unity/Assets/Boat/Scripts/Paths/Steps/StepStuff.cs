using UnityEngine;

// What people make steps of where a path climbs (699): what lies there. The ground and the island's stone and wood choose; a path may ask for one by name.
public enum StepStuff
{
    Logs,
    Squared,
    Slabs,
    Hewn,
    Drift,
}

public struct StepsPlace
{
    public PathGround ground;
    public float wood, ledges, bareRock, fromBeach;
    public bool tools;

    public StepStuff Chosen()
    {
        if (fromBeach < 25f && ground == PathGround.Sand) return StepStuff.Drift;
        if (bareRock > 0.5f || ground == PathGround.Rock) return StepStuff.Hewn;
        if (ledges > 0.35f && ledges >= wood * 0.6f) return StepStuff.Slabs;
        if (wood > 0.2f) return tools ? StepStuff.Squared : StepStuff.Logs;
        if (ledges > 0f) return StepStuff.Slabs;
        return fromBeach < 120f ? StepStuff.Drift : StepStuff.Slabs;
    }
}

public struct StepSizes
{
    public float leastRise, mostRise, leastTread, deep, proud, dips;

    public static StepSizes Of(StepStuff stuff)
    {
        switch (stuff)
        {
            case StepStuff.Logs: return new StepSizes { leastRise = 0.11f, mostRise = 0.19f, leastTread = 0.3f, deep = 0.17f, proud = 0.035f, dips = 0.05f };
            case StepStuff.Squared: return new StepSizes { leastRise = 0.13f, mostRise = 0.19f, leastTread = 0.32f, deep = 0.2f, proud = 0.025f, dips = 0.045f };
            case StepStuff.Slabs: return new StepSizes { leastRise = 0.1f, mostRise = 0.21f, leastTread = 0.3f, deep = 0.48f, proud = 0.02f, dips = 0.025f };
            case StepStuff.Hewn: return new StepSizes { leastRise = 0.12f, mostRise = 0.23f, leastTread = 0.26f, deep = 0f, proud = 0f, dips = 0.06f };
            default: return new StepSizes { leastRise = 0.1f, mostRise = 0.2f, leastTread = 0.32f, deep = 0.18f, proud = 0.05f, dips = 0.05f };
        }
    }
}
