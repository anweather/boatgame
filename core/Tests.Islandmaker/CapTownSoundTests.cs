using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using NUnit.Framework;
using UnityEngine;

// The town in the caps' sounds stand where its own plan has the things that make them (Resources/TownSound/cap-landing.json, laid by tools/sound/town.mjs from cap-spots): when the plan moves, this fails until the sounds are laid again.
public class CapTownSoundTests
{
    static JsonElement Of(string name)
    {
        string file = Path.Combine(IslandsKeptInTheCore.Root(), "unity", "Assets", "Resources", "TownSound", "cap-landing.json");
        return JsonDocument.Parse(File.ReadAllText(file)).RootElement.GetProperty("sounds").EnumerateArray().First(s => s.GetProperty("name").GetString() == name);
    }

    static Vector2 P(JsonElement v) => new(v[0].GetSingle(), v[2].GetSingle());

    static void Stand(string name, params Vector2[] where)
    {
        var at = Of(name).GetProperty("at").EnumerateArray().ToArray();
        Assert.AreEqual(where.Length, at.Length, name);
        for (int i = 0; i < where.Length; i++)
        {
            Assert.Less(Vector2.Distance(where[i], P(at[i])), 0.1f, name);
            Assert.Greater(at[i][1].GetSingle(), CapLandingGround.HeightAt(where[i].x, where[i].y) - 0.05f, name);
        }
    }

    [Test]
    public void TheSoundsStandOnThePlan()
    {
        var p = CapLandingDrawn.Plan;
        Vector2 House(string name) => p.buildings.Find(b => b.household.name == name).at;
        Stand("the market's murmur", CapLanding.MarketAt);
        Stand("single voices at the stalls", p.stalls.Select(s => s.at).ToArray());
        Stand("talk at the wells", p.All(CapUse.Water).Select(o => o.at).ToArray());
        Stand("children on the green", p.All(CapUse.Green).Select(o => o.at).ToArray());
        Stand("the boatyard's adze", p.The("the boat slip").at);
        Stand("the quern stones", House(CapTown.Mill));
        Stand("the inn's talk", House(CapTown.InnName));
        Stand("the lantern works", House(CapTown.WorksName));
    }

    [Test]
    public void EveryBridgeKnocks()
    {
        var spans = CapLandingDrawn.Plan.spans;
        var paths = Of("bridge boards").GetProperty("paths").EnumerateArray().ToArray();
        Assert.AreEqual(spans.Count, paths.Length);
        for (int i = 0; i < paths.Length; i++) Assert.Less(Math.Max(Vector2.Distance(P(paths[i][0]), new Vector2(spans[i].a.x, spans[i].a.z)), Vector2.Distance(P(paths[i][1]), new Vector2(spans[i].b.x, spans[i].b.z))), 0.1f);
    }
}
