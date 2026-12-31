// The crew's wall at home without the game (-our-shelf, docs/work/reviews/the-shelf-at-home). `our-shelf where <from> <to>` says where it stands in each of those worlds and what was in the way; `our-shelf day <world> <day>` who stops at it over a day; `our-shelf new <days>` who stops at the new home's; `our-shelf words` everything home may say of the things on it.
using System;
using System.IO;
using System.Linq;
using UnityEngine;

public static class Program
{
    public static void Main(string[] args)
    {
        HomeVillageLaid.Made = true;
        HomeVillageLaid.Fill();
        if (args[0] == "bench") Bench();
        else if (args[0] == "where") Where(int.Parse(args[1]), int.Parse(args[2]));
        else if (args[0] == "day") Day(int.Parse(args[1]), int.Parse(args[2]));
        else if (args[0] == "new") New(int.Parse(args[1]));
        else if (args[0] == "map") Map(int.Parse(args[1]));
        else Words();
    }

    static void Bench()
    {
        HomeIslandGround.Fill();
        var at = ShelfAtHome.Stands(HomeVillageMade.Plan).Value;
        foreach (var (what, own) in new[] { ("foot", Vector3.zero), ("middle", new Vector3(0f, 1.2f, 0f)), ("front", new Vector3(0f, 1.62f, 3.4f)), ("near", new Vector3(0.5f, 1.62f, 1.9f)), ("left", new Vector3(-3.2f, 1.62f, 3f)), ("right", new Vector3(3.4f, 1.62f, 2.8f)) }) Console.WriteLine($"{what} {at.World(own)}");
        Console.WriteLine($"turned {at.turn}, dock {HomeVillageMade.Plan.site.dockFrom}, fire {HomeVillageMade.Plan.site.middle}");
    }

    static void Map(int seed)
    {
        var plan = HomeVillageLaid.PlanOf(IslandPlan.Home(seed));
        const int wide = 44, high = 64;
        var at = new char[high, wide];
        for (int j = 0; j < high; j++)
            for (int i = 0; i < wide; i++)
            {
                var p = plan.site.At(-11f + i * 0.5f, 5f + j * 0.5f);
                at[j, i] = plan.ways.Exists(w => w.Distance(p) < w.wide * 0.5f) ? ':' : ' ';
                if (plan.huts.Exists(h => h.Outside(p) < 0f)) at[j, i] = '#';
                if (plan.pieces.Exists(h => h.Outside(p) < 0f)) at[j, i] = '@';
                if (plan.things.Exists(t => !t.inside && t.Past(p) < 0.1f)) at[j, i] = '%';
            }
        void Mark(Vector2 p, char c)
        {
            var l = plan.site.Local(p);
            int i = Mathf.RoundToInt((l.x + 11f) / 0.5f), j = Mathf.RoundToInt((l.y - 5f) / 0.5f);
            if (i >= 0 && j >= 0 && i < wide && j < high) at[j, i] = c;
        }
        var names = new System.Collections.Generic.Dictionary<string, char>();
        foreach (var (recipe, corner, turn) in HomeVillageWorks.Of(plan))
        {
            var mesh = KitMesh.Made();
            mesh.Add(recipe, corner, Quaternion.Euler(0f, turn, 0f));
            if (!names.TryGetValue(recipe.type, out char c)) names[recipe.type] = c = (char)((names.Count < 26 ? 'a' : 'A' - 26) + names.Count);
            foreach (var v in mesh.skins.SelectMany(k => k.triangles.Select(t => k.vertices[t])))
                if (v.y - plan.Ground(new Vector2(v.x, v.z)) is > 0.3f and < 2.4f) Mark(new Vector2(v.x, v.z), c);
        }
        foreach (var post in HomePosts.All) Mark(HomePosts.At(plan, post), '*');
        for (int j = high - 1; j >= 0; j--) Console.WriteLine($"{5f + j * 0.5f,5:0.0} |{new string(Enumerable.Range(0, wide).Select(i => at[j, i]).ToArray())}|");
        Console.WriteLine(string.Join(", ", names.Select(n => $"{n.Value} {n.Key}")));
    }

    static void Where(int from, int to)
    {
        for (int seed = from; seed <= to; seed++)
        {
            var plan = HomeVillageLaid.PlanOf(IslandPlan.Home(seed));
            var tried = new System.Collections.Generic.Dictionary<string, int>();
            var place = ShelfAtHome.Stands(plan, tried);
            var own = place is { } at ? plan.site.Local(new Vector2(at.foot.x, at.foot.z)) : default;
            Console.WriteLine($"world {seed}: {(place is { } p ? $"{own.x:0.0} beside the way, {own.y:0.0} from the fire, turned {Mathf.DeltaAngle(plan.site.Facing, p.turn):0}, {p.turn:0} by the compass, {ShelfAtHome.LightByDay(plan, p):0.00} of the day in the sun" : "NOWHERE")}, dock {plan.site.Local(plan.site.dockFrom).y:0.0}; {string.Join(", ", tried.OrderByDescending(t => t.Value).Take(7).Select(t => $"{t.Key} {t.Value}"))}");
        }
    }

