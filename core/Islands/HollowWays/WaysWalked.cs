using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The two ways gone through on nothing but the shapes the game collides with (WaysPiece.Stood), by the body the game gives a player in a cave (PassageBody over PassageShape) and the pages' own walker: every leg to its end, how long it took, and whether anybody was stuck, fell, ran out of breath or left the rock.
public sealed class WaysWalked
{
    public const float Still = 9f;

    public readonly PassageShape shape;
    public readonly List<string> told = new(), faults = new();

    public WaysWalked(HollowWays ways, IEnumerable<WaysPiece> pieces, IEnumerable<HollowRockPiece> city) => shape = Shape(ways, pieces, city);

    public static PassageShape Shape(HollowWays ways, IEnumerable<WaysPiece> pieces, IEnumerable<HollowRockPiece> city)
    {
        var at = new List<Vector3>();
        var tris = new List<int>();
        void Add(Vector3 foot, (Vector3[] corners, int[] own) stood)
        {
            int first = at.Count;
            foreach (var c in stood.corners) at.Add(HollowWays.ToWays(c + foot));
            foreach (int t in stood.own) tris.Add(first + t);
        }
        foreach (var p in pieces) Add(p.foot, p.Stood());
        foreach (var p in city)
            if (HollowWays.Mouths.Any(m => (HollowWays.ToHall(m.at) - p.foot).magnitude < CityOpened.Near)) Add(p.foot, p.Stood());
        return new PassageShape(ways.rock, at.ToArray(), tris.ToArray());
    }

    PassageWalker At(Vector3 at) => new(shape, new PassageBody(shape, at) { torch = true });

    static readonly Vector3 Fork = new(214f, 1.2f, 83f);

    public IEnumerable<(string what, Func<PassageWalker> walker, float most)> Legs()
    {
        PassageWalker Way(Vector3 from, IEnumerable<string> through, bool back)
        {
            var w = At(from);
            foreach (string leg in through) w.Through(leg, back);
            return w;
        }
        yield return ("in from the sea to the ledge", () => Way(new Vector3(4f, 1.2f, 0f), HollowWayIn.RightWay, false), 700f);
        yield return ("out from the ledge to the sea", () => Way(new Vector3(308f, 30.1f, 50f), HollowWayIn.RightWay.Reverse(), true), 800f);
        yield return ("the wide way to the still pool and back", () => At(Fork).Through("the wide way", false).To(241.5f, 0.8f, 146f).Through("the wide way", true).To(Fork), 400f);
        yield return ("the high way to the old one and back", () => At(Fork).Through("the high way", false).To(182f, 10.3f, 158f).Through("the high way", true).To(Fork), 500f);
        yield return ("the long way round to the fork", () => At(Fork).To(217f, 1.2f, 86f).To(224f, 1.5f, 93f).To(228.5f, 2f, 102.5f).Through("the long way", false).To(Fork), 500f);
        yield return ("the long way, backwards", () => At(Fork).Through("the long way", true).To(228.5f, 2f, 102.5f), 500f);
        yield return ("the ring", () => At(new Vector3(256f, 3f, 108f)).Through("the ring", false), 200f);
        yield return ("the way round and down by the balcony's rope", () => At(new Vector3(202f, 6.5f, 118f)).Through("the way round", false).Through("the balcony", true).To(166f, 1.4f, 86f).To(168f, 1.4f, 74f), 300f);
        yield return ("up by the balcony's rope and the way round", () => At(new Vector3(166f, 2.2f, 85f)).To(164f, 1.6f, 91f).Through("the balcony", false).Through("the way round", true), 300f);
        yield return ("up from the pool under the fall to the still pool", () => At(new Vector3(171.4f, -4f, -34f)).Through(BlackRiver.OnFoot, false).Through("the dry hall", false).Through("the way up under the arch", false), 400f);
        yield return ("and down again to the pool", () => At(new Vector3(251f, 1.6f, 147.4f)).Through("the way up under the arch", true).Through("the dry hall", false).Through(BlackRiver.OnFoot, true), 400f);
    }

    public float Goes(string what, PassageWalker w, float most, float dt = 1f / 30f)
    {
        float time = 0f, still = 0f, hurt = 0f;
        var was = w.body.at;
        string fault = null;
        while (!w.Done && fault == null)
        {
            w.body.Step(dt, w.Asks(dt));
            time += dt;
            still = Vector3.Distance(was, w.body.at) > 0.25f ? 0f : still + dt;
            if (still == 0f) was = w.body.at;
            var b = w.body;
            hurt = Mathf.Max(hurt, b.hurt);
            float air = shape.Air(b.at.x, b.at.y + b.high * 0.55f, b.at.z);
            string where = $"at {b.at}, {b.high:0.00} high, on the way to {w.way[Math.Min(w.next, w.way.Count - 1)]}";
            if (air < 0.02f) fault = $"in rock {where}";
            else if (still > Still) fault = $"stuck {where}";
            else if (time > most) fault = $"too long, {where}";
        }
        if (fault == null && w.body.washed > 0) fault = "out of breath or fell and was set back";
        if (fault == null && hurt > 0f) fault = "fell";
        lock (told) told.Add(FormattableString.Invariant($"{what}: {time:0} s, {w.body.gone:0} m{(fault != null ? ", " + fault : "")}"));
        if (fault != null) lock (faults) faults.Add($"{what}: {fault}");
        return time;
    }
}
