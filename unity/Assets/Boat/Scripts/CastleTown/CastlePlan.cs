using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The plan of a castle town (#1824), laid on its island from its recipe: walls, gates, moats, streets, alleys, squares and every building's plot. Nothing is drawn here.
public sealed class CastlePlan
{
    public sealed class Way
    {
        public string name, why;
        public float half;
        public bool main, alley, track;
        public CastleLine line;
    }

    public sealed class Gate
    {
        public string name, why;
        public Vector2 at, outward;
        public float wide = 4.4f, level, spans;
        public bool wet, ofCastle;
        public int side;
        public float leafFrom, leafTo;
        public Vector3 windlass;
    }

    public sealed class Square
    {
        public string name, paving;
        public Vector2[] ring;
        public float level;
        public Vector2 Middle => ring.Aggregate(Vector2.zero, (a, b) => a + b) / ring.Length;
    }

    public enum Use { Shop, House, Cottage, Noble, Church, Guildhall, Inn, Smithy, Mill, Tannery, Bakery, Cooper, Warehouse, NetLoft, Customs, Poor, Market, Stable, Barracks, CastleSmith, Kennel }

    public sealed class Plot
    {
        public Use use;
        public Vector2 at, facing;
        public float wide, deep, floor;
        public int seed, homes;
        public float? passage;
        public Way on;

        public Vector2 Side => CastleLine.Left(facing) * -1f;
        public Vector2 Spot(float across, float out_) => at + Side * across + facing * out_;
        public Vector2 Front => at + facing * (deep * 0.5f);

        public IEnumerable<Vector2> Edge(float grown = 0f)
        {
            float w = wide * 0.5f + grown, d = deep * 0.5f + grown;
            int across = Mathf.Max(2, Mathf.CeilToInt(wide / 3f)), back = Mathf.Max(2, Mathf.CeilToInt(deep / 3f));
            for (int k = 0; k < across; k++)
            {
                float u = Mathf.Lerp(-w, w, k / (float)across);
                yield return Spot(u, d);
                yield return Spot(-u, -d);
            }
            for (int k = 0; k < back; k++)
            {
                float v = Mathf.Lerp(-d, d, k / (float)back);
                yield return Spot(-w, v);
                yield return Spot(w, -v);
            }
        }

        public bool Holds(Vector2 p, float grown = 0f)
        {
            Vector2 by = p - at;
            return Mathf.Abs(Vector2.Dot(by, Side)) < wide * 0.5f + grown && Mathf.Abs(Vector2.Dot(by, facing)) < deep * 0.5f + grown;
        }

        public bool Meets(Plot other, float grown = 0f)
        {
            foreach (var axis in new[] { Side, facing, other.Side, other.facing })
            {
                float mine = wide * 0.5f * Mathf.Abs(Vector2.Dot(Side, axis)) + deep * 0.5f * Mathf.Abs(Vector2.Dot(facing, axis));
                float theirs = other.wide * 0.5f * Mathf.Abs(Vector2.Dot(other.Side, axis)) + other.deep * 0.5f * Mathf.Abs(Vector2.Dot(other.facing, axis));
                if (Mathf.Abs(Vector2.Dot(other.at - at, axis)) >= mine + theirs + grown) return false;
            }
            return true;
        }
    }

    public readonly CastleRecipe recipe;
    public readonly CastleLand land;
    public readonly CastleLine townWall, holdWall;
    public readonly Vector2[] townRing, holdRing;
    public readonly List<Gate> gates = new();
    public readonly List<Way> ways = new();
    public readonly List<Square> squares = new();
    public readonly List<Plot> plots = new();
    public readonly List<CastleTurning> turning = new();
    public readonly List<CastlePerson> folk = new();
    public readonly List<CastleBeast> beasts = new();
    public readonly List<Vector3> smokes = new(), lamps = new(), burning = new();
    public readonly List<CastleRoom> rooms = new();
    public readonly List<(Vector2 at, float high)> bushes = new();
    public readonly CastleGround ground;
    public readonly Vector2 middle;

    public CastlePlan(CastleRecipe recipe)
    {
        this.recipe = recipe;
        land = new CastleLand(recipe);
        townWall = new CastleLine(CastleLine.Pairs(recipe.town.wall));
        holdWall = new CastleLine(CastleLine.Pairs(recipe.castle.wall));
        middle = new Vector2(recipe.castle.at[0], recipe.castle.at[1]);
        townRing = townWall.points;
        holdRing = holdWall.points;
        foreach (var w in recipe.ways) ways.Add(new Way { name = w.name, why = w.why, half = w.half, main = w.rank == "main", track = w.rank == "track", line = CastleLine.Bent(CastleLine.Pairs(w.line), 4f) });
        foreach (float[] a in recipe.alleys) ways.Add(new Way { name = "an alley", why = "to the doors behind the shops", half = 0.95f, alley = true, line = CastleLine.Bent(CastleLine.Pairs(a), 4f) });
        foreach (var s in recipe.squares) squares.Add(new Square { name = s.name, paving = s.paving, ring = CastleLine.Pairs(s.ring) });
        foreach (var g in recipe.town.gates) gates.Add(OnSide(g));
        gates.Add(OfCastle());
        ground = new CastleGround(this);
        new CastlePlots(this).Lay();
        ground.UnderHouses(plots);
    }

    Gate OnSide(CastleGateRecipe g)
    {
        Vector2 a = townWall.points[g.side], b = townWall.points[g.side + 1];
        return new Gate { name = g.name, why = g.why, wet = g.wet, side = g.side, at = (a + b) * 0.5f, outward = Outward(townWall, g.side), spans = recipe.town.ditch };
    }

    Gate OfCastle()
    {
        int k = recipe.castle.gate;
        Vector2 way = (holdWall.points[k + 1] - holdWall.points[k - 1]).normalized;
        return new Gate { name = "the castle's gate", why = "the one way in to the lord's house", ofCastle = true, side = k, at = holdWall.points[k], outward = -CastleLine.Left(way) * Mathf.Sign(Vector2.Dot(-CastleLine.Left(way), holdWall.points[k] - middle)), spans = recipe.castle.ditch };
    }

    public static Vector2 Outward(CastleLine wall, int side)
    {
        Vector2 left = CastleLine.Left((wall.points[side + 1] - wall.points[side]).normalized), at = (wall.points[side] + wall.points[side + 1]) * 0.5f;
        return CastleLine.Holds(wall.points, at + left * 0.5f) ? -left : left;
    }

    public Vector2[] WalkDoors => new[] { Vector2.Lerp(townWall.points[0], townWall.points[1], 0.22f), Vector2.Lerp(townWall.points[^1], townWall.points[^2], 0.22f) };

    public bool InTown(Vector2 p) => CastleLine.Holds(townRing, p);
    public bool InHold(Vector2 p) => CastleLine.Holds(holdRing, p);

    public int Homes => plots.Sum(p => p.homes);

    public string PartAt(Vector2 p)
    {
        if (InHold(p)) return "the castle";
        var best = recipe.parts.Where(q => q.name != "the castle").OrderBy(q => (new Vector2(q.at[0], q.at[1]) - p).magnitude / q.wide).First();
        return best.name;
    }
}
