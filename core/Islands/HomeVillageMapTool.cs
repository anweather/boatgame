using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

// The home village's maps and table with no Unity: `home-village-map <folder>` lays the village as made on the home island and writes key.png (the plan in flat colours, sea up: the main way, the lesser ways, homes by where they stand, works, open ground, water, lamps, the flame tree's crown), flow.png (how many people pass along each way of a morning, a day and an evening, as wide as they are many) and table.md (each home's walk to the spring, the green, the fire, the stall and the dock, the lamps along the main way, from how much of the ways the flame tree is seen).
public static class HomeVillageMapTool
{
    const float U0 = -42f, U1 = 42f, V0 = -36f, V1 = 60f, Scale = 9f;

    sealed class Sheet
    {
        public readonly int w = (int)((U1 - U0) * Scale), h = (int)((V1 - V0) * Scale);
        readonly Color[] c;
        readonly HomeVillageSite site;

        public Sheet(HomeVillagePlan plan)
        {
            site = plan.site;
            c = new Color[w * h];
            for (int j = 0; j < h; j++)
                for (int i = 0; i < w; i++)
                {
                    float y = plan.Ground(site.At(U0 + i / Scale, V0 + j / Scale));
                    c[j * w + i] = y < 0f ? Color.Lerp(new Color(0.55f, 0.8f, 0.84f), new Color(0.36f, 0.6f, 0.72f), -y / 4f) : y < 2.2f ? new Color(0.95f, 0.9f, 0.76f) : new Color(0.8f, 0.87f, 0.7f);
                    if (y > 2.2f && Mathf.Repeat(y, 1f) < 0.05f) c[j * w + i] = new Color(0.7f, 0.79f, 0.6f);
                }
        }

        public void Paint(Vector2 middle, float reach, Func<Vector2, float> outside, Color to, float a = 1f)
        {
            for (int j = Mathf.Max(0, (int)((middle.y - reach - V0) * Scale)); j <= Mathf.Min(h - 1, (int)((middle.y + reach - V0) * Scale)); j++)
                for (int i = Mathf.Max(0, (int)((middle.x - reach - U0) * Scale)); i <= Mathf.Min(w - 1, (int)((middle.x + reach - U0) * Scale)); i++)
                {
                    float d = outside(new Vector2(U0 + i / Scale, V0 + j / Scale));
                    float cover = Mathf.Clamp01(0.5f - d * Scale) * a;
                    if (cover > 0f) c[j * w + i] = Color.Lerp(c[j * w + i], to, cover);
                }
        }

        public void Dot(Vector2 at, float r, Color to, float a = 1f) => Paint(at, r + 1f, p => (p - at).magnitude - r, to, a);

        public void Ring(Vector2 at, float r, float thick, Color to) => Paint(at, r + 1f, p => Mathf.Abs((p - at).magnitude - r) - thick, to);

        public void Line(Vector2 a, Vector2 b, float half, Color to, float share = 1f) => Paint((a + b) * 0.5f, (a - b).magnitude * 0.5f + half + 1f, p => HomeWay.Segment(p, a, b) - half, to, share);

        public void Into(Picture pic, int ox)
        {
            for (int j = 0; j < h; j++)
                for (int i = 0; i < w; i++) pic.Set(ox + i, h - 1 - j, c[j * w + i].r, c[j * w + i].g, c[j * w + i].b);
        }
    }

    public static int Run(string[] args)
    {
        string folder = args.Length > 1 ? args[1] : ".";
        Directory.CreateDirectory(folder);
        var plan = HomeIslandGround.Made.Plan;
        var made = TestGroundVillages.Plan(HomeVillageMade.Key);
        var site = plan.site;
        var lamps = made.pieces.SelectMany(p => p.recipe.glows.Where(g => g.look == CityLooks.Glow).Select(g => p.corner + Quaternion.Euler(0f, p.turn, 0f) * g.at)).Select(l => site.Local(new Vector2(l.x, l.z))).ToList();
        Key(plan, lamps, Path.Combine(folder, "key.png"));
        Flow(plan, Path.Combine(folder, "flow.png"));
        Table(plan, lamps, Path.Combine(folder, "table.md"));
        return 0;
    }

