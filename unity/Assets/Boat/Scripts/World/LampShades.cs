using System;
using System.Collections.Generic;
using UnityEngine;

// What throws a shade by lamplight and which lamps throw it (-shade-by-lamplight, #1739), with no Unity component: everybody who draws things hands their shapes here once (Stands, with the frame they move with) or each frame (Moves: people), LampShadesShown hands the lamps that burn, and Laid says for the eye which eight lamps get their shade drawn and which twelve shapes each: those that hide most of the lamp from the ground round it. A lamp with a true shadow of its own is never handed in.
public static class LampShades
{
    public const string Flag = "-shade-by-lamplight";
    public const float Seen = 40f, Thrown = 4.6f, HeldOn = 0.12f, OwnRound = 0.4f, OwnWithin = 0.55f, OwnUnder = 1.1f, Spread = 0.4f;

    public sealed class Standing
    {
        public ShadeShape[] shapes;
        public Func<(Vector3 at, Quaternion turn)> frame;
        public Func<bool> there;
        public Dictionary<(int, int, int), List<int>> cells;
        public readonly List<int> tall = new();
    }

    public readonly struct Lamp
    {
        public readonly Vector3 at;
        public readonly float reach, bright;

        public Lamp(Vector3 at, float reach, float bright)
        {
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
        public readonly Vector4[] a = new Vector4[LampShade.Lamps * LampShade.Shapes], b = new Vector4[LampShade.Lamps * LampShade.Shapes], c = new Vector4[LampShade.Lamps * LampShade.Shapes], round = new Vector4[LampShade.Lamps * LampShade.Shapes];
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

    static bool ItsOwn(Vector3 lamp, in ShadeShape s)
    {
        var to = s.Middle - lamp;
        return to.x * to.x + to.z * to.z < OwnWithin * OwnWithin && to.y > -OwnUnder;
    }

    static void Weigh(Vector3 lamp, in ShadeShape s)
    {
        float hides = Hides(lamp, s);
        if (hides <= 1e-4f || choice.found == LampShade.Shapes && hides <= choice.best[choice.found - 1]) return;
        int slot = choice.found < LampShade.Shapes ? choice.found++ : choice.found - 1;
        for (; slot > 0 && choice.best[slot - 1] < hides; slot--) (choice.best[slot], choice.picked[slot]) = (choice.best[slot - 1], choice.picked[slot - 1]);
        (choice.best[slot], choice.picked[slot]) = (hides, s);
    }

    public static void Lay(IReadOnlyList<Lamp> lamps, Vector3 eye, Drawn into)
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
        foreach (var (_, l) in choice.order)
        {
            if (into.lamps == LampShade.Lamps) break;
            var lamp = lamps[l];
            choice.found = 0;
            foreach (var s in standing.Values) From(s, lamp.at);
            foreach (var s in choice.now) Weigh(lamp.at, s);
            if (choice.found == 0) continue;
            int n = into.lamps++;
            into.at[n] = new Vector4(lamp.at.x, lamp.at.y, lamp.at.z, choice.found);
            into.of[n] = new Vector4(lamp.reach, 0f, 0f, 0f);
            for (int k = 0; k < choice.found; k++)
            {
                int at = n * LampShade.Shapes + k;
                into.round[at] = choice.picked[k].Around;
                (into.a[at], into.b[at], into.c[at]) = (choice.picked[k].a, choice.picked[k].b, choice.picked[k].Box ? choice.picked[k].c : new Vector4(choice.picked[k].Foot, 0f, 0f, 0f));
            }
            into.shapes += choice.found;
        }
    }

    static void From(Standing s, Vector3 lamp)
    {
        if (s.there != null && !s.there()) return;
        var (at, turn) = s.frame();
        var own = Quaternion.Inverse(turn) * (lamp - at);
        var c = CellOf(own);
        foreach (int i in s.tall)
            if (Hides(own, s.shapes[i]) > 0f) Weigh(lamp, s.shapes[i].Moved(at, turn));
        for (int k = 0; k < Around * Around * Around; k++)
        {
            if (!s.cells.TryGetValue((c.Item1 + k % Around - Around / 2, c.Item2 + k / Around % Around - Around / 2, c.Item3 + k / (Around * Around) - Around / 2), out var held)) continue;
            foreach (int i in held)
                if (Hides(own, s.shapes[i]) > 0f) Weigh(lamp, s.shapes[i].Moved(at, turn));
        }
    }
}
