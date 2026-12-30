// The sheets to look at (#1568): the tokens of real boards on worlds 1 to 5, a world a row, as large as a 1080-line screen shows them on the board from a metre (tokens.png, doubled) and from three (tokens-3m.png, doubled); and a crew's chart with the asks it has in hand marked on it in red (chart-world-2.png and 4). The boards are the third to the seventh day's of a crew that has done what came before, by the rules and the islands' own signs.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public sealed class SheetCrew
{
    public readonly int seed;
    public readonly Chart chart;
    public readonly HomeSea sea;
    public readonly CrewAsks asks;
    readonly ChartTells tells = new();
    readonly KnownIsles isles;
    public int day;

    public double Now => (day + 0.1) * GameDay.Seconds;

    public SheetCrew(int seed)
    {
        this.seed = seed;
        chart = new Chart(seed);
        isles = new KnownIsles(seed, PaceSettings.Default);
        var home = IslandPlan.Home(seed);
        for (float t = 0f; t <= 1f; t += 0.02f)
        {
            var at = Vector2.Lerp(IslandPlan.Wreck(seed).centre, home.DockHead, t);
            chart.Look(at, 2.5f, 100000f);
            chart.Sailed(at, "Raft");
        }
        chart.Visited(new ChartPlace { key = HomeSea.Home, x = Mathf.RoundToInt(home.village.x), y = Mathf.RoundToInt(home.village.y) });
        sea = new HomeSea(AskPlaces.Of(seed, FlaxKept.Of(seed), SendsOut.FindsKm), SendsOut.FindsKm, chart);
        asks = new CrewAsks(seed, sea) { eachToAnotherShore = true };
        asks.sending = new SendsOut(asks, sea, ChartCoast.Of) { Signs = isles.SignsOf };
        asks.OpenNear();
        Turns(0);
        Does(asks.board.First(a => a.archetype == "gather"));
        Turns(1);
        foreach (var a in asks.board.Where(a => a.sends != Ask.Nowhere).ToList()) Does(a);
    }

    public void Turns(int to) => asks.Advance((day = to) * GameDay.Seconds + 60.0);

    public void Does(Ask a)
    {
        asks.Take(a, "ann", Now);
        if (SendsOut.Is(a))
        {
            Draws(a.sends, 1f);
            asks.sending.CatchesUp(a);
            tells.HeldUp(asks, HomeSea.Home, 1f, Now);
        }
        else
            for (int k = 0; k < a.steps[^1].need; k++) asks.AsksOf(a.PaysAt).Give(a.steps[^1].what, Now, Now, Vector3.zero, 0f);
        asks.Collect(a, "ann", a.PaysAt);
    }

    public void Draws(int place, float share)
    {
        var isle = sea.Place(place).Value;
        for (int k = 0; k <= 40 * share; k++)
        {
            float a = k * Mathf.PI / 20f;
            var at = isle.at + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * (isle.wide + 800f);
            chart.Look(at, 2.5f, 100000f);
            chart.Sailed(at, "Raft");
        }
        tells.Feed(chart, asks, Now);
    }
}

public static class Sheets
{
    const float Focal = 540f / 0.57735f;
    const int Gap = 8;

