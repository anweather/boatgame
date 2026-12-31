// The crew's wall as the bench draws it, in the home village, as the great storm left it and at the new home (-our-shelf; ShelfAtHome, ShelfStorm, ShelfKeeps, ShelfThings), its people doing by the game's own rules (ShelfRules) what they do there at BENCH_WALL_HOUR, with BENCH_WALL_DAYS of feet on the ground before it: BENCH_WALL is `bare`, or a number of things put there by the game's own rule by hands that look here and there, or a list of kinds joined by +, each with where it is looked at (`Hat:0.4/1.9:170`, x and height in the wall's own frame and the way its putter faces; `ShoreStone:...:2` the second look of stone); a torch burns. It says where the wall is and what lies on it.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;

public static class WallScene
{
    public static readonly string Asked = Environment.GetEnvironmentVariable("BENCH_WALL");

    public static bool StandsIn(string key) => key is HomeVillageMade.Key or HomeVillageAfter.Key;

    static readonly LooseKind[] some =
    {
        LooseKind.ShoreStone, LooseKind.CarvedTern, LooseKind.Hat, LooseKind.ShellString, LooseKind.Coconut, LooseKind.BrokenMast, LooseKind.ShoreStone, LooseKind.NameBoard, LooseKind.SaltCake, LooseKind.RopeFid, LooseKind.CountCord, LooseKind.MarkedBark,
        LooseKind.HorseShoe, LooseKind.LongFeather, LooseKind.HoledFlint, LooseKind.PulleyBlock, LooseKind.RoofTile, LooseKind.IceTusk, LooseKind.ScratchedTooth, LooseKind.GlassTear,
        LooseKind.ShoreStone, LooseKind.KnottedWay, LooseKind.Parcel, LooseKind.Resin, LooseKind.WarningStick, LooseKind.Basket, LooseKind.BlueKite, LooseKind.Cloth,
    };

    static void Say(string line)
    {
        Console.Error.WriteLine(line);
        if (Environment.GetEnvironmentVariable("BENCH_LIES") is { } file) System.IO.File.AppendAllText(file, line + "\n");
    }

    static float N(string s) => float.Parse(s, CultureInfo.InvariantCulture);

    public static List<(ShelfRest rest, float mark)> Rests()
    {
        var all = new List<(ShelfRest rest, float mark)>();
        void Put(LooseKind kind, float x, float y, float yaw, int look)
        {
            var eye = new Vector3(x * 0.7f, 1.6f, 1.9f);
            if (WallRests.Goes(kind, eye, (new Vector3(x, y, WallRests.Deep * 0.5f) - eye).normalized, yaw, 3.6f, all.ConvertAll(a => a.rest)) is { } rest) all.Add((rest, HomeFinds.MarkOf(look)));
        }
        if (int.TryParse(Asked, out int many))
        {
            for (int k = 0; k < 900 && all.Count < many; k++)
            {
                float U(int salt) => Seeded.Unit(61, k, salt);
                Put(some[k % some.Length], Mathf.Lerp(-1.7f, 1.7f, U(1)), Mathf.Lerp(0.5f, 1.45f, U(2)), 120f + 120f * U(3), all.Count % HomeFinds.Stones);
            }
            return all;
        }
        if (Asked == "bare") return all;
        foreach (string word in Asked.Split('+'))
        {
            var w = word.Split(':');
            var on = w[1].Split('/');
            Put(Enum.Parse<LooseKind>(w[0]), N(on[0]), N(on[1]), w.Length > 2 ? N(w[2]) : 180f, w.Length > 3 ? int.Parse(w[3]) : 0);
        }
        return all;
    }

