using System.Collections.Generic;
using UnityEngine;

// The way from a door down or up to its street (#1785): a paved slope where the ground lies no steeper than a path can (PathMost), and flights of steps where it is, never over the door's sill: the door's floor is raised first to where such a way can start from it (Floor). A way is a list of pieces from the door out, each level or sloping, laid as closed stone down into the ground, and its flights as boxes a foot climbs.
public static class CityDoorSteps
{
    public const float PathMost = 0.22f, Riser = 0.18f, RiserMost = 0.24f, Tread = 0.3f, Steepest = Riser / Tread, Slope = 0.6f, Look = 3f, LookFar = 8f, Fine = 0.1f, Climb = RiserMost / Tread * 0.9f, Wide = 1.3f, Sink = 0.25f, Lift = CityPaving.Above + CityPaving.WornLift, Under = 0.01f, Off = 0.02f;

    public readonly struct Piece
    {
        public readonly float from, to, y0, y1;

        public Piece(float from, float to, float y0, float y1) => (this.from, this.to, this.y0, this.y1) = (from, to, y0, y1);

        public bool Step => y0 == y1;
    }

    public static float Highest(Vector2 door, Vector2 front, float t, System.Func<Vector2, float> ground)
    {
        var m = door + front * t;
        var side = new Vector2(front.y, -front.x) * (Wide * 0.5f);
        return Mathf.Max(ground(m), Mathf.Max(ground(m - side), ground(m + side))) + Lift;
    }

    public static float Stands(List<Piece> way, Vector2 door, Vector2 front, System.Func<Vector2, float> ground)
    {
        float most = 0f;
        foreach (var p in way)
            if (p.from > Look * 0.5f) most = Mathf.Max(most, Mathf.Min(p.y0, p.y1) - ground(door + front * ((p.from + p.to) * 0.5f)));
        return most;
    }

    static float Lowest(Vector2 door, Vector2 front, float t, System.Func<Vector2, float> ground)
    {
        var m = door + front * t;
        var side = new Vector2(front.y, -front.x) * (Wide * 0.5f);
        return Mathf.Min(ground(m), Mathf.Min(ground(m - side), ground(m + side)));
    }

    public static float Floor(Vector2 door, Vector2 front, float floor, System.Func<Vector2, float> ground)
    {
        for (float t = 0f; t <= LookFar; t += Fine) floor = Mathf.Max(floor, Highest(door, front, t, ground) - Steepest * Mathf.Min(Look, Mathf.Max(0f, t - Tread - Fine)) - Climb * Mathf.Max(0f, t - Look));
        return floor;
    }

    static float Wanted(Vector2 door, Vector2 front, float t, float length, System.Func<Vector2, float> ground)
    {
        float most = Highest(door, front, t, ground);
        for (float s = t + Fine; s <= Mathf.Min(length, t + Look); s += Fine) most = Mathf.Max(most, Highest(door, front, s, ground) - Climb * (s - t));
        return most;
    }

    public static List<Piece> Way(Vector2 door, Vector2 front, float floor, float length, System.Func<Vector2, float> ground)
    {
        var way = new List<Piece>();
        float t = Off, y = floor, riser = Mathf.Clamp(Mathf.Abs(floor - Highest(door, front, length, ground)) / Mathf.Max(Tread, length) * Tread * 1.1f, Riser, RiserMost);
        while (t < length - 0.01f)
        {
            float far = Mathf.Min(length, t + Slope), aim = Wanted(door, front, far, length, ground);
            if (Mathf.Abs(aim - y) <= PathMost * (far - t) && Clear(door, front, t, far, y, aim, ground))
            {
                way.Add(new Piece(t, far, y, aim));
                (t, y) = (far, aim);
                continue;
            }
            float to = Mathf.Min(length, t + Tread), here = Mathf.Max(Highest(door, front, t, ground), Wanted(door, front, to, length, ground));
            y += Mathf.Clamp(here - y, -riser, here - y > riser * 1.5f ? RiserMost : riser);
            y = Mathf.Max(y, here - riser);
            way.Add(new Piece(t, to, y, y));
            t = to;
        }
        return way;
    }

    static bool Clear(Vector2 door, Vector2 front, float from, float to, float y0, float y1, System.Func<Vector2, float> ground)
    {
        float middle = (from + to) * 0.5f;
        return (y0 + y1) * 0.5f >= Highest(door, front, middle, ground) - Lift * 0.8f;
    }

