using System.Collections.Generic;
using UnityEngine;

// The starting village's own things (C149, the furniture kit's catalog's end): what an island people of palm, reed and canoe have, made by hand of pandanus, wood, gourd, coconut, shell and stone: the sleeping mat, the carved bowl, the gourd, the fish trap, the net-mending frame, the paddle, the coconut grater, the mortar and pestle and the fish-drying rack, each in four variations (sound, worn, mended, made another way).
public static class HomeThingKit
{
    const ThingWear Sound = ThingWear.Sound, Worn = ThingWear.Worn, Mended = ThingWear.Mended, Joint = ThingWear.Joint, Missing = ThingWear.Missing;
    const ThingStuff Wood = ThingStuff.Wood, Log = ThingStuff.Log, Pole = ThingStuff.Pole, Withy = ThingStuff.Withy, Rope = ThingStuff.Rope,
        Twine = ThingStuff.Twine, Clay = ThingStuff.Clay, Stone = ThingStuff.Stone, Straw = ThingStuff.Straw, Cloth = ThingStuff.Cloth;
    const float Grip = ThingBody.Grip;

    static Vector3 V(float x, float y, float z) => ThingBuild.V(x, y, z);

    public static void Into(Dictionary<ThingKind, ThingWay[]> ways)
    {
        ways[ThingKind.SleepingMat] = ThingWay.Of(SleepingMat,
            ("a pandanus mat laid flat, its plaits tight", Sound),
            ("its edge frayed open and a corner worn through", Worn | Missing),
            ("a worn corner plaited over with a fresh strip", Mended),
            ("rolled up and tied with a cord for the day", Joint));
        ways[ThingKind.CarvedBowl] = ThingWay.Of(CarvedBowl,
            ("a shallow bowl carved from one round of wood", Sound),
            ("its rim chipped and a crack down one side", Worn),
            ("the crack drilled and laced shut with twine", Mended),
            ("a wide bowl standing on four short carved legs", Joint));
        ways[ThingKind.Gourd] = ThingWay.Of(Gourd,
            ("a dried gourd for water, a stopper in its neck", Sound),
            ("its neck broken short, the stopper lost", Worn | Missing),
            ("cracked and held in a net of twine to carry it", Mended),
            ("two gourds tied neck to neck to hang over a shoulder", Joint));
        ways[ThingKind.FishTrap] = ThingWay.Of(FishTrap,
            ("a long basket trap of split cane, its mouth funnelled in", Sound),
            ("two canes broken out of its side", Worn | Missing),
            ("a new cane lashed in where the old ones broke", Mended),
            ("a squat round pot trap with a stone weight tied on", Joint));
        ways[ThingKind.NetFrame] = ThingWay.Of(NetFrame,
            ("two forked posts and a pole, a net hung on it to mend", Sound),
            ("a post leaning, the net sagging to the ground", Worn),
            ("the leaning post lashed to a new stake", Mended),
            ("a pole across two tripods of sticks", Joint));
        ways[ThingKind.Paddle] = ThingWay.Of(Paddle,
            ("a leaf-bladed paddle carved from one piece, its grip worn smooth", Sound),
            ("its blade tip chewed by the reef", Worn),
            ("a split blade bound with twine through drilled holes", Mended),
            ("a broad-bladed steering paddle with a crutch grip", Joint));
        ways[ThingKind.CoconutGrater] = ThingWay.Of(CoconutGrater,
            ("a low carved seat with a shell grater on its out-thrust neck", Sound),
            ("the seat split and the grater's teeth worn blunt", Worn),
            ("the split seat bound round with cord", Mended),
            ("a split log on two pegs, a stone grater at its end", Joint));
        ways[ThingKind.Mortar] = ThingWay.Of(Mortar,
            ("a stone mortar with its pestle stood in it", Sound),
            ("its lip chipped, the pestle lying beside it", Worn),
            ("a cracked wooden mortar bound with cord", Mended),
            ("a pounding board of wood and a stone pounder on it", Joint));
        ways[ThingKind.FishRack] = ThingWay.Of(FishRack,
            ("two forked posts and two poles, split fish hung on cords to dry", Sound),
            ("a pole slipped down at one end, fewer fish", Worn),
            ("a cracked post bound to a new one beside it", Mended),
            ("a low lattice of sticks on four stumps, fish laid on it", Joint));
    }