    static readonly ShelfRules rules = new();
    static readonly List<(ShelfRules.Thing thing, float mark)> hung = new(), lying = new();
    static readonly float hour = Environment.GetEnvironmentVariable("BENCH_WALL_HOUR") is { } said ? N(said) : float.NaN, days = Environment.GetEnvironmentVariable("BENCH_WALL_DAYS") is { } long_ ? N(long_) : 0f;
    static ShelfAtHome.Place wall;
    static bool stands;
    static float clock;

    public static readonly int FolkDay = Environment.GetEnvironmentVariable("BENCH_WALL_DAY") is { } day ? int.Parse(day) : 3;

    static ShelfRules.Thing Thing(int id, ShelfRest rest) => new() { id = id, kind = rest.kind, rest = rest, from = new TakenUpAt { number = id, land = "mangrove", at = new Vector2(9000f, 0f), day = 1, who = "me" } };

    static void Hangs()
    {
        hung.Clear();
        foreach (var (rest, mark) in Rests()) hung.Add((Thing(100 + hung.Count, rest), mark));
        if (hung.Count > 0) rules.book.Begins(0, 0f);
        ShelfKept.Now.book = () => rules.book;
        ShelfKept.Now.asks = Asks;
    }

    static ShelfKept.Asked? Asks(int who, Vector3 at, bool atTheWall)
    {
        if (rules.book.HeldBy(who, clock) is { } h)
        {
            var (to, much) = ShelfReach.Hand(h, clock);
            return new ShelfKept.Asked { reaches = to, much = much, looks = much > 0f ? to : null, hops = h.worn ? ShelfReach.Hop(h, clock) : 0f, empty = ShelfReach.Free(h, clock) };
        }
        if (!atTheWall) return null;
        var asked = new ShelfKept.Asked { empty = true };
        foreach (var o in rules.book.held)
            if ((o.goesAt - at).magnitude < 2.4f) asked.looks = o.at;
        return asked;
    }

    static void Does(ShelfRules.Deed deed)
    {
        foreach (var list in new[] { hung, lying })
            for (int k = 0; k < list.Count; k++)
            {
                if (list[k].thing.id != deed.id) continue;
                var (thing, mark) = list[k];
                list.RemoveAt(k);
                bool on = deed.slot == WallRests.Slot;
                thing.rest = on ? new ShelfRest(thing.kind, wall.Own(deed.at), Quaternion.Inverse(wall.Turn) * deed.turn) : new ShelfRest(thing.kind, deed.at, deed.turn);
                (on ? hung : lying).Add((thing, mark));
                return;
            }
    }

    static void Live(Func<LiveVillage> lays, float from, Action<LiveVillage, float> also)
    {
        if (float.IsNaN(hour)) return;
        var alive = lays();
        int stamp = rules.book.Stamp;
        float to = alive.SecondsAt(hour);
        for (clock = alive.SecondsAt(from); clock < to; clock += 0.25f)
        {
            foreach (var deed in rules.Step(alive, stands ? wall : null, clock, clock, stands ? hung.ConvertAll(h => h.thing) : new List<ShelfRules.Thing>(), id => lying.Exists(l => l.thing.id == id) ? lying.Find(l => l.thing.id == id).thing : null).ToList()) Does(deed);
            also?.Invoke(alive, clock);
            if (rules.book.Stamp == stamp) continue;
            stamp = rules.book.Stamp;
            alive = lays();
        }
        clock = to;
        last = alive;
        foreach (var h in rules.book.held) Say($"{alive.life.people[h.who].name} has thing {h.thing}, {clock - h.from:0.0} s of {h.to - h.from:0.0}, at {alive.life.Now(alive.life.people[h.who], clock).at}");
        foreach (var p in alive.life.people)
            foreach (var s in p.stays)
                if ((ShelfVisits.Is(s, ShelfVisits.At) || ShelfVisits.Is(s, ShelfVisits.Picks)) && Environment.GetEnvironmentVariable("BENCH_LIES") != null) Say(string.Format(CultureInfo.InvariantCulture, "{0} {1} from {2:0.000} o'clock for {3:0.0} s, at {4}", p.name, s.post.place, alive.HourAt(s.from), s.to - s.from, s.post.at));
    }

