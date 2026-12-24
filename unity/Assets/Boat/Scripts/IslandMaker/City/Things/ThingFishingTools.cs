using UnityEngine;
using static ThingToolStuff;

// The furniture kit's things for fishing: oar, net heap, net float, crab pot and fish basket, each in its forms.
public static class ThingFishingTools
{
    public static void Oar(ThingBuild b, int v)
    {
        var r = b.recipe;
        float length = v == 3 ? 2.2f : 2.8f, blade = v == 3 ? 0.7f : 0.65f, wide = v == 3 ? 0.24f : 0.15f;
        Long(b, length);
        if (v == 1)
        {
            b.Box("blade", Wood, V(-wide * 0.5f, 0.05f, -0.012f), V(-0.004f, blade, 0.012f));
            b.Box("blade", Wood, V(0.004f, 0f, -0.012f), V(wide * 0.5f, blade, 0.012f));
        }
        else b.Box("blade", Wood, V(-wide * 0.5f, 0f, -0.012f), V(wide * 0.5f, blade, 0.012f));
        if (v == 2) b.Mend(m => m.Box("new board", NewWood, V(-wide * 0.5f - 0.004f, 0.02f, -0.016f), V(0f, blade * 0.6f, -0.012f)));
        b.Rod("loom", Wood, V(0f, blade - 0.1f, 0f), V(0f, length - 0.15f, 0f), v == 1 ? 0.045f : 0.05f);
        if (v == 1) b.Rod("thole wear", Tar, V(0f, length * 0.62f, 0f), V(0f, length * 0.62f + 0.12f, 0f), 0.051f);
        if (v == 3) b.Rod("crutch", Wood, V(-0.07f, length - 0.03f, 0f), V(0.07f, length - 0.03f, 0f), ThingBody.Grip);
        b.Rod("grip", Wood, V(0f, length - 0.15f, 0f), V(0f, length, 0f), ThingBody.Grip);
    }

    public static void NetHeap(ThingBuild b, int v)
    {
        var r = b.recipe;
        if (v == 3)
        {
            r.rest = ThingRest.Stands;
            r.sink = ThingBody.Sink;
            for (int s = -1; s <= 1; s += 2)
            {
                b.Rod("frame leg", Pole, V(s * 0.9f, 0f, -0.35f), V(s * 0.9f, ThingBody.Door, 0f), 0.05f);
                b.Rod("frame leg", Pole, V(s * 0.9f, 0f, 0.35f), V(s * 0.9f, ThingBody.Door, 0f), 0.05f);
            }
            b.Rod("frame bar", Pole, V(-1f, ThingBody.Door, 0f), V(1f, ThingBody.Door, 0f), 0.06f);
            b.Slab("net", Twine, V(0f, 1.2f, -0.12f), V(1.6f, 1.2f, 0.01f), V(-8f, 0f, 0f), 0f);
            b.Slab("net", Twine, V(0f, 1.3f, 0.1f), V(1.6f, 1f, 0.01f), V(7f, 0f, 0f), 0f);
            for (int k = 0; k < 6; k++)
                b.Drum("float", Wood, V(-0.7f + k * 0.28f, 0.6f, -0.2f), 0.08f, 0.05f);
            return;
        }
        r.rest = ThingRest.Lies;
        var twine = Twine;
        for (int k = 0; k < 7; k++)
        {
            float a = k * 52f * Mathf.Deg2Rad, d = 0.08f + 0.28f * Seeded.Unit(7461, k, 0);
            var at = V(Mathf.Cos(a) * d, 0.08f + 0.06f * Seeded.Unit(7461, k, 1), Mathf.Sin(a) * d * 0.8f);
            if (v == 2 && k == 3) b.Mend(m => m.Ball("net", Linen, at + V(0f, 0.06f, 0f), V(0.35f, 0.14f, 0.3f)));
            else b.Ball("net", twine, at, V(0.5f - 0.04f * k, 0.18f, 0.4f), V(0f, k * 37f, 0f));
        }
        b.Ball("net", twine, V(0f, 0.18f, 0f), V(0.5f, 0.22f, 0.45f));
        for (int k = 0; k < 6; k++)
        {
            float a = (k * 60f + 15f) * Mathf.Deg2Rad;
            b.Drum("float", Wood, V(Mathf.Cos(a) * 0.32f, 0.12f + 0.05f * (k % 2), Mathf.Sin(a) * 0.26f), 0.08f, 0.05f);
        }
        for (int k = 0; k < 3; k++)
            b.Ball("sinker", ThingStuff.Stone, V(-0.2f + k * 0.2f, 0.04f, -0.36f), V(0.09f, 0.07f, 0.08f));
        if (v == 1)
        {
            b.Ball("weed", Straw, V(0.15f, 0.22f, 0.1f), V(0.18f, 0.06f, 0.12f));
            b.Ball("weed", Straw, V(-0.25f, 0.12f, -0.05f), V(0.14f, 0.05f, 0.1f));
            b.Box("rope end", Rope, V(0.3f, 0f, -0.05f), V(0.65f, 0.02f, -0.03f));
        }
    }

