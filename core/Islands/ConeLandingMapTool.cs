using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

// The cone landing's maps and table with no Unity: `cone-landing-map <folder>` writes key.png (the plan in flat colours, the mountain up: the stair, the streets, the lesser steps, homes by quarter, works, shops, water, greens, lamps, gates, the watch), flow.png (how many people pass along each way at dawn, at noon and at dusk, as wide as they are many) and table.md (each home's walk to water, a green, the market, its work and the mole, the stair's lamps, and from how much of all the streets the temple is seen).
[PlaceTool("cone-landing-map")]
public static class ConeLandingMapTool
{
    const float X0 = 372f, X1 = 528f, Z0 = 252f, Z1 = 556f, Scale = 6f;

    sealed class Sheet
    {
        public readonly int w = (int)((X1 - X0) * Scale), h = (int)((Z1 - Z0) * Scale);
        readonly Color[] c;

        public Sheet()
        {
            c = new Color[w * h];
            for (int j = 0; j < h; j++)
                for (int i = 0; i < w; i++)
                {
                    float x = X0 + i / Scale, z = Z0 + j / Scale, y = ConeLandingGround.HeightAt(x, z), k = Mathf.Clamp01(y / 70f);
                    c[j * w + i] = y < 0f ? Color.Lerp(new Color(0.6f, 0.82f, 0.86f), new Color(0.38f, 0.62f, 0.74f), -y / 5f) : Color.Lerp(new Color(0.83f, 0.82f, 0.8f), new Color(0.62f, 0.54f, 0.5f), k);
                    if (y > 1f && Mathf.Repeat(y, 5.5f) < 0.2f) c[j * w + i] = new Color(0.55f, 0.5f, 0.47f);
                }
        }

        void Paint(Vector2 middle, float reach, Func<Vector2, float> outside, Color to, float a = 1f)
        {
            for (int j = Mathf.Max(0, (int)((middle.y - reach - Z0) * Scale)); j <= Mathf.Min(h - 1, (int)((middle.y + reach - Z0) * Scale)); j++)
                for (int i = Mathf.Max(0, (int)((middle.x - reach - X0) * Scale)); i <= Mathf.Min(w - 1, (int)((middle.x + reach - X0) * Scale)); i++)
                {
                    float cover = Mathf.Clamp01(0.5f - outside(new Vector2(X0 + i / Scale, Z0 + j / Scale)) * Scale) * a;
                    if (cover > 0f) c[j * w + i] = Color.Lerp(c[j * w + i], to, cover);
                }
        }

        public void Dot(Vector2 at, float r, Color to, float a = 1f) => Paint(at, r + 1f, p => (p - at).magnitude - r, to, a);

        public void Line(Vector2 a, Vector2 b, float half, Color to) => Paint((a + b) * 0.5f, (a - b).magnitude * 0.5f + half + 1f, p =>
        {
            var d = b - a;
            float t = Mathf.Clamp01(Vector2.Dot(p - a, d) / Mathf.Max(1e-5f, d.sqrMagnitude));
            return (p - a - d * t).magnitude - half;
        }, to);

        public void Box(SettlementBuilding b, Color to) => Paint(b.at, Mathf.Max(b.wide, b.deep), p =>
        {
            var d = p - b.at;
            return Mathf.Max(Mathf.Abs(Vector2.Dot(d, b.Across)) - b.wide * 0.5f, Mathf.Abs(Vector2.Dot(d, b.front)) - b.deep * 0.5f);
        }, to);

        public void Into(Picture pic, int ox)
        {
            for (int j = 0; j < h; j++)
                for (int i = 0; i < w; i++) pic.Set(ox + i, h - 1 - j, c[j * w + i].r, c[j * w + i].g, c[j * w + i].b);
        }
    }

    static readonly Color Water = new(0.12f, 0.5f, 0.85f), Green = new(0.45f, 0.72f, 0.3f), Lamp = new(1f, 0.85f, 0.1f), Watch = new(0.85f, 0.15f, 0.1f);

    static SettlementPlan plan;

