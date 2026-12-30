// What the new order costs: how many things it lays in a whole world and of which, how many lie within drawing range of a boat on home's ways and at worst anywhere, and how much each thing's shape draws.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class SeaCost
{
    public static void Print()
    {
        for (int world = 1; world <= 3; world++)
        {
            var isles = new KnownIsles(world, PaceSettings.Default);
            var (_, sites) = Passage.WorldOf(world);
            var laid = SeaLaid.Of(isles, sites.lanes, WindBelts.For(world, PaceSettings.Default), _ => float.PositiveInfinity);
            var home = IslandPlan.Home(world).DockHead;
            var near = new List<SeaOnTheWay.Laid>();
            var counts = laid.all.Select(l =>
            {
                laid.Near(l.at, Drawn, near);
                return (many: near.Count, l.at);
            }).ToList();
            var fullest = counts.OrderByDescending(c => c.many).First().at;
            laid.Near(fullest, Drawn, near);
            var (drawsWere, trisWere) = Before(near, fullest);
            var (draws, tris) = After(world, near, fullest);
            Console.WriteLine($"world {world}, the fullest place, {near.Count} things: before {drawsWere} draws, {trisWere} triangles; after {draws} draws, {tris} triangles");
            var about = counts.Where(c => World.Distance(c.at, home) < 9000f).ToList();
            Console.WriteLine($"world {world}: {isles.isles.Count} islands, {laid.all.Count} things ({string.Join(", ", laid.all.GroupBy(l => l.what).Select(g => $"{g.Count()} {g.Key}"))}); within 9 km of home {about.Count}; about one of them within {Drawn:0} m: middle {about.OrderBy(c => c.many).ElementAt(about.Count / 2).many}, most {about.Max(c => c.many)}, anywhere {counts.Max(c => c.many)}");
        }
        foreach (var (name, made) in new[] { ("before, a rock", HalfWayShapes.Rock(7)), ("before, a seal", HalfWayShapes.Seal(7, 0.1f)), ("before, a wreck", HalfWayShapes.Wreck(7)) })
        {
            var mesh = KitMesh.Of(made);
            Console.WriteLine($"{name}: {mesh.skins.Count} draws, {mesh.skins.Sum(s => s.Triangles)} triangles");
        }
        foreach (SeaRockForm form in Enum.GetValues(typeof(SeaRockForm)))
        {
            var rock = new SeaRockMade(form, SeaStone.RedStone, 8);
            var sheet = SeaRockFoam.Sheet(rock.foot);
            Console.WriteLine($"{form}: {rock.top:0.0} m high, triangles near {rock.levels[0].tris.Length / 3}, from {SeaRockMade.From(1, rock.top):0} m {rock.levels[1].tris.Length / 3}, from {SeaRockMade.From(2, rock.top):0} m {rock.levels[2].tris.Length / 3}, white water {sheet.tris.Length / 3}; {rock.levels.Sum(l => l.corners.Length * 20 + l.tris.Length * 2) / 1024} KB");
        }
        foreach (var (name, part) in new[] { ("a seal", SeaThings.Seal(7, false)), ("a mast", SeaThings.Mast(7)), ("a fisher", SeaThings.Fisher(7)) }) Console.WriteLine($"{name}: 1 draw, {part.tris.Length / 3} triangles");
    }

    static (int draws, int tris) Before(List<SeaOnTheWay.Laid> near, Vector2 eye)
    {
        int draws = 0, tris = 0;
        foreach (var l in near)
        {
            if (l.what is LaidThing.Rock or LaidThing.Arch or LaidThing.Seals) (draws, tris) = (draws + 3, tris + 1054);
            if (l.what == LaidThing.Seals && World.Distance(l.at, eye) < SealsTo) (draws, tris) = (draws + 20, tris + 1800);
            if (l.what == LaidThing.Mast) (draws, tris) = (draws + 10, tris + 1862);
        }
        return (draws, tris);
    }

    const float SealsTo = 600f, FoamTo = 900f;

    static (int draws, int tris) After(int world, List<SeaOnTheWay.Laid> near, Vector2 eye)
    {
        int draws = 0, tris = 0;
        foreach (var l in near)
        {
            float away = World.Distance(l.at, eye);
            if (l.what is LaidThing.Rock or LaidThing.Arch or LaidThing.Seals)
            {
                var of = SeaRockOf.Of(world, l);
                var rock = new SeaRockMade(of.form, of.stone, of.own);
                (draws, tris) = (draws + 1, tris + rock.levels[SeaRockMade.LevelAt(away, rock.top)].tris.Length / 3);
                if (away < FoamTo) (draws, tris) = (draws + 1, tris + SeaRockFoam.Sheet(rock.foot, SeaRockFoam.LevelAt(away), of.form == SeaRockForm.Shelf).tris.Length / 3);
            }
            if (l.what == LaidThing.Seals && away < SealsTo) (draws, tris) = (draws + 5, tris + 1800);
            if (l.what == LaidThing.Mast) (draws, tris) = (draws + 11, tris + 1862);
            if (l.what == LaidThing.Fisher) (draws, tris) = (draws + 3, tris + SeaThings.Fisher(7).tris.Length / 3 + 1900);
        }
        return (draws, tris);
    }

    public static void White(int seed)
    {
        foreach (float wind in new[] { 1.6f, 2.6f, 4f })
        {
            var weather = SeaWeather.OfWind(wind);
            var waves = new SeaWaves();
            waves.Bank(seed);
            var energy = new float[SeaWaves.BankSize];
            waves.WindSea(weather, energy);
            waves.Set(energy, weather);
            Vector4[] a = new Vector4[SeaWaves.MaxDrawn], b = new Vector4[SeaWaves.MaxDrawn], seam = new Vector4[SeaWaves.MaxDrawn];
            SeaPublished.Waves(waves, a, b, seam);
            foreach (float away in new[] { 30f, 110f, 190f, 400f, 800f })
            {
                float shortest = Mathf.Clamp(0.03f * away, 3f, 24f);
                int summed = a.Take(waves.drawn).Count(w => w.z < 2f * Mathf.PI / shortest), was = 0, now = 0, forms = 0;
                float left = 100f * Mathf.Sqrt(a.Take(waves.drawn).Where(w => w.z >= 2f * Mathf.PI / shortest).Sum(w => w.w * w.w * 0.5f));
                foreach (SeaRockForm form in Enum.GetValues(typeof(SeaRockForm)))
                {
                    var foot = new SeaRockMade(form, SeaStone.Granite, seed).foot;
                    (was, now, forms) = (was + SeaRockFoam.Sheet(foot).corners.Length, now + SeaRockFoam.Sheet(foot, SeaRockFoam.LevelAt(away), form == SeaRockForm.Shelf).corners.Length, forms + 1);
                }
                Console.WriteLine($"wind {wind:0.0}, {away:0} m: a corner summed {waves.drawn} waves, now {summed}; a rock's corners {was / forms}, now {now / forms}; waves summed a rock {was / forms * waves.drawn / 1000}k, now {now / forms * summed / 1000}k; what is left out stands {left:0.0} cm in all");
            }
        }
    }

    public static void Make(int many)
    {
        for (int k = 0; k < many; k++) SeaRockFoam.Sheet(new SeaRockMade((SeaRockForm)(k % SeaRockForms.Count), SeaStone.Granite, k).foot);
    }

    const float Drawn = 1500f;
}
