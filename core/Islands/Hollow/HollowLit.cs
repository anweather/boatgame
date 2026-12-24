using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The light laid into the hollow once, when it is kept (HollowKept, `hollow-keep`): every lamp of its town with the shadows of rock and house, the day that falls through the one hole and in at the water gate, and what the sun's spot throws back at four moments of its forty minutes, twice off whatever they meet (World/LaidLight), on every corner of the rock and the town as they are drawn, near and far, and in the box of cells for what moves; and from where the lake is seen.
public static class HollowLit
{
    public const int Rays = 40, BoxMost = 210000, Softened = 7;
    public const float ClearStep = 0.2f, NearClear = 1f, FarClear = 3f, ClearBy = 0.15f;
    public const float BoxCell = 3f, Reach = 260f;

    public static readonly Vector3 BoxLow = new(-152f, -1f, -124f), BoxHigh = new(178f, 59f, 152f);
    sealed class Lot
    {
        public Vector3 foot;
        public IReadOnlyList<Vector3> at, way;
        public IReadOnlyList<int> tris;
        public Func<int, Vector3> white;
        public Action<LaidCorner[]> give;
        public bool stops, rock;
    }

    static IEnumerable<Lot> Lots(HollowKept kept)
    {
        foreach (var p in kept.rock)
            foreach (var (part, stops) in new[] { (p.near, true), (p.far, false) })
                if (!part.Empty) yield return new Lot { foot = p.foot, at = part.at, way = part.way, tris = part.tris, white = i => HollowRock.Colour(part.made[i].x), give = l => part.light = l, stops = stops, rock = true };
        foreach (var c in kept.cells)
        {
            c.near = new LaidCorner[c.town.near.Length][];
            c.rooms = new LaidCorner[c.town.rooms.Length][];
            for (int i = 0; i < c.near.Length; i++)
            {
                int own = i;
                yield return Of(kept, c, c.town.near[i], l => c.near[own] = l, true);
            }
            for (int i = 0; i < c.rooms.Length; i++)
            {
                int own = i;
                yield return Of(kept, c, c.town.rooms[i], l => c.rooms[own] = l, false);
            }
            if (c.town.plain != null) yield return Of(kept, c, c.town.plain, l => c.plain = l, false);
        }
    }

    static Lot Of(HollowKept kept, HollowCell c, TownLot l, Action<LaidCorner[]> give, bool stops)
    {
        var all = kept.looks;
        string own = l.shape.look;
        return new Lot { foot = c.town.foot, at = l.shape.vertices, way = l.shape.normals, tris = l.shape.triangles, white = i => White(l.colours.Count > 0 ? all[l.colours[i]] : own), give = give, stops = stops };
    }

    static Vector3 White(string look)
    {
        var l = HollowLookPaint.Said(look);
        return new Vector3(l.r, l.g, l.b);
    }

    static LaidLamp Lamp(HollowLamp l) => new() { at = l.at, colour = new Vector3(l.r, l.g, l.b) * l.strength, clear = l.size * 1.75f + 0.03f, group = HollowMade.Group(l) };

    public static void Lay(HollowKept kept, IReadOnlyList<HollowLamp> lamps, Action<string> told, int rays = Rays)
    {
        var lots = Lots(kept).ToList();
        var solid = HollowTown.solid;
        List<Vector3> at = new(), way = new(), white = new();
        var clear = new List<float>();
        var tris = new List<int>();
        foreach (var l in lots.Where(l => l.stops))
        {
            int first = at.Count;
            for (int i = 0; i < l.at.Count; i++)
            {
                at.Add(l.at[i] + l.foot);
                clear.Add(l.rock ? Clear(solid, l.at[i] + l.foot, l.way[i], NearClear) : 0f);
                way.Add(l.way[i]);
                white.Add(l.white(i));
            }
            foreach (int t in l.tris) tris.Add(first + t);
        }
        told($"{at.Count} corners and {tris.Count / 3} triangles the light is stopped by, {lamps.Count} lamps");
        var place = new LaidPlace { at = at.ToArray(), way = way.ToArray(), clear = clear.ToArray(), white = white.ToArray(), tris = tris.ToArray(), rays = rays, evened = 2, softened = Softened, reach = Reach, lamps = lamps.Select(Lamp).ToArray(), beam = HollowLaying.Beam };
        place.Open(HollowSun.Mouth + Vector3.down * 2f, Vector3.up, HollowSun.MouthRadius * 1.77f, HollowSun.MouthRadius * 1.77f);
        var laid = new LaidLight(place);
        told("the lamps, the hole and the beam, with one bounce");
        Give(lots.Where(l => l.stops).ToList(), LaidCorner.Of(laid.OfSolid()));
        told("the second bounce");
        var rest = lots.Where(l => !l.stops).ToList();
        Give(rest, LaidCorner.Of(laid.Of(rest.SelectMany(l => l.at.Select((p, i) => p + l.foot + (l.rock ? l.way[i] * Clear(solid, p + l.foot, l.way[i], FarClear) : Vector3.zero))).ToArray(), rest.SelectMany(l => l.way).ToArray(), Joined(rest))));
        told("what is drawn small and from far");
        kept.box = new DarkBox(BoxLow, BoxHigh, BoxCell, BoxMost, laid, p => solid.Rock(p) > 0f);
        kept.lake = LakeSeen.Of(kept.box, laid.tree, p => HollowSolid.Floor(p.x, p.z, out _) < -0.6f && solid.Rock(p + Vector3.up * 0.1f) < 0f, p => solid.Rock(p) > 0f);
        told($"the box of {kept.box.across} x {kept.box.up} x {kept.box.deep} cells, and from where the lake is seen");
    }

    static float Clear(HollowSolid solid, Vector3 at, Vector3 way, float most)
    {
        float far = ClearStep;
        while (far < most && solid.Rock(at + way * far) > -ClearBy) far += ClearStep;
        return far;
    }

    static int[] Joined(List<Lot> lots)
    {
        var all = new List<int>();
        int first = 0;
        foreach (var l in lots)
        {
            foreach (int t in l.tris) all.Add(first + t);
            first += l.at.Count;
        }
        return all.ToArray();
    }

    static void Give(List<Lot> lots, LaidCorner[] light)
    {
        int at = 0;
        foreach (var l in lots)
        {
            var own = new LaidCorner[l.at.Count];
            Array.Copy(light, at, own, 0, own.Length);
            at += own.Length;
            l.give(own);
        }
    }
}
