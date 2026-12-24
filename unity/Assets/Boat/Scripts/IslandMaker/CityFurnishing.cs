using System.Collections.Generic;
using UnityEngine;

// What stands in a city's streets (C30): the well, stalls and troughs of the market, the quay's bollards, lamps and benches along the major roads, each theme's own things, and the inn's tables; each only where one can walk round it.
public static class CityFurnishing
{
    public const float MooringEvery = 20f, LadderBeside = 0.4f, LadderOff = 0.1f, KerbPast = 8f;

    internal static void Furnish(CityWork w)
    {
        var plan = w.plan;
        Market(plan);
        foreach (var place in plan.areas.FindAll(CityPlaces.IsPlace))
            foreach (var (kind, at, facing) in CityPlaceThings.FurnitureOf(plan, place)) PutBy(plan, kind, at, facing);
        for (int k = 0; k < CityPlans.Bollards; k++) Beside(plan, "bollard", Vector2.Lerp(plan.quay, plan.quayEnd, k / (float)Mathf.Max(1, CityPlans.Bollards - 1)), plan.seaward, 1f, 0f, plan.seaward);
        plan.landingBollards.Clear();
        foreach (var l in plan.quayLandings) plan.landingBollards.Add(CityLandings.LandingBollards(w, l));
        foreach (var s in plan.streets)
            if (s.rank == RoadRank.Major && s.kind != CityStreetKind.Bridge) LampsAndBenches(plan, s);
        if (w.afloat) Afloat(plan);
        ByItsLayout(plan);
        foreach (var p in plan.plots)
            if (p.type.name == "inn") InnYard(plan, p, w.theme);
    }

    static void Put(CityPlan plan, string kind, Vector2 at, Vector2 facing, Vector2 along)
    {
        if (CityClear.Stand(plan, at, along, out var stood)) plan.furniture.Add(new CityThing { kind = kind, at = stood, facing = facing });
    }

    static void PutBy(CityPlan plan, string kind, Vector2 at, Vector2 facing) => Put(plan, kind, at, facing, CityLines.Perp(facing));

    static void Market(CityPlan plan)
    {
        if (plan.Rules.Squares)
        {
            PutBy(plan, CitySquares.Stone, plan.market, Vector2.up);
            PutBy(plan, "well-head", plan.market + IslandShape.Compass(180f / CityPlans.Stalls) * plan.marketRadius * CitySquares.WellOut, Vector2.up);
        }
        else PutBy(plan, "well-head", plan.market, Vector2.up);
        for (int k = 0; k < CityPlans.Stalls; k++)
        {
            var d = IslandShape.Compass(k * 360f / CityPlans.Stalls);
            PutBy(plan, plan.theme.layout == CityLayout.StiltRings ? "raft stall" : "stall", plan.market + d * plan.marketRadius * 0.7f, -d);
        }
        for (int k = 0; k < CityPlans.Troughs; k++)
        {
            var d = IslandShape.Compass(k * 120f + 60f);
            Put(plan, "trough", plan.market + d * (plan.marketRadius + 2f), Vector2.up, CityLines.Perp(d));
        }
    }

    static void LampsAndBenches(CityPlan plan, CityStreet s)
    {
        int n = 0;
        for (float t = CityPlans.LampEvery * 0.5f; t < s.Length; t += CityPlans.LampEvery, n++)
        {
            var p = CityLines.Along(s.way, t, out var dir);
            float side = n % 2 == 0 ? 1f : -1f;
            Beside(plan, "lamp post", p, dir, side, s.way.halfWidth + 0.5f, CityLines.Perp(dir));
        }
        for (float t = CityPlans.BenchEvery * 0.5f; t < s.Length; t += CityPlans.BenchEvery)
        {
            var p = CityLines.Along(s.way, t, out var dir);
            Beside(plan, "bench", p, dir, 1f, s.way.halfWidth + 1f);
        }
    }

    static void Afloat(CityPlan plan)
    {
        foreach (var s in plan.streets)
            if (s.rank == RoadRank.Major && s.kind == CityStreetKind.Walkway)
                for (float t = 0f; t < s.Length; t += MooringEvery)
                {
                    var p = CityLines.Along(s.way, t, out var dir);
                    Put(plan, "mooring pile", p + CityLines.Perp(dir) * (s.way.halfWidth + 1f), Vector2.up, dir);
                }
        foreach (var p in plan.plots)
            if (p.type.role != BuildingRole.Great)
            {
                var front = p.front.sqrMagnitude > 1e-6f ? p.front.normalized : Vector2.up;
                var door = p.Building + front * (p.BuildingDepth * 0.5f);
                Put(plan, "ladder", door + p.Side * (CityClear.DoorHalf + LadderBeside) + front * (CityClear.BuildingClear + LadderOff), front, p.Side);
            }
    }

