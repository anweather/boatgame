using System.Collections.Generic;
using UnityEngine;

// The furniture kit's toys (C146): ball, hoop, spinning top, doll, toy boat, swing, kite and skittles, made by a parent's hands and sized for a child; a toy is the one thing that may be painted.
public static class ThingToys
{
    const ThingWear Sound = ThingWear.Sound, Worn = ThingWear.Worn, Mended = ThingWear.Mended, Joint = ThingWear.Joint, Missing = ThingWear.Missing;
    const ThingStuff Wood = ThingStuff.Wood, NewWood = ThingStuff.NewWood, Log = ThingStuff.Log, Pole = ThingStuff.Pole, Rope = ThingStuff.Rope, Twine = ThingStuff.Twine,
        Cloth = ThingStuff.Cloth, Straw = ThingStuff.Straw, Iron = ThingStuff.Iron, Withy = ThingStuff.Withy, Linen = ThingStuff.Linen;
    const int Red = 0, Blue = 1, Ochre = 2, Green = 3, Cream = 5;

    static Vector3 V(float x, float y, float z) => ThingBuild.V(x, y, z);

    public static void Into(Dictionary<ThingKind, ThingWay[]> ways)
    {
        ways[ThingKind.Ball] = ThingWay.Of(Ball,
            ("a ball of rags bound round with twine", Sound),
            ("flattened and frayed", Worn),
            ("bound again with new twine round a split", Mended),
            ("a whittled wooden ball, painted and chipped", Joint));
        ways[ThingKind.Hoop] = ThingWay.Of(Hoop,
            ("a hoop of bent ash leaning on its driving stick", Sound),
            ("its join sprung open, lying flat", Worn),
            ("its join lashed with twine", Mended),
            ("an old withy barrel hoop painted red", Joint));
        ways[ThingKind.SpinningTop] = ThingWay.Of(SpinningTop,
            ("a whittled peg top with painted rings, its whip beside it", Sound),
            ("its peg worn blunt, the paint gone", Worn),
            ("a new peg driven in, the whip's lash knotted", Mended),
            ("a flat spinner of a disc on a stick", Joint));
        ways[ThingKind.Doll] = ThingWay.Of(Doll,
            ("a rag doll of stuffed cloth, a painted face", Sound),
            ("an arm gone and the face rubbed off", Worn | Missing),
            ("a new arm sewn on in other cloth", Mended),
            ("a corn dolly of plaited straw", Joint));
        ways[ThingKind.ToyBoat] = ThingWay.Of(ToyBoat,
            ("a carved hull with a stick mast and a rag sail, a painted stripe", Sound),
            ("its mast snapped and its sail gone", Worn | Missing),
            ("its mast spliced with twine, a new rag sail", Mended),
            ("a slab of bark with a twig mast", Joint));
        ways[ThingKind.Swing] = ThingWay.Of(Swing,
            ("a plank seat on two ropes from an A-frame of poles", Sound),
            ("its seat worn smooth, the ground scuffed bare beneath", Worn),
            ("a frayed rope knotted short, a new seat", Mended),
            ("one rope and a stick seat from a pole across two forked posts", Joint));
        ways[ThingKind.Kite] = ThingWay.Of(Kite,
            ("two crossed sticks and painted cloth, a rag tail, its line wound on a stick", Sound),
            ("its cloth torn and a stick cracked", Worn),
            ("a patch of other cloth, the cracked stick splinted", Mended),
            ("a bow kite of bent withy", Joint));
        ways[ThingKind.Skittles] = ThingWay.Of(Skittles,
            ("nine whittled pins on a diamond and a wooden ball", Sound),
            ("pins chipped, some knocked down and scattered", Worn),
            ("a split pin bound with twine, a new pin pale among the old", Mended),
            ("five painted pins and a rag ball", Joint));
    }

    static void Ball(ThingBuild b, int v)
    {
        b.recipe.rest = ThingRest.Lies;
        if (v == 3)
        {
            b.Paint(Blue, p => p.Ball("ball", Wood, V(0f, 0.065f, 0f), V(0.13f, 0.13f, 0.13f)));
            b.Box("chip", Wood, V(0.03f, 0.11f, -0.04f), V(0.05f, 0.125f, -0.02f));
            return;
        }
        b.Laid(Vector3.zero, Vector3.zero, m => Rags(m, v));
    }

