// The island tool's `litter [home] [city] [cities] [castle] [fire] [sea]`: what the game's plain code throws away while it is played, counted: a minute of each of four places (home by day with a crew that stands among its people, the main street of a great city at noon, the castle town by day, the open sea under a sail), each rule called as often a second as the game calls it, in bytes a frame and kilobytes a second, the most first, and a sum a place; a row marked "was" is the old way of the one after it and is not in the sum. What only Unity can call is not here: tools/work/health.mjs --slow litter reads that.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class LitterTool
{
    const int Fps = 60, Warm = 10 * Fps, Seconds = 60;

    sealed class Place
    {
        public readonly string name;
        readonly List<(string what, double kb, bool was)> rows = new();

        public Place(string name) => this.name = name;

        public void Row(string what, double aSecond, Action<int> ask, bool was = false)
        {
            int warm = (int)Math.Max(20, aSecond * Warm / Fps), times = (int)Math.Max(1, aSecond * Seconds);
            for (int k = 0; k < warm; k++) ask(k);
            long from = GC.GetAllocatedBytesForCurrentThread();
            for (int k = 0; k < times; k++) ask(warm + k);
            rows.Add((what, (GC.GetAllocatedBytesForCurrentThread() - from) / 1024.0 / Seconds, was));
        }

        public void Said()
        {
            Console.WriteLine($"\n{name}: {rows.Where(r => !r.was).Sum(r => r.kb):0.0} KB a second");
            foreach (var r in rows.OrderByDescending(r => r.kb)) Console.WriteLine(FormattableString.Invariant($"  {r.kb,8:0.00} KB/s {(r.was ? "was " : "    ")}{r.what}"));
        }
    }

    public static string Boat(params string[] parts)
    {
        var d = new DirectoryInfo(AppContext.BaseDirectory);
        while (!Directory.Exists(Path.Combine(d.FullName, "unity", "Assets", "Boat", "People"))) d = d.Parent;
        return Path.Combine(d.FullName, "unity", "Assets", Path.Combine(parts));
    }

    static PersonActing Acting()
    {
        var moves = new PersonMoves();
        foreach (var f in Directory.GetFiles(Boat("Boat", "People", "Moves"), "*.bytes").OrderBy(f => f, StringComparer.Ordinal)) moves.Add(Path.GetFileNameWithoutExtension(f), File.ReadAllBytes(f));
        return new PersonActing(moves);
    }

    static void Crowd(Place p, string whose, List<LivePerson> people, Func<LivePerson, float, LiveNow> now, PersonActing acting, Vector3 eye, float from)
    {
        var metres = new List<float>();
        var levels = new CrowdLevels();
        var nows = new List<LiveNow>();
        var bodies = new Dictionary<int, LiveBody>();
        p.Row($"where each of the {people.Count} {whose} is", Fps, k =>
        {
            nows.Clear();
            metres.Clear();
            foreach (var one in people)
            {
                var n = now(one, from + k / (float)Fps);
                nows.Add(n);
                metres.Add(n.seen ? (n.at - eye).magnitude : float.PositiveInfinity);
            }
        });
        p.Row("who of them is drawn as what", Fps, k =>
        {
            var order = new List<int>();
            for (int i = 0; i < metres.Count; i++) order.Add(i);
            order.Sort((a, b) => metres[a] != metres[b] ? metres[a].CompareTo(metres[b]) : a.CompareTo(b));
            _ = new List<CrowdLevel>(new CrowdLevel[metres.Count]);
        }, true);
        p.Row("who of them is drawn as what", Fps, _ => levels.Of(metres));
        var near = levels.Of(metres).Select((l, i) => (l, i)).Where(x => x.l == CrowdLevel.Whole).Select(x => x.i).ToArray();
        foreach (int i in near) bodies[i] = new LiveBody(people[i], acting, 1);
        p.Row($"the {near.Length} whole bodies near", Fps, k =>
        {
            float t = from + k / (float)Fps;
            foreach (int i in near) bodies[i].Step(now(people[i], t), t, 1f / Fps, eye);
        });
    }

    static void Home()
    {
        var p = new Place("home by day");
        const int Seed = 1;
        var rows = new PeopleRows(File.ReadAllText(Boat("Boat", "People", "people.txt")), File.ReadAllText(Boat("Boat", "People", "parts.txt")));
        var frames = PersonFrame.Read(File.ReadAllText(Boat("Boat", "People", "bodies.txt")));
        var acting = Acting();
        HomeVillageLaid.Made = true;
        var island = IslandPlan.Home(Seed);
        var plan = HomeVillageLaid.PlanOf(island);
        var alive = HomeVillageAlive.Of(plan, HomeVillageAlive.Crowd(TalkTowns.Home(plan, null), plan), rows, frames, 3, TalkTowns.SkyOf(Seed, World.Of(plan.site.middle), 3, TalkSettings.Default, PaceSettings.Default));
        alive.NightLaid();
        float from = alive.SecondsAt(10f);
        var fire = plan.site.middle;
        var eye = new Vector3(fire.x, HomeVillageAlive.Ground(plan, fire) + 1.6f, fire.y);
        Crowd(p, "villagers", alive.life.people, alive.life.Now, acting, eye, from);
        var talking = new VillageTalking(alive, acting, new SpokenBook());
        var hearers = new List<Hearer> { new() { id = 0, at = fire, facing = Vector2.up } };
        p.Row("the talk decided, five times a second", 5, k => talking.Decide(3600.0 + k * 0.2, from + k * 0.2f, hearers));
        p.Row("the talk shown, each of them", Fps, k =>
        {
            foreach (var one in alive.life.people) talking.shown.Now(one.index, from + k / (float)Fps, null, 1f / Fps);
        });
        var beasts = new VillageBeasts(alive);
        var with = new List<BeastCrew> { new() { who = 0, feet = eye - Vector3.up * 1.6f, hand = eye, known = true } };
        var others = alive.life.people.ConvertAll(o => alive.life.Now(o, from).at);
        p.Row("the animals", Fps, k =>
        {
            float t = from + k / (float)Fps;
            foreach (var o in alive.life.people)
            {
                var n = default(LiveNow);
                beasts.Seen(o.index, ref n, t);
            }
            beasts.Step(3600.0 + k / (double)Fps, t, with, others);
        });
        var cities = SongCities.Of(Seed);
        var story = new SongStory(SongPieces.Of(cities.Select(c => (c.place, c.FromHome))));
        for (int line = 0; line < SongPieces.Lines; line++) story.LearnsAtHome(line);
        var singers = new SingersAlive(alive, cities, rows, frames, Seed);
        var told = new SongTold(story);
        var came = new CameHome();
        p.Row("the singers who live at home, settled and asked after", Fps, k =>
        {
            for (int again = 0; again < 3; again++) SingersAlive.InOrder(story);
            _ = 3 + " " + string.Join(" ", SingersAlive.InOrder(story));
            _ = $"{3} {true} {string.Join(" ", SingersAlive.InOrder(story))} {singers.Places.Count}";
        }, true);
        p.Row("the singers who live at home, settled and asked after", Fps, k =>
        {
            for (int again = 0; again < 3; again++) came.Of(story);
            singers.Settles(told, 3, null);
            came.Same(3, 1);
        });
        p.Row("where each singer is", Fps, k =>
        {
            float t = from + k / (float)Fps;
            for (int i = 0; i < singers.cities.Count; i++) singers.Now(i, t, 3600.0, 10f, told, null, default, null);
        });
        p.Row("a line said in the air, how long it stays", Fps, _ => WordsLaid.Lasts("Good. Now pull when I pull.", 2f));
        Sky(p, World.Of(fire));
        p.Said();
    }

    static void Sky(Place p, Vector2 at)
    {
        var pace = PaceSettings.Default;
        var systems = new WeatherCells.Systems();
        double from = pace.DaySeconds * 2.3;
        p.Row("the weather overhead", Fps, k =>
        {
            WeatherCells.Now(1, from + k / (double)Fps, pace, at, systems);
            WeatherCells.At(1, at, Vector2.zero, systems);
        });
        p.Row("the fog here", Fps, k => Fog.At(1, at, from + k / (double)Fps, pace));
        var waves = new SeaWaves();
        var memory = new SeaMemory();
        var pasts = new Pasts { waves = waves };
        p.Row("the sea's memory of the wind", Fps, k => memory.Mix(waves, 1, SeaWeather.OfWind(3f), true, k / (double)Fps, double.NaN, true, pasts));
        var still = SeaWeather.OfWind(3f);
        var sea = new SeaWaves();
        sea.Build(1, still);
        p.Row("the sea's waves moved on, and forty heights asked", Fps, k =>
        {
            sea.Advance(k / (double)Fps);
            for (int i = 0; i < 40; i++) sea.Sample(new Vector2(i * 3f, k * 0.01f));
        });
    }

    sealed class Pasts : SeaMemory.IPasts
    {
        public SeaWaves waves;
        public double Ahead => 0.0;
        public float Runs { get; set; } = 1f;
        public void Remember(long tick, float[] into) => waves.WindSea(SeaWeather.OfWind(3f), into);
    }

    static void Cities()
    {
        List<(string, string)> Recipes(string of) => Directory.GetFiles(Boat("Resources", of), "*.json").OrderBy(f => f, StringComparer.Ordinal).Select(f => (Path.GetFileName(f), File.ReadAllText(f))).ToList();
        LandFirst.By = new HulkCitiesFirst(new LandFirstCities(Recipes(CityRecipes.Folder), File.ReadAllText(Boat("Resources", CityRecipes.Folder, LandFirstCities.Chosen + ".txt")), CityRecipes.TownsKept()), Recipes(HulkRecipe.Folder));
        foreach (string which in new[] { "1", "2", "3", "4", "5" }) City(1, which);
    }

    static void City(int world = 13, string which = "bone")
    {
        var made = CrowdTool.Make(world, which);
        var p = new Place($"the city of {made.plan.theme.id}, world {world}, its {(world == 13 ? "main street" : "market")} at noon");
        var eye = world == 13 ? made.plan.centre : made.plan.market;
        var got = new List<CrowdFigure>();
        p.Row($"who of its {made.folk.people.Count} people is seen", Fps, k => made.crowd.Seen(CrowdTool.Day, 12f + k / 180000f, eye, 150f, got));
        p.Row("its people's days, for its doors and windows", 5, _ =>
        {
            foreach (var one in made.folk.people) made.folk.Day(one, CrowdTool.Day).PartAt(12f);
        });
        Drawn(p, made, eye, got);
        var living = new LivingCity(made.crowd, _ => 2f) { day = CrowdTool.Day, Hour = 12f };
        var heard = new List<LivingSoul>();
        p.Row("who of them is heard", Fps, _ => Heard(living, eye, heard));
        Sky(p, World.Of(eye));
        p.Said();
    }

    static void Drawn(Place p, CrowdTool.Made made, Vector2 at, List<CrowdFigure> got)
    {
        if (CityWardrobe.Of(made.plan.theme.kit) is not { } city) return;
        var wardrobe = new CityWardrobe(File.ReadAllBytes(Boat("Resources", CityWardrobe.Folder, city + ".bytes")));
        var packed = new CityPacked(wardrobe);
        var folk = new CityFolk(wardrobe);
        var laid = new CityFolkLaid(packed);
        for (int o = 0; o < packed.outfits.Length; o++) laid.Ready(o);
        var eye = new Vector3(at.x, made.shape.Height(at) + 1.6f, at.y);
        var sight = new CrowdSight(eye, Vector3.forward, Vector3.up, 60f, 16f / 9f, new Vector3(0.4f, 0.8f, 0.3f).normalized);
        var asked = new List<FolkAsked>();
        var now = new List<FolkNow>();
        void Asked(int k)
        {
            made.crowd.Seen(CrowdTool.Day, 12f + k / 180000f, at, 150f, got);
            asked.Clear();
            foreach (var f in got)
                asked.Add(new FolkAsked { who = f.who.index, at = new Vector3(f.at.x, eye.y - 1.6f, f.at.y), heading = f.heading.sqrMagnitude > 1e-6f ? f.heading : Vector2.up, pace = f.pace, stance = (CityStance)(int)f.pose, tall = 1.7f, age = PersonAge.Grown });
        }
        p.Row("everybody seen dressed and moved", Fps, k =>
        {
            Asked(k);
            folk.Now(asked, 3600.0 + k / (double)Fps, eye, now);
        });
        p.Row("everybody seen laid out to be drawn", Fps, k =>
        {
            laid.Begin(3700.0 + k / (double)Fps, eye, true, sight);
            foreach (var f in now)
            {
                float metres = (f.now.at - eye).magnitude;
                laid.Put(f, metres <= CityFolk.LessTo ? CityFolkLaid.Bands : 0, metres <= CityFolk.LessTo ? 0 : CityFolkLaid.Bands, metres);
            }
            laid.End();
        });
    }

    static void Fire()
    {
        var p = new Place("a raft on fire, another alongside her and a torch thrown down");
        RaftFire Burning()
        {
            var r = new RaftFire();
            r.Pose(1f, 60f);
            r.Place(Vector3.zero, Quaternion.identity);
            return r;
        }
        RaftFire raft = Burning(), other = Burning();
        other.Place(Vector3.right * 6f, Quaternion.identity);
        var under = new SeaUnder();
        var flames = new List<Vector3>();
        var wind = Vector3.forward * 5f;
        void Alight()
        {
            if (raft.set.BurningCount > 0) return;
            raft.Whole();
            raft.LightTheFoot();
        }
        p.Row("the fire stepped, its own patches and the sea under them", 4, _ =>
        {
            Alight();
            raft.Place(Vector3.zero, Quaternion.identity);
            raft.Step(new RaftAir(0f, 0f, wind, under.Along(Vector3.zero, Vector3.forward, 3f, -0.3f, -0.31f, -0.3f)));
        });
        p.Row("what of it reaches the raft alongside", 4, _ =>
        {
            Alight();
            FireAcross.Flames(raft, flames, out float heat);
            FireAcross.Warm(flames, heat, other, wind, FireAcross.Alongside);
        });
        int seen = 0;
        p.Row("how much of her is burnt, asked by a function's name", Fps, _ => seen += raft.set.CountOf(raft.set.BurntThrough, raft.sail) + raft.set.CountOf(raft.set.BurntThrough, raft.halyard) + raft.set.CountOf(raft.set.Scorched, raft.deck), true);
        p.Row("how much of her is burnt", Fps, _ => seen += (raft.HalyardBurnt ? 1 : 0) + (raft.SheetBurnt ? 1 : 0) + (raft.SailBurns ? 1 : 0) + raft.Black);
        Sky(p, new Vector2(9000f, 14000f));
        p.Said();
    }

    static void Heard(LivingCity living, Vector2 eye, List<LivingSoul> into)
    {
        into.Clear();
        living.Near(new Vector3(eye.x, 3f, eye.y), 40f, into);
    }

    static void Castle()
    {
        var p = new Place("the castle town by day");
        const float Hour = 200f, CastleAsksWithin = 175f;
        string folder = Boat("Resources", CastleKept.Folder);
        var plan = new CastlePlan(CastleRecipe.Kept("castle"));
        var town = new CastleTown(plan);
        var kept = CastleKept.Read(File.ReadAllBytes(Path.Combine(folder, CastleKept.File + ".bytes")));
        var rows = new PeopleRows(File.ReadAllText(Path.Combine(folder, "people.txt")), "");
        var frames = PersonFrame.Read(File.ReadAllText(Path.Combine(folder, "bodies.txt")));
        var alive = new CastleAlive(1, kept.folk, Vector2.zero, rows, frames, Hour, 3, null, CastleGates.Spans(plan), Array.Empty<CastleAlive.Shut>());
        var pieces = new CastlePieces(town.Faces, plan, false);
        var one = kept.folk[kept.folk.Count / 2];
        var eye = new Vector3(one.at.x, one.high + 1.6f, one.at.y);
        float began = 10.5f * Hour;
        var near = alive.life.people.FindAll(o => alive.life.PlaceAt(o, began) is { } at && (at - eye).magnitude < CastleAsksWithin);
        p.Row($"which of its {alive.life.people.Count} people are near, twice a second", 2, k =>
        {
            foreach (var o in alive.life.people) alive.life.PlaceAt(o, began + k * 0.5f);
        });
        Crowd(p, "people near", near, alive.life.Now, Acting(), eye, began);
        var order = new List<(CastlePieces.Square square, float away)>();
        p.Row($"its {pieces.squares.Count} squares looked at", Fps, _ =>
        {
            order.Clear();
            foreach (var s in pieces.squares) order.Add((s, s.Away(eye)));
            order.Sort((a, b) => a.away.CompareTo(b.away));
            double since = eye.x;
            bool Late() => since > 1e9;
            foreach (var (square, away) in order)
                foreach (int level in CastlePieces.Shown(away)) Hangs(square, level, Late);
        }, true);
        var rest = new CastleAtRest();
        Func<bool> late = () => false;
        p.Row($"its {pieces.squares.Count} squares looked at, walking", Fps, k =>
        {
            var at = eye + Vector3.right * (k * 0.08f % 60f);
            if (rest.Rests(at)) return;
            rest.Begin(at);
            order.Clear();
            foreach (var s in pieces.squares) order.Add((s, s.Away(at)));
            order.Sort(static (a, b) => a.away.CompareTo(b.away));
            foreach (var (square, away) in order)
            {
                foreach (int level in CastlePieces.Shown(away)) Hangs(square, level, late);
                rest.Saw(away, true);
            }
        });
        p.Row("who of its rooms is looked into", Fps, _ =>
        {
            foreach (var w in pieces.within)
                plan.rooms[w.room - 1].Seen(eye);
        });
        p.Row("its mill's wheels and its vanes", Fps, k =>
        {
            foreach (var m in pieces.moving)
                if (m.of.part == CastlePart.Turns) CastlePosed.Turns(m.of, k / (float)Fps);
        });
        var herd = new CastleHerd(kept.beasts, _ => one.high, Vector2.zero, 1, 3, Hour);
        var with = new List<BeastCrew> { new() { who = 0, feet = eye, hand = eye, known = true } };
        p.Row("its animals", Fps, k => herd.Step(3600.0 + k / (double)Fps, 10.5f * Hour + k / (float)Fps, with, Array.Empty<Vector3>()));
        Sky(p, Vector2.zero);
        p.Said();
    }

    static int hung;

    static void Hangs(CastlePieces.Square square, int level, Func<bool> late) => hung += late() ? 1 : square.skins[level].Count;

    static void Sea()
    {
        var p = new Place("the open sea");
        var weather = SeaWeather.OfWind(3f);
        weather.windToward = Vector2.up;
        var waves = new SeaWaves();
        waves.Build(QuickRun.Seed, weather);
        var raft = QuickRun.SeaBoat(0, new OpenSea(waves) { strength = 3f }, 90f);
        raft.wind = weather.Wind;
        p.Row("the raft under sail, its water and its wind", 50, _ => raft.Tick(0.02f));
        var points = new Vector3[SailShape.Points];
        var rope = new SailTrim.Shape();
        var hang = new SailShape.Hang();
        hang.Even(3f, 4f, 0.6f, 0f, 0.1f);
        p.Row("her sail's cloth and rope", Fps, k =>
        {
            SailShape.Shape(points, false, 0.7f, 0f, 0.5f, k * 0.016f, hang, false, 0.35f);
            SailTrim.Build(rope, points, SailShape.Across, SailShape.Up, hang.Widest, false, false, new Vector3(0.1f, 4f, 0f), 0.06f);
        });
        Vector3 lies = new(0f, 4f, 0f), at = new(0f, 4f, 0f);
        float was = 0f, when = float.NegativeInfinity;
        int asked = 0;
        p.Row("a thrown thing at rest", Fps, k =>
        {
            float now = k / (float)Fps;
            if (!WhatItDoes.AsksTheSea(false, true, true, lies.y, was, now - when)) return;
            (was, when) = (waves.Sample(new Vector2(at.x, at.z)).height, now);
            asked++;
        });
        Sky(p, new Vector2(9000f, 14000f));
        p.Said();
        Console.WriteLine($"  a thrown thing at rest asked the sea {asked} times in {Seconds + Warm / Fps} s");
    }

    public static int Run(string[] args)
    {
        bool All(string name) => args.Length < 2 || args.Contains(name);
        if (All("home")) Home();
        if (All("city")) City();
        if (args.Contains("cities")) Cities();
        if (All("castle")) Castle();
        if (All("fire")) Fire();
        if (All("sea")) Sea();
        return 0;
    }
}
