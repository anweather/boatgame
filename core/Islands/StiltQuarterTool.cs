// The stilt quarter's plan drawn without the Editor (docs/design/studies/city-from-ground/quarters/stilt/plan.md): its plan sheet from above on the flats' heights at a state of the tide, the boardwalks by rank, every building tinted by its kind with a white dot at its door's side, and its list: ways, levels, buildings, households, people and any clash. Usage: stilt-quarter <plan png> [low], or stilt-quarter rooms [a name]: every room, what stands in it and where, in its building's own frame.
using System;
using System.Linq;
using UnityEngine;

[PlaceTool("stilt-quarter")]
public static class StiltQuarterTool
{
    public const float FromX = 150f, FromZ = 116f, ToX = 336f, ToZ = 288f, Step = 0.2f;

    static int Rooms(string named)
    {
        foreach (var (b, _, people) in StiltGround.Plan.buildings)
        {
            if (!b.household.name.Contains(named)) continue;
            var r = SettlementKinds.Make(b, CottageDress.Below(b, StiltGround.HeightAt));
            var mesh = new KitMesh();
            mesh.AddInside(r, Vector3.zero, Quaternion.identity);
            Console.WriteLine($"{b.household.name}: {b.kit}, {b.household.use}, {people} people, at {b.at.x:0.0},{b.at.y:0.0} facing {b.front.x:0.00},{b.front.y:0.00}, {b.wide:0.0} x {b.deep:0.0}{(b.sideOn ? ", side on" : "")}, door at {r.doors[0].at.x:0.00},{r.doors[0].at.z:0.00}, {r.rests.Where(q => q.lying).Sum(q => q.takes)} beds, {mesh.Triangles} triangles{(StiltInside.LeftOut(b).Count > 0 ? ", LEFT OUT: " + string.Join(", ", StiltInside.LeftOut(b)) : "")}");
            foreach (var l in r.storeys) Console.WriteLine($"    lit {l.lo.x:0.0},{l.lo.y:0.0},{l.lo.z:0.0} to {l.hi.x:0.0},{l.hi.y:0.0},{l.hi.z:0.0}, windows {string.Join(" ", l.windows.Select(q => $"({q.at.x:0.0}, {q.at.y:0.0}, {q.at.z:0.0})"))}, fire {l.fire}, lamp {l.lamp}");
            if (named != "") foreach (var (type, front, faces) in r.placedAt) Console.WriteLine($"    {type} at {front.x:0.00},{front.y:0.00},{front.z:0.00} facing {faces.x:0},{faces.z:0}");
        }
        return 0;
    }

    public static int Run(string[] args)
    {
        if (args.Length > 1 && args[1] == "rooms") return Rooms(args.Length > 2 ? args[2] : "");
        string into = args.Length > 1 ? args[1] : "stilt-quarter.png", key = args.Length > 2 && args[2] == "low" ? StiltQuarter.LowKey : StiltQuarter.Key;
        var plan = (key == StiltQuarter.Key ? StiltGround.Plan : StiltGround.PlanLow);
        Console.WriteLine($"{plan.buildings.Count} buildings, {plan.buildings.Count(b => b.people > 0)} households, {plan.People} people, {plan.ways.Count} ways, {plan.ways.Sum(w => w.Length):0} m of them");
        foreach (var g in plan.buildings.GroupBy(b => b.building.kit)) Console.WriteLine($"  {g.Key,-14} {g.Count()}");
        foreach (var w in plan.ways) Console.WriteLine($"{w.name,-18} {w.kind,-6} {w.half * 2f:0.0} m wide, {w.Length:0} m, {w.level.Min():0.00} to {w.level.Max():0.00} m over high water");
        foreach (var (b, way, people) in plan.buildings) Console.WriteLine($"{b.household.name,-24} {b.kit,-13} on {way,-16} at {b.at.x:0.0},{b.at.y:0.0} {b.wide:0.0}x{b.deep:0.0} floor {b.floor:0.00} over mud {b.floor - StiltGround.HeightAt(b.at.x, b.at.y):0.0} m, {people} people");
        var clashes = StiltQuarter.Clashes(plan);
        foreach (var c in clashes) Console.WriteLine($"  CLASH: {c}");
        var sheet = new FjordTownTool.Sheet(FromX, FromZ, ToX, ToZ, Step);
        for (int j = 0; j < sheet.h; j++)
            for (int i = 0; i < sheet.w; i++)
            {
                float x = FromX + (i + 0.5f) * Step, z = FromZ + (j + 0.5f) * Step, y = StiltGround.HeightAt(x, z), wood = StiltGround.Wooded(x, z);
                var c = y < plan.Water ? Color.Lerp(new Color(0.45f, 0.52f, 0.5f), new Color(0.16f, 0.28f, 0.33f), Mathf.Clamp01((plan.Water - y) / 2f)) : Color.Lerp(new Color(0.42f, 0.38f, 0.31f), new Color(0.62f, 0.58f, 0.48f), Mathf.Clamp01((y - plan.Water) / 1f));
                if (wood > 0.2f) c = Color.Lerp(c, new Color(0.25f, 0.4f, 0.2f), 0.6f * wood);
                sheet.pic.Set(i, sheet.h - 1 - j, c.r, c.g, c.b);
            }
        foreach (var w in plan.ways)
            for (int i = 1; i < w.line.Length; i++)
                sheet.Line(w.line[i - 1], w.line[i], w.half * 2f, w.kind switch { StiltWayKind.Quay or StiltWayKind.Walk => new Color(0.42f, 0.27f, 0.16f), StiltWayKind.Ring => new Color(0.5f, 0.36f, 0.22f), StiltWayKind.Low => new Color(0.75f, 0.68f, 0.5f), _ => new Color(0.6f, 0.46f, 0.3f) }, 0.95f);
        foreach (var (b, _, _) in plan.buildings)
        {
            Vector2 a = b.Across * (b.wide * 0.5f), f = b.front * (b.deep * 0.5f);
            var tint = b.kit switch
            {
                StiltQuarterKit.Temple => new Color(0.95f, 0.75f, 0.2f),
                StiltQuarterKit.WaterMarket => new Color(0.75f, 0.35f, 0.2f),
                StiltQuarterKit.Store => new Color(0.5f, 0.35f, 0.6f),
                StiltQuarterKit.Shop => new Color(0.9f, 0.5f, 0.25f),
                StiltQuarterKit.Raft => new Color(0.55f, 0.5f, 0.35f),
                _ => b.household.standing switch { Standing.High => new Color(0.95f, 0.92f, 0.85f), Standing.Low => new Color(0.6f, 0.56f, 0.48f), _ => new Color(0.8f, 0.76f, 0.64f) },
            };
            sheet.Fill(new[] { b.at - a - f, b.at + a - f, b.at + a + f, b.at - a + f }, tint, 1f);
            if (b.sideOn) sheet.Line(b.at - a, b.at + a, 0.35f, new Color(0.2f, 0.15f, 0.1f), 0.9f);
            else sheet.Line(b.at - f, b.at + f, 0.35f, new Color(0.2f, 0.15f, 0.1f), 0.9f);
            sheet.Dot(b.at + f * 0.9f, 0.45f, new Color(1f, 1f, 1f));
        }
        sheet.pic.Save(into);
        Console.WriteLine($"{into}: {sheet.w} x {sheet.h}, {Step} m a pixel, x {FromX}..{ToX}, z {FromZ}..{ToZ}");
        return clashes.Count == 0 ? 0 : 1;
    }
}
