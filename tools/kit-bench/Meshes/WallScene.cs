// The crew's wall in the home village as the bench draws it (-our-shelf; ShelfAtHome, ShelfThings): BENCH_WALL is `bare`, or a number of things put there by the game's own rule by hands that look here and there, or a list of kinds joined by +, each with where it is looked at (`Hat:0.4/1.9:170`, x and height in the wall's own frame and the way its putter faces; `ShoreStone:...:2` the second look of stone); a torch burns. It says where the wall is and what lies on it.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;

public static class WallScene
{
    public static readonly string Asked = Environment.GetEnvironmentVariable("BENCH_WALL");

    static readonly LooseKind[] some =
    {
        LooseKind.ShoreStone, LooseKind.CarvedTern, LooseKind.Hat, LooseKind.ShellString, LooseKind.Coconut, LooseKind.BrokenMast, LooseKind.ShoreStone, LooseKind.NameBoard, LooseKind.SaltCake, LooseKind.RopeFid, LooseKind.CountCord, LooseKind.MarkedBark,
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

    public static ShelfAtHome.Place Place => ShelfVisits.PlaceOf(HomeVillageMade.Plan).Value;

    const int FolkDay = 3;
    static readonly float clock = Environment.GetEnvironmentVariable("BENCH_WALL_HOUR") is { } said ? N(said) : float.NaN;

    static IEnumerable<KitMesh.Skin> InAHand(List<(ShelfRest rest, float mark)> rests)
    {
        if (float.IsNaN(clock)) yield break;
        var plan = HomeVillageMade.Plan;
        var alive = HomeVillageAlive.Of(plan, HomeVillageAlive.Crowd(TalkTowns.Home(plan, null), plan), FolkLaid.Rows, FolkLaid.Frames, FolkDay);
        float t = clock * alive.secondsAnHour;
        foreach (var p in alive.life.people)
        {
            if (p.StayAt(t) is not { } s || !ShelfVisits.Is(s, ShelfVisits.InHand)) continue;
            bool child = HomeCast.All[p.index].mother >= 0;
            int k = rests.FindIndex(r => (r.rest.kind == LooseKind.Hat) == child && WallRests.WayOf(r.rest.kind) is ShelfWay.Lies or ShelfWay.Stands or ShelfWay.Hangs && (child || Mathf.Abs(r.rest.at.x - Place.Own(s.post.at).x) < 0.9f));
            if (k < 0) continue;
            var n = alive.life.Now(p, t);
            var pose = new PersonActing(FolkLaid.Moves()).Lay(new PersonPose(p.frame), n.act, n.actTime, n.seat);
            var turn = Quaternion.Euler(0f, n.turn, 0f);
            var at = child ? n.at + Vector3.up * (p.frame.height * 0.96f + 0.02f) : n.at + turn * pose.PalmAt(1) + Vector3.up * 0.05f;
            var by = child ? turn * Quaternion.Euler(9f, 0f, 5f) : turn * Quaternion.Euler(-20f, 60f, 0f);
            Say($"{p.name} {(child ? "wears" : "holds")} {rests[k].rest.kind} at {at.x:0.00},{at.y:0.00},{at.z:0.00}");
            var held = rests[k];
            rests.RemoveAt(k);
            foreach (var skin in Skins(ShelfThings.Of(new[] { (new ShelfRest(held.rest.kind, at, by), held.mark) }), v => v, v => v)) yield return skin;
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

    public static void Builds(MadePlace place)
    {
        var book = new ShelfBook();
        if (Asked != "bare") book.Begins(0, 0f);
        ShelfKept.Now.book = () => book;
        var at = Place;
        place.Plan.pieces.Add((ShelfAtHome.Of(HomeVillageMade.Plan, at), at.foot, at.turn));
        foreach (var (rest, _) in Rests().Where(r => r.rest.kind == LooseKind.Torch)) place.Plan.pieces.Add((Flame(Torches.HeadOf(rest.at, rest.turn)), at.foot, at.turn));
        var before = at.World(new Vector3(0f, 1.6f, 4f));
        Say(string.Format(CultureInfo.InvariantCulture, "the crew's wall: at {0:0.00},{1:0.00},{2:0.00} turned {3:0}; four metres before its middle {4:0.00},{5:0.00}", at.foot.x, at.foot.y, at.foot.z, at.turn, before.x, before.z));
    }

    static string LookOf(KitLook look) => look switch { KitLook.Fish => CityLooks.FishSkin, KitLook.Flax => CityLooks.FlaxLeaf, KitLook.Resin => CityLooks.ResinLump, KitLook.Shell => CityLooks.ShellOld, _ => "kit." + look.ToString().ToLowerInvariant() };

    public static IEnumerable<KitMesh.Skin> Things()
    {
        var at = Place;
        var rests = Rests();
        var hands = InAHand(rests).ToList();
        foreach (var skin in hands) yield return skin;
        var laid = ShelfThings.Of(rests);
        Say($"on the wall: {rests.Count} things, {laid.things} drawn together in {laid.Draws} draws: {string.Join(", ", rests.GroupBy(r => r.rest.kind).Select(g => $"{g.Count()} {g.Key}"))}");
        foreach (var skin in Skins(laid, at.World, n => at.Turn * n)) yield return skin;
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
                s.Lay(k, at.World, n => at.Turn * n);
                yield return s;
            }
            var h = at.World(head);
            Say(string.Format(CultureInfo.InvariantCulture, "a torch burns at {0:0.00},{1:0.00},{2:0.00}", h.x, h.y, h.z));
        }
    }
}
