using System.Collections.Generic;
using UnityEngine;

// The way from a sleeper's mat to the door of a home of the home village and down its step or stairs (HomeNights): found on a grid of small squares over the floor, round the hearth and past what stands about, over nobody who lies there where there is any other way, then drawn as straight as it goes.
public sealed class HomeIndoors
{
    readonly System.Func<Vector2, float> ground;
    readonly HomeHut hut;
    readonly List<HomeBed> beds;
    readonly List<HomeThing> things;
    readonly int wide, deep;
    readonly Vector2 corner;

    public HomeIndoors(HomeVillagePlan plan, HomeHut hut, List<HomeBed> beds, System.Func<Vector2, float> ground)
    {
        this.hut = hut;
        this.beds = beds;
        this.ground = ground;
        things = plan.Inside(hut.index).FindAll(t => !t.onWall && (t.kind != ThingKind.SleepingMat || t.variation == 3));
        corner = new Vector2(-hut.wide, -hut.deep) * 0.5f;
        wide = Mathf.CeilToInt(hut.wide / HomeNights.Cell) + 1;
        deep = Mathf.CeilToInt(hut.deep / HomeNights.Cell) + 1;
    }

    Vector2 At(int cell) => hut.World(corner + new Vector2(cell % wide, cell / wide) * HomeNights.Cell);

    int CellOf(Vector2 p)
    {
        var l = (hut.Local(p) - corner) / HomeNights.Cell;
        return Mathf.Clamp(Mathf.RoundToInt(l.y), 0, deep - 1) * wide + Mathf.Clamp(Mathf.RoundToInt(l.x), 0, wide - 1);
    }

    public static float FromTheBody(HomeBed b, Vector2 p)
    {
        var at = new Vector2(b.at.x, b.at.z);
        return HomeWay.Segment(p, at - b.heading * HomeNights.BodyUp, at + b.heading * HomeNights.BodyDown);
    }

    bool InTheDoor(Vector2 p)
    {
        var l = hut.Local(p);
        return Mathf.Abs(l.x) < HomeNights.HalfDoor && l.y > hut.deep * 0.25f;
    }

    float Costs(Vector2 p, HomeBed own)
    {
        if (hut.Outside(p) > -HomeNights.OffTheWall && !InTheDoor(p) && FromTheBody(own, p) > HomeNights.BodyRound) return -1f;
        if (hut.HasHearth && (p - hut.at).magnitude < HomeNights.HearthRound) return -1f;
        float cost = 1f;
        foreach (var t in things)
            if (t.Past(p) < 0.1f) cost += HomeNights.OverABody * 0.3f;
        foreach (var b in beds)
            if (b != own && FromTheBody(b, p) < HomeNights.BodyRound) cost += HomeNights.OverABody;
        return cost;
    }

    public List<Vector3> ToTheDoor(HomeBed bed)
    {
        var own = new Vector2(bed.at.x, bed.at.z);
        int from = CellOf(own), to = CellOf(hut.Door - hut.Front * HomeNights.Cell);
        var least = new float[wide * deep];
        var by = new int[wide * deep];
        var costs = new float[wide * deep];
        for (int i = 0; i < least.Length; i++) (least[i], by[i], costs[i]) = (float.PositiveInfinity, -1, Costs(At(i), bed));
        costs[from] = Mathf.Max(costs[from], 1f);
        least[from] = 0f;
        var open = new List<int> { from };
        while (open.Count > 0)
        {
            int k = 0;
            for (int i = 1; i < open.Count; i++)
                if (least[open[i]] < least[open[k]]) k = i;
            int c = open[k];
            open.RemoveAt(k);
            if (c == to) break;
            foreach (int n in Beside(c)) Reach(c, n, costs, least, by, open);
        }
        return Drawn(own, from, to, by, bed);
    }

    IEnumerable<int> Beside(int c)
    {
        for (int k = 0; k < 9; k++)
        {
            int x = c % wide + k % 3 - 1, y = c / wide + k / 3 - 1;
            if (k != 4 && x >= 0 && y >= 0 && x < wide && y < deep) yield return y * wide + x;
        }
    }

    void Reach(int c, int n, float[] costs, float[] least, int[] by, List<int> open)
    {
        float far = least[c] + costs[n] * (c % wide != n % wide && c / wide != n / wide ? 1.4142f : 1f);
        if (costs[n] < 0f || far >= least[n]) return;
        if (float.IsPositiveInfinity(least[n])) open.Add(n);
        (least[n], by[n]) = (far, c);
    }

    List<Vector3> Drawn(Vector2 own, int from, int to, int[] by, HomeBed bed)
    {
        var cells = new List<Vector2>();
        for (int c = to; c >= 0 && c != from; c = by[c]) cells.Insert(0, At(c));
        cells.Insert(0, own);
        var line = new List<Vector3>();
        int at = 0;
        while (at < cells.Count - 1)
        {
            line.Add(new Vector3(cells[at].x, hut.floor, cells[at].y));
            int next = cells.Count - 1;
            while (next > at + 1 && !Straight(cells[at], cells[next], bed)) next--;
            at = next;
        }
        Steps(line);
        return line;
    }

    bool Straight(Vector2 a, Vector2 b, HomeBed own)
    {
        int n = Mathf.CeilToInt((b - a).magnitude / (HomeNights.Cell * 0.5f));
        for (int i = 1; i < n; i++)
            if (Costs(Vector2.Lerp(a, b, i / (float)n), own) is < 0f or > 1f) return false;
        return true;
    }

    void Steps(List<Vector3> line)
    {
        bool stilts = hut.raise == HomeRaise.Stilts;
        var edge = hut.Door + hut.Front * (stilts ? HomeNights.PastTheDeck : 0f);
        var foot = stilts ? hut.stepFoot + hut.Front * HomeNights.PastTheSteps : hut.Door + hut.Front * HomeNights.StepDown;
        line.Add(new Vector3(hut.Door.x, hut.floor, hut.Door.y));
        if (stilts) line.Add(new Vector3(edge.x, hut.floor, edge.y));
        float low = ground(foot);
        int parts = Mathf.CeilToInt((foot - edge).magnitude / HomeNights.PathStep);
        for (int k = 1; k <= parts; k++)
        {
            var p = Vector2.Lerp(edge, foot, k / (float)parts);
            line.Add(new Vector3(p.x, Mathf.Max(Mathf.Lerp(hut.floor, low, k / (float)parts), ground(p)) + HomeVillageAlive.Lifted, p.y));
        }
    }
}
