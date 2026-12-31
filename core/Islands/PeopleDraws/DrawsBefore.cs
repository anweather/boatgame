// How the people were drawn before they were put together (#607), for the counting alone: a draw an outfit, a figure and a form, one a kind of thing held, one a supper, each boxed by all it shows and thrown whole into every square of the sun's shadow that box reaches. Kinds are named by what makes them a draw of their own.
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class DrawsBefore
{
    readonly Dictionary<(string kind, object what, bool seen, bool casts), (Vector3 lo, Vector3 hi, long triangles)> batches = new();

    public void Add(string kind, object what, Vector3 at, float half, int triangles, bool seen, bool casts)
    {
        var key = (kind, what, seen, casts);
        Vector3 lo = at - Vector3.one * half, hi = at + Vector3.one * half;
        batches[key] = batches.TryGetValue(key, out var b) ? (Vector3.Min(b.lo, lo), Vector3.Max(b.hi, hi), b.triangles + triangles) : (lo, hi, triangles);
    }

    public void Tell()
    {
        foreach (var (key, b) in batches) DrawsByKind.Tell(key.kind, b.lo, b.hi, key.seen, key.casts, b.triangles);
    }

    readonly Dictionary<int, CloakBake> cloaks = new();

    int Sheet(PeoplePlace p, int build, FolkLevel level)
    {
        if (!cloaks.TryGetValue(build, out var b)) cloaks[build] = b = new CloakBake(p.wardrobe.builds[build], p.wardrobe.moves);
        return (level == FolkLevel.Near ? b.near : b.middle).triangles;
    }

    static float Half(HeldShape s) => s.points.Max(p => p.magnitude);

    public void Dressed(PeoplePlace p, CityPacked packed)
    {
        int near = 0;
        foreach (var f in p.now)
        {
            float metres = (f.now.at - p.eye).magnitude;
            if (metres > SmallLevels.PeopleShownTo) continue;
            var o = packed.outfits[f.build];
            var level = CityFolk.LevelOf(metres, near, null);
            if (level == FolkLevel.Near) near++;
            var drawn = f.Drawn(level, o.build);
            var at = f.now.at + Vector3.up * f.size;
            bool clothed = f.cloaked && level is FolkLevel.Near or FolkLevel.Middle;
            int part = clothed && f.donned >= 1f ? f.hooded ? 0 : 1 : -1, triangles = part < 0 ? o.meshes[(int)drawn].Triangles : o.under[(int)drawn][part].Length / 3;
            Add(level == FolkLevel.Near ? "people near" : level == FolkLevel.Far ? "people far" : level == FolkLevel.Middle ? "people middle" : "people less", (f.build, drawn, part), at, 1.5f * f.size, triangles, true, level is not (FolkLevel.Near or FolkLevel.Far));
            if (level == FolkLevel.Near) Add("the nearest's shade", (f.build, FolkLevel.Middle), at, 1.5f * f.size, o.meshes[(int)FolkLevel.Middle].Triangles, false, true);
            if (clothed) Add("cloaks", (f.build, level), at, 1.5f * f.size, Sheet(p, f.build, level), true, true);
            if (metres > CityFolkLaid.ThingsTo) continue;
            if (f.stand != WorkStand.None) Add("worked at", f.stand, f.now.at, Half(WorkStands.Shape(f.stand, p.wardrobe.cloaks)), WorkStands.Shape(f.stand, p.wardrobe.cloaks).Triangles, true, true);
            for (int other = 0; other < 2; other++)
            {
                if (f.now.share < 0.5f || !o.things.Has(f.now.act, other)) continue;
                var thing = ThingsBaked.Thing(f.now.act, other);
                bool afar = level == FolkLevel.Less;
                var shape = afar ? ThingsInTown.Far(thing) : PersonThings.Of(thing);
                Add("held", (thing, afar), at, 1f, shape.Triangles, true, false);
            }
        }
        for (int k = 0; k < p.suppers.Count; k++) Add("supper", k, p.laidAt[k].at, Half(p.suppers[k]), p.suppers[k].Triangles, true, true);
    }

    public void Living(PeoplePlace p, IReadOnlyDictionary<string, CrowdPacked> packed, bool clothes)
    {
        foreach (var (i, level, metres) in Levels(p))
        {
            var n = p.living[i];
            var model = p.alive.life.people[i].row.model;
            var b = packed[model];
            var at = n.at + Vector3.up;
            bool shades = !n.Abed && metres < CrowdCost.Shades;
            if (level == CrowdLevel.Whole)
            {
                Whole(p, i, true);
                if (!n.Abed) Add("the nearest's shade", model, at, 1.5f, b.mesh.Triangles, false, true);
            }
            else if (clothes && (level == CrowdLevel.Plain || metres > CrowdCost.Baked)) Add("people far", model, at, 1.5f, b.lighter[1].mesh.Triangles, true, false);
            else if (level == CrowdLevel.Plain)
                for (int part = 0; part < CrowdCost.PlainDraws; part++) Add("people far", part, at, 1.5f, CrowdCost.PlainTriangles / CrowdCost.PlainDraws, true, false);
            else if (clothes && metres >= CityFolk.MiddleTo * (1f + CityFolk.Slack)) Add("people less", (model, shades), at, 1.5f, b.lighter[0].mesh.Triangles, true, shades);
            else Add("people middle", (model, shades), at, 1.5f, b.mesh.Triangles, true, shades);
            if (metres > 25f) continue;
            foreach (var t in new[] { n.act.thing, n.act.other })
                if (t != PersonThing.None && t != PersonThing.Net) Add("held", t, at, 1f, PersonThings.Of(t).Triangles, true, false);
        }
    }

    public void Whole(PeoplePlace p, int i, bool apart)
    {
        var n = p.living[i];
        var whole = new PersonWhole(p.files.Whole(p.alive.life.people[i].row.model));
        for (int k = 0; k < whole.parts.Length; k++)
        {
            if (k == (int)PersonWhole.Piece.Hat && !p.hat(i)) continue;
            int triangles = whole.parts[k].triangles.Length / 3;
            if (triangles > 0) Add("whole bodies", (i, apart ? k : 0), n.at + Vector3.up, 1.2f, triangles, true, false);
        }
    }

    public static IEnumerable<(int who, CrowdLevel level, float metres)> Levels(PeoplePlace p)
    {
        var some = Enumerable.Range(0, p.living.Count).Where(i => p.living[i].seen && (p.living[i].at - p.eye).magnitude <= CrowdCost.Shown).ToList();
        var metres = some.ConvertAll(i => p.living[i].Abed ? CrowdCost.Abed((p.living[i].at - p.eye).magnitude) : (p.living[i].at - p.eye).magnitude);
        var levels = CrowdCost.Levels(metres);
        for (int k = 0; k < some.Count; k++)
            if (levels[k] != CrowdLevel.None) yield return (some[k], levels[k], metres[k]);
    }
}
