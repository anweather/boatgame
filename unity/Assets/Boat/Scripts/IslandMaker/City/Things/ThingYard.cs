using System.Collections.Generic;
using UnityEngine;

// The furniture kit's yard life (C146): the washline, the hen coop and the trough, set up by hand from posts, planks, rope and logs, in four variations; the bench against a wall is the bench's own, with its wall flag.
public static class ThingYard
{
    const ThingWear Sound = ThingWear.Sound, Worn = ThingWear.Worn, Mended = ThingWear.Mended, Joint = ThingWear.Joint, Missing = ThingWear.Missing;
    const ThingStuff Wood = ThingStuff.Wood, NewWood = ThingStuff.NewWood, Log = ThingStuff.Log, Pole = ThingStuff.Pole, Rope = ThingStuff.Rope,
        Cloth = ThingStuff.Cloth, Straw = ThingStuff.Straw, Clay = ThingStuff.Clay, Stone = ThingStuff.Stone, Withy = ThingStuff.Withy, Earth = ThingStuff.Earth;

    static Vector3 V(float x, float y, float z) => ThingBuild.V(x, y, z);

    public static void Into(Dictionary<ThingKind, ThingWay[]> ways)
    {
        ways[ThingKind.Washline] = ThingWay.Of(Washline,
            ("a line between two forked posts, washing hung over it", Sound),
            ("its line sagging low, a post leaning", Worn),
            ("a leaning post lashed to a new stake, the line knotted", Mended),
            ("a prop pole holding up the middle of a full line", Joint));
        ways[ThingKind.HenCoop] = ThingWay.Of(HenCoop,
            ("a plank box with a sloped roof and a cleated ramp", Sound),
            ("its roof boards warped open, the ramp's cleats gone", Worn | Missing),
            ("a hole boarded over with new wood, a stone on the roof", Mended),
            ("a wicker dome set on the grass", Joint));
        ways[ThingKind.Trough] = ThingWay.Of(Trough,
            ("a hollowed log on two chocks", Sound),
            ("split at one end and weeping, mud round it", Worn),
            ("its split end stopped with a board and clay", Mended),
            ("four planks pegged into a box", Joint));
    }

    const float Line = ThingBody.Door, Half = 1.6f;

    static void Hang(ThingBuild b, float x, float y, float wide, float drop, int k)
    {
        b.Slab("washing", Cloth, V(x, y - drop * 0.5f, -0.01f), V(wide, drop, 0.012f), V(0f, 0f, k % 2 == 0 ? 2f : -3f), 0f);
        b.Slab("washing", Cloth, V(x, y - drop * 0.35f, 0.01f), V(wide, drop * 0.7f, 0.012f), V(0f, 0f, k % 2 == 0 ? -2f : 3f), 0f);
    }

