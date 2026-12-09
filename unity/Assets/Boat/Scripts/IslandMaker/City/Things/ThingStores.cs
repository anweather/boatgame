using System.Collections.Generic;
using UnityEngine;

// The furniture kit's stores (C146): barrel, basket, sack, crock, woodpile, peat stack, bucket, wash tub and water butt, coopered, woven, sewn, fired or stacked by hand, in four variations.
public static class ThingStores
{
    const ThingWear Sound = ThingWear.Sound, Worn = ThingWear.Worn, Mended = ThingWear.Mended, Joint = ThingWear.Joint, Missing = ThingWear.Missing;
    const ThingStuff Wood = ThingStuff.Wood, NewWood = ThingStuff.NewWood, Log = ThingStuff.Log, Pole = ThingStuff.Pole, Rope = ThingStuff.Rope, Twine = ThingStuff.Twine,
        Cloth = ThingStuff.Cloth, Straw = ThingStuff.Straw, Clay = ThingStuff.Clay, Stone = ThingStuff.Stone, Iron = ThingStuff.Iron, Withy = ThingStuff.Withy, Peat = ThingStuff.Peat;

    static Vector3 V(float x, float y, float z) => ThingBuild.V(x, y, z);

    public static void Into(Dictionary<ThingKind, ThingWay[]> ways)
    {
        ways[ThingKind.Barrel] = ThingWay.Of(Barrel,
            ("staves bound with split-withy hoops, a board head", Sound),
            ("a stave sprung and its top hoop slipped down", Worn),
            ("a broken hoop replaced with rope, a new board in its head", Mended),
            ("iron-hooped, a bung in its side", Joint));
        ways[ThingKind.Basket] = ThingWay.Of(Basket,
            ("a round wicker basket with a bow handle", Sound),
            ("its rim broken open on one side, the handle gone", Worn | Missing),
            ("its rim bound with twine, the handle replaced with rope", Mended),
            ("a tall creel for the back, with rope straps", Joint));
        ways[ThingKind.Sack] = ThingWay.Of(Sack,
            ("a full sack stood up, its neck tied", Sound),
            ("half empty and slumped over", Worn),
            ("a patch sewn over a rip", Mended),
            ("its mouth rolled down and open, the grain showing", Joint));
        ways[ThingKind.Crock] = ThingWay.Of(Crock,
            ("a clay crock with a board lid and a stone on it", Sound),
            ("a chip out of its lip, its lid lost", Worn | Missing),
            ("cracked and bound in a net of twine", Mended),
            ("a wide butter crock with a cloth tied over its mouth", Joint));
        ways[ThingKind.Woodpile] = ThingWay.Of(Woodpile,
            ("split logs stacked between two stakes, bark up on top", Sound),
            ("its end slumped and spilt, a stake leaning", Worn),
            ("a new stake driven in, a board over the top against the rain", Mended),
            ("logs stacked with crossed ends for posts, no stakes", Joint));
        ways[ThingKind.PeatStack] = ThingWay.Of(PeatStack,
            ("turves stacked in a rick narrowing to a ridge", Sound),
            ("its weather side crumbled and slumped", Worn),
            ("thatched over with straw and roped down with stones", Mended),
            ("turves leaned in little cones to dry", Joint));
        ways[ThingKind.Bucket] = ThingWay.Of(Bucket,
            ("a staved bucket with withy hoops and a rope handle", Sound),
            ("dried out, a stave sprung and its foot hoop slipped", Worn),
            ("a new stave, the rope handle knotted where it broke", Mended),
            ("a hollowed log with a withy bail", Joint));
        ways[ThingKind.WashTub] = ThingWay.Of(WashTub,
            ("a half barrel with two lug staves", Sound),
            ("a lug broken off, its staves greyed by soap and sun", Worn | Missing),
            ("a cracked stave clamped with a cleat, a rope hoop", Mended),
            ("on a low stand, a washboard leaned in it", Joint));
        ways[ThingKind.WaterButt] = ThingWay.Of(WaterButt,
            ("a tall barrel under the eaves, a board lid and a dipper", Sound),
            ("its staves greened and weeping, the lid split", Worn),
            ("a rope hoop for a rotten one, the lid a new board", Mended),
            ("a hollowed log stood on end", Joint));
    }

