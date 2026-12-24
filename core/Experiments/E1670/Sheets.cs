using System;
using System.IO;
using System.Text;
using UnityEngine;

// The chart as its holder sees it (#1670), three moments of one crossing by ship from home toward the south-east, the island ahead covered by haze: sure of her place, an hour and a half after the last land she knew, and the moment known land shows again; drawn by the game's own code. Run: E1670 <folder> sheets
public static class Sheets
{
    public static void Draw(string folder)
    {
        const int Seed = 1;
        MadeIslands.Stop();
        var chart = new Chart(Seed);
        var crew = new ChartCrew(new KnownInSight { knownFrom = Charted.Glimpsed });
        var home = IslandPlan.Home(Seed);
        chart.Visited(new ChartPlace { key = 1, x = Mathf.RoundToInt(home.village.x), y = Mathf.RoundToInt(home.village.y) });
        var at = home.DockHead;
        float hour = 9f;
        void Sail(float seconds, float bearing, float clear)
        {
            for (int s = 0; s < seconds; s++)
            {
                float turn = (bearing + 14f * Mathf.Sin(s / 260f)) * Mathf.Deg2Rad;
                at += new Vector2(Mathf.Sin(turn), Mathf.Cos(turn)) * BoatPace.Ship;
                hour = Mathf.Repeat(hour + 1f / 50f, 24f);
                crew.Step(chart, new[] { new CrewEye { who = "ann", boat = "Ship", kind = AskBoat.Ship, at = at, eye = at, eyeHeight = 6.7f, clear = clear, hour = hour, heading = turn * Mathf.Rad2Deg } }, 1f);
            }
        }
        void Sheet(string name)
        {
            var sb = new StringBuilder(ChartSaved.Write(chart));
            ChartCrewSaved.Into(crew, sb);
            ChartSaved.Parse(sb.ToString(), Seed, null, out var view);
            var mark = ChartCrewSaved.Seen(sb.ToString(), view, "ann");
            var drawn = ChartDrawing.Draw(view, "Ship", false, mark);
            var picture = new Picture(drawn.width, drawn.height);
            Array.Copy(drawn.rgb, picture.rgb, drawn.rgb.Length);
            picture.Save(Path.Combine(folder, name + ".png"));
            Console.WriteLine($"{name}: sure {mark.sure}, hour {hour:0.0}, {chart.TrackOf("Ship", false)?.Points} points, sheet {drawn.spanWidth / 1000f:0.0} km");
        }
        Sail(420f, 130f, 60000f);
        Sheet("1-sure");
        Sail(560f, 130f, 900f);
        Sheet("2-lost");
        Sail(30f, 150f, 60000f);
        Sheet("3-known-again");
    }
}
