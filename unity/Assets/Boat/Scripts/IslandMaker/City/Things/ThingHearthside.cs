using UnityEngine;
using static ThingWood;

// The furniture kit's hearth, pot and kettle, and the loom and spinning wheel that stand in its light, each in its four forms.
public static class ThingHearthside
{
    const ThingStuff Clay = ThingStuff.Clay, Stone = ThingStuff.Stone, Linen = ThingStuff.Linen, Earth = ThingStuff.Earth;

    public static void Hearth(ThingBuild b, int v)
    {
        var r = b.recipe;
        r.rest = ThingRest.Backed;
        r.trodden = 0.8f;
        const float hx = 0.6f, back = 0.42f, front = -0.38f;
        if (v == 3)
        {
            b.Box("raised hearth", Stone, V(-hx, 0f, front), V(hx, 0.38f, back));
            b.Box("hearthstone", Stone, V(-hx + 0.05f, 0.38f, front + 0.04f), V(hx - 0.05f, 0.42f, back - 0.04f));
            b.Slab("hood", Clay, V(0f, 1.55f, back - 0.18f), V(1.4f, 0.06f, 0.6f), V(28f, 0f, 0f));
            b.Box("hood front", Withy, V(-0.7f, 1.35f, back - 0.48f), V(0.7f, 1.5f, back - 0.44f));
            b.Rod("crane post", Pole, V(hx - 0.06f, 0.38f, back - 0.06f), V(hx - 0.06f, 1.3f, back - 0.06f), 0.06f);
            b.Rod("crane arm", Iron, V(hx - 0.06f, 1.2f, back - 0.06f), V(-0.05f, 1.2f, 0f), 0.025f);
            b.Rod("pot hook", Iron, V(-0.02f, 1.2f, 0f), V(-0.02f, 0.75f, 0f), 0.012f);
            b.Rod("brand", Log, V(-0.25f, 0.47f, -0.05f), V(0.2f, 0.45f, 0.15f), 0.08f);
            b.Rod("brand", Log, V(0.22f, 0.47f, -0.08f), V(-0.12f, 0.46f, 0.2f), 0.07f);
            return;
        }
        if (v == 1)
        {
            b.Slab("hearthstone", Stone, V(-0.28f, 0.03f, 0f), V(0.56f, 0.06f, 0.7f), V(0f, 3f, 0f));
            b.Slab("hearthstone", Stone, V(0.3f, 0.028f, 0.01f), V(0.56f, 0.056f, 0.68f), V(0f, -2f, 0f));
        }
        else b.Box("hearthstone", Stone, V(-hx + 0.04f, 0f, front + 0.04f), V(hx - 0.04f, 0.06f, back - 0.06f));
        float[] kerb = { -0.62f, -0.36f, -0.1f, 0.14f, 0.38f };
        for (int k = 0; k < kerb.Length; k++)
        {
            float shift = v == 1 && k == 3 ? -0.08f : 0f;
            var lo = V(kerb[k], 0f, front - 0.06f + shift);
            var hi = V(kerb[k] + 0.24f, 0.13f + 0.02f * (k % 2), front + 0.06f + shift);
            if (v == 2 && k == 1) b.Mend(m => m.Box("kerb stone", Stone, lo, hi, 3f));
            else b.Box("kerb stone", Stone, lo, hi, 3f);
        }
        b.Box("kerb stone", Stone, V(-hx - 0.06f, 0f, front + 0.08f), V(-hx + 0.06f, 0.14f, back - 0.1f), 3f);
        b.Box("kerb stone", Stone, V(hx - 0.06f, 0f, front + 0.08f), V(hx + 0.06f, 0.12f, back - 0.1f), 3f);
        b.Box("fireback", Stone, V(-0.45f, 0f, back - 0.08f), V(0.45f, 0.75f, back));
        if (v == 1) b.Box("soot", ThingStuff.Tar, V(-0.35f, 0.15f, back - 0.088f), V(0.3f, 0.7f, back - 0.08f));
        if (v == 2) b.Mend(m => m.Box("daub", Clay, V(-0.2f, 0.25f, back - 0.095f), V(0.18f, 0.55f, back - 0.08f)));
        b.Box("ash", Earth, V(-0.3f, 0.06f, -0.15f), V(0.3f, 0.08f, 0.25f));
        b.Rod("brand", Log, V(-0.28f, 0.11f, -0.1f), V(0.12f, 0.1f, 0.22f), 0.08f);
        b.Rod("brand", Log, V(0.26f, 0.11f, -0.12f), V(-0.1f, 0.12f, 0.24f), 0.07f);
        b.Rod("brand", Log, V(-0.05f, 0.1f, -0.2f), V(0.02f, 0.15f, 0.2f), 0.06f);
    }

