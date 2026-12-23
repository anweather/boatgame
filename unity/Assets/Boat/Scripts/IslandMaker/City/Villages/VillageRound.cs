using System.Collections.Generic;
using UnityEngine;

// What a village laid by rules has round its cottages (#1595): the landing's slipway, boat sheds and hard; the better houses up the slope, each with its yard, store and garden on terraces as the hand-made village's are (FjordVillage.House); the cottages' yards; and the walled hay meadows, the first on the flattest ground a walker reaches near the village, each next one against one already laid, or past the stream that breaks the row.
public sealed partial class VillageMaker
{
    public const float HouseSteepest = 1f / 3f, HouseRise = 1.7f, ShedReach = 60f, MeadowsWithin = 85f;
    public const int HousesMost = 3, MeadowsMost = 6;

    static readonly Vector2 MeadowSize = new(24f, 18f), SmallMeadow = new(17f, 13f);

    static readonly (string name, float wide, float deep, float eaves, FjordRoof roof, float pitch, int floors, int age, FjordState state)[] HouseKinds =
    {
        ("the lower house", 10.5f, 6.5f, 4.6f, FjordRoof.Slate, 36f, 2, 40, FjordState.Sound),
        ("the upper house", 9f, 7f, 5.2f, FjordRoof.Slate, 42f, 2, 75, FjordState.Sound),
        ("the far house", 8f, 6f, 3.4f, FjordRoof.Turf, 32f, 1, 120, FjordState.Mended),
    };

    static readonly (string name, float wide, float deep, float eaves, FjordRoof roof, float pitch, int age, FjordState state)[] Sheds =
    {
        ("the slip shed", 10f, 6f, 2.4f, FjordRoof.Slate, 32f, 25, FjordState.Mended),
        ("the long boat shed", 12.5f, 6.5f, 2.7f, FjordRoof.Turf, 28f, 60, FjordState.Worn),
    };

    void Landing()
    {
        var foot = landing.at;
        for (float d = 0f; d < 40f && g.Height(foot.x, foot.y) > g.Water - 1.2f; d += 1f) foot = landing.at + landing.seaward * d;
        plan.works.Add(new FjordWork("the slipway", FjordWorkKind.Slipway, landing.at - landing.seaward * 2f, foot, 4f, 0f));
        int shed = 0;
        foreach (float side in new[] { 9f, -9f, 13f, -13f, 19f, -19f, 25f, -25f })
        {
            if (shed >= Sheds.Length) break;
            var s = Sheds[shed];
            if (Shed(side, s.name, s.wide, s.deep, s.eaves, s.roof, s.pitch, s.age, s.state)) shed++;
        }
        var hard = new FjordPad(landing.at - landing.seaward * 4f, new Vector2(9f, 10f), Turn(landing.seaward), 0f, 0f, 0f, 0f, 0f, Vector2.zero);
        plan.yards.Add(new FjordYard("the shore hard", FjordSurface.Shingle, hard.Corners));
    }

    bool Shed(float side, string name, float wide, float deep, float eaves, FjordRoof roof, float pitch, int age, FjordState state)
    {
        var along = new Vector2(-landing.seaward.y, landing.seaward.x);
        for (float back = -6f; back <= 14f; back += 2f)
        {
            var at = landing.at + along * side - landing.seaward * (back + wide * 0.5f);
            var pad = FjordVillage.PadOn(g, at, new Vector2(wide, deep), Turn(landing.seaward), FjordVillage.Rule.Level);
            if (pad.low < g.Water + 0.2f || pad.cut > 1.2f || pad.fill > 1.2f || !Clear(pad, 2f) || !Dry(pad, 0f, 0.2f) || pad.Holds(landing.at, VillageWalk.LandingReach) || walk.ReachAt(pad.centre) > ShedReach || !Holds(new[] { pad }, null)) continue;
            plan.buildings.Add(new FjordBuilding(name, FjordUse.BoatShed, pad, eaves, roof, pitch, 1, age, state, pad.centre + landing.seaward * (wide * 0.5f)));
            return true;
        }
        return false;
    }

