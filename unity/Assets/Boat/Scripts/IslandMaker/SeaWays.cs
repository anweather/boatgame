using System.Collections.Generic;
using UnityEngine;

// Lays a sea lane's way (#1558, D29): the shortest way over the sea from one city's island to another's that keeps Clear (400 m) off every island's reach, by the islands' circles alone and no island made. The shortest way round circles is straight legs that touch them and arcs along them, so it goes by the shorter side of each and every turn is an arc no tighter than the circle it rounds. It is searched from the start outward, the nearest guess first (each place reached is a circle touched, going round it one way or the other), among the islands a way 1.02 times the straight line could touch, then 1.1 and 1.6: a way found no longer than that is the shortest there is, whatever lies outside. It begins and ends where it leaves the two cities' own circles for good. Where the circles leave no way, they are drawn in to the next of Clears, never under the islands' own reach.
public readonly struct SeaCircle
{
    public readonly Vector2 at;
    public readonly float reach;

    public SeaCircle(Vector2 at, float reach)
    {
        this.at = at;
        this.reach = reach;
    }
}

public static class SeaWays
{
    public const float Clear = 400f, Touch = 0.5f, LookBack = 10f;

    public static readonly float[] Clears = { Clear, 200f, 100f, 25f }, LongerTimes = { 1.02f, 1.1f, 1.6f };

    public static SeaWay Lay(SeaCircle from, SeaCircle to, IReadOnlyList<SeaCircle> others)
    {
        var goal = World.Offset(from.at, to.at);
        foreach (float clear in Clears)
        {
            var legs = Shortest(from, to, others, clear);
            if (legs == null) continue;
            Trim(legs, goal, to.reach + clear, false);
            Trim(legs, Vector2.zero, from.reach + clear, true);
            if (legs.Count > 0) return new SeaWay(from.at, legs, clear);
        }
        return null;
    }

    static List<SeaLeg> Shortest(SeaCircle from, SeaCircle to, IReadOnlyList<SeaCircle> others, float clear)
    {
        foreach (float longer in LongerTimes)
        {
            var search = new Search(from, to, others, clear, longer);
            var legs = search.Find(out float length);
            if (legs != null && length <= search.goal.magnitude * longer) return legs;
        }
        return null;
    }

    static void Trim(List<SeaLeg> legs, Vector2 centre, float radius, bool start)
    {
        int step = start ? -1 : 1, i = start ? legs.Count - 1 : 0;
        for (; i >= 0 && i < legs.Count; i += step)
        {
            var leg = legs[i];
            if (!leg.Within(centre, radius, out float first, out float last)) continue;
            float cut = start ? last : first;
            bool Inside(float metres) => (leg.At(metres, out _) - centre).sqrMagnitude < radius * radius;
            if (leg.Turns)
            {
                cut = start ? leg.length : 0f;
                while (cut >= 0f && cut <= leg.length && !Inside(cut)) cut += step * LookBack;
                if (cut < 0f || cut > leg.length) continue;
                float outside = Mathf.Clamp(cut - step * LookBack, 0f, leg.length);
                for (int k = 0; k < 16; k++)
                {
                    float middle = 0.5f * (cut + outside);
                    if (Inside(middle)) cut = middle;
                    else outside = middle;
                }
                cut = outside;
            }
            legs[i] = start ? leg.Cut(cut, leg.length) : leg.Cut(0f, cut);
            if (start) legs.RemoveRange(0, i);
            else legs.RemoveRange(i + 1, legs.Count - i - 1);
            return;
        }
    }

    sealed class Search
    {
        struct Reached
        {
            public int circle, side, before;
            public float arrives, bearing, leg, sweep, sailed, guess;
        }

        public readonly Vector2 goal;
        readonly List<Vector2> at = new();
        readonly List<float> radius = new();
        readonly List<Reached> reached = new();
        readonly List<int> open = new();
        readonly HashSet<(int from, int to)> settled = new();
        readonly List<(float centre, float half)>[] overlaps;
        const int Start = -1, Goal = -2;

        public Search(SeaCircle from, SeaCircle to, IReadOnlyList<SeaCircle> others, float clear, float longer)
        {
            goal = World.Offset(from.at, to.at);
            float straight = goal.magnitude;
            foreach (var other in others)
            {
                var off = World.Offset(from.at, other.at);
                float r = other.reach + clear;
                if (off.magnitude + (off - goal).magnitude - 2f * r > straight * longer) continue;
                at.Add(off);
                radius.Add(r);
            }
            overlaps = new List<(float, float)>[at.Count];
        }

        public List<SeaLeg> Find(out float length)
        {
            length = 0f;
            for (int k = 0; k < at.Count; k++)
                if (at[k].magnitude < radius[k] || (at[k] - goal).magnitude < radius[k]) return null;
            Leave(-1);
            while (open.Count > 0)
            {
                int next = Nearest();
                var r = reached[next];
                length = r.sailed;
                if (r.circle == Goal) return Legs(next);
                int key = Node(r.circle, r.side), before = r.before;
                int whence = before < 0 ? -1 : Node(reached[before].circle, reached[before].side);
                if (!settled.Add((whence, key))) continue;
                Leave(next);
            }
            return null;
        }

