// The two islands of #1819 for the ashore bench, with no city on them: `draw 1 dirtjungle <folder>` and `draw 21 dirtchalk <folder>`, worn with what the water carried off lying where it left it, or `wornjungle` and `wornchalk`, worn as today. Nothing stands in a stream's bare bed, as IslandPlantsHanded has it in the game. Eyes are `x:z:up>x:z:up` in metres from the island's middle; those asked of the land itself are `fan`, `delta`, `reach` and `flat`, each with a number after it for the next such place.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;

public static class DirtScene
{
    public static bool Is(string word) => word is "dirtjungle" or "dirtchalk" or "wornjungle" or "wornchalk";

    public static string Biome(string word) => word.EndsWith("chalk") ? CityRecipes.Kept("chalk").land.biome : Asked.DomeShape().recipe.biome.id;

    public static (IslandShape shape, StreamBeds beds, DirtLaid dirt) Laid(int seed, string word)
    {
        bool stays = word.StartsWith("dirt");
        if (word.EndsWith("chalk"))
        {
            var recipe = CityRecipes.Kept("chalk");
            recipe.land.DirtStays = stays;
            var land = new FreshLand(FreshIsland.Shape(recipe.land, seed), new Vector2(0.6f, 0.8f), recipe);
            land.shape.given = p => land.worn[p];
            land.shape.left = land.left;
            return (land.shape, land.streams, land.dirt);
        }
        var a = Asked.OfDome(4f, 60f);
        a.dirtStays = stays;
        var beds = new StreamBeds(new LongAges(a), 12000.0);
        var dirt = stays ? new DirtLaid(beds) : null;
        var laid = dirt?.ground ?? beds.Whole();
        var from = Asked.At(a, 0);
        var ground = new LandField(a.wide, a.cell / 256f, from);
        for (int c = 0; c < laid.Length; c++) ground.v[c] = laid[c] / (float)WaterCuts.One;
        var shape = Asked.DomeShape();
        shape.given = p => ground[p];
        if (stays) shape.left = WaterLeft.Of(dirt, beds, from);
        return (shape, beds, dirt);
    }

    public static void Write(string folder, int seed, string word, string[] asked, View view, bool plants)
    {
        var clock = System.Diagnostics.Stopwatch.StartNew();
        IslandPlantsSwitch.On = plants;
        MadeIslands.Use();
        var (shape, beds, dirt) = Laid(seed, word);
        var sites = new IslandSites();
        var r = shape.recipe;
        var plan = new IslandPlan { kind = IslandKind.High, seed = r.seed, centre = FreshScene.Centre, half = Mathf.Ceil(r.Reach / 8f) * 8f, radius = r.radius, stretch = r.stretch, turn = r.turn, rough = r.rough, peak = r.peak, birdsWheel = r.biome.birdsWheel, palms = 0f, rocks = 0 };
        plan.GridPoints(out float step);
        var ground = new MadeGround(shape, plan.half, step);
        plan.made = ground;
        IslandPlantsHanded.Fill(plan, shape, sites, seed, ground);
        var island = new RaisedIsland(plan, seed);
        foreach (var make in RaisingStep.ByMake) make.Make(island);
        double made = clock.Elapsed.TotalSeconds;
        var stands = Stands.Today(island);
        if (shape.left is { } left)
            foreach (var s in stands) s.places.RemoveAll(m => left.Bare(new Vector2(m.m03, m.m23)) > 0.1f);
        if (shape.left != null) Console.WriteLine($"{word}: {shape.left.stones.Count(b => b.z >= WaterLeft.Boulder)} boulders and {shape.left.stones.Count(b => b.z < WaterLeft.Boulder)} smaller stones asked for, {island.Of<RocksStep.Made>().rocks.rocks.Count} rocks of every kind stand");
        var places = new DirtPlaces(shape, beds);
        Func<string, (Vector3, Vector3)> eyes = places.Eye;
        foreach (string a in asked)
        {
            var (e, at) = eyes(a);
            Console.WriteLine($"{a} stands at {e.x:0.0}:{e.z:0.0} and looks to {at.x:0.0}:{at.z:0.0}");
        }
        var of = new Scene.Subject { plan = plan, island = island, stands = stands, eyes = eyes, own = null, kind = word, shape = shape, sites = sites };
        FreshScene.Streams(of, beds, new Vector2(-(beds.ages.wide / 2), -(beds.ages.wide / 2)) * (beds.ages.cell / 256f), shape.Height);
        Scene.Written(folder, seed, of, asked, view, clock, made);
    }
}