    static void SleepingMat(ThingBuild b, int v)
    {
        var r = b.recipe;
        r.rest = ThingRest.Lies;
        r.top = 0.02f;
        if (v == 3)
        {
            b.Round("rolled mat", Withy, V(0f, 0.11f, 0f), V(0.2f, 0.9f, 0.2f), V(0f, 0f, 90f));
            b.Hoop("tie", Twine, V(-0.25f, 0.11f, 0f), 0.105f, 0.012f, V(0f, 0f, 90f), 8);
            b.Hoop("tie", Twine, V(0.25f, 0.11f, 0f), 0.105f, 0.012f, V(0f, 0f, 90f), 8);
            return;
        }
        float lng = ThingBody.Lying + 0.1f, wide = 0.9f;
        if (v == 1)
        {
            b.Slab("mat", Withy, V(0.06f, 0.012f, 0f), V(lng - 0.12f, 0.018f, wide), Vector3.zero, 0.3f);
            b.Slab("frayed edge", Withy, V(-lng * 0.5f + 0.04f, 0.01f, 0.1f), V(0.08f, 0.012f, wide * 0.7f), V(0f, 6f, 0f), 0.4f);
            b.Slab("worn strip", Withy, V(0.2f, 0.02f, -wide * 0.35f), V(0.6f, 0.006f, 0.12f), V(0f, 3f, 0f), 0.4f);
            return;
        }
        b.Slab("mat", Withy, V(0f, 0.012f, 0f), V(lng, 0.018f, wide), Vector3.zero, 0.3f);
        b.Slab("selvedge", Withy, V(0f, 0.016f, wide * 0.5f - 0.03f), V(lng, 0.02f, 0.06f), V(0f, 0.5f, 0f), 0.3f);
        b.Slab("selvedge", Withy, V(0f, 0.016f, -wide * 0.5f + 0.03f), V(lng, 0.02f, 0.06f), V(0f, -0.4f, 0f), 0.3f);
        if (v == 2) b.Mend(m => m.Slab("new plait", Straw, V(lng * 0.5f - 0.18f, 0.024f, wide * 0.3f), V(0.3f, 0.012f, 0.3f), V(0f, 4f, 0f), 0.3f));
    }

    static void CarvedBowl(ThingBuild b, int v)
    {
        var r = b.recipe;
        float wide = v == 3 ? 0.5f : 0.34f, deep = v == 3 ? 0.1f : 0.12f, lift = v == 3 ? 0.07f : 0f;
        if (v == 3)
            for (int k = 0; k < 4; k++)
            {
                float a = (45f + k * 90f) * Mathf.Deg2Rad;
                b.Rod("leg", Wood, V(Mathf.Cos(a) * wide * 0.3f, 0f, Mathf.Sin(a) * wide * 0.3f), V(Mathf.Cos(a) * wide * 0.28f, lift + 0.01f, Mathf.Sin(a) * wide * 0.28f), 0.04f);
            }
        b.Drum("foot", Wood, V(0f, lift, 0f), wide * 0.5f, 0.03f);
        b.Drum("belly", Wood, V(0f, lift + 0.02f, 0f), wide * 0.82f, deep - 0.04f);
        b.Hoop("rim", Wood, V(0f, lift + deep - 0.01f, 0f), wide * 0.47f, 0.025f, Vector3.zero, 14, v == 1 ? 30f : 0f, v == 1 ? 350f : 360f);
        r.top = lift + deep;
        if (v == 1) b.Slab("crack", Log, V(wide * 0.42f, lift + deep * 0.5f, 0f), V(0.006f, deep * 0.7f, 0.01f), V(0f, 0f, 8f));
        if (v == 2)
            for (int k = 0; k < 3; k++)
            {
                int n = k;
                b.Mend(m => m.Hoop("lacing", Twine, V(wide * 0.43f, lift + 0.03f + n * 0.03f, 0f), 0.015f, 0.006f, V(0f, 0f, 90f), 5));
            }
    }

