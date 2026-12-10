using System.Collections.Generic;
using UnityEngine;

// The furniture kit's furniture (C146): table, bench, stool, chair, box bed, cradle, chest, shelf, dresser, hearth, pot, kettle, loom and spinning wheel, each split, sawn, lashed or bent by hand to the body's sizes, in four variations.
public static class ThingFurniture
{
    const ThingWear Sound = ThingWear.Sound, Worn = ThingWear.Worn, Mended = ThingWear.Mended, Joint = ThingWear.Joint, Missing = ThingWear.Missing;
    const ThingStuff Wood = ThingStuff.Wood, NewWood = ThingStuff.NewWood, Log = ThingStuff.Log, Pole = ThingStuff.Pole, Rope = ThingStuff.Rope, Twine = ThingStuff.Twine,
        Cloth = ThingStuff.Cloth, Straw = ThingStuff.Straw, Clay = ThingStuff.Clay, Stone = ThingStuff.Stone, Iron = ThingStuff.Iron, Linen = ThingStuff.Linen, Withy = ThingStuff.Withy, Earth = ThingStuff.Earth;
    const float Seat = ThingBody.Seat, TableTop = ThingBody.Table;

    static Vector3 V(float x, float y, float z) => ThingBuild.V(x, y, z);

    public static void Into(Dictionary<ThingKind, ThingWay[]> ways)
    {
        ways[ThingKind.Table] = ThingWay.Of(Table,
            ("two split planks on four staked legs, a stretcher pegged between", Sound),
            ("its top scrubbed thin and split along the grain, a leg worn short so it rocks", Worn),
            ("a new leg pegged in, a cleat across the split underneath", Mended),
            ("boards laid on a pair of trestles, lifted off when not wanted", Joint));
        ways[ThingKind.Bench] = ThingWay.Of(Bench,
            ("a slab on four staked legs through its ends", Sound),
            ("dished by sitting and split along its grain", Worn),
            ("a split leg bound in rope, one leg new wood", Mended),
            ("a plank laid on two log stumps", Joint));
        ways[ThingKind.Stool] = ThingWay.Of(Stool,
            ("a round of split log on three staked legs", Sound),
            ("its seat worn hollow and cracked, one leg worn short", Worn),
            ("a new leg wedged in, the cracked seat bound with twine", Mended),
            ("a sawn log end stood on end", Joint));
        ways[ThingKind.Chair] = ThingWay.Of(Chair,
            ("a stick chair: a slab seat, four staked legs, two back sticks and a rail", Sound),
            ("its back rail gone and one stick snapped short", Worn | Missing),
            ("the back rail lashed on with rope, a cracked leg bound", Mended),
            ("four posts and rails, a seat of woven rope", Joint));
        ways[ThingKind.BoxBed] = ThingWay.Of(BoxBed,
            ("a plank cupboard bed, a straw tick and a blanket, a curtain across half its front", Sound),
            ("its edge board worn hollow where it is climbed into, the tick flattened", Worn),
            ("a new plank let into its end, the curtain patched", Mended),
            ("two sliding boards on a runner instead of a curtain", Joint));
        ways[ThingKind.Cradle] = ThingWay.Of(Cradle,
            ("a plank box on two rockers, a hood at its head", Sound),
            ("its rockers worn flat and a side board cracked", Worn),
            ("a new side board, the hood a cloth tied over hoops", Mended),
            ("a wicker basket on rockers", Joint));
        ways[ThingKind.Chest] = ThingWay.Of(Chest,
            ("a plank box on two runners, its lid on iron straps, a hasp", Sound),
            ("its lid warped and standing open a finger, its runners worn thin", Worn),
            ("a broken hinge replaced by rope loops, a split board cleated", Mended),
            ("a hollowed log with a slab lid", Joint));
        ways[ThingKind.Shelf] = ThingWay.Of(Shelf,
            ("two boards on pegs driven into the wall", Sound),
            ("the lower board sagging off a loose peg", Worn),
            ("a split board slung in rope from the beam", Mended),
            ("boards between two standing planks", Joint));
        ways[ThingKind.Dresser] = ThingWay.Of(Dresser,
            ("a plank cupboard to table height, a rack of two shelves above", Sound),
            ("one cupboard door gone, the rack's rail worn by the plates", Worn | Missing),
            ("a new door of fresh boards, a cracked side cleated", Mended),
            ("a board on two upturned crates, a rack pegged to the wall above", Joint));
        ways[ThingKind.Hearth] = ThingWay.Of(Hearth,
            ("a hearthstone in a kerb of field stones, a fireback, the fire laid", Sound),
            ("the hearthstone cracked across, a kerb stone shifted and the fireback sooted", Worn),
            ("the cracked fireback daubed with clay, a new kerb stone", Mended),
            ("a raised hearth with a crane and a hood of wattle and clay", Joint));
        ways[ThingKind.Pot] = ThingWay.Of(Pot,
            ("an iron pot on three short feet, a bail handle", Sound),
            ("its rim chipped and the bail handle lost", Worn | Missing),
            ("a hole stopped with a riveted plate, the bail tied on with rope", Mended),
            ("a clay pot with two lug handles", Joint));
        ways[ThingKind.Kettle] = ThingWay.Of(Kettle,
            ("an iron kettle with a spout, a lid and a hooped handle", Sound),
            ("dented, its lid's knob gone", Worn | Missing),
            ("a handle of bent withy for the burnt-off iron one", Mended),
            ("a clay jug with a lip, set in the embers", Joint));
        ways[ThingKind.Loom] = ThingWay.Of(Loom,
            ("a warp-weighted loom leaning on the wall, its weights of fired clay", Sound),
            ("its weights chipped and odd, cloth woven and rolled on the beam", Worn),
            ("a split upright bound in rope, a stone hung for a lost weight", Mended),
            ("a low frame loom on four legs, woven sitting", Joint));
        ways[ThingKind.SpinningWheel] = ThingWay.Of(SpinningWheel,
            ("a wheel of a bent rim and spokes on a sloping bench of staked legs, a distaff of flax", Sound),
            ("two spokes gone, the treadle worn thin", Worn | Missing),
            ("a cracked rim bound with twine, a new spoke", Mended),
            ("a great wheel turned by hand, spun standing", Joint));
    }

