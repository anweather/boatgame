using UnityEngine;
using static ThingToolStuff;

// The furniture kit's tools for the field and the yard: spade, shovel, hoe, rake, pitchfork, scythe, axe, chopping block, barrow, ladder, anvil and broom, each in its forms.
public static class ThingFieldTools
{
    const ThingStuff Log = ThingStuff.Log, Iron = ThingStuff.Iron, Earth = ThingStuff.Earth;

    public static void Spade(ThingBuild b, int v)
    {
        const float length = 1f, blade = 0.3f;
        Long(b, length);
        float wide = v == 3 ? 0.13f : 0.18f;
        float shoe = v == 1 ? 0.012f : 0.025f;
        b.Box("shoe", Iron, V(-wide * 0.5f, 0f, -0.016f), V(wide * 0.5f, shoe, 0.016f));
        b.Box("blade", Wood, V(-wide * 0.5f, shoe, -0.013f), V(wide * 0.5f, blade, 0.013f));
        if (v == 1) b.Box("dried earth", Earth, V(-wide * 0.45f, 0.01f, -0.02f), V(wide * 0.2f, 0.12f, -0.013f));
        b.Rod("shaft", Wood, V(0f, blade - 0.05f, 0f), V(0f, length - 0.04f, 0f), ThingBody.Grip);
        if (v == 2) b.Mend(m => m.Hoop("binding", Twine, V(0f, 0.55f, 0f), ThingBody.Grip * 0.6f, 0.01f, Vector3.zero, 8));
        if (v == 3) b.Hoop("grip", Withy, V(0f, length - 0.08f, 0f), 0.065f, 0.03f, V(-90f, 0f, 0f), 8, 0f, 180f);
        else if (v == 2) b.Mend(m => m.Rod("grip", NewWood, V(-0.065f, length - 0.02f, 0f), V(0.065f, length - 0.02f, 0f), ThingBody.Grip));
        else b.Rod("grip", Wood, V(-0.065f, length - 0.02f, 0f), V(0.065f, length - 0.02f, 0f), ThingBody.Grip);
    }

    public static void Shovel(ThingBuild b, int v)
    {
        const float length = 1.35f;
        Long(b, length);
        var stuff = v == 3 ? Wood : Iron;
        b.Slab("blade", stuff, V(0f, 0.16f, -0.03f), V(0.26f, 0.32f, v == 3 ? 0.02f : 0.008f), V(-12f, 0f, 0f));
        b.Slab("blade side", stuff, V(-0.125f, 0.16f, -0.01f), V(0.01f, 0.3f, 0.05f), V(-12f, 0f, 0f));
        b.Slab("blade side", stuff, V(0.125f, 0.16f, -0.01f), V(0.01f, 0.3f, 0.05f), V(-12f, 0f, 0f));
        if (v == 1)
        {
            b.Slab("earth", Earth, V(0.03f, 0.08f, -0.06f), V(0.16f, 0.1f, 0.03f), V(-12f, 0f, 0f));
            b.Box("ragged edge", Iron, V(-0.06f, 0f, -0.01f), V(0.02f, 0.012f, 0.02f));
        }
        if (v == 2) b.Mend(m => m.Slab("strap", Iron, V(0.04f, 0.14f, -0.07f), V(0.03f, 0.2f, 0.006f), V(-12f, 0f, 10f)));
        b.Rod("shaft", Wood, V(0f, 0.28f, 0.01f), V(0f, length, 0.04f), ThingBody.Grip);
    }

    public static void Hoe(ThingBuild b, int v)
    {
        const float length = 1.55f;
        Long(b, length);
        float wide = v == 1 ? 0.09f : 0.15f;
        if (v == 3)
        {
            b.Rod("shaft", Pole, V(0f, 0.12f, 0.04f), V(0f, length, 0.06f), ThingBody.Grip);
            b.Rod("fork", Pole, V(0f, 0.18f, 0.04f), V(0f, 0.08f, -0.1f), 0.03f);
            b.Slab("stone blade", ThingStuff.Stone, V(0f, 0.06f, -0.12f), V(0.08f, 0.13f, 0.04f), V(20f, 0f, 0f));
            b.Hoop("lashing", Rope, V(0f, 0.1f, -0.1f), 0.035f, 0.012f, V(20f, 0f, 0f), 8);
            return;
        }
        b.Slab("blade", Iron, V(0f, 0.06f, -0.1f), V(wide, 0.12f, 0.008f), V(25f, 0f, 0f));
        b.Rod("neck", Iron, V(0f, 0.11f, -0.08f), V(0f, 0.15f, 0.02f), 0.018f);
        b.Rod("shaft", Wood, V(0f, 0.12f, 0.03f), V(0f, length, 0.05f), ThingBody.Grip);
        if (v == 2)
        {
            b.Mend(m => m.Slab("wedge", NewWood, V(0f, 0.17f, 0.03f), V(0.03f, 0.06f, 0.05f), Vector3.zero));
            b.Mend(m => m.Hoop("binding", Twine, V(0f, 0.2f, 0.03f), ThingBody.Grip * 0.65f, 0.01f, Vector3.zero, 8));
        }
    }