    static void Washline(ThingBuild b, int v)
    {
        var r = b.recipe;
        r.sink = ThingBody.Sink;
        r.trodden = 0.6f;
        r.top = Line;
        float left = Line, right = v == 1 ? Line - 0.15f : Line, sag = v == 1 ? 0.35f : 0.12f;
        for (int s = -1; s <= 1; s += 2)
        {
            float x = s * Half, head = s < 0 ? left : right;
            var foot = V(x, 0f, 0f);
            var top = v == 1 && s > 0 ? V(x - 0.25f, head, 0.05f) : V(x, head, 0f);
            b.Rod("post", Pole, foot, top + V(0f, 0.05f, 0f), 0.09f);
            b.Rod("fork", Pole, top - V(0f, 0.05f, 0f), top + V(0.06f, 0.18f, 0f), 0.04f);
            b.Rod("fork", Pole, top - V(0f, 0.05f, 0f), top + V(-0.06f, 0.18f, 0f), 0.04f);
            if (v == 2 && s > 0)
            {
                b.Mend(m => m.Rod("stake", NewWood, V(x + 0.08f, 0f, 0.03f), V(x + 0.08f, 1f, 0.03f), 0.06f));
                b.Mend(m => m.Hoop("lashing", Rope, V(x + 0.04f, 0.7f, 0.015f), 0.08f, 0.014f, Vector3.zero, 8));
                b.Mend(m => m.Hoop("lashing", Rope, V(x + 0.04f, 0.9f, 0.015f), 0.08f, 0.014f, Vector3.zero, 8));
            }
        }
        float ax = -Half, bx = v == 1 ? Half - 0.25f : Half;
        float mid = (left + right) * 0.5f - sag;
        if (v == 3)
        {
            mid = Line + 0.1f;
            b.Rod("prop", Pole, V(0.05f, 0f, -0.35f), V(0f, mid + 0.06f, 0f), 0.05f);
        }
        b.Rod("line", Rope, V(ax, left, 0f), V(0f, mid, 0f), 0.012f);
        b.Rod("line", Rope, V(0f, mid, 0f), V(bx, right, 0f), 0.012f);
        if (v == 2) b.Mend(m => m.Ball("knot", Rope, V(0.7f, Mathf.Lerp(mid, right, 0.45f), 0f), V(0.04f, 0.04f, 0.04f)));
        float LineAt(float x) => x < 0f ? Mathf.Lerp(left, mid, (x - ax) / -ax) : Mathf.Lerp(mid, right, x / bx);
        float[] at = v == 3 ? new[] { -1.2f, -0.75f, -0.3f, 0.3f, 0.75f, 1.2f } : v == 1 ? new[] { -0.9f, 0.2f } : new[] { -1f, -0.3f, 0.6f };
        for (int k = 0; k < at.Length; k++)
        {
            float wide = k % 3 == 1 ? 0.6f : 0.4f, drop = k % 3 == 1 ? 0.9f : 0.55f;
            Hang(b, at[k], LineAt(at[k]), wide, drop, k);
        }
    }

    static void HenCoop(ThingBuild b, int v)
    {
        var r = b.recipe;
        r.trodden = 1f;
        if (v == 3)
        {
            for (int k = 0; k < 8; k++)
                b.Hoop("withy", Withy, V(0f, 0f, 0f), 0.5f, 0.02f, V(0f, k * 22.5f, 90f), 8, -90f, 90f);
            b.Hoop("band", Withy, V(0f, 0.25f, 0f), 0.43f, 0.02f, Vector3.zero, 16);
            b.Hoop("band", Withy, V(0f, 0.01f, 0f), 0.5f, 0.02f, Vector3.zero, 16);
            b.Slab("straw", Straw, V(0f, 0.02f, 0f), V(0.8f, 0.03f, 0.8f), Vector3.zero);
            return;
        }
        const float hx = 0.45f, hz = 0.35f, front = 0.75f, back = 0.55f;
        b.Box("floor", Wood, V(-hx, 0.08f, -hz), V(hx, 0.11f, hz));
        b.Legs("foot", Wood, hx - 0.06f, hz - 0.06f, 0.08f, 0.06f, 0f);
        b.Box("side", Wood, V(-hx, 0.11f, -hz), V(-hx + 0.025f, front, hz));
        if (v == 2)
        {
            b.Box("side", Wood, V(hx - 0.025f, 0.11f, -hz), V(hx, front, hz));
            b.Mend(m => m.Box("board", NewWood, V(hx, 0.3f, -0.15f), V(hx + 0.02f, 0.5f, 0.15f)));
        }
        else b.Box("side", Wood, V(hx - 0.025f, 0.11f, -hz), V(hx, front, hz));
        b.Box("back", Wood, V(-hx, 0.11f, hz - 0.025f), V(hx, back, hz));
        b.Box("front", Wood, V(-hx, 0.11f, -hz), V(-0.08f, front, -hz + 0.025f));
        b.Box("front", Wood, V(0.12f, 0.11f, -hz), V(hx, front, -hz + 0.025f));
        b.Box("front", Wood, V(-0.08f, 0.4f, -hz), V(0.12f, front, -hz + 0.025f));
        float pitch = Mathf.Atan2(front - back, 2f * hz) * Mathf.Rad2Deg;
        for (int k = 0; k < 4; k++)
        {
            float x = -hx - 0.03f + k * (2f * hx + 0.06f) / 4f + (2f * hx + 0.06f) / 8f;
            float warp = v == 1 && k == 2 ? 6f : 0f;
            b.Slab("roof board", Wood, V(x, (front + back) * 0.5f + 0.02f + warp * 0.004f, 0f), V((2f * hx + 0.06f) / 4f - 0.006f, 0.025f, 2f * hz + 0.1f), V(-pitch, 0f, warp));
        }
        if (v == 2) b.Mend(m => m.Ball("weight stone", Stone, V(0.1f, (front + back) * 0.5f + 0.08f, 0f), V(0.16f, 0.1f, 0.13f)));
        b.Slab("ramp", Wood, V(0.02f, 0.07f, -hz - 0.24f), V(0.18f, 0.02f, 0.5f), V(-13f, 0f, 0f));
        if (v != 1)
            for (int k = 0; k < 4; k++)
                b.Slab("cleat", Wood, V(0.02f, 0.05f + k * 0.024f, -hz - 0.4f + k * 0.1f), V(0.16f, 0.015f, 0.015f), V(-13f, 0f, 0f), 0f);
    }

