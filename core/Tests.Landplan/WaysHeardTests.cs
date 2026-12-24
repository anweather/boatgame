// How a sound comes round the corners of the city in the cave and the two ways to it (WaysHeard over HollowEarshot): from the ledge the market is heard as it lies; from far back in the ways it is still heard, softer, duller and from the way that leads there and never through the rock; the river's race and its fall are heard before one is in them; where the rock is close is known. Then the places where tools/sound/in-play listens (hollow-comes.json, beside it): how every sound of the city's list comes to each, kept so that the renderer needs no rock; with BOAT_KEEP_COMES set it writes the file again, without it holds the file to the rock.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class WaysHeardTests
{
    static readonly HollowWays ways = new();
    static readonly WaysHeard heard = HollowEarshot.Of(ways);
    static readonly Vector3 market = new(8f, 5f, 22f);

    static double[] From(Vector3 ear, Vector3 at)
    {
        heard.Comes(at);
        heard.Step(ear);
        heard.Wait();
        heard.Step(ear);
        heard.Wait();
        return heard.Comes(at);
    }

    static Vector3 InTheWays(string passage, float along, float up = 1.4f)
    {
        var points = ways.rock.net.Named(passage).points;
        var p = points[Mathf.RoundToInt(along * (points.Length - 1))];
        return HollowWays.ToHall(p.at + Vector3.up * (p.deep + Mathf.Min(up, p.high * 0.5f)));
    }

    [Test]
    public void FromTheLedgeTheMarketIsHeardAsItLies()
    {
        var ledge = new Vector3(-105.4f, 31.6f, -57.4f);
        var come = From(ledge, market);
        TestContext.Out.WriteLine($"{heard.Points} places; from the ledge {string.Join(" ", come.Select(v => v.ToString("0.00")))}");
        Assert.IsNotNull(come);
        Assert.AreEqual(Vector3.Distance(ledge, market), come[0], 12f);
        Assert.Greater(come[2], 0.7);
    }

    [Test]
    public void BackInTheWaysTheTownGrowsAsOneComes()
    {
        var rows = new List<(string at, double[] come)>();
        foreach (var (passage, point) in new[] { ("the low arch", 0.5f), ("the chimney", 0.1f), ("the upper chimney", 0.5f), ("the breathing crack", 0.2f), ("the breathing crack", 0.8f), ("the glow", 0.5f) }) rows.Add((passage + " " + point, From(InTheWays(passage, point), market)));
        foreach (var (at, come) in rows) TestContext.Out.WriteLine($"{at}: {(come == null ? "nothing" : string.Join(" ", come.Select(v => v.ToString("0.00"))))}");
        foreach (var (at, come) in rows) Assert.IsNotNull(come, at);
        for (int i = 1; i < rows.Count; i++) Assert.LessOrEqual(rows[i].come[0], rows[i - 1].come[0] + 1f, rows[i].at);
        Assert.Greater(rows[^1].come[2], rows[0].come[2]);
        Assert.Greater(rows[0].come[1], rows[^1].come[1]);
    }

    [Test]
    public void FromFarInItComesByTheWayAndNotThroughTheRock()
    {
        var ear = InTheWays("the breathing crack", 0.4f);
        var come = From(ear, market);
        var toward = (new Vector3((float)come[3], (float)come[4], (float)come[5]) - ear).normalized;
        float free = 0f;
        for (float gone = 0f; gone < 3f; gone += 0.25f)
        {
            if (ways.Air(HollowWays.ToWays(ear + toward * gone)) <= 0f) break;
            free = gone;
        }
        Assert.Greater(free, 0.7f);
        Assert.Greater(come[0], Vector3.Distance(ear, market));
    }

    [Test]
    public void TheRaceAndTheFallAreHeardBeforeOneIsInThem()
    {
        Vector3 race = HollowWays.ToHall(new Vector3(172f, 3f, -102f)), fall = HollowWays.ToHall(new Vector3(161f, 0f, -44f));
        var bay = From(InTheWays("the bay", 0.6f), fall);
        var fork = From(InTheWays("the quiet arm", 0f), fall);
        var before = From(InTheWays("the quiet arm", 0.3f), race);
        foreach (var c in new[] { bay, fork, before }) TestContext.Out.WriteLine(string.Join(" ", c.Select(v => v.ToString("0.00"))));
        Assert.Less(fork[0], 75.0);
        Assert.Greater(bay[0], fork[0]);
        Assert.Less(before[0], 55.0);
        Assert.Greater(before[2], 0.25);
    }

    [Test]
    public void APlaceNeverAskedBeforeSoundsAsTheOneBesideIt()
    {
        var ledge = new Vector3(-105.4f, 31.6f, -57.4f);
        var here = From(ledge, market);
        Assert.AreSame(here, heard.Comes(market + new Vector3(1f, 0f, 0f)));
        Assert.IsNull(heard.Comes(new Vector3(90f, 9f, -20f)));
        heard.Step(ledge);
        heard.Wait();
        Assert.IsNotNull(heard.Comes(new Vector3(90f, 9f, -20f)));
        Assert.AreNotSame(here, heard.Comes(market + new Vector3(1f, 0f, 0f)));
    }

    [Test]
    public void TheRockIsCloseInASqueezeAndFarInTheHall()
    {
        float At(Vector3 p) => HollowEarshot.CloseAt(ways, p);
        Assert.Greater(At(InTheWays("the squeeze", 0.5f)), 0.9f);
        Assert.That(At(InTheWays("the canyon", 0.5f)), Is.InRange(0.7f, 1f));
        Assert.AreEqual(0f, At(new Vector3(-20f, 14f, 10f)));
    }

    [Test]
    public void TheTownStandsWithoutTheWaysToo()
    {
        var alone = HollowEarshot.Of(null);
        alone.Comes(market);
        alone.Step(new Vector3(-120.6f, 31.5f, -87f));
        alone.Wait();
        var come = alone.Comes(market);
        Assert.IsNotNull(come);
        Assert.Greater(come[0], Vector3.Distance(new Vector3(-120.6f, 31.5f, -87f), market));
    }

}

