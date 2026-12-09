using System.Collections.Generic;
using UnityEngine;

// The furniture kit's tools (C146): spade, shovel, hoe, rake, pitchfork, scythe, axe, chopping block, barrow, ladder, anvil, oar, net heap, net float, crab pot, fish basket and broom; a long tool stands on its working end with its grip at the body's height, in four variations.
public static class ThingTools
{
    const ThingWear Sound = ThingWear.Sound, Worn = ThingWear.Worn, Mended = ThingWear.Mended, Joint = ThingWear.Joint, Missing = ThingWear.Missing;
    const ThingStuff Wood = ThingStuff.Wood, NewWood = ThingStuff.NewWood, Log = ThingStuff.Log, Pole = ThingStuff.Pole, Rope = ThingStuff.Rope, Twine = ThingStuff.Twine,
        Straw = ThingStuff.Straw, Stone = ThingStuff.Stone, Iron = ThingStuff.Iron, Withy = ThingStuff.Withy, Earth = ThingStuff.Earth, Linen = ThingStuff.Linen, Tar = ThingStuff.Tar;
    const float Grip = ThingBody.Grip;

    static Vector3 V(float x, float y, float z) => ThingBuild.V(x, y, z);

    public static void Into(Dictionary<ThingKind, ThingWay[]> ways)
    {
        ways[ThingKind.Spade] = ThingWay.Of(Spade,
            ("an iron-shod wooden blade on an ash shaft, a T grip", Sound),
            ("its shoe worn thin, earth dried on the blade", Worn),
            ("a split shaft bound in twine, a new peg for its grip", Mended),
            ("a narrow turf blade and a grip of bent withy", Joint));
        ways[ThingKind.Shovel] = ThingWay.Of(Shovel,
            ("a wide dished iron blade on a long shaft", Sound),
            ("its edge worn ragged, earth on it", Worn),
            ("a split blade riveted with a strap", Mended),
            ("a grain shovel carved from one board", Joint));
        ways[ThingKind.Hoe] = ThingWay.Of(Hoe,
            ("a square iron blade on a long shaft", Sound),
            ("its blade worn to a narrow crescent", Worn),
            ("a loose blade wedged with new wood and bound", Mended),
            ("a stone blade lashed to a forked branch", Joint));
        ways[ThingKind.Rake] = ThingWay.Of(Rake,
            ("a wooden head of pegged tines, two braces to the shaft", Sound),
            ("three tines gone and the head worn", Worn | Missing),
            ("new tines whittled in, the head lashed to the shaft", Mended),
            ("a wide hay rake with a bow of bent withy", Joint));
        ways[ThingKind.Pitchfork] = ThingWay.Of(Pitchfork,
            ("two tines, the fork of one ash branch", Sound),
            ("one tine broken short", Worn | Missing),
            ("a broken tine lashed on with rope", Mended),
            ("three iron tines on a socket", Joint));
        ways[ThingKind.Scythe] = ThingWay.Of(Scythe,
            ("a long curved blade on a bent snath with two nibs", Sound),
            ("its blade worn narrow by honing, a nib gone", Worn | Missing),
            ("a split nib replaced, the blade's tang bound", Mended),
            ("a straight snath and a short blade", Joint));
        ways[ThingKind.Axe] = ThingWay.Of(Axe,
            ("an iron head on a hand-shaped haft", Sound),
            ("its edge chipped, its haft worn thin at the grip", Worn),
            ("a wedge of new wood driven in to tighten the head", Mended),
            ("a short hatchet with a broad bit", Joint));
        ways[ThingKind.ChoppingBlock] = ThingWay.Of(ChoppingBlock,
            ("a stout round of log, the axe left in it, chips round it", Sound),
            ("its top hacked into a dish and split down one side", Worn),
            ("its split bound with an iron band", Mended),
            ("a wide low round with a half-split log on it", Joint));
        ways[ThingKind.Barrow] = ThingWay.Of(Barrow,
            ("a plank tray on two shafts, a wheel of boards", Sound),
            ("a side board gone and its wheel worn flat", Worn | Missing),
            ("a cracked shaft splinted and bound with rope", Mended),
            ("a hand barrow: two poles and slats, carried by two", Joint));
        ways[ThingKind.Ladder] = ThingWay.Of(Ladder,
            ("two pole rails with rungs pegged through", Sound),
            ("a rung gone, the rest worn thin in their middles", Worn | Missing),
            ("a broken rung replaced and lashed with rope", Mended),
            ("a notched single pole", Joint));
        ways[ThingKind.Anvil] = ThingWay.Of(Anvil,
            ("an iron anvil on an oak stump", Sound),
            ("its face scarred and its horn worn blunt", Worn),
            ("its stump split and bound with an iron band", Mended),
            ("a hard stone squared on top, on a stump", Joint));
        ways[ThingKind.Oar] = ThingWay.Of(Oar,
            ("a shaped blade and loom, a grip worn smooth", Sound),
            ("its blade split at the tip and the loom worn by the thole", Worn),
            ("a split blade with a new board pegged on", Mended),
            ("a broad steering paddle with a crutch grip", Joint));
        ways[ThingKind.NetHeap] = ThingWay.Of(NetHeap,
            ("a heap of net with its floats and sinker stones", Sound),
            ("torn, with weed caught in it", Worn),
            ("a mended patch of new twine bright among the old", Mended),
            ("hung over a pole frame to dry", Joint));
        ways[ThingKind.NetFloat] = ThingWay.Of(NetFloat,
            ("a cork-wood float with a rope through it", Sound),
            ("chipped and soaked dark", Worn),
            ("split and bound with twine", Mended),
            ("a bundle of dry reeds bound tight", Joint));
        ways[ThingKind.CrabPot] = ThingWay.Of(CrabPot,
            ("a wicker dome on a wooden base, a funnel mouth on top", Sound),
            ("withies broken in its side", Worn | Missing),
            ("a hole patched with twine netting", Mended),
            ("a slatted box pot with a stone in it", Joint));
        ways[ThingKind.FishBasket] = ThingWay.Of(FishBasket,
            ("an oval wicker basket with two hand holes", Sound),
            ("its bottom sagged and a hand hole torn", Worn),
            ("its rim bound with twine", Mended),
            ("a deep creel with a lid", Joint));
        ways[ThingKind.Broom] = ThingWay.Of(Broom,
            ("a bundle of birch twigs bound to a shaft", Sound),
            ("worn to a slant on one side", Worn),
            ("a fresh bundle bound round the worn one", Mended),
            ("a split stick with its end shredded into a brush", Joint));
    }