    static void Gourd(ThingBuild b, int v)
    {
        var r = b.recipe;
        if (v == 3)
        {
            r.rest = ThingRest.Lies;
            for (int s = -1; s <= 1; s += 2)
            {
                b.Ball("gourd", Clay, V(s * 0.17f, 0.11f, 0f), V(0.22f, 0.22f, 0.22f));
                b.Rod("neck", Clay, V(s * 0.12f, 0.16f, 0f), V(s * 0.04f, 0.19f, 0f), 0.05f);
            }
            b.Rod("cord", Twine, V(-0.05f, 0.19f, 0f), V(0.05f, 0.19f, 0f), 0.012f);
            return;
        }
        b.Ball("gourd", Clay, V(0f, 0.12f, 0f), V(0.24f, 0.25f, 0.24f));
        b.Ball("shoulder", Clay, V(0f, 0.27f, 0f), V(0.13f, 0.12f, 0.13f));
        float neck = v == 1 ? 0.04f : 0.11f;
        b.Rod("neck", Clay, V(0f, 0.31f, 0f), V(0f, 0.31f + neck, 0f), 0.05f);
        if (v != 1) b.Rod("stopper", Wood, V(0f, 0.31f + neck - 0.01f, 0f), V(0f, 0.31f + neck + 0.04f, 0f), 0.035f);
        r.grip = 0.31f + neck;
        if (v == 2)
        {
            b.Mend(m => m.Hoop("net", Twine, V(0f, 0.12f, 0f), 0.125f, 0.008f, Vector3.zero, 12));
            b.Mend(m => m.Hoop("net", Twine, V(0f, 0.12f, 0f), 0.125f, 0.008f, V(90f, 0f, 0f), 12));
            b.Mend(m => m.Rod("sling", Twine, V(0f, 0.24f, 0.06f), V(0f, 0.4f, 0f), 0.01f));
        }
    }

    static void FishTrap(ThingBuild b, int v)
    {
        var r = b.recipe;
        r.rest = ThingRest.Lies;
        if (v == 3)
        {
            const float high = 0.42f;
            b.Drum("bottom", Withy, Vector3.zero, 0.5f, 0.03f);
            b.Staves("cane", Withy, Vector3.zero, 0.25f, 0.27f, 0.16f, high, 16, 0.02f);
            b.Hoop("mouth", Withy, V(0f, high, 0f), 0.15f, 0.025f, Vector3.zero, 12);
            b.Ball("weight stone", Stone, V(0.3f, 0.06f, 0f), V(0.14f, 0.11f, 0.12f));
            b.Rod("cord", Twine, V(0.24f, 0.08f, 0f), V(0.28f, 0.09f, 0f), 0.01f);
            return;
        }
        const float lng = 0.95f, mouth = 0.21f, tail = 0.08f;
        float lift = mouth;
        for (int k = 0; k < 4; k++)
        {
            float t = k / 3f, x = Mathf.Lerp(-lng * 0.5f, lng * 0.5f, t), rad = Mathf.Lerp(mouth, tail, t);
            b.Hoop("ring", Withy, V(x, lift + 0.012f - (mouth - rad), 0f), rad, 0.02f, V(0f, 0f, 90f), 12);
        }
        for (int k = 0; k < 10; k++)
        {
            if (v == 1 && (k == 3 || k == 4)) continue;
            float a = k * Mathf.PI * 2f / 10f;
            var head = V(-lng * 0.5f, lift + 0.012f + Mathf.Sin(a) * mouth, Mathf.Cos(a) * mouth);
            var end = V(lng * 0.5f, lift + 0.012f - (mouth - tail) + Mathf.Sin(a) * tail, Mathf.Cos(a) * tail);
            b.Rod("cane", Withy, head, end, 0.014f);
        }
        b.Hoop("funnel", Withy, V(-lng * 0.5f + 0.12f, lift + 0.012f, 0f), mouth * 0.45f, 0.016f, V(0f, 0f, 90f), 10);
        if (v == 2) b.Mend(m => m.Rod("new cane", Withy, V(-lng * 0.5f, lift + 0.012f + mouth, 0.02f), V(lng * 0.5f, lift + 0.012f - (mouth - tail) + tail, 0.02f), 0.016f));
        if (v == 2) b.Mend(m => m.Hoop("lashing", Twine, V(0f, lift + 0.012f + (mouth + tail) * 0.5f, 0.02f), 0.025f, 0.008f, V(0f, 0f, 90f), 6));
    }

