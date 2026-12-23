// What stands by and in the streams (experiment #1151): the trees, plants and rocks whose ground the stepped streams' banks take away and how far each is left hanging once set down again, the forest stream's stones against its water, today's and the stepped, and the palms that stand in home's streams today.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class Standing
{
    public const float Hangs = 0.1f, Out = 0.05f, StreamReach = 1.4f;

    public sealed class Counted
    {
        public int stones, outWas, outNow, drowned, risen, hangingWas, hanging, calmWas, calmNow, palmsInWater, hung;
        public float hungMost;
    }

    public static RaisedIsland Laid(string which, IslandPlan plan, int seed, bool stepped)
    {
        var island = Program.Raised(plan, seed, stepped);
        var trees = plan.tall != null ? ForestTrees.Place(plan) : GrownForest.Place(plan, island.heights, island.n, island.step);
        foreach (var t in trees) if (!ForestTrees.Low(t.kind)) island.standing.Add(new Vector2(t.foot.x, t.foot.z));
        if (plan.tall == null) new PalmsStep().Make(island);
        new RocksStep().Make(island);
        new PlantsStep().Make(island);
        new PathStonesStep().Make(island);
        SteppedStreams.On = stepped;
        new SteppedStreamsStep().Make(island);
        SteppedStreams.On = false;
        return island;
    }

    public static Counted Count(string which, int seed)
    {
        var plan = Program.Island(which, seed);
        var was = Laid(which, plan, seed, false);
        var now = Laid(which, plan, seed, true);
        var c = new Counted();
        var a = new Water(was);
        var b = new Water(now);
        var ra = was.Of<RocksStep.Made>().rocks;
        var rb = now.Of<RocksStep.Made>().rocks;
        for (int k = 0; k < ra.rocks.Count; k++)
        {
            var r = ra.rocks[k];
            var at = plan.centre + new Vector2(r.at.x, r.at.z);
            if (r.kind != IslandRocks.Kind.Stone || !On(a, at, out float waterWas, out _, out float whiteWas, out bool calmWas) || !On(b, plan.centre + new Vector2(rb.rocks[k].at.x, rb.rocks[k].at.z), out float waterNow, out float acrossNow, out float whiteNow, out bool calmNow)) continue;
            if (Mathf.Abs(acrossNow) > StreamReach) continue;
            c.stones++;
            float topWas = Top(ra, k) - waterWas, topNow = Top(rb, k) - waterNow;
            if (topWas > Out) c.outWas++;
            if (topNow > Out) c.outNow++;
            if (topWas > Out && topNow <= 0f) c.drowned++;
            if (topNow > topWas + 0.15f) c.risen++;
            if (Bottom(ra, k) > waterWas) c.hangingWas++;
            if (Bottom(rb, k) > waterNow) c.hanging++;
            if (topWas > Out && calmWas) c.calmWas++;
            if (topNow > Out && calmNow) c.calmNow++;
        }
        void Hung(IEnumerable<(Vector2 at, float foot)> things, IEnumerable<(Vector2 at, float foot)> before)
        {
            foreach (var (n, w) in things.Zip(before, (n, w) => (n, w)))
            {
                float under = SteppedStreams.Drawn(now.fine, n.at, WaterfallStep.Drawn(now, plan.centre + n.at)), underWas = WaterfallStep.Drawn(was, plan.centre + w.at);
                float hangs = n.foot - under - (w.foot - underWas);
                if (hangs <= Hangs || SteppedStreams.WaterAt(plan, plan.centre + n.at, false) != null) continue;
                c.hung++;
                c.hungMost = Mathf.Max(c.hungMost, hangs);
            }
        }
        Hung(rb.rocks.Select(r => (new Vector2(r.at.x, r.at.z), r.at.y)), ra.rocks.Select(r => (new Vector2(r.at.x, r.at.z), r.at.y)));
        var palms = was.Of<PalmsStep.Made>().palms;
        if (palms != null)
        {
            var dry = palms.Where(p => SteppedStreams.WaterAt(plan, plan.centre + p.Foot, true) == null).ToList();
            c.palmsInWater = palms.Count(p => On(a, plan.centre + p.Foot, out _, out float across, out _, out _) && Mathf.Abs(across) < FallsShape.StreamWide);
            Hung(now.Of<PalmsStep.Made>().palms.Select(p => (p.Foot, p.at.y)), dry.Select(p => (p.Foot, p.at.y)));
        }
        var inland = was.Of<PlantsStep.Made>().inland;
        if (inland != null) Hung(now.Of<PlantsStep.Made>().inland.Select(p => (p.Local, p.at.y)), inland.Select(p => (p.Local, p.at.y)));
        Hung(now.Of<PlantsStep.Made>().flora.Select(p => (p.Local, p.at.y)), was.Of<PlantsStep.Made>().flora.Select(p => (p.Local, p.at.y)));
        return c;
    }

    static bool On(Water w, Vector2 at, out float level, out float across, out float white, out bool calm)
    {
        float best = float.MaxValue;
        level = across = white = 0f;
        calm = false;
        for (int l = 0; l < w.lines.Count; l++)
            for (int i = 0; i < w.lines[l].Length; i++)
            {
                var h = w.lines[l][i];
                float d = (h.at - at).sqrMagnitude;
                if (d >= best) continue;
                best = d;
                level = h.y;
                white = h.white;
                across = Vector2.Dot(at - h.at, h.side);
                calm = w.calm.Any(c => c.line == l && i >= c.from && i <= c.to);
            }
        return best < 4f;
    }

    static float Top(IslandRocks.Made rocks, int k)
    {
        float top = float.MinValue;
        for (int v = rocks.rocks[k].first; v < rocks.rocks[k].first + rocks.rocks[k].count; v++) top = Mathf.Max(top, rocks.verts[v].y);
        return top;
    }

    static float Bottom(IslandRocks.Made rocks, int k)
    {
        float low = float.MaxValue;
        for (int v = rocks.rocks[k].first; v < rocks.rocks[k].first + rocks.rocks[k].count; v++) low = Mathf.Min(low, rocks.verts[v].y);
        return low;
    }

    public static string Said(Counted c) => $"{c.stones} stones in the stream, {c.outWas} standing out of its water today and {c.outNow} stepped, {c.drowned} drowned, {c.risen} standing 15 cm further out, {c.hangingWas} -> {c.hanging} hanging over the water; {c.calmWas} -> {c.calmNow} standing out of calm water; {c.palmsInWater} palms in the water today; {c.hung} things left hanging over their ground by more than {Hangs} m (the most {c.hungMost:0.00} m)";
}