    static void Long(ThingBuild b, float grip)
    {
        b.recipe.rest = ThingRest.Leans;
        b.recipe.grip = grip;
    }

    static void Spade(ThingBuild b, int v)
    {
        const float length = 1f, blade = 0.3f;
        Long(b, length);
        float wide = v == 3 ? 0.13f : 0.18f;
        float shoe = v == 1 ? 0.012f : 0.025f;
        b.Box("shoe", Iron, V(-wide * 0.5f, 0f, -0.016f), V(wide * 0.5f, shoe, 0.016f));
        b.Box("blade", Wood, V(-wide * 0.5f, shoe, -0.013f), V(wide * 0.5f, blade, 0.013f));
        if (v == 1) b.Box("dried earth", Earth, V(-wide * 0.45f, 0.01f, -0.02f), V(wide * 0.2f, 0.12f, -0.013f));
        b.Rod("shaft", Wood, V(0f, blade - 0.05f, 0f), V(0f, length - 0.04f, 0f), Grip);
        if (v == 2) b.Mend(m => m.Hoop("binding", Twine, V(0f, 0.55f, 0f), Grip * 0.6f, 0.01f, Vector3.zero, 8));
        if (v == 3) b.Hoop("grip", Withy, V(0f, length - 0.08f, 0f), 0.065f, 0.03f, V(-90f, 0f, 0f), 8, 0f, 180f);
        else if (v == 2) b.Mend(m => m.Rod("grip", NewWood, V(-0.065f, length - 0.02f, 0f), V(0.065f, length - 0.02f, 0f), Grip));
        else b.Rod("grip", Wood, V(-0.065f, length - 0.02f, 0f), V(0.065f, length - 0.02f, 0f), Grip);
    }

