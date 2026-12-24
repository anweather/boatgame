using UnityEngine;

// What the forest hamlet's plan is made of (ForestVillage): its pads, buildings, lanes, plots, yards, works, clutter and stumps, as plain data.
public static partial class ForestVillage
{
    public enum Use { Cottage, Hovel, Lodge, BurnersHut, Woodshed, SawpitShed, CharcoalStore, Pigsty, CartShed, Barn }
    public enum Roof { Hipped, Gabled, LeanTo, Cone, None }
    public enum Cover { Thatch, Shingle, Turf, Bark }
    public enum Walls { Log, Wattle, Plank, Open }
    public enum State { Fresh, Kept, Worn, Mended, Sagging }
    public enum Seat { Balanced, CutIn, Raised }
    public enum LaneKind { Track, Ride, Path, Trodden }
    public enum Bound { Wattle, DeadHedge, Hedge, Pales, Gate, Open }
    public enum Surface { Trodden, Chips, Ash, Garden, Grass }
    public enum WorkKind { Sawpit, LogStack, Clamp, OldHearth, Cordwood, StumpField, Dipping, Terrace, Bridge, Ford, Ramp, KeptTree }
    public enum ClutterKind { Woodpile, ChoppingBlock, Sawhorse, Cart, Sledge, Barrel, WaterButt, Bucket, Basket, CharcoalSacks, Rake, Ladder, Bench, HenCoop, Skep, Grindstone, Barrow, Trestle, Hurdle, Kindling, Washing, RingBench, Trough }
    public enum Earth { None, Scar, Batter, Wall }

    public sealed class PadPrint
    {
        public readonly Vector2 at;
        public readonly float facing, wide, deep;
        public readonly Seat seat;

        public PadPrint(Vector2 at, float facing, float wide, float deep, Seat seat = Seat.Balanced)
        {
            this.at = at;
            this.facing = facing;
            this.wide = wide;
            this.deep = deep;
            this.seat = seat;
        }

        public Vector2 Front => new(Mathf.Cos(facing * Mathf.Deg2Rad), Mathf.Sin(facing * Mathf.Deg2Rad));
        public Vector2 Side => new(-Front.y, Front.x);

        public Vector2 Local(float across, float ahead) => at + Side * across + Front * ahead;

        public Vector2[] Corners(float grow = 0f)
        {
            float a = wide * 0.5f + grow, d = deep * 0.5f + grow;
            return new[] { Local(-a, d), Local(a, d), Local(a, -d), Local(-a, -d) };
        }

        public bool Holds(Vector2 p, float grow = 0f)
        {
            var o = p - at;
            return Mathf.Abs(Vector2.Dot(o, Side)) <= wide * 0.5f + grow && Mathf.Abs(Vector2.Dot(o, Front)) <= deep * 0.5f + grow;
        }
    }

    public sealed class Pad
    {
        public readonly string name;
        public readonly PadPrint print;
        public readonly float level, lowest, highest;
        public readonly string uphill;

        public Pad(string name, PadPrint print, float level, float lowest, float highest, string uphill)
        {
            this.name = name;
            this.print = print;
            this.level = level;
            this.lowest = lowest;
            this.highest = highest;
            this.uphill = uphill;
        }

        public float Floor => level + Sill;
        public float Cut => Mathf.Max(0f, highest - level);
        public float Fill => Mathf.Max(0f, level - lowest);
        public Earth Above => Cut >= ScarFrom ? Earth.Scar : Earth.None;
        public Earth Below => Fill >= WallFrom ? Earth.Wall : Fill >= BatterFrom ? Earth.Batter : Earth.None;
    }

    public sealed class Building
    {
        public readonly string name, plot;
        public readonly Use use;
        public readonly PadPrint print;
        public readonly float eaves, pitch;
        public readonly Roof roof;
        public readonly Cover cover;
        public readonly Walls walls;
        public readonly int age;
        public readonly State state;

        public Building(string name, string plot, Use use, PadPrint print, float eaves, Roof roof, float pitch, Cover cover, Walls walls, int age, State state)
        {
            this.name = name;
            this.plot = plot;
            this.use = use;
            this.print = print;
            this.eaves = eaves;
            this.roof = roof;
            this.pitch = pitch;
            this.cover = cover;
            this.walls = walls;
            this.age = age;
            this.state = state;
        }

        public float Ridge => roof switch
        {
            Roof.Cone => eaves + print.wide * 0.5f * Mathf.Tan(pitch * Mathf.Deg2Rad),
            Roof.LeanTo => eaves + print.deep * Mathf.Tan(pitch * Mathf.Deg2Rad),
            Roof.None => eaves,
            _ => eaves + Mathf.Min(print.wide, print.deep) * 0.5f * Mathf.Tan(pitch * Mathf.Deg2Rad),
        };
    }

    public sealed class Lane
    {
        public readonly string name;
        public readonly LaneKind kind;
        public readonly float width;
        public readonly Vector2[] line;

        public Lane(string name, LaneKind kind, float width, params Vector2[] line)
        {
            this.name = name;
            this.kind = kind;
            this.width = width;
            this.line = line;
        }

        public float From(Vector2 p) => Nearest(line, p);

        public float Length
        {
            get
            {
                float l = 0f;
                for (int k = 1; k < line.Length; k++) l += Vector2.Distance(line[k - 1], line[k]);
                return l;
            }
        }
    }

    public sealed class Plot
    {
        public readonly string name, holder;
        public readonly Vector2[] edge;
        public readonly Bound[] bounds;

        public Plot(string name, string holder, Vector2[] edge, Bound[] bounds)
        {
            this.name = name;
            this.holder = holder;
            this.edge = edge;
            this.bounds = bounds;
        }

        public bool Holds(Vector2 p) => Inside(edge, p);
    }

    public sealed class Yard
    {
        public readonly string plot;
        public readonly Surface surface;
        public readonly Vector2[] edge;

        public Yard(string plot, Surface surface, params Vector2[] edge)
        {
            this.plot = plot;
            this.surface = surface;
            this.edge = edge;
        }
    }

    public sealed class Work
    {
        public readonly string name;
        public readonly WorkKind kind;
        public readonly PadPrint print;
        public readonly float high;

        public Work(string name, WorkKind kind, PadPrint print, float high)
        {
            this.name = name;
            this.kind = kind;
            this.print = print;
            this.high = high;
        }

        public bool Round => kind == WorkKind.Clamp || kind == WorkKind.OldHearth;
    }

    public readonly struct Clutter
    {
        public readonly ClutterKind kind;
        public readonly Vector2 at;
        public readonly float facing;

        public Clutter(ClutterKind kind, Vector2 at, float facing)
        {
            this.kind = kind;
            this.at = at;
            this.facing = facing;
        }
    }

    public readonly struct Stump
    {
        public readonly Vector2 at;
        public readonly float girth, high;

        public Stump(Vector2 at, float girth, float high)
        {
            this.at = at;
            this.girth = girth;
            this.high = high;
        }
    }
}
