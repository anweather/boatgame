using System.Collections.Generic;
using UnityEngine;

// What the field village's plan is made of (FieldVillage): its lanes, pads, plots, buildings, yards, works, clutter and trees, and the plan that holds them, as plain data.
public static partial class FieldVillage
{
    public enum Use { Farmhouse, Barn, Byre, Stable, Cartshed, Granary, Pigsty, Henhouse, Cottage, Smithy, Mill, MillHouse, Manor, CoachHouse, Privy, Woodshed, Shelter }

    public enum RoofForm { Gable, Hip, HalfHip, Lean }

    public enum Cover { Thatch, Shingle, StoneSlate }

    public enum WallOf { Stone, Board, Frame, Cob }

    public enum Age { Old, Middling, Young }

    public enum State { Sound, Worn, Patched, Sagging }

    public enum Bound { None, Picket, Hedge, DryWall, Hurdle, Rails, Wall }

    public enum Holder { Farm, Croft, Cottage, Smithy, Mill, Manor, Green }

    public enum YardKind { Farmyard, Stackyard, Garden, Orchard, Paddock, MillYard, Apron, Court }

    public enum WorkKind { Pond, Wade, MillPond, Leat, Tailrace, WheelPit, Sluice, Forge, SawPit }

    public enum LaneKind { Lane, Track, Drive, Path }

    public enum Thing { Woodpile, Cart, Barrels, Haystack, Muckheap, Trough, Well, Bench, WashLine, HenCoop, Plough, Harrow, Wheels, Sacks, Millstone, Beehives, WaterButt, Ladder, Hurdles, Logs, Quench, MountingBlock, Pump, Bucket, Sledge, Barrow }

    public enum Wood { Oak, Beech, Ash, Alder, Willow, Apple, Holly, Yew, Lime }

    public sealed class Lane
    {
        public string name;
        public LaneKind kind;
        public float width;
        public Vector2[] line;

        public float Length
        {
            get
            {
                float l = 0f;
                for (int i = 1; i < line.Length; i++) l += Vector2.Distance(line[i - 1], line[i]);
                return l;
            }
        }

        public Vector2 At(float s) => Frame(s, out _);

        public Vector2 Frame(float s, out Vector2 tangent)
        {
            float walked = 0f;
            for (int i = 1; i < line.Length; i++)
            {
                float l = Vector2.Distance(line[i - 1], line[i]);
                if (s <= walked + l || i == line.Length - 1)
                {
                    tangent = (line[i] - line[i - 1]).normalized;
                    return line[i - 1] + tangent * (s - walked);
                }
                walked += l;
            }
            tangent = Vector2.right;
            return line[0];
        }

        public float From(Vector2 p)
        {
            SettlementSums.Nearest(line, p, out float fromEnd);
            return Length - fromEnd;
        }

        public float Off(Vector2 p) => SettlementSums.Nearest(line, p, out _);
    }

    public sealed class Pad
    {
        public Vector2[] footprint;
        public float floor, lowest, highest;
        public Vector2 uphill;

        public float Cut => Mathf.Max(0f, highest - floor);
        public float Fill => Mathf.Max(0f, floor - lowest);
        public bool Scar => Cut > ScarFrom;
        public bool Retained => Fill > WallFrom;
    }

    public sealed class Plot
    {
        public string name;
        public Holder holder;
        public Vector2[] corners;
        public readonly List<Side> sides = new();
        public readonly List<Gate> gates = new();
        public Lane lane;
        public float s0, s1, sideOf, front, deep;

        public Vector2 Place(float u, float v) => Place(u, v, out _, out _);

        public Vector2 Place(float u, float v, out Vector2 along, out Vector2 inward)
        {
            var at = lane.Frame(s0 + u, out along);
            inward = new Vector2(-along.y, along.x) * sideOf;
            return at + inward * (front + v);
        }
    }

    public readonly struct Side
    {
        public readonly Vector2[] line;
        public readonly Bound kind;

        public Side(Vector2[] line, Bound kind)
        {
            this.line = line;
            this.kind = kind;
        }
    }

