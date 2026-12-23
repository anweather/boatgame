// The chalk quarter's plan drawn without the Editor (docs/design/studies/city-from-ground/quarters/chalk/): `chalk-quarter <folder>` prints its buildings, ways, clashes and what it weighs and writes plan.png, the ground from above with its heights shaded, its ways, squares, bank and every building tinted by its kind with a white dot at its front.
using System;
using System.IO;
using System.Linq;
using UnityEngine;

public static class ChalkQuarterTool
{
    public const float FromX = 180f, FromZ = 140f, ToX = 500f, ToZ = 560f, Step = 0.3f;

    public static int Run(string[] args)
    {
        string folder = args.Length > 1 ? args[1] : ".";
        Directory.CreateDirectory(folder);
        var plan = ChalkQuarter.Plan;
        Console.WriteLine($"{plan.buildings.Count} buildings, {plan.buildings.Count(b => b.people > 0)} households, {plan.People} people, {plan.ways.Sum(w => w.Length):0} m of ways");
        foreach (var g in plan.buildings.GroupBy(b => b.building.kit)) Console.WriteLine($"  {g.Key,-16} {g.Count()}");
        foreach (var w in plan.ways) Console.WriteLine($"{w.name,-16} {w.rank,-7} {w.half * 2f:0.0} m wide, {w.Length:0} m, {w.level.First():0.0} to {w.level.Last():0.0} m, steepest {w.Steepest:0.00}");
        var clashes = ChalkQuarter.Clashes(plan);
        foreach (var c in clashes) Console.WriteLine($"  CLASH: {c}");
        foreach (var b in plan.buildings) foreach (var l in ChalkRooms.LeftOut(b.building)) Console.WriteLine($"  LEFT OUT: {b.building.household.name}: {l}");
        var sheet = new FjordTownTool.Sheet(FromX, FromZ, ToX, ToZ, Step);
        for (int j = 0; j < sheet.h; j++)
            for (int i = 0; i < sheet.w; i++)
            {
                float x = FromX + (i + 0.5f) * Step, z = FromZ + (j + 0.5f) * Step, y = ChalkQuarter.HeightAt(x, z);
                float dx = ChalkQuarter.HeightAt(x + 0.5f, z) - y, dz = ChalkQuarter.HeightAt(x, z + 0.5f) - y;
                float lit = Mathf.Clamp01(0.62f + 0.5f * dx - 0.5f * dz), line = Mathf.Abs(y / 5f - Mathf.Round(y / 5f)) < 0.012f ? 0.75f : 1f;
                var c = y < 0f ? new Color(0.3f, 0.55f, 0.6f) : Mathf.Abs(dx) + Mathf.Abs(dz) > 0.55f || ChalkHorse.Cut(new Vector2(x, z)) > 0f || plan.Ditch(new Vector2(x, z)) > 0.5f ? new Color(0.95f, 0.94f, 0.9f) : new Color(0.55f, 0.66f, 0.36f);
                float s = (0.45f + 0.55f * lit) * line;
                sheet.pic.Set(i, sheet.h - 1 - j, c.r * s, c.g * s, c.b * s);
            }
        foreach (var w in plan.ways)
            for (int i = 1; i < w.line.Length; i++) sheet.Line(w.line[i - 1], w.line[i], w.half * 2f, w.rank switch { ChalkRank.Main => new Color(1f, 0.97f, 0.88f), ChalkRank.Stair => new Color(0.95f, 0.8f, 0.7f), _ => new Color(0.92f, 0.88f, 0.76f) }, 0.8f);
        foreach (var s in plan.squares) sheet.Fill(s.Ring(), new Color(1f, 0.95f, 0.8f), 0.7f);
        foreach (var s in plan.greens) sheet.Fill(s.Ring(), new Color(0.5f, 0.8f, 0.4f), 0.6f);
        foreach (var t in plan.towers) sheet.Dot(t, 2.4f, new Color(0.3f, 0.3f, 0.35f));
        foreach (var h in plan.buildings)
        {
            var b = h.building;
            Vector2 a = b.Across * (b.wide * 0.5f), f = b.front * (b.deep * 0.5f);
            var tint = b.kit switch { ChalkQuarterKit.Hall => new Color(0.95f, 0.75f, 0.2f), ChalkQuarterKit.Cottage => new Color(0.7f, 0.5f, 0.35f), ChalkQuarterKit.House => b.eaves > 7f ? new Color(0.55f, 0.35f, 0.5f) : new Color(0.75f, 0.35f, 0.3f), ChalkQuarterKit.Works => new Color(0.3f, 0.4f, 0.75f), _ => new Color(0.4f, 0.4f, 0.42f) };
            sheet.Fill(new[] { b.at - a - f, b.at + a - f, b.at + a + f, b.at - a + f }, tint, 1f);
            sheet.Dot(b.at + f * 0.85f, 0.8f, Color.white);
        }
        Vector2 left = ChalkQuarterGround.OnSlip(ChalkShip.Foot, 0f), head = ChalkQuarterGround.OnSlip(ChalkShip.Foot + ChalkShip.Length, 0f);
        sheet.Line(left, head, 7f, new Color(0.45f, 0.3f, 0.15f), 0.8f);
        sheet.pic.Save(Path.Combine(folder, "plan.png"));
        Weigh();
        return clashes.Count == 0 ? 0 : 1;
    }

    static void Weigh()
    {
        var v = TestGroundVillages.Plan(ChalkQuarter.Key);
        KitRecipe Made(SettlementBuilding b) => SettlementKinds.Make(b, CottageDress.Below(b, ChalkQuarter.HeightAt));
        (int whole, int plain) Of(Action<KitMesh> lay)
        {
            var a = new KitMesh();
            var b = new KitMesh { plain = true, leavesWithin = true };
            lay(a);
            lay(b);
            return (a.Triangles, b.Triangles);
        }
        int whole = 0, plain = 0;
        void Say(string what, int n, (int whole, int plain) t)
        {
            whole += t.whole;
            plain += t.plain;
            Console.WriteLine($"{what,-28} {n,4} {t.whole,9} {t.plain,8}");
        }
        foreach (var g in v.buildings.GroupBy(b => b.kit)) Say(g.Key, g.Count(), Of(m => { foreach (var b in g) { m.Add(Made(b), Vector3.zero, Quaternion.identity); m.AddInside(Made(b), Vector3.zero, Quaternion.identity); } }));
        foreach (var g in v.pieces.GroupBy(p => p.recipe.type).OrderByDescending(g => g.Count())) Say(g.Key, g.Count(), Of(m => { foreach (var p in g) m.Add(p.recipe, Vector3.zero, Quaternion.identity); }));
        Console.WriteLine($"{"all",-33} {whole,9} {plain,8}");
    }
}
