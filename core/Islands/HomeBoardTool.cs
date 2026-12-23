// Home's ask board drawn from the core (#1554, `home-board <folder> [seed] [days]`): each day's asks as a table (board.md), the tokens on one sheet a day a row with some half given and some of their time gone (tokens.png), the same tokens as large as a 1080-line screen shows them at 3 m (tokens-3m.png, doubled), and how long home can pay a crew that does all it can; with it a palm holding a few sums (palms.png) and the stall's face (stall.png, stall.md: CoinsAndStallSheets).
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

public static class HomeBoardTool
{
    const int CellWide = 230, CellHigh = 330, Gap = 6;
    const float ScreenLines = 1080f, ScreenFov = 60f, Reads = 3f;

    public static int Run(string[] args)
    {
        string folder = args.Length > 1 ? args[1] : "home-board";
        int seed = args.Length > 2 ? int.Parse(args[2]) : 1, days = args.Length > 3 ? int.Parse(args[3]) : 6;
        Directory.CreateDirectory(folder);
        var sea = new HomeSea(HomePlaces.Of(seed, p => Flax.Stands(p).Count > 0));
        var text = new StringBuilder($"# Home's board, seed {seed}\n\n");
        foreach (var p in sea.Places) text.Append($"- place {p.key}: {sea.KmBetween(HomeSea.Home, p.key):0.0} km, {string.Join(", ", p.goods.Concat(p.fish).DefaultIfEmpty("nothing"))}\n");
        text.Append("\n| day | ask | words | pays | time |\n|---|---|---|---|---|\n");
        var asks = new CrewAsks(seed, sea);
        var rows = new List<List<AskToken>>();
        for (int day = 0; day < days; day++)
        {
            double now = (day + 0.05) * asks.pace.DaySeconds;
            asks.Advance(now);
            var row = new List<AskToken>();
            for (int k = 0; k < asks.board.Count; k++)
            {
                var a = asks.board[k];
                int given = (day + k) % 3 == 0 ? a.steps[0].need / 2 : 0;
                bool ends = !double.IsPositiveInfinity(a.until);
                double shown = ends ? now + (a.until - now) * ((day * 2) % 5) * 0.2 : now;
                text.Append($"| {day} | {a.archetype} | {a.words} | {Coins.Say(a.reward.coins)} | {(ends ? $"{(a.until - a.offered) / 60.0:0} min" : "")} |\n");
                a.steps[0].done = given;
                row.Add(new AskToken(a, shown));
            }
            rows.Add(row);
        }
        text.Append($"\n{Drained(seed, sea)}\n");
        File.WriteAllText(Path.Combine(folder, "board.md"), text.ToString());
        Console.Write(text);
        Sheet(rows, CellWide, CellHigh, 1, 0f, Path.Combine(folder, "tokens.png"));
        Sheet(rows, 64, 92, 2, ScreenLines * 0.5f / Mathf.Tan(ScreenFov * 0.5f * Mathf.Deg2Rad), Path.Combine(folder, "tokens-3m.png"));
        CoinsAndStallSheets.Palms(Path.Combine(folder, "palms.png"));
        CoinsAndStallSheets.Stall(seed, sea, folder);
        return 0;
    }

    static string Drained(int seed, HomeSea sea)
    {
        var said = new List<string>();
        foreach (bool voyages in new[] { false, true })
        {
            var asks = new CrewAsks(seed, sea);
            int day = 0;
            for (; day < 400; day++)
            {
                asks.Advance(day * asks.pace.DaySeconds);
                if (asks.board.Count < 2) break;
                foreach (var a in asks.board.Where(a => voyages || a.archetype != "fetch").ToList())
                {
                    asks.Take(a, "crew", a.offered);
                    asks.Tell(new Deed(DeedKind.Gave, a.steps[0].what, HomeSea.Home, a.steps[0].need, a.offered));
                    asks.Collect(a, "crew");
                }
            }
            said.Add($"A crew doing every ask {(voyages ? "of all kinds" : "that needs no voyage")} and spending nothing finds two or more on the board for {day} days, and has {Coins.Say(asks.Purse("crew").coins)}.");
        }
        return string.Join("\n", said);
    }

    static void Sheet(List<List<AskToken>> rows, int wide, int high, int magnify, float focal, string path)
    {
        var sheet = new Picture((wide * magnify + Gap) * rows.Max(r => r.Count) + Gap, (high * magnify + Gap) * rows.Count + Gap);
        for (int j = 0; j < rows.Count; j++)
            for (int i = 0; i < rows[j].Count; i++)
            {
                var raster = new KitRaster(wide, high, 3);
                var middle = new Vector3(-0.006f, -AskToken.Drop - AskToken.High * 0.5f + 0.012f, 0f);
                raster.LookWithFocal(middle + new Vector3(0f, 0f, focal > 0f ? -Reads : -1.5f), middle, focal > 0f ? focal : high * 1.5f / 0.28f);
                Draw(raster, rows[j][i]);
                raster.Into(sheet, Gap + i * (wide * magnify + Gap), Gap + j * (high * magnify + Gap), magnify, focal <= 0f);
            }
        sheet.Save(path);
    }

    static BuiltParts.Part Turned(BuiltParts.Part p)
    {
        var toTheSun = Quaternion.Euler(0f, 180f, 0f);
        return new BuiltParts.Part(p.kind, p.look, p.shape, toTheSun * p.at, p.size, toTheSun * p.turn, p.owner);
    }

    static void Draw(KitRaster raster, AskToken token)
    {
        var wall = KitPalette.SwatchOf(KitLook.WornPlank).colour;
        raster.Quad(new Vector3(-1f, -1f, 0.03f), new Vector3(1f, -1f, 0.03f), new Vector3(1f, 1f, 0.03f), new Vector3(-1f, 1f, 0.03f), wall * 0.6f, 1);
        int id = 2;
        foreach (var p in token.parts) raster.Draw(Turned(p), KitPalette.SwatchOf(p.look).colour, id++);
        foreach (var d in token.discs) raster.Draw(Turned(d.part), AskToken.ColourOf(d.metal), id++);
    }
}
