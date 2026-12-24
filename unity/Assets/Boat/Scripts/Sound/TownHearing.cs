using System;
using System.Collections.Generic;
using System.Linq;

// What a town sounds like to whoever stands in it (-town-sound): the town's sounds as plain data (Resources/TownSound/<town>.json: what, where, how high, at which hours, a loop or strokes and how often, how loud and how far), and which of them can be heard from where the ears are at this moment of the clock, how loud, how dull behind a wall, and which stroke of each. Plain sums on the clock and the seed, the same on every machine. A place that knows its wind (WindByShape) hands over how hard it blows where one stands, from where, and how much is nothing underfoot: a sound with `air` comes with that wind, one with `over` with the drop, one with `high` by how high one stands; strokes `scattered` round one fall about so far off. The walk page (tools/walk-page) hears by this very file, turned to JavaScript by tools/walk-code.
public sealed class TownSounds
{
    public sealed class Clip
    {
        public string file;
        public double loopFrom, loopLong;
        public double[][] takes;
        public bool Loops => takes == null;
    }

    public sealed class Sound
    {
        public string name, clip, place, walks;
        public double[][] at, line, hours, high;
        public double[][][] paths;
        public double[] bout, pitch, wet, air;
        public double scattered, near, far, steep = 1.0, level, every, loose, pace, rests = -1.0, when = double.NaN;
        public bool wind, stirred, over;
        public int Spots => at?.Length ?? paths?.Length ?? 1;
    }

    public string town;
    public int seed;
    public readonly Dictionary<string, Clip> clips = new();
    public readonly List<Sound> sounds = new();

    static double[] Row(object v) => ((List<object>)v).Select(Convert.ToDouble).ToArray();

    static double[][] Rows(object v) => ((List<object>)v).Select(Row).ToArray();

    public static TownSounds Read(string text)
    {
        var o = (Dictionary<string, object>)PlainJson.Read(text);
        var t = new TownSounds { town = (string)o["town"], seed = Convert.ToInt32(o["seed"]) };
        foreach (var kv in (Dictionary<string, object>)o["clips"])
        {
            var c = (Dictionary<string, object>)kv.Value;
            var clip = new Clip { file = (string)c["file"] };
            if (c.TryGetValue("takes", out var takes)) clip.takes = Rows(takes);
            else (clip.loopFrom, clip.loopLong) = (Row(c["loop"])[0], Row(c["loop"])[1]);
            t.clips[kv.Key] = clip;
        }
        foreach (var item in (List<object>)o["sounds"])
        {
            var s = (Dictionary<string, object>)item;
            double N(string k, double usual) => s.TryGetValue(k, out var v) ? Convert.ToDouble(v) : usual;
            string W(string k) => s.TryGetValue(k, out var v) ? (string)v : null;
            double[] L(string k) => s.TryGetValue(k, out var v) ? Row(v) : null;
            double[][] LL(string k) => s.TryGetValue(k, out var v) ? Rows(v) : null;
            t.sounds.Add(new Sound
            {
                name = W("name"), clip = W("clip"), place = W("place"), walks = W("walks"),
                at = LL("at"), line = LL("line"), hours = LL("hours"), high = LL("high"), paths = s.TryGetValue("paths", out var paths) ? ((List<object>)paths).Select(Rows).ToArray() : null,
                bout = L("bout"), pitch = L("pitch"), wet = L("wet"), air = L("air"),
                scattered = N("scattered", 0.0), near = N("near", 0.0), far = N("far", 0.0), steep = N("steep", 1.0), level = N("level", 0.0), every = N("every", 0.0), loose = N("loose", 0.0), pace = N("pace", 0.0), rests = N("rests", -1.0), when = N("when", double.NaN),
                wind = s.ContainsKey("wind"), stirred = s.ContainsKey("stirred"), over = s.ContainsKey("over"),
            });
        }
        return t;
    }
}

public sealed class TownShape
{
    public readonly struct Room
    {
        public readonly double[] at, size;
        public readonly double sin, cos;
        public readonly double[][] doors;

        public Room(double[] at, double[] size, double sin, double cos, double[][] doors)
        {
            this.at = at;
            this.size = size;
            this.sin = sin;
            this.cos = cos;
            this.doors = doors;
        }

        public double[] Inside(double[] p)
        {
            double x = p[0] - at[0], z = p[2] - at[2];
            return new[] { x * cos - z * sin, p[1] - at[1], x * sin + z * cos };
        }

        public bool Holds(double[] p)
        {
            var q = Inside(p);
            return Math.Abs(q[0]) <= size[0] && Math.Abs(q[2]) <= size[2] && q[1] >= -Below && q[1] <= size[1];
        }

        public const double Below = 0.3;
    }

    public readonly List<Room> rooms = new();
    public readonly List<double[]> canopies = new();
}

