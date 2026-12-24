using UnityEngine;
using static ThingWood;

// The furniture kit's beds and what a house keeps its things in: box bed, cradle, chest, shelf and dresser, each in its four forms.
public static class ThingBedsAndChests
{
    const ThingStuff Straw = ThingStuff.Straw;

    public static void BoxBed(ThingBuild b, int v)
    {
        var r = b.recipe;
        r.rest = ThingRest.Backed;
        r.seat = Seat;
        const float hx = 0.95f, hz = 0.6f, high = ThingBody.Door, open = 0.62f, lintel = 1.4f;
        Planks(b, "back", Wood, V(-hx, 0f, hz - 0.03f), V(hx, high, hz), 5, 0);
        Planks(b, "end", Wood, V(-hx, 0f, -hz), V(-hx + 0.03f, high, hz - 0.03f), 3, 2);
        Planks(b, "end", Wood, V(hx - 0.03f, 0f, -hz), V(hx, high, hz - 0.03f), 3, 2, v == 2 ? 1 : -1);
        b.Box("roof", Wood, V(-hx - 0.02f, high, -hz - 0.02f), V(hx + 0.02f, high + 0.04f, hz + 0.01f));
        b.Box("front", Wood, V(-hx + 0.03f, lintel, -hz), V(hx - 0.03f, high, -hz + 0.03f));
        b.Box("front", Wood, V(-hx + 0.03f, 0f, -hz), V(-open, lintel, -hz + 0.03f));
        b.Box("front", Wood, V(open, 0f, -hz), V(hx - 0.03f, lintel, -hz + 0.03f));
        if (v == 1)
        {
            b.Box("edge board", Wood, V(-open, 0f, -hz), V(-0.25f, Seat, -hz + 0.04f));
            b.Box("edge board", Wood, V(-0.25f, 0f, -hz), V(0.25f, Seat - 0.03f, -hz + 0.04f));
            b.Box("edge board", Wood, V(0.25f, 0f, -hz), V(open, Seat, -hz + 0.04f));
        }
        else b.Box("edge board", Wood, V(-open, 0f, -hz), V(open, Seat, -hz + 0.04f));
        float tick = v == 1 ? 0.09f : 0.16f;
        b.Box("tick", Straw, V(-hx + 0.04f, Seat - tick, -hz + 0.05f), V(hx - 0.04f, Seat - 0.02f, hz - 0.04f));
        b.Slab("blanket", ThingStuff.Cloth, V(0.15f, Seat - 0.005f, 0.02f), V(1.3f, 0.03f, 1.05f), V(0f, 4f, 0f));
        b.Ball("bolster", Straw, V(-hx + 0.25f, Seat + 0.04f, 0.1f), V(0.3f, 0.14f, 0.8f));
        if (v == 3)
        {
            b.Box("runner", Wood, V(-hx + 0.03f, lintel - 0.05f, -hz - 0.05f), V(hx - 0.03f, lintel, -hz));
            b.Box("runner", Wood, V(-hx + 0.03f, Seat, -hz - 0.05f), V(hx - 0.03f, Seat + 0.04f, -hz));
            Planks(b, "slide board", Wood, V(-0.66f, Seat + 0.04f, -hz - 0.045f), V(-0.08f, lintel - 0.05f, -hz - 0.025f), 3, 0);
            Planks(b, "slide board", Wood, V(0.3f, Seat + 0.04f, -hz - 0.075f), V(0.88f, lintel - 0.05f, -hz - 0.055f), 3, 0);
            return;
        }
        b.Rod("curtain pole", Pole, V(-open - 0.05f, lintel - 0.04f, -hz - 0.03f), V(open + 0.05f, lintel - 0.04f, -hz - 0.03f), 0.03f);
        b.Box("curtain", ThingStuff.Cloth, V(-open + 0.02f, Seat + 0.08f, -hz - 0.04f), V(-0.06f, lintel - 0.05f, -hz - 0.025f));
        if (v == 2) b.Mend(m => m.Box("patch", ThingStuff.Cloth, V(-0.45f, 0.8f, -hz - 0.048f), V(-0.27f, 0.98f, -hz - 0.04f)));
    }

