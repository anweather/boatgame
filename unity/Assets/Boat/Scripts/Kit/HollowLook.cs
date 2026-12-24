// What the hollow's town is made of (-hollow), as the page and the game share it: each look's colour as light, its kind, how smooth it is and how much light it gives of itself. How the kit paints them: HollowLookPaint.cs.
using System.Collections.Generic;

public enum HollowKind { Rock, Flow, Rubble, Plaster, Wood, Cloth, Rope, Metal, Clay, Glow, Leaf, Flesh, Water, Straw, Paving, Day }

public readonly partial struct HollowLook
{
    public readonly string name;
    public readonly float r, g, b, smooth, glows;
    public readonly HollowKind kind;

    public HollowLook(string name, HollowKind kind, float r, float g, float b, float smooth = 0.1f, float glows = 0f)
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

    public static readonly List<HollowLook> All = new()
    {
        new("rock", HollowKind.Rock, 0.215f, 0.2f, 0.19f, 0.55f),
        new("flow", HollowKind.Flow, 0.64f, 0.6f, 0.52f, 0.5f),
        new("block", HollowKind.Rock, 0.25f, 0.235f, 0.22f, 0.35f),
        new("rubble", HollowKind.Rubble, 0.36f, 0.34f, 0.31f, 0.12f),
        new("white", HollowKind.Plaster, 0.72f, 0.69f, 0.62f, 0.1f),
        new("sooted", HollowKind.Plaster, 0.42f, 0.38f, 0.33f, 0.1f),
        new("ochre", HollowKind.Plaster, 0.55f, 0.4f, 0.24f, 0.1f),
        new("paving", HollowKind.Paving, 0.43f, 0.41f, 0.37f, 0.42f),
        new("plank", HollowKind.Wood, 0.34f, 0.25f, 0.17f, 0.18f),
        new("grey plank", HollowKind.Wood, 0.36f, 0.33f, 0.29f, 0.14f),
        new("dark plank", HollowKind.Wood, 0.17f, 0.115f, 0.075f, 0.25f),
        new("blue plank", HollowKind.Wood, 0.13f, 0.2f, 0.26f, 0.22f),
        new("red plank", HollowKind.Wood, 0.36f, 0.12f, 0.08f, 0.22f),
        new("pole", HollowKind.Wood, 0.29f, 0.215f, 0.145f, 0.18f),
        new("linen", HollowKind.Cloth, 0.7f, 0.65f, 0.54f),
        new("undyed", HollowKind.Cloth, 0.54f, 0.47f, 0.36f),
        new("rust", HollowKind.Cloth, 0.5f, 0.18f, 0.09f),
        new("saffron", HollowKind.Cloth, 0.68f, 0.42f, 0.11f),
        new("ink", HollowKind.Cloth, 0.09f, 0.115f, 0.17f),
        new("plum", HollowKind.Cloth, 0.25f, 0.1f, 0.13f),
        new("green cloth", HollowKind.Cloth, 0.12f, 0.36f, 0.16f),
        new("rope", HollowKind.Rope, 0.48f, 0.38f, 0.24f),
        new("iron", HollowKind.Metal, 0.1f, 0.1f, 0.105f, 0.55f),
        new("brass", HollowKind.Metal, 0.56f, 0.38f, 0.14f, 0.7f),
        new("clay", HollowKind.Clay, 0.42f, 0.21f, 0.12f, 0.25f),
        new("pale clay", HollowKind.Clay, 0.55f, 0.46f, 0.35f, 0.3f),
        new("glaze", HollowKind.Clay, 0.13f, 0.2f, 0.24f, 0.75f),
        new("slate", HollowKind.Paving, 0.17f, 0.18f, 0.2f, 0.5f),
        new("shade", HollowKind.Glow, 1f, 0.56f, 0.2f, 0f, 1f),
        new("flame", HollowKind.Glow, 1f, 0.68f, 0.3f, 0f, 4.5f),
        new("ember", HollowKind.Glow, 1f, 0.24f, 0.05f, 0f, 2.6f),
        new("cress", HollowKind.Leaf, 0.13f, 0.42f, 0.09f, 0.3f),
        new("leaf", HollowKind.Leaf, 0.1f, 0.26f, 0.07f, 0.2f),
        new("mushroom", HollowKind.Flesh, 0.66f, 0.56f, 0.44f, 0.3f),
        new("brown cap", HollowKind.Flesh, 0.42f, 0.24f, 0.13f, 0.4f),
        new("fish", HollowKind.Flesh, 0.62f, 0.56f, 0.52f, 0.7f),
        new("bread", HollowKind.Flesh, 0.55f, 0.33f, 0.15f, 0.15f),
        new("straw", HollowKind.Straw, 0.52f, 0.41f, 0.22f),
        new("crystal", HollowKind.Metal, 0.66f, 0.7f, 0.74f, 0.95f),
        new("green lamp", HollowKind.Glow, 0.2f, 0.85f, 0.3f, 0f, 1.2f),
        new("moss", HollowKind.Leaf, 0.12f, 0.2f, 0.07f, 0.2f),
        new("skylit", HollowKind.Day, 0.5f, 0.72f, 1f, 0f, 1f),
        new("char", HollowKind.Wood, 0.05f, 0.045f, 0.04f, 0.2f),
        new("pan water", HollowKind.Water, 0.02f, 0.032f, 0.032f, 1f),
        new("day rock", HollowKind.Rock, 0.4f, 0.38f, 0.34f, 0.2f),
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
