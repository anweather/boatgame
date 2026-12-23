// The near isle's maps and table with no Unity: `near-village-map <folder>` writes key.png (the village in flat colours, sea up: the way up from the landing white, the lesser ways sand, homes by trade, the hammock house purple, pans from blue to white, flax blue, lamps yellow, the well blue, the fire red), isle.png (the whole isle, sea and home up: the tern, the round by the beach, what is found on it, the reef, its gap and the leading line) and table.md (each home's walk to the well, the fire, the stall, the landing, its work, and the crew's from the landing to a hammock).
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

[PlaceTool("near-village-map")]
public static class NearVillageMapTool
{
    static readonly Color White = new(0.98f, 0.96f, 0.9f), Sand = new(0.86f, 0.78f, 0.62f), Red = new(0.86f, 0.2f, 0.14f), Purple = new(0.45f, 0.35f, 0.55f), Blue = new(0.2f, 0.45f, 0.85f), Lamp = new(1f, 0.85f, 0.1f);
    static readonly Color[] Homes = { new(0.75f, 0.85f, 0.92f), new(0.42f, 0.6f, 0.3f), new(0.78f, 0.32f, 0.2f), new(0.92f, 0.62f, 0.5f), new(0.9f, 0.7f, 0.25f) };

    sealed class Sheet
    {
        readonly float u0, v0, scale;
        public readonly Picture pic;

        public Sheet(HomeVillagePlan plan, float u0, float v0, float u1, float v1, float scale)
        {
            (this.u0, this.v0, this.scale) = (u0, v0, scale);
            pic = new Picture((int)((u1 - u0) * scale), (int)((v1 - v0) * scale));
            for (int y = 0; y < pic.height; y++)
                for (int x = 0; x < pic.width; x++)
                {
                    float h = plan.Ground(plan.site.At(u0 + x / scale, v1 - y / scale));
                    var c = h < -6f ? new Color(0.2f, 0.42f, 0.62f) : h < -0.9f ? Color.Lerp(new Color(0.6f, 0.86f, 0.86f), new Color(0.36f, 0.68f, 0.76f), -h / 6f) : h < 0f ? new Color(0.72f, 0.88f, 0.82f) : h < 1.7f ? new Color(0.95f, 0.9f, 0.76f) : Color.Lerp(new Color(0.78f, 0.86f, 0.66f), new Color(0.6f, 0.72f, 0.48f), h / 24f);
                    pic.Set(x, y, c.r, c.g, c.b);
                }
        }

        public void Paint(Vector2 middle, float reach, Func<Vector2, float> outside, Color to)
        {
            for (int y = 0; y < pic.height; y++)
            {
                float v = v0 + (pic.height - y) / scale;
                if (Mathf.Abs(v - middle.y) > reach) continue;
                for (int x = Mathf.Max(0, (int)((middle.x - reach - u0) * scale)); x <= Mathf.Min(pic.width - 1, (int)((middle.x + reach - u0) * scale)); x++)
                    if (outside(new Vector2(u0 + x / scale, v)) <= 0f) pic.Set(x, y, to.r, to.g, to.b);
            }
        }

        public void Dot(Vector2 at, float r, Color to) => Paint(at, r + 1f, p => (p - at).magnitude - r, to);

        public void Line(IReadOnlyList<Vector2> line, float half, Color to)
        {
            for (int i = 1; i < line.Count; i++)
            {
                Vector2 a = line[i - 1], b = line[i];
                Paint((a + b) * 0.5f, (b - a).magnitude * 0.5f + half + 0.5f, p => HomeWay.Segment(p, a, b) - half, to);
            }
        }

        public void Box(Vector2 at, float wide, float deep, Color to) => Paint(at, Mathf.Max(wide, deep), p => Mathf.Max(Mathf.Abs(p.x - at.x) - wide * 0.5f, Mathf.Abs(p.y - at.y) - deep * 0.5f), to);
    }

    static void Laid(Sheet s, HomeVillagePlan plan, float least)
    {
        for (int row = 0; row < NearVillageWorks.PanRows.Length; row++)
            foreach (float u in NearVillageWorks.PanColumns) s.Box(new Vector2(u, NearVillageWorks.PanRows[row]), 3.6f, 3.8f, Color.Lerp(new Color(0.4f, 0.7f, 0.95f), Color.white, row / 5f));
        s.Box(NearVillageGround.Pans, 8.8f, 6.4f, new Color(0.35f, 0.65f, 0.95f));
        foreach (var at in NearVillageWorks.Heaps) s.Dot(at, 1.7f, Color.white);
        var plot = plan.site.Local(plan.Piece(HomePieceKind.FlaxPlot).at);
        s.Box(plot, 12f, 10f, Blue);
        s.Box(new Vector2(49.5f, -2f), 12.4f, 11.2f, Blue);
        s.Box(new Vector2(50.5f, -16.6f), 14f, 13f, new Color(0.85f, 0.72f, 0.35f));
        s.Dot(NearVillageMade.Green, 3f, new Color(0.55f, 0.8f, 0.4f));
        foreach (var w in plan.ways.OrderBy(w => w.kind == HomeWayKind.Landing)) s.Line(w.line.Select(plan.site.Local).ToList(), Mathf.Max(least, w.wide * 0.5f), w.kind == HomeWayKind.Landing ? White : Sand);
        foreach (var h in plan.huts) s.Paint(plan.site.Local(h.at), 6f, p => h.Outside(plan.site.At(p.x, p.y)), Homes[h.index]);
        s.Box(new Vector2(NearVillageMade.HammocksU, NearVillageMade.HammocksV), NearVillageMade.HammocksWide, NearVillageMade.HammocksDeep, Purple);
    }