    static void Planks(ThingBuild b, string name, ThingStuff stuff, Vector3 lo, Vector3 hi, int count, int axis, int newAt = -1)
    {
        for (int k = 0; k < count; k++)
        {
            float t0 = (float)k / count, t1 = (k + 1f) / count;
            var a = lo;
            var z = hi;
            a[axis] = Mathf.Lerp(lo[axis], hi[axis], t0) + 0.003f;
            z[axis] = Mathf.Lerp(lo[axis], hi[axis], t1) - 0.003f;
            if (k == newAt) b.Mend(m => m.Box(name, NewWood, a, z));
            else b.Box(name, stuff, a, z);
        }
    }

    static void Table(ThingBuild b, int v)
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

    static void Bench(ThingBuild b, int v)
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

    static void Stool(ThingBuild b, int v)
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

    static void Chair(ThingBuild b, int v)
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

    static void BoxBed(ThingBuild b, int v)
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
        b.Slab("blanket", Cloth, V(0.15f, Seat - 0.005f, 0.02f), V(1.3f, 0.03f, 1.05f), V(0f, 4f, 0f));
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
        b.Box("curtain", Cloth, V(-open + 0.02f, Seat + 0.08f, -hz - 0.04f), V(-0.06f, lintel - 0.05f, -hz - 0.025f));
        if (v == 2) b.Mend(m => m.Box("patch", Cloth, V(-0.45f, 0.8f, -hz - 0.048f), V(-0.27f, 0.98f, -hz - 0.04f)));
    }

    static void Cradle(ThingBuild b, int v)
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
                b.Mend(m => m.Lath("hood cloth", Cloth, p0 + V(deep * 0.5f, 0f, 0f), p1 + V(deep * 0.5f, 0f, 0f), deep, 0.008f, (p0 + p1) * 0.5f - V(-hx + 0.02f, rim - 0.03f, 0f)));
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
        b.Slab("blanket", Cloth, V(0.05f, floor + 0.09f, 0f), V(0.5f, 0.02f, 0.38f), Vector3.zero);
        r.top = rim;
    }

    static void Chest(ThingBuild b, int v)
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

    static void Shelf(ThingBuild b, int v)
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

    static void Dresser(ThingBuild b, int v)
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

    static void Hearth(ThingBuild b, int v)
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

    static void Pot(ThingBuild b, int v)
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

    static void Kettle(ThingBuild b, int v)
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

    static void Loom(ThingBuild b, int v)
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
            b.Box("cloth", Cloth, V(-0.35f, TableTop - 0.03f, -0.3f), V(0.35f, TableTop - 0.02f, -0.05f));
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
        if (v == 1) b.Rod("woven cloth", Cloth, V(-0.6f, beam, foot + lean), V(0.6f, beam, foot + lean), roll + 0.03f);
        b.Rod("shed rod", Pole, V(-0.68f, 0.95f, foot + lean * 0.5f + 0.06f), V(0.68f, 0.95f, foot + lean * 0.5f + 0.06f), 0.035f);
        b.Rod("heddle rod", Pole, V(-0.75f, 1.2f, foot + lean * 0.63f - 0.08f), V(0.75f, 1.2f, foot + lean * 0.63f - 0.08f), 0.03f);
        b.Slab("warp", Cloth, V(0f, (beam + 0.35f) * 0.5f, foot + lean * 0.6f), V(1.2f, beam - 0.35f, 0.008f), V(-Mathf.Atan2(lean, beam) * Mathf.Rad2Deg * 0.9f, 0f, 0f), 0f);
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

    static void SpinningWheel(ThingBuild b, int v)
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