        static int Node(int circle, int side) => circle * 2 + (side > 0 ? 1 : 0);

        int Nearest()
        {
            int best = 0;
            for (int k = 1; k < open.Count; k++)
                if (reached[open[k]].guess < reached[open[best]].guess) best = k;
            int next = open[best];
            open[best] = open[open.Count - 1];
            open.RemoveAt(open.Count - 1);
            return next;
        }

        void Leave(int before)
        {
            Try(before, Goal, 0);
            for (int k = 0; k < at.Count; k++)
            {
                Try(before, k, 1);
                Try(before, k, -1);
            }
        }

        void Try(int before, int circle, int side)
        {
            var from = before < 0 ? new Reached { circle = Start } : reached[before];
            if (circle == from.circle) return;
            var c0 = from.circle == Start ? Vector2.zero : at[from.circle];
            float r0 = from.circle == Start ? 0f : radius[from.circle];
            var c1 = circle == Goal ? goal : at[circle];
            float r1 = circle == Goal ? 0f : radius[circle];
            var d = c1 - c0;
            float apart = d.magnitude, across = side * r1 - from.side * r0;
            if (apart <= Mathf.Abs(across) || apart < 1e-3f) return;
            float turned = Mathf.Asin(across / apart), bearing = Mathf.Atan2(d.y, d.x) - turned, leg = apart * Mathf.Cos(turned);
            float sweep = 0f;
            if (from.side != 0)
            {
                sweep = Round((bearing - from.side * Mathf.PI * 0.5f - from.arrives) * from.side);
                if (Mathf.PI * 2f - sweep < 1e-4f) sweep = 0f;
                if (!Along(from.circle, from.arrives, sweep, from.side)) return;
            }
            var starts = c0 + r0 * SeaLeg.Toward(bearing - from.side * Mathf.PI * 0.5f);
            var ends = c1 + r1 * SeaLeg.Toward(bearing - side * Mathf.PI * 0.5f);
            if (!Open(starts, ends, from.circle, circle)) return;
            float sailed = from.sailed + r0 * sweep + leg;
            open.Add(reached.Count);
            reached.Add(new Reached { circle = circle, side = side, before = before, arrives = bearing - side * Mathf.PI * 0.5f, bearing = bearing, leg = leg, sweep = sweep, sailed = sailed, guess = sailed + (goal - ends).magnitude });
        }

        static float Round(float angle)
        {
            angle %= Mathf.PI * 2f;
            return angle < 0f ? angle + Mathf.PI * 2f : angle;
        }

        bool Open(Vector2 a, Vector2 b, int from, int to)
        {
            var d = b - a;
            float long2 = Mathf.Max(d.sqrMagnitude, 1e-6f);
            for (int k = 0; k < at.Count; k++)
            {
                if (k == from || k == to) continue;
                float t = Mathf.Clamp01(Vector2.Dot(at[k] - a, d) / long2), r = radius[k] - Touch;
                if ((a + d * t - at[k]).sqrMagnitude < r * r) return false;
            }
            return true;
        }

        bool Along(int circle, float from, float sweep, int side)
        {
            foreach (var (centre, half) in overlaps[circle] ??= Overlaps(circle))
            {
                if (half >= Mathf.PI) return false;
                float into = Round((centre - from) * side);
                if (into < sweep) return false;
            }
            return true;
        }

        List<(float, float)> Overlaps(int circle)
        {
            var found = new List<(float, float)>();
            float r = radius[circle];
            for (int k = 0; k < at.Count; k++)
            {
                if (k == circle) continue;
                var d = at[k] - at[circle];
                float apart = d.magnitude, other = radius[k] - Touch;
                if (apart >= r + other || apart + other <= r) continue;
                if (apart + r <= other) found.Add((0f, Mathf.PI));
                else found.Add((Mathf.Atan2(d.y, d.x), Mathf.Acos(Mathf.Clamp((r * r + apart * apart - other * other) / (2f * r * apart), -1f, 1f))));
            }
            return found;
        }

        List<SeaLeg> Legs(int last)
        {
            var legs = new List<SeaLeg>();
            for (int n = last; n >= 0; n = reached[n].before)
            {
                var r = reached[n];
                var from = r.before < 0 ? new Reached { circle = Start } : reached[r.before];
                var starts = from.side == 0 ? Vector2.zero : at[from.circle] + radius[from.circle] * SeaLeg.Toward(r.bearing - from.side * Mathf.PI * 0.5f);
                legs.Add(SeaLeg.Straight(starts, r.bearing, r.leg));
                if (from.side != 0 && r.sweep * radius[from.circle] > 0.01f) legs.Add(SeaLeg.Arc(at[from.circle], radius[from.circle], from.arrives, r.sweep, from.side));
            }
            legs.Reverse();
            return legs;
        }
    }
}