    public static void Rake(ThingBuild b, int v)
    {
        float length = v == 3 ? 1.8f : 1.6f, half = v == 3 ? 0.4f : 0.26f;
        Long(b, length);
        const float head = 0.1f;
        b.Rod("head", Wood, V(-half, head, 0f), V(half, head, 0f), 0.05f);
        int tines = v == 3 ? 12 : 9;
        for (int k = 0; k < tines; k++)
        {
            if (v == 1 && (k == 2 || k == 3 || k == 7)) continue;
            float x = -half + 0.03f + k * (2f * half - 0.06f) / (tines - 1);
            if (v == 2 && (k == 1 || k == 5)) b.Mend(m => m.Rod("tine", NewWood, V(x, 0f, -0.01f), V(x, head, 0f), 0.014f));
            else b.Rod("tine", Wood, V(x, v == 1 ? 0.015f : 0f, -0.01f), V(x, head, 0f), 0.014f);
        }
        b.Rod("shaft", Wood, V(0f, head, 0f), V(0f, length, 0.03f), ThingBody.Grip);
        if (v == 3) b.Hoop("bow", Withy, V(0f, head, 0f), half * 0.8f, 0.016f, V(-90f, 0f, 0f), 8, 20f, 160f);
        else
        {
            b.Rod("brace", Wood, V(-0.16f, head + 0.01f, 0f), V(0f, 0.42f, 0.01f), 0.018f);
            b.Rod("brace", Wood, V(0.16f, head + 0.01f, 0f), V(0f, 0.42f, 0.01f), 0.018f);
        }
        if (v == 2) b.Mend(m => m.Hoop("lashing", Rope, V(0f, head + 0.02f, 0f), 0.035f, 0.012f, Vector3.zero, 8));
    }

    public static void Pitchfork(ThingBuild b, int v)
    {
        const float length = 1.6f, crotch = 0.38f;
        Long(b, length);
        if (v == 3)
        {
            for (int k = -1; k <= 1; k++)
            {
                b.Rod("tine", Iron, V(k * 0.07f, 0f, -0.04f), V(k * 0.07f, 0.2f, 0f), 0.012f);
                b.Rod("tine", Iron, V(k * 0.07f, 0.2f, 0f), V(0f, 0.3f, 0f), 0.012f);
            }
            b.Rod("socket", Iron, V(0f, 0.28f, 0f), V(0f, 0.38f, 0f), 0.04f);
            b.Rod("shaft", Wood, V(0f, 0.36f, 0f), V(0f, length, 0.02f), ThingBody.Grip);
            return;
        }
        b.Rod("shaft", Wood, V(0f, crotch, 0f), V(0f, length, 0.02f), ThingBody.Grip);
        b.Rod("tine", Wood, V(-0.09f, 0f, -0.05f), V(0f, crotch + 0.01f, 0f), 0.026f);
        if (v == 1) b.Rod("tine", Wood, V(0.05f, 0.2f, -0.022f), V(0f, crotch + 0.01f, 0f), 0.026f);
        else if (v == 2)
        {
            b.Mend(m => m.Rod("tine", NewWood, V(0.09f, 0f, -0.05f), V(0.02f, crotch + 0.06f, 0f), 0.024f));
            b.Mend(m => m.Hoop("lashing", Rope, V(0.01f, crotch + 0.02f, 0f), 0.03f, 0.012f, Vector3.zero, 8));
        }
        else b.Rod("tine", Wood, V(0.09f, 0f, -0.05f), V(0f, crotch + 0.01f, 0f), 0.026f);
    }