    static float Radius(float h, float high, float foot, float belly, float head) =>
        h < high * 0.5f ? Mathf.Lerp(foot, belly, h / (high * 0.5f)) : Mathf.Lerp(belly, head, (h - high * 0.5f) / (high * 0.5f));

    static void Hoops(ThingBuild b, ThingStuff stuff, float high, float foot, float belly, float head, float[] at, int ropeAt = -1, float slipped = 0f, int slippedAt = -1)
    {
        for (int k = 0; k < at.Length; k++)
        {
            float h = at[k] * high - (k == slippedAt ? slipped : 0f);
            float rad = Radius(h, high, foot, belly, head) + 0.02f;
            if (k == ropeAt) b.Mend(m => m.Hoop("hoop", Rope, V(0f, h, 0f), rad + 0.005f, 0.018f, Vector3.zero, 16));
            else b.Hoop("hoop", stuff, V(0f, h, 0f), rad, stuff == Iron ? 0.012f : 0.02f, Vector3.zero, 16);
        }
    }

    static void Barrel(ThingBuild b, int v)
    {
        var r = b.recipe;
        r.ring = 0.36f;
        r.sink = 0.01f;
        const float high = 0.78f, foot = 0.22f, belly = 0.27f, head = 0.22f;
        b.Staves("stave", Wood, Vector3.zero, foot, belly, head, high, 14, 0.025f, -1, v == 1 ? 3 : -1);
        if (v == 2)
        {
            b.Drum("head", Wood, V(0f, high - 0.05f, 0f), head * 2f - 0.02f, 0.025f);
            b.Mend(m => m.Box("head board", NewWood, V(-0.05f, high - 0.024f, -0.18f), V(0.05f, high - 0.02f, 0.18f)));
        }
        else b.Drum("head", Wood, V(0f, high - 0.05f, 0f), head * 2f - 0.02f, 0.025f);
        Hoops(b, v == 3 ? Iron : Withy, high, foot, belly, head, new[] { 0.08f, 0.24f, 0.74f, 0.9f }, v == 2 ? 1 : -1, 0.1f, v == 1 ? 3 : -1);
        if (v == 3) b.Round("bung", Wood, V(0f, high * 0.5f, -belly - 0.02f), V(0.04f, 0.03f, 0.04f), V(90f, 0f, 0f));
    }

    static void Basket(ThingBuild b, int v)
    {
        var r = b.recipe;
        if (v == 3)
        {
            r.rest = ThingRest.Backed;
            const float tall = 0.55f;
            b.Drum("bottom", Withy, Vector3.zero, 0.24f, 0.03f);
            b.Staves("weave", Withy, Vector3.zero, 0.12f, 0.16f, 0.2f, tall, 16, 0.02f);
            b.Hoop("rim", Withy, V(0f, tall, 0f), 0.21f, 0.025f, Vector3.zero, 14);
            b.Rod("strap", Rope, V(-0.08f, tall - 0.02f, 0.2f), V(-0.1f, 0.12f, 0.17f), 0.02f);
            b.Rod("strap", Rope, V(0.08f, tall - 0.02f, 0.2f), V(0.1f, 0.12f, 0.17f), 0.02f);
            return;
        }
        const float high = 0.3f;
        b.Drum("bottom", Withy, Vector3.zero, 0.3f, 0.03f);
        b.Staves("weave", Withy, Vector3.zero, 0.15f, 0.18f, 0.21f, high, 18, 0.018f, v == 1 ? 4 : -1);
        if (v == 1) b.Hoop("rim", Withy, V(0f, high, 0f), 0.22f, 0.025f, Vector3.zero, 14, 120f, 380f);
        else b.Hoop("rim", Withy, V(0f, high, 0f), 0.22f, 0.025f, Vector3.zero, 14);
        if (v == 0) b.Hoop("bow", Withy, V(0f, high, 0f), 0.2f, 0.03f, V(-90f, 0f, 0f), 10, 0f, 180f);
        if (v == 2)
        {
            b.Mend(m => m.Hoop("binding", Twine, V(0.2f, high, 0f), 0.03f, 0.01f, V(90f, 0f, 0f), 6));
            b.Mend(m => m.Hoop("binding", Twine, V(-0.2f, high, 0f), 0.03f, 0.01f, V(90f, 0f, 0f), 6));
            b.Mend(m => m.Hoop("bow", Rope, V(0f, high, 0f), 0.2f, 0.02f, V(-90f, 0f, 0f), 10, 0f, 180f));
        }
    }