    public static void Cradle(ThingBuild b, int v)
    {
        var r = b.recipe;
        const float hx = 0.42f, hz = 0.22f, floor = 0.14f, rim = 0.5f;
        float rocker = v == 1 ? 38f : 52f;
        for (int s = -1; s <= 1; s += 2)
            b.Hoop("rocker", Wood, V(s * 0.33f, 0.64f, 0f), 0.62f, 0.04f, V(0f, 0f, 90f), 5, 180f - rocker * 0.5f, 180f + rocker * 0.5f);
        var stuff = v == 3 ? Withy : Wood;
        b.Box("bottom", stuff, V(-hx, floor - 0.03f, -hz), V(hx, floor, hz));
        for (int s = -1; s <= 1; s += 2)
            b.Rod("cross bar", Wood, V(s * 0.33f, floor - 0.06f, -hz - 0.03f), V(s * 0.33f, floor - 0.06f, hz + 0.03f), 0.04f);
        if (v == 2) b.Mend(m => m.Box("side", NewWood, V(-hx, floor, -hz), V(hx, rim - 0.06f, -hz + 0.025f)));
        else if (v == 1)
        {
            b.Box("side", stuff, V(-hx, floor, -hz), V(hx, 0.3f, -hz + 0.025f));
            b.Box("side", stuff, V(-hx, 0.31f, -hz), V(hx, rim - 0.06f, -hz + 0.025f));
        }
        else b.Box("side", stuff, V(-hx, floor, -hz), V(hx, rim - 0.06f, -hz + 0.025f));
        b.Box("side", stuff, V(-hx, floor, hz - 0.025f), V(hx, rim - 0.06f, hz));
        b.Box("foot", stuff, V(hx - 0.025f, floor, -hz), V(hx, rim - 0.04f, hz));
        const float hood = 0.22f, deep = 0.26f;
        b.Box("head", stuff, V(-hx, floor, -hz), V(-hx + 0.025f, rim + hood, hz));
        if (v == 2)
        {
            b.Hoop("hood hoop", Withy, V(-hx + 0.04f, rim - 0.03f, 0f), hz, 0.015f, V(0f, 0f, 90f), 6, -90f, 90f);
            b.Hoop("hood hoop", Withy, V(-hx + deep, rim - 0.03f, 0f), hz, 0.015f, V(0f, 0f, 90f), 6, -90f, 90f);
            for (int k = 0; k < 5; k++)
            {
                float a0 = (-90f + k * 36f) * Mathf.Deg2Rad, a1 = (-90f + (k + 1) * 36f) * Mathf.Deg2Rad;
                var p0 = V(-hx + 0.02f, rim - 0.03f + Mathf.Cos(a0) * (hz + 0.01f), Mathf.Sin(a0) * (hz + 0.01f));
                var p1 = V(-hx + 0.02f, rim - 0.03f + Mathf.Cos(a1) * (hz + 0.01f), Mathf.Sin(a1) * (hz + 0.01f));
                b.Mend(m => m.Lath("hood cloth", ThingStuff.Cloth, p0 + V(deep * 0.5f, 0f, 0f), p1 + V(deep * 0.5f, 0f, 0f), deep, 0.008f, (p0 + p1) * 0.5f - V(-hx + 0.02f, rim - 0.03f, 0f)));
            }
        }
        else
        {
            var cover = v == 3 ? Withy : Wood;
            b.Box("hood top", cover, V(-hx, rim + hood - 0.02f, -hz - 0.01f), V(-hx + deep, rim + hood, hz + 0.01f));
            b.Box("hood side", cover, V(-hx, rim - 0.06f, -hz - 0.01f), V(-hx + deep - 0.04f, rim + hood - 0.02f, -hz + 0.015f));
            b.Box("hood side", cover, V(-hx, rim - 0.06f, hz - 0.015f), V(-hx + deep - 0.04f, rim + hood - 0.02f, hz + 0.01f));
        }
        b.Box("tick", Straw, V(-hx + 0.03f, floor, -hz + 0.03f), V(hx - 0.03f, floor + 0.08f, hz - 0.03f));
        b.Slab("blanket", ThingStuff.Cloth, V(0.05f, floor + 0.09f, 0f), V(0.5f, 0.02f, 0.38f), Vector3.zero);
        r.top = rim;
    }