    public static void Scythe(ThingBuild b, int v)
    {
        const float length = 1.6f;
        Long(b, length);
        b.Rod("snath", Wood, V(0f, 0f, 0f), V(v == 3 ? 0f : 0.06f, length * 0.5f, 0f), ThingBody.Grip);
        b.Rod("snath", Wood, V(v == 3 ? 0f : 0.06f, length * 0.5f, 0f), V(0f, length, 0f), ThingBody.Grip);
        if (v != 1) b.Rod("nib", Wood, V(0.05f, 0.62f, 0f), V(0.05f, 0.62f, -0.15f), ThingBody.Grip);
        if (v == 2) b.Mend(m => m.Rod("nib", NewWood, V(0.04f, 1.15f, 0f), V(0.04f, 1.15f, -0.15f), ThingBody.Grip));
        else b.Rod("nib", Wood, V(0.03f, 1.15f, 0f), V(0.03f, 1.15f, -0.15f), ThingBody.Grip);
        float reach = v == 3 ? 0.45f : 0.75f, wide = v == 1 ? 0.035f : 0.06f;
        for (int k = 0; k < 3; k++)
        {
            float t0 = k / 3f, t1 = (k + 1) / 3f;
            var p0 = V(-reach * t0, length - 0.02f - 0.08f * t0 * t0, -0.03f * k);
            var p1 = V(-reach * t1, length - 0.02f - 0.08f * t1 * t1, -0.03f * (k + 1));
            b.Lath("blade", Iron, p0, p1, wide, 0.006f, Vector3.up);
        }
        if (v == 2) b.Mend(m => m.Hoop("binding", Twine, V(0f, length - 0.04f, 0f), ThingBody.Grip * 0.6f, 0.01f, Vector3.zero, 8));
    }

    public static void Axe(ThingBuild b, int v)
    {
        float length = v == 3 ? 0.42f : 0.75f;
        Long(b, length);
        float grip = v == 1 ? ThingBody.Grip * 0.85f : ThingBody.Grip;
        b.Rod("haft", Wood, V(0f, 0f, 0f), V(0f, length * 0.5f, 0f), grip);
        b.Rod("haft", Wood, V(0f, length * 0.5f, 0f), V(0f, length, 0f), ThingBody.Grip * 1.05f);
        float bit = v == 3 ? 0.13f : 0.1f;
        b.Box("head", Iron, V(-0.04f, length - 0.07f, -0.025f), V(0.05f, length + 0.01f, 0.025f));
        b.Slab("bit", Iron, V(-0.04f - bit * 0.5f, length - 0.04f, 0f), V(bit, v == 3 ? 0.12f : 0.09f, 0.012f), V(0f, 0f, 4f));
        if (v == 1) b.Box("chipped edge", Wood, V(-0.04f - bit, length - 0.05f, -0.007f), V(-0.04f - bit + 0.012f, length - 0.03f, 0.007f));
        if (v == 2) b.Mend(m => m.Box("wedge", NewWood, V(-0.008f, length, -0.012f), V(0.008f, length + 0.025f, 0.012f)));
    }

    public static void ChoppingBlock(ThingBuild b, int v)
    {
        var r = b.recipe;
        r.sink = ThingBody.Sink;
        r.trodden = 0.75f;
        float high = v == 3 ? 0.3f : ThingBody.Seat, wide = v == 3 ? 0.7f : 0.5f;
        r.top = high;
        if (v == 1)
        {
            b.Drum("block", Log, Vector3.zero, wide, high - 0.03f);
            b.Hoop("hacked rim", Log, V(0f, high - 0.03f, 0f), wide * 0.42f, 0.06f, Vector3.zero, 10);
            b.Slab("split", Log, V(wide * 0.47f, high * 0.5f, 0f), V(0.04f, high * 0.9f, 0.2f), V(0f, 0f, 6f));
        }
        else b.Drum("block", Log, Vector3.zero, wide, high);
        if (v == 2) b.Mend(m => m.Hoop("band", Iron, V(0f, high * 0.6f, 0f), wide * 0.5f + 0.005f, 0.015f, Vector3.zero, 16));
        if (v == 0)
        {
            b.Slab("axe haft", Wood, V(0.16f, high + 0.22f, -0.05f), V(ThingBody.Grip, 0.6f, ThingBody.Grip), V(0f, 0f, -35f));
            b.Box("axe head", Iron, V(-0.04f, high - 0.04f, -0.08f), V(0.06f, high + 0.04f, -0.02f));
        }
        if (v == 3)
        {
            b.Round("split log", Log, V(0f, high + 0.08f, 0f), V(0.18f, 0.4f, 0.16f), V(90f, 20f, 0f));
            b.Slab("axe haft", Wood, V(0.42f, 0.33f, -0.1f), V(ThingBody.Grip, 0.7f, ThingBody.Grip), V(0f, 0f, 25f));
        }
        for (int k = 0; k < 7; k++)
        {
            float a = k * 51f * Mathf.Deg2Rad, d = wide * 0.5f + 0.1f + 0.12f * Seeded.Unit(7451, v, k);
            b.Slab("chip", Wood, V(Mathf.Cos(a) * d, 0.006f, Mathf.Sin(a) * d), V(0.07f, 0.012f, 0.035f), V(0f, k * 40f, 0f));
        }
    }