    public readonly struct Gate
    {
        public readonly Vector2 at;
        public readonly float width;

        public Gate(Vector2 at, float width)
        {
            this.at = at;
            this.width = width;
        }
    }

    public sealed class Building
    {
        public string name;
        public Use use;
        public Vector2 at, ridge, face;
        public float along, across, eaves, pitch, sag, setback, behind, floorAtLeast = float.NegativeInfinity;
        public RoofForm roof;
        public Cover cover;
        public WallOf wall;
        public Age age;
        public State state;
        public bool open;
        public Plot plot;
        public Pad pad;

        public Vector2 Door => at + face * (across * 0.5f);

        public float Turn => Mathf.Atan2(ridge.y, ridge.x) * Mathf.Rad2Deg;

        public float Ridge => eaves + Mathf.Tan(pitch * Mathf.Deg2Rad) * (roof == RoofForm.Lean ? across : across * 0.5f);

        public Vector2[] Footprint(float grow = 0f)
        {
            var a = ridge * (along * 0.5f + grow);
            var b = face * (across * 0.5f + grow);
            return new[] { at - a - b, at + a - b, at + a + b, at - a + b };
        }

        public Vector2 Local(float x, float z) => at + ridge * x + face * z;
    }

    public sealed class Yard
    {
        public YardKind kind;
        public Vector2[] corners;
        public float v0;
        public Plot plot;
        public Pad pad;
    }

    public sealed class Work
    {
        public WorkKind kind;
        public Vector2[] shape;
        public float level, width;
        public bool closed;
    }

    public readonly struct Frontage
    {
        public readonly Lane lane;
        public readonly float s0, s1, side;
        readonly ISettlementGround ground;

        public Frontage(Lane lane, float s0, float s1, float side, ISettlementGround ground)
        {
            this.ground = ground;
            this.lane = lane;
            this.s0 = s0;
            this.s1 = s1;
            this.side = side;
        }

        public Vector2[] Bank
        {
            get
            {
                int m = Mathf.Max(1, Mathf.CeilToInt((s1 - s0) / 2f));
                var line = new Vector2[m + 1];
                for (int k = 0; k <= m; k++)
                {
                    var at = lane.Frame(Mathf.Lerp(s0, s1, k / (float)m), out var t);
                    line[k] = at + new Vector2(-t.y, t.x) * side * (ground.Marks.NumberOf(LaneHalf) + 2.6f);
                }
                return line;
            }
        }
    }

    public readonly struct Clutter
    {
        public readonly Thing kind;
        public readonly Vector2 at;
        public readonly float turn;

        public Clutter(Thing kind, Vector2 at, float turn)
        {
            this.kind = kind;
            this.at = at;
            this.turn = turn;
        }
    }

    public readonly struct Tree
    {
        public readonly Vector2 at;
        public readonly Wood wood;
        public readonly float height;

        public Tree(Vector2 at, Wood wood, float height)
        {
            this.at = at;
            this.wood = wood;
            this.height = height;
        }
    }

    public sealed class Plan
    {
        public readonly ISettlementGround ground;
        public readonly List<Lane> lanes = new();
        public readonly List<Plot> plots = new();
        public readonly List<Building> buildings = new();
        public readonly List<Yard> yards = new();
        public readonly List<Work> works = new();
        public readonly List<Clutter> clutter = new();
        public readonly List<Tree> trees = new();
        public readonly List<Frontage> frontages = new();

        public IEnumerable<Vector2[]> Clearings
        {
            get
            {
                foreach (var p in plots) yield return p.corners;
            }
        }

        public IEnumerable<Pad> Pads
        {
            get
            {
                foreach (var b in buildings) yield return b.pad;
                foreach (var y in yards)
                    if (y.pad != null) yield return y.pad;
            }
        }

        public Lane LaneNamed(string name) => lanes.Find(l => l.name == name);

        public Plot PlotNamed(string name) => plots.Find(p => p.name == name);

        public Plan(ISettlementGround ground) => this.ground = ground;
    }
}
