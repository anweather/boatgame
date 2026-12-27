// How paving is laid, in numbers (the material library, #1769): how wide a stone is in metres, how far its middle strays from its place (jitter) and how round its corners are (both in stones; a cut stone's corners in metres), how much its top is domed, and half the width of a joint, the width of a stone's rounded rim and the depth of a joint, each from newly laid to old; how deep the ground lies open where a stone is gone, and how far a stone can sink; and the share of a stone's light the paving keeps when it is seen from too far for its stones to show (afar, measured by tools/ashore-bench: a line shows where the stones end if it is wrong). Coursed stones are cut and lie in rows, deep metres from row to row; the others are as they were found, bent out of their rows. Sunk at the middle of its age is the city in the cave's, whose shader keeps the same numbers fixed (Paving.hlsl).
public sealed class PavingLaying
{
    public readonly string name;
    public readonly bool coursed;
    public readonly float wide, deep, jitter, corner, dome, jointNew, jointOld, rimNew, rimOld, openNew, openOld, hollow, sinks, afar;

    PavingLaying(string name, bool coursed, float wide, float deep, float jitter, float corner, float dome, (float from, float to) joint, (float from, float to) rim, (float from, float to) open, float hollow, float sinks, float afar)
    {
        this.name = name;
        this.coursed = coursed;
        this.wide = wide;
        this.deep = deep;
        this.jitter = jitter;
        this.corner = corner;
        this.dome = dome;
        jointNew = joint.from;
        jointOld = joint.to;
        rimNew = rim.from;
        rimOld = rim.to;
        openNew = open.from;
        openOld = open.to;
        this.hollow = hollow;
        this.sinks = sinks;
        this.afar = afar;
    }

    public static readonly PavingLaying Sunk = new("sunk stones", false, 0.31f, 0.31f, 0.72f, 0.16f, 0f, (0.005f, 0.022f), (0.007f, 0.033f), (0.012f, 0.04f), 0.075f, 0.035f, 0.82f);
    public static readonly PavingLaying Cobbles = new("rounded cobbles", false, 0.15f, 0.15f, 0.5f, 0.2f, 1f, (0.003f, 0.009f), (0.01f, 0.021f), (0.012f, 0.026f), 0.055f, 0.022f, 0.82f);
    public static readonly PavingLaying Flags = new("flat flags", true, 0.62f, 0.44f, 0.5f, 0.03f, 0f, (0.003f, 0.013f), (0.004f, 0.022f), (0.007f, 0.028f), 0.06f, 0.03f, 0.805f);

    public static readonly PavingLaying[] All = { Sunk, Cobbles, Flags };

    public float Joint(float age) => jointNew + (jointOld - jointNew) * age;
    public float Rim(float age) => rimNew + (rimOld - rimNew) * age;
    public float Open(float age) => openNew + (openOld - openNew) * age;
}
