using UnityEngine;
using static ThingWood;

// The furniture kit's tables and seats: table, bench, stool and chair, each in its four forms.
public static class ThingSeats
{
    public static void Table(ThingBuild b, int v)
    {
        var r = b.recipe;
        r.top = TableTop;
        r.sink = ThingBody.Sink;
        r.trodden = 0.6f;
        const float w = 0.6f, d = 0.35f, legX = 0.48f, legZ = 0.24f;
        if (v == 3)
        {
            for (int s = -1; s <= 1; s += 2)
            {
                float x = s * 0.45f, beam = TableTop - 0.04f;
                b.Box("trestle bar", Wood, V(x - 0.04f, beam - 0.07f, -0.33f), V(x + 0.04f, beam, 0.33f));
                b.Rod("trestle leg", Pole, V(x - 0.14f, 0f, -0.28f), V(x, beam - 0.06f, -0.2f), 0.045f);
                b.Rod("trestle leg", Pole, V(x + 0.14f, 0f, -0.28f), V(x, beam - 0.06f, -0.2f), 0.045f);
                b.Rod("trestle leg", Pole, V(x - 0.14f, 0f, 0.28f), V(x, beam - 0.06f, 0.2f), 0.045f);
                b.Rod("trestle leg", Pole, V(x + 0.14f, 0f, 0.28f), V(x, beam - 0.06f, 0.2f), 0.045f);
            }
            for (int k = 0; k < 3; k++)
                b.Box("top board", Wood, V(-0.78f, TableTop - 0.04f, -0.36f + k * 0.24f), V(0.8f, TableTop, -0.36f + k * 0.24f + 0.23f));
            return;
        }
        float thick = v == 1 ? 0.035f : 0.05f, gap = v == 1 ? 0.018f : 0.004f, broken = v == 1 ? 0.14f : 0f;
        b.Box("top plank", Wood, V(-w, TableTop - thick, -d), V(w - broken, TableTop, -gap * 0.5f));
        b.Box("top plank", Wood, V(-w, TableTop - thick, gap * 0.5f), V(w, TableTop, d));
        float under = TableTop - thick;
        if (v == 2)
        {
            b.Legs("leg", Wood, legX, legZ, under, 0.06f, 0.03f);
            r.parts.RemoveAt(r.parts.Count - 1);
            b.Mend(m => m.Rod("leg", NewWood, V(legX + 0.03f, 0f, legZ + 0.018f), V(legX, under, legZ), 0.065f));
            b.Mend(m => m.Box("cleat", NewWood, V(-0.05f, under - 0.03f, -0.3f), V(0.05f, under, 0.3f)));
        }
        else b.Legs("leg", Wood, legX, legZ, under, 0.06f, 0.03f, v == 1 ? 0.012f : 0f);
        b.Rod("stretcher", Pole, V(-legX - 0.015f, 0.2f, 0f), V(legX + 0.015f, 0.2f, 0f), 0.045f);
        b.Rod("stretcher", Pole, V(-legX - 0.02f, 0.2f, -legZ - 0.01f), V(-legX - 0.02f, 0.2f, legZ + 0.01f), 0.04f);
        b.Rod("stretcher", Pole, V(legX + 0.02f, 0.2f, -legZ - 0.01f), V(legX + 0.02f, 0.2f, legZ + 0.01f), 0.04f);
    }

    public static void Bench(ThingBuild b, int v)
    {
        var r = b.recipe;
        r.seat = Seat;
        r.sink = ThingBody.Sink;
        r.trodden = 0.5f;
        if (b.Wall) r.rest = ThingRest.Backed;
        const float half = 0.7f, d = 0.15f, thick = 0.06f;
        float under = Seat - thick;
        if (v == 3)
        {
            b.Drum("stump", Log, V(-0.48f, 0f, 0f), 0.28f, under);
            b.Drum("stump", Log, V(0.48f, 0f, 0f), 0.3f, under);
            b.Box("seat plank", Wood, V(-half, under, -d), V(half, Seat, d));
            return;
        }
        if (v == 1)
        {
            b.Box("seat slab", Wood, V(-half, under + 0.012f, -d), V(half, Seat - 0.004f, -0.006f));
            b.Box("seat slab", Wood, V(-half, under, 0.006f), V(half, Seat, d));
        }
        else b.Box("seat slab", Wood, V(-half, under, -d), V(half, Seat, d));
        for (int sx = -1; sx <= 1; sx += 2)
            for (int sz = -1; sz <= 1; sz += 2)
            {
                if (b.Wall && sz > 0) continue;
                float x = sx * 0.56f, z = sz * 0.07f;
                var foot = V(sx * 0.62f, 0f, sz * 0.13f);
                bool fresh = v == 2 && sx > 0 && sz < 0;
                if (fresh) b.Mend(m => m.Rod("leg", NewWood, foot, V(x, Seat + 0.008f, z), 0.055f));
                else b.Rod("leg", Wood, foot, V(x, Seat + 0.008f, z), 0.055f);
                if (v == 2 && sx < 0 && sz < 0) b.Mend(m => m.Hoop("lashing", Rope, V(x - 0.02f, 0.2f, z - 0.02f), 0.035f, 0.012f, Vector3.zero, 8));
            }
        if (b.Wall)
        {
            b.Box("wall rail", Wood, V(-half + 0.05f, under - 0.07f, d - 0.06f), V(half - 0.05f, under, d));
            for (int k = -1; k <= 1; k++)
                b.Box("wall peg", Wood, V(k * 0.5f - 0.025f, under - 0.12f, d - 0.05f), V(k * 0.5f + 0.025f, under - 0.07f, d));
        }
    }