    public static int Run(string[] args)
    {
        string folder = args.Length > 1 ? args[1] : ".";
        Directory.CreateDirectory(folder);
        plan = TestGroundVillages.Plan(ConeLanding.Key);
        var lamps = plan.pieces.SelectMany(p => p.recipe.glows.Select(g => p.corner + Quaternion.Euler(0f, p.turn, 0f) * g.at)).Select(l => new Vector2(l.x, l.z)).ToList();
        Key(lamps, Path.Combine(folder, "key.png"));
        Flow(Path.Combine(folder, "flow.png"));
        Table(lamps, Path.Combine(folder, "table.md"));
        return 0;
    }

    static Color Of(ConeHome h) => h.kit == ConeLandingData.Temple ? new Color(0.75f, 0.12f, 0.08f) : h.kit == ConeLandingData.Tower ? Watch : ConeHouseKit.Shop(h) || h.trade == ConeTrade.Innkeeper ? new Color(0.9f, 0.55f, 0.15f) : h.people == 0 ? new Color(0.45f, 0.33f, 0.58f)
        : h.terrace == 6 ? new Color(0.98f, 0.93f, 0.75f) : h.terrace >= 3 ? new Color(0.86f, 0.72f, 0.48f) : new Color(0.3f, 0.42f, 0.62f);

    static void Key(List<Vector2> lamps, string file)
    {
        var s = new Sheet();
        foreach (var (name, k, r, along, wide, deep) in ConeLanding.Greens) s.Line(ConeLandingGround.At(r, along - wide * 0.3f), ConeLandingGround.At(r, along + wide * 0.3f), deep * 0.45f, Green);
        s.Line(ConeLandingGround.At(232f, -34f), ConeLandingGround.At(232f, 34f), 9f, new Color(0.98f, 0.9f, 0.7f));
        s.Line(ConeLandingGround.At(286f, -18f), ConeLandingGround.At(286f, 18f), 10f, new Color(0.98f, 0.9f, 0.7f));
        foreach (var w in ConeLanding.Paths.OrderBy(w => w.kind is ConeWay.Stair or ConeWay.Quay ? 2 : w.kind == ConeWay.Street ? 1 : 0))
            for (int i = 1; i < w.line.Length; i++)
                s.Line(w.line[i - 1], w.line[i], w.kind is ConeWay.Door or ConeWay.Lane ? 0.45f : w.half, w.kind switch { ConeWay.Stair or ConeWay.Quay => Color.white, ConeWay.Street => new Color(0.95f, 0.88f, 0.74f), ConeWay.Steps => new Color(0.75f, 0.65f, 0.85f), ConeWay.Ramp => new Color(0.85f, 0.7f, 0.5f), _ => new Color(0.9f, 0.85f, 0.78f) });
        foreach (var b in plan.buildings) s.Box(b, Of(ConeLanding.Home(b)));
        foreach (var b in plan.buildings) s.Dot(ConeLanding.DoorOut(b), 0.4f, Color.white);
        foreach (var (r, along, _, _) in ConeLandingWorks.Stalls) s.Dot(ConeLandingGround.At(r, along), 1.4f, new Color(0.9f, 0.55f, 0.15f));
        foreach (var w in ConeLanding.Waters) s.Dot(ConeLandingGround.At(w.r, w.s), 1.3f, Water);
        s.Dot(ConeLanding.Vane, 5f, new Color(0.3f, 0.75f, 0.8f), 0.6f);
        s.Dot(ConeLanding.MarketTree, 2.6f, Green);
        foreach (float e in new[] { -1f, 1f }) foreach (float r in new[] { -4.2f, 4.2f }) s.Dot(ConeLandingGround.At(ConeLanding.StreetMiddle(2) + r, e * 64f), 1.3f, Color.black);
        for (int k = 1; k < 7; k++) foreach (float e in new[] { -1f, 1f }) if (k != 2) s.Dot(ConeLandingGround.At(ConeLanding.StreetMiddle(k), e * 64f), 0.8f, new Color(0.2f, 0.17f, 0.17f));
        foreach (var l in lamps) s.Dot(l, 0.35f, Lamp);
        var pic = new Picture(s.w, s.h);
        s.Into(pic, 0);
        pic.Save(file);
        Console.WriteLine(file);
    }

