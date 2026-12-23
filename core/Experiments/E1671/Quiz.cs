// The page that asks people (#1671): twelve nights on the water, a town's lights far off as Night works them out (each light's place in pixels, its size, its colour as the game's tone curve shows it from its core to its edge, how it moves), four towns with a line each to pick from; written as data into page.html, which draws the lights and the sea itself. One file, no pictures.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

public static class Quiz
{
    static readonly (string kind, string name, string line, string knew)[] Said =
    {
        ("chalk", "The chalk city", "pale lamps in a line up one street and across it, and a shipyard's shed lit late by the water", "the pale lamps, and the one broad light low by the water: the shipyard's shed"),
        ("cone", "The terraced cone", "red torches in rings up a black mountain, and a fire on the top", "the red rings, and the fire on the top that never keeps still"),
        ("grid", "The white grid", "an amber grid on the salt, and the boilers' fires low and red to one side", "the amber rows, and the low red fire swelling and dying"),
        ("bone", "The bone city", "one great lantern, and a thread of small gold lamps down a whale's spine", "the one long lantern, the rib hall lit from inside, over a thread of small lamps"),
        ("giant", "The city on the giant's back", "blue-white pearl lamps in long curved bands, and one that brightens and dims as slowly as a breath", "the blue-white bands, and the high pearl that breathes"),
        ("stilt", "The stilt city", "honey-gold candles over the water, every one doubled below when the sea is calm", "the honey gold, and every light with its double in the water"),
        ("caps", "The town in the caps", "the whole town glowing moss green, with a great soft light at its top", "the green: no other town has it"),
        ("cliff", "The cliff city", "small yellow lights in level rows like lines of writing, and one that climbs up and down", "the yellow rows, and the lift's lamp climbing past them"),
        ("hulks", "The city of lashed hulks", "rose-brown lanterns in short rows close to the water, rising and dipping, and one red lantern over them", "the short rows low on the water, and the red lantern over them"),
        (Towns.Home, "Your own village", "one steady warm light, high in a tree, and a few small ones under it", "one light, alone and steady: the lamp at the top of the tree"),
    };

    static readonly (string kind, float km, bool rough, int town, string[] with)[] Asked =
    {
        ("caps", 5f, false, 0, new[] { "cone", "giant", "bone" }),
        ("cone", 8f, false, 1, new[] { "grid", "hulks", "cliff" }),
        ("cliff", 3f, false, 0, new[] { "stilt", "grid", "chalk" }),
        ("giant", 5f, true, 1, new[] { "chalk", "caps", "home" }),
        ("bone", 3f, false, 0, new[] { "chalk", "stilt", "grid" }),
        (Towns.Home, 5f, false, 0, new[] { "bone", "stilt", "hulks" }),
        ("hulks", 3f, true, 1, new[] { "cone", "grid", "chalk" }),
        ("stilt", 3f, false, 1, new[] { "grid", "bone", "cliff" }),
        ("chalk", 5f, false, 1, new[] { "bone", "giant", "hulks" }),
        ("grid", 5f, false, 1, new[] { "stilt", "cone", "bone" }),
        ("cliff", 8f, true, 1, new[] { "stilt", "caps", "bone" }),
        ("bone", 8f, false, 1, new[] { "stilt", "chalk", "grid" }),
    };

    public static void Write(string folder, List<Town> towns, string page)
    {
        var home = Towns.HomeVillage();
        var questions = new List<string>();
        for (int q = 0; q < Asked.Length; q++)
        {
            var (kind, km, rough, which, with) = Asked[q];
            var t = kind == Towns.Home ? home : towns.Where(x => x.kind == kind).ElementAt(which);
            var s = Night.Of(t, true, km * 1000f, q % 2 == 0 ? 18f : -22f, 21f, Night.Clear);
            var names = with.Append(kind).OrderBy(k => Seeded.Unit(1671, q, k.Sum(c => c))).ToList();
            var lights = s.dots.Select(d =>
            {
                string Tone(float soft)
                {
                    var c = Night.Shown(d.colour * (d.shown * Night.Bright * soft * soft));
                    return ((int)(c.x * 255f) << 16 | (int)(c.y * 255f) << 8 | (int)(c.z * 255f)).ToString("x6");
                }
                var m = d.moves;
                return FormattableString.Invariant($"[{d.x:0.0},{d.y:0.0},{d.half:0.00},\"{Tone(1f)}{Tone(0.75f)}{Tone(0.45f)}\",{m.x:0.##},{m.y:0.##},{m.z:0.##},{m.w * d.metre:0.##},{(d.doubled ? 1 : 0)}]");
            });
            int step = Mathf.Max(1, s.land.Length / 220);
            var land = Enumerable.Range(0, s.land.Length / step).Select(i => FormattableString.Invariant($"{Mathf.Max(0f, s.land[i * step]):0.#}"));
            questions.Add(FormattableString.Invariant($"{{\"km\":{km},\"rough\":{(rough ? "true" : "false")},\"is\":{names.IndexOf(kind)},\"of\":[{string.Join(",", names.Select(n => Array.FindIndex(Said, x => x.kind == n)))}],\"half\":{s.half:0.#},\"land\":[{string.Join(",", land)}],\"lights\":[{string.Join(",", lights)}]}}"));
        }
        string Text(string v) => "\"" + v.Replace("\"", "\\\"") + "\"";
        string places = "[" + string.Join(",\n", Said.Select(x => $"[{Text(x.name)},{Text(x.line)},{Text(x.knew)}]")) + "]";
        string whole = File.ReadAllText(page).Replace("/*PLACES*/", places).Replace("/*QUESTIONS*/", "[" + string.Join(",\n", questions) + "]");
        File.WriteAllText(Path.Combine(folder, "index.html"), whole);
        Console.WriteLine($"{Asked.Length} questions, {whole.Length / 1024} KB");
    }
}