    static void Rags(ThingBuild b, int v)
    {
        const float d = 0.18f;
        float squash = v == 1 ? 0.7f : 1f;
        b.Ball("rags", Cloth, V(0f, d * squash * 0.5f, 0f), V(d * (v == 1 ? 1.15f : 1f), d * squash, d));
        b.Hoop("twine", Twine, V(0f, d * squash * 0.5f, 0f), d * 0.5f, 0.008f, V(90f, 0f, 0f), 12);
        b.Hoop("twine", Twine, V(0f, d * squash * 0.5f, 0f), d * 0.5f, 0.008f, V(90f, 90f, 0f), 12);
        if (v == 1) b.Ball("fray", Cloth, V(0.08f, 0.02f, 0.03f), V(0.07f, 0.02f, 0.05f));
        if (v == 2) b.Mend(m => m.Hoop("twine", Linen, V(0f, d * 0.5f, 0f), d * 0.505f, 0.008f, V(45f, 0f, 0f), 12));
    }

    static void Hoop(ThingBuild b, int v)
    {
        var r = b.recipe;
        const float rad = 0.3f;
        if (v == 1)
        {
            r.rest = ThingRest.Lies;
            b.Hoop("hoop", Wood, V(0f, 0.015f, 0f), rad, 0.025f, Vector3.zero, 16, 20f, 350f);
            b.Rod("stick", Wood, V(-0.4f, 0.012f, -0.35f), V(0.1f, 0.012f, -0.42f), 0.022f);
            return;
        }
        r.rest = ThingRest.Leans;
        if (v == 3) b.Paint(Red, p => p.Hoop("hoop", Withy, V(0f, rad + 0.015f, 0f), rad, 0.03f, V(-90f, 0f, 0f), 16));
        else b.Hoop("hoop", Wood, V(0f, rad + 0.0125f, 0f), rad, 0.025f, V(-90f, 0f, 0f), 16);
        if (v == 2) b.Mend(m => m.Hoop("lashing", Twine, V(rad, rad + 0.0125f, 0f), 0.022f, 0.008f, Vector3.zero, 8));
        b.Rod("stick", Wood, V(0.25f, 0f, -0.15f), V(0.05f, 0.5f, 0f), 0.022f);
    }

    static void SpinningTop(ThingBuild b, int v)
    {
        var r = b.recipe;
        r.rest = ThingRest.Lies;
        if (v == 3)
        {
            b.Laid(Vector3.zero, V(0f, 0f, 70f), m =>
            {
                m.Paint(Ochre, p => p.Drum("disc", Wood, V(0f, 0.04f, 0f), 0.1f, 0.012f));
                m.Rod("stick", Wood, V(0f, 0f, 0f), V(0f, 0.12f, 0f), 0.012f);
            });
            return;
        }
        b.Laid(Vector3.zero, V(0f, 0f, 72f), m =>
        {
            if (v == 2) m.Mend(n => n.Rod("peg", NewWood, V(0f, 0f, 0f), V(0f, 0.025f, 0f), 0.01f));
            else m.Rod("peg", Iron, V(0f, v == 1 ? 0.006f : 0f, 0f), V(0f, 0.025f, 0f), 0.008f);
            m.Drum("body", Wood, V(0f, 0.02f, 0f), 0.035f, 0.02f);
            m.Drum("body", Wood, V(0f, 0.04f, 0f), 0.06f, 0.02f);
            if (v == 1) m.Drum("body", Wood, V(0f, 0.06f, 0f), 0.07f, 0.015f);
            else m.Paint(Red, p => p.Drum("ring", Wood, V(0f, 0.06f, 0f), 0.072f, 0.015f));
            m.Drum("crown", Wood, V(0f, 0.075f, 0f), 0.05f, 0.012f);
        });
        b.Rod("whip stick", Wood, V(0.05f, 0.008f, -0.12f), V(0.3f, 0.008f, -0.2f), 0.014f);
        b.Rod("lash", Twine, V(0.05f, 0.004f, -0.12f), V(-0.12f, 0.004f, -0.05f), 0.005f);
        if (v == 2) b.Mend(m => m.Ball("knot", Twine, V(-0.03f, 0.006f, -0.09f), V(0.015f, 0.012f, 0.015f)));
    }