    static Vector2 P(float r, float s) => ConeLandingGround.At(r, s);

    static Vector2 Door(string name) => ConeLanding.DoorOut(plan.buildings.First(b => b.household.name == name));

    static Vector2 Market => P(232f, -8f);

    static Vector2 WorkOf(ConeTrade t) => t switch
    {
        ConeTrade.Fisher or ConeTrade.NetMaker or ConeTrade.Diver or ConeTrade.PumiceGatherer or ConeTrade.ShipOwner => P(320f, 0f),
        ConeTrade.GlassBlower or ConeTrade.BeadMaker => Door("the great glasshouse"),
        ConeTrade.Smith or ConeTrade.VaneMaker => Door("the forge"),
        ConeTrade.Potter => Door("the pottery"),
        ConeTrade.BathKeeper => Door("the hot spring"),
        ConeTrade.FireKeeper or ConeTrade.Caller or ConeTrade.LampLighter => Door("the fire temple"),
        ConeTrade.GoatLeader or ConeTrade.Mason or ConeTrade.Merchant => P(283f, 8f),
        ConeTrade.FernCutter or ConeTrade.SeedKeeper or ConeTrade.Healer => P(ConeLanding.StreetMiddle(2), 60f),
        _ => Market,
    };

    static IEnumerable<(Vector2 from, Vector2 to, int people)> Walks(int hour)
    {
        foreach (int i in ConeLandingData.Homes)
        {
            var h = ConeLandingData.All[i];
            var door = ConeLanding.DoorOut(plan.buildings[i]);
            var (far, _) = ConeWalks.From(ConeWalks.Nearest(door));
            Vector2 Near(IEnumerable<Vector2> all) => all.OrderBy(p => far[ConeWalks.Nearest(p)]).First();
            var water = Near(ConeLanding.Waters.Select(w => P(w.r, w.s)));
            var green = Near(ConeLanding.Greens.Select(g => P(g.r, g.s)));
            int grown = Mathf.Min(2, h.people), young = h.people - grown;
            if (hour == 0)
            {
                yield return (door, water, 1);
                yield return (door, WorkOf(h.trade), grown);
                if (i % 3 == 0) yield return (door, Door("the fire temple"), 1);
            }
            else if (hour == 1)
            {
                yield return (door, Market, 1);
                if (young > 0) yield return (door, green, young);
                yield return (WorkOf(h.trade), Market, 1);
                if (i % 4 == 0) yield return (door, Door("the hot spring"), 1);
            }
            else
            {
                yield return (WorkOf(h.trade), door, grown);
                yield return (door, water, 1);
                if (i % 2 == 0) yield return (door, Door("Tolik's inn"), 1);
                if (i % 5 == 0) yield return (door, ConeLanding.Vane, 1);
            }
        }
    }

    static void Flow(string file)
    {
        var colours = new[] { new Color(0.15f, 0.4f, 0.75f), new Color(0.88f, 0.42f, 0.05f), new Color(0.6f, 0.1f, 0.35f) };
        Picture pic = null;
        for (int hour = 0; hour < 3; hour++)
        {
            var s = new Sheet();
            foreach (var b in plan.buildings) s.Box(b, new Color(0.7f, 0.66f, 0.62f));
            var many = new Dictionary<(int, int), int>();
            foreach (var (from, to, people) in Walks(hour))
            {
                var through = ConeWalks.Walk(from, to).through;
                for (int i = 1; i < through.Count; i++)
                {
                    var key = (Mathf.Min(through[i - 1], through[i]), Mathf.Max(through[i - 1], through[i]));
                    many[key] = many.GetValueOrDefault(key) + people;
                }
            }
            foreach (var ((a, b), n) in many) s.Line(ConeWalks.Node(a), ConeWalks.Node(b), 0.2f + 0.055f * n, colours[hour]);
            foreach (var w in ConeLanding.Waters) s.Dot(P(w.r, w.s), 1.1f, Water);
            pic ??= new Picture(s.w * 3 + 40, s.h);
            s.Into(pic, hour * (s.w + 20));
        }
        pic.Save(file);
        Console.WriteLine(file);
    }

