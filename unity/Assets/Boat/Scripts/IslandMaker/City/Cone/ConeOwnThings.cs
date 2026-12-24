using UnityEngine;
using static ConePen;

// The one thing in a cone home that is only that household's (ConeRooms.Own), told by the words it is called by.
public static partial class ConeRooms
{
    public static void Own(ConePen p, ConeHome h, int seed)
    {
        string o = h.own;
        if (o.Contains("whale") || o.Contains("mirror") || o.Contains("bowl") || o.Contains("boat") || o.Contains("ship") || o.Contains("crystal") || o.Contains("lamp that") || o.Contains("feather") || o.Contains("drum") || o.Contains("seed from")) Stand(p);
        if (o.Contains("whale"))
        {
            Whale(p);
        }
        else if (o.Contains("mirror")) p.Lathe(V(0f, 1.15f, 0f), new[] { new Vector2(0.4f, -0.02f), new Vector2(0.42f, 0f), new Vector2(0.02f, 0.03f) }, 14, (_, _) => ConePen.Obsidian);
        else if (o.Contains("chair"))
        {
            LavaChairs(p, o, seed);
        }
        else if (o.Contains("boat") || o.Contains("ship"))
        {
            LittleShip(p, o);
        }
        else if (o.Contains("bead"))
            for (int k = 0; k < 12; k++)
                for (int j = 0; j < 8; j++) p.Solid(SolidShape.Box, ConePen.Glasses[(k + j * 2 + seed) % 5], V(-0.55f + 0.1f * k, 2.25f - 0.15f * j - 0.03f * (k % 2), 0.35f), V(0.045f, 0.09f, 0.045f), 45f);
        else if (o.Contains("kid"))
        {
            Kid(p);
        }
        else if (o.Contains("horn"))
        {
            Rail(p, 1.7f, 1.95f);
            for (int k = 0; k < 7; k++) p.r.Handled(HandWords.Horn, () => p.Solid(SolidShape.Cone, k % 2 == 0 ? CityLooks.Coral : CityLooks.OldCoral, V(-0.7f + 0.23f * k, 1.7f - 0.04f * k, 0f), V(0.09f + 0.03f * k, 0.25f + 0.07f * k, 0.09f + 0.03f * k), 0f, 180f));
        }
        else if (o.Contains("vane"))
        {
            Vane(p);
        }
        else if (o.Contains("stones") || o.Contains("wall that"))
            for (int k = 0; k < 24; k++) p.Block(ConePen.Pick(new[] { Lava, Rust, Pumice, ConePen.Sulphur, ConePen.Obsidian, CityLooks.Travertine, Clinker, Ash }, seed, k), V(-0.75f + 0.25f * (k % 6), 0.35f * (k / 6), 0.1f), V(-0.52f + 0.25f * (k % 6), 0.33f + 0.35f * (k / 6), 0.36f), 0.01f, 0.02f);
        else if (o.Contains("lamp") && !o.Contains("hanging"))
            for (int k = 0; k < 12; k++) p.Lantern(V(-0.6f + 0.24f * (k % 6), 0.5f + 0.62f * (k / 6), 0.1f), 0.19f, ConePen.Glasses[k % 5]);
        else if (o.Contains("mountain"))
            for (int k = 0; k < 10; k++)
            {
                float x = -0.66f + 0.32f * (k % 5), y = 1f + 0.55f * (k / 5);
                p.Both(CityLooks.Linen, V(x, y, 0.3f), V(x + 0.27f, y, 0.3f), V(x + 0.27f, y + 0.42f, 0.3f), V(x, y + 0.42f, 0.3f));
                p.Poly(Lava, Vector3.back, V(x + 0.03f, y + 0.06f, 0.285f), V(x + 0.24f, y + 0.06f, 0.285f), V(x + 0.15f, y + 0.24f, 0.285f), V(x + 0.11f, y + 0.24f, 0.285f));
            }
        else if (o.Contains("plumes"))
            for (int k = 0; k < 40; k++) p.Bar(k % 7 == 0 ? CityLooks.FlameDeep : Pumice, V(-0.78f + 0.17f * (k % 10), 0.9f + 0.36f * (k / 10), 0.3f), V(-0.72f + 0.17f * (k % 10) + 0.08f * U(seed, k, 8851), 1.18f + 0.36f * (k / 10), 0.3f), 0.025f);
        else if (o.Contains("hanging") || o.Contains("cloth in"))
        {
            HangingCloth(p, o);
        }
        else if (o.Contains("kite") || o.Contains("sail"))
        {
            Kite(p, o);
        }
        else if (o.Contains("sponge")) for (int k = 0; k < 16; k++) p.Ball(V(-0.7f + 0.09f * k, 2f - 0.25f * Mathf.Sin(k * 0.4f), 0.2f), 0.14f + 0.05f * U(seed, k, 8853), CityLooks.Saffron, 6);
        else if (o.Contains("bottles")) Shelf(p, 1.6f, seed + 50);
        else if (o.Contains("window made"))
            for (int k = 0; k < 20; k++) p.Both(ConePen.Pick(ConePen.Glasses, seed, k), V(-0.6f + 0.24f * (k % 5), 0.9f + 0.28f * (k / 5), 0.32f), V(-0.38f + 0.24f * (k % 5), 0.92f + 0.28f * (k / 5), 0.32f), V(-0.4f + 0.24f * (k % 5), 1.16f + 0.28f * (k / 5), 0.32f), V(-0.61f + 0.24f * (k % 5), 1.13f + 0.28f * (k / 5), 0.32f));
        else if (o.Contains("drum")) p.r.Handled(HandWords.Drum, () => p.Turned(V(0f, 0.7f, 0f), new[] { new Vector2(0.2f, 0f), new Vector2(0.3f, 0.2f), new Vector2(0.24f, 0.4f), new Vector2(0f, 0.41f) }, 12, Clinker));
        else if (o.Contains("lamp that")) p.Lantern(V(0f, 0.7f, 0f), 0.42f, ConePen.Blue);
        else for (int k = 0; k < 4; k++) p.Jar(V(-0.2f + 0.14f * k, 0.7f, 0.05f * (k % 2)), 0.15f, 0.14f + 0.05f * k, Pots[k % 4], 8);
    }