public class HollowComesTests
{
    static readonly (string spot, (string passage, float along)[] stands, Vector3[] at)[] Spots =
    {
        ("crack", new[] { ("the breathing crack", 0.35f) }, null),
        ("ledge", null, new[] { new Vector3(-105.4f, 31.6f, -57.4f) }),
        ("light", null, new[] { new Vector3(16f, 4.6f, 28f) }),
        ("lake", null, new[] { new Vector3(-64f, 3.2f, 34f) }),
        ("river", new[] { ("the bay", 0.9f), ("the quiet arm", 0.05f), ("the quiet arm", 0.25f), ("the quiet arm", 0.45f), ("the quiet arm", 0.65f), ("the quiet arm", 0.85f), ("the race", 0f), ("the race", 0.1f), ("the race", 0.2f), ("the race", 0.35f) }, null),
    };

    static string Root()
    {
        var d = new System.IO.DirectoryInfo(System.AppContext.BaseDirectory);
        while (d != null && !System.IO.Directory.Exists(System.IO.Path.Combine(d.FullName, "core", "Tests.Landplan"))) d = d.Parent;
        return d.FullName;
    }

    static double R(double v) => System.Math.Round(v, 3);

    static SortedDictionary<string, object> Told()
    {
        var ways = new HollowWays();
        var list = System.Text.Json.JsonDocument.Parse(System.IO.File.ReadAllText(System.IO.Path.Combine(Root(), "unity/Assets/Resources/TownSound/hollow.json"))).RootElement.GetProperty("sounds").EnumerateArray().ToArray();
        var whole = new SortedDictionary<string, object>();
        foreach (var (spot, stands, at) in Spots)
        {
            var frames = new List<object>();
            foreach (var ear in at ?? stands.Select(s => { var points = ways.rock.net.Named(s.passage).points; var p = points[Mathf.RoundToInt(s.along * (points.Length - 1))]; return HollowWays.ToHall(p.at + Vector3.up * (p.deep + Mathf.Min(1.4f, p.high * 0.5f))); }).ToArray())
            {
                var heard = HollowEarshot.Of(ways);
                var asked = new Dictionary<string, Vector3>();
                foreach (var s in list)
                {
                    if (s.TryGetProperty("at", out var all))
                        foreach (var p in all.EnumerateArray()) asked[string.Join(" ", p.EnumerateArray().Select(v => v.GetRawText()))] = new Vector3(p[0].GetSingle(), p[1].GetSingle(), p[2].GetSingle());
                }
                foreach (var p in asked.Values) heard.Comes(p);
                heard.Step(ear);
                heard.Wait();
                var draught = ways.rock.Draught(HollowWays.ToWays(ear).x, HollowWays.ToWays(ear).y, HollowWays.ToWays(ear).z);
                frames.Add(new { ear = new[] { R(ear.x), R(ear.y), R(ear.z) }, close = R(HollowEarshot.CloseAt(ways, ear)), draught = R(draught.magnitude), comes = new SortedDictionary<string, double[]>(asked.Where(a => heard.Comes(a.Value) != null).ToDictionary(a => a.Key, a => heard.Comes(a.Value).Select(R).ToArray())) });
            }
            whole[spot] = frames;
        }
        return whole;
    }

    [Test]
    public void TheKeptOnesAreTheRocksOwn()
    {
        string file = System.IO.Path.Combine(Root(), "tools/sound/in-play/hollow-comes.json"), told = System.Text.Json.JsonSerializer.Serialize(Told()).Replace("\"comes\":{", "\n  \"comes\":{").Replace("],\"", "],\n   \"") + "\n";
        if (System.Environment.GetEnvironmentVariable("BOAT_KEEP_COMES") != null) System.IO.File.WriteAllText(file, told);
        Assert.AreEqual(System.IO.File.ReadAllText(file), told, "the rock or the list moved: BOAT_KEEP_COMES=1 dotnet test core/Tests.Landplan --filter HollowComes");
    }
}
