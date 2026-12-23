// E1271's console program: a roost of terns goes up as a hawk stoops, as it flies today, steered by each bird's nearest seven, and on the one lap of the game's -alarm-flock; its numbers and pictures into a folder. Run it as dotnet run -c Release --project core/Experiments/E1271 -- <folder> [cost|facts|table|play|players|ground|filming|pictures|film ...]; all of them but the film when none is named.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

public static class Program
{
    public const float Dt = 1f / 60f;

    static Colony terns;

    public static Colony Terns()
    {
        if (terns != null) return terns;
        var islands = new List<IslandPlan>();
        var home = IslandPlan.Home(1).centre;
        IslandPlan.Near(1, home, 8000f, islands);
        foreach (var isle in islands)
        {
            if (isle.kind != IslandKind.High || (isle.centre - home).magnitude < 100f) continue;
            var all = new List<Colony>();
            Colony.Of(isle, all);
            terns ??= all.Find(c => c.kind == BirdKind.Tern);
        }
        return terns;
    }

    public static double Stoop(Colony c, int which) => which * (double)c.hunter.Hunt;

    public static void Main(string[] args)
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        IslandWorld.Current.GrowHome(true);
        Colony.hourStandsStill = true;
        string folder = args.Length > 0 ? args[0] : "docs/research/experiments/1271-alarm-flock";
        Directory.CreateDirectory(folder);
        var asked = new List<string>(args.Length > 1 ? args[1..] : new[] { "cost", "facts", "table", "play", "players", "ground", "filming", "pictures" });
        var said = new StringBuilder();
        void Say(string line)
        {
            Console.WriteLine(line);
            said.AppendLine(line);
        }
        void Part(string name, Action run)
        {
            if (!asked.Contains(name)) return;
            Say($"== {name}");
            run();
            Say("");
        }
        Part("cost", () => Timing.Say(Say));
        Part("facts", () => Facts.Say(Say));
        Part("table", () =>
        {
            Table.AllHome(40, true, Say);
            Say("");
            Table.AllHome(60, false, Say);
        });
        Part("play", () => Table.InPlay(Terns(), Say));
        Part("players", () => TwoPlayers.Say(Say));
        Part("ground", () => Clearance.Say(Say));
        Part("filming", () => Filming.Say(Say));
        Part("pictures", () => Pictures.Sheets(folder));
        Part("film", () => Pictures.Frames(Path.Combine(folder, "frames")));
        if (args.Length < 2) File.WriteAllText(Path.Combine(folder, "numbers.txt"), said.ToString());
    }
}
