// Five places with many people in sight, each at its moment (#607), as the game asks for them: a village at its supper and in the rain, the castle town's market by day, a great city's market at noon and home in the evening; with the eye that sees most of them, the way it looks and where the light comes from.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public sealed class PeoplePlace
{
    public string key, says;
    public Vector3 eye, ahead, toLight;
    public CityWardrobe wardrobe;
    public bool towns;
    public List<FolkNow> now;
    public List<HeldShape> suppers = new();
    public List<(Vector3 at, float turn)> laidAt = new();
    public LiveVillage alive;
    public PeopleRead files;
    public IReadOnlyDictionary<string, PersonFrame> frames;
    public IEnumerable<PersonAct> acts;
    public List<LiveNow> living;
    public Func<int, bool> hat;
    public bool wet;

    public SeenFrame Frame => new(eye, ahead, Vector3.up, 60f, 16f / 9f, toLight);
    public CrowdSight Sight => new(eye, ahead, Vector3.up, 60f, 16f / 9f, toLight);

    const double Moment = 400.0;
    const float SecondsAnHour = (float)(GameDay.Seconds / 24.0);
    static readonly Vector3 day = new Vector3(0.45f, 0.75f, 0.35f).normalized, low = new Vector3(0.85f, 0.3f, 0.35f).normalized;

    static string Assets(params string[] parts) => Path.Combine(CityFolkPosed.Root, "unity", "Assets", Path.Combine(parts));

    public static PeoplePlace Of(string key) => key switch
    {
        "supper" => Village("supper", "coastal-village", 18.6f, float.NaN, new Vector3(259.63f, 0f, 220.55f), new Vector3(259f, 0f, 217f)),
        "rain" => Village("rain", "coastal-village", 18.6f, 14f, new Vector3(259.63f, 0f, 220.55f), new Vector3(259f, 0f, 217f)),
        "eaves" => Village("eaves", "coastal-village", 12f, 45f, new Vector3(313.76f, 0f, 166.68f), new Vector3(311.96f, 0f, 169.8f)),
        "castle" => Castle(),
        "city" => City(),
        "home" => Home(),
        _ => throw new ArgumentException("no such place: " + key),
    };

    static PeoplePlace Village(string key, string village, float hour, float shower, Vector3 eye, Vector3 at)
    {
        var place = PlaceList.Find(village);
        string city = TownDress.Of(village);
        var w = new CityWardrobe(File.ReadAllBytes(CityFolkPosed.Kept(city)));
        var room = new StandingRoom(place.Plan, place.Ground, null);
        (eye.y, at.y) = (room.Floor(new Vector2(eye.x, eye.z)) + 1.6f, room.Floor(new Vector2(at.x, at.z)) + 0.9f);
        var rains = float.IsNaN(shower) ? RainOver.None : new RainOver(Moment - shower, double.PositiveInfinity);
        var stood = place.folk((hour < 15f ? PlaceHour.Noon : PlaceHour.Dusk)).ToList();
        var set = float.IsNaN(shower) ? default : place.inTheRain((hour < 15f ? PlaceHour.Noon : PlaceHour.Dusk));
        var lives = stood.Select((p, k) =>
        {
            var one = place.lives?.Invoke(p) ?? new TownPerson(p);
            if (set.runs != null) (one.rain, one.dry) = (set.runs[k], set.dry[k]);
            return one;
        }).ToList();
        FolkAsked Asked(TownPerson p) => TownDress.Asked(p.who, TownFolkMade.Wears(place, p), p.who.pose is PlacePose.Walk or PlacePose.Carry, TownDress.Who(p.who, false));
        var cuts = TownDress.Cuts(w, new[] { lives.Select(Asked).ToList() });
        List<FolkAsked> At(double world)
        {
            var all = new List<FolkAsked>();
            foreach (var p in lives)
            {
                float now = hour * SecondsAnHour + (float)(world - Moment);
                var m = TownMoment.Of(p, world, now, h => h * SecondsAnHour, rains);
                if (m.shown <= 0.5f) continue;
                var one = TownDress.At(Asked(p), m, p, world, now / SecondsAnHour);
                if (m.stage != TownStage.There) (one.at, one.heading) = (m.at, new Vector2(Mathf.Sin(m.turn * Mathf.Deg2Rad), Mathf.Cos(m.turn * Mathf.Deg2Rad)));
                one.cut = cuts[one.who];
                all.Add(one);
            }
            return all;
        }
        float Falls(double world) => rains.At(world) ? Mathf.Lerp(0.07f, 0.7f, (float)(world - rains.from) / 14f) : 0f;
        var folk = new CityFolk(w);
        var nowAll = new List<FolkNow>();
        for (double world = Moment - (float.IsNaN(shower) ? 1.0 : shower + 2.0); world < Moment + 0.05; world += 0.1)
        {
            folk.weather = new FolkWeather { rain = Falls(world) };
            folk.Now(At(world), world, eye, nowAll);
        }
        var made = new PeoplePlace { key = key, says = $"a coast village at {(int)hour}:{(int)(hour % 1f * 60f):00}" + (float.IsNaN(shower) ? ", its supper" : $", {shower:0} seconds into a shower"), eye = eye, ahead = at - eye, toLight = hour < 15f ? day : low, wardrobe = w, towns = true, now = nowAll };
        var food = SupperFood.Of(File.ReadAllText(Assets("Resources", SupperFood.File + ".txt")), city);
        foreach (var s in SupperFire.Shown(hour) ? place.suppers() : new List<Supper>())
        {
            made.suppers.Add(SupperThings.Of((SupperLaid)(int)s.kind, food, s.number, SupperFire.Served(hour)));
            made.laidAt.Add((s.at, s.turn));
        }
        return made;
    }

    static (Vector3 eye, Vector3 at) Best(List<Vector3> all)
    {
        var at = all.OrderByDescending(p => all.Count(o => (o - p).magnitude < 14f)).First();
        var some = all.Where(o => (o - at).magnitude < 14f).ToList();
        var way = Enumerable.Range(0, 24).Select(k => new Vector3(Mathf.Sin(k * Mathf.PI / 12f), 0f, Mathf.Cos(k * Mathf.PI / 12f))).OrderByDescending(v => some.Count(p => Vector3.Dot((p - at + v * 9f).normalized, v) > 0.8f)).First();
        return (at - way * 9f + Vector3.up * 1.6f, at + Vector3.up);
    }

    static PeoplePlace City()
    {
        var m = CrowdTool.Make(6, "chalk");
        var w = new CityWardrobe(File.ReadAllBytes(CityFolkPosed.Kept(CityWardrobe.Of(m.plan.theme.kit))));
        const float hour = 12f;
        var market = m.plan.market;
        FolkAsked One(CrowdFigure f)
        {
            var p = f.who;
            float u = p.U(900);
            return new FolkAsked
            {
                who = p.index, at = new Vector3(f.at.x, m.shape.Height(f.at) + 0.015f, f.at.y), heading = f.heading.sqrMagnitude > 1e-6f ? f.heading : Vector2.up, pace = f.pace, stance = (CityStance)(int)f.pose, thing = f.thing, trade = p.trade, poor = p.home != null && p.home.poor,
                age = p.age == AgeBand.Child ? PersonAge.Child : p.age == AgeBand.Old ? PersonAge.Old : PersonAge.Grown, tall = p.age == AgeBand.Child ? Mathf.Lerp(0.95f, 1.35f, u) : p.age == AgeBand.Old ? Mathf.Lerp(1.5f, 1.72f, u) : Mathf.Lerp(1.55f, 1.84f, u),
                bench = m.town.ground.benches.Any(b => (b.at - f.at).magnitude < 1.2f),
            };
        }
        List<FolkAsked> At(float h) => m.crowd.Everyone(3, h).Where(f => f.Shown).Select(One).ToList();
        var cuts = FolkCut.Handed(w, Enumerable.Range(0, 7).Select(k => At(6f + k * 2f)));
        var all = At(hour);
        var (eye, at) = Best(all.Where(p => (new Vector2(p.at.x, p.at.z) - market).magnitude < 60f).Select(p => p.at).ToList());
        var some = all.Where(p => (p.at - eye).magnitude < SmallLevels.PeopleShownTo).OrderBy(p => (p.at - eye).magnitude).Take(120).Select(p =>
        {
            if (cuts.TryGetValue(p.who, out var cut)) p.cut = cut;
            return p;
        }).ToList();
        var now = new List<FolkNow>();
        new CityFolk(w).Now(some, Moment, eye, now);
        return new PeoplePlace { key = "city", says = "the chalk city's market at noon", eye = eye, ahead = at - eye, toLight = day, wardrobe = w, now = now };
    }

    static (string, byte[])[] Files(string folder) => Directory.GetFiles(folder, "*.bytes").OrderBy(f => f, StringComparer.Ordinal).Select(f => (Path.GetFileNameWithoutExtension(f), File.ReadAllBytes(f))).ToArray();

    static PeopleRead Read(string rows, string parts, string far, string near) => new(File.ReadAllText(rows), parts, Files(Assets("Boat", "People", "Moves")), Files(far), Files(near), File.ReadAllBytes(Assets("Resources", LighterFolk.File + ".bytes")));

    void Stand(LiveVillage village, float hour, Func<int, bool> wears)
    {
        float t = village.SecondsAt(hour);
        alive = village;
        living = village.life.people.ConvertAll(p =>
        {
            var n = village.life.Now(p, t);
            if (n.seen && n.act.posture is Posture.Stand or Posture.Go or Posture.Own) n.at += Vector3.up * files.lighter.SoleOf(p.row.model);
            return n;
        });
        hat = i => wears(i) && !living[i].Abed && hour < 17f;
    }

    static PeoplePlace Castle()
    {
        string folder = Assets("Resources", CastleCast.Folder);
        var p = new PeoplePlace { key = "castle", says = "the castle town's market at 11:00", toLight = day, wet = true };
        p.files = Read(Path.Combine(folder, "people.txt"), "", Path.Combine(folder, "Far"), Path.Combine(folder, "Near"));
        p.frames = PersonFrame.Read(File.ReadAllText(Path.Combine(folder, "bodies.txt")));
        p.acts = PersonActs.All.Concat(ActsAtArms.Rows().Select(a => PersonActs.Of(a.name))).ToList();
        var folk = CastleKept.Read(File.ReadAllBytes(Path.Combine(folder, CastleKept.File + ".bytes"))).folk;
        var village = new CastleAlive(1, folk, Vector2.zero, p.files.rows, p.frames, SecondsAnHour, 3);
        p.Stand(village, 11f, i => village.hats[i]);
        var (eye, at) = Best(p.living.Where((n, i) => n.seen && !folk[i].indoors).Select(n => n.at).ToList());
        (p.eye, p.ahead) = (eye, at - eye);
        return p;
    }

    static PeoplePlace Home()
    {
        string folder = Assets("Boat", "People");
        var p = new PeoplePlace { key = "home", says = "the home village at 19:00, round its fire", toLight = low };
        p.files = Read(Path.Combine(folder, "people.txt"), File.ReadAllText(Path.Combine(folder, "parts.txt")), Path.Combine(folder, "Crowd"), Path.Combine(folder, "Whole"));
        p.frames = PersonFrame.Read(File.ReadAllText(Path.Combine(folder, "bodies.txt")));
        p.acts = PersonActs.All;
        var village = HomeVillageAlive.Of(IslandPlan.Home(1), p.files.rows, p.frames, 3, null, _ => "Isle");
        p.Stand(village, 19f, i => village.hats[i]);
        var (eye, at) = Best(p.living.Where(n => n.seen && !n.Abed).Select(n => n.at).ToList());
        (p.eye, p.ahead) = (eye, at - eye);
        return p;
    }
}
