// The island tool's picture of the valley isle's plan (I23): `valley [png] [pixels]` draws the isle's file from above in the island maker's dress (the biome's looks outside the valley, the file's inside, shaded by height), the valley's square, the user's five circles and the site or sight laid in each, numbered by its circle, the landing (I29: the inlet's inner beach, magenta, the boat's way in cyan, and the first land on its bearing, the spit, an orange ring), and prints what was laid where.
using System;
using System.IO;
using UnityEngine;

public static class ValleyTool
{
    public static int Run(string[] args)
    {
        string png = args.Length > 1 ? args[1] : "valley-isle-plan.png";
        int px = args.Length > 2 ? int.Parse(args[2]) : 960;
        var file = IsleFileGround.Read(Path.Combine("unity", "Assets", "StreamingAssets", "ValleyIsle"));
        var plain = Array.IndexOf(args, IsleFileGround.CoastFlag) >= 0 ? file.Shored() : file;
        var dress = ValleyIsleDress.Of(plain);
        var ground = dress.Ground;
        Console.WriteLine($"biome {dress.biome.id} ({dress.biome.name}): warmth {ValleyIsleDress.Warmth:0.00}, wetness {ValleyIsleDress.IsleWetness:0.00}, strangeness {ValleyIsleDress.Strangeness:0.00}; nature {dress.nature.plants.Count} plants, {dress.nature.stones.Count} stones, {dress.nature.animals.Count} animals");
        float side = plain.w * plain.cell, metres = side / px;
        var pic = new Picture(px, px);
        Vector2 Local(int x, int y) => new Vector2(-side * 0.5f + (x + 0.5f) * metres, side * 0.5f - (y + 0.5f) * metres);
        for (int y = 0; y < px; y++)
            for (int x = 0; x < px; x++)
            {
                var at = Local(x, y);
                var c = ground.LookAt(at);
                float h = plain.HeightAt(at), shade = 1f;
                if (h > 0f)
                {
                    float west = plain.HeightAt(at - new Vector2(metres, 0f)), north = plain.HeightAt(at + new Vector2(0f, metres));
                    shade = Mathf.Clamp(1f + (h - west + h - north) / metres * 0.6f, 0.55f, 1.35f);
                }
                pic.Set(x, y, c.r * shade, c.g * shade, c.b * shade);
            }
        int Px(float east) => Mathf.RoundToInt((east + side * 0.5f) / metres);
        int Py(float north) => Mathf.RoundToInt((side * 0.5f - north) / metres);
        float v = ValleyIsleDress.ValleyHalf;
        for (int k = Px(-v); k <= Px(v); k++)
        {
            pic.Set(k, Py(v), 1f, 1f, 1f);
            pic.Set(k, Py(-v), 1f, 1f, 1f);
        }
        for (int k = Py(v); k <= Py(-v); k++)
        {
            pic.Set(Px(-v), k, 1f, 1f, 1f);
            pic.Set(Px(v), k, 1f, 1f, 1f);
        }
        foreach (var circle in ValleyIsleDress.Circles)
            for (int k = 0; k < 720; k++)
            {
                float a = k * Mathf.PI / 360f;
                var at = circle.middle + new Vector2(Mathf.Cos(a) * circle.half.x, Mathf.Sin(a) * circle.half.y);
                pic.Set(Px(at.x), Py(at.y), 0.9f, 0.1f, 0.1f);
            }
        foreach (var p in dress.places)
        {
            pic.Dot(Px(p.at.x), Py(p.at.y), Mathf.Max(2, Mathf.RoundToInt(p.radius / metres)), p.site != null ? 1f : 0.2f, p.site != null ? 0.85f : 0.6f, p.site != null ? 0.1f : 1f);
            pic.Number(Px(p.at.x) + 6, Py(p.at.y) - 6, p.circle + 1, 2);
            Console.WriteLine($"circle {p.circle + 1}: {(p.site != null ? "site" : "sight")} {p.Id}, {p.Name}, at ({p.at.x:0}, {p.at.y:0}) m, {p.radius:0} m round");
        }
        var valley = IslandPlan.MakeValley(1, ground);
        var way = IslandPlan.Compass(IslandPlan.ValleyLanding);
        IslandCheck.Landable(q => valley.Height(valley.centre + q), q => MadeGround.GroundOf(ground.GroundAt(q)), way, valley.half - 6f, out var first);
        var shore = IslandPlan.ValleyShore(valley);
        float approach = IslandPlan.ValleyApproach(valley, shore);
        var landing = shore - valley.centre;
        var off = IslandPlan.Compass(approach);
        for (float r = 0f; r <= IslandPlan.ValleyOff; r += metres * 0.5f)
            if ((int)(r / 12f) % 2 == 0) pic.Set(Px(landing.x + off.x * r), Py(landing.y + off.y * r), 0.2f, 0.95f, 1f);
        for (int k = 0; k < 360; k++)
        {
            float a = k * Mathf.PI / 180f;
            pic.Set(Px(first.x) + Mathf.RoundToInt(Mathf.Cos(a) * 7f), Py(first.y) + Mathf.RoundToInt(Mathf.Sin(a) * 7f), 1f, 0.55f, 0.1f);
        }
        pic.Dot(Px(landing.x), Py(landing.y), 4, 1f, 0.1f, 0.9f);
        Console.WriteLine($"landing: the first land on the {IslandPlan.ValleyLanding:0}-degree ray (the spit, before I29) at ({first.x:0}, {first.y:0}) m; the landing (I29) the inlet's inner beach at ({landing.x:0}, {landing.y:0}) m, a boat coming in at {approach:0} degrees from {IslandPlan.ValleyOff:0} m out");
        pic.Save(png);
        Console.WriteLine($"{png}: {px} x {px}, {metres:0.0} m a pixel, north up; the valley's square white, the circles red, a site gold, a sight blue; the first land on the landing's bearing an orange ring, the landing magenta, the boat's way in cyan");
        return 0;
    }
}
