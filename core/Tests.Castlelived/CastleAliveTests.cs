using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The castle town's people as the game has them (#1824): who is kept is who the plan has; they are out by the hour and in at night but for the watch, few in the rain; nobody leaps from place to place; and at a bridge drawn up they wait, nobody on air, and go on when it is down.
public class CastleAliveTests
{
    const float Hour = 200f;
    const int Seed = 1;

    static string Folder
    {
        get
        {
            var at = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
            while (!Directory.Exists(Path.Combine(at.FullName, "unity", "Assets"))) at = at.Parent;
            return Path.Combine(at.FullName, "unity", "Assets", "Resources", CastleKept.Folder);
        }
    }

    static readonly Lazy<CastlePlan> plan = new(() =>
    {
        var made = new CastlePlan(CastleRecipe.Kept("castle"));
        _ = new CastleTown(made);
        return made;
    });

    static readonly Lazy<(List<CastlePerson> folk, List<CastleBeast> beasts)> kept = new(() => CastleKept.Read(File.ReadAllBytes(Path.Combine(Folder, CastleKept.File + ".bytes"))));
    static readonly Lazy<PeopleRows> rows = new(() => new PeopleRows(File.ReadAllText(Path.Combine(Folder, "people.txt")), ""));
    static readonly Lazy<IReadOnlyDictionary<string, PersonFrame>> frames = new(() => PersonFrame.Read(File.ReadAllText(Path.Combine(Folder, "bodies.txt"))));

    static CastleAlive Alive(VillageSky sky = null, params CastleAlive.Shut[] shut) => new(Seed, kept.Value.folk, Vector2.zero, rows.Value, frames.Value, Hour, 3, sky, CastleGates.Spans(plan.Value), shut);

    static readonly Lazy<CastleAlive> fair = new(() => Alive());

    static List<int> Seen(CastleAlive a, float hour) => a.life.people.Where(p => a.life.PlaceAt(p, hour * Hour) != null).Select(p => p.index).ToList();

    [Test]
    public void WhoIsKeptIsWhoThePlanHas()
    {
        Assert.That(kept.Value.folk.Count, Is.EqualTo(plan.Value.folk.Count), "make them again: dotnet run --project core/Experiments/E1824 -c Release -- folk unity/Assets/Resources/CastleFolk");
        for (int k = 0; k < kept.Value.folk.Count; k++)
        {
            CastlePerson a = kept.Value.folk[k], b = plan.Value.folk[k];
            Assert.That((a.at - b.at).magnitude + Mathf.Abs(a.high - b.high), Is.LessThan(0.02f), $"{k}, {b.role} {b.act}, at {b.at}");
            Assert.That((a.act, a.role, a.indoors), Is.EqualTo((b.act, b.role, b.indoors)));
        }
        Assert.That(kept.Value.beasts.Count, Is.EqualTo(plan.Value.beasts.Count));
        Assert.That(kept.Value.folk.Count(p => p.way == null), Is.LessThan(20));
    }

    [Test]
    public void TheyAreOutByTheHourAndInAtNightButForTheWatch()
    {
        var a = fair.Value;
        Assert.That(Seen(a, 10.5f).Count, Is.GreaterThan(600));
        foreach (float hour in new[] { 0.5f, 2.5f, 4.8f })
            Assert.That(Seen(a, hour).All(i => a.cast[i].role == CastleRole.Guard || a.cast[i].from is > 0f and < 5.5f), Is.True, $"somebody is about at {hour}");
        Assert.That(Seen(a, 2.5f).Count, Is.InRange(12, 40));
        foreach (string room in new[] { "the inn", "the smithy", "the bakery", "a noble house", "the great hall", "the library", "the kitchen" })
            Assert.That(a.cast.Where((p, i) => p.room == room && a.life.PlaceAt(a.life.people[i], 12.6f * Hour) != null).Count(), Is.GreaterThan(0), $"nobody is in {room} at noon");
        Assert.That(a.cast.Where((p, i) => p.room == "the inn" && a.life.PlaceAt(a.life.people[i], 20.5f * Hour) != null).Count(), Is.GreaterThan(7), "the inn is empty in the evening");
    }

    [Test]
    public void FewAreOutInTheRain()
    {
        var wet = Alive(VillageSky.Shower((13.9f * Hour, 14f * Hour, 16f * Hour)));
        int Outside(CastleAlive a, float hour) => Seen(a, hour).Count(i => !a.cast[i].indoors);
        TestContext.Out.WriteLine($"{Outside(fair.Value, 15.2f)} out of doors at 15:12 on a fair day, {Outside(wet, 15.2f)} in the rain, {Outside(wet, 17.3f)} after it");
        Assert.That(Outside(wet, 15.2f), Is.LessThan(Outside(fair.Value, 15.2f) * 0.3f));
        Assert.That(Outside(wet, 17.3f), Is.GreaterThan(Outside(fair.Value, 17.3f) * 0.8f));
        Assert.That(Seen(wet, 15.2f).Count(i => wet.cast[i].indoors), Is.GreaterThan(30));
    }

    [Test]
    public void NobodyLeapsFromPlaceToPlace()
    {
        var a = fair.Value;
        foreach (var p in a.life.people)
        {
            Vector3? last = null;
            for (float t = 5f * Hour; t < 23f * Hour; t += 2.5f)
            {
                var now = a.life.PlaceAt(p, t);
                if (now is { } at && last is { } was) Assert.That((at - was).magnitude, Is.LessThan(2.5f * 2.2f + 0.6f), $"{a.cast[p.index].role} {p.index} ({a.cast[p.index].act}) at {t / Hour:F2}, {was} to {at}");
                last = now;
            }
        }
    }

