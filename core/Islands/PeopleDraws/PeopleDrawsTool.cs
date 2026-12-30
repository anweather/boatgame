// The island tool's `people-draws [supper rain eaves castle city home]` (#607): what one frame draws of people and what they hold at six places, by kind, in the picture and in the sun's shadow, each pass as the pipeline draws it (DrawsByKind, SeenFrame): before they were put together, and now by the game's own sums (CityFolkLaid, VillageCrowdLaid).
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[PlaceTool("people-draws")]
public static class PeopleDrawsTool
{
    public static readonly string[] Places = { "supper", "rain", "eaves", "castle", "city", "home" };

    public static int Run(string[] args)
    {
        foreach (string key in args.Length > 1 ? args.Skip(1).ToArray() : Places)
        {
            var clock = System.Diagnostics.Stopwatch.StartNew();
            var p = PeoplePlace.Of(key);
            var lines = new List<string>();
            if (p.wardrobe != null) Dressed(p, lines);
            else Living(p, lines);
            Console.WriteLine($"== {key}: {p.says}, eye {p.eye.x:0.0},{p.eye.y:0.0},{p.eye.z:0.0} looking {p.ahead.x:0.0},{p.ahead.y:0.0},{p.ahead.z:0.0}; made in {clock.Elapsed.TotalSeconds:0} s");
            foreach (string line in lines) Console.WriteLine("  " + line);
        }
        return 0;
    }

    static string Counted(string what, PeoplePlace p, Action tell)
    {
        DrawsByKind.Listen(p.Frame);
        tell();
        DrawsByKind.Stop();
        var all = DrawsByKind.Rows.Values;
        return FormattableString.Invariant($"{what}: {DrawsByKind.Draws} draws ({all.Sum(r => r.picture)} picture, {all.Sum(r => r.shade)} shade), {all.Sum(r => r.things)} things handed over, {all.Sum(r => r.triangles) / 1000f:0.0}k triangles; ") + string.Join("; ", DrawsByKind.Rows.OrderByDescending(r => r.Value.Draws).Select(r => FormattableString.Invariant($"{r.Key} {r.Value.things}: {r.Value.picture}+{r.Value.shade}, {r.Value.triangles / 1000f:0.0}k")));
    }

    static void Told(string kind, CrowdTogether crowd)
    {
        foreach (CrowdSet set in Enum.GetValues(typeof(CrowdSet)))
        {
            var (_, count) = crowd.Drawn(set);
            var (lo, hi) = crowd.Bounds(set);
            bool shade = (int)set >= CrowdTogether.FirstShade;
            if (count > 0) DrawsByKind.Tell(kind, lo, hi, !shade, shade, count / 3);
            if (count > 0 && Environment.GetEnvironmentVariable("EACH") != null) Console.WriteLine($"    {kind} {set}: {count / 3} triangles, pictured {DrawsByKind.Frame.Pictures(lo, hi)}, in {DrawsByKind.Frame.Shades(lo, hi)} squares");
        }
    }

    static void Told(string kind, HeldTogether things)
    {
        if (things.Count > things.Unseen) DrawsByKind.Tell(kind, things.Bounds.lo, things.Bounds.hi, true, false, (things.Count - things.Unseen) / 3);
        if (things.Casting > 0) DrawsByKind.Tell(kind, things.CastBounds.lo, things.CastBounds.hi, false, true, things.Casting / 3);
    }

    static void Dressed(PeoplePlace p, List<string> lines)
    {
        var packed = new CityPacked(p.wardrobe, p.towns);
        var before = new DrawsBefore();
        before.Dressed(p, packed);
        lines.Add(p.now.Count + " people; " + string.Join(", ", p.now.GroupBy(f => p.wardrobe.builds[f.build].outfit).Select(g => $"{g.Count()} {g.Key}")));
        lines.Add(Counted("before", p, before.Tell));
        var laid = Laid(p, packed, p.Sight);
        lines.Add(Counted("now", p, () =>
        {
            Told("people", laid.people);
            Told("the nearest", laid.nearest);
            Told("cloaks", laid.cloaks);
            Told("held and laid", laid.things);
        }));
    }

    public static CityFolkLaid Laid(PeoplePlace p, CityPacked packed, CrowdSight sight, CloakBake[] drapes = null)
    {
        var laid = new CityFolkLaid(packed);
        for (int k = 0; k < packed.outfits.Length; k++) laid.Ready(k);
        foreach (int k in p.now.Where(f => f.cloaked).Select(f => f.build).Distinct())
        {
            var bake = new CloakBake(packed.outfits[k].build, p.wardrobe.moves);
            foreach (var f in p.now.Where(f => f.build == k && f.cloaked))
                foreach (var act in new[] { f.now.act, f.now.was })
                    if (act != null && CloakBake.Wears(act)) bake.Add(act);
            bake.Flat();
            laid.Draped(k, bake);
            if (drapes != null) drapes[k] = bake;
        }
        laid.Begin(400.0, p.eye, true, sight);
        foreach (var f in p.now)
        {
            float metres = (f.now.at - p.eye).magnitude;
            if (metres <= SmallLevels.PeopleShownTo) laid.Put(f, metres <= CityFolk.LessTo ? CityFolkLaid.Bands : 0, metres <= CityFolk.LessTo ? 0 : CityFolkLaid.Bands, metres);
        }
        for (int k = 0; k < p.suppers.Count; k++) laid.Lies(p.suppers[k], p.laidAt[k].at, Quaternion.Euler(0f, p.laidAt[k].turn, 0f), true);
        laid.End();
        return laid;
    }

    static void Living(PeoplePlace p, List<string> lines)
    {
        var people = p.alive.life.people;
        var packed = CrowdPacked.All(p.files.far, p.files.rows, people.ConvertAll(o => o.row), p.wet, p.files.lighter);
        var levels = DrawsBefore.Levels(p).ToList();
        lines.Add($"{people.Count} people, {p.living.Count(n => n.seen)} out, {levels.Count} shown; " + string.Join(", ", levels.GroupBy(l => l.level).Select(g => $"{g.Count()} {g.Key}")));
        foreach (bool clothes in new[] { false, true })
        {
            var before = new DrawsBefore();
            before.Living(p, packed, clothes);
            lines.Add(Counted(clothes ? "before" : "without -city-clothes", p, before.Tell));
        }
        var bakes = new Dictionary<string, CrowdBake>();
        foreach (string model in packed.Keys) bakes[model] = new CrowdBake(p.frames[model], new PersonActing(p.files.moves), p.acts);
        var laid = new VillageCrowdLaid(packed, bakes, people, p.wet);
        foreach (string name in laid.names) laid.Ready(name);
        laid.Begin(p.eye, p.Sight);
        var whole = new DrawsBefore();
        var acting = new PersonActing(p.files.moves);
        foreach (var (i, level, metres) in levels)
        {
            var n = p.living[i];
            if (level == CrowdLevel.Whole)
            {
                whole.Whole(p, i, false);
                if (!n.Abed) laid.Shadow(i, n, p.hat(i));
            }
            else if (level == CrowdLevel.Plain) laid.Afar(i, n);
            else laid.Person(i, n, p.hat(i), !n.Abed && metres < CrowdCost.Shades, metres);
            if (metres <= 25f && (n.act.thing != PersonThing.None || n.act.other != PersonThing.None)) laid.Things(n, acting.Lay(new PersonPose(p.frames[people[i].row.model]), n.act, n.actTime, n.seat));
        }
        laid.End();
        lines.Add(Counted("now", p, () =>
        {
            Told("people", laid.crowd);
            Told("held", laid.things);
            whole.Tell();
        }));
    }
}