    static void Trough(ThingBuild b, int v)
    {
        var r = b.recipe;
        r.trodden = 0.9f;
        r.sink = 0.02f;
        const float half = 0.6f, rad = 0.2f;
        if (v == 3)
        {
            r.top = 0.4f;
            b.Box("bottom", Wood, V(-half, 0.08f, -0.17f), V(half, 0.11f, 0.17f));
            b.Slab("side", Wood, V(0f, 0.25f, -0.2f), V(2f * half, 0.3f, 0.03f), V(10f, 0f, 0f));
            b.Slab("side", Wood, V(0f, 0.25f, 0.2f), V(2f * half, 0.3f, 0.03f), V(-10f, 0f, 0f));
            b.Box("end", Wood, V(-half - 0.03f, 0.08f, -0.24f), V(-half, 0.4f, 0.24f));
            b.Box("end", Wood, V(half, 0.08f, -0.24f), V(half + 0.03f, 0.4f, 0.24f));
            b.Box("foot", Wood, V(-half + 0.05f, 0f, -0.22f), V(-half + 0.13f, 0.08f, 0.22f));
            b.Box("foot", Wood, V(half - 0.13f, 0f, -0.22f), V(half - 0.05f, 0.08f, 0.22f));
            return;
        }
        float lift = 0.07f;
        r.top = lift + 2f * rad;
        b.Box("chock", Wood, V(-half + 0.1f, 0f, -0.2f), V(-half + 0.2f, lift + 0.03f, 0.2f), 2f);
        b.Box("chock", Wood, V(half - 0.2f, 0f, -0.2f), V(half - 0.1f, lift + 0.03f, 0.2f), 2f);
        b.Round("log", Log, V(0f, lift + rad, 0f), V(2f * rad, 2f * half, 2f * rad), V(0f, 0f, 90f));
        b.Box("water", Clay, V(-half + 0.08f, lift + 2f * rad - 0.03f, -rad + 0.05f), V(half - 0.08f, lift + 2f * rad - 0.005f, rad - 0.05f));
        if (v == 1)
        {
            b.Slab("split", Log, V(half - 0.1f, lift + rad, -rad - 0.005f), V(0.2f, 0.25f, 0.01f), V(0f, 0f, 30f));
            b.Slab("mud", Earth, V(0.2f, 0.004f, -0.3f), V(1f, 0.008f, 0.5f), V(0f, 10f, 0f), 0f);
        }
        if (v == 2)
        {
            b.Mend(m => m.Box("board", NewWood, V(half, lift + 0.03f, -rad), V(half + 0.025f, lift + 2f * rad, rad)));
            b.Mend(m => m.Box("clay", Clay, V(half - 0.04f, lift + 0.1f, -rad - 0.01f), V(half, lift + 0.3f, -rad + 0.02f)));
        }
    }
}