    static void Sack(ThingBuild b, int v)
    {
        var r = b.recipe;
        if (v == 1)
        {
            b.Ball("body", Cloth, V(0f, 0.15f, 0f), V(0.5f, 0.3f, 0.4f), V(0f, 0f, -10f));
            b.Ball("empty end", Cloth, V(0.3f, 0.06f, 0.02f), V(0.3f, 0.12f, 0.3f), V(0f, 20f, 0f));
            b.Hoop("tie", Rope, V(0.43f, 0.08f, 0.02f), 0.035f, 0.012f, V(0f, 0f, 90f), 8);
            return;
        }
        if (v == 3)
        {
            b.Ball("body", Cloth, V(0f, 0.2f, 0f), V(0.42f, 0.42f, 0.36f));
            b.Drum("grain", Straw, V(0f, 0.36f, 0f), 0.3f, 0.03f);
            b.Hoop("rolled mouth", Cloth, V(0f, 0.39f, 0f), 0.16f, 0.04f, Vector3.zero, 14);
            return;
        }
        b.Ball("body", Cloth, V(0f, 0.3f, 0f), V(0.4f, 0.6f, 0.34f));
        b.Hoop("tie", Rope, V(0f, 0.6f, 0f), 0.04f, 0.014f, Vector3.zero, 8);
        b.Ball("neck", Cloth, V(0f, 0.65f, 0f), V(0.12f, 0.1f, 0.1f));
        if (v == 2) b.Mend(m => m.Slab("patch", Cloth, V(0.06f, 0.25f, -0.165f), V(0.14f, 0.14f, 0.01f), V(0f, 0f, 8f)));
    }

    static void Crock(ThingBuild b, int v)
    {
        if (v == 3)
        {
            b.Drum("pot", Clay, Vector3.zero, 0.36f, 0.24f, 2f);
            b.Hoop("lip", Clay, V(0f, 0.24f, 0f), 0.18f, 0.025f, Vector3.zero, 14);
            b.Drum("cloth", Cloth, V(0f, 0.24f, 0f), 0.4f, 0.015f);
            b.Hoop("tie", Twine, V(0f, 0.225f, 0f), 0.185f, 0.01f, Vector3.zero, 14);
            return;
        }
        b.Ball("belly", Clay, V(0f, 0.16f, 0f), V(0.28f, 0.32f, 0.28f));
        b.Drum("foot", Clay, Vector3.zero, 0.16f, 0.03f);
        b.Drum("neck", Clay, V(0f, 0.28f, 0f), 0.15f, 0.06f);
        b.Hoop("lip", Clay, V(0f, 0.34f, 0f), 0.085f, 0.022f, Vector3.zero, 12, 0f, v == 1 ? 310f : 360f);
        if (v == 1) return;
        b.Drum("lid", Wood, V(0f, 0.345f, 0f), 0.2f, 0.02f);
        b.Ball("weight stone", Stone, V(0.01f, 0.385f, 0f), V(0.1f, 0.06f, 0.08f));
        if (v == 2)
        {
            b.Mend(m => m.Hoop("net", Twine, V(0f, 0.1f, 0f), 0.12f, 0.008f, Vector3.zero, 14));
            b.Mend(m => m.Hoop("net", Twine, V(0f, 0.2f, 0f), 0.141f, 0.008f, Vector3.zero, 14));
            for (int k = 0; k < 6; k++)
            {
                float a = k * 60f * Mathf.Deg2Rad;
                b.Mend(m => m.Rod("net", Twine, V(Mathf.Cos(a) * 0.08f, 0.02f, Mathf.Sin(a) * 0.08f), V(Mathf.Cos(a) * 0.09f, 0.3f, Mathf.Sin(a) * 0.09f), 0.008f));
            }
        }
    }

