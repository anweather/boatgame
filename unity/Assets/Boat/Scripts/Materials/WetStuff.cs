// How each stuff a built thing is made of takes the rain (#1110): one number for how porous it is (a porous thing drinks the water, darkens much and stays dull; a sealed one keeps its colour) and one for how smooth it is under a film of water, from 0 to 1 as a material's gloss is. Kit/KitWetLooks says which stuff each look is; Shaders/KitWet.hlsl draws by the two numbers. Plain C#, built in the core.
public sealed class WetStuff
{
    public readonly string name;
    public readonly float porous, shine;

    WetStuff(string name, float porous, float shine)
    {
        this.name = name;
        this.porous = porous;
        this.shine = shine;
    }

    public static readonly WetStuff
        Dry = new("nothing wets it", 0f, 0f),
        Thatch = new("thatch", 0.75f, 0.36f),
        Reed = new("reed and matting", 0.62f, 0.44f),
        RawWood = new("raw wood", 0.8f, 0.66f),
        SealedWood = new("tarred or oiled wood", 0.12f, 0.82f),
        Masonry = new("stone", 0.38f, 0.84f),
        Tile = new("tile", 0.24f, 0.88f),
        Plaster = new("plaster", 0.6f, 0.5f),
        Cloth = new("cloth", 0.9f, 0.26f),
        Rope = new("rope", 0.85f, 0.3f),
        Leaf = new("leaf", 0.1f, 0.78f),
        CapSkin = new("mushroom skin", 0.14f, 0.88f),
        CapFlesh = new("mushroom flesh", 0.5f, 0.6f),
        Earth = new("earth", 0.95f, 0.62f),
        Sand = new("sand", 0.9f, 0.48f),
        Shell = new("shell and glass", 0.04f, 0.92f),
        Skin = new("skin", 0.08f, 0.72f);

    public static readonly WetStuff[] All = { Dry, Thatch, Reed, RawWood, SealedWood, Masonry, Tile, Plaster, Cloth, Rope, Leaf, CapSkin, CapFlesh, Earth, Sand, Shell, Skin };
}