    static void NetFrame(ThingBuild b, int v)
    {
        var r = b.recipe;
        r.sink = ThingBody.Sink;
        r.trodden = 0.8f;
        const float half = 0.8f, high = 1.4f;
        r.top = high;
        if (v == 3)
        {
            for (int s = -1; s <= 1; s += 2)
                for (int k = 0; k < 3; k++)
                {
                    float a = (k * 120f + 30f) * Mathf.Deg2Rad;
                    b.Rod("leg", Pole, V(s * half + Mathf.Cos(a) * 0.3f, 0f, Mathf.Sin(a) * 0.3f), V(s * half, high + 0.05f, 0f), 0.035f);
                }
        }
        else
            for (int s = -1; s <= 1; s += 2)
            {
                var top = v >= 1 && s > 0 ? V(s * half - 0.18f, high - 0.05f, 0.04f) : V(s * half, high, 0f);
                b.Rod("post", Pole, V(s * half, 0f, 0f), top, 0.07f);
                b.Rod("fork", Pole, top - V(0f, 0.05f, 0f), top + V(0.05f, 0.14f, 0f), 0.035f);
                b.Rod("fork", Pole, top - V(0f, 0.05f, 0f), top + V(-0.05f, 0.14f, 0f), 0.035f);
            }
        float right = v == 1 || v == 2 ? high - 0.05f : high;
        b.Rod("pole", Pole, V(-half - 0.15f, high + 0.04f, 0f), V(half + 0.15f, right + 0.04f, 0f), 0.05f);
        float drop = v == 1 ? high - 0.02f : 1.1f;
        b.Slab("net", Twine, V(0f, high - drop * 0.5f, -0.03f), V(half * 1.7f, drop, 0.012f), V(-4f, 0f, v == 1 ? 3f : 0f), 0f);
        b.Slab("net", Twine, V(0.1f, high - drop * 0.4f, 0.04f), V(half * 1.3f, drop * 0.8f, 0.012f), V(5f, 0f, 0f), 0f);
        b.Rod("needle", Wood, V(0.3f, high - 0.6f, -0.05f), V(0.32f, high - 0.42f, -0.05f), 0.02f);
        if (v == 2)
        {
            b.Mend(m => m.Rod("stake", Pole, V(half + 0.08f, 0f, 0.04f), V(half + 0.08f, 1f, 0.04f), 0.05f));
            b.Mend(m => m.Hoop("lashing", Rope, V(half + 0.03f, 0.7f, 0.02f), 0.07f, 0.014f, Vector3.zero, 8));
            b.Mend(m => m.Hoop("lashing", Rope, V(half + 0.0f, 0.95f, 0.02f), 0.07f, 0.014f, Vector3.zero, 8));
        }
    }

    static void Paddle(ThingBuild b, int v)
    {
        var r = b.recipe;
        r.rest = ThingRest.Leans;
        float length = v == 3 ? 2.1f : 1.5f, blade = v == 3 ? 0.75f : 0.55f, wide = v == 3 ? 0.26f : 0.18f;
        r.grip = length;
        if (v == 1)
        {
            b.Slab("blade", Wood, V(0f, 0.04f + (blade - 0.04f) * 0.5f, 0f), V(wide * 0.8f, blade - 0.04f, 0.022f), V(0f, 0f, 2f));
            b.Slab("chewed tip", Wood, V(0.02f, 0.02f, 0f), V(wide * 0.4f, 0.04f, 0.018f), V(0f, 0f, -9f));
        }
        else
        {
            b.Slab("blade", Wood, V(0f, blade * 0.5f, 0f), V(wide, blade * 0.7f, 0.024f), V(0f, 0f, 1f));
            b.Slab("blade tip", Wood, V(0f, blade * 0.08f, 0f), V(wide * 0.6f, blade * 0.16f, 0.02f), V(0f, 0f, -1.5f));
            b.Slab("blade neck", Wood, V(0f, blade * 0.92f, 0f), V(wide * 0.55f, blade * 0.16f, 0.026f), V(0f, 0f, 1.5f));
        }
        if (v == 2)
        {
            b.Mend(m => m.Hoop("binding", Twine, V(0f, blade * 0.35f, 0f), wide * 0.3f, 0.008f, V(0f, 0f, 90f), 6));
            b.Mend(m => m.Hoop("binding", Twine, V(0f, blade * 0.55f, 0f), wide * 0.3f, 0.008f, V(0f, 0f, 90f), 6));
        }
        b.Rod("shaft", Wood, V(0f, blade, 0f), V(0f, length - 0.12f, 0f), 0.038f);
        if (v == 3) b.Rod("crutch", Wood, V(-0.08f, length - 0.03f, 0f), V(0.08f, length - 0.03f, 0f), Grip);
        b.Rod("grip", Wood, V(0f, length - 0.13f, 0f), V(0f, length, 0f), v == 1 ? 0.032f : Grip);
    }