    public static void Chest(ThingBuild b, int v)
    {
        var r = b.recipe;
        r.rest = ThingRest.Stands;
        if (v == 3)
        {
            b.Round("log", Log, V(0f, 0.25f, 0f), V(0.5f, 0.9f, 0.5f), V(0f, 0f, 90f));
            b.Box("lid", Wood, V(-0.4f, 0.47f, -0.15f), V(0.4f, 0.53f, 0.15f));
            b.Box("chock", Wood, V(-0.4f, 0f, -0.3f), V(-0.3f, 0.06f, -0.2f));
            return;
        }
        const float hx = 0.45f, hz = 0.25f, high = 0.5f;
        float runner = v == 1 ? 0.03f : 0.05f;
        b.Box("runner", Wood, V(-hx + 0.04f, 0f, -hz + 0.02f), V(-hx + 0.1f, runner, hz - 0.02f));
        b.Box("runner", Wood, V(hx - 0.1f, 0f, -hz + 0.02f), V(hx - 0.04f, runner, hz - 0.02f));
        Planks(b, "front", Wood, V(-hx, runner, -hz), V(hx, high - 0.04f, -hz + 0.025f), 2, 1);
        Planks(b, "back", Wood, V(-hx, runner, hz - 0.025f), V(hx, high - 0.04f, hz), 2, 1);
        b.Box("end", Wood, V(-hx, runner, -hz), V(-hx + 0.025f, high - 0.04f, hz));
        b.Box("end", Wood, V(hx - 0.025f, runner, -hz), V(hx, high - 0.04f, hz));
        float lift = v == 1 ? 3f : 0f;
        b.Slab("lid", Wood, V(0f, high - 0.02f + lift * 0.004f, -0.01f), V(2f * hx + 0.03f, 0.04f, 2f * hz + 0.03f), V(-lift, 0f, 0f));
        if (v == 2)
        {
            b.Mend(m => m.Hoop("rope hinge", Rope, V(-0.25f, high - 0.04f, hz), 0.04f, 0.014f, V(0f, 0f, 90f), 8));
            b.Mend(m => m.Hoop("rope hinge", Rope, V(0.25f, high - 0.04f, hz), 0.04f, 0.014f, V(0f, 0f, 90f), 8));
            b.Mend(m => m.Box("cleat", NewWood, V(0.1f, 0.12f, -hz - 0.02f), V(0.16f, 0.4f, -hz)));
        }
        else
        {
            b.Box("strap", Iron, V(-0.28f, high - 0.01f, -hz), V(-0.24f, high + 0.005f, hz + 0.02f));
            b.Box("strap", Iron, V(0.24f, high - 0.01f, -hz), V(0.28f, high + 0.005f, hz + 0.02f));
        }
        b.Box("hasp", Iron, V(-0.025f, high - 0.12f, -hz - 0.012f), V(0.025f, high, -hz - 0.002f));
    }

    public static void Shelf(ThingBuild b, int v)
    {
        var r = b.recipe;
        r.rest = v == 3 ? ThingRest.Backed : ThingRest.Hangs;
        const float hx = 0.5f, back = 0.13f, front = -0.12f;
        if (v == 3)
        {
            b.Box("upright", Wood, V(-hx, 0f, front), V(-hx + 0.03f, 1.7f, back));
            b.Box("upright", Wood, V(hx - 0.03f, 0f, front), V(hx, 1.7f, back));
            foreach (float y in new[] { 0.35f, 0.85f, 1.3f, 1.7f })
                b.Box("board", Wood, V(-hx + 0.03f, y - 0.03f, front), V(hx - 0.03f, y, back - 0.01f));
            r.top = 0.85f;
            return;
        }
        float[] heights = { 1.2f, 1.6f };
        for (int k = 0; k < 2; k++)
        {
            float y = heights[k];
            if (v == 2 && k == 0)
            {
                b.Mend(m => m.Box("board", NewWood, V(-hx, y - 0.03f, front), V(hx, y, back - 0.005f)));
                b.Mend(m => m.Rod("sling", Rope, V(-hx + 0.04f, y - 0.03f, front + 0.02f), V(-hx + 0.04f, 2.1f, 0.02f), 0.014f));
                b.Mend(m => m.Rod("sling", Rope, V(hx - 0.04f, y - 0.03f, front + 0.02f), V(hx - 0.04f, 2.1f, 0.02f), 0.014f));
                continue;
            }
            float sag = v == 1 && k == 0 ? 4f : 0f;
            b.Slab("board", Wood, V(sag * 0.01f, y - 0.015f - sag * 0.006f, (front + back) * 0.5f), V(2f * hx, 0.03f, back - front - 0.005f), V(0f, 0f, -sag));
            for (int s = -1; s <= 1; s += 2)
            {
                if (v == 1 && k == 0 && s > 0)
                {
                    b.Rod("peg", Wood, V(s * (hx - 0.12f), y - 0.1f, back), V(s * (hx - 0.12f), y - 0.1f, front + 0.12f), 0.03f);
                    continue;
                }
                b.Rod("peg", Wood, V(s * (hx - 0.12f), y - 0.03f, back), V(s * (hx - 0.12f), y - 0.03f, front + 0.04f), 0.03f);
            }
        }
        r.top = heights[0];
    }