    static void Houses(Sheet s, HomeVillagePlan plan, bool colours)
    {
        foreach (var h in plan.huts)
        {
            var at = plan.site.Local(h.at);
            var to = !colours ? new Color(0.62f, 0.55f, 0.45f) : h.form == HomeForm.Shed ? new Color(0.45f, 0.35f, 0.55f) : at.y > 20f ? new Color(0.85f, 0.45f, 0.25f) : at.x < -5f ? new Color(0.25f, 0.45f, 0.7f) : new Color(0.88f, 0.62f, 0.2f);
            s.Paint(at, Mathf.Max(h.wide, h.deep), p => h.Outside(plan.site.At(p.x, p.y)), to);
            var door = plan.site.Local(h.Door);
            if (h.form != HomeForm.Shed) s.Dot(door, 0.45f, Color.white);
        }
        var loom = plan.site.Local(plan.Piece(HomePieceKind.Loom).at);
        var rim = new Vector2(HomeVillageKit.SailsWide * 0.5f - 2.2f, HomeVillageKit.SailsDeep * 0.5f - 2.2f);
        s.Paint(loom, 6f, p => new Vector2(Mathf.Max(0f, Mathf.Abs(p.x - loom.x) - rim.x), Mathf.Max(0f, Mathf.Abs(p.y - loom.y) - rim.y)).magnitude - 2.2f, colours ? new Color(0.45f, 0.35f, 0.55f) : new Color(0.62f, 0.55f, 0.45f));
        var foot = plan.site.Local(plan.site.dockFrom);
        s.Line(foot, foot + Vector2.up * (plan.site.dockLength + 1f), 1.2f, new Color(0.5f, 0.38f, 0.26f));
        s.Line(foot + new Vector2(-2.3f, plan.site.dockLength + 1.3f), foot + new Vector2(2.3f, plan.site.dockLength + 1.3f), 1.3f, new Color(0.5f, 0.38f, 0.26f));
    }

    static void Key(HomeVillagePlan plan, List<Vector2> lamps, string file)
    {
        var s = new Sheet(plan);
        Color ways = new(0.98f, 0.96f, 0.9f), lesser = new(0.86f, 0.8f, 0.68f), open = new(0.62f, 0.8f, 0.45f), water = new(0.15f, 0.55f, 0.8f);
        s.Dot(Vector2.zero, 6.6f, new Color(0.96f, 0.88f, 0.72f));
        s.Dot(HomeVillageWorks.GreenAt, 3.6f, open);
        s.Paint(new Vector2(2.6f, -21.2f), 8f, p => Mathf.Max(Mathf.Abs(p.x - 2.6f) - 4f, Mathf.Abs(p.y + 21.2f) - 2.8f), new Color(0.45f, 0.62f, 0.3f));
        s.Dot(new Vector2(11.4f, 7.6f), 4.2f, new Color(0.93f, 0.85f, 0.7f));
        foreach (var w in plan.site.keptWays)
            for (int i = 1; i < w.Length; i++) s.Line(plan.site.Local(w[i - 1]), plan.site.Local(w[i]), 0.7f, lesser);
        foreach (var w in plan.ways.OrderBy(w => w.kind == HomeWayKind.Landing))
            for (int i = 1; i < w.line.Length; i++) s.Line(plan.site.Local(w.line[i - 1]), plan.site.Local(w.line[i]), w.kind == HomeWayKind.Landing ? 1f : w.wide * 0.5f, w.kind == HomeWayKind.Landing ? ways : lesser);
        Houses(s, plan, true);
        s.Dot(HomeVillageWorks.SpringAt, 1.1f, water);
        s.Dot(Vector2.zero, 1f, new Color(0.9f, 0.25f, 0.1f));
        s.Dot(HomeVillageWorks.StallAt, 1.2f, new Color(0.45f, 0.35f, 0.55f));
        s.Dot(HomeVillageWorks.Board, 0.7f, new Color(0.45f, 0.35f, 0.55f));
        s.Dot(plan.site.Local(plan.Piece(HomePieceKind.Bell).at), 0.6f, new Color(0.9f, 0.25f, 0.1f));
        foreach (float x in new[] { -HomeVillageWorks.GateHalf, HomeVillageWorks.GateHalf }) s.Dot(new Vector2(x, HomeVillageWorks.GateAt), 0.6f, new Color(0.35f, 0.12f, 0.1f));
        s.Dot(HomeVillageWorks.Tree, HomeFlameTree.Spread, new Color(0.9f, 0.2f, 0.12f), 0.16f);
        s.Ring(HomeVillageWorks.Tree, HomeFlameTree.Spread, 0.25f, new Color(0.85f, 0.15f, 0.1f));
        s.Dot(HomeVillageWorks.Tree, 1.5f, new Color(0.5f, 0.1f, 0.08f));
        foreach (var l in lamps) s.Dot(l, 0.32f, new Color(1f, 0.85f, 0.1f));
        var pic = new Picture(s.w, s.h);
        s.Into(pic, 0);
        pic.Save(file);
        Console.WriteLine(file);
    }