    static void ByItsLayout(CityPlan plan)
    {
        if (plan.theme.layout == CityLayout.CliffGalleries)
            foreach (var s in plan.streets)
                if (s.kind == CityStreetKind.Gallery) AtTheEnd(plan, "rope lift", s, true, plan.seaward);
        if (plan.theme.layout == CityLayout.CapsAndBridges)
            foreach (var s in plan.streets)
                if (s.kind == CityStreetKind.Bridge)
                {
                    AtTheEnd(plan, "lantern", s, true, Vector2.up);
                    AtTheEnd(plan, "lantern", s, false, Vector2.up);
                }
    }

    public const int InnTables = 3;
    public const float InnBenchOff = 0.75f, InnTableHalf = 0.9f, InnFromWall = 2.2f, InnRowApart = 2.4f;
    public static readonly float[] InnAlong = { 3f, 5.5f, 8f, 10.5f };

    public static string InnLightOf(CityTheme theme) => theme.Rules.innFire ? "inn fire" : "inn lamp";

    static void InnYard(CityPlan plan, CityPlot inn, CityTheme theme)
    {
        var front = inn.front.sqrMagnitude > 1e-6f ? inn.front.normalized : Vector2.up;
        var side = new Vector2(front.y, -front.x);
        var door = inn.Building + front * (inn.BuildingDepth * 0.5f);
        var tries = new List<(Vector2 at, Vector2 along, Vector2 across)>();
        foreach (float fromWall in new[] { InnFromWall, InnFromWall + InnRowApart })
            foreach (float a in InnAlong)
                foreach (float sign in new[] { 1f, -1f })
                    tries.Add((door + front * fromWall + side * (sign * a), side, front));
        foreach (float sign in new[] { 1f, -1f })
            for (float back = inn.BuildingDepth * 0.5f - 1.5f; back > -inn.BuildingDepth * 0.5f + 1f; back -= InnRowApart)
                tries.Add((inn.Building + side * (sign * (inn.BuildingWidth * 0.5f + InnFromWall)) + front * back, front, side * sign));
        int laid = 0;
        foreach (var (at, along, across) in tries)
        {
            if (laid >= InnTables) break;
            var points = new[] { at, at + along * InnTableHalf, at - along * InnTableHalf, at + across * InnBenchOff, at - across * InnBenchOff, at + across * InnBenchOff + along * InnTableHalf, at - across * InnBenchOff - along * InnTableHalf };
            bool room = true;
            foreach (var q in points)
                if (!CityClear.Free(plan, q) || !CityClear.ClearOfOthers(plan, q)) room = false;
            if (!room) continue;
            plan.furniture.Add(new CityThing { kind = "inn table", at = at, facing = across });
            plan.furniture.Add(new CityThing { kind = "inn bench", at = at + across * InnBenchOff, facing = -across });
            plan.furniture.Add(new CityThing { kind = "inn bench", at = at - across * InnBenchOff, facing = across });
            laid++;
        }
        if (CityClear.Stand(plan, door + front * CityClear.DoorClear + side * (CityClear.DoorHalf + 0.8f), side, out var lit)) plan.furniture.Add(new CityThing { kind = InnLightOf(theme), at = lit, facing = front });
    }

    internal static bool Beside(CityPlan plan, string kind, Vector2 on, Vector2 dir, float side, float off, Vector2 facing = default)
    {
        for (float past = 0f; past <= KerbPast; past += 1f)
            foreach (float s in new[] { side, -side })
            {
                var across = CityLines.Perp(dir) * s;
                if (!CityClear.Stand(plan, on + across * (off + past), dir, out var stood, false)) continue;
                plan.furniture.Add(new CityThing { kind = kind, at = stood, facing = facing.sqrMagnitude > 0f ? facing : kind == "bench" ? -across : CityLines.Perp(dir) });
                return true;
            }
        return false;
    }

    static void AtTheEnd(CityPlan plan, string kind, CityStreet s, bool first, Vector2 facing)
    {
        var pts = s.way.points;
        var end = CityStreetEnds.End(s, first);
        var next = first ? pts[Mathf.Min(1, pts.Count - 1)] : pts[Mathf.Max(0, pts.Count - 2)];
        var inward = new Vector2(next.x, next.z) - end;
        Beside(plan, kind, end, inward.sqrMagnitude > 1e-6f ? inward.normalized : Vector2.up, 1f, s.way.halfWidth + 0.5f, facing);
    }
}