public struct TownNow
{
    public double clock, hour, wet, stirred;
    public double? evening, air;
    public double over;
    public double[] from;
    public int jumps;
}

public struct TownStroke
{
    public int spot, take;
    public long k;
    public double start, along, pitch, loud;
}

public struct TownVoice
{
    public int sound, spot;
    public long k;
    public bool stroke;
    public string clip;
    public double[] at;
    public double loud, dull, wet, start, pitch;
    public int take;
    public string Key => stroke ? $"{sound} {spot} {k}" : $"{sound} {spot}";
}

public static class TownHearing
{
    public const int Most = 12, Salted = 97;
    public const double WallDulls = 0.75, DoorDulls = 0.35, Ahead = 0.25, Quietest = 0.004, AirUnknown = 0.5, WindOff = 2.0;

    static double Clamp(double v) => Math.Max(0.0, Math.Min(1.0, v));

    public static double Unit(int seed, long a, long b, int salt) => Luck(seed, unchecked((int)a), unchecked((int)b), salt);

    public static double Luck(int seed, int a, int b, int salt)
    {
        unchecked
        {
            uint h = (uint)seed * 374761393u ^ (uint)a * 668265263u ^ (uint)b * 1274126177u ^ (uint)salt * 1103515245u;
            h = (h ^ (h >> 15)) * 2246822519u;
            h = (h ^ (h >> 13)) * 3266489917u;
            return (h ^ (h >> 16)) / 4294967296.0;
        }
    }

    public static double ShareAt(double[][] hours, double hour)
    {
        if (hours == null) return 1.0;
        double h = (hour % 24.0 + 24.0) % 24.0;
        for (int i = 0; i < hours.Length; i++)
        {
            double[] a = hours[i], b = hours[(i + 1) % hours.Length];
            double lasts = (b[0] - a[0] + 24.0) % 24.0, gone = (h - a[0] + 24.0) % 24.0;
            if (lasts == 0.0) lasts = 24.0;
            if (gone <= lasts) return a[1] + (b[1] - a[1]) * gone / lasts;
        }
        return 0.0;
    }

    public static double Along(double[][] rows, double at)
    {
        if (at <= rows[0][0]) return rows[0][1];
        for (int i = 1; i < rows.Length; i++)
        {
            double[] a = rows[i - 1], b = rows[i];
            if (at < b[0]) return a[1] + (b[1] - a[1]) * (at - a[0]) / (b[0] - a[0]);
        }
        return rows[rows.Length - 1][1];
    }

    static double Blown(TownSounds.Sound s, TownNow now)
    {
        double share = s.over ? now.over : 1.0;
        if (s.air == null) return share;
        double air = now.air is { } a ? a : AirUnknown;
        return share * Clamp((air - s.air[0]) / (s.air[1] - s.air[0]));
    }

    public static double Fall(double near, double far, double d, double steep)
    {
        if (d >= far) return 0.0;
        double edge = Clamp((d - far * 0.6) / (far * 0.4));
        return (d <= near ? 1.0 : Math.Pow(near / d, steep)) * (1.0 - edge * edge * (3.0 - 2.0 * edge));
    }

    public static double Gain(double dull) => Math.Pow(10.0, Muffle.DownDb * dull / 20.0);

    public static double Cutoff(double dull) => Muffle.OpenHz * Math.Pow(Muffle.ShutHz / Muffle.OpenHz, dull);

    static double Far(double[] a, double[] b) => Math.Sqrt((a[0] - b[0]) * (a[0] - b[0]) + (a[1] - b[1]) * (a[1] - b[1]) + (a[2] - b[2]) * (a[2] - b[2]));

    static double Flat(double x, double z) => Math.Sqrt(x * x + z * z);

    static bool Crosses(TownShape.Room r, double[] a, double[] b, out double enter, out double leave)
    {
        double[] p = r.Inside(a), q = r.Inside(b);
        (enter, leave) = (0.0, 1.0);
        for (int i = 0; i < 3; i++)
        {
            double lo = i == 1 ? -TownShape.Room.Below : -r.size[i], hi = r.size[i], d = q[i] - p[i];
            if (Math.Abs(d) < 1e-6)
            {
                if (p[i] < lo || p[i] > hi) return false;
                continue;
            }
            double s = (lo - p[i]) / d, t = (hi - p[i]) / d;
            enter = Math.Max(enter, Math.Min(s, t));
            leave = Math.Min(leave, Math.Max(s, t));
        }
        return enter < leave;
    }

    static double DoorOff(TownShape.Room r, double[] p)
    {
        double best = 9.0;
        foreach (var d in r.doors) best = Math.Min(best, Far(d, p));
        return best;
    }