    static void Doll(ThingBuild b, int v)
    {
        b.recipe.rest = ThingRest.Lies;
        if (v == 3)
        {
            b.Ball("head", Straw, V(0f, 0.035f, -0.11f), V(0.06f, 0.06f, 0.07f));
            b.Round("body", Straw, V(0f, 0.03f, 0.03f), V(0.05f, 0.2f, 0.05f), V(90f, 0f, 0f));
            b.Slab("skirt", Straw, V(0f, 0.03f, 0.09f), V(0.1f, 0.03f, 0.1f), Vector3.zero);
            b.Hoop("tie", Twine, V(0f, 0.035f, -0.07f), 0.022f, 0.006f, V(90f, 0f, 0f), 6);
            b.Rod("arm", Straw, V(-0.07f, 0.03f, -0.04f), V(0.07f, 0.03f, -0.04f), 0.015f);
            return;
        }
        b.Ball("body", Cloth, V(0f, 0.04f, 0f), V(0.11f, 0.08f, 0.14f));
        b.Ball("head", Cloth, V(0f, 0.045f, -0.12f), V(0.08f, 0.08f, 0.085f));
        if (v != 1) b.Paint(Cream, p => p.Ball("face", Cloth, V(0f, 0.08f, -0.125f), V(0.05f, 0.01f, 0.05f)));
        b.Rod("leg", Cloth, V(-0.03f, 0.025f, 0.06f), V(-0.045f, 0.022f, 0.17f), 0.035f);
        b.Rod("leg", Cloth, V(0.03f, 0.025f, 0.06f), V(0.04f, 0.022f, 0.17f), 0.035f);
        b.Rod("arm", Cloth, V(-0.055f, 0.03f, -0.04f), V(-0.12f, 0.02f, 0.03f), 0.03f);
        if (v == 2) b.Mend(m => m.Rod("arm", Linen, V(0.055f, 0.03f, -0.04f), V(0.12f, 0.02f, 0.02f), 0.03f));
        else if (v == 0) b.Rod("arm", Cloth, V(0.055f, 0.03f, -0.04f), V(0.12f, 0.02f, 0.03f), 0.03f);
        else b.Ball("stuffing", Straw, V(0.06f, 0.04f, -0.04f), V(0.025f, 0.02f, 0.025f));
        b.Paint(Blue, p => p.Ball("shift", Cloth, V(0f, 0.045f, 0.03f), V(0.13f, 0.07f, 0.17f)));
    }

    static void ToyBoat(ThingBuild b, int v)
    {
        b.recipe.rest = ThingRest.Lies;
        if (v == 3)
        {
            b.Slab("bark", Log, V(0f, 0.01f, 0f), V(0.08f, 0.02f, 0.22f), Vector3.zero);
            b.Rod("twig", Wood, V(0f, 0.02f, -0.02f), V(0.005f, 0.14f, -0.02f), 0.006f);
            return;
        }
        b.Box("hull", Wood, V(-0.045f, 0f, -0.12f), V(0.045f, 0.06f, 0.14f));
        b.Ball("bow", Wood, V(0f, 0.03f, -0.13f), V(0.09f, 0.06f, 0.1f));
        b.Paint(v == 2 ? Green : Blue, p => p.Box("stripe", Wood, V(-0.047f, 0.04f, -0.12f), V(0.047f, 0.052f, 0.14f)));
        if (v == 1)
        {
            b.Rod("mast stump", Wood, V(0f, 0.06f, 0f), V(0f, 0.1f, 0f), 0.012f);
            return;
        }
        b.Rod("mast", Wood, V(0f, 0.06f, 0f), V(0f, 0.3f, 0f), 0.012f);
        if (v == 2)
        {
            b.Mend(m => m.Hoop("splice", Twine, V(0f, 0.12f, 0f), 0.01f, 0.005f, Vector3.zero, 6));
            b.Mend(m => m.Slab("sail", Linen, V(0f, 0.2f, 0.004f), V(0.12f, 0.15f, 0.004f), V(0f, 90f, 0f)));
        }
        else b.Slab("sail", Cloth, V(0f, 0.2f, 0.004f), V(0.12f, 0.15f, 0.004f), V(0f, 90f, 0f));
    }

