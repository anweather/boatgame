// What the hollow's town is made of: each look's colour, how it is drawn on the page (its kind), how smooth it is and how much light it gives of itself.
using System.Collections.Generic;

public enum Kind { Rock, Flow, Rubble, Plaster, Wood, Cloth, Rope, Metal, Clay, Glow, Leaf, Flesh, Water, Straw, Paving, Day }

public readonly struct Look
{
    public readonly string name;
    public readonly float r, g, b, smooth, glows;
    public readonly Kind kind;

    public Look(string name, Kind kind, float r, float g, float b, float smooth = 0.1f, float glows = 0f)
    {
        this.name = name;
        this.kind = kind;
        this.r = r;
        this.g = g;
        this.b = b;
        this.smooth = smooth;
        this.glows = glows;
    }

    public float Mean => (r + g + b) / 3f;

    public static readonly List<Look> All = new()
    {
        new("rock", Kind.Rock, 0.215f, 0.2f, 0.19f, 0.55f),
        new("flow", Kind.Flow, 0.64f, 0.6f, 0.52f, 0.5f),
        new("block", Kind.Rock, 0.25f, 0.235f, 0.22f, 0.35f),
        new("rubble", Kind.Rubble, 0.36f, 0.34f, 0.31f, 0.12f),
        new("white", Kind.Plaster, 0.72f, 0.69f, 0.62f, 0.1f),
        new("sooted", Kind.Plaster, 0.42f, 0.38f, 0.33f, 0.1f),
        new("ochre", Kind.Plaster, 0.55f, 0.4f, 0.24f, 0.1f),
        new("paving", Kind.Paving, 0.43f, 0.41f, 0.37f, 0.42f),
        new("plank", Kind.Wood, 0.34f, 0.25f, 0.17f, 0.18f),
        new("grey plank", Kind.Wood, 0.36f, 0.33f, 0.29f, 0.14f),
        new("dark plank", Kind.Wood, 0.17f, 0.115f, 0.075f, 0.25f),
        new("blue plank", Kind.Wood, 0.13f, 0.2f, 0.26f, 0.22f),
        new("red plank", Kind.Wood, 0.36f, 0.12f, 0.08f, 0.22f),
        new("pole", Kind.Wood, 0.29f, 0.215f, 0.145f, 0.18f),
        new("linen", Kind.Cloth, 0.7f, 0.65f, 0.54f),
        new("undyed", Kind.Cloth, 0.54f, 0.47f, 0.36f),
        new("rust", Kind.Cloth, 0.5f, 0.18f, 0.09f),
        new("saffron", Kind.Cloth, 0.68f, 0.42f, 0.11f),
        new("ink", Kind.Cloth, 0.09f, 0.115f, 0.17f),
        new("plum", Kind.Cloth, 0.25f, 0.1f, 0.13f),
        new("green cloth", Kind.Cloth, 0.12f, 0.36f, 0.16f),
        new("rope", Kind.Rope, 0.48f, 0.38f, 0.24f),
        new("iron", Kind.Metal, 0.1f, 0.1f, 0.105f, 0.55f),
        new("brass", Kind.Metal, 0.56f, 0.38f, 0.14f, 0.7f),
        new("clay", Kind.Clay, 0.42f, 0.21f, 0.12f, 0.25f),
        new("pale clay", Kind.Clay, 0.55f, 0.46f, 0.35f, 0.3f),
        new("glaze", Kind.Clay, 0.13f, 0.2f, 0.24f, 0.75f),
        new("slate", Kind.Paving, 0.17f, 0.18f, 0.2f, 0.5f),
        new("shade", Kind.Glow, 1f, 0.56f, 0.2f, 0f, 1f),
        new("flame", Kind.Glow, 1f, 0.68f, 0.3f, 0f, 4.5f),
        new("ember", Kind.Glow, 1f, 0.24f, 0.05f, 0f, 2.6f),
        new("cress", Kind.Leaf, 0.13f, 0.42f, 0.09f, 0.3f),
        new("leaf", Kind.Leaf, 0.1f, 0.26f, 0.07f, 0.2f),
        new("mushroom", Kind.Flesh, 0.66f, 0.56f, 0.44f, 0.3f),
        new("brown cap", Kind.Flesh, 0.42f, 0.24f, 0.13f, 0.4f),
        new("fish", Kind.Flesh, 0.62f, 0.56f, 0.52f, 0.7f),
        new("bread", Kind.Flesh, 0.55f, 0.33f, 0.15f, 0.15f),
        new("straw", Kind.Straw, 0.52f, 0.41f, 0.22f),
        new("crystal", Kind.Metal, 0.66f, 0.7f, 0.74f, 0.95f),
        new("green lamp", Kind.Glow, 0.2f, 0.85f, 0.3f, 0f, 1.2f),
        new("moss", Kind.Leaf, 0.12f, 0.2f, 0.07f, 0.2f),
        new("skylit", Kind.Day, 0.5f, 0.72f, 1f, 0f, 1f),
        new("char", Kind.Wood, 0.05f, 0.045f, 0.04f, 0.2f),
        new("pan water", Kind.Water, 0.05f, 0.09f, 0.09f, 1f),
        new("white wall", Kind.Plaster, 0.68f, 0.66f, 0.61f, 0.45f),
        new("day rock", Kind.Rock, 0.4f, 0.38f, 0.34f, 0.2f),
    };

    static readonly Dictionary<string, byte> number = Numbered();

    static Dictionary<string, byte> Numbered()
    {
        var d = new Dictionary<string, byte>();
        for (int i = 0; i < All.Count; i++) d[All[i].name] = (byte)i;
        return d;
    }

    public static byte Of(string name) => number[name];
}