    static void Woodpile(ThingBuild b, int v)
    {
        var r = b.recipe;
        r.rest = ThingRest.Backed;
        r.trodden = 0.4f;
        const float half = 0.8f, deep = 0.2f, log = 0.12f;
        int rows = 7;
        for (int row = 0; row < rows; row++)
        {
            int n = 12 - (row % 2);
            for (int k = 0; k < n; k++)
            {
                float x = -half + log * 0.6f + k * (2f * half - log * 1.2f) / 11f + (row % 2) * log * 0.5f;
                if (v == 1 && x > 0.25f + (rows - row) * 0.02f && row > 2) continue;
                if (v == 3 && Mathf.Abs(x) > half - log * 1.5f) continue;
                float y = log * 0.5f + row * log * 0.88f;
                float wob = (Seeded.Unit(7411, row, k) - 0.5f) * 0.05f;
                b.Round("log", Log, V(x, y, wob), V(log * (0.85f + 0.2f * Seeded.Unit(7412, row, k)), 2f * deep, log), V(90f, 0f, 0f));
            }
        }
        float top = log * 0.5f + (rows - 1) * log * 0.88f + log * 0.5f;
        if (v == 3)
        {
            for (int s = -1; s <= 1; s += 2)
                for (int layer = 0; layer < rows; layer++)
                {
                    float y = log * 0.5f + layer * log * 0.88f;
                    if (layer % 2 == 0) b.Round("crib log", Log, V(s * (half - log * 0.7f), y, 0f), V(log, 2f * deep + 0.08f, log), V(90f, 0f, 0f));
                    else
                    {
                        b.Round("crib log", Log, V(s * (half - log * 0.7f), y, -deep + 0.05f), V(log, log * 2.6f, log), V(0f, 0f, 90f));
                        b.Round("crib log", Log, V(s * (half - log * 0.7f), y, deep - 0.05f), V(log, log * 2.6f, log), V(0f, 0f, 90f));
                    }
                }
            return;
        }
        for (int s = -1; s <= 1; s += 2)
        {
            var foot = V(s * (half + 0.04f), 0f, 0f);
            var head = V(s * (half + 0.04f), top + 0.1f, 0f);
            if (v == 1 && s > 0)
            {
                head = V(half + 0.3f, top - 0.1f, 0.02f);
                b.Rod("stake", Pole, foot, head, 0.06f);
                continue;
            }
            if (v == 2 && s > 0) b.Mend(m => m.Rod("stake", NewWood, foot, head, 0.06f));
            else b.Rod("stake", Pole, foot, head, 0.06f);
        }
        if (v == 1)
            for (int k = 0; k < 6; k++)
                b.Round("spilt log", Log, V(0.5f + 0.12f * k + 0.04f * (k % 2), 0.06f + (k > 3 ? 0.1f : 0f), -0.3f - 0.08f * (k % 3)), V(log, 2f * deep, log), V(90f, 25f * k - 40f, 0f));
        if (v == 2) b.Mend(m => m.Slab("rain board", NewWood, V(0f, top + 0.02f, -0.02f), V(2f * half + 0.1f, 0.03f, 2f * deep + 0.12f), V(-6f, 0f, 0f)));
        if (v == 0)
            for (int k = 0; k < 5; k++)
                b.Slab("bark", Log, V(-0.6f + k * 0.3f, top + 0.01f, 0f), V(0.28f, 0.02f, 2f * deep), V(0f, 0f, k % 2 == 0 ? 4f : -3f));
    }