    static LiveVillage last;

    static IEnumerable<KitMesh.Skin> InTheHands()
    {
        if (last == null) yield break;
        foreach (var h in rules.book.held)
        {
            if (!h.At(clock)) continue;
            var p = last.life.people[h.who];
            var n = ShelfVisits.Reaches(h.who, last.life.Now(p, clock));
            var pose = new PersonActing(FolkLaid.Moves()).Lay(new PersonPose(p.frame), n.act, n.actTime, n.seat);
            if (n.reached > 0f) PersonReach.Lay(pose, Quaternion.Inverse(n.Turned) * (n.reaches - n.at), n.reached);
            var (at, turn) = ShelfReach.Thing(h, clock, n.at + n.Turned * pose.PalmAt(1), n.at + Vector3.up * (p.frame.height * 0.96f), n.turn);
            float mark = hung.Concat(lying).First(x => x.thing.id == h.thing).mark;
            var kind = hung.Concat(lying).First(x => x.thing.id == h.thing).thing.kind;
            foreach (var skin in Skins(ShelfThings.Of(new[] { (new ShelfRest(kind, at, turn), mark) }), v => v, v => v)) yield return skin;
        }
    }

    static IEnumerable<KitMesh.Skin> Skins(ShelfThings.Laid laid, Func<Vector3, Vector3> world, Func<Vector3, Vector3> way)
    {
        foreach (var (paint, parts) in laid.parts)
            foreach (var (key, piece) in PartsMesh.Build(parts))
            {
                var s = new KitMesh.Skin(paint == "" ? LookOf(key.look) : paint);
                s.vertices.AddRange(piece.vertices.Select(world));
                s.normals.AddRange(piece.normals.Select(way));
                s.triangles.AddRange(piece.triangles);
                yield return s;
            }
        foreach (var k in laid.found.skins.Where(k => k.Triangles > 0))
        {
            var s = new KitMesh.Skin(k.look, k.part, k.cell) { grain = k.grain };
            s.Lay(k, world, way);
            yield return s;
        }
    }

    static KitRecipe Flame(Vector3 head)
    {
        var r = KitRecipe.Made("plain", "a torch's flame", 0f, 0f);
        r.Begin(KitPart.Tub, CityLooks.HomeFire);
        var g = new Grown(r);
        for (int k = 0; k < 5; k++)
        {
            var aside = Quaternion.Euler(0f, 72f * k, 0f) * Vector3.forward * 0.026f;
            float high = 0.2f + 0.05f * (k % 3);
            g.Tube(new[] { head + aside, head + aside * 1.5f + Vector3.up * (high * 0.45f), head + aside * 0.4f + Vector3.up * high }, t => 0.042f * Mathf.Pow(1f - t, 0.7f) + 0.002f, 6, (_, _) => CityLooks.HomeFire);
        }
        r.Glow(SolidShape.Round, CityLooks.HomeFlameHigh, head + Vector3.up * 0.12f, Vector3.one * 1.25f, Quaternion.identity);
        return r;
    }

    static void Told() => Say(string.Format(CultureInfo.InvariantCulture, "the crew's wall: at {0:0.00},{1:0.00},{2:0.00} turned {3:0}; four metres before its middle {4}", wall.foot.x, wall.foot.y, wall.foot.z, wall.turn, wall.World(new Vector3(0f, 1.6f, 4f))));

    public static void Builds(MadePlace place)
    {
        if (place.key == HomeVillageAfter.Key) Broken(place);
        else if (place.key == HomeVillageMade.Key) AtHome(place);
    }

