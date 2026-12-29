// How much of an island's sandy shore of today is still sand where the water's dirt stays (#1819), as the ground is drawn and not as the sum lays it: the shore above the water, and the shallows before it that keep today's clear colour; with a map of today beside after. dirt-sand <folder> [jungle|seed ...]
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public static class DirtSand
{
    public const float Clear = 0.35f, Shallow = -4f, Before = 14f;

    public sealed class Drawn
    {
        public LandField ground;
        public IslandShape shape;
        public bool[] sand;
        public float[] gravel, mud;
    }

    public static void Run(string folder, string[] args)
    {
        Console.WriteLine("| island | sandy shore today, m2 | stays sand | gravel | mud | under water | other | shallows before it, m2 | stay clear |\n|---|---|---|---|---|---|---|---|---|");
        var said = new string[args.Length == 0 ? 5 : args.Length];
        var asked = args.Length == 0 ? new[] { "21", "18", "23", "7", "jungle" } : args;
        Parallel.For(0, asked.Length, new ParallelOptions { MaxDegreeOfParallelism = 3 }, k => said[k] = Row(folder, asked[k]));
        foreach (string s in said) Console.WriteLine(s);
    }

    static string Row(string folder, string isle)
    {
        var (was, now) = (Of(isle, false), Of(isle, true));
        int shore = 0, stays = 0, gravel = 0, mud = 0, under = 0, other = 0, shallows = 0, clear = 0;
        var h = was.ground;
        int near = Mathf.CeilToInt(Before / h.cell);
        for (int c = 0; c < h.v.Length; c++)
        {
            if (was.sand[c])
            {
                shore++;
                if (now.ground.v[c] < 0f) under++;
                else if (now.gravel[c] > Clear) gravel++;
                else if (now.mud[c] > Clear) mud++;
                else if (now.sand[c]) stays++;
                else other++;
            }
            if (h.v[c] >= 0f || h.v[c] < Shallow || !Beside(was, c, near)) continue;
            shallows++;
            if (now.gravel[c] + now.mud[c] < Clear) clear++;
        }
        Relief.Row(new List<Picture> { Map(was), Map(now) }).Save(Path.Combine(folder, $"sand-{isle}.png"));
        float each = h.cell * h.cell;
        string Share(int of, int all) => $"{100f * of / Math.Max(1, all):0.0}%";
        return $"| {isle} | {shore * each:0} | {Share(stays, shore)} | {Share(gravel, shore)} | {Share(mud, shore)} | {Share(under, shore)} | {Share(other, shore)} | {shallows * each:0} | {Share(clear, shallows)} |";
    }

    static bool Beside(Drawn d, int c, int reach)
    {
        int w = d.ground.wide, x = c % w, y = c / w;
        for (int j = Math.Max(0, y - reach); j <= Math.Min(w - 1, y + reach); j++)
            for (int i = Math.Max(0, x - reach); i <= Math.Min(w - 1, x + reach); i++)
                if (d.sand[j * w + i]) return true;
        return false;
    }

    static readonly object asking = new();

    public static Drawn Of(string isle, bool stays)
    {
        LandField ground;
        IslandShape shape;
        if (isle == "jungle")
        {
            AgesAsked a;
            lock (asking)
            {
                a = Asked.OfDome(4f, 60f);
                shape = new IslandShape(Asked.DomeShape().recipe);
            }
            a.dirtStays = stays;
            var beds = new StreamBeds(new LongAges(a), 12000.0);
            var dirt = stays ? new DirtLaid(beds) : null;
            var laid = dirt?.ground ?? beds.Whole();
            ground = new LandField(a.wide, 4f, Asked.At(a, 0));
            for (int c = 0; c < laid.Length; c++) ground.v[c] = laid[c] / 65536f;
            if (stays) shape.left = WaterLeft.Of(dirt, beds, ground.from);
        }
        else
        {
            var recipe = CityRecipes.Kept("chalk");
            recipe.land.DirtStays = stays;
            shape = FreshIsland.Shape(recipe.land, int.Parse(isle));
            var land = new FreshLand(shape, WorldSites.WeatherFrom(WorldSites.GameSeed), recipe);
            (ground, shape.left) = (land.worn, land.left);
        }
        shape.given = p => ground[p];
        var made = new MadeGround(shape, (ground.wide / 2 - 2) * ground.cell, ground.cell);
        int n = ground.v.Length;
        var d = new Drawn { ground = ground, shape = shape, sand = new bool[n], gravel = new float[n], mud = new float[n] };
        for (int c = 0; c < n; c++)
        {
            var p = ground.At(c);
            MadeLooks.Drawn(made, p, out bool water, out var over);
            bool wet = ground.v[c] < 0f;
            d.sand[c] = !wet && !water && over.w > MadeLooks.SandShown;
            if (shape.left == null || over.z > 0f) continue;
            (d.gravel[c], d.mud[c]) = wet ? (shape.left.At(p).Stony, shape.left.At(p).Muddy) : (Mathf.Min(over.x, 1f), over.y);
        }
        return d;
    }

    static Picture Map(Drawn d)
    {
        var h = d.ground;
        int w = h.wide, many = 3;
        var p = new Picture(w * many, w * many);
        for (int py = 0; py < p.height; py++)
            for (int px = 0; px < p.width; px++)
            {
                int x = Math.Min(w - 1, px / many), y = w - 1 - Math.Min(w - 1, py / many), c = y * w + x;
                float up = h.v[c], light = 0.95f + Mathf.Clamp((h.v[y * w + Math.Min(w - 1, x + 1)] - h.v[y * w + Math.Max(0, x - 1)]) * 0.04f, -0.3f, 0.3f);
                var sea = Color.Lerp(new Color(0.45f, 0.86f, 0.84f), new Color(0.12f, 0.3f, 0.5f), Mathf.Pow(Mathf.Clamp01(-up / 14f), 0.6f));
                var c0 = up < 0f ? sea : d.sand[c] ? new Color(0.98f, 0.86f, 0.5f) : new Color(0.5f, 0.66f, 0.36f);
                float fades = up < 0f ? Mathf.Clamp01(1f + up / 9f) : 1f;
                c0 = Color.Lerp(c0, new Color(0.5f, 0.5f, 0.52f), Mathf.Clamp01(d.gravel[c]) * fades);
                c0 = Color.Lerp(c0, new Color(0.36f, 0.22f, 0.12f), Mathf.Clamp01(d.mud[c]) * fades);
                p.Set(px, py, c0.r * light, c0.g * light, c0.b * light);
            }
        return p;
    }
}
