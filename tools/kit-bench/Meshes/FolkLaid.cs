// The home village's people laid in the kit bench's scenes as the game would draw them (HomeVillageAlive, LiveBody): at a clock's hour, or frame by frame for a film, each with what they hold, painted in their own colours by one small picture. Near the eye the study's near figures if BENCH_PEOPLE names a folder of them (docs/design/studies/149-figures/people/making/crowd_shapes.py near <folder>), else and farther off the small far figures the game ships.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

public sealed class FolkLaid
{
    public const int Side = 256;
    public const int SongWorld = 5;
    public const float NearTo = 16f, WarmUp = 2.5f, Step = 1f / 30f;

    public readonly List<Scene.Plain> frames = new();
    public readonly List<(KitRecipe recipe, Vector3 at, Quaternion turn)> things = new();
    public readonly List<(Vector2[] line, float wide)> surf = new();
    public readonly List<(Vector3 at, int frame)> lanterns = new();
    public readonly Color[] colours = new Color[Side * Side];
    Scene.Picture painted;
    readonly Dictionary<Color32, int> at = new();
    readonly Dictionary<string, PersonShape> shapes = new();
    static readonly string near = Environment.GetEnvironmentVariable("BENCH_PEOPLE"), song = Environment.GetEnvironmentVariable("BENCH_SONG"), great = Environment.GetEnvironmentVariable("BENCH_STORM");

    static string Root
    {
        get
        {
            var d = new DirectoryInfo(AppContext.BaseDirectory);
            while (d != null && !Directory.Exists(Path.Combine(d.FullName, "unity", "Assets", "Boat", "People"))) d = d.Parent;
            return Path.Combine((d ?? new DirectoryInfo(Directory.GetCurrentDirectory())).FullName, "unity", "Assets", "Boat", "People");
        }
    }

    public static readonly PeopleRows Rows = new(File.ReadAllText(Path.Combine(Root, "people.txt")), File.ReadAllText(Path.Combine(Root, "parts.txt")));
    public static readonly Dictionary<string, PersonFrame> Frames = PersonFrame.Read(File.ReadAllText(Path.Combine(Root, "bodies.txt")));

    public static PersonMoves Moves()
    {
        var all = new PersonMoves();
        foreach (var f in Directory.GetFiles(Path.Combine(Root, "Moves"), "*.bytes")) all.Add(Path.GetFileNameWithoutExtension(f), File.ReadAllBytes(f));
        return all;
    }

    PersonShape Shape(string model, bool whole)
    {
        string path = whole && near != null ? Path.Combine(near, model + ".bytes") : Path.Combine(Root, "Crowd", model + ".bytes");
        if (!shapes.TryGetValue(path, out var s)) shapes[path] = s = new PersonShape(model, File.ReadAllBytes(path));
        return s;
    }

    Vector2 Uv(Color32 c)
    {
        if (!at.TryGetValue(c, out int i))
        {
            at[c] = i = at.Count;
            colours[i] = new Color(c.r / 255f, c.g / 255f, c.b / 255f);
        }
        return new Vector2((i % Side + 0.5f) / Side, (i / Side + 0.5f) / Side);
    }

    static bool AfterIt(string key) => key == HomeVillageAfter.Key || key == HomeVillageAfter.EyeKey;

    public static FolkLaid Of(string key, float hour, float[] seconds, Vector3 eye, HomeStorm storm = null, HomeVillageAlive lived = null, string beasts = null, Vector3 at = default) => key == HomeVillageMade.Key || AfterIt(key) ? Home(Ruined(lived ?? Living(HomeVillageMade.Plan, hour, storm ?? HomeStorm.Calm, null, SkyOf(beasts)), hour, AfterIt(key)), hour, seconds, eye, beasts, at) : null;

    static DaySky SkyOf(string beasts)
    {
        if (beasts == null) return null;
        var sky = DaySky.Fair();
        foreach (var w in beasts.Split('+'))
        {
            if (w.StartsWith("rain", StringComparison.Ordinal)) sky.signs[int.Parse(w[4..])] = TalkSign.Rain;
            if (w.StartsWith("wind", StringComparison.Ordinal)) sky.signs[int.Parse(w[4..])] = TalkSign.WindRising;
        }
        return sky;
    }

