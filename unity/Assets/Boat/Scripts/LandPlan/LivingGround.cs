using System.Collections.Generic;
using UnityEngine;

// What is said to grow at each place of an island that had its life before its city (#1807), as the planting asks it: which of six kinds of growth lies there, or a stream's bed kept bare, how much of it is left (people cut a wood back), how close it is grazed, and what stands by itself: the great old trees, and what people planted or cut. On the Valley Island (ValleyLife) also how stony and how muddy a place is and how near the sand's edge; nought everywhere else. The planting's rules for such ground: PlantRulesLiving.
public enum Grows : byte { Nothing, Strand, Bare, Reed, Meadow, Scrub, Wood, Bed }

public struct LivingHere
{
    public bool any;
    public Grows grows;
    public float left, grazed, stony, muddy, bedside;

    public float Of(Grows kind) => grows == kind ? left : 0f;
}

public struct LivingStood
{
    public IslandPlant kind;
    public byte shape;
    public Vector2 at;
    public float size, high, turn, stem, crown, sunk, foot;
    public bool old, footed;

    public bool Hedge => !old && kind == IslandPlant.Hawthorn;
}

public interface ILivingGround
{
    LivingHere At(Vector2 p);
    List<LivingStood> Stood { get; }
}