    static void Shovel(ThingBuild b, int v)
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
        b.Rod("shaft", Wood, V(0f, 0.28f, 0.01f), V(0f, length, 0.04f), Grip);
    }

    static void Hoe(ThingBuild b, int v)
    {
        const float length = 1.55f;
        Long(b, length);
        float wide = v == 1 ? 0.09f : 0.15f;
        if (v == 3)
        {
            b.Rod("shaft", Pole, V(0f, 0.12f, 0.04f), V(0f, length, 0.06f), Grip);
            b.Rod("fork", Pole, V(0f, 0.18f, 0.04f), V(0f, 0.08f, -0.1f), 0.03f);
            b.Slab("stone blade", Stone, V(0f, 0.06f, -0.12f), V(0.08f, 0.13f, 0.04f), V(20f, 0f, 0f));
            b.Hoop("lashing", Rope, V(0f, 0.1f, -0.1f), 0.035f, 0.012f, V(20f, 0f, 0f), 8);
            return;
        }
        b.Slab("blade", Iron, V(0f, 0.06f, -0.1f), V(wide, 0.12f, 0.008f), V(25f, 0f, 0f));
        b.Rod("neck", Iron, V(0f, 0.11f, -0.08f), V(0f, 0.15f, 0.02f), 0.018f);
        b.Rod("shaft", Wood, V(0f, 0.12f, 0.03f), V(0f, length, 0.05f), Grip);
        if (v == 2)
        {
            b.Mend(m => m.Slab("wedge", NewWood, V(0f, 0.17f, 0.03f), V(0.03f, 0.06f, 0.05f), Vector3.zero));
            b.Mend(m => m.Hoop("binding", Twine, V(0f, 0.2f, 0.03f), Grip * 0.65f, 0.01f, Vector3.zero, 8));
        }
    }

    static void Rake(ThingBuild b, int v)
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
        b.Rod("shaft", Wood, V(0f, head, 0f), V(0f, length, 0.03f), Grip);
        if (v == 3) b.Hoop("bow", Withy, V(0f, head, 0f), half * 0.8f, 0.016f, V(-90f, 0f, 0f), 8, 20f, 160f);
        else
        {
            b.Rod("brace", Wood, V(-0.16f, head + 0.01f, 0f), V(0f, 0.42f, 0.01f), 0.018f);
            b.Rod("brace", Wood, V(0.16f, head + 0.01f, 0f), V(0f, 0.42f, 0.01f), 0.018f);
        }
        if (v == 2) b.Mend(m => m.Hoop("lashing", Rope, V(0f, head + 0.02f, 0f), 0.035f, 0.012f, Vector3.zero, 8));
    }

    static void Pitchfork(ThingBuild b, int v)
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
            b.Rod("shaft", Wood, V(0f, 0.36f, 0f), V(0f, length, 0.02f), Grip);
            return;
        }
        b.Rod("shaft", Wood, V(0f, crotch, 0f), V(0f, length, 0.02f), Grip);
        b.Rod("tine", Wood, V(-0.09f, 0f, -0.05f), V(0f, crotch + 0.01f, 0f), 0.026f);
        if (v == 1) b.Rod("tine", Wood, V(0.05f, 0.2f, -0.022f), V(0f, crotch + 0.01f, 0f), 0.026f);
        else if (v == 2)
        {
            b.Mend(m => m.Rod("tine", NewWood, V(0.09f, 0f, -0.05f), V(0.02f, crotch + 0.06f, 0f), 0.024f));
            b.Mend(m => m.Hoop("lashing", Rope, V(0.01f, crotch + 0.02f, 0f), 0.03f, 0.012f, Vector3.zero, 8));
        }
        else b.Rod("tine", Wood, V(0.09f, 0f, -0.05f), V(0f, crotch + 0.01f, 0f), 0.026f);
    }

    static void Scythe(ThingBuild b, int v)
    {
        const float length = 1.6f;
        Long(b, length);
        b.Rod("snath", Wood, V(0f, 0f, 0f), V(v == 3 ? 0f : 0.06f, length * 0.5f, 0f), Grip);
        b.Rod("snath", Wood, V(v == 3 ? 0f : 0.06f, length * 0.5f, 0f), V(0f, length, 0f), Grip);
        if (v != 1) b.Rod("nib", Wood, V(0.05f, 0.62f, 0f), V(0.05f, 0.62f, -0.15f), Grip);
        if (v == 2) b.Mend(m => m.Rod("nib", NewWood, V(0.04f, 1.15f, 0f), V(0.04f, 1.15f, -0.15f), Grip));
        else b.Rod("nib", Wood, V(0.03f, 1.15f, 0f), V(0.03f, 1.15f, -0.15f), Grip);
        float reach = v == 3 ? 0.45f : 0.75f, wide = v == 1 ? 0.035f : 0.06f;
        for (int k = 0; k < 3; k++)
        {
            float t0 = k / 3f, t1 = (k + 1) / 3f;
            var p0 = V(-reach * t0, length - 0.02f - 0.08f * t0 * t0, -0.03f * k);
            var p1 = V(-reach * t1, length - 0.02f - 0.08f * t1 * t1, -0.03f * (k + 1));
            b.Lath("blade", Iron, p0, p1, wide, 0.006f, Vector3.up);
        }
        if (v == 2) b.Mend(m => m.Hoop("binding", Twine, V(0f, length - 0.04f, 0f), Grip * 0.6f, 0.01f, Vector3.zero, 8));
    }

    static void Axe(ThingBuild b, int v)
    {
        float length = v == 3 ? 0.42f : 0.75f;
        Long(b, length);
        float grip = v == 1 ? Grip * 0.85f : Grip;
        b.Rod("haft", Wood, V(0f, 0f, 0f), V(0f, length * 0.5f, 0f), grip);
        b.Rod("haft", Wood, V(0f, length * 0.5f, 0f), V(0f, length, 0f), Grip * 1.05f);
        float bit = v == 3 ? 0.13f : 0.1f;
        b.Box("head", Iron, V(-0.04f, length - 0.07f, -0.025f), V(0.05f, length + 0.01f, 0.025f));
        b.Slab("bit", Iron, V(-0.04f - bit * 0.5f, length - 0.04f, 0f), V(bit, v == 3 ? 0.12f : 0.09f, 0.012f), V(0f, 0f, 4f));
        if (v == 1) b.Box("chipped edge", Wood, V(-0.04f - bit, length - 0.05f, -0.007f), V(-0.04f - bit + 0.012f, length - 0.03f, 0.007f));
        if (v == 2) b.Mend(m => m.Box("wedge", NewWood, V(-0.008f, length, -0.012f), V(0.008f, length + 0.025f, 0.012f)));
    }

    static void ChoppingBlock(ThingBuild b, int v)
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
            b.Slab("axe haft", Wood, V(0.16f, high + 0.22f, -0.05f), V(Grip, 0.6f, Grip), V(0f, 0f, -35f));
            b.Box("axe head", Iron, V(-0.04f, high - 0.04f, -0.08f), V(0.06f, high + 0.04f, -0.02f));
        }
        if (v == 3)
        {
            b.Round("split log", Log, V(0f, high + 0.08f, 0f), V(0.18f, 0.4f, 0.16f), V(90f, 20f, 0f));
            b.Slab("axe haft", Wood, V(0.42f, 0.33f, -0.1f), V(Grip, 0.7f, Grip), V(0f, 0f, 25f));
        }
        for (int k = 0; k < 7; k++)
        {
            float a = k * 51f * Mathf.Deg2Rad, d = wide * 0.5f + 0.1f + 0.12f * Seeded.Unit(7451, v, k);
            b.Slab("chip", Wood, V(Mathf.Cos(a) * d, 0.006f, Mathf.Sin(a) * d), V(0.07f, 0.012f, 0.035f), V(0f, k * 40f, 0f));
        }
    }

    static void Barrow(ThingBuild b, int v)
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

    static void Ladder(ThingBuild b, int v)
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

    static void Anvil(ThingBuild b, int v)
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
            b.Box("stone", Stone, V(-0.22f, stump, -0.18f), V(0.22f, ThingBody.Table, 0.18f), 3f);
            return;
        }
        b.Box("foot", Iron, V(-0.12f, stump, -0.09f), V(0.12f, stump + 0.06f, 0.09f));
        b.Box("waist", Iron, V(-0.08f, stump + 0.06f, -0.06f), V(0.08f, ThingBody.Table - 0.07f, 0.06f));
        b.Box("face", Iron, V(-0.2f, ThingBody.Table - 0.07f, -0.07f), V(0.15f, ThingBody.Table, 0.07f), 0f);
        float horn = v == 1 ? 0.11f : 0.16f;
        b.Round("horn", Iron, V(0.15f + horn * 0.5f, ThingBody.Table - 0.04f, 0f), V(0.06f, horn, 0.06f), V(0f, 0f, 90f));
        if (v == 1) b.Box("scar", Tar, V(-0.12f, ThingBody.Table, -0.04f), V(0.02f, ThingBody.Table + 0.002f, 0.03f));
    }

    static void Oar(ThingBuild b, int v)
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
        if (v == 3) b.Rod("crutch", Wood, V(-0.07f, length - 0.03f, 0f), V(0.07f, length - 0.03f, 0f), Grip);
        b.Rod("grip", Wood, V(0f, length - 0.15f, 0f), V(0f, length, 0f), Grip);
    }

    static void NetHeap(ThingBuild b, int v)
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
            b.Ball("sinker", Stone, V(-0.2f + k * 0.2f, 0.04f, -0.36f), V(0.09f, 0.07f, 0.08f));
        if (v == 1)
        {
            b.Ball("weed", Straw, V(0.15f, 0.22f, 0.1f), V(0.18f, 0.06f, 0.12f));
            b.Ball("weed", Straw, V(-0.25f, 0.12f, -0.05f), V(0.14f, 0.05f, 0.1f));
            b.Box("rope end", Rope, V(0.3f, 0f, -0.05f), V(0.65f, 0.02f, -0.03f));
        }
    }

    static void NetFloat(ThingBuild b, int v)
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

    static void CrabPot(ThingBuild b, int v)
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
            b.Ball("stone", Stone, V(0.1f, 0.07f, 0f), V(0.14f, 0.1f, 0.12f));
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

    static void FishBasket(ThingBuild b, int v)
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

    static void Broom(ThingBuild b, int v)
    {
        const float length = 1.3f, bundle = 0.4f;
        Long(b, length);
        if (v == 3)
        {
            b.Rod("handle", Wood, V(0f, 0.25f, 0f), V(0f, length, 0f), Grip);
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
        b.Rod("handle", Wood, V(0f, bundle * 0.6f, 0f), V(0f, length, 0f), Grip);
    }
}