    static void Swing(ThingBuild b, int v)
    {
        var r = b.recipe;
        r.seat = ThingBody.Seat;
        r.sink = ThingBody.Sink;
        r.trodden = v == 1 ? 1.2f : 0.9f;
        const float high = ThingBody.Reach + 0.2f, splay = 0.75f;
        if (v == 3)
        {
            for (int s = -1; s <= 1; s += 2)
            {
                b.Rod("forked post", Log, V(s * 0.7f, 0f, 0f), V(s * 0.7f, high - 0.1f, 0f), 0.12f);
                b.Rod("fork", Log, V(s * 0.7f, high - 0.15f, 0f), V(s * 0.66f, high + 0.05f, 0.06f), 0.06f);
            }
            b.Rod("cross pole", Pole, V(-0.85f, high, 0f), V(0.85f, high, 0f), 0.09f);
            b.Rod("rope", Rope, V(0f, high, 0f), V(0f, ThingBody.Seat + 0.02f, 0f), 0.02f);
            b.Rod("stick seat", Wood, V(-0.18f, ThingBody.Seat, 0f), V(0.18f, ThingBody.Seat, 0f), 0.045f);
            b.Ball("knot", Rope, V(0f, ThingBody.Seat - 0.02f, 0f), V(0.05f, 0.05f, 0.05f));
            return;
        }
        for (int s = -1; s <= 1; s += 2)
        {
            b.Rod("leg", Pole, V(s * 0.95f, 0f, -splay), V(s * 0.9f, high, 0f), 0.08f);
            b.Rod("leg", Pole, V(s * 0.95f, 0f, splay), V(s * 0.9f, high, 0f), 0.08f);
        }
        b.Rod("top bar", Pole, V(-1.05f, high + 0.02f, 0f), V(1.05f, high + 0.02f, 0f), 0.1f);
        float seatAt = ThingBody.Seat;
        for (int s = -1; s <= 1; s += 2)
        {
            if (v == 2 && s > 0)
            {
                b.Rod("rope", Rope, V(s * 0.22f, high, 0f), V(s * 0.22f, 1.2f, 0f), 0.02f);
                b.Mend(m => m.Ball("knot", Rope, V(s * 0.22f, 1.18f, 0f), V(0.05f, 0.06f, 0.05f)));
                b.Rod("rope", Rope, V(s * 0.22f, 1.16f, 0f), V(s * 0.22f, seatAt, 0f), 0.02f);
                continue;
            }
            b.Rod("rope", Rope, V(s * 0.22f, high, 0f), V(s * 0.22f, seatAt, 0f), 0.02f);
        }
        if (v == 2) b.Mend(m => m.Box("seat", NewWood, V(-0.26f, seatAt - 0.035f, -0.1f), V(0.26f, seatAt, 0.1f)));
        else b.Box("seat", Wood, V(-0.26f, seatAt - (v == 1 ? 0.025f : 0.035f), -0.1f), V(0.26f, seatAt, 0.1f));
    }

