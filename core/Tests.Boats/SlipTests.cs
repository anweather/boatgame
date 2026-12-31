using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The crew's ship growing on the city's slip and her launch (-ship-on-the-slip, #1655): every stage and every day's work within the ship's own triangles and draws and inside the yard's plot; each prop on the ground and against her planks, her keel on its blocks; a walker without Unity goes from the street under her, up into her ribs, her planked hull and her decks; those at work stand on something and not in it; nothing of the yard stands in her way down; the launch the same each time, on every city's slope; what is seen never moves while somebody looks but for one plank; and her story read back, an old one too.
public class SlipTests
{
    static readonly (ShipStage stage, int done)[] Days = All().ToArray();

    static IEnumerable<(ShipStage, int)> All()
    {
        foreach (ShipStage s in Enum.GetValues(typeof(ShipStage)))
            for (int n = 0; n < (s == ShipStage.SailsAndName ? 1 : SlipGrowth.Steps); n++) yield return (s, n);
    }

    static ShipDress Dress(ShipStage stage, int done = 0) => new() { onSlip = true, played = true, age = ShipAge.New, sailsSet = false, oarsDrawn = false, keepsakes = Array.Empty<string>(), stage = stage, done = done };

    static readonly SlipLie[] Lies = { SlipLie.Bench, SlipLie.InAYard(3f, 1f / 24f, 40f, 3.2f), SlipLie.InAYard(5.9f, 0.11f, 40f, 3.2f) };

    static IEnumerable<Vector3> Corners(KitMesh m) => m.skins.SelectMany(k => k.vertices);

    [Test]
    public void EveryDaysWorkIsWithinTheShipsOwnBudget()
    {
        foreach (var (stage, done) in Days)
        {
            var laid = new SlipLaid(Dress(stage, done), SlipLie.Bench);
            if (done is 0 or 7) TestContext.Out?.WriteLine($"{stage} {done}: {laid.Outside} outside in {laid.DrawsOutside} draws, {laid.Inside} inside in {laid.rooms.skins.Count}");
            Assert.Less(laid.Outside, ShipMade.OutsideMost, $"{stage} {done}");
            Assert.Less(laid.Inside, ShipMade.InsideMost, $"{stage} {done}");
            Assert.LessOrEqual(laid.DrawsOutside, SlipLaid.DrawsMost, $"{stage} {done}");
            foreach (var g in ShipMade.Pieces(Dress(stage, done)).SelectMany(p => p.recipe.grown).Concat(SlipYard.Laid(Dress(stage, done), SlipLie.Bench).grown)) Assert.IsTrue(CityLooks.Known(g.look), g.look);
        }
    }

    [Test]
    public void TheYardLiesInsideItsPlot()
    {
        foreach (var (stage, done) in Days)
            foreach (var v in Corners(new SlipLaid(Dress(stage, done), SlipLie.Bench, true).yard))
            {
                Assert.LessOrEqual(Mathf.Abs(v.x), 8.01f, $"{stage} {done}: {v}");
                Assert.LessOrEqual(v.z, SlipLie.Bench.headEnds, $"{stage} {done}: {v}");
            }
    }

    [Test]
    public void EveryPropStandsOnTheGroundAndHoldsHerSide()
    {
        for (int k = 0; k < SlipLaunch.Props; k++)
        {
            var (foot, head) = SlipYard.PropLine(k);
            Assert.AreEqual(SlipYard.G, foot.y, 1e-3f);
            Assert.AreEqual(head.x, ShipMadeHull.SideAt(head.z, head.y, Mathf.Sign(head.x)).x, 0.12f, $"prop {k} short of her");
            Assert.Greater(Mathf.Abs(foot.x), Mathf.Abs(head.x), "a prop leans in on her");
            float up = Mathf.InverseLerp(foot.y, head.y, SlipYard.Lower), at = Mathf.Abs(Mathf.Lerp(foot.x, head.x, up));
            Assert.IsTrue(head.y < SlipYard.Lower || at < SlipYard.SideOf(head.z) - 0.1f, $"prop {k} through the staging");
        }
        foreach (float z in SlipYard.BlocksAt()) Assert.Greater(SlipYard.KeelUnder(z), SlipYard.G + 0.4f, "no room for a block");
    }

    [Test]
    public void HerFramesGoUpFromAmidshipsAndHerPlanksFromTheKeel()
    {
        Assert.Less(Mathf.Abs(SlipGrowth.Frames[0]), 1f);
        for (int n = 1; n < SlipGrowth.Planks.Length; n++) Assert.GreaterOrEqual(SlipGrowth.Planks[n].strake, SlipGrowth.Planks[n - 1].strake);
        int last = -1, frames = -1;
        foreach (var (stage, done) in Days)
        {
            Assert.GreaterOrEqual(SlipGrowth.PlanksOn(Dress(stage, done)), last);
            Assert.GreaterOrEqual(SlipGrowth.FramesUp(Dress(stage, done)), frames);
            last = SlipGrowth.PlanksOn(Dress(stage, done));
            frames = SlipGrowth.FramesUp(Dress(stage, done));
        }
        Assert.AreEqual(SlipGrowth.Planks.Length, last);
        for (int n = 0; n < SlipGrowth.Planks.Length; n += 9) Assert.Greater(SlipLaid.Triangles(SlipLaid.PlankNumbered(n)), 0, $"plank {n}");
    }

    static bool Goose(ShipDress d) => ShipMade.Pieces(d).Any(p => p.recipe.grown.SelectMany(g => g.vertices).Any(v => v.z > 16.9f && Mathf.Abs(v.y - 2.1f) < 0.35f && Mathf.Abs(v.x) < 0.3f && v.y < 2.4f));

    [Test]
    public void HerGooseGoesUpLast()
    {
        foreach (var (stage, done) in Days) Assert.AreEqual(stage == ShipStage.SailsAndName, Goose(Dress(stage, done)), $"{stage} {done}");
        Assert.IsTrue(ShipMade.Pieces(Dress(ShipStage.DeckAndMasts, 7)).Exists(p => p.name == "goose in the crane"));
    }

    sealed class Walker
    {
        const float Cell = 0.2f, Up = 0.35f, Down = 0.45f, Round = 0.24f, Head = 1.7f;
        readonly List<SlipSolid> floors, walls;

        public Walker(ShipDress d)
        {
            var all = SlipWalk.Of(d);
            floors = all.FindAll(s => s.floor);
            walls = all.FindAll(s => !s.floor);
        }

        IEnumerable<float> Grounds(float x, float z)
        {
            yield return SlipYard.G;
            foreach (var f in floors) if (f.TopAt(x, z) is { } y) yield return y;
        }

        bool Clear(Vector3 feet)
        {
            foreach (var w in walls)
                for (float up = 0.4f; up < Head; up += 0.25f)
                    if ((w.at - feet).sqrMagnitude < 40f && w.Holds(feet + Vector3.up * up, Round)) return false;
            foreach (var f in floors)
                if (f.TopAt(feet.x, feet.z) is { } y && y > feet.y + Up && y - 0.12f < feet.y + Head) return false;
            return true;
        }

        public HashSet<(int, int, int)> From(Vector3 start)
        {
            var seen = new HashSet<(int, int, int)>();
            var queue = new Queue<Vector3>();
            void Add(Vector3 p)
            {
                if (seen.Add((Mathf.RoundToInt(p.x / Cell), Mathf.RoundToInt(p.z / Cell), Mathf.RoundToInt(p.y / 0.3f)))) queue.Enqueue(p);
            }
            Add(start);
            while (queue.Count > 0)
            {
                var p = queue.Dequeue();
                foreach (var (dx, dz) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
                {
                    float x = Mathf.RoundToInt(p.x / Cell + dx) * Cell, z = Mathf.RoundToInt(p.z / Cell + dz) * Cell;
                    if (Mathf.Abs(x) > 8f || z > 23f || z < -16f) continue;
                    float best = float.NaN;
                    foreach (float y in Grounds(x, z)) if (y <= p.y + Up && y >= p.y - Down && (float.IsNaN(best) || y > best)) best = y;
                    var to = new Vector3(x, best, z);
                    if (!float.IsNaN(best) && Clear(to)) Add(to);
                }
            }
            return seen;
        }

        public static bool Reached(HashSet<(int, int, int)> seen, Vector3 at) => seen.Any(c => new Vector2(c.Item1 * Cell - at.x, c.Item2 * Cell - at.z).magnitude < 0.5f && Mathf.Abs(c.Item3 * 0.3f - at.y) < 0.35f);
    }

    static readonly Vector3 Street = new(0.6f, SlipYard.G, 22f);

    [TestCase(ShipStage.Keel, 0)]
    [TestCase(ShipStage.Ribs, 0)]
    [TestCase(ShipStage.Ribs, 5)]
    [TestCase(ShipStage.Planks, 0)]
    [TestCase(ShipStage.DeckAndMasts, 0)]
    [TestCase(ShipStage.SailsAndName, 0)]
    public void OneWalksRoundHerUnderHerAndIntoHer(ShipStage stage, int done)
    {
        var seen = new Walker(Dress(stage, done)).From(Street);
        void Gets(string where, Vector3 at) => Assert.IsTrue(Walker.Reached(seen, at), $"{stage} {done}: nobody can get {where}");
        Gets("to the wright's bench", new Vector3(2.4f, SlipYard.G, 19.4f));
        Gets("past her stern", new Vector3(0.6f, SlipYard.G, -15.2f));
        Gets("under her bow", new Vector3(1.2f, SlipYard.G, 11.8f));
        Gets("under her", new Vector3(1f, SlipYard.G, 1f));
        if (stage == ShipStage.Keel) return;
        Gets("up the first ramp", new Vector3(-5f, SlipYard.Lower, 6f));
        Gets("up the second", new Vector3(-4.9f, SlipYard.Upper, -4f));
        if (stage is ShipStage.Ribs or ShipStage.Planks)
        {
            Gets("down inside her", new Vector3(0f, SlipShip.WalkHigh, -7f));
            Gets("to her bow inside", new Vector3(0f, SlipShip.WalkHigh, 7f));
            return;
        }
        Gets("onto her main deck", new Vector3(1.2f, ShipPlan.MainDeck, 0f));
        Gets("to her wheel deck", new Vector3(1.2f, ShipPlan.WheelDeck, -10f));
        Gets("to her fore deck", new Vector3(1.2f, ShipPlan.ForeDeck, 10f));
        Gets("below", new Vector3(1.1f, ShipPlan.LowerDeck, 2f));
    }

    [Test]
    public void ThoseAtWorkStandOnSomethingAndNotInIt()
    {
        foreach (var (stage, done) in Days)
        {
            var d = Dress(stage, done);
            var solids = SlipWalk.Of(d);
            var folk = SlipFolk.Of(d, 11f);
            Assert.GreaterOrEqual(folk.Count, 4, $"{stage}: nobody at work");
            for (int i = 0; i < folk.Count; i++)
            {
                var p = folk[i].at;
                Assert.IsTrue(Mathf.Abs(p.y - SlipYard.G) < 0.02f || solids.Exists(s => s.floor && s.TopAt(p.x, p.z) is { } y && Mathf.Abs(y - p.y) < 0.1f), $"{stage} {done}: the {folk[i].trade} stands on nothing at {p}");
                foreach (var s in solids) if (!s.floor) Assert.IsFalse(s.Holds(p + Vector3.up * 0.9f, 0.1f), $"{stage} {done}: the {folk[i].trade} stands in {s.name}");
                for (int j = 0; j < i; j++) Assert.Greater((folk[j].at - p).magnitude, 0.6f, $"{stage}: two in one place");
            }
        }
        Assert.IsEmpty(SlipFolk.Of(Dress(ShipStage.Ribs), 23f), "at work by night");
        Assert.AreEqual(1, SlipFolk.Of(Dress(ShipStage.Ribs), 19f).Count, "the wright stays a while");
    }

    [Test]
    public void SheGoesDownByHerselfTheSameEachTime([NUnit.Framework.Range(0, 2)] int which)
    {
        var lie = Lies[which];
        SlipLaunch a = new(lie), b = new(lie);
        float last = -1f;
        for (float t = 0f; t < SlipLaunch.Lasts; t += 0.25f)
        {
            var p = a.At(t);
            Assert.AreEqual(p.at, b.At(t).at);
            Assert.GreaterOrEqual(p.along, last - 0.12f, $"{t}: she comes back up");
            last = p.along;
            if (t < SlipLaunch.Loosed) Assert.Less((p.at - lie.World(Vector3.zero)).magnitude, 0.01f, "she went before the last wedge");
            Assert.Less(Mathf.Abs(p.roll), 9f);
            Assert.Less(Mathf.Abs(p.pitch), 10f);
        }
        TestContext.Out?.WriteLine($"wet at {a.WetAt:0.0} s, afloat at {a.AfloatAt:0.0} s, {a.Fastest:0.0} m/s at the most, {a.Last.along:0} m in all");
        Assert.Less(a.WetAt, a.AfloatAt);
        Assert.Less(a.AfloatAt, 45f);
        Assert.Less(a.Fastest, 6.5f);
        Assert.Less(a.Last.speed, 0.05f, "she never lies still");
        Assert.Less(Mathf.Abs(a.Last.pitch), 0.5f);
        Assert.AreEqual(-ShipPlan.Waterline, a.Last.at.y, 0.06f, "not on her waterline");
        Assert.Less(a.Last.at.z + 14f, lie.FootAt, "her bow still over the ways");
    }

    [Test]
    public void NothingOfTheYardStandsInHerWay()
    {
        foreach (var lie in Lies)
        {
            var launch = new SlipLaunch(lie);
            var yard = Corners(new SlipLaid(Dress(ShipStage.SailsAndName), lie, true).yard).Where(v => v.y > SlipYard.G + 1f && v.z < 13f).Distinct().ToList();
            for (float t = SlipLaunch.Loosed; t < launch.AfloatAt; t += 0.5f)
            {
                var p = launch.At(t);
                var back = Quaternion.Inverse(p.Turn);
                foreach (var v in yard)
                {
                    var q = back * (lie.World(v) - p.at);
                    if (q.z < -13.9f || q.z > 13.6f || q.y > ShipParts.SideTop(q.z) || q.y < HullPlan.BottomAt(ShipPlan.Lines, q.z)) continue;
                    float half = q.y > -0.2f ? ShipParts.Half(q.z) : HullPlan.HalfWidthAt(ShipPlan.Lines, q.z, q.y);
                    Assert.Greater(Mathf.Abs(q.x), half + 0.08f, $"{t:0.0} s: her side meets the yard at {v}");
                }
            }
        }
    }

    [Test]
    public void ThePropsFallOnceAndInOrder()
    {
        for (int k = 0; k < SlipLaunch.Props; k++)
        {
            Assert.AreEqual(0f, SlipLaunch.Fallen(k, SlipLaunch.KnockedAt(k)));
            Assert.AreEqual(1f, SlipLaunch.Fallen(k, SlipLaunch.KnockedAt(k) + 2f), 1e-4f);
            Assert.Less(SlipLaunch.KnockedAt(k) + SlipLaunch.PropFalls, SlipLaunch.Loosed, "a prop still standing when she goes");
        }
    }

    [Test]
    public void SheNeverGrowsWhileSomebodyLooksButByOnePlank()
    {
        var seen = new SlipSeen();
        Assert.IsTrue(seen.Look(ShipStage.Ribs, 2, true, 0.0, true), "she is there when they come");
        for (double t = 1.0; t < SlipGrowth.WatchedEvery; t += 1.0) Assert.IsFalse(seen.Look(ShipStage.Ribs, 6, true, t, true));
        Assert.IsTrue(seen.Look(ShipStage.Ribs, 6, true, SlipGrowth.WatchedEvery + 0.5, true), "no plank for those who stay");
        Assert.AreEqual((ShipStage.Ribs, 2, 1), (seen.stage, seen.done, seen.more));
        Assert.IsFalse(seen.Look(ShipStage.Ribs, 7, false, 100.0, true), "a glance away");
        Assert.IsTrue(seen.Look(ShipStage.Planks, 0, false, 100.0 + SlipGrowth.UnseenFor, true));
        Assert.AreEqual((ShipStage.Planks, 0, 0), (seen.stage, seen.done, seen.more));
        Assert.IsFalse(seen.Look(ShipStage.Planks, 0, true, 900.0, false), "nothing is paid for, and yet a plank");
        Assert.IsFalse(seen.Look(ShipStage.Planks, 0, true, 5000.0, false, false, 2), "she greys under their eyes");
        var first = new SlipSeen();
        first.Look(ShipStage.Keel, 0, true, 0.0, true, true);
        for (double t = 1.0; t < 600.0; t += 1.0) Assert.IsFalse(first.Look(ShipStage.Keel, 3, true, t, true), "her keel comes from nowhere");
        Assert.IsTrue(first.unlaid);
        int with = SlipLaid.Triangles(new SlipLaid(new ShipDress { onSlip = true, played = true, stage = ShipStage.Ribs, done = 2, more = 1 }, SlipLie.Bench).ship);
        Assert.Greater(with, SlipLaid.Triangles(new SlipLaid(new ShipDress { onSlip = true, played = true, stage = ShipStage.Ribs, done = 2 }, SlipLie.Bench).ship));
        Assert.IsTrue(SlipGrowth.Sees(Vector3.zero, Vector3.forward, new Vector3(0f, 0f, 200f)));
        Assert.IsFalse(SlipGrowth.Sees(Vector3.zero, Vector3.back, new Vector3(0f, 0f, 200f)));
        Assert.IsTrue(SlipGrowth.Sees(Vector3.zero, Vector3.back, new Vector3(0f, 0f, 20f)), "under her, whichever way they face");
    }

    [Test]
    public void HerStoryIsReadBackAndAnOldOneToo()
    {
        var s = new ShipStory();
        Assert.IsTrue(s.Launch(4000.25, new Vector3(1234.5f, 2.9f, -88.25f), 214.5f));
        Assert.IsFalse(s.Launch(5000.0, Vector3.zero, 0f), "launched twice");
        var back = ShipStory.Parse(s.Text);
        Assert.AreEqual(s.Text, back.Text);
        Assert.AreEqual((4000.25, new Vector3(1234.5f, 2.9f, -88.25f), 214.5f, false), (back.LaunchedAt, back.RestsAt, back.RestsTurn, back.Wedge));
        Assert.IsTrue(back.TakeTheWedge());
        Assert.IsFalse(back.TakeTheWedge(), "one wedge");
        Assert.IsTrue(ShipStory.Parse(back.Text).Wedge);
        foreach (var k in ShipMade.Keepsakes) back.CallAt(k.gift);
        back.Call("ABCDEFGHIJKL");
        Assert.Less(System.Text.Encoding.UTF8.GetByteCount(back.Text), 400, "more than is sent to the crew (NetBoat, 512 bytes)");
        var old = ShipStory.Parse("1;GREYLAG;bells;0;2;bone");
        Assert.AreEqual((1, false), (old.Gifts.Count, old.Launched));
        Assert.IsFalse(ShipStory.Parse("2;GREYLAG;bells;0").Launched, "one from before the launch");
        foreach (string bad in new[] { "2;A;;0;x;1,2;1", "2;A;;0;nan;1,2,3,4;1", "2;A;;0;5;chalk", "2;;;;;;;;;" }) Assert.DoesNotThrow(() => ShipStory.Parse(bad));
    }

    [Test]
    public void ACutTallyLiesInTwoAndAnUncutOneWhole()
    {
        int Of(int paid, float cutting)
        {
            var w = new ShipWright("the tallies");
            SlipTallies.Lay(w, paid, cutting);
            return w.r.grown.Sum(g => g.triangles.Count / 3);
        }
        for (int k = 0; k < 5; k++) Assert.Less(Of(k, 0f), Of(k + 1, 0f));
        Assert.Greater(Of(2, 0.5f), Of(2, 0f), "the knife");
        for (int k = 0; k < 5; k++) Assert.Less(Mathf.Abs(SlipTallies.At(k).x - SlipYard.Bench.x), 1f, "a tally off the bench");
    }

    [Test]
    public void TheShipOnTheSlipIsLaidAsTheEarlierDayHasHer()
    {
        var seen = new SlipSeen();
        seen.Look(ShipStage.SailsAndName, 4, true, 5000.0, false);
        Assert.IsTrue(seen.Look(ShipStage.Keel, 1, true, 4000.0, true), "even while somebody looks: it is another day");
        Assert.AreEqual(ShipStage.Keel, seen.stage);
        Assert.AreEqual(1, seen.done);
    }
}
