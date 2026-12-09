using System.Collections.Generic;
using UnityEngine;

// The river valley's earthwork proof (C144): on its hillside above the strip, a pad cut into the hill (its floor at the ground's height at its downhill edge, so all of it is cut and a scar rises behind it), a pad filled out from the hill (its floor at the ground's height at its uphill edge, so all of it is fill, held by a retaining wall), and three terraces stacked up the fall line, each levelled to the mean of the ground under it; each turned square to the fall where it lies.
public static class ValleyEarthwork
{
    public const string Key = "valley-earthwork";

    public static readonly Vector2 CutAt = new(140f, 272f), FillAt = new(176f, 262f), StackFoot = new(206f, 246f);

    public static WorkedGround Make() => new(Key, new RiverValleyGround(), Pads);

    public static float Uphill(ITestGround g, Vector2 at)
    {
        const float h = 4f;
        float dx = g.Height(at.x + h, at.y) - g.Height(at.x - h, at.y);
        float dz = g.Height(at.x, at.y + h) - g.Height(at.x, at.y - h);
        return Mathf.Atan2(dx, dz) * Mathf.Rad2Deg;
    }

    public static IEnumerable<EarthPad> Pads(ITestGround g)
    {
        float up = Uphill(g, CutAt);
        var dir = new Vector2(Mathf.Sin(up * Mathf.Deg2Rad), Mathf.Cos(up * Mathf.Deg2Rad));
        var low = CutAt - dir * 4f;
        yield return new EarthPad(CutAt, 11f, 8f, up, g.Height(low.x, low.y), 0.9f);
        up = Uphill(g, FillAt);
        dir = new Vector2(Mathf.Sin(up * Mathf.Deg2Rad), Mathf.Cos(up * Mathf.Deg2Rad));
        var high = FillAt + dir * 4f;
        yield return new EarthPad(FillAt, 11f, 8f, up, g.Height(high.x, high.y), 0.9f);
        foreach (var p in GroundWorks.Terraces(g.Height, StackFoot, Uphill(g, StackFoot), 14f, 7f, 3, 2.2f, 0.6f)) yield return p;
    }
}