    public static int Run(string[] args)
    {
        string folder = args.Length > 1 ? args[1] : ".";
        Directory.CreateDirectory(folder);
        var plan = NearIsleGround.Made.Plan;
        var made = TestGroundVillages.Plan(NearVillageMade.Key);
        var s = new Sheet(plan, -50f, -40f, 62f, 50f, 10f);
        Laid(s, plan, 0f);
        foreach (var kind in new[] { HomePieceKind.Stall, HomePieceKind.AskBoard }) s.Dot(plan.site.Local(plan.Piece(kind).at), 1.1f, Purple);
        s.Dot(NearVillageMade.Well, 1f, Blue);
        s.Dot(Vector2.zero, 1.1f, Red);
        s.Box(new Vector2(0f, NearTern.FishAt), 6f, 1f, Red);
        foreach (var (recipe, corner, turn) in made.pieces)
            foreach (var g in recipe.glows.Where(g => g.look == CityLooks.Glow))
            {
                var at = corner + Quaternion.Euler(0f, turn, 0f) * g.at;
                s.Dot(plan.site.Local(new Vector2(at.x, at.z)), 0.35f, Lamp);
            }
        s.pic.Save(Path.Combine(folder, "key.png"));
        var isle = new Sheet(plan, -210f, -330f, 210f, 190f, 2.4f);
        Laid(isle, plan, 0.6f);
        for (float v = 40f; v < 188f; v += 6f) isle.Line(new[] { new Vector2(0f, v), new Vector2(0f, v + 3f) }, 0.5f, White);
        isle.Line(NearIsleFinds.Round(plan).Select(plan.site.Local).ToList(), 0.6f, Purple);
        isle.Dot(NearVillageMade.Summit, 5f, White);
        isle.Dot(NearVillageMade.Summit, 2.6f, Red);
        isle.Dot(new Vector2(0f, NearTern.FishAt), 2.6f, Red);
        foreach (float b in new[] { NearIsleFinds.RaftBearing, NearIsleFinds.ShellsBearing, NearIsleFinds.ClamBearing, NearIsleFinds.HammockBearing }) isle.Dot(NearIsleFinds.Ashore(plan, b, 1.2f), 4f, Purple);
        foreach (float e in new[] { -1f, 1f }) isle.Dot(new Vector2(e * (NearIsleFinds.GapHalf + 1.8f), NearIsleFinds.GapAt), 2f, Lamp);
        isle.pic.Save(Path.Combine(folder, "isle.png"));
        File.WriteAllText(Path.Combine(folder, "table.md"), Table(plan));
        Console.WriteLine($"key.png, isle.png and table.md in {folder}");
        return 0;
    }

    static string Table(HomeVillagePlan plan)
    {
        Vector2 At(float u, float v) => plan.site.At(u, v);
        var landing = plan.Piece(HomePieceKind.Landing).at;
        var work = new[] { At(NearVillageMade.PansWay, 0f), At(28f, -10.1f), At(-8f, NearVillageMade.WalkV), landing, At(4f, 12.5f) };
        var to = new (string what, Vector2 at)[] { ("the well", At(NearVillageMade.Well.x, NearVillageMade.Well.y + 1.5f)), ("the fire", At(0f, 3.8f)), ("the stall", work[4]), ("the landing", landing) };
        var lines = new List<string> { $"| home | {string.Join(" | ", to.Select(t => t.what))} | its work |", "|---|---:|---:|---:|---:|---:|" };
        foreach (var h in plan.huts) lines.Add($"| {h.name} | {string.Join(" | ", to.Select(t => t.at).Append(work[h.index]).Select(p => $"{HomeVillageWalks.Walk(plan, h.DoorOut, p):0} m"))} |");
        lines.Add("");
        lines.Add($"A crew: from the landing to the stall {HomeVillageWalks.Walk(plan, landing, work[4]):0} m, to the hammock house {HomeVillageWalks.Walk(plan, landing, At(NearVillageMade.HammocksU, NearVillageMade.HammocksV - 3.8f)):0} m, to the tern {HomeVillageWalks.Walk(plan, landing, At(1.6f, -128f)):0} m.");
        return string.Join("\n", lines) + "\n";
    }
}