    public static void Lay(CityPaving.Skin into, List<Piece> way, Vector2 door, Vector2 front, System.Func<Vector2, float> ground)
    {
        var side = new Vector2(front.y, -front.x);
        Vector3 At(float t, float across, float y)
        {
            var p = door + front * t + side * across;
            return new Vector3(p.x, y, p.y);
        }
        float half = Wide * 0.5f, before = float.NaN;
        for (int i = 0; i < way.Count; i++)
        {
            var w = way[i];
            float foot0 = Mathf.Min(Lowest(door, front, w.from, ground), w.y0) - Sink, foot1 = Mathf.Min(Lowest(door, front, w.to, ground), w.y1) - Sink;
            Quad(into, At(w.from, -half, w.y0), At(w.to, -half, w.y1), At(w.to, half, w.y1), At(w.from, half, w.y0), true, front);
            Quad(into, At(w.from, -half, foot0), At(w.to, -half, foot1), At(w.to, -half, w.y1), At(w.from, -half, w.y0), false, front);
            Quad(into, At(w.to, half, foot1), At(w.from, half, foot0), At(w.from, half, w.y0), At(w.to, half, w.y1), false, front);
            if (!float.IsNaN(before) && Mathf.Abs(before - w.y0) > 0.005f)
            {
                float low = Mathf.Min(before, w.y0), high = Mathf.Max(before, w.y0);
                if (before > w.y0) Quad(into, At(w.from, -half, low), At(w.from, half, low), At(w.from, half, high), At(w.from, -half, high), false, front);
                else Quad(into, At(w.from, half, low), At(w.from, -half, low), At(w.from, -half, high), At(w.from, half, high), false, front);
            }
            before = w.y1;
            if (i == way.Count - 1) Quad(into, At(w.to, -half, foot1), At(w.to, half, foot1), At(w.to, half, w.y1), At(w.to, -half, w.y1), false, front);
        }
    }

    static void Quad(CityPaving.Skin into, Vector3 a, Vector3 b, Vector3 c, Vector3 d, bool flat, Vector2 front)
    {
        int first = into.Count;
        foreach (var p in new[] { a, b, c, d })
        {
            into.vertices.Add(p);
            into.uvs.Add(CityPaving.Tiled(flat ? new Vector2(p.x, p.z) : new Vector2(p.x + p.z, p.y)));
        }
        bool up = !flat || Vector3.Cross(b - a, c - a).y > 0f;
        into.triangles.AddRange(up ? new[] { first, first + 1, first + 2, first, first + 2, first + 3 } : new[] { first, first + 2, first + 1, first, first + 3, first + 2 });
    }

    public static List<(Vector3 centre, Vector3 size, Quaternion turn)> Solid(List<Piece> way, Vector2 door, Vector2 front, Vector3 corner, Quaternion turn)
    {
        var solid = new List<(Vector3, Vector3, Quaternion)>();
        var back = Quaternion.Inverse(turn);
        for (int i = 0; i < way.Count;)
        {
            int j = i;
            bool steps = way[i].Step;
            while (j + 1 < way.Count && way[j + 1].Step == steps && (steps ? Along(way, i, j + 1) : Mathf.Abs(Grade(way[j + 1]) - Grade(way[i])) < 0.04f)) j++;
            float from = way[i].from, to = way[j].to, y0 = way[i].y0, y1 = way[j].y1, run = to - from, fall = y0 - y1, long_ = Mathf.Sqrt(run * run + fall * fall), thick = 0.2f;
            float down = Mathf.Atan2(fall, run);
            var middle = door + front * ((from + to) * 0.5f);
            var world = new Vector3(middle.x, (y0 + y1) * 0.5f - Mathf.Cos(down) * thick * 0.5f, middle.y) - new Vector3(front.x, 0f, front.y) * (Mathf.Sin(down) * thick * 0.5f);
            solid.Add((back * (world - corner), new Vector3(Wide, thick, long_), Quaternion.Euler(-down * Mathf.Rad2Deg, 0f, 0f)));
            i = j + 1;
        }
        return solid;
    }

    static bool Along(List<Piece> way, int first, int last)
    {
        float from = way[first].from, run = way[last].to - from, y0 = way[first].y0, y1 = way[last].y1;
        for (int i = first; i <= last; i++)
            if (Mathf.Abs(Mathf.Lerp(y0, y1, ((way[i].from + way[i].to) * 0.5f - from) / run) - way[i].y0) > Riser * 0.6f) return false;
        return true;
    }

    static float Grade(Piece p) => (p.y1 - p.y0) / Mathf.Max(0.01f, p.to - p.from);
}
