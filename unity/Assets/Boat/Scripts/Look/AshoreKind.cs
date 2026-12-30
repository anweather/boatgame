using UnityEngine;

// The twelve animals that move ashore (#246, -animals-ashore), the nine more that live with people (#99, -village-animals: from Dog on), the sea lion (#1782, -sea-lion; what its numbers mean: AshoreShapesSeaLion), and one of them as it is drawn at a moment: where it stands, the way it faces and the ground's lean, how far through its stride it is and how hard it goes, its head, whether it lies (and for the four-legged that live with people each end by itself, fore and hind, 0 standing and 1 down, since they get up one end at a time; lies, which way: AshoreShapes.Lays, the other side round if below nought, with roll how far it has settled into it; heard, an ear turned to a step; paw, a hind foot scratching at an ear, or kicking when its belly is scratched), its wings, and what is its own (a claw up, a throat filled, a fish in the bill). The numbers come from the life's sums (Life/Ashore), the body from AshoreShapes.
public enum AshoreKind
{
    Crab,
    Gull,
    Goat,
    Goose,
    Rabbit,
    Puffin,
    FruitBat,
    Frog,
    Firefly,
    Lark,
    Deer,
    Seal,
    Dog,
    Cat,
    Pig,
    Hen,
    Cock,
    Sheep,
    Duck,
    Flamingo,
    Snail,
    SeaLion,
}

public struct AshorePose
{
    public AshoreKind kind;
    public Vector3 at, up;
    public float facing, size, tint;
    public float stride, go, climb;
    public float bow, look, rest;
    public float wings, beat, roll;
    public float own;
    public float fore, hind, heard, paw;
    public int lies;
    public bool gone;

    public const int Count = 12;

    public Vector3 Ahead => new Vector3(Mathf.Sin(facing), 0f, Mathf.Cos(facing));
}
