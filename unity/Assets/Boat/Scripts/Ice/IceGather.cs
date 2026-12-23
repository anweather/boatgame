using System.Collections.Generic;
using UnityEngine;

// Ice gathered by hand (W24, D57, D7: no button, what a hand holds decides): a lump of brash small enough is lifted whole with bare hands; a block is broken off a drifting piece, or cut clean from the ice wall's face, by blows with what is held, a point (a harpoon, a spear) in half the blows of a blunt thing (an oar, a stone). A drifting piece gives a quarter of its ice in blocks, rounded and a little short; when it has given them it breaks up as one a meteor struck does (IceBreaks.Shatter), so every peer and the save already know it. The face gives a clean whole block and never runs out, and gives it soonest where the wall is calving, cracked before a fall or fresh after one: the cracks and the trickles are the warning (IceCalving), and nothing is cut while the slab falls.
public static class IceGather
{
    public enum Tool { BareHands, Blunt, Point }

    public const float Reach = 2f, HandMost = 30f, Bulk = 0.55f, Given = 0.25f, DriftShare = 0.85f, DriftRounded = 0.02f, Beside = 5f;
    public const int DriftBlows = 6, FaceBlows = 4, LooseBlows = 2, BluntTimes = 2;

    public readonly struct FaceSeen
    {
        public readonly bool Reached, Loosened;
        public readonly IceCalving.Stage Stage;

        public FaceSeen(bool reached, bool loosened, IceCalving.Stage stage)
        {
            Reached = reached;
            Loosened = loosened;
            Stage = stage;
        }

        public bool Cut => Reached && Stage != IceCalving.Stage.Falling;
    }

    public static float MassOf(in IceDrift.Piece p) => Bulk * Mathf.PI * 0.25f * p.size * p.size * (p.top + p.sunk) * IceMelt.Density;

    public static bool Lifted(in IceDrift.Piece p) => p.kind == IceDrift.Kind.Brash && MassOf(p) <= HandMost;

    public static int BlocksIn(in IceDrift.Piece p) => Lifted(p) ? 1 : Mathf.Max(1, Mathf.FloorToInt(Given * MassOf(p) / IceLump.HandMass));

    public static bool Reaches(in IceDrift.Piece p, Vector2 hand, double world) =>
        IceBreaks.Afloat(p) && World.Distance(hand, new Vector2(IceDrift.XAt(p.u, world), p.z)) <= p.size * 0.5f + Reach;

    public static int Blows(in IceDrift.Piece p, Tool tool) => Lifted(p) ? 0 : With(DriftBlows, tool);

    public static int Blows(in FaceSeen face, Tool tool) => face.Cut ? With(face.Loosened ? LooseBlows : FaceBlows, tool) : -1;

    static int With(int blows, Tool tool) => tool == Tool.Point ? blows : tool == Tool.Blunt ? blows * BluntTimes : -1;

    public static IceLump FromDrift(in IceDrift.Piece p) => IceLump.OfMass(Lifted(p) ? MassOf(p) : IceLump.HandMass * DriftShare, DriftRounded);

    public static IceLump FromFace() => new IceLump(IceBody.Block(IceLump.HandSide));

    public static FaceSeen FaceAt(int seed, Vector2 hand, double world, IReadOnlyList<IceBreaks.Bite> active)
    {
        float off = IceBreaks.Face(seed, hand.x, world, active) - hand.y;
        if (off > Reach) return new FaceSeen(false, false, IceCalving.Stage.Quiet);
        var stage = IceCalving.Stage.Quiet;
        var near = new List<IceCalving.Calving>();
        IceCalving.Near(seed, hand.x, IceCalving.Stretch, world, world, near);
        foreach (var c in near)
        {
            if (Mathf.Abs(World.Toward(c.x, hand.x)) > c.width * 0.5f + Beside) continue;
            var now = IceCalving.StageAt(c, world, IceCalving.FallsFor(c.low * IceWall.Height(seed, c.x)));
            if (now == IceCalving.Stage.Falling || stage == IceCalving.Stage.Quiet) stage = now;
        }
        return new FaceSeen(true, stage != IceCalving.Stage.Quiet || Fresh(hand.x, world, active), stage);
    }

    static bool Fresh(float x, double world, IReadOnlyList<IceBreaks.Bite> active)
    {
        if (active == null) return false;
        for (int i = 0; i < active.Count; i++)
            if (Mathf.Abs(World.Toward(active[i].x, x)) <= active[i].width * 0.5f && IceBreaks.DepthAt(active[i], world) > 0f) return true;
        return false;
    }
}
