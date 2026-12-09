using System.Collections.Generic;
using UnityEngine;

// One variation of one household thing (C146): its parts on the ground at y 0, its front toward -z, how it was worn or mended, how far it sinks into earth, the ground it treads or rings round it, and the heights a body uses it at.
[System.Flags]
public enum ThingWear { Sound = 0, Worn = 1, Mended = 2, Joint = 4, Missing = 8 }

public enum ThingRest { Stands, Leans, Lies, Hangs, Backed }

public sealed class ThingRecipe
{
    public readonly ThingKind kind;
    public readonly int variation;
    public readonly bool wall;
    public readonly string tells;
    public readonly ThingWear wear;
    public readonly List<ThingPart> parts = new();
    public ThingRest rest = ThingRest.Stands;
    public float sink, trodden, ring;
    public float seat = float.NaN, top = float.NaN, grip = float.NaN;

    public ThingRecipe(ThingKind kind, int variation, bool wall, string tells, ThingWear wear)
    {
        this.kind = kind;
        this.variation = variation;
        this.wall = wall;
        this.tells = tells;
        this.wear = wear;
    }

    public ThingGroup Group => ThingKinds.GroupOf(kind);
    public bool Is(ThingWear w) => (wear & w) == w;
    public bool HasSeat => !float.IsNaN(seat);
    public bool HasTop => !float.IsNaN(top);
    public string Name => wall ? $"{ThingKinds.Words(kind)} against a wall, {variation}" : $"{ThingKinds.Words(kind)}, {variation}";

    public void Bounds(out Vector3 lo, out Vector3 hi)
    {
        lo = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
        hi = -lo;
        foreach (var part in parts)
            foreach (var p in ThingMesh.Corners(part))
            {
                lo = Vector3.Min(lo, p);
                hi = Vector3.Max(hi, p);
            }
    }

    public IEnumerable<ThingPart> Named(string start)
    {
        foreach (var part in parts)
            if (part.name.StartsWith(start)) yield return part;
    }

    public float HighestOf(string start)
    {
        float y = float.MinValue;
        foreach (var part in Named(start))
            foreach (var p in ThingMesh.Corners(part)) y = Mathf.Max(y, p.y);
        return y;
    }
}