    public static void Pot(ThingBuild b, int v)
    {
        var stuff = v == 3 ? Clay : Iron;
        float wide = v == 3 ? 0.34f : 0.38f, high = 0.3f, foot = v == 3 ? 0f : 0.07f;
        if (v != 3)
            for (int k = 0; k < 3; k++)
            {
                float a = (90f + k * 120f) * Mathf.Deg2Rad;
                b.Rod("foot", Iron, V(Mathf.Cos(a) * 0.12f, 0f, Mathf.Sin(a) * 0.12f), V(Mathf.Cos(a) * 0.1f, foot + 0.04f, Mathf.Sin(a) * 0.1f), 0.03f);
            }
        b.Ball("belly", stuff, V(0f, foot + high * 0.5f, 0f), V(wide, high, wide));
        b.Hoop("rim", stuff, V(0f, foot + high * 0.92f, 0f), wide * 0.36f, 0.03f, Vector3.zero, 12, 0f, v == 1 ? 300f : 360f);
        if (v == 3)
        {
            b.Ball("lug", Clay, V(wide * 0.48f, foot + high * 0.7f, 0f), V(0.05f, 0.04f, 0.06f));
            b.Ball("lug", Clay, V(-wide * 0.48f, foot + high * 0.7f, 0f), V(0.05f, 0.04f, 0.06f));
            return;
        }
        if (v == 0) b.Hoop("bail", Iron, V(0f, foot + high * 0.92f, 0f), wide * 0.4f, 0.012f, V(-90f, 0f, 0f), 8, 0f, 180f);
        if (v == 2)
        {
            b.Mend(m => m.Hoop("bail", Rope, V(0f, foot + high * 0.92f, 0f), wide * 0.4f, 0.014f, V(-90f, 0f, 0f), 8, 0f, 180f));
            b.Mend(m => m.Slab("plate", Iron, V(0f, foot + high * 0.4f, -wide * 0.47f), V(0.08f, 0.07f, 0.01f), V(-15f, 0f, 0f)));
        }
    }

    public static void Kettle(ThingBuild b, int v)
    {
        if (v == 3)
        {
            b.Ball("jug", Clay, V(0f, 0.12f, 0f), V(0.22f, 0.24f, 0.22f));
            b.Drum("neck", Clay, V(0f, 0.2f, 0f), 0.11f, 0.1f);
            b.Ball("lip", Clay, V(0f, 0.29f, -0.06f), V(0.05f, 0.025f, 0.06f));
            b.Hoop("bail", Clay, V(0f, 0.2f, 0.1f), 0.06f, 0.02f, V(0f, 0f, 90f), 6, -90f, 90f);
            return;
        }
        float squash = v == 1 ? 0.84f : 1f;
        b.Drum("base", Iron, V(0f, 0f, 0f), 0.2f, 0.02f);
        b.Ball("body", Iron, V(0f, 0.1f, 0f), V(0.24f, 0.18f * squash, 0.24f), v == 1 ? V(0f, 0f, 6f) : Vector3.zero);
        b.Drum("lid", Iron, V(0f, 0.18f * squash, 0f), 0.11f, 0.015f);
        if (v != 1) b.Ball("knob", Iron, V(0f, 0.2f * squash, 0f), V(0.025f, 0.02f, 0.025f));
        b.Rod("spout", Iron, V(0f, 0.08f, -0.1f), V(0f, 0.17f, -0.2f), 0.022f);
        if (v == 2) b.Mend(m => m.Hoop("bail", Withy, V(0f, 0.18f * squash, 0f), 0.1f, 0.014f, V(-90f, 90f, 0f), 8, 0f, 180f));
        else b.Hoop("bail", Iron, V(0f, 0.18f * squash, 0f), 0.1f, 0.012f, V(-90f, 90f, 0f), 8, 0f, 180f);
    }