    static void PeatStack(ThingBuild b, int v)
    {
        var r = b.recipe;
        if (v == 3)
        {
            for (int c = 0; c < 4; c++)
            {
                var at = V(-0.6f + c * 0.4f, 0f, (c % 2) * 0.25f - 0.1f);
                for (int k = 0; k < 5; k++)
                {
                    float a = k * 72f + c * 20f;
                    var dir = Quaternion.Euler(0f, a, 0f) * Vector3.forward;
                    b.Slab("turf", Peat, at - dir * 0.08f + V(0f, 0.11f, 0f), V(0.12f, 0.25f, 0.06f), V(-28f, a, 0f));
                }
            }
            return;
        }
        const float tw = 0.25f, th = 0.1f, td = 0.13f;
        int rows = 8;
        for (int row = 0; row < rows; row++)
        {
            float half = 0.8f - row * 0.06f, deep = 0.5f - row * 0.055f;
            if (deep < td) break;
            int across = Mathf.Max(1, Mathf.RoundToInt(2f * deep / td));
            int along = Mathf.Max(1, Mathf.RoundToInt(2f * half / tw));
            for (int i = 0; i < along; i++)
                for (int j = 0; j < across; j++)
                {
                    float x = -half + (i + 0.5f) * 2f * half / along, z = -deep + (j + 0.5f) * 2f * deep / across;
                    float y = row * th + th * 0.5f;
                    if (v == 1 && z < -deep + td && x > -0.2f && row > 1)
                    {
                        if (row < 5) b.Slab("fallen turf", Peat, V(x, 0.04f, -0.62f - 0.06f * (row % 2)), V(tw * 0.8f, th * 0.7f, td), V(0f, 15f * row, 8f));
                        continue;
                    }
                    b.Slab("turf", Peat, V(x, y, z), V(tw * 0.96f, th * 0.95f, td * 0.95f), V(0f, (i + j + row) % 2 == 0 ? 3f : -4f, 0f), 2f);
                }
        }
        if (v == 2)
        {
            b.Mend(m => m.Slab("thatch", Straw, V(0f, 0.62f, -0.14f), V(1.4f, 0.06f, 0.44f), V(-46f, 0f, 0f)));
            b.Mend(m => m.Slab("thatch", Straw, V(0f, 0.62f, 0.14f), V(1.4f, 0.06f, 0.44f), V(46f, 0f, 0f)));
            for (int k = 0; k < 3; k++)
            {
                float x = -0.45f + k * 0.45f;
                b.Mend(m => m.Rod("rope", Rope, V(x, 0.3f, -0.4f), V(x, 0.8f, 0f), 0.014f));
                b.Mend(m => m.Rod("rope", Rope, V(x, 0.8f, 0f), V(x, 0.3f, 0.4f), 0.014f));
                b.Mend(m => m.Ball("weight stone", Stone, V(x, 0.27f, -0.42f), V(0.12f, 0.1f, 0.1f)));
                b.Mend(m => m.Ball("weight stone", Stone, V(x, 0.27f, 0.42f), V(0.12f, 0.1f, 0.1f)));
            }
        }
    }

    static void Bucket(ThingBuild b, int v)
    {
        var r = b.recipe;
        r.grip = 0.42f;
        if (v == 3)
        {
            b.Drum("log", Log, Vector3.zero, 0.3f, 0.32f);
            b.Hoop("rim", Wood, V(0f, 0.32f, 0f), 0.13f, 0.02f, Vector3.zero, 12);
            b.Hoop("bail", Withy, V(0f, 0.32f, 0f), 0.15f, 0.018f, V(-90f, 0f, 0f), 8, 0f, 180f);
            return;
        }
        const float high = 0.3f, foot = 0.13f, head = 0.16f;
        b.Drum("bottom", Wood, V(0f, 0.02f, 0f), foot * 2f - 0.02f, 0.02f);
        b.Staves("stave", Wood, Vector3.zero, foot, (foot + head) * 0.5f, head, high, 10, 0.018f, -1, v == 1 ? 2 : -1);
        if (v == 2)
        {
            float a = (7 + 0.5f) * Mathf.PI * 2f / 10f;
            var out_ = V(Mathf.Cos(a), 0f, Mathf.Sin(a));
            b.Mend(m => m.Lath("stave", NewWood, out_ * (foot + 0.012f), out_ * (head + 0.012f) + V(0f, high, 0f), 0.06f, 0.02f, out_));
        }
        Hoops(b, Withy, high, foot, (foot + head) * 0.5f, head, new[] { 0.15f, 0.8f }, -1, 0.04f, v == 1 ? 0 : -1);
        b.Box("ear", Wood, V(-head - 0.02f, high - 0.04f, -0.02f), V(-head + 0.005f, high + 0.05f, 0.02f));
        b.Box("ear", Wood, V(head - 0.005f, high - 0.04f, -0.02f), V(head + 0.02f, high + 0.05f, 0.02f));
        if (v == 2) b.Mend(m => m.Hoop("bail", Rope, V(0f, high + 0.03f, 0f), head + 0.01f, 0.016f, V(-90f, 0f, 0f), 8, 0f, 180f));
        else b.Hoop("bail", Rope, V(0f, high + 0.03f, 0f), head + 0.01f, 0.016f, V(-90f, 0f, 0f), 8, 0f, 180f);
        if (v == 2) b.Mend(m => m.Ball("knot", Rope, V(-0.08f, high + 0.17f, 0f), V(0.04f, 0.035f, 0.035f)));
    }

