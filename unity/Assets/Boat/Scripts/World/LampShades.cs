using System;
using System.Collections.Generic;
using UnityEngine;

// What throws a shade by lamplight and which lamps throw it (-shade-by-lamplight, #1739), with no Unity component: everybody who draws things hands their shapes here once (Stands, with the frame they move with) or each frame (Moves: people), LampShadesShown hands the lamps that burn, and Laid says for the eye which eight lamps get their shade drawn and which twelve shapes each: those that hide most of the lamp from the ground round it. A lamp with a true shadow of its own is never handed in.
public static class LampShades
{
    public const string Flag = "-shade-by-lamplight";
    public const float Seen = LampShade.Seen, Thrown = 4.6f, HeldOn = 0.12f, OwnRound = 0.4f, OwnWithin = 0.55f, OwnUnder = 1.1f, Spread = 0.4f, FireStirs = 0.05f, LampStirs = 0.008f, PeopleFirst = 4f, FadesOver = 0.3f;

    public sealed class Standing
    {
        public ShadeShape[] shapes;
        public Func<(Vector3 at, Quaternion turn)> frame;
        public Func<bool> there;
        public Dictionary<(int, int, int), List<int>> cells;
        public readonly List<int> tall = new();
        public readonly Dictionary<(int, int, int), int[]> near = new();
    }

    public readonly struct Lamp
    {
        public readonly Vector3 at;
        public readonly float reach, bright, stirs;

        public Lamp(Vector3 at, float reach, float bright, float stirs = LampStirs)
        {
            this.stirs = stirs;
            this.at = at;
            this.reach = reach;
            this.bright = bright;
        }
    }

    sealed class Choice
    {
        public readonly List<ShadeShape> now = new();
        public readonly List<(float key, int lamp)> order = new();
        public readonly float[] best = new float[LampShade.Shapes];
        public readonly ShadeShape[] picked = new ShadeShape[LampShade.Shapes];
        public int found;
    }

    public sealed class Drawn
    {
        public readonly Vector4[] at = new Vector4[LampShade.Lamps], of = new Vector4[LampShade.Lamps];
        public readonly Vector4[] a = new Vector4[LampShade.Lamps * LampShade.Shapes], b = new Vector4[LampShade.Lamps * LampShade.Shapes], c = new Vector4[LampShade.Lamps * LampShade.Shapes];
        public readonly Vector4[] ways = new Vector4[LampShade.Lamps * LampShade.Ways * LampShade.Ways / 4];
        public readonly float[] bright = new float[LampShade.Lamps];
        public int lamps, shapes;
    }

    static readonly Dictionary<object, Standing> standing = new();
    static readonly Dictionary<object, Action<List<ShadeShape>>> moving = new();
    static readonly Choice choice = new();
    const float Cell = 3.4f;
    const int Around = 5;

    public static readonly bool Switched = CommandLine.Has(Flag);

    public static bool Any => standing.Count + moving.Count > 0;

    public static void Stands(object key, ShadeShape[] shapes, Func<(Vector3 at, Quaternion turn)> frame, Func<bool> there = null)
    {
        var cells = new Dictionary<(int, int, int), List<int>>();
        var made = standing[key] = new Standing { shapes = shapes, frame = frame, there = there, cells = cells };
        for (int i = 0; i < shapes.Length; i++)
        {
            if (shapes[i].Round > Cell)
            {
                made.tall.Add(i);
                continue;
            }
            var c = CellOf(shapes[i].Middle);
            if (!cells.TryGetValue(c, out var held)) cells[c] = held = new List<int>();
            held.Add(i);
        }
    }

    public static void Moves(object key, Action<List<ShadeShape>> shapes) => moving[key] = shapes;

    public static void Gone(object key)
    {
        standing.Remove(key);
        moving.Remove(key);
    }

    static (int, int, int) CellOf(Vector3 v) => (Mathf.FloorToInt(v.x / Cell), Mathf.FloorToInt(v.y / Cell), Mathf.FloorToInt(v.z / Cell));

    public static float Hides(Vector3 lamp, in ShadeShape s)
    {
        float apart = s.Apart(lamp), round = s.Round;
        if (apart > Thrown || apart < HeldOn || round < OwnRound && ItsOwn(lamp, s)) return 0f;
        float broad = Mathf.Min(s.Broad, 0.8f), far = apart + broad * 0.5f, hides = broad / (far * far + Spread) * Mathf.Clamp01((Thrown - apart) / 1.5f);
        return s.Lowest > lamp.y ? 0f : hides;
    }

    public static Vector3 Stirred(Vector3 at, float stirs, float time)
    {
        float t = time + at.x * 1.7f + at.z * 2.3f;
        return new Vector3(Mathf.Sin(t * 2.9f) + 0.6f * Mathf.Sin(t * 5.3f + 1f), 0.8f * Mathf.Sin(t * 3.7f + 2f), Mathf.Sin(t * 3.3f + 4f) + 0.6f * Mathf.Sin(t * 6.1f)) * (stirs * 0.6f);
    }