    static void CoconutGrater(ThingBuild b, int v)
    {
        var r = b.recipe;
        r.sink = ThingBody.Sink;
        r.trodden = 0.5f;
        const float seat = 0.3f;
        r.top = seat;
        if (v == 3)
        {
            b.Rod("peg", Wood, V(-0.25f, 0f, 0f), V(-0.25f, seat - 0.06f, 0f), 0.06f);
            b.Rod("peg", Wood, V(0.25f, 0f, 0f), V(0.25f, seat - 0.06f, 0f), 0.06f);
            b.Slab("split log", Log, V(0.05f, seat - 0.035f, 0f), V(0.9f, 0.07f, 0.18f), V(0f, 0f, 2f));
            b.Slab("stone grater", Stone, V(0.55f, seat - 0.01f, 0f), V(0.08f, 0.05f, 0.1f), V(0f, 0f, 12f));
            return;
        }
        for (int k = 0; k < 4; k++)
        {
            float x = k < 2 ? -0.22f : 0.12f, z = k % 2 == 0 ? -0.1f : 0.1f;
            b.Rod("leg", Wood, V(x * 1.1f, 0f, z * 1.2f), V(x, seat - 0.04f, z), 0.045f);
        }
        b.Slab("seat", Wood, V(-0.05f, seat - 0.025f, 0f), V(0.5f, 0.05f, 0.26f), V(0f, 0f, v == 1 ? 3f : 1f));
        b.Slab("neck", Wood, V(0.33f, seat - 0.02f, 0f), V(0.32f, 0.04f, 0.07f), V(0f, 0f, 14f));
        b.Slab("grater", Stone, V(0.5f, seat + 0.04f, 0f), V(0.05f, 0.03f, v == 1 ? 0.07f : 0.1f), V(0f, 0f, 30f));
        if (v == 1) b.Slab("split", Log, V(-0.1f, seat + 0.002f, 0f), V(0.3f, 0.004f, 0.008f), V(0f, 6f, 0f));
        if (v == 2)
        {
            b.Mend(m => m.Hoop("binding", Rope, V(-0.15f, seat - 0.025f, 0f), 0.14f, 0.012f, V(0f, 0f, 90f), 8));
            b.Mend(m => m.Hoop("binding", Rope, V(0.05f, seat - 0.025f, 0f), 0.14f, 0.012f, V(0f, 0f, 90f), 8));
        }
    }

    static void Mortar(ThingBuild b, int v)
    {
        var r = b.recipe;
        r.sink = ThingBody.Sink;
        r.ring = 0.3f;
        if (v == 3)
        {
            r.rest = ThingRest.Lies;
            b.Slab("board", Wood, V(0f, 0.03f, 0f), V(0.7f, 0.06f, 0.35f), V(0f, 2f, 0f));
            b.Drum("pounder", Stone, V(0.05f, 0.06f, 0f), 0.1f, 0.12f);
            b.Ball("pounder knob", Stone, V(0.05f, 0.2f, 0f), V(0.07f, 0.06f, 0.07f));
            b.Slab("taro", Clay, V(-0.2f, 0.08f, 0.04f), V(0.12f, 0.04f, 0.1f), V(0f, 20f, 0f));
            return;
        }
        var stuff = v == 2 ? Log : Stone;
        const float high = 0.3f;
        r.top = high;
        b.Drum("mortar", stuff, Vector3.zero, 0.32f, high - 0.04f);
        b.Hoop("lip", stuff, V(0f, high - 0.03f, 0f), 0.15f, 0.04f, Vector3.zero, 12, v == 1 ? 40f : 0f, v == 1 ? 340f : 360f);
        if (v == 1) b.Rod("pestle", Stone, V(0.25f, 0.03f, 0.05f), V(0.6f, 0.04f, 0.1f), 0.06f);
        else b.Rod("pestle", stuff == Log ? Wood : Stone, V(0f, 0.08f, 0f), V(0.08f, 0.62f, 0.03f), 0.05f);
        if (v == 2)
        {
            b.Mend(m => m.Hoop("binding", Rope, V(0f, 0.08f, 0f), 0.165f, 0.014f, Vector3.zero, 12));
            b.Mend(m => m.Hoop("binding", Rope, V(0f, 0.2f, 0f), 0.165f, 0.014f, Vector3.zero, 12));
        }
    }

