// The raft on home's sand: how high she floats asked as before (forty cuts of the hull) and as kept, and her hull's own step in still water beside it.
using UnityEngine;

public static class RaftOnSand
{
    static HullWater Hull(BoatDesign d)
    {
        var (verts, tris) = HullPlan.Shell(d);
        var w = new HullWater { waterlineLength = d.WaterlineLength, dragMass = d.mass, planingDrag = d.planingDrag, speedWall = d.speedWall, slips = d.slips, slipsAcross = d.slipsAcross };
        w.Load(verts.ToArray(), tris.ToArray(), d.length);
        return w;
    }

    public static void Time(Timed timed)
    {
        var d = BoatDesign.Raft;
        var hull = Hull(d);
        timed.Row("the raft: how high she floats, asked anew (before)", 1, i => Timed.Kept = hull.Afloat(d.mass + i % 3 * 0.1f));
        timed.Row("the raft: how high she floats, kept", 1, i => Timed.Kept = hull.AfloatWithinAKilogram(d.mass + i % 3 * 0.1f));
    }
}