    readonly struct Cone
    {
        readonly float x, y, z, cos, sin;

        public Cone(float u, float v, float half)
        {
            var middle = LampShade.WayOut(u, v);
            float wide = 0f;
            for (int c = 0; c < 9; c++) wide = Mathf.Max(wide, Vector3.Angle(middle, LampShade.WayOut(u + (c % 3 - 1) * half, v + (c / 3 - 1) * half)) * Mathf.Deg2Rad);
            (x, y, z, cos, sin) = (middle.x, middle.y, middle.z, Mathf.Cos(wide + CellMore), Mathf.Sin(wide + CellMore));
        }

        public bool Meets(float tx, float ty, float tz, float sine, float cosine) => cosine * cos - sine * sin < tx * x + ty * y + tz * z;
    }

    sealed class Cells
    {
        const int Block = 4, Blocks = LampShade.Ways / Block;
        readonly Cone[] fine = new Cone[LampShade.Ways * LampShade.Ways], coarse = new Cone[Blocks * Blocks];
        public readonly int[] held = new int[LampShade.Ways * LampShade.Ways];

        public Cells()
        {
            for (int i = 0; i < fine.Length; i++) fine[i] = new Cone(i % LampShade.Ways + 0.5f, i / LampShade.Ways + 0.5f, 0.5f);
            for (int i = 0; i < coarse.Length; i++) coarse[i] = new Cone((i % Blocks + 0.5f) * Block, (i / Blocks + 0.5f) * Block, Block * 0.5f);
        }

        public void Hold(Vector3 to, float round, int bit)
        {
            float far = to.magnitude;
            if (far <= round * 1.02f)
            {
                for (int i = 0; i < held.Length; i++) held[i] |= bit;
                return;
            }
            float sine = round / far, cosine = Mathf.Sqrt(1f - sine * sine), x = to.x / far, y = to.y / far, z = to.z / far;
            for (int b = 0; b < coarse.Length; b++)
                if (coarse[b].Meets(x, y, z, sine, cosine)) Within(b % Blocks * Block + b / Blocks * Block * LampShade.Ways, x, y, z, sine, cosine, bit);
        }

        void Within(int corner, float x, float y, float z, float sine, float cosine, int bit)
        {
            for (int k = 0; k < Block * Block; k++)
            {
                int i = corner + k % Block + k / Block * LampShade.Ways;
                if (fine[i].Meets(x, y, z, sine, cosine)) held[i] |= bit;
            }
        }
    }

    static readonly Cells cells = new();

    static void Wayed(Vector3 lamp, int n, Vector4[] ways)
    {
        Array.Clear(cells.held, 0, cells.held.Length);
        for (int k = 0; k < choice.found; k++) Held(lamp, choice.picked[k], 1 << k);
        for (int i = 0; i < cells.held.Length; i += 4) ways[(n * cells.held.Length + i) / 4] = new Vector4(cells.held[i], cells.held[i + 1], cells.held[i + 2], cells.held[i + 3]);
    }

    const int Along = 4;
    const float CellMore = 0.01f, Beyond = LampShade.Wide + 0.01f;

    static void Held(Vector3 lamp, in ShadeShape s, int bit)
    {
        Vector3 from = new Vector3(s.a.x, s.a.y, s.a.z) - lamp, along = new(s.b.x, s.b.y, s.b.z);
        if (!s.Box)
        {
            float length = Mathf.Max(along.magnitude, 1e-3f), near = Mathf.Clamp(-Vector3.Dot(from, along) / length, 0f, length), lo = Mathf.Max(near - Thrown, 0f), hi = Mathf.Min(near + Thrown, length);
            Row(from + along * (lo / length), along * ((hi - lo) / length), s.a.w, bit);
            return;
        }
        var other = new Vector3(s.c.x, s.c.y, s.c.z);
        var up = Vector3.Cross(other, along);
        if (s.a.w >= s.b.w && s.a.w >= s.c.w) Row(from - along * s.a.w, along * (2f * s.a.w), Mathf.Sqrt(s.b.w * s.b.w + s.c.w * s.c.w), bit);
        else if (s.c.w >= s.b.w) Row(from - other * s.c.w, other * (2f * s.c.w), Mathf.Sqrt(s.b.w * s.b.w + s.a.w * s.a.w), bit);
        else Row(from - up * s.b.w, up * (2f * s.b.w), Mathf.Sqrt(s.a.w * s.a.w + s.c.w * s.c.w), bit);
    }

    static void Row(Vector3 from, Vector3 along, float thick, int bit)
    {
        float length = along.magnitude;
        int many = Mathf.Clamp(Mathf.CeilToInt(length / Mathf.Max(2.5f * thick, 0.25f)), 1, Along);
        float step = length / many * 0.5f, round = Mathf.Sqrt(thick * thick + step * step) + Beyond;
        for (int i = 0; i < many; i++) cells.Hold(from + along * ((i + 0.5f) / many), round, bit);
    }

