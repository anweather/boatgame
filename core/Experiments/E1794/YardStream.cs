// The stream beside a city's ship yard (#1794): how much of the yard's floor is stream, and whether the stream that comes near it from inland gets to the sea without a break. Told by E1794 (`stream <kind>:<world>`), held by CityGroundTests.
using System.Collections.Generic;
using UnityEngine;

public sealed class YardStream
{
    public const float Every = 0.5f, About = 45f, Inland = 8f, Joins = 1.5f, AtTheSea = 0.05f;

    public readonly bool yard;
    public readonly int underTheYard, wet;
    public readonly bool comes, reaches;

    public YardStream(CityPlan plan, IslandShape shape)
    {
        if (plan.shipyard == null || plan.shipyard.type.floating || shape.worn == null) return;
        yard = true;
        var box = new SquareOblong(plan.shipyard.at, plan.shipyard.front, plan.shipyard.width, plan.shipyard.depth);
        int n = Mathf.RoundToInt(About / Every);
        var cells = new HashSet<(int, int)>();
        Vector2 At(int i, int j) => box.mid + new Vector2(i, j) * Every;
        for (int j = -n; j <= n; j++)
            for (int i = -n; i <= n; i++)
            {
                var p = At(i, j);
                if (!shape.worn.Wet(p) || shape.worn.Height(p) < AtTheSea) continue;
                cells.Add((i, j));
                if (box.Off(p) <= 0f) underTheYard++;
            }
        wet = cells.Count;
        var next = new Queue<(int, int)>();
        foreach (var c in cells)
            if (box.Off(At(c.Item1, c.Item2)) is > Inland and < Inland + 3f && Vector2.Dot(At(c.Item1, c.Item2) - box.mid, box.front) > 0f) next.Enqueue(c);
        comes = next.Count > 0;
        int reach = Mathf.CeilToInt(Joins / Every);
        var seen = new HashSet<(int, int)>(next);
        while (next.Count > 0)
        {
            var (i, j) = next.Dequeue();
            for (int y = -reach; y <= reach; y++)
                for (int x = -reach; x <= reach; x++)
                {
                    var o = (i + x, j + y);
                    reaches |= shape.worn.Height(At(o.Item1, o.Item2)) < AtTheSea;
                    if (cells.Contains(o) && seen.Add(o)) next.Enqueue(o);
                }
        }
    }

    public string Said() => yard ? $"{underTheYard} spots of stream under the yard's floor, {wet} about it; {(comes ? reaches ? "the stream reaches the sea" : "the stream ends on land" : "no stream comes")}" : "no yard on land";
}