    public static void Loom(ThingBuild b, int v)
    {
        var r = b.recipe;
        if (v == 3)
        {
            r.top = TableTop;
            b.Legs("leg", Wood, 0.35f, 0.25f, TableTop - 0.1f, 0.05f, 0.03f);
            b.Box("frame", Wood, V(-0.45f, TableTop - 0.1f, -0.32f), V(-0.4f, TableTop - 0.05f, 0.32f));
            b.Box("frame", Wood, V(0.4f, TableTop - 0.1f, -0.32f), V(0.45f, TableTop - 0.05f, 0.32f));
            b.Rod("beam", Pole, V(-0.45f, TableTop - 0.03f, -0.3f), V(0.45f, TableTop - 0.03f, -0.3f), 0.05f);
            b.Rod("beam", Pole, V(-0.45f, TableTop - 0.03f, 0.3f), V(0.45f, TableTop - 0.03f, 0.3f), 0.05f);
            b.Box("warp", Linen, V(-0.35f, TableTop - 0.035f, -0.3f), V(0.35f, TableTop - 0.025f, 0.3f));
            b.Box("cloth", ThingStuff.Cloth, V(-0.35f, TableTop - 0.03f, -0.3f), V(0.35f, TableTop - 0.02f, -0.05f));
            return;
        }
        r.rest = ThingRest.Backed;
        const float lean = 0.28f, beam = 1.9f, foot = -0.2f;
        for (int s = -1; s <= 1; s += 2)
        {
            if (v == 2 && s > 0)
            {
                b.Rod("upright", Pole, V(s * 0.7f, 0f, foot), V(s * 0.7f, 1.05f, foot + lean * 1.05f / beam), 0.08f);
                b.Rod("upright", Pole, V(s * 0.7f, 0.95f, foot + lean * 0.95f / beam), V(s * 0.7f, beam + 0.08f, foot + lean + 0.01f), 0.08f);
                b.Mend(m => m.Hoop("lashing", Rope, V(s * 0.7f, 1f, foot + lean * 1f / beam), 0.05f, 0.016f, Vector3.zero, 8));
                continue;
            }
            b.Rod("upright", Pole, V(s * 0.7f, 0f, foot), V(s * 0.7f, beam + 0.08f, foot + lean + 0.01f), 0.08f);
        }
        float roll = v == 1 ? 0.11f : 0.07f;
        b.Rod("cloth beam", Pole, V(-0.8f, beam, foot + lean), V(0.8f, beam, foot + lean), roll);
        if (v == 1) b.Rod("woven cloth", ThingStuff.Cloth, V(-0.6f, beam, foot + lean), V(0.6f, beam, foot + lean), roll + 0.03f);
        b.Rod("shed rod", Pole, V(-0.68f, 0.95f, foot + lean * 0.5f + 0.06f), V(0.68f, 0.95f, foot + lean * 0.5f + 0.06f), 0.035f);
        b.Rod("heddle rod", Pole, V(-0.75f, 1.2f, foot + lean * 0.63f - 0.08f), V(0.75f, 1.2f, foot + lean * 0.63f - 0.08f), 0.03f);
        b.Slab("warp", ThingStuff.Cloth, V(0f, (beam + 0.35f) * 0.5f, foot + lean * 0.6f), V(1.2f, beam - 0.35f, 0.008f), V(-Mathf.Atan2(lean, beam) * Mathf.Rad2Deg * 0.9f, 0f, 0f), 0f);
        for (int k = 0; k < 9; k++)
        {
            float x = -0.56f + k * 0.14f;
            float y = 0.3f + (k % 2) * 0.03f;
            var at = V(x, y, foot + lean * y / beam + 0.02f);
            if (v == 2 && k == 6) b.Mend(m => m.Ball("weight", Stone, at, V(0.11f, 0.08f, 0.07f)));
            else if (v == 1) b.Drum("weight", Clay, at - V(0f, 0.04f, 0f), 0.08f + 0.02f * (k % 3), 0.05f + 0.015f * (k % 2), 4f);
            else b.Drum("weight", Clay, at - V(0f, 0.04f, 0f), 0.1f, 0.06f);
        }
    }