    static void Table(List<Vector2> lamps, string file)
    {
        var homes = ConeLandingData.Homes.ToList();
        var rows = homes.Select(i =>
        {
            var (far, _) = ConeWalks.From(ConeWalks.Nearest(ConeLanding.DoorOut(plan.buildings[i])));
            float To(IEnumerable<Vector2> at) => at.Min(p => far[ConeWalks.Nearest(p)]);
            return (ConeLandingData.All[i].name, metres: new[] { To(ConeLanding.Waters.Select(w => P(w.r, w.s))), To(ConeLanding.Greens.Select(g => P(g.r, g.s))), To(new[] { Market }), To(new[] { WorkOf(ConeLandingData.All[i].trade) }), To(new[] { P(ConeLandingGround.QuayEdge, 0f) }) });
        }).ToList();
        var lines = new List<string> { "| home | fresh water | a green | the market | its work | the quay |", "|---|---:|---:|---:|---:|---:|" };
        foreach (var (name, m) in rows) lines.Add($"| {name} | {string.Join(" | ", m.Select(d => $"{d:0} m"))} |");
        lines.Add($"| **middle** | {string.Join(" | ", Enumerable.Range(0, 5).Select(k => $"{rows.Select(r => r.metres[k]).OrderBy(d => d).ElementAt(rows.Count / 2):0} m"))} |");
        lines.Add($"| **farthest** | {string.Join(" | ", Enumerable.Range(0, 5).Select(k => $"{rows.Max(r => r.metres[k]):0} m"))} |");
        var stair = ConeLanding.Paths.Where(p => p.kind is ConeWay.Stair or ConeWay.Quay).SelectMany(p => p.line).ToList();
        float Dark(IEnumerable<Vector2> line) => line.Max(p => lamps.Min(l => (l - p).magnitude));
        lines.Add("");
        lines.Add($"The stair from the mole's head to the temple is {ConeWalks.Walk(P(ConeLanding.MoleEnd, 0f), P(92f, 0f)).metres:0} m; the darkest place on it is {Dark(Enumerable.Range(0, 246).Select(k => P(ConeLanding.MoleEnd - k, 0f))):0.0} m from a lamp. On the level streets the darkest is {Dark(ConeLanding.Paths.Where(p => p.kind == ConeWay.Street).SelectMany(p => p.line)):0.0} m from one. {lamps.Count} lights stand or hang out of doors.");
        int seen = 0, tried = 0;
        foreach (var w in ConeLanding.Paths.Where(p => p.kind is not ConeWay.Door and not ConeWay.Road))
            for (int i = 0; i < w.line.Length; i++)
            {
                tried++;
                if (Sees(w.line[i], w.level[i] + 1.6f)) seen++;
            }
        lines.Add($"The temple's horns are seen from {100f * seen / tried:0}% of all the ways; {ConeLandingData.All.Sum(h => h.people)} people live in {homes.Count} homes.");
        File.WriteAllText(file, string.Join("\n", lines) + "\n");
        foreach (var l in lines) Console.WriteLine(l);
        _ = stair;
    }

    static bool Sees(Vector2 from, float eye)
    {
        var to = P(ConeLandingGround.PlatformAt, 0f);
        float top = ConeLandingGround.Platform + ConeTempleKit.Court + ConeTempleKit.Horns * 0.8f, far = (to - from).magnitude;
        for (float d = 1f; d < far - 24f; d += 0.7f)
        {
            var p = Vector2.Lerp(from, to, d / far);
            float y = Mathf.Lerp(eye, top, d / far);
            if (ConeLandingGround.HeightAt(p.x, p.y) > y) return false;
            foreach (var b in plan.buildings)
            {
                var o = p - b.at;
                if (b.floor + ConeLandingGround.Rise > y && Mathf.Abs(Vector2.Dot(o, b.Across)) < b.wide * 0.5f && Mathf.Abs(Vector2.Dot(o, b.front)) < b.deep * 0.5f && b.floor < ConeLandingGround.Platform) return false;
            }
        }
        return true;
    }
}