    public static double Dulled(TownShape shape, double[] ear, double[] at)
    {
        double walls = 0.0;
        foreach (var r in shape.rooms)
        {
            if (!Crosses(r, ear, at, out double enter, out double leave)) continue;
            foreach (double t in new[] { enter, leave })
            {
                if (t <= 0.0 || t >= 1.0) continue;
                double door = DoorOff(r, new[] { ear[0] + (at[0] - ear[0]) * t, ear[1] + (at[1] - ear[1]) * t, ear[2] + (at[2] - ear[2]) * t });
                if (r.Holds(ear)) door = Math.Min(door, DoorOff(r, ear));
                walls += DoorDulls + (1.0 - DoorDulls) * Clamp((door - 0.8) / 2.6);
            }
            if (walls * WallDulls >= 1.0) return 1.0;
        }
        return walls * WallDulls;
    }

    public static (int cap, double under) CapOver(TownShape shape, double[] ear)
    {
        int best = -1;
        double under = 0.0;
        for (int i = 0; i < shape.canopies.Count; i++)
        {
            var c = shape.canopies[i];
            if (c[1] < ear[1] + 1.0) continue;
            double share = Clamp((1.25 - Flat(c[0] - ear[0], c[2] - ear[2]) / c[3]) / 0.65);
            if (share > under) (best, under) = (i, share);
        }
        return (best, under);
    }

    static double[] NearestOn(double[][] line, double[] p)
    {
        var best = line[0];
        double least = double.PositiveInfinity;
        for (int i = 1; i < line.Length; i++)
        {
            double[] a = line[i - 1], b = line[i];
            double x = b[0] - a[0], y = b[1] - a[1], z = b[2] - a[2], whole = x * x + z * z, t = Clamp(((p[0] - a[0]) * x + (p[2] - a[2]) * z) / (whole == 0.0 ? 1.0 : whole));
            var q = new[] { a[0] + x * t, a[1] + y * t, a[2] + z * t };
            double off = Far(q, p);
            if (off < least) (best, least) = (q, off);
        }
        return best;
    }

    public static double OffLine(double[][] line, double[] p) => Far(NearestOn(line, p), p);

    public static double WindAt(double clock) => 0.62 + 0.24 * Math.Sin(clock * 0.19 + 1.7 * Math.Sin(clock * 0.037)) + 0.14 * Math.Sin(clock * 0.43 + 2.0);

    public static List<TownStroke> Strokes(TownSounds town, int i, int spot, double from, double to, TownNow now, double there = 1.0)
    {
        var s = town.sounds[i];
        var found = new List<TownStroke>();
        long own = i * Salted + spot;
        var path = s.paths?[spot];
        double on = path != null ? Far(path[0], path[1]) / s.pace : s.bout != null ? s.bout[0] : 0.0, round = on > 0.0 ? on + (s.rests >= 0.0 ? s.rests : s.bout[1]) : 0.0;
        double share = ShareAt(s.hours, now.hour) * (s.wet != null ? s.wet[0] + (s.wet[1] - s.wet[0]) * now.wet : 1.0) * (s.stirred ? now.stirred : 1.0) * there;
        int half = town.clips[s.clip].takes.Length >> 1;
        double low = s.pitch != null ? s.pitch[0] : 0.95, high = s.pitch != null ? s.pitch[1] : 1.06;
        for (long k = (long)Math.Floor(from / s.every) - 1; k * s.every <= to; k++)
        {
            double start = (k + s.loose * Unit(town.seed, own, k, 1)) * s.every;
            if (start < from || start > to) continue;
            double along = 0.0, chance = Unit(town.seed, own, k, 2);
            if (round > 0.0)
            {
                double run = start + round * Unit(town.seed, own, 0, 3);
                long bout = (long)Math.Floor(run / round);
                along = (run - bout * round) / on;
                if (along > 1.0) continue;
                if (Unit(town.seed, own, bout, 4) < 0.5) along = 1.0 - along;
                chance = Unit(town.seed, own, bout, 5);
            }
            if (chance >= share) continue;
            found.Add(new TownStroke
            {
                spot = spot, k = k, start = start, along = along,
                take = half > 0 ? (int)(k & 1) * half + (int)Math.Floor(Unit(town.seed, own, k, 6) * half) : 0,
                pitch = low + (high - low) * Unit(town.seed, own, k, 7), loud = 0.72 + 0.28 * Unit(town.seed, own, k, 8),
            });
        }
        return found;
    }

