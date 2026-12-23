// The crew's own boat as boxes an eye's line can meet, in the boat's frame (x to starboard, y up from the water, z to the bow): the raft by BoatDesign.Raft's numbers (4 by 2.4 m of logs, the mast 1.4 m forward, a square sail of 12 m2 standing 1.9 m up at its middle, the steering oar) and the ship by ShipPlan's (28 by 7 m, her decks, rails, wheel deck, forecastle, two masts 6 m apart, each with a square sail 7 m wide and 8 m tall from SailFoot up, which is this study's guess of her cloth). A sail is a flat board turned with the wind; rowed, the raft's is a roll on its yard.
using System.Collections.Generic;
using UnityEngine;

public sealed class BoatSeen
{
    public struct Box
    {
        public Vector3 middle, half;
        public float turn;
        public Thing thing;
    }

    public readonly List<Box> boxes = new();
    public Vector3 helm;
    public readonly Vector3[] places;

    BoatSeen(Vector3 helm, params Vector3[] places)
    {
        this.helm = helm;
        this.places = places;
    }

    void Put(Thing thing, float x, float y, float z, float hx, float hy, float hz, float turn = 0f) => boxes.Add(new Box { thing = thing, middle = new Vector3(x, y, z), half = new Vector3(hx, hy, hz), turn = turn });

    public static BoatSeen Raft(float yard, bool sails)
    {
        const float Deck = 0.25f;
        var b = new BoatSeen(new Vector3(0.35f, Deck, -1.55f), new Vector3(-0.7f, Deck, 0.1f), new Vector3(0.7f, Deck, 0.5f), new Vector3(-0.2f, Deck, 1.7f));
        b.Put(Thing.RaftDeck, 0f, Deck - 0.2f, 0f, 1.2f, 0.2f, 2f);
        b.Put(Thing.RaftDeck, 0f, 2f, 1.4f, 0.08f, 2f, 0.08f);
        if (sails) b.Put(Thing.RaftSail, 0f, 2.15f, 1.45f, 2f, 1.5f, 0.03f, yard);
        else b.Put(Thing.RaftSail, 0f, 3.6f, 1.45f, 2f, 0.16f, 0.16f, yard);
        b.Put(Thing.RaftOar, 0.05f, 0.75f, -2.1f, 0.05f, 0.05f, 1.3f);
        b.Put(Thing.RaftDeck, -0.8f, Deck + 0.2f, -0.6f, 0.3f, 0.2f, 0.3f);
        return b;
    }

    public static BoatSeen Ship(float yard)
    {
        float water = -ShipPlan.Waterline, main = water + ShipPlan.MainDeck, wheel = water + ShipPlan.WheelDeck, fore = water + ShipPlan.ForeDeck;
        var b = new BoatSeen(new Vector3(0f, wheel, ShipPlan.WheelAt - ShipPlan.HelmBehind), new Vector3(1.8f, main, -3f), new Vector3(-2f, main, 3.5f), new Vector3(1f, fore, 10.5f));
        b.Put(Thing.ShipDeck, 0f, main - 0.6f, 0f, 3.4f, 0.6f, 9f);
        b.Put(Thing.ShipDeck, 0f, (wheel + main) * 0.5f, (ShipPlan.Stern + ShipPlan.Break) * 0.5f, 3f, (wheel - main) * 0.5f, (ShipPlan.Break - ShipPlan.Stern) * 0.5f);
        b.Put(Thing.ShipDeck, 0f, (fore + main) * 0.5f, 10.8f, 2.4f, (fore - main) * 0.5f, 2.4f);
        foreach (float side in new[] { -3.45f, 3.45f }) b.Put(Thing.ShipDeck, side, main + 0.45f, 0f, 0.07f, 0.5f, 8.8f);
        foreach (float side in new[] { -3f, 3f }) b.Put(Thing.ShipDeck, side, wheel + 0.8f, -11.2f, 0.06f, 0.08f, 2.6f);
        b.Put(Thing.ShipDeck, 0f, wheel + 0.8f, ShipPlan.Break, 3f, 0.08f, 0.06f);
        b.Put(Thing.ShipDeck, 0f, wheel + ShipPlan.WheelAxle, ShipPlan.WheelAt, 0.4f, 0.4f, 0.06f);
        foreach (float at in new[] { ShipPlan.MastForward - ShipPlan.MastSpread * 0.5f, ShipPlan.MastForward + ShipPlan.MastSpread * 0.5f })
        {
            b.Put(Thing.ShipSails, 0f, main + 6.5f, at, 0.22f, 6.5f, 0.22f);
            b.Put(Thing.ShipSails, 0f, main + ShipPlan.SailFoot + 4f, at + 0.3f, 3.5f, 4f, 0.04f, yard);
        }
        return b;
    }

    public float Meets(Vector3 eye, Vector3 way, out Thing thing)
    {
        float nearest = float.PositiveInfinity;
        thing = Thing.Sea;
        foreach (var b in boxes)
        {
            Vector3 p = eye - b.middle, d = way;
            if (b.turn != 0f)
            {
                float c = Mathf.Cos(b.turn), s = Mathf.Sin(b.turn);
                p = new Vector3(p.x * c - p.z * s, p.y, p.x * s + p.z * c);
                d = new Vector3(d.x * c - d.z * s, d.y, d.x * s + d.z * c);
            }
            float t0 = 0.05f, t1 = nearest;
            if (!Slab(p.x, d.x, b.half.x, ref t0, ref t1) || !Slab(p.y, d.y, b.half.y, ref t0, ref t1) || !Slab(p.z, d.z, b.half.z, ref t0, ref t1)) continue;
            nearest = t0;
            thing = b.thing;
        }
        return nearest;
    }

    static bool Slab(float p, float d, float half, ref float t0, ref float t1)
    {
        if (Mathf.Abs(d) < 1e-6f) return Mathf.Abs(p) <= half;
        float a = (-half - p) / d, b = (half - p) / d;
        if (a > b) (a, b) = (b, a);
        t0 = Mathf.Max(t0, a);
        t1 = Mathf.Min(t1, b);
        return t0 <= t1;
    }
}