    public static void Dresser(ThingBuild b, int v)
    {
        var r = b.recipe;
        r.rest = ThingRest.Backed;
        r.top = TableTop;
        const float hx = 0.6f, back = 0.22f, front = -0.22f, rack = 0.02f, high = 1.85f;
        if (v == 3)
        {
            b.Box("crate", Wood, V(-hx, 0f, front + 0.02f), V(-hx + 0.4f, 0.7f, back));
            b.Box("crate", Wood, V(hx - 0.4f, 0f, front + 0.02f), V(hx, 0.7f, back));
            b.Box("board", Wood, V(-hx - 0.04f, 0.7f, front), V(hx + 0.04f, TableTop, back));
        }
        else
        {
            b.Box("plinth", Wood, V(-hx, 0f, front + 0.02f), V(hx, 0.08f, back));
            b.Box("side", Wood, V(-hx, 0.08f, front), V(-hx + 0.03f, TableTop - 0.04f, back));
            if (v == 2)
            {
                b.Box("side", Wood, V(hx - 0.03f, 0.08f, front), V(hx, TableTop - 0.04f, back));
                b.Mend(m => m.Box("cleat", NewWood, V(hx, 0.25f, -0.06f), V(hx + 0.02f, 0.6f, 0.02f)));
            }
            else b.Box("side", Wood, V(hx - 0.03f, 0.08f, front), V(hx, TableTop - 0.04f, back));
            b.Box("back", Wood, V(-hx, 0.08f, back - 0.02f), V(hx, TableTop - 0.04f, back));
            b.Box("top", Wood, V(-hx - 0.03f, TableTop - 0.04f, front - 0.02f), V(hx + 0.03f, TableTop, back));
            b.Box("stile", Wood, V(-0.03f, 0.08f, front), V(0.03f, TableTop - 0.04f, front + 0.03f));
            b.Box("door", Wood, V(-hx + 0.04f, 0.1f, front - 0.02f), V(-0.04f, TableTop - 0.07f, front));
            if (v == 2) b.Mend(m => m.Box("door", NewWood, V(0.04f, 0.1f, front - 0.02f), V(hx - 0.04f, TableTop - 0.07f, front)));
            else if (v != 1) b.Box("door", Wood, V(0.04f, 0.1f, front - 0.02f), V(hx - 0.04f, TableTop - 0.07f, front));
        }
        b.Box("rack side", Wood, V(-hx, TableTop, rack), V(-hx + 0.03f, high, back));
        b.Box("rack side", Wood, V(hx - 0.03f, TableTop, rack), V(hx, high, back));
        b.Box("rack back", Wood, V(-hx + 0.03f, TableTop, back - 0.015f), V(hx - 0.03f, high, back));
        b.Box("rack top", Wood, V(-hx - 0.03f, high, rack - 0.02f), V(hx + 0.03f, high + 0.03f, back));
        foreach (float y in new[] { 1.15f, 1.5f })
        {
            b.Box("rack shelf", Wood, V(-hx + 0.03f, y - 0.025f, rack), V(hx - 0.03f, y, back - 0.015f));
            b.Rod("plate rail", v == 1 ? Pole : Wood, V(-hx + 0.03f, y + 0.07f, rack + 0.015f), V(hx - 0.03f, y + 0.07f, rack + 0.015f), v == 1 ? 0.016f : 0.022f);
        }
    }
}
