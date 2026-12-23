using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

// The murmur of people talking, as WAVs for an ear (#1567): one line said by one mouth in home's manner and in each great city's, then three of the home village met and talked to by the talk's own rules (Talker), each with their own mouth, and what they said written beside.
public static class Murmurs
{
    const string Line = "The wind is getting up by noon. Twelve jars, then home?";
    const int Seed = 1;
    static readonly List<string> said = new();

    public static int Render(string folder)
    {
        Directory.CreateDirectory(folder);
        said.Clear();
        var mouth = HumMouth.Of(3, true, false, false);
        foreach (var id in new[] { "home" }.Concat(CityVoices.All.Select(v => v.id).Where(id => id != "home")))
        {
            var town = new TalkTown { seed = Seed, place = 0, name = id, voice = id };
            var line = new TalkLine { kind = TalkKind.Heard, who = new Person { town = town, index = 4, name = id, age = AgeBand.Grown }, moment = 7, words = Line };
            Write(folder, "line-" + id, new[] { (0.2, TalkHum.Of(line, mouth)) });
            said.Add($"line-{id}\t{Line}");
        }
        Home(folder);
        File.WriteAllLines(Path.Combine(folder, "said.tsv"), said);
        return 0;
    }

    static void Home(string folder)
    {
        string People(string f) => File.ReadAllText(Path.Combine("unity/Assets/Boat/People", f));
        var cast = HomeCast.Rows(new PeopleRows(People("people.txt"), People("parts.txt")));
        var folk = new Folk(TalkTowns.Home(IslandPlan.Home(Seed)));
        foreach (var (who, sign, start) in new[] { (HomeCast.Nel, TalkSign.WindRising, 200.0), (HomeCast.Neth, TalkSign.Rain, 420.0), (HomeCast.Pogok, TalkSign.Fair, 640.0) })
        {
            var p = folk.people[who];
            var talker = new Talker(p, Vector2.zero) { sign = sign, graph = folk.routes?.graph };
            var me = new Hearer { id = 0, at = new Vector2(0f, -2.5f), facing = Vector2.up, waving = true };
            var parts = new List<(double, HumLine)>();
            var words = new List<string>();
            var mouth = TalkHum.MouthOf(p, cast[who]);
            for (double t = 0.0; t < 22.0; t += 0.1)
            {
                me.waving = t < 14.0;
                me.handOut = t is > 9.0 and < 9.5;
                if (t >= 14.0 && t < 14.5) me.waving = false;
                if (t >= 14.5) me.waving = true;
                foreach (var s in talker.Step(start + t, new[] { me }, TalkSettings.Default))
                {
                    words.Add(s.line.ToString());
                    if (s.line.words.Length > 0) parts.Add((t + 0.3, TalkHum.Of(s.line, mouth)));
                }
            }
            Write(folder, "home-" + p.name.ToLowerInvariant(), parts.ToArray());
            said.Add($"home-{p.name.ToLowerInvariant()}\t{string.Join(" / ", words)}");
            Console.WriteLine($"{p.name} ({p.trade}, {p.age}): {string.Join(" / ", words)}");
        }
    }

    static void Write(string folder, string name, (double at, HumLine line)[] parts)
    {
        var track = new Track((float)parts.Max(p => p.at + p.line.Seconds) + 0.8f);
        foreach (var (at, line) in parts) track.Once(HumMade.Of(line), at, 1f);
        track.Write(Path.Combine(folder, name + ".wav"));
        if (parts.Length == 1) File.WriteAllLines(Path.Combine(folder, name + ".notes"), parts[0].line.notes.Select(n => FormattableString.Invariant($"{parts[0].at + n.at:0.000} {n.seconds:0.000} {n.pitch:0.00} {n.loud:0.00} {(n.stressed ? 1 : 0)} {n.onset}{n.vowel}")));
    }
}