    public static void Barrow(ThingBuild b, int v)
    {
        var r = b.recipe;
        if (v == 3)
        {
            r.grip = 0.08f;
            for (int s = -1; s <= 1; s += 2)
                b.Rod("pole", Pole, V(s * 0.25f, 0.06f, -0.9f), V(s * 0.25f, 0.06f, 0.9f), 0.05f);
            for (int k = 0; k < 6; k++)
                b.Box("slat", Wood, V(-0.3f, 0.085f, -0.35f + k * 0.14f), V(0.3f, 0.105f, -0.27f + k * 0.14f));
            b.Box("foot", Wood, V(-0.3f, 0f, -0.45f), V(0.3f, 0.04f, -0.4f));
            b.Box("foot", Wood, V(-0.3f, 0f, 0.4f), V(0.3f, 0.04f, 0.45f));
            return;
        }
        const float wheel = 0.2f, gripAt = 0.5f, tray = 0.35f;
        r.grip = gripAt;
        r.sink = ThingBody.Sink;
        var front = V(0f, wheel, -0.75f);
        b.Round("wheel", Wood, front, V(2f * wheel, 0.05f, 2f * wheel), V(0f, 0f, 90f));
        if (v == 1) b.Box("worn rim", Wood, V(-0.03f, 0f, -0.82f), V(0.03f, 0.02f, -0.68f));
        b.Rod("axle", Wood, front + V(-0.12f, 0f, 0f), front + V(0.12f, 0f, 0f), 0.03f);
        for (int s = -1; s <= 1; s += 2)
        {
            var a = front + V(s * 0.1f, 0f, 0f);
            var z = V(s * 0.27f, gripAt, 0.85f);
            if (v == 2 && s > 0)
            {
                b.Rod("shaft", Wood, a, z, 0.05f);
                b.Mend(m => m.Slab("splint", NewWood, Vector3.Lerp(a, z, 0.6f) + V(0.03f, 0f, 0f), V(0.02f, 0.05f, 0.3f), V(-Mathf.Atan2(gripAt - wheel, 1.6f) * Mathf.Rad2Deg, 0f, 0f)));
                b.Mend(m => m.Hoop("lashing", Rope, Vector3.Lerp(a, z, 0.55f), 0.035f, 0.012f, V(90f, 0f, 0f), 8));
                b.Mend(m => m.Hoop("lashing", Rope, Vector3.Lerp(a, z, 0.68f), 0.035f, 0.012f, V(90f, 0f, 0f), 8));
            }
            else b.Rod("shaft", Wood, a, z, 0.05f);
            b.Rod("leg", Wood, V(s * 0.24f, 0f, 0.35f), V(s * 0.23f, Mathf.Lerp(wheel, gripAt, (0.35f + 0.75f) / 1.6f), 0.35f), 0.045f);
        }
        b.Box("tray bottom", Wood, V(-0.25f, tray, -0.45f), V(0.25f, tray + 0.025f, 0.35f));
        if (v != 1) b.Slab("tray side", Wood, V(-0.3f, tray + 0.13f, -0.05f), V(0.025f, 0.24f, 0.8f), V(0f, 0f, 12f));
        b.Slab("tray side", Wood, V(0.3f, tray + 0.13f, -0.05f), V(0.025f, 0.24f, 0.8f), V(0f, 0f, -12f));
        b.Slab("tray front", Wood, V(0f, tray + 0.13f, -0.48f), V(0.55f, 0.26f, 0.025f), V(-25f, 0f, 0f));
    }