    void Houses()
    {
        var alive = spots.FindAll(s => s.rise >= HouseRise && s.slope <= HouseSteepest && !struck.Contains(s.cell));
        for (int n = 0; n < HousesMost && alive.Count > 0;)
        {
            int best = -1;
            float top = float.MinValue;
            for (int i = 0; i < alive.Count; i++)
            {
                var s = alive[i];
                float homes = ToHomes(s.at);
                if (homes > SpreadMost) continue;
                float score = Mathf.Min(s.slope, 0.5f) * 3f + 0.1f * Mathf.Min(s.rise, 14f) - s.reach / 80f - 0.4f * Vector2.Dot(s.down, g.Weather) * Mathf.Clamp01(s.slope / 0.05f) + 0.02f * homes + 0.15f * Unit(s.cell, 4, 53);
                if (score <= top) continue;
                top = score;
                best = i;
            }
            if (best < 0) break;
            var spot = alive[best];
            alive.RemoveAt(best);
            if (!House(HouseKinds[n], spot)) continue;
            var pad = plan.buildings.FindLast(b => b.use == FjordUse.House).pad;
            alive.RemoveAll(s => pad.Holds(s.at, 5f));
            n++;
        }
    }

    bool House((string name, float wide, float deep, float eaves, FjordRoof roof, float pitch, int floors, int age, FjordState state) kind, Spot spot)
    {
        var contour = new Vector2(-spot.down.y, spot.down.x);
        if (Vector2.Dot(contour, landing.at - spot.at) < 0f) contour = -contour;
        int buildings = plan.buildings.Count, terraces = plan.terraces.Count, yards = plan.yards.Count, plots = plan.plots.Count;
        foreach (float end in new[] { 1f, -1f })
            foreach (float beds in new[] { 1f, -1f })
            {
                var faces = contour * end;
                FjordVillage.House(plan, kind.name, spot.at, kind.wide, kind.deep, Turn(contour), kind.eaves, kind.roof, kind.pitch, kind.floors, kind.age, kind.state, Turn(faces),
                    spot.at - faces * (kind.wide * 0.5f + 3.4f), spot.at - spot.down * (beds * (kind.deep * 0.5f + 3.2f)) - faces, kind.roof);
                var mine = new List<FjordPad>();
                for (int i = buildings; i < plan.buildings.Count; i++) mine.Add(plan.buildings[i].pad);
                for (int i = terraces; i < plan.terraces.Count; i++) mine.Add(plan.terraces[i]);
                var built = plan.buildings[buildings];
                var edge = plan.plots[plots];
                plan.buildings.RemoveRange(buildings, plan.buildings.Count - buildings);
                plan.terraces.RemoveRange(terraces, plan.terraces.Count - terraces);
                var yard = plan.yards[yards];
                plan.yards.RemoveAt(yards);
                plan.plots.RemoveAt(plots);
                bool fits = mine.TrueForAll(p => Shallow(p) && Clear(p, PadGap) && Dry(p, 1.5f));
                if (!fits || plan.plots.Exists(p => Apart(p.edge, edge.edge) < 0.2f)) continue;
                var out_ = (built.door - built.pad.centre).normalized;
                var door = new Door { name = kind.name, at = built.door + out_ * 3.6f, step = built.door + out_ * 5.6f, spot = spot.cell };
                if (!Holds(mine, door)) continue;
                plan.buildings.Add(built);
                plan.buildings.Add(new FjordBuilding($"{kind.name}'s store", FjordUse.Store, mine[1], 2.4f, kind.roof, 35f, 1, kind.age, kind.state, DoorOn(mine[1], faces)));
                plan.terraces.Add(mine[2]);
                plan.terraces.Add(mine[3]);
                plan.yards.Add(yard);
                plan.plots.Add(edge);
                return true;
            }
        return false;
    }

    void Yards()
    {
        int n = 0;
        foreach (var b in plan.buildings.ToArray())
        {
            if (b.use != FjordUse.Cottage) continue;
            n++;
            var f = (b.door - b.pad.centre).normalized;
            var corners = new List<Vector2>();
            foreach (var c in b.pad.Corners)
            {
                var d = c - b.pad.centre;
                var side = d - f * Vector2.Dot(d, f);
                corners.Add(c + side.normalized * 0.6f + (Vector2.Dot(d, f) > 0f ? f * 0.4f : -f * 2f));
            }
            var edge = FjordVillage.ConvexHull(corners);
            float u = Unit(n, 9, 71);
            var bound = u < 0.45f ? FjordBound.None : u < 0.8f ? FjordBound.WattleFence : FjordBound.PalingFence;
            if (plan.buildings.Exists(o => o.name != b.name && Apart(edge, o.pad.Corners) < 0.3f) || plan.terraces.Exists(t => Apart(edge, t.Corners) < 0.3f)) bound = FjordBound.None;
            var bounds = new FjordBound[edge.Length];
            for (int i = 0; i < bounds.Length; i++) bounds[i] = bound;
            plan.plots.Add(new FjordPlot($"{b.name}'s yard", b.name, FjordUse.Cottage, edge, bounds));
        }
    }