    static HomeVillageAlive Ruined(HomeVillageAlive alive, float hour, bool ruined)
    {
        if (great == null && !ruined) return alive;
        var after = HomeVillageAfter.Morning;
        float since = great != null ? float.Parse(great, CultureInfo.InvariantCulture) : MorningAt(after, hour, alive.secondsAnHour);
        HomeStormLife.Lay(alive, after, HomeStormDay.Even(since - hour * alive.secondsAnHour, alive.secondsAnHour * 24f));
        ShelfAfterTheStorm.Lay(alive, after, ShelfKept.Now.book?.Invoke());
        return alive;
    }

    static FolkLaid Landing(NewVillageScene village, float[] seconds, Vector3 eye)
    {
        var way = village.way;
        var laid = new FolkLaid();
        double from = way.world;
        LiveNow At(int who, float t)
        {
            way.Show(from + t);
            return way.Now(who);
        }
        laid.Lay(way.alive.life, 0f, seconds, eye, _ => false, (p, t) => At(p.index, t), (p, t) => null);
        for (int f = 0; f < seconds.Length; f++)
        {
            way.Show(from + seconds[f]);
            for (int i = 0; i < CarryPlan.People; i++)
                if (way.Lies(i, out var thing, out var at, out var turn)) laid.Lies(f, thing, at, turn);
            for (int k = 0; k < VillageRising.ShipSails; k++)
                if (way.RollLies(k, out var rolled, out var by)) laid.Lies(f, PersonThing.SailRoll, rolled, by);
        }
        way.Show(from + seconds[0]);
        Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "landing: {0:0.0} s after they are the new home's, {1:0.00} o'clock; seen: {2}", way.world - way.HandedAt, way.HourNow, string.Join("; ", Enumerable.Range(0, CarryPlan.People).Select(i => $"{HomeCast.All[i].is_} {way.Now(i).act?.name} {way.Now(i).at - new Vector3(village.shift.x, 0f, village.shift.y)}"))));
        return laid;
    }

    public static NewHomeAlive AtTheNew(NewVillageScene village) => new(village.laid.Plan, village.rising.deeds, village.Dawn, village.shift, Rows, Frames, 50f, today: WallScene.FolkDay);

    public static HomeVillageAlive TheMorning(float hour) => Ruined(Living(HomeVillageMade.Plan, hour, HomeStorm.Calm, null), hour, true);

    public static FolkLaid NewHome(NewVillageScene village, float[] seconds, Vector3 eye)
    {
        if (village.way != null) return Landing(village, seconds, eye);
        var alive = AtTheNew(village);
        var laid = new FolkLaid();
        var fire = new FireSung(alive.life, alive.Flames(village.hour), 1631);
        fire.Begins(FireSong.OneLine(OldSong.Lines.Length - 1), alive.SecondsAt(NewHomeAlive.SongFrom));
        bool sings = village.hour >= NewHomeAlive.SongFrom;
        laid.Lay(alive.life, alive.SecondsAt(village.hour), seconds, eye, i => HomeCast.All[i].hat && village.hour < 17f, (p, t) => sings ? fire.Now(p.index, alive.life.Now(p, fire.Own(p.index, t)), t, eye) : ShelfVisits.Reaches(p.index, alive.life.Now(p, t)), (p, t) => sings ? fire.Voice(p.index, t) : null);
        return laid;
    }

    public static float ShowerFor(string asked) => asked == null || !asked.StartsWith("shower") ? float.NaN : float.Parse(asked.Split(',')[1], System.Globalization.CultureInfo.InvariantCulture);

    public static HomeVillageAlive Living(HomeVillagePlan plan, float hour, HomeStorm storm, string weather, DaySky signs = null)
    {
        var crowd = HomeVillageAlive.Crowd(TalkTowns.Home(plan, null), plan);
        float secondsAnHour = (float)(crowd.folk.settings.daySeconds / 24.0), t = hour * secondsAnHour;
        var alive = HomeVillageAlive.Of(plan, crowd, Rows, Frames, WallScene.FolkDay, signs, storm.Any ? new HomeStormDue(t - storm.since, storm.lasts, true, false, System.Environment.GetEnvironmentVariable("BENCH_COMPANY") != null) : null);
        if (weather == null)
        {
            if (!storm.Any && (hour >= Nights.LateFrom || hour < 6f)) alive.NightLaid();
            return alive;
        }
        float since = ShowerFor(weather);
        var sky = weather == "fog" ? new VillageSky().WithFog(0f, 24f * secondsAnHour) : float.IsNaN(since) ? new VillageSky() : VillageSky.Shower((t - since - 25f, t - since, t - since + ShowerLasts));
        VillageDay.Lay(alive, sky, alive.WaysGround());
        return alive;
    }

    public const float ShowerLasts = 140f;

    public static bool OnSand(string key) => key.StartsWith(HomeVillageMade.Key) || key.StartsWith("stilt");

    public static List<(KitRecipe recipe, Vector3 corner, float turn)> Moving(HomeStorm storm) => HomeVillageWorks.Moving(HomeVillageMade.Plan, storm);

    public static HomeStorm Storms(float since, float lasts) => HomeVillageMade.Storm = new HomeStorm(since, lasts);

    public static HomeVillageAlive Lived(float hour, HomeStorm storm, string weather)
    {
        var lived = Living(HomeVillageMade.Plan, hour, storm, weather);
        float t = hour * lived.secondsAnHour;
        if (!storm.Any) HomeVillageMade.Storm = HomeStorm.Shower(id => lived.weather.Put(id, t));
        return lived;
    }

    static FolkLaid Home(HomeVillageAlive alive, float hour, float[] seconds, Vector3 eye, string beasts, Vector3 at)
    {
        var laid = new FolkLaid();
        if (song != null) laid.Sung(alive, hour, seconds, eye);
        else
        {
            var words = beasts?.Split('+') ?? Array.Empty<string>();
            var with = beasts == null ? null : new VillageBeasts(alive, words.Any(w => w.StartsWith("hens:", StringComparison.Ordinal)) ? true : null);
            float start = hour * alive.secondsAnHour;
            if (words.FirstOrDefault(w => w.StartsWith("boat:", StringComparison.Ordinal)) is { } boat) laid.LastBoat(alive, boat[5..], start, seconds, eye);
            else if (words.Contains("alone")) laid.Frames_(seconds.Length);
            else laid.Lay(alive.life, start, seconds, eye, i => HomeCast.All[i].hat && hour is > 6f and < 17f, WallScene.Asked == null ? null : (p, t) => ShelfVisits.Reaches(p.index, alive.life.Now(p, t)), null, with);
            if (with != null) laid.Beasts(with, words, alive.plan, start, seconds, eye, at);
        }
        return laid;
    }

    const float ComesDownAt = 4.7f;

    static float MorningAt(HomeVillageAfter after, float hour, float secondsAnHour) => after.ruin.people.Min(p => p.comesDown) + (hour - ComesDownAt) * secondsAnHour;

    void Sung(HomeVillageAlive alive, float hour, float[] seconds, Vector3 eye)
    {
        var said = song.Split(',');
        int lines = int.Parse(said[0], CultureInfo.InvariantCulture), days = int.Parse(said[2], CultureInfo.InvariantCulture);
        var cities = SongCities.Of(SongWorld);
        var story = new SongStory(SongPieces.Of(cities.ConvertAll(c => (c.place, c.FromHome))));
        story.Knows(lines);
        var told = new SongTold(story);
        var guests = new SingersAlive(alive, cities, Rows, Frames, SongWorld);
        guests.Settles(told, days, _ => null);
        int known = 0;
        for (int l = 0; l < SongPieces.Lines; l++)
            if (story.Heard.Knows(l)) known = FireSong.With(known, l);
        float clock = hour * alive.secondsAnHour, from = clock + seconds[0] - float.Parse(said[1], CultureInfo.InvariantCulture);
        var fire = new FireSung(alive);
        if (hour >= SongKeeping.FireFrom)
        {
            fire.Begins(new FireSong(known), from);
            guests.Fire.Begins(new FireSong(known), from);
            int eldest = fire.TheOldest(clock);
            foreach (var l in new FireSong(known).lines) Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "song: line {0} {1} from {2:0.0} to {3:0.0} s", l.line + 1, l.sung ? "sung" : "silent", l.from, l.to));
            if (eldest >= 0) Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "song: the eldest at the fire is {0}, at {1:0.0}", alive.life.people[eldest].name, alive.life.Now(alive.life.people[eldest], clock).at));
        }
        Lay(alive.life, clock, seconds, eye, _ => false, (p, t) => fire.Now(p.index, alive.life.Now(p, fire.Own(p.index, t)), t, eye), (p, t) => fire.Voice(p.index, t));
        Lay(guests.life, clock, seconds, eye, _ => false, (p, t) => guests.AtHome(p.index, told) ? guests.Now(p.index, t, t, hour, told, null, default, eye) : default, (p, t) => guests.Fire.Voice(p.index, t));
        foreach (var g in guests.Places)
        {
            things.Add((GuestThings.Of(g.brings, days, hour), HomeGuests.On(alive.plan, g.thing), Quaternion.Euler(0f, g.thingTurn, 0f)));
            for (int k = 0; k < GuestThings.Hens && g.brings == SingersThing.Hens; k++)
            {
                var (off, turn, _) = GuestThings.HenAt(k, clock, hour);
                things.Add((GuestThings.Hen(k), HomeGuests.On(alive.plan, g.thing + off), Quaternion.Euler(0f, turn, 0f)));
            }
            Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "guest: {0} from {1}, at the fire {2:0.0}, at work {3:0.0}, {4} at {5:0.0}", Singers.Of(g.kind).name, g.kind, g.fire, g.work, g.brings, g.thing));
        }
    }

    void Frames_(int many)
    {
        painted ??= new Scene.Picture { name = "people", size = Side, pixels = colours };
        for (int f = 0; f < many; f++) frames.Add(new Scene.Plain { look = "people", paint = "", painted = painted, frame = f, colour = Color.white, smoothness = 0.16f, twoSided = true });
    }

    void LastBoat(HomeVillageAlive alive, string file, float t, float[] seconds, Vector3 eye)
    {
        var told = System.IO.File.ReadAllLines(file);
        double world = double.Parse(told[0], CultureInfo.InvariantCulture);
        var said = LastBoatSaid.Read(told[1]);
        said.day = alive.day;
        var home = LastBoatHome.Of(alive, said);
        home.Step(world, t);
        var canoe = home.Rides(world, 0f, 0f);
        things.Add((home.Canoe(), canoe.at, canoe.turn));
        Vector3 foot = home.PolesFoot(world, canoe), up = home.HisLamp(world, canoe) - foot;
        var pole = KitRecipe.Made("plain", "his light's pole", 1f, 1f);
        pole.Add(SolidShape.Round, CityLooks.DarkWood, foot + up * 0.5f, new Vector3(LastBoatHome.PoleThick, up.magnitude, LastBoatHome.PoleThick), Quaternion.FromToRotation(Vector3.up, up));
        things.Add((pole, Vector3.zero, Quaternion.identity));
        var stake = KitRecipe.Made("plain", "her lamp's stake", 1f, 1f);
        stake.Add(SolidShape.Round, CityLooks.DarkWood, Vector3.zero, new Vector3(LastBoatHome.StakeHigh * 0.04f, LastBoatHome.StakeHigh, LastBoatHome.StakeHigh * 0.04f), Quaternion.identity);
        things.Add((stake, home.LampAt - Vector3.up * (LastBoatHome.StakeHigh * 0.5f + 0.1f), Quaternion.identity));
        Lay(alive.life, t, seconds, eye, _ => false, (p, now) => p.index == HomeCast.Neth && home.rule.said.Out ? home.Seated(world, canoe) : alive.life.Now(p, now), null);
        var line = new List<Vector2>();
        for (float aside = -130f; aside <= 134f; aside += 4f)
        {
            var top = Enumerable.Range(-14, 29).Select(k => home.water.Place(home.water.reef + k * 2f, aside)).OrderByDescending(p => home.water.height(p)).First();
            if (aside <= 130f && home.water.height(top) > -LastBoatWater.Breaks) line.Add(top);
            else
            {
                if (line.Count > 1) surf.Add((line.ToArray(), 4.5f));
                line.Clear();
            }
        }
    }

    static void HensOut(VillageBeasts with, string[] words, float t)
    {
        if (words.FirstOrDefault(w => w.StartsWith("hens:", StringComparison.Ordinal)) is not { } hens) return;
        var said = System.IO.File.ReadAllLines(hens[5..]);
        double world = double.Parse(said[0], CultureInfo.InvariantCulture);
        with.EveningTold(HensOutSaid.Read(said[1]));
        var crew = said.Skip(2).Select(l => l.Split(' ')).Select(w => (who: int.Parse(w[0], CultureInfo.InvariantCulture), at: with.big.On(new Vector2(float.Parse(w[1], CultureInfo.InvariantCulture), float.Parse(w[2], CultureInfo.InvariantCulture))), turn: float.Parse(w[3], CultureInfo.InvariantCulture) * Mathf.Deg2Rad))
            .Select(c => new BeastCrew { who = c.who, feet = c.at, hand = c.at + new Vector3(Mathf.Sin(c.turn), 0f, Mathf.Cos(c.turn)) * 0.42f + Vector3.up * 1.18f }).ToList();
        with.Step(world, t, crew, null);
        with.EveningSteps(world, t, crew, Array.Empty<HenLight>(), false);
    }

    void Beasts(VillageBeasts with, string[] words, HomeVillagePlan plan, float start, float[] seconds, Vector3 eye, Vector3 at)
    {
        var body = new AshoreBody();
        var looks = (at - eye).normalized;
        var feet = eye - Vector3.up * 1.65f;
        var crew = new List<BeastCrew> { new() { who = 0, feet = feet, hand = eye + new Vector3(looks.x, 0f, looks.z).normalized * 0.75f + Vector3.down * 0.38f, known = false } };
        float t = start + seconds[0] - 14f, from = start + float.Parse(words.FirstOrDefault(w => w.StartsWith("at", StringComparison.Ordinal))?[2..] ?? "0", System.Globalization.CultureInfo.InvariantCulture);
        bool done = false;
        for (int f = 0; f < seconds.Length; f++)
        {
            for (float to = start + seconds[f]; t < to; t = Mathf.Min(to, t + 0.25f))
            {
                if (t >= from && !done)
                {
                    done = true;
                    with.sail = words.Contains("sail");
                    crew[0] = new BeastCrew { who = 0, feet = crew[0].feet, hand = crew[0].hand, known = words.Contains("known") };
                    foreach (var w in words.Where(w => w.StartsWith("fish:", StringComparison.Ordinal)))
                    {
                        var p = w.Split(':').Skip(1).Select(n => float.Parse(n, System.Globalization.CultureInfo.InvariantCulture)).ToArray();
                        Console.WriteLine($"the fish: {with.Fish(plan.site.At(p[0], p[1]), t)?.name ?? "nobody"} comes");
                        fish = with.big.On(plan.site.At(p[0], p[1])) + Vector3.up * 0.03f;
                    }
                    if (words.FirstOrDefault(w => w.StartsWith("pet", StringComparison.Ordinal)) is { } pet) Console.WriteLine($"held: {with.Told(with.all.IndexOf(with.dog), 0, true, default, t, int.Parse(pet[3..]))}");
                    if (words.Contains("hold")) Console.WriteLine($"held: {with.Told(with.all.IndexOf(with.hens.OrderBy(h => (h.day.At(t).at - eye).magnitude).First()), 0, true, default, t)}");
                }
                with.Step(5000.0 + t, t, crew, null);
            }
            with.Step(5000.0 + t, t, crew, null);
            HensOut(with, words, t);
            body.Clear();
            var seen = with.Draw(body, Vector3.zero, eye, looks, -1f, t);
            if (f == 0) Console.WriteLine($"beasts: {seen.bodies} bodies, {seen.triangles} triangles all round");
            if (fish is { } lies)
                for (int k = 0; k < 4; k++) body.Bead(lies + new Vector3(0.07f * k - 0.1f, 0f, 0f), 0.05f - 0.008f * k, new Color(0.3f, 0.34f, 0.36f, 0f));
            for (int i = 0; i < body.indices; i += 3)
            {
                int a = body.tris[i], b = body.tris[i + 1], c = body.tris[i + 2];
                Shaded(frames[f], (body.verts[a], body.normals[a], body.colours[a]), (body.verts[b], body.normals[b], body.colours[b]), (body.verts[c], body.normals[c], body.colours[c]), 3);
            }
        }
    }

    void Shaded(Scene.Plain to, (Vector3 at, Vector3 up, Color c) a, (Vector3 at, Vector3 up, Color c) b, (Vector3 at, Vector3 up, Color c) c, int deep)
    {
        static float Apart(Color p, Color q) => Mathf.Abs(p.r - q.r) + Mathf.Abs(p.g - q.g) + Mathf.Abs(p.b - q.b);
        static (Vector3, Vector3, Color) Half((Vector3 at, Vector3 up, Color c) p, (Vector3 at, Vector3 up, Color c) q) => ((p.at + q.at) * 0.5f, (p.up + q.up) * 0.5f, new Color((p.c.r + q.c.r) * 0.5f, (p.c.g + q.c.g) * 0.5f, (p.c.b + q.c.b) * 0.5f));
        if (deep > 0 && Mathf.Max(Apart(a.c, b.c), Mathf.Max(Apart(b.c, c.c), Apart(a.c, c.c))) > 0.06f)
        {
            var (ab, bc, ca) = (Half(a, b), Half(b, c), Half(c, a));
            Shaded(to, a, ab, ca, deep - 1);
            Shaded(to, ab, b, bc, deep - 1);
            Shaded(to, ca, bc, c, deep - 1);
            Shaded(to, ab, bc, ca, deep - 1);
            return;
        }
        byte Of(float x, float y, float z) => (byte)(Mathf.RoundToInt(Mathf.Pow(Mathf.Clamp01((x + y + z) / 3f), 1f / 2.2f) * 31f) * 8);
        Face(to, a.at, b.at, c.at, a.up, b.up, c.up, Uv(new Color32(Of(a.c.r, b.c.r, c.c.r), Of(a.c.g, b.c.g, c.c.g), Of(a.c.b, b.c.b, c.c.b), 255)));
    }

    Vector3? fish;

    public void Lay(VillageLife life, float start, float[] seconds, Vector3 eye, Func<int, bool> hat, Func<LivePerson, float, LiveNow> now = null, Func<LivePerson, float, float?> voice = null, VillageBeasts with = null)
    {
        var acting = new PersonActing(Moves());
        painted ??= new Scene.Picture { name = "people", size = Side, pixels = colours };
        for (int f = 0; f < seconds.Length; f++) frames.Add(new Scene.Plain { look = "people", paint = "", painted = painted, frame = f, colour = Color.white, smoothness = 0.16f, twoSided = true });
        foreach (var p in life.people)
        {
            var body = new LiveBody(p, acting, life.seed);
            float t = start + seconds[0] - WarmUp;
            for (int f = 0; f < seconds.Length; f++)
            {
                bool seen = false;
                float to = start + seconds[f];
                while (t < to - 1e-4f)
                {
                    float dt = Mathf.Min(Step, to - t);
                    t += dt;
                    var n = now != null ? now(p, t) : life.Now(p, t);
                    with?.Seen(p.index, ref n, t);
                    seen = body.Step(n, t, dt, voice: voice?.Invoke(p, t));
                }
                if (seen) Drawn(frames[f], body, (body.Now.at - eye).magnitude < NearTo, hat(p.index));
            }
        }
    }

    static readonly bool Cold = Environment.GetEnvironmentVariable("BENCH_COLD") != null;

    void Drawn(Scene.Plain to, LiveBody body, bool whole, bool hat)
    {
        var n = body.Now;
        var shape = Shape(body.who.row.model, whole);
        var pose = body.pose;
        var moved = (Vector3[])shape.points.Clone();
        for (int i = 0; i < body.face.Length; i++) shape.Moved(moved, PersonFace.Names[i], body.face[i]);
        for (int i = 0; i < PeopleRows.FaceNumbers.Length; i++) shape.Moved(moved, PeopleRows.FaceNumbers[i], Rows.FaceMoved(body.who.row, i));
        shape.Moved(moved, PersonShape.Seated, PersonShape.SeatedShare(pose));
        if (hat) shape.Moved(moved, PersonShape.UnderHat, 1f);
        var laid = shape.Laid(pose, moved);
        var normals = shape.CornerNormals(laid);
        var turn = n.Turned;
        for (int f = 0; f < shape.Triangles; f++)
        {
            if (!hat && shape.parts[f] is PersonPiece.Hat or PersonPiece.Band) continue;
            var own = Rows.Recoloured(body.who.row, shape.parts[f], shape.colours[f]);
            var uv = Uv(n.wet ? PeopleRows.Wet(shape.parts[f], own) : own);
            Vector3 P(int k) => n.at + turn * laid[shape.corners[f * 3 + k]];
            Vector3 N(int k) => turn * normals[f * 3 + k];
            Face(to, P(0), P(1), P(2), N(0), N(1), N(2), uv);
        }
        foreach (bool other in new[] { false, true })
        {
            var t = other ? n.act.other : n.act.thing;
            if (t == PersonThing.None || n.share < 0.5f && !n.KeepsHold) continue;
            var (at, by) = PersonThings.At(t, pose, n.act, other);
            var s = t == PersonThing.Net ? PersonThings.NetOver(pose) : PersonThings.Of(t);
            if (t == PersonThing.Net) (at, by) = (Vector3.zero, Quaternion.identity);
            if (t == PersonThing.Lantern) lanterns.Add((n.at + turn * at + Vector3.down * 0.28f, frames.IndexOf(to)));
            Put(to, s, n.at + turn * at, turn * by, t == PersonThing.Net ? 1f : pose.frame.share);
        }
        if ((n.stay?.post is { covered: true } || Cold && n.act.posture == Posture.Lying) && n.share >= 1f) Put(to, PersonThings.Of(PersonThings.BlanketOver(n.act)), n.at, turn, pose.frame.share);
        if (n.stay?.post is { stool: true } post) Put(to, PersonThings.StoolOf(post.seat), post.at, turn, 1f);
    }

    public void Lies(int frame, PersonThing thing, Vector3 at, Quaternion turn) => Put(frames[frame], PersonThings.Of(thing), at, turn, 1f);

    void Put(Scene.Plain to, HeldShape s, Vector3 at, Quaternion turn, float size)
    {
        for (int i = 0; i < s.points.Count; i += 3)
        {
            Vector3 P(int k) => at + turn * s.points[i + k] * size;
            Face(to, P(0), P(1), P(2), turn * s.normals[i], turn * s.normals[i + 1], turn * s.normals[i + 2], Uv(s.colours[i]));
        }
    }

    static void Face(Scene.Plain s, Vector3 a, Vector3 b, Vector3 c, Vector3 na, Vector3 nb, Vector3 nc, Vector2 uv)
    {
        int at = s.vertices.Count;
        s.vertices.Add(a);
        s.vertices.Add(b);
        s.vertices.Add(c);
        s.normals.Add(na);
        s.normals.Add(nb);
        s.normals.Add(nc);
        for (int i = 0; i < 3; i++)
        {
            s.own.Add(uv);
            s.triangles.Add(at + i);
        }
    }
}