    static double[] Round(TownSounds town, TownSounds.Sound s, long own, TownStroke? struck, double[] ear, TownNow now)
    {
        if (s.scattered > 0.0 && struck is { } k)
        {
            double way = 2.0 * Math.PI * Unit(town.seed, own, k.k, 9), off = s.scattered * (1.0 + 1.5 * Unit(town.seed, own, k.k, 11));
            return new[] { ear[0] + Math.Sin(way) * off, ear[1] + off * (0.9 * Unit(town.seed, own, k.k, 12) - 0.35), ear[2] + Math.Cos(way) * off };
        }
        return s.air == null || now.from == null ? ear : new[] { ear[0] + now.from[0] * WindOff, ear[1] + now.from[1] * WindOff, ear[2] + now.from[2] * WindOff };
    }

    static double[] PlaceOf(TownSounds town, TownSounds.Sound s, int spot, TownStroke stroke, double[] ear, int cap, TownShape shape)
    {
        if (s.at != null) return s.at[spot];
        if (s.line != null) return NearestOn(s.line, ear);
        if (s.paths != null)
        {
            double[] a = s.paths[spot][0], b = s.paths[spot][1];
            return new[] { a[0] + (b[0] - a[0]) * stroke.along, a[1] + (b[1] - a[1]) * stroke.along, a[2] + (b[2] - a[2]) * stroke.along };
        }
        if (cap < 0) return null;
        var c = shape.canopies[cap];
        if (s.place != "rim") return new[] { c[0] + (ear[0] - c[0]) * 0.6, c[1], c[2] + (ear[2] - c[2]) * 0.6 };
        double way = Math.Atan2(ear[2] - c[2], ear[0] - c[0]) + 2.4 * (Unit(town.seed, cap, stroke.k, 9) - 0.5);
        return new[] { c[0] + Math.Cos(way) * c[3], ear[1] - 1.4, c[2] + Math.Sin(way) * c[3] };
    }

    public static List<TownVoice> Heard(TownSounds town, TownShape shape, double[] ear, TownNow now)
    {
        var (cap, under) = CapOver(shape, ear);
        bool indoors = shape.rooms.Any(r => r.Holds(ear));
        var all = new List<TownVoice>();
        void Add(int i, int spot, TownStroke? struck, double share)
        {
            var s = town.sounds[i];
            bool round = s.place == "round", open = round || s.place == "canopy";
            var at = round ? Round(town, s, i * Salted + spot, struck, ear, now) : PlaceOf(town, s, spot, struck ?? default, ear, cap, shape);
            if (at == null) return;
            double loud = s.level * share * (struck?.loud ?? 1.0) * (open ? round ? 1.0 : under : Fall(s.near, s.far, Far(at, ear), s.steep)) * (s.wind ? WindAt(now.clock) : 1.0) * Blown(s, now);
            if (loud < Quietest) return;
            double dull = open ? indoors ? 0.75 : 0.0 : Dulled(shape, ear, at);
            bool together = !indoors && cap >= 0 && !open && Flat(at[0] - shape.canopies[cap][0], at[2] - shape.canopies[cap][2]) < shape.canopies[cap][3];
            loud *= Gain(dull) * (together ? 1.0 + 0.25 * under : 1.0);
            if (loud < Quietest) return;
            double wet = open ? 0.0 : indoors ? 0.12 : 0.06 + (together ? 0.3 : 0.1) * under;
            all.Add(new TownVoice { sound = i, spot = spot, k = struck?.k ?? 0, stroke = struck != null, clip = s.clip, at = at, loud = loud, dull = dull, wet = wet, start = struck?.start ?? 0.0, pitch = struck?.pitch ?? 1.0, take = struck?.take ?? 0 });
        }
        for (int i = 0; i < town.sounds.Count; i++)
        {
            var s = town.sounds[i];
            if (s.walks != null) continue;
            var clip = town.clips[s.clip];
            if (!double.IsNaN(s.when))
            {
                double into = now.evening is { } gone ? gone - s.when : double.NegativeInfinity;
                if (into > -Ahead && into < clip.takes[0][1]) Add(i, 0, new TownStroke { k = now.jumps, start = now.clock - into, pitch = 1.0, loud = 1.0 }, 1.0);
                continue;
            }
            double there = s.high != null ? Along(s.high, ear[1]) : 1.0;
            if (there <= 0.0) continue;
            for (int spot = 0; spot < s.Spots; spot++)
            {
                if (clip.Loops)
                {
                    Add(i, spot, null, ShareAt(s.hours, now.hour) * (s.wet != null ? s.wet[0] + (s.wet[1] - s.wet[0]) * now.wet : 1.0) * there);
                    continue;
                }
                double lasts = clip.takes.Max(t => t[1]) * 1.3;
                foreach (var k in Strokes(town, i, spot, now.clock - lasts, now.clock + Ahead, now, there))
                    if (k.start + clip.takes[k.take][1] / k.pitch > now.clock) Add(i, spot, k, 1.0);
            }
        }
        return all.OrderByDescending(v => v.loud).ThenBy(v => v.Key, StringComparer.Ordinal).Take(Most).ToList();
    }
}