    static readonly float[] PastAStream = { 0.3f, 3f, 6f, 9f, 12f };

    void Meadows()
    {
        var laid = new List<FjordPad>();
        while (laid.Count < MeadowsMost)
        {
            FjordPad best = default;
            float top = float.MinValue;
            foreach (var size in new[] { MeadowSize, SmallMeadow })
            {
                foreach (var m in laid)
                    foreach (float gap in PastAStream)
                        foreach (var (way, wide, own) in new[] { (m.Along, m.size.x, size.x), (-m.Along, m.size.x, size.x), (m.Across, m.size.y, size.y), (-m.Across, m.size.y, size.y) })
                            Consider(new FjordPad(m.centre + way * ((wide + own) * 0.5f + gap), size, m.turn, 0f, 0f, 0f, 0f, 0f, Vector2.zero), -gap * 0.12f - (size == SmallMeadow ? 0.6f : 0f));
                if (top == float.MinValue)
                    foreach (var s in spots)
                        if (s.slope <= FjordVillage.LaneSteepest && Vector2.Distance(s.at, heart) < MeadowsWithin) Consider(new FjordPad(s.at, size, Turn(new Vector2(-s.down.y, s.down.x)), 0f, 0f, 0f, 0f, 0f, Vector2.zero), 0f);
                if (top > float.MinValue) break;
            }
            if (top == float.MinValue) break;
            laid.Add(best);
            string name = $"meadow {laid.Count}";
            plan.plots.Add(new FjordPlot(name, "the village", FjordUse.HayBarn, best.Corners, new[] { FjordBound.DryStoneWall, FjordBound.DryStoneWall, FjordBound.DryStoneWall, FjordBound.DryStoneWall }));
            walk.Set(best, 0f, VillageWalk.MeadowGoing);

            void Consider(FjordPad pad, float less)
            {
                float score = less - Vector2.Distance(pad.centre, heart) / 60f;
                if (score <= top || !Meadowed(pad, out float slope)) return;
                score -= 8f * slope;
                if (score <= top) return;
                top = score;
                best = pad;
            }
        }
        if (laid.Count == 0) leftOut.Add("meadows: no flat dry ground of their size is reached near the village");
    }

    bool Meadowed(FjordPad pad, out float slope)
    {
        slope = 0f;
        if (!Clear(pad, 1f)) return false;
        float low = float.MaxValue, high = float.MinValue;
        for (float x = -0.5f; x <= 0.501f; x += 0.0625f)
            for (float z = -0.5f; z <= 0.501f; z += 0.0625f)
            {
                var p = pad.centre + pad.Along * (x * pad.size.x) + pad.Across * (z * pad.size.y);
                int k = walk.field.CellOf(p);
                float h = g.Height(p.x, p.y);
                if (k < 0 || walk.reach[k] > VillageWalk.Most || walk.wet[k] || !walk.field.Open(k) || h < g.Water + ShoreSpray) return false;
                low = Mathf.Min(low, h);
                high = Mathf.Max(high, h);
            }
        slope = (high - low) / pad.size.x;
        return slope <= FjordVillage.LaneSteepest;
    }

    static float Apart(Vector2[] a, Vector2[] b)
    {
        float most = float.MinValue;
        foreach (var poly in new[] { a, b })
            for (int i = 0; i < poly.Length; i++)
            {
                var d = poly[(i + 1) % poly.Length] - poly[i];
                var axis = new Vector2(-d.y, d.x).normalized;
                Span(a, axis, out float a0, out float a1);
                Span(b, axis, out float b0, out float b1);
                most = Mathf.Max(most, Mathf.Max(b0 - a1, a0 - b1));
            }
        return most;
    }

    static void Span(Vector2[] poly, Vector2 axis, out float low, out float high)
    {
        low = float.MaxValue;
        high = float.MinValue;
        foreach (var p in poly)
        {
            low = Mathf.Min(low, Vector2.Dot(p, axis));
            high = Mathf.Max(high, Vector2.Dot(p, axis));
        }
    }
}