    [Test]
    public void AFriendToldOfTheBridgesSeesTheSamePeopleWaitAndGoOn()
    {
        const double dawn = 40000.0;
        CastleBridges host = new(CastleGates.Spans(plan.Value).Length), friend = new(host.all.Length);
        var hands = new int[host.all.Length];
        int gate = 0, far = 0, seen = 0;
        CastleAlive At(CastleBridges b, float t) => Alive(null, CastleGates.ShutToday(b.Shuts(), dawn + t, t).ToArray());
        foreach (var (from, until, held) in new[] { (9f * Hour, 9f * Hour + 14f, 1), (9f * Hour + 14f, 9.5f * Hour, 0), (9.5f * Hour, 9.5f * Hour + 9f, 1) })
        {
            hands[gate] = held;
            for (float t = from; t < until; t += 0.05f) host.Step(dawn + t, 0.05f, hands, _ => false);
            Assert.That(friend.Hears(host.Text()), Is.True);
            float asked = until + 1f;
            CastleAlive a = At(host, asked), b = At(friend, asked + 37.4f);
            for (float t = asked; t < asked + 0.5f * Hour; t += 5f)
                foreach (var p in a.life.people)
                {
                    Vector3? one = a.life.PlaceAt(p, t), other = b.life.PlaceAt(b.life.people[p.index], t);
                    seen++;
                    if (one.HasValue != other.HasValue || one is { } x && other is { } y && (x - y).magnitude > 0.5f) far++;
                }
        }
        TestContext.Out.WriteLine($"{far} of {seen} looks at somebody differ by more than half a metre");
        Assert.That(far, Is.LessThan(seen / 5000));
    }

    [Test]
    public void AtABridgeDrawnUpTheyWaitAndThenGoOn()
    {
        var spans = CastleGates.Spans(plan.Value);
        const float from = 9f * Hour, to = 9.6f * Hour;
        int crossed = 0, waited = 0, over = 0;
        for (int g = 0; g < spans.Length; g++)
        {
            var a = Alive(null, new CastleAlive.Shut(g, from, to));
            for (float t = from + 16f; t < to; t += 3f) Assert.That(a.On(g, t), Is.False, $"somebody walks on air at gate {g}, {t / Hour:F2}");
            for (float t = 8f * Hour; t < 9f * Hour; t += 3f) if (fair.Value.On(g, t)) crossed++;
            for (float t = to; t < to + Hour; t += 3f) if (a.On(g, t)) over++;
            waited += a.life.people.Count(p => p.stays.Any(s => s.post != null && s.post.place.StartsWith("castle bridge")));
            foreach (var p in a.life.people)
                for (int k = 1; k < p.stays.Count; k++) Assert.That(p.stays[k].from, Is.GreaterThanOrEqualTo(p.stays[k - 1].to - 0.01f), $"{p.index} is in two places");
        }
        TestContext.Out.WriteLine($"{crossed} times somebody on a leaf before, {waited} wait, {over} times somebody on it after");
        Assert.That(waited, Is.GreaterThan(3));
        Assert.That(over, Is.GreaterThan(3));
    }

    [Test]
    public void EverybodyIsSeenDoingWhatTheyDo()
    {
        var a = fair.Value;
        foreach (string act in new[] { CastleFolk.Guarding, CastleFolk.Loosing, "hammering", "sweeping", "stirring a pot", "twisting cord, on a seat" })
        {
            var one = a.life.people.First(p => a.cast[p.index].act == act);
            int at = 0;
            for (float t = 14f * Hour; t < 14f * Hour + 120f; t += 5f) if (a.life.Now(one, t).act?.name == act) at++;
            Assert.That(at, Is.GreaterThan(9), act);
        }
        var market = a.life.people.Where(p => (a.cast[p.index].at - new Vector2(165f, 5f)).magnitude < 28f).ToList();
        Assert.That(market.Count(p => a.life.PlaceAt(p, 10.5f * Hour) != null), Is.GreaterThan(35));
        Assert.That(market.Count(p => Enumerable.Range(0, 12).Any(k => a.life.Now(p, 10.5f * Hour + k * 6f).speaks)), Is.GreaterThan(8), "nobody in the market says a word");
    }

    [Test]
    public void ItsBeastsStayByTheirPlaces()
    {
        var herd = new CastleHerd(kept.Value.beasts, plan.Value.ground.High, Vector2.zero, Seed, 3, Hour);
        Assert.That(herd.all.Count, Is.GreaterThan(80));
        int moved = 0;
        for (int k = 0; k < herd.all.Count; k++)
        {
            var home = kept.Value.beasts[k].at;
            for (float h = 7f; h < 18f; h += 1.7f)
            {
                var at = herd.Pose(k, h * Hour).at;
                float off = new Vector2(at.x - home.x, at.z - home.z).magnitude;
                if (off > 0.5f) moved++;
                Assert.That(off, Is.LessThan(9.5f));
                Assert.That(at.y, Is.EqualTo(plan.Value.ground.High(new Vector2(at.x, at.z))).Within(0.6f));
            }
        }
        Assert.That(moved, Is.GreaterThan(herd.all.Count));
    }
}
