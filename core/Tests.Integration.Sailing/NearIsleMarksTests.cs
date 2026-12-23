// The near isle's leading marks sailed by (#1571, D61): the core's raft, steered by nothing but the bearings of the tern and the fish, comes in through the gap from either side of it with the wind on any side a raft can come in with (not from downwind of the line with the wind on its beam, nor in a strong wind on the beam); steered for the tern alone from the side, it is over the reef.
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable]
public class NearIsleMarksTests
{
    static QuickRun.MarkedWay way;

    [OneTimeSetUp]
    public void Laid()
    {
        var plan = new NearIsleLaid().Plan;
        way = new QuickRun.MarkedWay { toWorld = p => plan.site.At(p.x, p.y), toWay = plan.site.Local, ground = plan.Ground, far = NearVillageMade.Summit, near = new Vector2(0f, NearTern.FishAt), reefAt = NearIsleFinds.GapAt, inside = 100f };
        _ = plan.Ground(Vector2.zero);
    }

    static List<QuickRun.Marks> Sailed(IEnumerable<(float aside, float out_, float windOff, float wind, bool marks)> all)
    {
        var list = all.ToList();
        var got = new QuickRun.Marks[list.Count];
        Parallel.For(0, list.Count, new ParallelOptions { MaxDegreeOfParallelism = 4 }, i => got[i] = QuickRun.InByTheMarks(way, list[i].aside, list[i].out_, list[i].windOff, list[i].wind, list[i].marks));
        foreach (var m in got) TestContext.Out?.WriteLine(m.line);
        return got.ToList();
    }

    static readonly (float off, float aside)[] Ways = { (0f, 0f), (0f, 160f), (45f, 0f), (45f, 160f), (45f, -160f), (-45f, 160f), (-45f, -160f), (70f, 0f), (70f, 160f), (-70f, 0f), (-70f, -160f), (85f, 0f), (85f, 160f), (-85f, 0f), (-85f, -160f) };

    [Test]
    public void TheFishKeptUnderTheTernBringsARaftThroughTheGap()
    {
        var all = Sailed((from w in Ways select (w.aside, 620f, w.off, 2f, true)).Concat(new[] { (160f, 620f, 45f, 1f, true), (-160f, 620f, 45f, 3f, true) }));
        Assert.IsEmpty(all.Where(m => !m.across || m.touched || Mathf.Abs(m.off) > NearIsleFinds.GapHalf - 4f).Select(m => m.line));
    }

    [Test]
    public void WhereARaftCannotKeepThem()
    {
        var all = Sailed(new[] { (-160f, 620f, 70f, 2f, true), (0f, 620f, 70f, 3f, true) });
        Assert.IsFalse(all[0].across || all[0].touched, "downwind of the line with the wind on the beam it never gets up to it, and stays outside");
        Assert.IsTrue(all[1].touched, "a strong wind on the beam sets it over the reef, and the marks open as it goes");
    }

    [Test]
    public void SteeredForTheTernAloneFromTheSideItIsOverTheReef()
    {
        var all = Sailed(from off in new[] { 0f, 45f, -45f } from aside in new[] { 160f, -160f } select (aside, 620f, off, 2f, false));
        Assert.IsTrue(all.All(m => m.across));
        Assert.GreaterOrEqual(all.Count(m => m.touched), 4, "most of them touch");
    }
}
