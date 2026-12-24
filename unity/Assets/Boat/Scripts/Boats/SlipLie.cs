using UnityEngine;

// How the crew's ship lies on a city's slip (-ship-on-the-slip, #1655): the slope of the bed she is built on, where along her the bed ends and the steeper ways begin, how deep they run, and where her own frame's origin is over the sea; from the city's slip (InAYard, her bow the same way from the street in every city) or a plain one for the bench (Bench). Ground says how high the slip's ground is at a distance down it, FrameGround the same in her own frame, where the bed is flat, so that ways, props and people stand on the true ground however the city lies.
public sealed class SlipLie
{
    public const float Ways = 1f / 8f;

    public readonly float grade, bedEnds, footDepth, over, headEnds;

    public SlipLie(float grade, float bedEnds, float headEnds, float over, float footDepth)
    {
        this.grade = grade;
        this.bedEnds = bedEnds;
        this.headEnds = headEnds;
        this.over = over;
        this.footDepth = footDepth;
    }

    public static readonly SlipLie Bench = InAYard(1.5f, 1f / 24f, 40f, 3.2f);

    public const float BowFrom = 9.4f, SternTo = 37.8f;

    public static float Middle => (BowFrom + SternTo) * 0.5f;

    public static SlipLie InAYard(float headHeight, float grade, float bed, float footDepth) => Of(headHeight, grade, bed, BowFrom, SternTo, footDepth);

    public static SlipLie Of(float headHeight, float grade, float bed, float shipFrom, float shipTo, float footDepth)
    {
        float middle = (shipFrom + shipTo) * 0.5f, lean = Mathf.Sqrt(1f + grade * grade), ground = headHeight - middle * grade;
        return new SlipLie(grade, (middle - bed) * lean, middle * lean, ground - SlipYard.G / lean, footDepth);
    }

    public float Tilt => -Mathf.Atan(grade) * Mathf.Rad2Deg;

    public Quaternion Turn => Quaternion.Euler(Tilt, 0f, 0f);

    public Vector3 World(Vector3 inHer) => new Vector3(0f, over, 0f) + Turn * inHer;

    public Vector3 InHer(Vector3 world) => Quaternion.Inverse(Turn) * (world - new Vector3(0f, over, 0f));

    float Origin => (Turn * new Vector3(0f, SlipYard.G, 0f)).z;

    float EndsAt => World(new Vector3(0f, SlipYard.G, bedEnds)).z;

    public float Ground(float z)
    {
        float level = over + (Turn * new Vector3(0f, SlipYard.G, 0f)).y, end = EndsAt;
        if (z >= end) return level + grade * (z - Origin);
        return Mathf.Max(-footDepth, level + grade * (end - Origin) - (end - z) * Ways);
    }

    public float FootAt => EndsAt - (Ground(EndsAt) + footDepth) / Ways;

    public float FrameGround(float z)
    {
        if (z >= bedEnds) return SlipYard.G;
        float w = World(new Vector3(0f, SlipYard.G, z)).z;
        return InHer(new Vector3(0f, Ground(w), w)).y;
    }
}
