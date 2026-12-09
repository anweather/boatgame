using System.Collections.Generic;
using UnityEngine;

// The forest hamlet's plan on the forest's test ground (C145): its lanes as centre lines with widths, its plots bounded by wattle, dead hedge, hedge or pales, its buildings each on a pad whose floor is chosen from the ground (cut in, balanced or raised), its yards, works and clutter, and the stumps the felling left; what earthwork each pad needs (a scar uphill, a batter or a retaining wall below) read from the ground, and where the ground's trees must give way to it. Every place is fixed data or a fixed hash of the place, never a seed.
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

    public const float Apron = 0.5f, Sill = 0.15f, ScarFrom = 0.3f, BatterFrom = 0.2f, WallFrom = 0.6f, PadStep = 0.5f;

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

    static ForestGround ground;
    static List<Pad> pads;
    static List<Stump> stumps;

    public static ForestGround Ground => ground ??= (ForestGround)TestGrounds.Of(ForestGround.Key);

    public static IReadOnlyList<Pad> Pads => pads ??= MadePads();

    public static IReadOnlyList<Stump> Stumps => stumps ??= MadeStumps();

    public static Pad PadOf(string name)
    {
        foreach (var p in Pads)
            if (p.name == name) return p;
        return null;
    }

    public static Building BuildingNamed(string name)
    {
        foreach (var b in Buildings)
            if (b.name == name) return b;
        return null;
    }

    public static Plot PlotNamed(string name)
    {
        foreach (var p in Plots)
            if (p.name == name) return p;
        return null;
    }

    static List<Pad> MadePads()
    {
        var made = new List<Pad>();
        foreach (var b in Buildings) made.Add(Seated(b.name, b.print));
        foreach (var w in Works)
            if (w.kind is WorkKind.Sawpit or WorkKind.Clamp or WorkKind.Terrace or WorkKind.Ramp or WorkKind.LogStack or WorkKind.Cordwood) made.Add(Seated(w.name, w.print));
        return made;
    }

    public static Pad Seated(string name, PadPrint f)
    {
        float lo = float.MaxValue, hi = float.MinValue;
        float a = f.wide * 0.5f + Apron, d = f.deep * 0.5f + Apron;
        for (float u = -a; u <= a + 0.01f; u += PadStep)
            for (float v = -d; v <= d + 0.01f; v += PadStep)
            {
                var p = f.Local(u, v);
                float h = Ground.Height(p.x, p.y);
                lo = Mathf.Min(lo, h);
                hi = Mathf.Max(hi, h);
            }
        float level = f.seat switch
        {
            Seat.CutIn => lo,
            Seat.Raised => hi,
            _ => (lo + hi) * 0.5f,
        };
        level = Mathf.Round(level * 20f) / 20f;
        return new Pad(name, f, level, lo, hi, Uphill(f));
    }

    static string Uphill(PadPrint f)
    {
        float front = Mean(f, 0f, 1f), back = Mean(f, 0f, -1f), right = Mean(f, 1f, 0f), left = Mean(f, -1f, 0f);
        float best = Mathf.Max(Mathf.Max(front, back), Mathf.Max(left, right));
        return best == back ? "back" : best == front ? "front" : best == right ? "right" : "left";
    }

    static float Mean(PadPrint f, float across, float ahead)
    {
        float sum = 0f;
        for (int k = -2; k <= 2; k++)
        {
            var p = f.Local(across * (f.wide * 0.5f + Apron) + (ahead != 0f ? k * f.wide * 0.2f : 0f), ahead * (f.deep * 0.5f + Apron) + (across != 0f ? k * f.deep * 0.2f : 0f));
            sum += Ground.Height(p.x, p.y);
        }
        return sum / 5f;
    }

    public const float StumpCell = 2.2f, CutOverCell = 4.5f;

    static List<Stump> MadeStumps()
    {
        var made = new List<Stump>();
        Sow(made, FieldEdge, StumpCell, 0.8f, 1201);
        foreach (var c in CutOver) Sow(made, c, CutOverCell, 0.5f, 1211);
        return made;
    }

    static void Sow(List<Stump> into, Vector2[] area, float cell, float keep, int salt)
    {
        float x0 = float.MaxValue, z0 = float.MaxValue, x1 = float.MinValue, z1 = float.MinValue;
        foreach (var p in area)
        {
            x0 = Mathf.Min(x0, p.x);
            z0 = Mathf.Min(z0, p.y);
            x1 = Mathf.Max(x1, p.x);
            z1 = Mathf.Max(z1, p.y);
        }
        for (int j = Mathf.FloorToInt(z0 / cell); j <= Mathf.CeilToInt(z1 / cell); j++)
            for (int i = Mathf.FloorToInt(x0 / cell); i <= Mathf.CeilToInt(x1 / cell); i++)
            {
                var p = new Vector2((i + 0.5f + 0.42f * TestGround.Hash(i, j, salt)) * cell, (j + 0.5f + 0.42f * TestGround.Hash(i, j, salt + 1)) * cell);
                if (!Inside(area, p) || TestGround.Hash(i, j, salt + 2) * 0.5f + 0.5f > keep) continue;
                if (OnLane(p, 0.8f) || OnPad(p, 0.6f)) continue;
                float u = TestGround.Hash(i, j, salt + 3) * 0.5f + 0.5f;
                into.Add(new Stump(p, Mathf.Lerp(0.22f, 0.6f, u * u), Mathf.Lerp(0.25f, 0.75f, TestGround.Hash(i, j, salt + 4) * 0.5f + 0.5f)));
            }
    }

    public static bool OnLane(Vector2 p, float margin)
    {
        foreach (var l in Lanes)
            if (l.From(p) < l.width * 0.5f + margin) return true;
        return false;
    }

    public static bool OnPad(Vector2 p, float margin)
    {
        foreach (var b in Buildings)
            if (b.print.Holds(p, margin)) return true;
        foreach (var w in Works)
            if (w.kind != WorkKind.StumpField && w.kind != WorkKind.KeptTree && w.print.Holds(p, margin)) return true;
        return false;
    }

    public const float TreeClear = 3f, LaneClear = 1.5f;

    public static bool Clears(float x, float z)
    {
        var p = new Vector2(x, z);
        if (OnPad(p, TreeClear) || OnLane(p, LaneClear)) return true;
        foreach (var plot in Plots)
            if (plot.Holds(p)) return true;
        foreach (var y in Yards)
            if (Inside(y.edge, p)) return true;
        foreach (var w in Works)
            if (w.kind == WorkKind.KeptTree && Vector2.Distance(w.print.at, p) < w.print.wide * 0.5f + TreeClear) return true;
        return false;
    }

    public static bool Inside(Vector2[] poly, Vector2 p)
    {
        bool inside = false;
        for (int i = 0, j = poly.Length - 1; i < poly.Length; j = i++)
            if ((poly[i].y > p.y) != (poly[j].y > p.y) && p.x < (poly[j].x - poly[i].x) * (p.y - poly[i].y) / (poly[j].y - poly[i].y) + poly[i].x) inside = !inside;
        return inside;
    }

    public static float Nearest(Vector2[] line, Vector2 p)
    {
        float best = float.MaxValue;
        for (int k = 1; k < line.Length; k++)
        {
            var a = line[k - 1];
            var ab = line[k] - a;
            float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(1e-6f, ab.sqrMagnitude));
            best = Mathf.Min(best, Vector2.Distance(p, a + ab * t));
        }
        return best;
    }

    public static float Area(Vector2[] poly)
    {
        float a = 0f;
        for (int i = 0, j = poly.Length - 1; i < poly.Length; j = i++) a += (poly[j].x + poly[i].x) * (poly[j].y - poly[i].y);
        return Mathf.Abs(a) * 0.5f;
    }
}
