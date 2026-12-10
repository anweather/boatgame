using UnityEngine;

// One piece of a household thing (C146): a box, a round (a cylinder along its own up) or a ball, where it sits, its size, its turn, its stuff, and whether it is a mend or a toy's paint.
public enum ThingShape { Box, Round, Ball }

public readonly struct ThingPart
{
    public readonly string name;
    public readonly ThingShape shape;
    public readonly ThingStuff stuff;
    public readonly Vector3 at, size;
    public readonly Quaternion turn;
    public readonly bool mend;
    public readonly int dye;

    public ThingPart(string name, ThingShape shape, ThingStuff stuff, Vector3 at, Vector3 size, Quaternion turn, bool mend, int dye)
    {
        this.name = name;
        this.shape = shape;
        this.stuff = stuff;
        this.at = at;
        this.size = size;
        this.turn = turn;
        this.mend = mend;
        this.dye = dye;
    }

    public KitLook Look => ThingStuffs.Look(stuff);
    public bool Painted => dye >= 0;
    public Color Colour => Painted ? KitPalette.Dye(dye) : KitPalette.SwatchOf(Look).colour;

    public Vector3 Point(Vector3 local) => at + turn * Vector3.Scale(local, size);

    public float Thinnest => shape == ThingShape.Box ? Mathf.Min(size.x, Mathf.Min(size.y, size.z)) : Mathf.Min(size.x, size.z);
    public float Longest => Mathf.Max(size.x, Mathf.Max(size.y, size.z));
}
