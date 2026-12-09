// The interior plan's pictures and counts (C147) without the Editor: for the valley's fishing quarter and each of the five villages, every cottage furnished seen from above in its own frame (front wall at the bottom, the hearth's gable marked), its walls, door, windows and partition, each thing a box of its kind's colour and code, the trodden ways from the door; a stretch of the quarter as it stands in the world; a legend of the codes; and a line a cottage of who lives there and what they have. things-interior [folder] [--quiet]; --views prints the eyes the test grounds picture each place by: inside the furnished cottage, at its door, a toy strayed in a yard, and from the gate of three homes (its own and the two with the most yard things), the figure stood behind each eye.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class ThingsInteriorTool
{
    const int Scale = 36;

    public static int Run(string[] args)
    {
        if (args.Contains("--views")) return Views();
        string into = args.Length > 1 && !args[1].StartsWith("--") ? args[1] : "docs/design/studies/city-from-ground/things/interior";
        bool quiet = args.Contains("--quiet");
        Directory.CreateDirectory(into);
        var counts = new SortedDictionary<ThingKind, int>();
        int missing = 0, cottages = 0;
        foreach (var place in CottageInteriors.Places)
        {
            var lays = CottageInteriors.Of(place);
            Console.WriteLine($"{place}: {lays.Count} cottages");
            foreach (var lay in lays)
            {
                cottages++;
                missing += lay.missing.Count;
                foreach (var t in lay.things) counts[t.kind] = counts.TryGetValue(t.kind, out int n) ? n + 1 : 1;
                if (quiet && lay.missing.Count == 0) continue;
                var c = lay.cottage;
                Console.WriteLine($"  {c.name,-34} {c.wide:0.0}x{c.deep:0.0} {(lay.twoRooms ? "two rooms" : "one room ")} {lay.household}; {lay.things.Count} things{(lay.missing.Count > 0 ? "; MISSING " + string.Join(", ", lay.missing) : "")}");
            }
            Sheet(place, lays, Path.Combine(into, $"{place}.png"));
        }
        Stretch(Path.Combine(into, "valley-quarter-stretch.png"));
        Legend(Path.Combine(into, "legend.png"));
        Console.WriteLine($"{cottages} cottages, {missing} things missing");
        foreach (var (k, n) in counts) Console.WriteLine($"  {k,-14} {n}");
        return missing == 0 ? 0 : 1;
    }

    public static string Code(ThingKind k) => k switch
    {
        ThingKind.Table => "TA",
        ThingKind.Bench => "BE",
        ThingKind.Stool => "ST",
        ThingKind.Chair => "CH",
        ThingKind.BoxBed => "BB",
        ThingKind.Cradle => "CR",
        ThingKind.Chest => "CS",
        ThingKind.Shelf => "SH",
        ThingKind.Dresser => "DR",
        ThingKind.Hearth => "HE",
        ThingKind.Pot => "PO",
        ThingKind.Kettle => "KE",
        ThingKind.Loom => "LO",
        ThingKind.SpinningWheel => "SW",
        ThingKind.Barrel => "BA",
        ThingKind.Basket => "BS",
        ThingKind.Sack => "SK",
        ThingKind.Crock => "CK",
        ThingKind.PeatStack => "PT",
        ThingKind.Bucket => "BU",
        ThingKind.Spade => "SP",
        ThingKind.Shovel => "SV",
        ThingKind.Hoe => "HO",
        ThingKind.Rake => "RA",
        ThingKind.Pitchfork => "PF",
        ThingKind.Scythe => "SC",
        ThingKind.Axe => "AX",
        ThingKind.Broom => "BR",
        ThingKind.Oar => "OA",
        ThingKind.Anvil => "AN",
        ThingKind.NetHeap => "NH",
        ThingKind.NetFloat => "NF",
        ThingKind.CrabPot => "CP",
        ThingKind.FishBasket => "FB",
        ThingKind.Doll => "DO",
        ThingKind.SpinningTop => "TP",
        ThingKind.Ball => "BL",
        ThingKind.ToyBoat => "TB",
        ThingKind.WashTub => "WT",
        ThingKind.Ladder => "LA",
        _ => k.ToString().Substring(0, 2).ToUpperInvariant(),
    };

    public static Color Colour(ThingKind k) => k switch
    {
        ThingKind.Hearth => new Color(0.85f, 0.3f, 0.15f),
        ThingKind.BoxBed or ThingKind.Cradle => new Color(0.55f, 0.25f, 0.3f),
        ThingKind.Table or ThingKind.Bench or ThingKind.Stool or ThingKind.Chair or ThingKind.Chest or ThingKind.Dresser => new Color(0.6f, 0.42f, 0.22f),
        ThingKind.Shelf or ThingKind.Crock or ThingKind.Pot or ThingKind.Kettle => new Color(0.35f, 0.35f, 0.38f),
        ThingKind.Loom or ThingKind.SpinningWheel => new Color(0.75f, 0.62f, 0.3f),
        ThingKind.Barrel or ThingKind.Basket or ThingKind.Sack or ThingKind.PeatStack or ThingKind.Bucket => new Color(0.78f, 0.68f, 0.45f),
        ThingKind.NetHeap or ThingKind.NetFloat or ThingKind.CrabPot or ThingKind.FishBasket or ThingKind.Oar => new Color(0.2f, 0.55f, 0.55f),
        ThingKind.Doll or ThingKind.SpinningTop or ThingKind.Ball or ThingKind.ToyBoat => new Color(0.85f, 0.25f, 0.7f),
        _ => new Color(0.35f, 0.45f, 0.6f),
    };

    static readonly Color Paper = new(0.96f, 0.95f, 0.91f), Earth = new(0.86f, 0.8f, 0.7f), WallC = new(0.42f, 0.4f, 0.38f), Ink = new(0.12f, 0.12f, 0.12f), Glass = new(0.55f, 0.78f, 0.95f), DoorC = new(0.95f, 0.95f, 0.9f), Trod = new(0.76f, 0.68f, 0.55f);

    static void Fill(Picture pic, Color c)
    {
        for (int y = 0; y < pic.height; y++)
            for (int x = 0; x < pic.width; x++) pic.Set(x, y, c.r, c.g, c.b);
    }

    static void Rect(Picture pic, float x0, float y0, float x1, float y1, Color c)
    {
        for (int y = Mathf.RoundToInt(Mathf.Min(y0, y1)); y < Mathf.RoundToInt(Mathf.Max(y0, y1)); y++)
            for (int x = Mathf.RoundToInt(Mathf.Min(x0, x1)); x < Mathf.RoundToInt(Mathf.Max(x0, x1)); x++) pic.Set(x, y, c.r, c.g, c.b);
    }

    static void Poly(Picture pic, Vector2[] p, Color fill, Color? edge, float alpha = 1f)
    {
        float x0 = p.Min(q => q.x), x1 = p.Max(q => q.x), y0 = p.Min(q => q.y), y1 = p.Max(q => q.y);
        for (int y = Mathf.FloorToInt(y0); y <= Mathf.CeilToInt(y1); y++)
            for (int x = Mathf.FloorToInt(x0); x <= Mathf.CeilToInt(x1); x++)
            {
                var q = new Vector2(x + 0.5f, y + 0.5f);
                if (!In(p, q)) continue;
                if (alpha < 1f)
                {
                    if (x < 0 || y < 0 || x >= pic.width || y >= pic.height) continue;
                    int k = (y * pic.width + x) * 3;
                    pic.Set(x, y, Mathf.Lerp(pic.rgb[k] / 255f, fill.r, alpha), Mathf.Lerp(pic.rgb[k + 1] / 255f, fill.g, alpha), Mathf.Lerp(pic.rgb[k + 2] / 255f, fill.b, alpha));
                }
                else pic.Set(x, y, fill.r, fill.g, fill.b);
            }
        if (edge is Color e)
            for (int i = 0; i < p.Length; i++) Line(pic, p[i], p[(i + 1) % p.Length], e);
    }

    static bool In(Vector2[] p, Vector2 q)
    {
        bool inside = false;
        for (int i = 0, j = p.Length - 1; i < p.Length; j = i++)
            if ((p[i].y > q.y) != (p[j].y > q.y) && q.x < (p[j].x - p[i].x) * (q.y - p[i].y) / (p[j].y - p[i].y) + p[i].x) inside = !inside;
        return inside;
    }

    static void Line(Picture pic, Vector2 a, Vector2 b, Color c, int thick = 0)
    {
        int n = Mathf.CeilToInt(Vector2.Distance(a, b) * 1.5f) + 1;
        for (int i = 0; i <= n; i++)
        {
            var p = Vector2.Lerp(a, b, i / (float)n);
            for (int dy = -thick; dy <= thick; dy++)
                for (int dx = -thick; dx <= thick; dx++) pic.Set(Mathf.RoundToInt(p.x) + dx, Mathf.RoundToInt(p.y) + dy, c.r, c.g, c.b);
        }
    }

    static readonly Dictionary<char, string> Glyphs = new()
    {
        { 'A', "010101111101101" }, { 'B', "110101110101110" }, { 'C', "011100100100011" }, { 'D', "110101101101110" },
        { 'E', "111100110100111" }, { 'F', "111100110100100" }, { 'G', "011100101101011" }, { 'H', "101101111101101" },
        { 'I', "111010010010111" }, { 'J', "001001001101010" }, { 'K', "101101110101101" }, { 'L', "100100100100111" },
        { 'M', "101111111101101" }, { 'N', "110101101101101" }, { 'O', "010101101101010" }, { 'P', "110101110100100" },
        { 'Q', "010101101110011" }, { 'R', "110101110101101" }, { 'S', "011100010001110" }, { 'T', "111010010010010" },
        { 'U', "101101101101111" }, { 'V', "101101101101010" }, { 'W', "101101111111101" }, { 'X', "101101010101101" },
        { 'Y', "101101010010010" }, { 'Z', "111001010100111" }, { '0', "111101101101111" }, { '1', "010110010010111" },
        { '2', "110001010100111" }, { '3', "110001010001110" }, { '4', "101101111001001" }, { '5', "111100110001110" },
        { '6', "011100111101111" }, { '7', "111001010010010" }, { '8', "111101111101111" }, { '9', "111101111001110" },
        { '-', "000000111000000" }, { '=', "000111000111000" }, { ',', "000000000010100" }, { '.', "000000000000010" },
        { ':', "000010000010000" }, { '(', "010100100100010" }, { ')', "010001001001010" }, { '/', "001001010100100" },
    };

    public static void Text(Picture pic, int x, int y, string s, int scale, Color c)
    {
        foreach (char ch in s.ToUpperInvariant())
        {
            if (Glyphs.TryGetValue(ch, out var g))
                for (int r = 0; r < 5; r++)
                    for (int k = 0; k < 3; k++)
                        if (g[r * 3 + k] == '1')
                            for (int dy = 0; dy < scale; dy++)
                                for (int dx = 0; dx < scale; dx++) pic.Set(x + k * scale + dx, y + r * scale + dy, c.r, c.g, c.b);
            x += 4 * scale;
        }
    }

    static void Sheet(string place, List<InteriorLayout> lays, string path)
    {
        if (lays.Count == 0) return;
        const int width = 2200, head = 40, label = 24, pad = 14;
        var places = new List<(int x, int y)>();
        int x = 0, y = head, rowHigh = 0;
        foreach (var l in lays)
        {
            int w = Mathf.CeilToInt(l.cottage.wide * Scale) + 2 * pad, h = Mathf.CeilToInt(l.cottage.deep * Scale) + label + pad;
            w = Mathf.Max(w, 190);
            if (x + w > width) { x = 0; y += rowHigh; rowHigh = 0; }
            places.Add((x, y));
            x += w;
            rowHigh = Mathf.Max(rowHigh, h);
        }
        var pic = new Picture(width, y + rowHigh + 4);
        Fill(pic, Paper);
        Text(pic, 8, 8, $"{place} - {lays.Count} cottages furnished (C147) - front wall at the bottom, hearth gable marked red", 2, Ink);
        Text(pic, 8, 24, "codes in legend.png. dark = floor, pale = on a wall or on another thing. brown lines = trodden ways from the door", 1, Ink);
        for (int i = 0; i < lays.Count; i++)
        {
            var (ox, oy) = places[i];
            Plan(pic, lays[i], ox + pad, oy + label);
            var hh = lays[i].household;
            Text(pic, ox + pad, oy + 4, $"{i + 1}. {hh.trade} {(hh.Alone ? "alone" : $"{hh.grown}+{hh.old}+{hh.children}+{hh.babies}")} {lays[i].cottage.standing}", 1, Ink);
            Text(pic, ox + pad, oy + 12, lays[i].cottage.name.Length > 40 ? lays[i].cottage.name.Substring(0, 40) : lays[i].cottage.name, 1, new Color(0.4f, 0.4f, 0.4f));
        }
        pic.Save(path);
    }

    static void Plan(Picture pic, InteriorLayout lay, float ox, float oy)
    {
        var c = lay.cottage;
        Vector2 P(Vector2 local) => new(ox + local.x * Scale, oy + (c.deep - local.y) * Scale);
        Poly(pic, new[] { P(Vector2.zero), P(new Vector2(c.wide, 0f)), P(new Vector2(c.wide, c.deep)), P(new Vector2(0f, c.deep)) }, WallC, null);
        foreach (var (lo, hi) in lay.rooms) Poly(pic, new[] { P(lo), P(new Vector2(hi.x, lo.y)), P(hi), P(new Vector2(lo.x, hi.y)) }, Earth, null);
        if (lay.twoRooms)
        {
            var (lo, hi) = InteriorPlan.Partition(lay);
            Poly(pic, new[] { P(lo), P(new Vector2(hi.x, lo.y)), P(hi), P(new Vector2(lo.x, hi.y)) }, new Color(0.5f, 0.36f, 0.2f), null);
            var (glo, ghi) = InteriorPlan.Gap(lay);
            Poly(pic, new[] { P(glo), P(new Vector2(ghi.x, glo.y)), P(ghi), P(new Vector2(glo.x, ghi.y)) }, Earth, null);
        }
        float gx = c.hearthLeft ? 0f : c.wide - c.thick;
        Poly(pic, new[] { P(new Vector2(gx, c.deep * 0.5f - 0.35f)), P(new Vector2(gx + c.thick, c.deep * 0.5f - 0.35f)), P(new Vector2(gx + c.thick, c.deep * 0.5f + 0.35f)), P(new Vector2(gx, c.deep * 0.5f + 0.35f)) }, new Color(0.75f, 0.2f, 0.15f), null);
        foreach (var (side, o) in c.openings)
        {
            Vector2 a, b;
            if (side == 0) { a = new Vector2(o.at, 0f); b = new Vector2(o.at + o.wide, c.thick); }
            else if (side == 1) { a = new Vector2(o.at, c.deep - c.thick); b = new Vector2(o.at + o.wide, c.deep); }
            else if (side == 2) { a = new Vector2(0f, c.thick + o.at); b = new Vector2(c.thick, c.thick + o.at + o.wide); }
            else { a = new Vector2(c.wide - c.thick, c.thick + o.at); b = new Vector2(c.wide, c.thick + o.at + o.wide); }
            Poly(pic, new[] { P(a), P(new Vector2(b.x, a.y)), P(b), P(new Vector2(a.x, b.y)) }, o.IsDoor ? DoorC : Glass, null);
        }
        foreach (var line in lay.trodden) Line(pic, P(line[0]), P(line[1]), Trod);
        foreach (var t in lay.things.OrderBy(t => t.lift > 0f || t.on ? 1 : 0))
        {
            var corners = t.Corners().Select(P).ToArray();
            bool pale = t.lift > 0f || t.on;
            var col = Colour(t.kind);
            if (pale) col = Color.Lerp(col, Color.white, 0.45f);
            Poly(pic, corners, col, Color.Lerp(col, Ink, 0.6f), t.blocks || pale ? 1f : 0.9f);
            var mid = P(t.at);
            if (t.tipped > 0f && t.tipped < 80f) Line(pic, mid, mid + (P(t.at + t.Front * 0.01f) - mid).normalized * -4f, Ink);
            if (t.size.x * Scale >= 9 && t.size.y * Scale >= 7 && !t.on) Text(pic, Mathf.RoundToInt(mid.x) - 3, Mathf.RoundToInt(mid.y) - 2, Code(t.kind), 1, Color.white);
        }
    }

    static void Stretch(string path)
    {
        var lays = CottageInteriors.Of(CottageInteriors.Quarter);
        if (lays.Count == 0) return;
        var mid = lays.Where(l => l.cottage.name.Contains("row 0")).Select(l => l.cottage.World(new Vector2(l.cottage.wide * 0.5f, l.cottage.deep * 0.5f))).OrderBy(p => p.x).ToList();
        var centre = mid[mid.Count / 2] + new Vector2(0f, 8f);
        const float across = 64f, up = 40f;
        const int s = 18;
        var pic = new Picture(Mathf.RoundToInt(across * s), Mathf.RoundToInt(up * s) + 30);
        Fill(pic, new Color(0.72f, 0.78f, 0.62f));
        Vector2 W(Vector2 world) => new((world.x - centre.x + across * 0.5f) * s, 30 + (centre.y + up * 0.5f - world.y) * s);
        var plan = FishingQuarter.Plan(TestGrounds.Of(TestGrounds.Valley));
        for (int i = 1; i < plan.road.Count; i++) Line(pic, W(plan.road[i - 1]), W(plan.road[i]), new Color(0.7f, 0.62f, 0.5f), Mathf.RoundToInt(FishingQuarter.RoadWide * s * 0.5f));
        foreach (var lane in plan.lanes)
            for (int i = 1; i < lane.Length; i++) Line(pic, W(lane[i - 1]), W(lane[i]), new Color(0.76f, 0.7f, 0.56f), 6);
        foreach (var lay in lays)
        {
            var c = lay.cottage;
            Vector2 L(Vector2 local) => W(c.World(local));
            Poly(pic, new[] { L(Vector2.zero), L(new Vector2(c.wide, 0f)), L(new Vector2(c.wide, c.deep)), L(new Vector2(0f, c.deep)) }, WallC, null);
            foreach (var (lo, hi) in lay.rooms) Poly(pic, new[] { L(lo), L(new Vector2(hi.x, lo.y)), L(hi), L(new Vector2(lo.x, hi.y)) }, Earth, null);
            foreach (var (side, o) in c.openings)
                if (o.IsDoor) Poly(pic, new[] { L(new Vector2(o.at, 0f)), L(new Vector2(o.at + o.wide, 0f)), L(new Vector2(o.at + o.wide, c.thick)), L(new Vector2(o.at, c.thick)) }, DoorC, null);
            foreach (var t in lay.things.Where(t => !t.on && t.lift <= 0f)) Poly(pic, t.Corners().Select(L).ToArray(), Colour(t.kind), null);
        }
        Text(pic, 8, 8, "the fishing quarter, a stretch of 64 x 40 m round its middle, every cottage furnished (north up)", 2, Ink);
        pic.Save(path);
    }

    static void Legend(string path)
    {
        var kinds = Enum.GetValues(typeof(ThingKind)).Cast<ThingKind>().ToList();
        var pic = new Picture(760, 30 + 18 * ((kinds.Count + 2) / 3));
        Fill(pic, Paper);
        Text(pic, 8, 8, "the interior plan's codes (C147)", 2, Ink);
        for (int i = 0; i < kinds.Count; i++)
        {
            int x = 8 + (i % 3) * 250, y = 30 + (i / 3) * 18;
            Rect(pic, x, y, x + 22, y + 13, Colour(kinds[i]));
            Text(pic, x + 4, y + 4, Code(kinds[i]), 1, Color.white);
            Text(pic, x + 30, y + 3, kinds[i].ToString(), 2, Ink);
        }
        pic.Save(path);
    }

    static int Views()
    {
        foreach (var place in CottageInteriors.Places)
        {
            var lay = CottageInteriors.Of(place).Where(l => l.things.Any(t => t.kind == ThingKind.Hearth) && l.windows.Count > 0 && l.cottage.wide >= 5f)
                .OrderByDescending(l => l.things.Count).FirstOrDefault();
            if (lay == null) continue;
            var c = lay.cottage;
            var hearth = lay.things.First(t => t.kind == ThingKind.Hearth);
            float door = (lay.door.from + lay.door.to) * 0.5f;
            var hl = hearth.at;
            var (lo, hi) = lay.rooms.Count > hearth.room ? lay.rooms[hearth.room] : (new Vector2(c.thick, c.thick), new Vector2(c.wide - c.thick, c.deep - c.thick));
            var middle = (lo + hi) * 0.5f;
            var back = middle + (middle - hl) * 0.6f;
            var far = new Vector2(Mathf.Clamp(back.x, lo.x + 0.4f, hi.x - 0.4f), Mathf.Clamp(back.y, lo.y + 0.4f, hi.y - 0.4f));
            var eye = c.World(far);
            var outside = c.World(new Vector2(door, -3.2f));
            var gaze = c.World(new Vector2(hl.x, hl.y));
            var yard = c.World(new Vector2(door + 2.5f, -7f));
            var front = c.World(new Vector2(c.wide * 0.5f, 0f));
            Console.WriteLine($"{place}: {c.name}, {lay.things.Count} things, hearth at {hearth.world.x:0.0} {hearth.world.y:0.0}");
            Line("inside", eye, 1.6f, gaze, 0.6f, Behind(eye, gaze));
            string key = place == CottageInteriors.Quarter ? YardSites.Quarter : place.Replace("-village", "");
            var site = YardSites.Of(key);
            var things = YardPlan.Lay(site);
            var centre = c.World(new Vector2(c.wide * 0.5f, c.deep * 0.5f));
            int home = Enumerable.Range(0, site.homes.Count).OrderBy(i => Vector2.Distance(site.homes[i].at, centre)).First();
            var lived = site.homes[home];
            outside = Clear(site, lived.door, lived.front, DoorBack);
            Line("in-door", outside, 1.6f, lived.door - lived.front * 2f, 1.0f, Behind(outside, lived.door));
            var toy = things.Where(t => ThingKinds.GroupOf(t.kind) == ThingGroup.Toys && t.kind != ThingKind.Swing).OrderBy(t => Vector2.Distance(t.at, centre)).Cast<YardThing?>().FirstOrDefault();
            if (toy is YardThing strayed)
            {
                var owner = site.homes[strayed.home].at;
                var away = (strayed.at - owner).normalized;
                var side = new Vector2(-away.y, away.x);
                var from = strayed.at + (away * 0.8f + side * 0.6f).normalized * 3.4f;
                Line("yard", from, 1.6f, Vector2.Lerp(strayed.at, owner, 0.25f), 0.4f, Behind(from, strayed.at));
            }
            else Line("yard", yard, 1.7f, front, 1.0f, Behind(yard, front));
            var homes = new List<int> { home };
            homes.AddRange(Enumerable.Range(0, site.homes.Count).Where(i => i != home).OrderByDescending(i => things.Count(t => t.home == i)).ThenBy(i => i).Take(2));
            int n = 0;
            foreach (int i in homes)
            {
                var h = site.homes[i];
                var from = Clear(site, h.door, h.front, GateBack);
                Line($"gate-{++n}", from, 1.6f, Vector2.Lerp(h.door, h.at, 0.3f), 1.2f, Behind(from, h.at));
            }
        }
        return 0;
    }

    const float GateBack = 6.5f, DoorBack = 3.4f;

    static Vector2 Clear(YardSite site, Vector2 door, Vector2 front, float back)
    {
        var side = new Vector2(-front.y, front.x);
        foreach (float shift in new[] { 0.6f, -0.6f, 1.6f, -1.6f, 0f })
            for (float step = back; step > 2.5f; step -= 0.25f)
            {
                var p = door + front * step + side * shift;
                if (!Walled(site, p)) return p;
            }
        return door + front * back;
    }

    static bool Walled(YardSite site, Vector2 p) =>
        site.buildings.Any(b => b.Outside(p) < 0.6f) || site.homes.Any(h => new YardBuilding(h.at, h.front, h.wide, h.deep).Outside(p) < 0.6f);

    static Vector2 Behind(Vector2 eye, Vector2 at) => eye + (eye - at).normalized * 2.5f;

    static void Line(string name, Vector2 eye, float up, Vector2 at, float atUp, Vector2 figure) =>
        Console.WriteLine(FormattableString.Invariant($"{name,-12} {eye.x,7:0.0} {eye.y,6:0.0} {up,4:0.0}  {at.x,6:0.0} {at.y,6:0.0} {atUp,4:0.0}  {figure.x,7:0.0} {figure.y,6:0.0}"));

    static Vector2 Nearest(List<(Vector2[] line, float half)> ways, Vector2 p)
    {
        var best = new Vector2(float.NaN, float.NaN);
        float bestD = float.MaxValue;
        foreach (var (line, _) in ways)
            for (int k = 1; k < line.Length; k++)
            {
                var a = line[k - 1];
                var ab = line[k] - a;
                float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-4f));
                var q = a + ab * t;
                float d = Vector2.Distance(p, q);
                if (d < bestD)
                {
                    bestD = d;
                    best = q;
                }
            }
        return best;
    }
}
