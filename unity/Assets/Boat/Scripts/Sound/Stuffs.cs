using UnityEngine;

// What the walls, roofs and ground round the ears are made of, for the places heard behind -ears: how much of a sound each swallows and gives back, how dull what comes back is, and how much gets through it (thatch and mats swallow, stone rings, a stone hall, with its windows and doors, eight to ten decibels less), and a stuff guessed from the name of a thing a ray has hit.
public enum Stuff { None, Thatch, Cloth, Wood, Stone, Earth, Sand, Leaves, Water }

public static class Stuffs
{
    public const int Count = 9;

    static readonly float[] swallows = { 1f, 0.62f, 0.5f, 0.28f, 0.1f, 0.45f, 0.55f, 0.7f, 0.03f };
    static readonly float[] backHz = { 1000f, 1300f, 1800f, 4200f, 7000f, 1500f, 1200f, 1600f, 7000f };
    static readonly float[] throughDb = { 0f, -3f, -3f, -12f, -5.3f, -34f, -40f, -4f, -40f };
    static readonly float[] throughHz = { 16000f, 950f, 2200f, 420f, 1100f, 200f, 200f, 4500f, 300f };

    static readonly (string part, Stuff stuff)[] named =
    {
        ("thatch", Stuff.Thatch), ("straw", Stuff.Thatch), ("weed", Stuff.Thatch), ("roof", Stuff.Thatch), ("hut", Stuff.Thatch), ("mat", Stuff.Thatch), ("reed", Stuff.Thatch), ("baleen", Stuff.Thatch),
        ("sail", Stuff.Cloth), ("cloth", Stuff.Cloth), ("hide", Stuff.Cloth), ("awning", Stuff.Cloth), ("tent", Stuff.Cloth), ("hammock", Stuff.Cloth),
        ("deck", Stuff.Wood), ("plank", Stuff.Wood), ("wood", Stuff.Wood), ("hull", Stuff.Wood), ("boat", Stuff.Wood), ("ship", Stuff.Wood), ("raft", Stuff.Wood), ("log", Stuff.Wood), ("mast", Stuff.Wood), ("door", Stuff.Wood), ("stair", Stuff.Wood), ("floor", Stuff.Wood),
        ("palm", Stuff.Leaves), ("tree", Stuff.Leaves), ("leaf", Stuff.Leaves), ("bush", Stuff.Leaves),
        ("rock", Stuff.Stone), ("stone", Stuff.Stone), ("cliff", Stuff.Stone), ("bone", Stuff.Stone), ("wall", Stuff.Stone), ("arch", Stuff.Stone), ("coral", Stuff.Stone), ("quay", Stuff.Stone), ("shell", Stuff.Stone), ("ice", Stuff.Stone),
        ("sand", Stuff.Sand), ("beach", Stuff.Sand),
    };

    public static float Swallows(Stuff stuff) => swallows[(int)stuff];

    public static float BackHz(Stuff stuff) => backHz[(int)stuff];

    public static float Through(Stuff stuff) => Mathf.Pow(10f, throughDb[(int)stuff] / 20f);

    public static float ThroughHz(Stuff stuff) => throughHz[(int)stuff];

    public static Stuff Named(string name, Stuff otherwise)
    {
        if (string.IsNullOrEmpty(name)) return otherwise;
        foreach (var (part, stuff) in named)
            if (name.IndexOf(part, System.StringComparison.OrdinalIgnoreCase) >= 0) return stuff;
        return otherwise;
    }

    public static Stuff Ground(float up, float overSea) => up < 0.62f ? Stuff.Stone : overSea < 2.2f ? Stuff.Sand : Stuff.Earth;
}