    public static void SpinningWheel(ThingBuild b, int v)
    {
        var r = b.recipe;
        r.sink = ThingBody.Sink;
        if (v == 3)
        {
            r.grip = 1.2f;
            b.Box("bench", Wood, V(-0.75f, 0.62f, -0.12f), V(0.75f, 0.7f, 0.12f));
            b.Rod("leg", Wood, V(-0.82f, 0f, -0.2f), V(-0.68f, 0.63f, -0.08f), 0.05f);
            b.Rod("leg", Wood, V(-0.82f, 0f, 0.2f), V(-0.68f, 0.63f, 0.08f), 0.05f);
            b.Rod("leg", Wood, V(0.8f, 0f, 0f), V(0.68f, 0.63f, 0f), 0.05f);
            b.Rod("wheel post", Wood, V(-0.55f, 0.7f, 0f), V(-0.55f, 1.05f, 0f), 0.06f);
            b.Hoop("rim", Wood, V(-0.55f, 1.05f, 0f), 0.5f, 0.035f, V(90f, 0f, 0f), 20);
            for (int k = 0; k < 8; k++)
            {
                float a = k * 45f * Mathf.Deg2Rad;
                b.Rod("spoke", Wood, V(-0.55f, 1.05f, -0.02f), V(-0.55f + Mathf.Cos(a) * 0.48f, 1.05f + Mathf.Sin(a) * 0.48f, -0.02f), 0.018f);
            }
            b.Rod("handle", Wood, V(-0.25f, 1.05f, -0.03f), V(-0.25f, 1.05f, -0.15f), ThingBody.Grip);
            b.Rod("spindle post", Wood, V(0.55f, 0.7f, 0f), V(0.55f, 0.95f, 0f), 0.05f);
            b.Rod("spindle", Iron, V(0.4f, 0.97f, 0f), V(0.72f, 0.97f, 0f), 0.01f);
            b.Rod("band", Twine, V(-0.55f, 1.55f, 0f), V(0.55f, 0.97f, 0f), 0.004f);
            return;
        }
        const float axle = 0.68f, rad = 0.28f;
        b.Slab("bench", Wood, V(0f, 0.45f, 0f), V(0.85f, 0.06f, 0.22f), V(0f, 0f, 8f));
        b.Rod("leg", Wood, V(-0.42f, 0f, -0.14f), V(-0.32f, 0.39f, -0.06f), 0.045f);
        b.Rod("leg", Wood, V(-0.42f, 0f, 0.14f), V(-0.32f, 0.39f, 0.06f), 0.045f);
        b.Rod("leg", Wood, V(0.44f, 0f, 0f), V(0.34f, 0.5f, 0f), 0.045f);
        b.Rod("wheel post", Wood, V(-0.1f, 0.47f, -0.07f), V(-0.1f, axle + 0.03f, -0.07f), 0.04f);
        b.Rod("wheel post", Wood, V(-0.1f, 0.47f, 0.07f), V(-0.1f, axle + 0.03f, 0.07f), 0.04f);
        if (v == 2)
        {
            b.Hoop("rim", Wood, V(-0.1f, axle, 0f), rad, 0.03f, V(90f, 0f, 0f), 14);
            b.Mend(m => m.Hoop("binding", Twine, V(-0.1f, axle + rad, 0f), 0.025f, 0.01f, V(0f, 0f, 90f), 6));
        }
        else b.Hoop("rim", Wood, V(-0.1f, axle, 0f), rad, 0.03f, V(90f, 0f, 0f), 14);
        b.Drum("hub", Wood, V(-0.1f, axle, -0.05f), 0.06f, 0.1f);
        for (int k = 0; k < 8; k++)
        {
            if (v == 1 && (k == 2 || k == 5)) continue;
            float a = (k * 45f + 10f) * Mathf.Deg2Rad;
            var end = V(-0.1f + Mathf.Cos(a) * (rad - 0.02f), axle + Mathf.Sin(a) * (rad - 0.02f), 0f);
            if (v == 2 && k == 3) b.Mend(m => m.Rod("spoke", NewWood, V(-0.1f, axle, 0f), end, 0.016f));
            else b.Rod("spoke", Wood, V(-0.1f, axle, 0f), end, 0.016f);
        }
        b.Rod("maiden", Wood, V(0.3f, 0.52f, -0.05f), V(0.3f, 0.72f, -0.05f), 0.035f);
        b.Rod("maiden", Wood, V(0.3f, 0.52f, 0.05f), V(0.3f, 0.72f, 0.05f), 0.035f);
        b.Box("flyer", Wood, V(0.24f, 0.69f, -0.06f), V(0.42f, 0.71f, 0.06f));
        b.Rod("band", Twine, V(-0.1f, axle + rad, 0f), V(0.28f, 0.7f, 0f), 0.004f);
        b.Rod("distaff", Pole, V(0.4f, 0.5f, 0.06f), V(0.55f, 1.15f, 0.12f), 0.025f);
        b.Ball("flax", Linen, V(0.52f, 1.02f, 0.11f), V(0.12f, 0.24f, 0.12f));
        b.Slab("treadle", Wood, V(0f, 0.05f, -0.12f), V(0.35f, v == 1 ? 0.015f : 0.03f, 0.14f), V(-8f, 0f, 0f));
        b.Rod("footman", Pole, V(0f, 0.07f, -0.08f), V(-0.07f, axle - 0.05f, -0.06f), 0.015f);
    }
}