    static bool ItsOwn(Vector3 lamp, in ShadeShape s)
    {
        var to = s.Middle - lamp;
        return to.x * to.x + to.z * to.z < OwnWithin * OwnWithin && to.y > -OwnUnder;
    }

    static void Weigh(Vector3 lamp, in ShadeShape s, float first = 1f)
    {
        float hides = Hides(lamp, s) * first;
        if (hides <= 1e-4f || choice.found == LampShade.Shapes && hides <= choice.best[choice.found - 1]) return;
        int slot = choice.found < LampShade.Shapes ? choice.found++ : choice.found - 1;
        for (; slot > 0 && choice.best[slot - 1] < hides; slot--) (choice.best[slot], choice.picked[slot]) = (choice.best[slot - 1], choice.picked[slot - 1]);
        (choice.best[slot], choice.picked[slot]) = (hides, s);
    }

    public static void Lay(IReadOnlyList<Lamp> lamps, Vector3 eye, float time, Drawn into)
    {
        choice.order.Clear();
        for (int i = 0; i < lamps.Count; i++)
        {
            float far = (lamps[i].at - eye).magnitude;
            if (far < Seen + lamps[i].reach) choice.order.Add((far * far / Mathf.Max(lamps[i].reach * lamps[i].reach * lamps[i].bright, 0.01f), i));
        }
        choice.order.Sort((p, q) => p.key.CompareTo(q.key));
        choice.now.Clear();
        foreach (var m in moving.Values) m(choice.now);
        into.lamps = into.shapes = 0;
        for (int i = 0; i < LampShade.Lamps; i++) into.at[i] = into.of[i] = new Vector4(0f, 0f, 0f, 0f);
        float next = choice.order.Count > LampShade.Lamps ? choice.order[LampShade.Lamps].key : float.PositiveInfinity;
        foreach (var (key, l) in choice.order)
        {
            if (into.lamps == LampShade.Lamps || key >= next) break;
            var lamp = lamps[l];
            choice.found = 0;
            foreach (var s in standing.Values) From(s, lamp.at);
            foreach (var s in choice.now) Weigh(lamp.at, s, PeopleFirst);
            if (choice.found == 0) continue;
            int n = into.lamps++;
            into.at[n] = new Vector4(lamp.at.x, lamp.at.y, lamp.at.z, Mathf.Clamp01((next - key) / (FadesOver * Mathf.Min(next, 1e6f) + 1e-6f)));
            var stirred = Stirred(lamp.at, lamp.stirs, time);
            into.of[n] = new Vector4(Mathf.Min(lamp.reach, Thrown + 1f), stirred.x, stirred.y, stirred.z);
            for (int k = 0; k < choice.found; k++)
            {
                int at = n * LampShade.Shapes + k;
                (into.a[at], into.b[at], into.c[at]) = (choice.picked[k].a, choice.picked[k].b, choice.picked[k].Box ? choice.picked[k].c : new Vector4(choice.picked[k].Foot, 0f, 0f, 0f));
            }
            into.bright[n] = lamp.bright;
            Wayed(lamp.at, n, into.ways);
            into.shapes += choice.found;
        }
    }

    static void From(Standing s, Vector3 lamp)
    {
        if (s.there != null && !s.there()) return;
        var (at, turn) = s.frame();
        var own = Quaternion.Inverse(turn) * (lamp - at);
        var place = (Mathf.RoundToInt(own.x * PlaceFine), Mathf.RoundToInt(own.y * PlaceFine), Mathf.RoundToInt(own.z * PlaceFine));
        if (!s.near.TryGetValue(place, out var best))
        {
            if (s.near.Count > PlacesKept) s.near.Clear();
            s.near[place] = best = Best(s, own);
        }
        foreach (int i in best) Weigh(lamp, s.shapes[i].Moved(at, turn));
    }

    const float PlaceFine = 20f;
    const int PlacesKept = 400;

    static int[] Best(Standing s, Vector3 own)
    {
        var all = new List<(float hides, int i)>();
        void Take(int i)
        {
            float hides = Hides(own, s.shapes[i]);
            if (hides > 0f) all.Add((hides, i));
        }
        foreach (int i in s.tall) Take(i);
        var c = CellOf(own);
        for (int k = 0; k < Around * Around * Around; k++)
        {
            if (!s.cells.TryGetValue((c.Item1 + k % Around - Around / 2, c.Item2 + k / Around % Around - Around / 2, c.Item3 + k / (Around * Around) - Around / 2), out var held)) continue;
            foreach (int i in held) Take(i);
        }
        all.Sort((p, q) => q.hides.CompareTo(p.hides));
        var best = new int[Mathf.Min(all.Count, LampShade.Shapes)];
        for (int i = 0; i < best.Length; i++) best[i] = all[i].i;
        return best;
    }
}