    static void Kite(ThingBuild b, int v)
    {
        b.recipe.rest = ThingRest.Lies;
        if (v == 3)
        {
            b.Hoop("bow", Withy, V(0f, 0.012f, 0.05f), 0.3f, 0.012f, Vector3.zero, 8, 200f, 340f);
            b.Rod("spine", Wood, V(0f, 0.012f, -0.3f), V(0f, 0.012f, 0.35f), 0.012f);
            b.Paint(Green, p => p.Slab("cloth", Cloth, V(0f, 0.016f, 0f), V(0.5f, 0.004f, 0.55f), V(0f, 45f, 0f)));
            return;
        }
        b.Rod("spine", Wood, V(0f, 0.012f, -0.4f), V(0f, 0.012f, 0.4f), 0.014f);
        if (v == 1)
        {
            b.Rod("spar", Wood, V(-0.28f, 0.03f, -0.18f), V(0f, 0.014f, -0.15f), 0.014f);
            b.Rod("spar", Wood, V(0f, 0.014f, -0.15f), V(0.28f, 0.012f, -0.15f), 0.014f);
        }
        else b.Rod("spar", Wood, V(-0.28f, 0.026f, -0.15f), V(0.28f, 0.026f, -0.15f), 0.014f);
        if (v == 2) b.Mend(m => m.Box("splint", NewWood, V(-0.12f, 0.03f, -0.16f), V(0.02f, 0.04f, -0.14f)));
        b.Paint(Red, p => p.Slab("cloth", Cloth, V(0f, 0.022f, -0.07f), V(0.4f, 0.004f, 0.4f), V(0f, 45f, 0f), 0f));
        if (v == 1) b.Slab("torn flap", Cloth, V(0.12f, 0.03f, 0.05f), V(0.12f, 0.004f, 0.1f), V(0f, 20f, 25f), 0f);
        if (v == 2) b.Mend(m => m.Paint(Ochre, p => p.Slab("patch", Cloth, V(0.08f, 0.026f, 0f), V(0.1f, 0.004f, 0.1f), V(0f, 10f, 0f), 0f)));
        for (int k = 0; k < 5; k++)
            b.Slab("tail rag", Cloth, V(0.03f * (k % 2), 0.006f, 0.45f + k * 0.12f), V(0.05f, 0.006f, 0.03f), V(0f, 30f * (k % 2), 0f));
        b.Rod("tail", Twine, V(0f, 0.004f, 0.4f), V(0f, 0.004f, 1f), 0.004f);
        b.Rod("winder", Wood, V(0.4f, 0.015f, -0.3f), V(0.55f, 0.015f, -0.3f), 0.02f);
        b.Round("line", Twine, V(0.475f, 0.015f, -0.3f), V(0.04f, 0.08f, 0.04f), V(0f, 0f, 90f));
        b.Rod("line", Twine, V(0.4f, 0.004f, -0.3f), V(0f, 0.004f, 0f), 0.003f);
    }

    static void Pin(ThingBuild b, Vector3 at, ThingStuff stuff, int dye = -1)
    {
        if (dye >= 0)
        {
            b.Paint(dye, p => Pin(p, at, stuff));
            return;
        }
        b.Drum("pin", stuff, at, 0.07f, 0.16f, 2f);
        b.Ball("pin head", stuff, at + V(0f, 0.2f, 0f), V(0.06f, 0.08f, 0.06f));
        b.Drum("pin neck", stuff, at + V(0f, 0.15f, 0f), 0.04f, 0.04f);
    }

    static void Skittles(ThingBuild b, int v)
    {
        var r = b.recipe;
        r.rest = ThingRest.Stands;
        r.trodden = 1.4f;
        const float step = 0.2f;
        int count = v == 3 ? 5 : 9;
        for (int k = 0; k < count; k++)
        {
            int i = v == 3 ? (k < 3 ? k - 1 : 0) : k % 3 - 1, j = v == 3 ? (k < 3 ? 0 : (k == 3 ? -1 : 1)) : k / 3 - 1;
            var at = Quaternion.Euler(0f, 45f, 0f) * V(i * step, 0f, j * step);
            if (v == 1 && (k == 0 || k == 4 || k == 5))
            {
                var fallen = at + V(0.1f * (k - 3), 0f, -0.15f);
                b.Laid(fallen, V(0f, k * 50f, 90f), m => Pin(m, Vector3.zero, Wood));
                continue;
            }
            if (v == 2 && k == 7)
            {
                b.Mend(m => Pin(m, at, NewWood));
                continue;
            }
            Pin(b, at, Wood, v == 3 ? k % 4 : -1);
            if (v == 2 && k == 2) b.Mend(m => m.Hoop("binding", Twine, at + V(0f, 0.1f, 0f), 0.034f, 0.006f, Vector3.zero, 8));
        }
        if (v == 3) b.Ball("rag ball", Cloth, V(0f, 0.08f, -1f), V(0.16f, 0.16f, 0.16f));
        else b.Ball("ball", Wood, V(0.1f, 0.07f, -1.1f), V(0.14f, 0.14f, 0.14f));
    }
}
