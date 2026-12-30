using System.Collections.Generic;
using UnityEngine;

// What is said to grow at each place of an island that had its life before its city (#1807), as the planting asks it: which of six kinds of growth lies there, or a stream's bed kept bare, how much of it is left (people cut a wood back), how close it is grazed, and what stands by itself: the great old trees, and what people planted or cut. Where the water's dirt stays (#1819, Washed) also how stony or how muddy it is with what lies there, how bare a stream or the sea keeps it, and how near a gravelly bed it stands. The planting's rules for such ground: PlantRulesLiving.
public enum Grows : byte { Nothing, Strand, Bare, Reed, Meadow, Scrub, Wood, Bed }

public struct LivingHere
{
    public bool any;
    public Grows grows;
    public float left, grazed, stony, muddy, bare, bedside;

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
    bool Washed { get; }
}