    static string Root()
    {
        var d = new DirectoryInfo(AppContext.BaseDirectory);
        while (!Directory.Exists(Path.Combine(d.FullName, "unity", "Assets", "Boat", "People"))) d = d.Parent;
        return Path.Combine(d.FullName, "unity", "Assets", "Boat", "People");
    }

    static string Read(string file) => File.ReadAllText(Path.Combine(Root(), file));

    static void Day(int seed, int day)
    {
        var plan = HomeVillageLaid.PlanOf(IslandPlan.Home(seed));
        var book = new ShelfBook();
        book.Begins(0, 0f);
        var alive = HomeVillageAlive.Of(plan, HomeVillageAlive.Crowd(TalkTowns.Home(plan, null), plan), new PeopleRows(Read("people.txt"), Read("parts.txt")), PersonFrame.Read(Read("bodies.txt")), day, DaySky.Fair(), shelf: book);
        string Clock(float t) => alive.HourAt(t) is var h ? $"{(int)h:00}:{(int)(h % 1f * 60f):00}" : "";
        foreach (var (p, s) in alive.life.people.SelectMany(p => p.stays.Select(s => (p, s))).Where(x => ShelfVisits.Is(x.s, ShelfVisits.At) || ShelfVisits.Is(x.s, ShelfVisits.InHand)).OrderBy(x => x.s.from))
            Console.WriteLine($"{Clock(s.from)} {p.name,-10} {s.to - s.from,5:0.0} s {(HomeCast.All[p.index].mother >= 0 ? "a child " : "")}{s.post.place}");
        var beasts = new VillageBeasts(alive);
        foreach (var s in beasts.dog.day.stays.Where(s => s.to - s.from > 4f)) Console.WriteLine($"dog {Clock(s.from)} to {Clock(s.to)}: {s.does}, {s.why}");
    }

    static void New(int days)
    {
        string folder = Path.Combine(Root(), "..", "..", "StreamingAssets", EveningDoorHanded.FolderName);
        var isle = EveningDoorHanded.Read(folder, DoorRock.Read(folder));
        var laid = NewHomeLaid.HandIn(isle, EveningDoorHanded.Ground(isle));
        var book = new ShelfBook();
        book.Begins(0, 0f);
        var deeds = new RisingDeeds().Land(0.625 * 1200.0);
        for (int k = 0; k < 6; k++) deeds.Bring((k + 1.6) * 1200.0, 4);
        var rows = new PeopleRows(Read("people.txt"), Read("parts.txt"));
        var frames = PersonFrame.Read(Read("bodies.txt"));
        for (int day = 2; day < days; day++)
        {
            var alive = new NewHomeAlive(laid.Plan, deeds, day * 1200.0, EveningDoorPlace.Centre, rows, frames, 50f, today: day, shelf: book);
            float Near(LiveStay s) => alive.wallAt is { } w ? s.path.Min(p => (new Vector2(p.x, p.z) - new Vector2(w.foot.x, w.foot.z)).magnitude) : 99f;
            var walks = alive.life.people.SelectMany(p => p.stays.Where(s => s.Walks)).ToList();
            Console.WriteLine($"day {day}: {alive.life.people.Count(p => p.stays.Any(s => ShelfVisits.Is(s, ShelfVisits.At)))} stop, with a thing {string.Join(", ", alive.life.people.SelectMany(p => p.stays.Where(s => ShelfVisits.Is(s, ShelfVisits.InHand)).Select(s => $"{p.name} {alive.HourAt(s.from):0.00}")))}; walks within 10, 13, 18, 25 m: {string.Join(" ", new[] { 10f, 13f, 18f, 25f }.Select(m => walks.Count(s => Near(s) < m)))}");
        }
    }

    static void Words()
    {
        foreach (LooseKind kind in Enum.GetValues(typeof(LooseKind)))
        {
            if (!WallRests.Takes(kind)) continue;
            for (int n = 1; n < 3; n++)
            {
                var r = new ShelfRow { kind = kind, from = new TakenUpAt { number = n * 7 + (int)kind, land = n == 1 ? TakenUpAt.Sea : "mangrove", at = new Vector2(9000f, 300f) } };
                Console.WriteLine($"{kind} ({ShelfWords.Told(r)})\n   asks: {ShelfWords.Asks(r, n == 1)}\n   wrong: {ShelfWords.Wrong(r)}");
            }
        }
        for (int k = 0; k < ShelfWords.Kinds; k++) Console.WriteLine(ShelfWords.Lacks(k));
    }
}