    public static void Stool(ThingBuild b, int v)
    {
        var r = b.recipe;
        r.seat = Seat;
        r.sink = ThingBody.Sink;
        if (v == 3)
        {
            b.Drum("log end", Log, Vector3.zero, 0.34f, Seat);
            return;
        }
        float thick = 0.05f, under = Seat - thick;
        if (v == 1)
        {
            b.Box("seat", Wood, V(-0.16f, under, -0.15f), V(-0.004f, Seat - 0.006f, 0.15f));
            b.Box("seat", Wood, V(0.004f, under, -0.15f), V(0.16f, Seat, 0.15f));
        }
        else b.Drum("seat", Wood, V(0f, under, 0f), 0.33f, thick);
        if (v == 2) b.Mend(m => m.Hoop("binding", Twine, V(0f, Seat - 0.02f, 0f), 0.17f, 0.012f, Vector3.zero, 12));
        for (int k = 0; k < 3; k++)
        {
            float a = (90f + k * 120f) * Mathf.Deg2Rad;
            var top = V(Mathf.Cos(a) * 0.09f, Seat - 0.005f, Mathf.Sin(a) * 0.09f);
            var foot = V(Mathf.Cos(a) * 0.17f, v == 1 && k == 1 ? 0.015f : 0f, Mathf.Sin(a) * 0.17f);
            if (v == 2 && k == 2) b.Mend(m => m.Rod("leg", NewWood, foot, top, 0.045f));
            else b.Rod("leg", Wood, foot, top, 0.045f);
        }
    }

    public static void Chair(ThingBuild b, int v)
    {
        var r = b.recipe;
        r.seat = Seat;
        r.sink = ThingBody.Sink;
        const float hx = 0.2f, hz = 0.18f, back = 0.92f;
        if (v == 3)
        {
            for (int sx = -1; sx <= 1; sx += 2)
            {
                b.Rod("front post", Wood, V(sx * hx, 0f, -hz), V(sx * hx, Seat + 0.01f, -hz), 0.045f);
                b.Rod("back post", Wood, V(sx * hx, 0f, hz), V(sx * hx, back, hz + 0.06f), 0.045f);
                b.Rod("rail", Wood, V(sx * hx, Seat - 0.02f, -hz), V(sx * hx, Seat - 0.02f, hz + 0.02f), 0.035f);
                b.Rod("low rail", Wood, V(sx * hx, 0.15f, -hz), V(sx * hx, 0.15f, hz), 0.03f);
            }
            b.Rod("rail", Wood, V(-hx, Seat - 0.02f, -hz), V(hx, Seat - 0.02f, -hz), 0.035f);
            b.Rod("rail", Wood, V(-hx, Seat - 0.02f, hz + 0.02f), V(hx, Seat - 0.02f, hz + 0.02f), 0.035f);
            b.Box("seat weave", Rope, V(-hx + 0.02f, Seat - 0.025f, -hz + 0.02f), V(hx - 0.02f, Seat, hz));
            b.Rod("back slat", Wood, V(-hx, back - 0.1f, hz + 0.05f), V(hx, back - 0.1f, hz + 0.05f), 0.04f);
            b.Rod("back slat", Wood, V(-hx, back - 0.28f, hz + 0.035f), V(hx, back - 0.28f, hz + 0.035f), 0.035f);
            return;
        }
        float thick = 0.05f, under = Seat - thick;
        b.Box("seat", Wood, V(-0.21f, under, -0.2f), V(0.21f, Seat, 0.19f));
        bool newLeg = v == 2;
        for (int sx = -1; sx <= 1; sx += 2)
            for (int sz = -1; sz <= 1; sz += 2)
            {
                var top = V(sx * 0.15f, Seat - 0.004f, sz * 0.13f);
                var foot = V(sx * 0.2f, 0f, sz * 0.17f);
                b.Rod("leg", Wood, foot, top, 0.045f);
                if (newLeg && sx > 0 && sz < 0) b.Mend(m => m.Hoop("binding", Rope, V(sx * 0.17f, 0.22f, sz * 0.15f), 0.03f, 0.012f, Vector3.zero, 8));
            }
        float left = back, right = v == 1 ? 0.66f : back;
        b.Rod("back stick", Wood, V(-0.13f, Seat - 0.01f, 0.15f), V(-0.14f, left, 0.24f), 0.035f);
        b.Rod("back stick", Wood, V(0.13f, Seat - 0.01f, 0.15f), V(0.14f * right / back, right, 0.15f + 0.09f * (right - Seat) / (back - Seat)), 0.035f);
        if (v == 0) b.Rod("back rail", Wood, V(-0.19f, back - 0.04f, 0.235f), V(0.19f, back - 0.04f, 0.235f), 0.04f);
        if (v == 2)
        {
            b.Rod("back rail", Wood, V(-0.19f, back - 0.04f, 0.235f), V(0.19f, back - 0.04f, 0.235f), 0.04f);
            b.Mend(m => m.Hoop("lashing", Rope, V(-0.14f, back - 0.04f, 0.235f), 0.03f, 0.012f, V(0f, 0f, 90f), 8));
            b.Mend(m => m.Hoop("lashing", Rope, V(0.14f, back - 0.04f, 0.235f), 0.03f, 0.012f, V(0f, 0f, 90f), 8));
        }
    }
}