    static void Whale(ConePen p)
    {
        p.Moved(V(0f, 0.95f, 0f), 60f, () =>
        {
            new Grown(p.r) { within = true, at = p.at, turn = p.turn }.Tube(new[] { V(0f, 0f, 0.42f), V(0f, 0.04f, 0.15f), V(0f, 0.02f, -0.15f), V(0f, 0.12f, -0.42f) }, t => 0.21f * Mathf.Sin(Mathf.PI * Mathf.Clamp01(0.14f + 0.82f * (1f - t))) + 0.02f, 10, (_, _) => ConePen.Blue);
            p.Both(ConePen.Blue, V(-0.2f, 0.2f, -0.52f), V(0f, 0.1f, -0.38f), V(0.2f, 0.2f, -0.52f), V(0f, 0.17f, -0.46f));
        });
    }

    static void LavaChairs(ConePen p, string o, int seed)
    {
        foreach (float s in o.StartsWith("two") ? new[] { -0.45f, 0.45f } : new[] { 0f })
        {
            p.Block(Lava, V(s - 0.32f, 0f, -0.3f), V(s + 0.32f, 0.42f, 0.28f), 0.04f, 0.02f, Ash);
            p.Block(Lava, V(s - 0.32f, 0.42f, 0.12f), V(s + 0.32f, s < 0f ? 1.15f : 1f, 0.28f), 0.08f, 0.03f);
            Box(p, Cloths[(seed + (s > 0f ? 1 : 0)) % 5], s, 0.42f, -0.06f, 0.5f, 0.07f, 0.34f);
        }
    }

    static void LittleShip(ConePen p, string o)
    {
        p.Moved(V(0f, 0.76f, 0f), 75f, () =>
        {
            p.Block(o.Contains("iron") ? ConePen.Obsidian : Ohia, V(-0.12f, 0f, -0.36f), V(0.12f, 0.15f, 0.36f), -0.03f, -0.06f);
            p.Bar(CityLooks.DarkWood, V(0f, 0.1f, 0f), V(0f, 0.75f, 0f), 0.03f);
            p.Both(CityLooks.Linen, V(-0.24f, 0.28f, 0.02f), V(0.24f, 0.28f, 0.02f), V(0.2f, 0.66f, 0.05f), V(-0.2f, 0.66f, 0.05f));
        });
    }

    static void Kid(ConePen p)
    {
        p.Solid(SolidShape.Dome, CityLooks.Linen, V(0f, 0.16f, 0f), V(0.62f, 0.3f, 0.4f), 20f);
        p.Ball(V(0.32f, 0.16f, -0.12f), 0.22f, CityLooks.Linen);
        foreach (float s in new[] { -0.05f, 0.07f }) p.Solid(SolidShape.Cone, Lava, V(0.36f, 0.3f, -0.12f + s), V(0.05f, 0.13f, 0.05f));
    }

    static void HangingCloth(ConePen p, string o)
    {
        for (int k = 0; k < 9; k++) p.Both(o.Contains("red") ? new[] { CityLooks.FlameDeep, CityLooks.Madder, CityLooks.Flame }[k % 3] : Mathf.Abs(k - 4) < 1 ? Lava : k % 2 == 0 ? CityLooks.Indigo : CityLooks.DarkWood, V(-0.72f + 0.16f * k, 0.6f, 0.3f), V(-0.56f + 0.16f * k, 0.6f, 0.3f), V(-0.56f + 0.16f * k, 2.1f, 0.3f), V(-0.72f + 0.16f * k, 2.1f, 0.3f));
        if (!o.Contains("red")) for (int k = 0; k < 14; k++) p.Solid(SolidShape.Box, CityLooks.Saffron, V(k % 2 == 0 ? -0.1f : 0.1f, 0.7f + 0.1f * k, 0.28f), V(0.04f, 0.05f, 0.02f));
    }

    static void Kite(ConePen p, string o)
    {
        p.Both(o.Contains("sail") ? CityLooks.Linen : CityLooks.Indigo, V(-0.75f, 1.6f, 0.2f), V(0f, 0.8f, 0.3f), V(0.75f, 1.7f, 0.2f), V(0f, 2.1f, 0.3f));
        p.Bar(Ohia, V(-0.75f, 1.6f, 0.18f), V(0.75f, 1.7f, 0.18f), 0.03f);
        p.Bar(Ohia, V(0f, 0.8f, 0.26f), V(0f, 2.1f, 0.26f), 0.03f);
    }

    static void Vane(ConePen p)
    {
        Box(p, Ohia, 0f, 0f, 0f, 0.07f, 1.7f, 0.07f);
        for (int k = 0; k < 6; k++) p.Moved(V(0f, 1.55f, 0f), 60f * k, () => p.Both(ConePen.Glasses[k % 5], V(0.05f, 0f, 0f), V(0.5f, 0.12f, 0.1f), V(0.5f, -0.12f, 0.1f), V(0.05f, -0.05f, 0f)));
    }
}