    static void FishRack(ThingBuild b, int v)
    {
        var r = b.recipe;
        r.sink = ThingBody.Sink;
        r.trodden = 0.7f;
        if (v == 3)
        {
            const float low = 0.6f;
            r.top = low;
            for (int k = 0; k < 4; k++)
                b.Rod("stump", Pole, V(k < 2 ? -0.7f : 0.7f, 0f, k % 2 == 0 ? -0.4f : 0.4f), V(k < 2 ? -0.7f : 0.7f, low, k % 2 == 0 ? -0.4f : 0.4f), 0.07f);
            for (int k = 0; k < 6; k++)
                b.Rod("stick", Pole, V(-0.8f, low + 0.02f, -0.4f + k * 0.16f), V(0.8f, low + 0.02f, -0.4f + k * 0.16f), 0.025f);
            for (int k = 0; k < 5; k++)
                b.Slab("fish", Cloth, V(-0.5f + k * 0.25f, low + 0.05f, 0.05f * (k % 2)), V(0.08f, 0.025f, 0.3f), V(0f, 8f * (k - 2), 0f));
            return;
        }
        const float half = 1.1f, high = 1.6f;
        r.top = high;
        for (int s = -1; s <= 1; s += 2)
        {
            var top = V(s * half, high, 0f);
            b.Rod("post", Pole, V(s * half, 0f, 0f), top, 0.08f);
            b.Rod("fork", Pole, top - V(0f, 0.05f, 0f), top + V(0.05f, 0.14f, 0f), 0.04f);
            b.Rod("fork", Pole, top - V(0f, 0.05f, 0f), top + V(-0.05f, 0.14f, 0f), 0.04f);
        }
        float left = high + 0.04f, right = v == 1 ? high - 0.45f : high + 0.04f;
        b.Rod("pole", Pole, V(-half - 0.2f, left, 0f), V(half + 0.2f, right, 0f), 0.05f);
        b.Rod("pole", Pole, V(-half, 1.1f, 0.06f), V(half, 1.1f, 0.06f), 0.04f);
        int fish = v == 1 ? 4 : 8;
        for (int k = 0; k < fish; k++)
        {
            float x = -0.85f + k * (1.7f / (fish - 1)), y = Mathf.Lerp(left, right, (x + half) / (2f * half));
            b.Rod("cord", Twine, V(x, y - 0.02f, 0f), V(x, y - 0.18f, 0f), 0.008f);
            float lng = k % 3 == 1 ? 0.42f : 0.32f, turned = 10f * (k % 3 - 1);
            foreach (var (down, wide, tall) in new[] { (0.12f, 0.035f, 0.14f), (0.36f, 0.09f, 0.26f), (0.6f, 0.13f, 0.28f), (0.83f, 0.085f, 0.22f) })
                b.Slab("fish", Cloth, V(x, y - 0.18f - lng * down, 0f), V(wide, lng * tall, 0.022f), V(0f, turned, 0f), 0.2f);
            foreach (float lobe in new[] { -1f, 1f }) b.Slab("tail", Cloth, V(x + lobe * 0.022f, y - 0.18f, 0f), V(0.024f, 0.09f, 0.014f), V(0f, turned, lobe * -28f), 0.2f);
        }
        if (v == 2)
        {
            b.Mend(m => m.Rod("new post", Pole, V(half + 0.1f, 0f, 0.05f), V(half + 0.1f, 1.2f, 0.05f), 0.06f));
            b.Mend(m => m.Hoop("lashing", Rope, V(half + 0.05f, 0.8f, 0.02f), 0.08f, 0.014f, Vector3.zero, 8));
        }
    }
}