    static void Flow(HomeVillagePlan plan, string file)
    {
        var hours = new[] { (FolkHour.Morning, new Color(0.2f, 0.45f, 0.75f)), (FolkHour.Day, new Color(0.85f, 0.45f, 0.1f)), (FolkHour.Evening, new Color(0.6f, 0.15f, 0.35f)) };
        Picture pic = null;
        int at = 0;
        foreach (var (hour, colour) in hours)
        {
            var s = new Sheet(plan);
            Houses(s, plan, false);
            foreach (var (a, b, people) in HomeVillageWalks.Flow(plan, hour)) s.Line(plan.site.Local(a), plan.site.Local(b), 0.16f + 0.11f * people, colour);
            s.Dot(HomeVillageWorks.SpringAt, 0.9f, new Color(0.15f, 0.55f, 0.8f));
            pic ??= new Picture(s.w * 3 + 40, s.h);
            s.Into(pic, at);
            at += s.w + 20;
        }
        pic.Save(file);
        Console.WriteLine(file);
    }

    static void Table(HomeVillagePlan plan, List<Vector2> lamps, string file)
    {
        var places = HomeVillageWalks.Places(plan);
        var homes = plan.huts.Where(h => h.form != HomeForm.Shed).ToList();
        var lines = new List<string> { $"| home | {string.Join(" | ", places.Select(p => p.what))} |", $"|---|{string.Join("|", places.Select(_ => "---:"))}|" };
        var all = homes.Select(h => places.Select(p => HomeVillageWalks.Walk(plan, h.DoorOut, p.at)).ToArray()).ToList();
        for (int i = 0; i < homes.Count; i++) lines.Add($"| {homes[i].name} | {string.Join(" | ", all[i].Select(d => $"{d:0} m"))} |");
        float Middle(int k) => all.Select(a => a[k]).OrderBy(d => d).ElementAt(homes.Count / 2);
        lines.Add($"| **middle** | {string.Join(" | ", places.Select((_, k) => $"{Middle(k):0} m"))} |");
        lines.Add($"| **farthest** | {string.Join(" | ", places.Select((_, k) => $"{all.Max(a => a[k]):0} m"))} |");
        var way = plan.ways.Single(w => w.kind == HomeWayKind.Landing).line.Select(plan.site.Local).ToList();
        lines.Add("");
        lines.Add($"The main way from the dock's foot to the fire is {plan.ways.Single(w => w.kind == HomeWayKind.Landing).Length:0} m; the darkest place on it is {way.Max(p => lamps.Min(l => (l - p).magnitude)):0.0} m from a lamp. {lamps.Count} lamps in all.");
        int seen = 0, tried = 0;
        foreach (var w in plan.ways)
            foreach (var q in w.line)
            {
                tried++;
                if (Sees(plan, q)) seen++;
            }
        lines.Add($"The flame tree's crown is seen from {100f * seen / tried:0}% of all the ways.");
        File.WriteAllText(file, string.Join("\n", lines) + "\n");
        foreach (var l in lines) Console.WriteLine(l);
    }

    static bool Sees(HomeVillagePlan plan, Vector2 from)
    {
        var tree = plan.site.At(HomeVillageWorks.Tree.x, HomeVillageWorks.Tree.y);
        float eye = plan.Ground(from) + 1.65f, top = plan.Ground(tree) + HomeFlameTree.High - 1.5f;
        float far = (tree - from).magnitude;
        for (float d = 0.5f; d < far - HomeFlameTree.Spread * 0.5f; d += 0.4f)
        {
            var p = Vector2.Lerp(from, tree, d / far);
            float y = Mathf.Lerp(eye, top, d / far);
            foreach (var h in plan.huts)
                if (h.Outside(p) < 0.8f && y > h.floor + 1.9f && y < h.floor + h.wall + Mathf.Min(h.wide, h.deep) * 0.5f - Mathf.Max(0f, h.Outside(p) + 2f) * 0.3f) return false;
        }
        return true;
    }
}
