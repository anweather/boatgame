using System.Collections.Generic;
using UnityEngine;

// The gate on a city's land side where no road leaves by one (C56, C107): a lane square off a street inside, straight out through the wall and on to an island path or GateOut into the open, the cheapest by its length, the way it heads and how steep it is.
internal sealed class CityLandGate
{
    public const int GateEvery = 3;
    public const float GateLeg = 4f, GateFromEnd = 20f, GateInReach = 40f, GateOut = 30f, GatePathReach = 150f, GateTurnCost = 200f, GateSteepCost = 500f;

    readonly CityWallSite site;
    readonly List<(Vector2 at, CityStreet street)> inner = new();
    readonly Dictionary<CityStreet, List<Vector2>> lines = new();
    readonly List<Vector2> paths = new();
    readonly float room;

    CityLandGate(CityWallSite site)
    {
        this.site = site;
        room = site.plan.Rules.laneHalf + CityWalls.StreetPad;
        foreach (var s in site.plan.streets)
        {
            if (s.kind == CityStreetKind.Bridge) continue;
            foreach (var p in CityWalls.Along(s.way, CityWalls.Step))
                if (s.island) paths.Add(p);
                else if (site.wall.Inside(p)) inner.Add((p, s));
        }
    }

    public static bool Lay(CityWallSite site, System.Func<List<Vector2>, CityStreet> lane)
    {
        if (lane == null) return false;
        var choices = new CityLandGate(site).Choices();
        choices.Sort((x, y) => x.cost.CompareTo(y.cost));
        foreach (var (_, line) in choices)
        {
            var s = lane(line);
            if (s == null) continue;
            site.wall.landGate = s;
            return true;
        }
        return false;
    }

    List<(float cost, List<Vector2> line)> Choices()
    {
        var choices = new List<(float cost, List<Vector2> line)>();
        foreach (var run in site.wall.runs)
        {
            int n = run.line.Count, edge = Mathf.RoundToInt(GateFromEnd / CityWalls.Step);
            int first = run.closed ? 0 : run.shoreStart + edge, last = run.closed ? n - 1 : n - 1 - run.shoreEnd - edge;
            for (int i = first; i <= last; i += GateEvery)
                if (Choice(run, i, out var choice)) choices.Add(choice);
        }
        return choices;
    }

    bool Choice(CityWallRun run, int i, out (float cost, List<Vector2> line) choice)
    {
        choice = default;
        var style = site.wall.style;
        var p = run.line[i];
        var d = run.line[Mathf.Min(run.line.Count - 1, i + 1)] - run.line[Mathf.Max(0, i - 1)];
        if (d.sqrMagnitude < 1e-6f) return false;
        d = d.normalized;
        var outward = new Vector2(d.y, -d.x);
        if (site.wall.Inside(p + outward * (style.Outer + 2f))) outward = -outward;
        var inside = p - outward * (style.Inner + room + 1f);
        var outside = p + outward * (style.Outer + room + 1f);
        if (site.wall.Inside(outside) || !site.wall.Inside(inside)) return false;
        if (!FromAStreet(run, i, inside, out var from, out var leg, out float fromLen)) return false;
        if (!Onward(run, i, outside, outward, out var to, out float toLen)) return false;
        if (!Walkable(inside, outside, run, i)) return false;
        float toward = p.sqrMagnitude > 1e-6f ? Vector2.Dot(outward, -p.normalized) : 0f;
        var line = new List<Vector2> { from, leg, inside, outside, to };
        choice = (fromLen + toLen + GateTurnCost * (1f - toward) + GateSteepCost * Steepest(line), line);
        return true;
    }

    bool FromAStreet(CityWallRun run, int i, Vector2 inside, out Vector2 from, out Vector2 leg, out float length)
    {
        from = leg = default;
        length = GateInReach;
        foreach (var (q, street) in inner)
        {
            float l = (q - inside).magnitude;
            if (l >= length) continue;
            if (!lines.TryGetValue(street, out var line)) lines[street] = line = CityStreetCrossings.Line(street);
            var (edge, square) = SquareOff(line, street.way.halfWidth, q, inside);
            if (!Walkable(edge, square, run, i) || !Walkable(square, inside, run, i)) continue;
            length = l;
            from = edge;
            leg = square;
        }
        return length < GateInReach;
    }

    bool Onward(CityWallRun run, int i, Vector2 outside, Vector2 outward, out Vector2 to, out float length)
    {
        to = outside + outward * GateOut;
        length = GateOut;
        bool joins = false;
        foreach (var q in paths)
        {
            float l = (q - outside).magnitude;
            if (l >= GatePathReach || site.wall.Inside(q) || Vector2.Dot(q - outside, outward) <= 0f || joins && l >= length || !Walkable(outside, q, run, i)) continue;
            to = q;
            length = l;
            joins = true;
        }
        return joins || Walkable(outside, to, run, i);
    }

    float Steepest(List<Vector2> line)
    {
        float steep = 0f;
        for (int k = 1; k < line.Count; k++)
        {
            float len = (line[k] - line[k - 1]).magnitude;
            for (float t = 0f; t + 1f <= len; t += 2f)
            {
                var a = Vector2.Lerp(line[k - 1], line[k], t / len);
                var b = Vector2.Lerp(line[k - 1], line[k], Mathf.Min(len, t + 2f) / len);
                steep = Mathf.Max(steep, Mathf.Abs(site.shape.Height(b) - site.shape.Height(a)) / Mathf.Max(0.1f, (b - a).magnitude));
            }
        }
        return steep;
    }

    bool Walkable(Vector2 a, Vector2 b, CityWallRun self, int at)
    {
        float len = (b - a).magnitude;
        for (float t = 0f; t <= len; t += 1f)
        {
            var p = Vector2.Lerp(a, b, len > 0f ? t / len : 0f);
            if (site.Wet(p) || site.shape.GroundAt(p) is IslandGround.River or IslandGround.Cliff || site.NearTheWaterfront(p)) return false;
            if (site.plan.plots.Exists(q => Close(q, p)) || site.plan.open.Exists(q => Close(q, p))) return false;
        }
        foreach (var run in site.wall.runs)
        {
            int k = 0;
            foreach (var (p, q) in run.Segments())
            {
                if (!(run == self && Mathf.Abs(k - at) <= 2) && CityLines.Cross(a, b, p, q, out _)) return false;
                k++;
            }
        }
        return true;
    }

    bool Close(CityPlot q, Vector2 p) => (q.at - p).sqrMagnitude < 900f && CityWallOutside.FromPlot(q, p) < room;

    static (Vector2 edge, Vector2 square) SquareOff(List<Vector2> line, float half, Vector2 on, Vector2 toward)
    {
        CityStreetCrossings.Nearest(line, on, out int seg, out var foot);
        var along = line.Count > 1 ? (line[seg + 1] - line[seg]).normalized : Vector2.right;
        var normal = new Vector2(-along.y, along.x);
        if (Vector2.Dot(toward - foot, normal) < 0f) normal = -normal;
        var edge = foot + normal * half;
        return (edge, edge + normal * GateLeg);
    }
}
