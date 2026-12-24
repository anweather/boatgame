// What covers a hand-shaped island's ground at a place (#1625): sand, grass, leaf litter under the wood and bare stone, as one colour (linear light) with the share that is stone and the share that is wet or bare; and the game's MadeLook for the island file.
using UnityEngine;

public readonly struct Look
{
    public readonly Color soft;
    public readonly float stone, sand, grass;

    public Look(Color soft, float stone, float sand, float grass)
    {
        this.soft = soft;
        this.stone = stone;
        this.sand = sand;
        this.grass = grass;
    }
}

public static class Looks
{
    static readonly Color Sand = new(0.66f, 0.54f, 0.33f), Under = new(0.6f, 0.56f, 0.4f), Lush = new(0.05f, 0.125f, 0.022f), Bright = new(0.115f, 0.185f, 0.036f), Dry = new(0.24f, 0.22f, 0.075f), Litter = new(0.055f, 0.06f, 0.024f), Weed = new(0.16f, 0.2f, 0.11f);

    public static readonly Look Turf = new(new Color(0.08f, 0.14f, 0.03f), 0f, 0f, 1f);

    public static Look At(SongIsland land, Vector2 p)
    {
        float h = land.Height(p), slope = land.Slope(p);
        if (h < 0f)
        {
            float coral = Shaping.Between(0.12f, 0.5f, Shaping.Rough(p, 36f, 3, 401)) * Shaping.Between(-1.2f, -3f, h);
            float rocky = Shaping.Between(0.35f, 0.8f, slope);
            return new Look(Color.Lerp(Under, Weed, coral), rocky, 1f, 0f);
        }
        float beach = Shaping.Between(3.4f, 2.1f, h + 0.7f * Shaping.Rough(p, 18f, 2, 403)) * Shaping.Between(0.5f, 0.3f, slope);
        float wet = Shaping.Between(14f, 2f, land.WaterOff(p));
        float dry = Shaping.Between(-0.25f, 0.5f, Shaping.Rough(p, 90f, 3, 405) + (h > 120f ? 0.25f : 0f) - 0.8f * wet);
        var green = Color.Lerp(Color.Lerp(Lush, Bright, Shaping.Between(-0.4f, 0.4f, Shaping.Rough(p, 34f, 3, 407))), Dry, 0.42f * dry);
        green = Color.Lerp(green, Litter, 0.65f * land.Wood(p, h, slope));
        float stone = Shaping.Between(0.95f, 1.6f, slope + 0.35f * Shaping.Rough(p, 26f, 3, 411));
        return new Look(Color.Lerp(green, Sand, beach), stone, beach, 1f - beach);
    }

    public static MadeLook Made(SongIsland land, Vector2 p)
    {
        float h = land.Height(p);
        if (land.WaterOff(p) < 0f) return MadeLook.River;
        if (h <= 0f) return MadeLook.Sea;
        var look = At(land, p);
        if (look.stone > 0.5f) return MadeLook.Cliff;
        if (look.sand > 0.5f) return MadeLook.Beach;
        return h < 40f ? MadeLook.Low : h < 150f ? MadeLook.Mid : MadeLook.High;
    }
}
