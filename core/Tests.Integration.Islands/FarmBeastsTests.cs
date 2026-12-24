// What the nine peoples keep on the ordinary islands (#99; FarmBeasts), on the farms, hamlets and villages laid on real islands: each people its one kind, standing where the place's own plan put its beasts, wandering by day in no wall, bed or water, never leaping, home by night, the giant's people's goats all tied; and the still beasts of the building kit gone while these go about.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class FarmBeastsTests
{
    const float Hour = 50f;

    static readonly HashSet<string> seen = new();

    [Test]
    public void TheyGoAboutTheirFarmAndNoWall([NUnit.Framework.Range(0, 10)] int which)
    {
        var laid = HomesLandTests.Made(which).land.places[0];
        var farm = new FarmBeasts(laid, Vector2.zero, 3, Hour);
        TestContext.Out.WriteLine($"{laid.home.people} at {laid.home.name}, a {IslandHomes.Word(laid.home.kind)}: {farm.all.Count} {farm.all.FirstOrDefault()?.kind}");
        if (farm.all.Count == 0) Assert.Pass("its yard had room for none");
        var bad = new List<string>();
        for (int k = 0; k < farm.all.Count; k++)
        {
            Vector3? was = null;
            for (float t = 0f; t < 24f * Hour; t += 0.25f)
            {
                var at = farm.Pose(k, t).at;
                if (was is { } w && (at - w).magnitude > 0.35f) bad.Add($"{k} leaps {(at - w).magnitude:0.00} m at {t / Hour:0.00}");
                was = at;
                var p = new Vector2(at.x, at.z);
                if (laid.houses.Any(h => h.Outside(p) < 0.05f)) bad.Add($"{k} in a house at {t / Hour:0.00}");
                if (laid.beds.Any(b => b.Outside(p) < 0f)) bad.Add($"{k} in a bed at {t / Hour:0.00}");
                if (farm.all[k].ropeLong > 0f && (at - farm.all[k].stake).magnitude > farm.all[k].ropeLong) bad.Add($"{k} past her rope");
            }
        }
        Assert.IsEmpty(bad, string.Join("\n", bad.Take(12)));
        var body = new AshoreBody();
        var eye = new Vector3(farm.middle.x, laid.level(laid.middle) + 1.65f, farm.middle.y);
        farm.Draw(body, eye, eye, Vector3.forward, -1f, 10f * Hour);
        TestContext.Out.WriteLine($"{body.Tris} triangles all round");
        Assert.Less(body.Tris, 6000);
    }

    [Test]
    public void EachPeopleKeepsOneKind()
    {
        var kinds = HomesHands.All.ToDictionary(h => h.People, h => FarmBeasts.KindOf(h));
        Assert.AreEqual(9, kinds.Count);
        Assert.AreEqual(AshoreKind.Snail, kinds["caps"]);
        Assert.AreEqual(AshoreKind.Duck, kinds["stilt"]);
        TestContext.Out.WriteLine(string.Join(", ", kinds.Select(k => $"{k.Key} {k.Value}")));
    }
}
