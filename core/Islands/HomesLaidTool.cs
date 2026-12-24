// The island tool's `homes-laid <place key | seed island kind> [picture]`: one farmstead, hamlet or small village as the rules lay it: its houses and who lives in each, its landing, well, beds and odd thing, its reason, its faults, and a plan of it from above. `homes-laid all <from> <to> [people]`: every one of the worlds whose people have a hand, one people's own (`only:<people>`), or all of them laid in one people's hand, and what went wrong. `homes-laid views <views.json> [place key ...]`: the kit bench's list of views for the places, each eye found by the same rule in every place: 300 m out, coming in, the landing, the middle, inside the first home, the odd thing, looking back, a kilometre off after dark.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

[PlaceTool("homes-laid")]
public static class HomesLaidTool
{
    public static int Run(string[] args)
    {
        if (args[1] == "views") return Views(args[2], args.Skip(3).ToArray());
        if (args[1] == "all") return All(int.Parse(args[2]), int.Parse(args[3]), args.Length > 4 && !args[4].StartsWith("only:") ? HomesHands.Of(args[4]) : null, args.Length > 4 && args[4].StartsWith("only:") ? args[4].Substring(5) : null);
        bool shown = args.Length < 4;
        var laid = shown ? IslandHomePlaces.Laid(args[1]) : HomesMaker.Lay(IslandHomes.Find(int.Parse(args[1]), int.Parse(args[2]), Enum.Parse<HomesKind>(args[3], true)));
        laid.Plan();
        Console.WriteLine($"{laid.key}: {laid.home.Said}, of {laid.hand.Country}, on {laid.home.island.recipe.biome.name}; {laid.shape}; {laid.Homes.Count()} homes, {laid.houses.Count} buildings, {laid.People} people; laid again {laid.remade} times");
        Console.WriteLine($"middle {laid.middle}, landing {laid.landing} open to {HomesLaying.Heading(laid.seaward):0}, {(laid.byTheShore ? "by the shore" : "up the path")}, weather from {HomesLaying.Heading(laid.ground.Weather):0}, well {laid.well}, {laid.odd?.name} at {laid.oddAt}, heights {laid.ground.Height(laid.middle.x, laid.middle.y):0.0}");
        foreach (var h in laid.houses) Console.WriteLine($"  {h.lot.called} ({h.lot.kit}) {h.at} facing {HomesLaying.Heading(h.front):0}, floor {h.floor:0.0}; {h.lot.grown} grown, {h.lot.children} children, {h.lot.old} old");
        Console.WriteLine(HomesReason.Of(laid).Told);
        Console.WriteLine($"{laid.odd?.told}");
        foreach (var f in laid.faults) Console.WriteLine($"FAULT {f}");
        Console.WriteLine("left out: " + string.Join(", ", laid.leftOut));
        Console.WriteLine("laid: " + string.Join(", ", laid.spots.Where(s => s.what != "").GroupBy(s => s.what).Select(g => $"{g.Count()} {g.Key}")));
        foreach (float hour in new[] { HomesFolk.Dawn, HomesFolk.Noon, HomesFolk.Dusk }) Console.WriteLine($"at {hour}: {HomesFolk.At(laid, hour, hour == HomesFolk.Noon).Count()} of {laid.People} out of doors: {string.Join(", ", HomesFolk.At(laid, hour, hour == HomesFolk.Noon).GroupBy(p => p.pose).Select(g => $"{g.Count()} {g.Key}"))}");
        if (args.Length is 3 or 5) Map(laid).Save(args[^1]);
        return laid.faults.Count;
    }