    public static void NetFloat(ThingBuild b, int v)
    {
        var r = b.recipe;
        r.rest = ThingRest.Lies;
        if (v == 3)
        {
            b.Round("reeds", Straw, V(0f, 0.05f, 0f), V(0.1f, 0.3f, 0.1f), V(0f, 0f, 90f));
            b.Hoop("binding", Twine, V(-0.08f, 0.05f, 0f), 0.052f, 0.008f, V(0f, 0f, 90f), 8);
            b.Hoop("binding", Twine, V(0.08f, 0.05f, 0f), 0.052f, 0.008f, V(0f, 0f, 90f), 8);
            return;
        }
        var stuff = v == 1 ? Tar : Wood;
        b.Round("float", stuff, V(0f, 0.035f, 0f), V(0.14f, 0.07f, 0.14f), Vector3.zero);
        if (v == 1) b.Box("chip", Wood, V(0.04f, 0.05f, -0.07f), V(0.07f, 0.07f, -0.05f));
        b.Rod("rope", Rope, V(-0.25f, 0.01f, 0f), V(0.25f, 0.06f, 0.01f), 0.012f);
        if (v == 2)
        {
            b.Slab("split", Wood, V(0f, 0.035f, 0f), V(0.004f, 0.072f, 0.14f), Vector3.zero, 0f);
            b.Mend(m => m.Hoop("binding", Twine, V(0f, 0.035f, 0f), 0.072f, 0.008f, Vector3.zero, 10));
        }
    }

    public static void CrabPot(ThingBuild b, int v)
    {
        var r = b.recipe;
        r.rest = ThingRest.Stands;
        if (v == 3)
        {
            for (int k = 0; k < 5; k++)
            {
                b.Box("slat", Wood, V(-0.3f, 0.06f * k + 0.02f, -0.25f), V(0.3f, 0.06f * k + 0.035f, -0.23f));
                b.Box("slat", Wood, V(-0.3f, 0.06f * k + 0.02f, 0.23f), V(0.3f, 0.06f * k + 0.035f, 0.25f));
            }
            b.Box("base", Wood, V(-0.3f, 0f, -0.25f), V(0.3f, 0.02f, 0.25f));
            b.Box("end", Wood, V(-0.32f, 0f, -0.25f), V(-0.3f, 0.3f, 0.25f));
            b.Box("end", Wood, V(0.3f, 0f, -0.25f), V(0.32f, 0.3f, 0.25f));
            b.Box("lid slat", Wood, V(-0.3f, 0.3f, -0.25f), V(0.3f, 0.32f, -0.05f));
            b.Box("lid slat", Wood, V(-0.3f, 0.3f, 0.05f), V(0.3f, 0.32f, 0.25f));
            b.Ball("stone", ThingStuff.Stone, V(0.1f, 0.07f, 0f), V(0.14f, 0.1f, 0.12f));
            return;
        }
        b.Drum("base", Wood, Vector3.zero, 0.6f, 0.04f);
        const float rad = 0.29f;
        for (int k = 0; k < 10; k++)
        {
            if (v == 1 && (k == 3 || k == 4)) continue;
            float a = k * 18f;
            b.Hoop("withy", Withy, V(0f, 0.04f, 0f), rad, 0.016f, V(0f, a, 90f), 8, -90f, 90f);
        }
        if (v == 1) b.Hoop("broken withy", Withy, V(0f, 0.04f, 0f), rad, 0.016f, V(0f, 63f, 90f), 3, -90f, -30f);
        b.Hoop("band", Withy, V(0f, 0.2f, 0f), rad * 0.85f, 0.016f, Vector3.zero, 14);
        b.Hoop("mouth", Withy, V(0f, rad + 0.04f, 0f), 0.08f, 0.02f, Vector3.zero, 10);
        if (v == 2) b.Mend(m => m.Slab("netting", Twine, V(0.12f, 0.2f, 0.2f), V(0.16f, 0.14f, 0.01f), V(-30f, -35f, 0f), 0f));
    }

    public static void FishBasket(ThingBuild b, int v)
    {
        var r = b.recipe;
        if (v == 3)
        {
            b.Drum("bottom", Withy, Vector3.zero, 0.3f, 0.03f);
            b.Staves("weave", Withy, Vector3.zero, 0.15f, 0.17f, 0.19f, 0.45f, 16, 0.018f);
            b.Drum("lid", Withy, V(0f, 0.45f, 0f), 0.42f, 0.04f);
            b.Hoop("strap", Rope, V(0f, 0.25f, 0.19f), 0.12f, 0.016f, V(0f, 0f, 90f), 8, -90f, 90f);
            return;
        }
        const float high = 0.22f;
        float sag = v == 1 ? 0.02f : 0f;
        b.Slab("bottom", Withy, V(0f, 0.015f - sag * 0.5f, 0f), V(0.6f, 0.03f, 0.38f), V(0f, 0f, v == 1 ? 2f : 0f));
        for (int s = -1; s <= 1; s += 2)
        {
            b.Slab("side", Withy, V(0f, high * 0.5f, s * 0.2f), V(0.58f, high, 0.02f), V(s * -8f, 0f, 0f));
            if (v == 1 && s > 0)
            {
                b.Slab("end", Withy, V(s * 0.31f, high * 0.4f, 0f), V(0.02f, high * 0.8f, 0.4f), V(0f, 0f, s * 8f));
                continue;
            }
            b.Slab("end", Withy, V(s * 0.31f, high * 0.5f, 0f), V(0.02f, high, 0.4f), V(0f, 0f, s * 8f));
            b.Hoop("hand hole", Withy, V(s * 0.33f, high - 0.04f, 0f), 0.04f, 0.012f, V(0f, 0f, 90f), 8);
        }
        b.Hoop("rim", Withy, V(0f, high, 0f), 0.33f, 0.022f, Vector3.zero, 16);
        if (v == 2)
            for (int k = 0; k < 4; k++)
            {
                float a = (k * 90f + 45f) * Mathf.Deg2Rad;
                b.Mend(m => m.Hoop("binding", Twine, V(Mathf.Cos(a) * 0.3f, high, Mathf.Sin(a) * 0.2f), 0.025f, 0.009f, V(90f, k * 90f + 45f, 0f), 6));
            }
        r.grip = high;
    }
}
