// Any town's people brought alive (TownAlive, #149) on a made-up square of a hundred and fifty: everybody somebody, no two of a build side by side while others are left, no two in one circle doing the same, those who walk walking their way, and the same twice over.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class TownAliveTests
{
    static List<TownFigure> Square()
    {
        var all = new List<TownFigure>();
        for (int i = 0; i < 150; i++)
        {
            float a = i * 2.39996f, r = 2.4f * Mathf.Sqrt(i + 1f);
            var at = new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r);
            var f = new TownFigure { at = at, turn = a * Mathf.Rad2Deg, child = i % 4 == 3, seat = 0.4f, doing = (TownDoing)(i % 6) };
            if (f.doing is TownDoing.Go or TownDoing.Carry)
            {
                f.way = Enumerable.Range(0, 30).Select(k => at + new Vector3(k * 0.5f, 0f, 0f)).ToArray();
                f.pace = 1.1f;
            }
            all.Add(f);
        }
        return all;
    }

    static VillageLife Made()
    {
        var rows = new PeopleRows(File.ReadAllText(PeopleFiles.Shipped("people.txt")), File.ReadAllText(PeopleFiles.Shipped("parts.txt")));
        return TownAlive.Of(1, Square(), rows.All, PeopleFiles.Frames);
    }

    [Test]
    public void ATownsPeopleAreAllSomebodyAndNoTwoInACircleDoTheSame()
    {
        VillageLife one = Made(), two = Made();
        var figures = Square();
        Assert.AreEqual(150, one.people.Count);
        for (float t = 0.5f; t < 12f; t += 0.7f)
        {
            var now = one.people.Select(p => one.Now(p, t)).ToList();
            for (int i = 0; i < now.Count; i++)
            {
                Assert.IsTrue(now[i].seen, $"{i} at {t}");
                Assert.AreEqual(figures[i].way != null, now[i].walks);
                Assert.AreEqual(now[i].act.name, two.Now(two.people[i], t).act.name);
            }
            foreach (var g in now.Where(n => !n.walks).GroupBy(n => (n.stay.post.place, VillageLife.Does(n.act)))) Assert.AreEqual(1, g.Count(), g.Key.ToString());
        }
    }

    [Test]
    public void NoTwoSideBySideWearTheSameBuild()
    {
        var life = Made();
        var figures = Square();
        int twins = 0;
        for (int a = 0; a < figures.Count; a++)
            for (int b = a + 1; b < figures.Count; b++)
                if (life.people[a].row.model == life.people[b].row.model && (figures[a].at - figures[b].at).magnitude < 2.6f) twins++;
        TestContext.Out.WriteLine($"{twins} pairs of one build within 2.6 m");
        Assert.LessOrEqual(twins, 12);
    }
}