    static void AtHome(MadePlace place)
    {
        wall = ShelfVisits.PlaceOf(HomeVillageMade.Plan).Value;
        stands = true;
        Hangs();
        HomeIslandGround.Made.alsoBare = p => ShelfWear.At(wall, p, days);
        place.Plan.pieces.Add((ShelfAtHome.Of(HomeVillageMade.Plan, wall), wall.foot, wall.turn));
        foreach (var (rest, _) in Rests().Where(r => r.rest.kind == LooseKind.Torch)) place.Plan.pieces.Add((Flame(Torches.HeadOf(rest.at, rest.turn)), wall.foot, wall.turn));
        Told();
        Live(() => HomeVillageAlive.Of(HomeVillageMade.Plan, HomeVillageAlive.Crowd(TalkTowns.Home(HomeVillageMade.Plan, null), HomeVillageMade.Plan), FolkLaid.Rows, FolkLaid.Frames, FolkDay), hour - 0.6f, null);
    }

    static void Broken(MadePlace place)
    {
        var after = HomeVillageAfter.Morning;
        var plan = HomeVillageMade.Plan;
        wall = ShelfVisits.PlaceOf(plan).Value;
        Hangs();
        HomeIslandGround.Made.alsoBare = p => ShelfWear.At(wall, p, days);
        var storm = new ShelfStorm(plan, after, wall);
        rules.book.down = true;
        foreach (var f in storm.Falls(hung.ConvertAll(h => (h.thing.id, h.thing.kind))))
        {
            var (thing, mark) = hung.Find(h => h.thing.id == f.id);
            thing.rest = new ShelfRest(thing.kind, f.at, f.turn);
            lying.Add((thing, mark));
            Say($"{thing.kind} {f.fell} at {f.at.x:0.00},{f.at.y:0.00},{f.at.z:0.00}");
        }
        hung.Clear();
        place.Plan.pieces.Add((storm.Wreck(), wall.foot, wall.turn));
        place.Plan.pieces.Add(storm.Limb());
        Told();
        Say($"the limb's foot {storm.limbFoot}, its way {storm.limbWay}, its fork at {storm.Limb().corner}");
        var foot = new Vector2(wall.foot.x, wall.foot.z);
        var mat = ShelfKeeps.AtHome(plan, p => after.Walkable(p, 0.25f), foot);
        Live(() => FolkLaid.TheMorning(hour), 6.9f, (alive, t) => rules.Saves(alive, t, Of(lying, mat, false), Of(lying, mat, true), mat.spots, foot));
        if (Of(lying, mat, true).Count > 0) place.Plan.pieces.Add((ShelfKeeps.Of(mat, plan.Ground), mat.at, mat.turn));
        Say($"the mat at {mat.at}, turned {mat.turn:0}");
    }

    static List<ShelfRules.Thing> Of(List<(ShelfRules.Thing thing, float mark)> all, ShelfKeeps.Mat mat, bool on) => all.Where(l => (l.thing.rest.at - mat.at).magnitude < 1.2f == on).Select(l => l.thing).ToList();

    public static void Treads(NewHomeLaid home) => home.alsoWorn = (p, rising) => ShelfKeeps.WornFor(rising) is > 0f and var worn && ShelfKeeps.OfTheNew(home.Plan) is { } at ? ShelfWear.At(at, p, worn) : 0f;

