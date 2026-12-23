// #1136: is the light in shade right against the sun through the day? A grey ball, an upright grey card and the ground, in the sun and in shade, under the game's own sky (cubes.mjs draws it), under the same air by its own sums, and under measured skies. Usage: dotnet run -c Release --project core/Experiments/E1136 -- <cubes folder> <hdris folder> <out folder>; it writes numbers.txt and balls.png.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

public static class Program
{
    static readonly StringBuilder Said = new();

    static void Say(FormattableString s) => Said.AppendLine(s.ToString(CultureInfo.InvariantCulture));

    public sealed class Read
    {
        public float ground, card, ball, blue;
    }

    public static Read Of(Light l)
    {
        var flat = new Vector3(l.way.x, 0f, l.way.z).normalized;
        float Up(bool sunlit) => Light.Lum(l.On(Vector3.up, sunlit));
        var toward = l.On(flat);
        var away = l.On(-flat);
        Vector3 lit = Vector3.zero, dark = Vector3.zero;
        const int n = 24;
        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
            {
                float x = (i + 0.5f) / n * 2f - 1f, y = (j + 0.5f) / n * 2f - 1f, r = x * x + y * y;
                if (r >= 1f) continue;
                var side = Vector3.Cross(Vector3.up, flat);
                var normal = flat * x + Vector3.up * y + side * Mathf.Sqrt(1f - r);
                if (Vector3.Dot(normal, l.way) > 0f) lit += l.On(normal) / n;
                else dark += l.On(normal) / n;
            }
        int litCount = 0, darkCount = 0;
        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
            {
                float x = (i + 0.5f) / n * 2f - 1f, y = (j + 0.5f) / n * 2f - 1f;
                if (x * x + y * y >= 1f) continue;
                if (Vector3.Dot(flat * x + Vector3.up * y, l.way) > 0f) litCount++;
                else darkCount++;
            }
        var sunlitGround = l.On(Vector3.up);
        return new Read
        {
            ground = Up(true) / Up(false),
            card = Light.Lum(toward) / Light.Lum(away),
            ball = Light.Lum(lit) / litCount / (Light.Lum(dark) / darkCount),
            blue = away.z / away.x / (toward.z / toward.x),
        };
    }