    public static void All(string folder)
    {
        Directory.CreateDirectory(folder);
        var crews = new[] { 1, 2, 3, 4, 5 }.AsParallel().AsOrdered().Select(seed => new SheetCrew(seed)).ToList();
        var rows = new List<List<AskToken>>();
        var said = new List<string> { "# The boards on the sheet", "" };
        foreach (var crew in crews)
        {
            crew.Turns(2);
            var row = crew.asks.board.Select(a => crew.asks.Token(a, crew.Now)).ToList();
            foreach (var a in crew.asks.board) said.Add($"- world {crew.seed}, day {crew.day}, {Coins.Say(a.reward.coins)}: {a.words}{(crew.asks.sending.Answer(a) is { } answer ? $" *({answer})*" : "")}");
            if (crew.asks.board.Find(a => a.archetype == ChartAsk.Kind) is { } shore)
            {
                crew.asks.Take(shore, "ann", crew.Now);
                crew.Draws(shore.sends, 0.12f);
                var place = crew.sea.Place(shore.sends).Value;
                if (crew.seed is 1 or 3) crew.chart.NameLearned(place.at, ChartNames.Of(crew.seed, place.island));
                row.Add(crew.asks.Token(shore, crew.Now));
            }
            if (row.Count < 6) row.Add(Brought(crew, crew.seed == 4 ? AskPlaces.ResinGood : AskPlaces.FlaxGood));
            rows.Add(row);
        }
        File.WriteAllLines(Path.Combine(folder, "boards.md"), said);
        Tokens(rows, 1f, 230, 380, Path.Combine(folder, "tokens.png"));
        Tokens(rows, 3f, 84, 132, Path.Combine(folder, "tokens-3m.png"));
        foreach (var crew in crews.Where(c => c.seed is 2 or 4)) ChartOf(crew, Path.Combine(folder, $"chart-world-{crew.seed}.png"));
    }

    static AskToken Brought(SheetCrew crew, string good)
    {
        var from = crew.sea.Places.First(p => p.key != HomeSea.Home && !p.peopled && p.goods.Contains(good) && crew.sea.Sighted(p.key));
        crew.Draws(from.key, 1f);
        var ask = new Ask { id = "brought", archetype = FetchAsk.Kind, giver = HomeSea.Home, sends = from.key };
        ask.steps.Add(new AskStep { kind = DeedKind.Gave, what = good, where = HomeSea.Home, need = 5, done = 2 });
        ask.reward.coins = 144;
        return crew.asks.Token(ask, crew.Now);
    }

    static void Tokens(List<List<AskToken>> rows, float from, int wide, int high, string path)
    {
        const int Times = 2;
        var sheet = new Picture((wide * Times + Gap) * rows.Max(r => r.Count) + Gap, (high * Times + Gap) * rows.Count + Gap);
        for (int j = 0; j < rows.Count; j++)
            for (int i = 0; i < rows[j].Count; i++)
            {
                var raster = new KitRaster(wide * Times, high * Times, 3);
                var middle = new Vector3(0f, -AskToken.Drop - AskToken.High * 0.5f + 0.012f, 0f);
                raster.LookWithFocal(middle + new Vector3(0f, 0f, -from / TradePlaces.TokenSize), middle, Focal * Times);
                var wall = KitPalette.SwatchOf(KitLook.WornPlank).colour * 0.6f;
                raster.Quad(new Vector3(-1f, -1f, 0.03f), new Vector3(1f, -1f, 0.03f), new Vector3(1f, 1f, 0.03f), new Vector3(-1f, 1f, 0.03f), wall, 1);
                int id = 2;
                foreach (var p in rows[j][i].parts) raster.Draw(Turned(p), p.look == KitLook.FreshPlank ? new Color(0.8f, 0.75f, 0.64f) : KitPalette.SwatchOf(p.look).colour, id++);
                foreach (var d in rows[j][i].discs) raster.Draw(Turned(d.part), AskToken.ColourOf(d.metal), id++);
                raster.Into(sheet, Gap + i * (wide * Times + Gap), Gap + j * (high * Times + Gap), 1, from < 2f);
            }
        sheet.Save(path);
    }

    static BuiltParts.Part Turned(BuiltParts.Part p)
    {
        var toTheEye = Quaternion.Euler(0f, 180f, 0f);
        return new BuiltParts.Part(p.kind, p.look, p.shape, toTheEye * p.at, p.size, toTheEye * p.turn, p.owner);
    }

    static void ChartOf(SheetCrew crew, string path)
    {
        foreach (var a in crew.asks.board.Where(a => a.sends != Ask.Nowhere && a.state == AskState.Offered).ToList()) crew.asks.Take(a, "ann", crew.Now);
        var drawn = ChartDrawing.Draw(crew.chart, "Raft", asked: AskMarks.Of(crew.asks));
        var picture = new Picture(drawn.width, drawn.height);
        System.Array.Copy(drawn.rgb, picture.rgb, picture.rgb.Length);
        picture.Save(path);
    }
}