    public static void Builds(NewVillageScene village)
    {
        var home = village.laid.Plan;
        var plan = home.village;
        Vector2 shift = village.shift;
        Hangs();
        foreach (var (thing, mark) in hung) lying.Add((thing, mark));
        hung.Clear();
        var mat = ShelfKeeps.AtTheCamp(home, shift);
        for (int k = 0; k < Mathf.Min(lying.Count, ShelfKeeps.Places); k++)
        {
            var thing = lying[k].thing;
            var (at, turn) = ShelfRules.KeptBy(mat.spots[k], thing.kind);
            thing.rest = new ShelfRest(thing.kind, at, turn);
            lying[k] = (thing, lying[k].mark);
        }
        int step = ShelfKeeps.StepOf(village.rising);
        var own = ShelfKeeps.OfTheNew(home).Value;
        wall = ShelfKeeps.InTheWorld(own, shift);
        stands = step == ShelfKeeps.Whole;
        if (step > 0) village.Pieces.Add((ShelfAtHome.Of(plan, own, step), wall.foot, wall.turn));
        Told();
        Say($"the new wall at step {step}; the mat at the camp {mat.at}, turned {mat.turn:0}");
        var foot = new Vector2(wall.foot.x, wall.foot.z);
        if (stands && days >= 1f)
            foreach (var (thing, mark) in lying.ToList())
            {
                if (ShelfRules.AgainAt(NewHomeLaid.Seed, thing, hung.ConvertAll(h => h.thing)) is not { } rest) continue;
                lying.RemoveAll(l => l.thing.id == thing.id);
                hung.Add((Thing(thing.id, rest), mark));
            }
        else village.Pieces.Add((ShelfKeeps.Of(mat, p => plan.Ground(p - shift)), mat.at, mat.turn));
        Live(() => FolkLaid.AtTheNew(village), 6.4f, (alive, t) =>
        {
            if (stands) rules.HangsAgain(alive, wall, t, lying.ConvertAll(l => l.thing), hung.ConvertAll(h => h.thing));
        });
    }

    static string LookOf(KitLook look) => look switch { KitLook.Fish => CityLooks.FishSkin, KitLook.Flax => CityLooks.FlaxLeaf, KitLook.Resin => CityLooks.ResinLump, KitLook.Shell => CityLooks.ShellOld, _ => "kit." + look.ToString().ToLowerInvariant() };

    public static IEnumerable<KitMesh.Skin> Things()
    {
        foreach (var skin in InTheHands()) yield return skin;
        bool Free((ShelfRules.Thing thing, float mark) x) => last == null || rules.book.HeldOf(x.thing.id) is not { } h || !h.At(clock);
        var rests = hung.Where(Free).Select(h => (rest: h.thing.rest, h.mark)).ToList();
        var laid = ShelfThings.Of(rests);
        Say($"on the wall: {rests.Count} things, {laid.things} drawn together in {laid.Draws} draws: {string.Join(", ", rests.GroupBy(r => r.rest.kind).Select(g => $"{g.Count()} {g.Key}"))}");
        foreach (var skin in Skins(laid, wall.World, n => wall.Turn * n)) yield return skin;
        foreach (var skin in Skins(ShelfThings.Of(lying.Where(Free).Select(h => (h.thing.rest, h.mark)).ToList()), v => v, n => n)) yield return skin;
        foreach (var (rest, _) in rests.Where(r => r.rest.kind == LooseKind.Torch))
        {
            var stick = KitRecipe.Made("plain", "torch", 0f, 0f);
            stick.Begin(KitPart.Post, CityLooks.Drift);
            Vector3 foot = rest.at - rest.turn * Vector3.forward * (Torches.Length * 0.5f), head = Torches.HeadOf(rest.at, rest.turn);
            HomeParts.Bar(stick, CityLooks.Pole, foot, head, Torches.Thick);
            HomeParts.Bar(stick, CityLooks.DarkWood, head - rest.turn * Vector3.forward * Torches.HeadLong * 0.5f, head + rest.turn * Vector3.forward * Torches.HeadLong * 0.4f, Torches.HeadThick);
            foreach (var k in KitMesh.Of(stick).skins.Where(k => k.Triangles > 0))
            {
                var s = new KitMesh.Skin(k.look, k.part, k.cell) { grain = k.grain };
                s.Lay(k, wall.World, n => wall.Turn * n);
                yield return s;
            }
            var h = wall.World(head);
            Say(string.Format(CultureInfo.InvariantCulture, "a torch burns at {0:0.00},{1:0.00},{2:0.00}", h.x, h.y, h.z));
        }
    }
}
