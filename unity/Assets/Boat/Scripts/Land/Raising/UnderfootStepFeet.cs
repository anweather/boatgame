using System.Threading.Tasks;
using UnityEngine;

// What stands in the ground near the eye, handed to the ground and its grass (676): FootMap's square round the eye, laid on a worker each time the eye has walked FootMap.MovedBy, taken in one frame as one picture of a megabyte, and the island's grass told to lay its own map again. One island holds it at a time, the one the eye is over; low detail has none.
public sealed partial class UnderfootStep
{
    public sealed partial class Made
    {
        public Task<FootMap.Laid> footing;
        public Vector2 footingAt, footedAt;
        public bool footed;
    }

    sealed class FeetHeld
    {
        public Made of;
        public Texture2D map;
    }

    static void Feet(RaisedIsland island, Made g, Vector3 eye, bool shows)
    {
        if (g.feet == null) return;
        var origin = island.root.transform.position;
        var here = new Vector2(eye.x - origin.x, eye.z - origin.z);
        float edge = island.plan.half;
        var held = island.owner.Kept<FeetHeld>();
        if (!shows || Mathf.Abs(here.x) > edge || Mathf.Abs(here.y) > edge || eye.y - origin.y > GrassPlan.HighestEye)
        {
            if (held.of == g && !shows) FeetGone(island, g);
            return;
        }
        if (g.footing is { IsCompleted: true }) Footed(island, g, held);
        else if (g.footing == null && (!g.footed || held.of != g || (here - g.footedAt).sqrMagnitude > FootMap.MovedBy * FootMap.MovedBy))
        {
            g.footingAt = here;
            g.footing = LaidRound(g.feet, here);
        }
    }

    static Task<FootMap.Laid> LaidRound(FootMap feet, Vector2 at) => LowWork.Run(() => feet.Round(at));

    static void Footed(RaisedIsland island, Made g, FeetHeld held)
    {
        using var cost = Cost.Of("UnderfootStep.Footed");
        var laid = g.footing.Result;
        g.footing = null;
        (g.footed, g.footedAt) = (true, g.footingAt);
        held.of = g;
        held.map = FeetShown.Hand(held.map, laid);
        island.Of<GrassStep.Made>().grass?.GrowsAnew();
    }

    static void FeetGone(RaisedIsland island, Made g)
    {
        g.footing?.Wait();
        (g.footing, g.footed) = (null, false);
        if (island.owner == null || island.owner.Kept<FeetHeld>() is not { } held || held.of != g) return;
        held.of = null;
        FeetShown.None();
        RaisedIsland.Destroy(held.map);
        held.map = null;
    }
}