    public static void Ladder(ThingBuild b, int v)
    {
        var r = b.recipe;
        r.rest = ThingRest.Leans;
        const float high = 3f;
        r.grip = high;
        if (v == 3)
        {
            b.Drum("pole", Log, Vector3.zero, 0.18f, high);
            for (int k = 1; k * ThingBody.Rung < high - 0.1f; k++)
                b.Box("notch", Log, V(-0.07f, k * ThingBody.Rung - 0.03f, -0.12f), V(0.07f, k * ThingBody.Rung, -0.08f));
            return;
        }
        for (int s = -1; s <= 1; s += 2)
            b.Rod("rail", Pole, V(s * 0.22f, 0f, 0f), V(s * 0.19f, high, 0f), 0.06f);
        for (int k = 1; k * ThingBody.Rung < high - 0.1f; k++)
        {
            float y = k * ThingBody.Rung, x = 0.25f - 0.03f * y / high;
            if (v == 1 && k == 4) continue;
            if (v == 2 && k == 6)
            {
                b.Mend(m => m.Rod("rung", NewWood, V(-x, y, 0f), V(x, y, 0f), 0.04f));
                b.Mend(m => m.Hoop("lashing", Rope, V(-x + 0.03f, y, 0f), 0.04f, 0.012f, V(0f, 0f, 90f), 8));
                b.Mend(m => m.Hoop("lashing", Rope, V(x - 0.03f, y, 0f), 0.04f, 0.012f, V(0f, 0f, 90f), 8));
                continue;
            }
            b.Rod("rung", Wood, V(-x, y, 0f), V(x, y, 0f), v == 1 ? 0.03f : 0.04f);
        }
    }

    public static void Anvil(ThingBuild b, int v)
    {
        var r = b.recipe;
        r.sink = ThingBody.Sink;
        r.trodden = 0.9f;
        r.top = ThingBody.Table;
        float stump = v == 3 ? 0.5f : 0.55f;
        b.Drum("stump", Log, Vector3.zero, 0.55f, stump);
        if (v == 2)
        {
            b.Slab("split", Log, V(0.27f, stump * 0.5f, 0f), V(0.03f, stump * 0.85f, 0.12f), Vector3.zero);
            b.Mend(m => m.Hoop("band", Iron, V(0f, stump * 0.7f, 0f), 0.285f, 0.016f, Vector3.zero, 16));
        }
        if (v == 3)
        {
            b.Box("stone", ThingStuff.Stone, V(-0.22f, stump, -0.18f), V(0.22f, ThingBody.Table, 0.18f), 3f);
            return;
        }
        b.Box("foot", Iron, V(-0.12f, stump, -0.09f), V(0.12f, stump + 0.06f, 0.09f));
        b.Box("waist", Iron, V(-0.08f, stump + 0.06f, -0.06f), V(0.08f, ThingBody.Table - 0.07f, 0.06f));
        b.Box("face", Iron, V(-0.2f, ThingBody.Table - 0.07f, -0.07f), V(0.15f, ThingBody.Table, 0.07f), 0f);
        float horn = v == 1 ? 0.11f : 0.16f;
        b.Round("horn", Iron, V(0.15f + horn * 0.5f, ThingBody.Table - 0.04f, 0f), V(0.06f, horn, 0.06f), V(0f, 0f, 90f));
        if (v == 1) b.Box("scar", Tar, V(-0.12f, ThingBody.Table, -0.04f), V(0.02f, ThingBody.Table + 0.002f, 0.03f));
    }

    public static void Broom(ThingBuild b, int v)
    {
        const float length = 1.3f, bundle = 0.4f;
        Long(b, length);
        if (v == 3)
        {
            b.Rod("handle", Wood, V(0f, 0.25f, 0f), V(0f, length, 0f), ThingBody.Grip);
            for (int k = 0; k < 8; k++)
            {
                float a = k * 45f * Mathf.Deg2Rad;
                b.Rod("shred", Wood, V(0f, 0.27f, 0f), V(Mathf.Cos(a) * 0.06f, 0f, Mathf.Sin(a) * 0.05f), 0.008f);
            }
            b.Hoop("tie", Twine, V(0f, 0.25f, 0f), 0.022f, 0.008f, Vector3.zero, 6);
            return;
        }
        if (v == 1) b.Slab("twigs", Straw, V(0.02f, 0.17f, 0f), V(0.15f, 0.34f, 0.13f), V(0f, 0f, 14f));
        else b.Ball("twigs", Straw, V(0f, bundle * 0.48f, 0f), V(0.2f, bundle, 0.16f));
        if (v == 2) b.Mend(m => m.Ball("fresh twigs", Linen, V(0f, bundle * 0.5f, 0f), V(0.24f, bundle * 0.95f, 0.2f)));
        b.Hoop("binding", Withy, V(0f, bundle * 0.75f, 0f), 0.05f, 0.016f, Vector3.zero, 8);
        b.Hoop("binding", Withy, V(0f, bundle * 0.88f, 0f), 0.04f, 0.016f, Vector3.zero, 8);
        b.Rod("handle", Wood, V(0f, bundle * 0.6f, 0f), V(0f, length, 0f), ThingBody.Grip);
    }
}