    public static int Main(string[] args)
    {
        string cubes = args[0], hdris = args[1], folder = args[2];
        Directory.CreateDirectory(folder);
        var game = Directory.GetDirectories(cubes).Select(Light.Game).ToList();
        var photos = Directory.GetFiles(hdris, "*.hdr").Select(Light.Photo).OrderBy(p => p.High).ToList();
        var clear = game.Where(g => g.name == "clear").OrderBy(g => g.hour).ToList();
        var straight = clear.ToDictionary(g => g.hour, g => Light.Air(g.way, g.hour));

        Say($"Sunlit over shaded, by luminance. ground: a level surface in the sun over one in shade (sun and sky over sky alone). card: an upright card's face toward the sun over its face away. ball: a grey ball seen across the sun, the mean of its sunlit part over the mean of the rest. blue: the shaded card's blue over red, over the sunlit card's.");
        Say($"");
        Say($"THE MEASURED SKIES (Poly Haven, 1k, the sun not clipped)");
        Say($"  {"sky",-32} {"sun up",7} {"ground",7} {"card",7} {"ball",7} {"blue",6}");
        foreach (var p in photos) Row(p.name, p);
        foreach (string look in new[] { "clear", "fair", "nodisc", "flat" })
        {
            Say($"");
            Say($"THE GAME, {look} ({(look == "clear" ? "no cloud, no cirrus" : look == "fair" ? "its fair weather, seed 1, home, 2400 s" : look == "nodisc" ? "clear, the sun's disc left out of the probe" : "clear, the sky not deepened upward, as before #1519")})");
            Say($"  {"hour",-32} {"sun up",7} {"ground",7} {"card",7} {"ball",7} {"blue",6}  {"adapt",5} {"kept",5} {"sun",6} {"shade up",8}");
            foreach (var g in game.Where(g => g.name == look).OrderBy(g => g.hour))
            {
                var r = Of(g);
                Say($"  {g.hour,-32:0.00} {g.High,7:0.0} {r.ground,7:0.00} {r.card,7:0.00} {r.ball,7:0.00} {r.blue,6:0.00}  {g.adapt,5:0.00} {g.kept,5:0.00} {Light.Lum(g.sun),6:0.000} {Light.Lum(g.On(Vector3.up, false)),8:0.000}");
            }
        }
        Say($"");
        Say($"THE SAME AIR BY ITS OWN SUMS (nothing brightened, deepened or kept)");
        Say($"  {"hour",-32} {"sun up",7} {"ground",7} {"card",7} {"ball",7} {"blue",6}");
        foreach (var g in clear) Row(g.hour.ToString("0.00", CultureInfo.InvariantCulture), straight[g.hour]);

        Say($"");
        Say($"WHERE IT COMES FROM: the shade on level ground beside the sun's light there, the game's over the same air's own, and its parts");
        Say($"  {"hour",-6} {"sun up",7} {"all",7} = {"sky's gain 14 over pi",22} x {"kept",5} x {"adapt",5} x {"the rest: deepening, held under white, warm sun",40}");
        foreach (var g in clear.Where(g => g.way.y > 0.02f))
        {
            var a = straight[g.hour];
            float all = Share(g) / Share(a), gain = 14f / Mathf.PI;
            Say($"  {g.hour,-6:0.00} {g.High,7:0.0} {all,7:0.0}   {gain,22:0.00}   {g.kept,5:0.00}   {g.adapt,5:0.00}   {all / gain / g.kept / g.adapt,40:0.00}");
        }

        Say($"");
        Say($"CHANGES TRIED (clear), ground / card / ball, beside the measured skies within {Near} degrees of the sun's height (their ground, least to most)");
        Say($"  {"hour",-6} {"sun up",7} {"today",17} {"kept gone",17} {"kept halved",17} {"shade a third",17} {"our air, straight",20} {"measured ground",16}");
        foreach (var g in clear.Where(g => g.hour >= 12f && g.way.y > 0.02f))
        {
            var close = photos.Where(p => Mathf.Abs(p.High - g.High) <= Near).Select(p => Of(p).ground).ToList();
            string seen = close.Count == 0 ? "none" : string.Format(CultureInfo.InvariantCulture, "{0:0.0} to {1:0.0} ({2})", close.Min(), close.Max(), close.Count);
            Say($"  {g.hour,-6:0.00} {g.High,7:0.0} {Three(g),17} {Three(Gone(g)),17} {Three(Halved(g)),17} {Three(g.With("a third", 1f, 1f / 3f)),17} {Three(straight[g.hour]),20} {seen,16}");
        }

        Say($"");
        Say($"ON THE SCREEN (0 to 255, luminance through the tone curve): level ground of 0.3 grey in the sun / in shade");
        foreach (var g in clear.Where(g => g.hour >= 12f)) Say($"  {g.hour,-6:0.00} {g.High,7:0.0}   today {Shown(g, true)} / {Shown(g, false)}   kept halved {Shown(Halved(g), true)} / {Shown(Halved(g), false)}   kept gone {Shown(Gone(g), true)} / {Shown(Gone(g), false)}");

        Say($"");
        Say($"THE SUMS CHECKED: a sky of 1 all round lights a white surface to {Light.Uniform(true).x:0.000} by the game's nine numbers and {Light.Uniform(false).x:0.000} by the straight sum (both should be 1)");

        var day = clear.Where(g => g.hour >= 12f && g.way.y > 0.02f).OrderByDescending(g => g.High).ToList();
        Sheet.Draw(Path.Combine(folder, "balls.png"), new List<(string, List<Light>)>
        {
            ("the game/today", day),
            ("the game/kept gone", day.Select(Gone).ToList()),
            ("the same air/its own sums", day.Select(g => straight[g.hour]).ToList()),
            ("measured sky/nearest height", day.Select(g => photos.OrderBy(p => Mathf.Abs(p.High - g.High)).First()).ToList()),
        });

        File.WriteAllText(Path.Combine(folder, "numbers.txt"), Said.ToString());
        Console.Write(Said.ToString());
        return 0;
    }

    const float Near = 8f;

    static Light Gone(Light g) => g.With("kept gone", 1f, 1f / g.kept);

    static Light Halved(Light g) => g.With("kept halved", 1f, 1f / Mathf.Sqrt(g.kept));

    static float Share(Light l) => Light.Lum(l.On(Vector3.up, false)) / (Light.Lum(l.sun) * l.way.y);

    static string Three(Light l)
    {
        var r = Of(l);
        return string.Format(CultureInfo.InvariantCulture, "{0:0.0} / {1:0.0} / {2:0.0}", r.ground, r.card, r.ball);
    }

    static string Shown(Light l, bool sunlit)
    {
        const float knee = 0.75f;
        float m = 0.3f * Light.Lum(l.On(Vector3.up, sunlit));
        if (m > knee) m = knee + (1f - knee) * (1f - Mathf.Exp(-(m - knee) / (1f - knee)));
        return Mathf.RoundToInt(255f * Mathf.LinearToGammaSpace(m)).ToString(CultureInfo.InvariantCulture);
    }

    static void Row(string name, Light l)
    {
        var r = Of(l);
        Say($"  {name,-32} {l.High,7:0.0} {r.ground,7:0.00} {r.card,7:0.00} {r.ball,7:0.00} {r.blue,6:0.00}");
    }
}