    static void WashTub(ThingBuild b, int v)
    {
        var r = b.recipe;
        r.ring = 0.46f;
        float lift = 0f;
        if (v == 3)
        {
            lift = 0.25f;
            b.Box("stand", Wood, V(-0.38f, lift - 0.04f, -0.38f), V(0.38f, lift, 0.38f));
            b.Legs("leg", Wood, 0.3f, 0.3f, lift - 0.04f, 0.05f, 0.03f);
            r.sink = ThingBody.Sink;
        }
        const float high = 0.36f, foot = 0.3f, head = 0.35f;
        var at = V(0f, lift, 0f);
        b.Drum("bottom", Wood, at + V(0f, 0.02f, 0f), foot * 2f - 0.02f, 0.02f);
        b.Staves("stave", Wood, at, foot, (foot + head) * 0.5f, head, high, 18, 0.022f);
        for (int s = -1; s <= 1; s += 2)
        {
            if (v == 1 && s > 0) continue;
            b.Box("lug", Wood, at + V(s * (head - 0.005f) - 0.03f, high - 0.05f, -0.06f), at + V(s * (head - 0.005f) + 0.03f, high + 0.1f, 0.06f));
        }
        float[] hoops = { 0.18f, 0.82f };
        for (int k = 0; k < hoops.Length; k++)
        {
            float h = hoops[k] * high, rad = Mathf.Lerp(foot, head, hoops[k]) + 0.02f;
            if (v == 2 && k == 1) b.Mend(m => m.Hoop("hoop", Rope, at + V(0f, h, 0f), rad + 0.005f, 0.018f, Vector3.zero, 18));
            else b.Hoop("hoop", Withy, at + V(0f, h, 0f), rad, 0.02f, Vector3.zero, 18);
        }
        if (v == 2) b.Mend(m => m.Box("cleat", NewWood, at + V(-0.03f, 0.05f, -head - 0.035f), at + V(0.03f, high - 0.06f, -head - 0.015f)));
        if (v == 3)
        {
            b.Slab("washboard", Wood, at + V(0.08f, 0.32f, 0.1f), V(0.3f, 0.55f, 0.02f), V(-20f, 0f, 0f));
            for (int k = 0; k < 6; k++)
                b.Slab("rib", Wood, at + V(0.08f, 0.2f + k * 0.06f, 0.1f - 0.022f * k - 0.06f), V(0.26f, 0.012f, 0.012f), V(-20f, 0f, 0f), 0f);
        }
    }

    static void WaterButt(ThingBuild b, int v)
    {
        var r = b.recipe;
        r.ring = 0.45f;
        r.sink = 0.01f;
        if (v == 3)
        {
            b.Drum("log", Log, Vector3.zero, 0.62f, 0.9f);
            b.Hoop("rim", Wood, V(0f, 0.9f, 0f), 0.27f, 0.03f, Vector3.zero, 14);
            b.Rod("dipper", Wood, V(0.15f, 0.92f, 0f), V(0.4f, 1.15f, 0.05f), 0.025f);
            return;
        }
        const float high = 1f, foot = 0.27f, belly = 0.31f, head = 0.27f;
        b.Staves("stave", Wood, Vector3.zero, foot, belly, head, high, 16, 0.028f);
        Hoops(b, Withy, high, foot, belly, head, new[] { 0.07f, 0.25f, 0.75f, 0.93f }, v == 2 ? 2 : -1);
        if (v == 1)
        {
            b.Box("lid", Wood, V(-0.3f, high, -0.3f), V(-0.02f, high + 0.025f, 0.28f));
            b.Slab("lid", Wood, V(0.15f, high + 0.01f, 0f), V(0.28f, 0.025f, 0.58f), V(0f, 0f, 6f));
            b.Box("green", ThingStuff.Earth, V(-0.32f, 0f, -0.34f), V(0.32f, 0.12f, -0.32f));
        }
        else if (v == 2)
        {
            b.Box("lid", Wood, V(-0.3f, high, -0.3f), V(0f, high + 0.025f, 0.3f));
            b.Mend(m => m.Box("lid", NewWood, V(0.005f, high, -0.3f), V(0.3f, high + 0.025f, 0.3f)));
        }
        else b.Box("lid", Wood, V(-0.3f, high, -0.3f), V(0.3f, high + 0.025f, 0.3f));
        if (v == 0)
        {
            b.Rod("dipper", Wood, V(0.05f, high + 0.035f, 0f), V(0.4f, high + 0.035f, -0.1f), 0.025f);
            b.Drum("dipper cup", Wood, V(0.02f, high + 0.025f, 0.01f), 0.1f, 0.06f);
        }
    }
}