    static int All(int from, int to, HomesHand inHand, string only)
    {
        var all = new List<(IslandHome home, HomesLaid laid, string threw)>();
        for (int seed = from; seed <= to; seed++)
            Parallel.ForEach(IslandHomes.World(seed).placed, p =>
            {
                var w = IslandHomes.World(seed).sites;
                if (only != null && w.ThemeOf(IslandHomes.NearestCity(w, p.centre)).id != only) return;
                foreach (var h in IslandHomes.On(seed, p))
                {
                    if (inHand == null && HomesHands.Of(h.people) == null || only != null && h.people != only) continue;
                    HomesLaid laid = null;
                    string threw = null;
                    try
                    {
                        laid = HomesMaker.Lay(h, null, inHand);
                        laid.Plan();
                    }
                    catch (Exception e) { threw = e.ToString().Split('\n').Take(3).Aggregate((a, b) => a + b); }
                    lock (all) all.Add((h, laid, threw));
                }
            });
        foreach (var g in all.GroupBy(a => (people: inHand?.People ?? a.home.people, a.home.kind)).OrderBy(g => g.Key.ToString()))
            Console.WriteLine($"{g.Key.people} {IslandHomes.Word(g.Key.kind)}s: {g.Count()}, clean {g.Count(a => a.laid?.faults.Count == 0)}, homes {g.Where(a => a.laid != null).Average(a => a.laid.Homes.Count()):0.0}, people {g.Where(a => a.laid != null).Average(a => a.laid.People):0.0}, fewest and most homes {g.Where(a => a.laid != null).Min(a => a.laid.Homes.Count())} to {g.Where(a => a.laid != null).Max(a => a.laid.Homes.Count())}, laid again {g.Where(a => a.laid != null).Average(a => a.laid.remade):0.0}; shapes {string.Join(", ", g.Where(a => a.laid != null).GroupBy(a => a.laid.shape).Select(s => $"{s.Count()} {s.Key}"))}");
        foreach (var (home, laid, threw) in all.Where(a => a.threw != null || a.laid.faults.Count > 0))
            Console.WriteLine($"{home.worldSeed} {home.island.key} {home.kind} {home.people} {home.island.recipe.biome.id}: {threw ?? string.Join("; ", laid.faults)}");
        return 0;
    }

