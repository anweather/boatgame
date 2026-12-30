// The squares of a city made land first read as one floor each (#1794): one the main street runs through wears the street's flags from rim to rim, one with no flags is not sunk for any, and one that climbs in slabs of its own (SquareFlights) has no flags over them. Told by E1794 (`squares <kind>:<world>`), held by CityGroundTests.
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class SquaresRead
{
    public const float Every = 0.5f, FromTheRim = 0.5f, UnderAWall = 0.4f, Sunk = 0.05f;

    public readonly List<(string square, Vector2 at, int spots)> notFlagged = new(), sunkForNothing = new(), twoFloors = new();
    public int asked, squares, flagged;

    public SquaresRead(CityPlan plan, IslandShape shape)
    {
        if (shape.worn == null || !plan.wornEdges || plan.uncut) return;
        var floors = new FloorsRead(plan, shape);
        var walls = floors.blocks?.StopPaving() ?? new List<(Vector2 mid, Vector2 front, float wide, float deep)>();
        foreach (var a in plan.areas.Where(a => a.radius > 0f && (a.kind == CityYard.Square || CityJoins.IsJoint(a))))
        {
            bool main = plan.streets.Exists(s => s.main && s.kind != CityStreetKind.Bridge && s.way.Nearest(a.at, out _) < a.radius), paved = CityFloors.Paved(plan, a);
            squares++;
            if (paved) flagged++;
            var bare = new List<Vector2>();
            var low = new List<Vector2>();
            var over = new List<Vector2>();
            bool slabbed = SquareFlights.Floors(a);
            for (float x = -a.radius; x <= a.radius; x += Every)
                for (float z = -a.radius; z <= a.radius; z += Every)
                {
                    var p = a.at + new Vector2(x, z);
                    if (a.form != null ? !a.form.Holds(p, FromTheRim) || a.form.InTheWater(p, FromTheRim) || a.form.OnAnEdge(p) : (p - a.at).magnitude > a.radius - FromTheRim) continue;
                    if (walls.Any(b => new SquareOblong(b.mid, b.front, b.wide, b.deep).Off(p) < UnderAWall)) continue;
                    asked++;
                    if (slabbed)
                    {
                        if (floors.paved != null && floors.paved.Top(p, out float flags) && flags > a.form.YAt(p) - Sunk) over.Add(p);
                        continue;
                    }
                    if (main && floors.paved?.Top(p, out _) != true) bare.Add(p);
                    if (!paved && a.top - shape.worn.Height(p) > Sunk) low.Add(p);
                }
            string named = $"{a.kind} {a.name}";
            if (bare.Count > 0) notFlagged.Add((named, bare[0], bare.Count));
            if (over.Count > 0) twoFloors.Add((named, over[0], over.Count));
            if (low.Count > 0) sunkForNothing.Add((named, low[0], low.Count));
        }
    }

    static string Of(List<(string square, Vector2 at, int spots)> l) => string.Join("; ", l.Select(s => $"{s.square} {s.spots} spots, one at {s.at.x:0.0}:{s.at.y:0.0}"));

    public string Said() => $"{squares} squares, {flagged} flagged, {asked} spots asked; on the main street and not all flags {notFlagged.Count} ({Of(notFlagged)}); sunk for no paving {sunkForNothing.Count} ({Of(sunkForNothing)}); flags through slabs {twoFloors.Count} ({Of(twoFloors)})";
}
