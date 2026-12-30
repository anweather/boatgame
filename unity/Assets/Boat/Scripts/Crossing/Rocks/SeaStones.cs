using UnityEngine;

// The one kind of stone every rock of a sea is of (-sea-on-the-way): the world's sea is parted into waters some SeaWide across whose edges wander, each with a stone fixed by the seed, so that a crew knows by the colour of the rocks which sea it is on. How each stone lies in beds, cracks and wears, and its colours as light.
public enum SeaStone { Chalk, RedStone, Basalt, Granite }

public readonly struct SeaStoneKind
{
    public readonly float bed, joint, relief, soft, dip;
    public readonly Vector3 old, dark, pale, softColour;

    public SeaStoneKind(float bed, float joint, float relief, float soft, float dip, Vector3 old, Vector3 dark, Vector3 pale, Vector3 softColour)
    {
        this.bed = bed;
        this.joint = joint;
        this.relief = relief;
        this.soft = soft;
        this.dip = dip;
        this.old = old;
        this.dark = dark;
        this.pale = pale;
        this.softColour = softColour;
    }
}

public static class SeaStones
{
    public const float SeaWide = 15000f;
    public const int Count = 4;
    const int Salt = 5757;

    static readonly SeaStoneKind[] kinds =
    {
        new(0.7f, 1.05f, 0.85f, 0.16f, 0.05f, new Vector3(0.56f, 0.54f, 0.47f), new Vector3(0.32f, 0.3f, 0.24f), new Vector3(0.78f, 0.76f, 0.69f), new Vector3(0.36f, 0.33f, 0.24f)),
        new(1.15f, 1.1f, 1f, 0.3f, 0.1f, new Vector3(0.34f, 0.165f, 0.09f), new Vector3(0.12f, 0.065f, 0.045f), new Vector3(0.55f, 0.35f, 0.21f), new Vector3(0.24f, 0.085f, 0.045f)),
        new(0.95f, 0.75f, 1.1f, 0.12f, 0.2f, new Vector3(0.12f, 0.108f, 0.098f), new Vector3(0.04f, 0.038f, 0.037f), new Vector3(0.27f, 0.25f, 0.22f), new Vector3(0.15f, 0.085f, 0.055f)),
        new(1.7f, 1.35f, 0.7f, 0f, 0.28f, new Vector3(0.36f, 0.3f, 0.265f), new Vector3(0.12f, 0.11f, 0.105f), new Vector3(0.6f, 0.5f, 0.44f), new Vector3(0.36f, 0.3f, 0.265f)),
    };

    public static SeaStoneKind KindOf(SeaStone stone) => kinds[(int)stone];

    public static SeaStone At(int seed, Vector2 world)
    {
        int around = Mathf.Max(1, Mathf.RoundToInt(World.Around / SeaWide));
        float wide = World.Around / around, x = (World.Wrap(world).x - World.West) / wide, y = world.y / wide, least = float.MaxValue;
        int i0 = Mathf.FloorToInt(x), j0 = Mathf.FloorToInt(y), found = 0;
        for (int j = j0 - 1; j <= j0 + 1; j++)
            for (int i = i0 - 1; i <= i0 + 1; i++)
            {
                int column = (i % around + around) % around;
                float dx = i + 0.2f + 0.6f * Seeded.Unit(seed, column, j, Salt) - x, dy = j + 0.2f + 0.6f * Seeded.Unit(seed, column, j, Salt + 1) - y, off = dx * dx + dy * dy;
                if (off >= least) continue;
                least = off;
                found = (int)(Seeded.Unit(seed, column, j, Salt + 2) * Count) % Count;
            }
        return (SeaStone)found;
    }
}