    static int Views(string path, string[] keys)
    {
        string N(float v) => v.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture);
        string V(Vector2 p, float up) => $"[{N(p.x)}, {N(up)}, {N(p.y)}]";
        var views = new List<string>();
        foreach (var (key, _, _, _, kind) in IslandHomePlaces.Shown.Where(s => keys.Length == 0 || keys.Contains(s.key)))
        {
            var laid = IslandHomePlaces.Laid(key);
            laid.Plan();
            float Up(Vector2 p) => Mathf.Max(0f, laid.ground.Height(p.x, p.y));
            float evening = Vector2.Dot(laid.seaward, IslandShape.Compass(250f)) > Vector2.Dot(laid.seaward, IslandShape.Compass(110f)) ? 250f : 110f;
            void View(string name, Vector2 eye, float up, Vector2 at, float atUp, float fov, string[] lights, int reach, string more = "")
            {
                foreach (var light in lights) views.Add($"  {{ \"name\": \"{key}-{name}-{light}\", \"key\": \"{key}\", \"eye\": {V(eye, up)}, \"at\": {V(at, atUp)}, \"fov\": {N(fov)}, \"light\": \"{light}\"{(light == "low" ? $", \"sun\": \"12,{N(evening)}\"" : "")}, \"reach\": {reach}{more} }}");
            }
            Vector2 sea = laid.seaward, along = new(-sea.y, sea.x), middle = laid.middle;
            var heart = laid.byTheShore ? middle : laid.landing - sea * 20f;
            string[] all = { "noon", "low", "dusk" };
            int seaReach = Mathf.Max(620, (int)(480f + Vector2.Distance(laid.landing, middle)));
            View("1-from-the-sea", laid.landing + sea * 300f, 3f, heart, laid.browAt == null ? 6f : 16f, kind == HomesKind.Farmstead ? 22f : 26f, all, seaReach);
            View("2-coming-in", laid.landing + sea * 42f + along * 5f, 1.7f, heart, 2.2f, 58f, new[] { "noon", "low" }, 420);
            float aside = Vector2.Dot((heart - laid.landing).normalized, along);
            View("3-landing", laid.landing + sea * 0.6f + along * (Mathf.Abs(aside) > 0.5f ? -3f * Mathf.Sign(aside) : 1.6f), 1.65f, Vector2.Lerp(laid.landing, heart, 0.8f), 1.7f, 66f, all, 360);
            var main = laid.houses[0];
            var from = Best(laid, middle, 8f, 14f);
            View("4-middle", from, 1.65f, middle + (middle - from).normalized * 4f, 1.7f, 66f, all, 340);
            var off = Clear(laid, laid.oddAt + (laid.oddAt - middle is var d && d.magnitude > 1f ? new Vector2(-d.y, d.x).normalized : along) * 6.5f + (middle - laid.oddAt).normalized * 3f);
            View("5-odd", off, 1.65f, laid.oddAt, 1.7f, 60f, new[] { "low" }, 340);
            bool near = laid.byTheShore && Vector2.Distance(middle, laid.landing) < 60f;
            var goal = near ? laid.landing : Vector2.Lerp(middle, laid.oddAt, 0.3f);
            var back = Best(laid, middle, 13f, 32f, near ? goal : null);
            View("6-looking-back", back, 1.9f, goal, 1.2f, 64f, new[] { "noon", "low" }, 420);
            View("7-a-kilometre-off", laid.landing + sea * 1000f, 4f, heart, 12f, 16f, new[] { "dusk" }, 1400);
            var plan = laid.Plan().buildings[0];
            var room = laid.hand.Kit.make(plan, p => -plan.floor + laid.level(CottageDress.Corner(plan) + plan.Across * p.x - plan.front * p.y)).storeys[0];
            float x = (room.doors.Count > 0 ? room.doors[0].x : room.lo.x * 0.5f + room.hi.x * 0.5f), mid = (room.lo.x + room.hi.x) * 0.5f, z0 = room.lo.z, z1 = room.hi.z, floor = Mathf.Max(0f, room.lo.y);
            views.Add($"  {{ \"name\": \"{key}-8-inside-door\", \"key\": \"{key}\", \"in\": \"{main.lot.called}\", \"eye\": [{N(x)}, {N(floor + 1.6f)}, {N(z0 + 0.45f)}], \"at\": [{N(mid)}, {N(floor + 1.0f)}, {N(z1 - 0.8f)}], \"fov\": 78, \"light\": \"in\", \"reach\": 60 }}");
            views.Add($"  {{ \"name\": \"{key}-8-inside-back\", \"key\": \"{key}\", \"in\": \"{main.lot.called}\", \"eye\": [{N(mid + 0.4f)}, {N(floor + 1.55f)}, {N(z1 - 1f)}], \"at\": [{N(mid - 0.2f)}, {N(floor + 1.05f)}, {N(z0)}], \"fov\": 78, \"light\": \"in\", \"reach\": 60 }}");
        }
        string old = System.IO.File.ReadAllText(path);
        int cut = old.IndexOf("\"views\": [", StringComparison.Ordinal);
        System.IO.File.WriteAllText(path, old.Substring(0, cut) + "\"views\": [\n" + string.Join(",\n", views) + "\n ]\n}\n");
        Console.WriteLine($"{views.Count} views in {path}");
        return 0;
    }

    static Vector2 Best(HomesLaid laid, Vector2 middle, float near, float far, Vector2? toward = null)
    {
        var best = middle;
        float top = float.MinValue;
        for (float off = near; off <= far; off += 1.5f)
            for (int a = 0; a < 360; a += 10)
            {
                var p = middle + IslandShape.Compass(a) * off;
                if (laid.level(p) < 0.5f || toward == null && Vector2.Distance(p, laid.landing) < 13f || laid.houses.Any(h => h.Outside(p) < 2.2f) || laid.spots.Any(s => Vector2.Distance(s.at, p) < s.reach + 1.9f)) continue;
                var to = toward ?? middle;
                var way = (to - p).normalized;
                bool Clear(Vector2 q) => Enumerable.Range(1, 24).All(k => laid.houses.All(h => h.Outside(Vector2.Lerp(p, q, k / 25f)) > 0.3f));
                float score = Clear(to) ? 3f : 0f;
                bool Ahead(Vector2 q, float reach) => Vector2.Distance(q, p) < reach && Vector2.Dot((q - p).normalized, way) > 0.6f;
                score -= 1.6f * laid.spots.Count(s => Ahead(s.at, s.reach + 3.2f));
                foreach (float turn in new[] { -26f, 0f, 26f })
                    if (laid.houses.Any(h => h.Outside(p + IslandShape.Compass(HomesLaying.Heading(way) + turn) * 5f) < 0.6f)) score -= 2.5f;
                if (toward != null) score += 0.05f * (laid.level(p) - laid.level(middle)) * 4f + (Vector2.Dot(way, laid.seaward) - 1f) * 2f;
                foreach (var h in laid.houses)
                {
                    var d = h.at - p;
                    if (Vector2.Dot(d.normalized, way) < 0.8f || d.magnitude > 45f) continue;
                    if (Clear(h.Door(laid.hand) + h.front * 0.8f)) score += 1f + (Vector2.Dot(h.front, -d.normalized) > 0.2f ? 0.8f : 0f);
                }
                if (score <= top) continue;
                top = score;
                best = p;
            }
        return best;
    }

    static Vector2 Clear(HomesLaid laid, Vector2 near)
    {
        for (int k = 0; k < 900; k++)
        {
            var p = near + IslandShape.Compass(137.5f * k) * (0.35f * Mathf.Sqrt(k));
            if (laid.level(p) > 0.3f && laid.houses.All(h => h.Outside(p) > 2.6f) && laid.spots.All(s => Vector2.Distance(s.at, p) > s.reach + 0.9f)) return p;
        }
        return near;
    }

    static Picture Map(HomesLaid laid)
    {
        const int size = 900;
        var points = laid.houses.Select(h => h.at).Append(laid.middle).Concat(laid.byTheShore ? new[] { laid.landing + laid.seaward * 8f } : Array.Empty<Vector2>()).Append(laid.oddAt).ToList();
        Vector2 lo = points.Aggregate(Vector2.Min) - Vector2.one * 18f, hi = points.Aggregate(Vector2.Max) + Vector2.one * 18f, mid = (lo + hi) * 0.5f;
        float across = Mathf.Max(hi.x - lo.x, hi.y - lo.y), per = across / size;
        var pic = new Picture(size, size);
        var g = laid.ground;
        float worn(Vector2 p) => laid.ToWays(p);
        Parallel.For(0, size, j =>
        {
            for (int i = 0; i < size; i++)
            {
                var p = mid + new Vector2((i - size * 0.5f) * per, (size * 0.5f - j) * per);
                float h = g.Height(p.x, p.y);
                Color c = h < 0f ? Color.Lerp(new Color(0.45f, 0.72f, 0.75f), new Color(0.1f, 0.25f, 0.4f), Mathf.Clamp01(-h / 5f)) : g.Palette.Of(g.Look(p.x, p.y));
                if (h > 0f && Mathf.Abs(h - Mathf.Round(h)) < 0.03f + 0.08f * TestGrounds.Slope(g, p.x, p.y)) c = Color.Lerp(c, Color.black, 0.25f);
                if (worn(p) < 0f) c = new Color(0.75f, 0.62f, 0.42f);
                foreach (var b in laid.beds) if (b.Outside(p) < 0f) c = new Color(0.3f, 0.5f, 0.12f);
                foreach (var s in laid.spots) if (Vector2.Distance(s.at, p) < s.reach * 0.7f) c = s.what == laid.odd?.name ? new Color(0.9f, 0.1f, 0.7f) : s.what == "the well" ? new Color(0.1f, 0.3f, 1f) : s.what == "a boat" ? new Color(0.1f, 0.1f, 0.1f) : s.what == "the common fire" ? new Color(1f, 0.3f, 0f) : new Color(0.95f, 0.9f, 0.5f);
                foreach (var b in laid.houses)
                    if (b.Outside(p) < 0f) c = Vector2.Dot(p - b.at, b.front) > b.lot.deep * 0.5f - 1f ? Color.white : b.lot.part == HomesPart.Home ? new Color(0.65f, 0.2f, 0.12f) : new Color(0.45f, 0.4f, 0.35f);
                if (Vector2.Distance(p, laid.landing) < 0.8f) c = new Color(1f, 0f, 0f);
                pic.Set(i, j, c.r, c.g, c.b);
            }
        });
        return pic;
    }
}
