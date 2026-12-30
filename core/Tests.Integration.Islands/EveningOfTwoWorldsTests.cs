// An evening played between two worlds in one process (brief 603; OneWorld): the friend joins at five with a world of their own behind them; for three hours of the game both do different things (the dog, talk, the board, the rafts, a swim, a landing on the near island, a city's doors, an egg, the hens); the host leaves with a hen in the arms, the friend goes on alone, and the host joins the friend in the middle of the dog's fetch. After every step the two are set side by side, and every difference is written with what a player would see. At the end each one's own save brings back their own.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable, Category("Long")]
public class EveningOfTwoWorldsTests
{
    const string Host = "player 11", Friend = "player 22";
    const float Settles = 24f;
    static readonly Vector2 Mawas = new(101146f, 24585f), Rik = new(-40000f, 18000f);
    static readonly (Vector2, int)[] doorways = { (Mawas, 4), (Mawas, 9), (Rik, 12) };
    const long NearIsle = 77, FarIsle = 78;

    bool madeWas;
    PersonActing acting;
    PeopleRows rows;
    IReadOnlyDictionary<string, PersonFrame> frame;
    OneWorld host, friend, alone;
    readonly List<string> book = new(), wrong = new();
    readonly HashSet<int> afloat = new();

    static string People(params string[] parts)
    {
        var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (!Directory.Exists(Path.Combine(d.FullName, "unity", "Assets", "Boat", "People"))) d = d.Parent;
        return Path.Combine(d.FullName, "unity", "Assets", "Boat", "People", Path.Combine(parts));
    }

    [OneTimeSetUp]
    public void Made()
    {
        madeWas = HomeVillageLaid.Made;
        HomeVillageLaid.Made = true;
        rows = new PeopleRows(File.ReadAllText(People("people.txt")), File.ReadAllText(People("parts.txt")));
        frame = PersonFrame.Read(File.ReadAllText(People("bodies.txt")));
        var moves = new PersonMoves();
        foreach (var f in Directory.GetFiles(People("Moves"), "*.bytes")) moves.Add(Path.GetFileNameWithoutExtension(f), File.ReadAllBytes(f));
        acting = new PersonActing(moves);
    }

    [OneTimeTearDown]
    public void AsItWas() => HomeVillageLaid.Made = madeWas;

    OneWorld World_(string player, float hour)
    {
        var alive = HomeVillageAlive.Of(IslandPlan.Home(1), rows, frame, 0, DaySky.Fair(), at => "Isle" + (int)Mathf.Abs(at.x));
        float t = alive.SecondsAt(hour);
        var one = new OneWorld(player, new VillageBeasts(alive, true), acting, HomeSea.Of(AskPlaces.Of(1, null)), 60.0 + t, t);
        one.feet[0] = alive.plan.site.middle + new Vector2(30f, 0f);
        return one;
    }

    void Runs(float seconds)
    {
        for (float s = 0f; s < seconds; s += OneWorld.Tick)
        {
            if (alone != host) host.Step();
            if (alone != friend) friend.Step();
        }
    }

    void Until(string what, System.Func<bool> comes, float most)
    {
        for (float s = 0f; !comes(); s += OneWorld.Tick)
        {
            Assert.Less(s, most, what);
            Runs(OneWorld.Tick);
        }
    }

    void Same(string when, params string[] known)
    {
        Runs(Settles);
        Compared(when, known);
    }

    void Compared(string when, params string[] known)
    {
        var all = OneWorld.Differs(host, friend, doorways);
        book.Add($"{Clock} {when}: {(all.Count == 0 ? "the same" : string.Join("; ", all))}");
        TestContext.Out?.WriteLine(book[^1]);
        wrong.AddRange(all.Where(d => !known.Any(d.StartsWith)).Select(d => $"{when}: {d}"));
        wrong.AddRange(known.Where(k => !all.Any(d => d.StartsWith(k))).Select(k => $"{when}: {k} is no longer different, take it out of what is known"));
    }

    string Clock
    {
        get
        {
            float hour = friend.beasts.alive.HourAt(friend.t);
            return $"{(int)hour:00}:{(int)(hour % 1f * 60f):00}";
        }
    }

    void Walks(int who, Vector2 to) => host.feet[who] = friend.feet[who] = to;

    static Ask Job(OneWorld m, bool gathers = false) => m.asks.board.First(a => a.archetype == "gather" == gathers && a.state == AskState.Offered);

    static TradeDeed Token(string id) => new(TradeAct.Token, HomeSea.Home, id, 0, 0, 0, 0);

    static void Lived(OneWorld m, int from, int raft, Vector2 city, int doorway, long egg)
    {
        for (int k = 0; k < 3; k++) m.shores.Hears(new ShoreTold { from = from + k, to = from + k + 1, biome = "palms", sign = "smoke at dusk", toward = new Vector2(from, 5f) });
        m.words.Done("been/" + from, 0);
        m.rafts.Set(raft, m.player);
        m.doors.Keep(city, doorway, true, 1);
        m.Egg(egg, true, default);
        m.Egg(egg, false, new Vector2(500f, 0f));
        m.asks.Home.chest.MoveCoins(m.asks.Purse(m.player), 20 + raft, "earned before");
        for (int k = 0; k < 9; k++) m.chart.Look(IslandPlan.Home(1).DockHead + new Vector2(from * 3f, k * 40f), 2.5f, 200000f);
    }

    int Talked(int who, float most)
    {
        var alive = host.beasts.alive;
        var one = who == 0 ? host : friend;
        for (float s = 0f; s < most; s += OneWorld.Tick)
        {
            if (one.talks == null)
                for (int i = 0; i < alive.life.people.Count && one.talks == null; i++)
                {
                    var n = host.talking.shown.Now(i, host.t, null);
                    if (!n.seen || n.walks || n.act.posture != Posture.Stand || host.talking.shown.Talks(i)) continue;
                    var ahead = new Vector2(Mathf.Sin(n.turn * Mathf.Deg2Rad), Mathf.Cos(n.turn * Mathf.Deg2Rad));
                    var at = new Vector2(n.at.x, n.at.z) + ahead * 1.6f;
                    one.talks = new Hearer { id = who, at = at, facing = -ahead, waving = true };
                    Walks(who, at);
                }
            Runs(OneWorld.Tick);
            int by = host.talking.TalksWith(who);
            if (by >= 0) return by;
            if (s % 8f > 7.5f) one.talks = null;
        }
        Assert.Fail("nobody talked");
        return -1;
    }

    void Catches(OneWorld by, int hen)
    {
        int which = by.beasts.all.IndexOf(by.beasts.OutHens[hen]);
        Vector2 At() => host.beasts.HensOut.said.hens[hen].At(host.world);
        for (int tries = 0; tries < 40; tries++)
        {
            Walks(by.me, At() - HensOut.Toward(host.beasts.HensOut.said.hens[hen].Facing(host.world)) * 0.8f);
            by.Hand(which, true);
            Runs(0.75f);
            if (host.beasts.HensOut.said.hens[hen] is { does: HenDoes.Held } h && h.who == by.me) return;
        }
        Assert.Fail($"{by.player} could not catch hen {hen + 1}");
    }

    [Test]
    public void AWholeEveningIsTheSameForBothAndEachHasTheirOwnBack()
    {
        host = World_(Host, 16.6f);
        friend = World_(Friend, 16.6f);
        Lived(host, 3, 0, Mawas, 4, NearIsle);
        Lived(friend, 40, 0, Mawas, 9, FarIsle);
        afloat.Add(0);
        string[] hosts = host.Saved(), friends = friend.Saved();
        var dog = new Vector2(host.beasts.dogLies.x, host.beasts.dogLies.z);
        var toSea = host.beasts.alive.plan.site.toSea;
        foreach (bool take in new[] { true, false })
        {
            host.Hand(host.beasts.all.IndexOf(host.beasts.goats[1]), take);
            friend.Hand(friend.beasts.all.IndexOf(friend.beasts.goats[0]), take);
            Runs(2f);
        }
        var nut = host.things.Comes(LooseWays.Id(501), LooseWays.Of((int)LooseKind.Coconut), new Vector3(dog.x, 0.09f, dog.y) - new Vector3(toSea.x, 0f, toSea.y) * 6f, default);
        nut.b = nut.a;
        Assert.Greater(OneWorld.Differs(host, friend, doorways).Count, 8, "two worlds");

        friend.Joins(host);
        Walks(1, dog - toSea * 0.8f);
        friend.Hand(friend.beasts.all.IndexOf(friend.beasts.dog), true);
        Runs(6f);
        Assert.AreEqual(1, host.beasts.HandsOnHim, "the friend's hand is on the old dog");
        Compared("the friend has joined, a hand on the dog");
        friend.Hand(friend.beasts.all.IndexOf(friend.beasts.dog), false);
        Same("a while after");

        var lies = host.things.things[0];
        Walks(1, new Vector2(lies.a.x, lies.a.z));
        Assert.IsTrue(friend.things.Take(friend.things.Find(lies.id), 0, ThingGrip.Right, friend.Hands(1).chest, friend.world));
        Runs(1f);
        Compared("the friend has the coconut in the hand");
        friend.things.LetGo(friend.things.Find(lies.id), friend.Hands(1).right, new Vector3(-4f, 4f, 0f), friend.world);
        Runs(3f);
        Compared("and has thrown it");

        int by = Talked(1, 60f);
        Runs(1f);
        Compared($"the friend talks with {host.beasts.alive.Folk.people[by].name}");
        Assert.AreEqual(by, friend.talking.TalksWith(1));
        Runs(5f);
        int other = Talked(0, 60f);
        Runs(1f);
        Compared($"and the host with {host.beasts.alive.Folk.people[other].name}, just begun", "what the village has said");
        friend.talks = null;
        Runs(12f);
        Compared("the friend has gone from theirs");
        host.talks = null;
        Same("the talk is over");

        string mine = Job(host).id;
        host.Trade(Token(mine));
        string theirs = Job(host, true).id;
        friend.Trade(Token(theirs));
        Runs(3f);
        Compared("each has taken a job off the board");
        Assert.AreEqual((Host, Friend), (friend.asks.TakerOf(friend.asks.Find(mine)), friend.asks.TakerOf(friend.asks.Find(theirs))));
        var step = host.asks.Find(theirs).steps[^1];
        for (int k = 0; k < step.need; k++) host.asks.Give(step.what, host.world, host.world, new Vector3(k, 1f, 2f), 0f);
        friend.Trade(Token(theirs));
        Same("the friend has done theirs and is paid");
        Assert.Greater(friend.asks.Purse(Friend).coins, 0);

        friend.RingsAndCastsOff(afloat);
        Runs(1f);
        host.RingsAndCastsOff(afloat);
        Same("the bell was rung by both");
        Assert.AreEqual((0, 1), (friend.rafts.Of(Host), friend.rafts.Of(Friend)));

        host.asks.hoards.WashedUp(Friend, new[] { new Vector3(700f, 1f, -300f), new Vector3(702f, 1f, -300f), new Vector3(704f, 1f, -300f) });
        Walks(1, new Vector2(700f, -300f));
        Runs(4f);
        Compared("the friend swam ashore, their coins on the beach");
        host.Trade(new TradeDeed(TradeAct.Coins, 0, "", friend.asks.hoards.piles[0].number, 0, 0, 1));
        Same("the host has picked some up");

        for (int k = 0; k < 24; k++) host.chart.Look(IslandPlan.Wreck(1).centre + new Vector2(Mathf.Sin(k * 0.26f), Mathf.Cos(k * 0.26f)) * 700f, 2.5f, 200000f);
        host.shores.Hears(new ShoreTold { from = 6, to = 9, biome = "moor", sign = "a white line of birds" });
        friend.Egg(NearIsle, true, default);
        Runs(1f);
        Compared("the friend has an egg of the near island in the hand");
        friend.Egg(NearIsle, false, new Vector2(500f, 0f));
        friend.Door(Rik, 12, true);
        host.Door(Mawas, 9, true);
        Same("the friend landed on the near island and took an egg, and both swung a door");

        var foot = host.beasts.HensOut.foot;
        Walks(0, foot + Vector2.right * 8f);
        Walks(1, foot + Vector2.right * 10f);
        Until("the pole slips", () => host.beasts.HensOut.said.evening == HensEvening.Out, 200f);
        Runs(2f);
        Compared("the hens run");
        Runs(20f);
        Catches(friend, 1);
        Runs(1f);
        Compared("the friend has a hen");
        Walks(1, foot);
        Runs(0.5f);
        friend.Hand(friend.beasts.all.IndexOf(friend.beasts.OutHens[1]), false);
        Runs(2f);
        Compared("and has put her on the pole");
        Catches(host, 0);
        Catches(friend, 2);
        Runs(1f);
        Compared("each has a hen in the arms");
        Assert.Greater(host.beasts.alive.HourAt(host.t), 19f);

        string[] kept = host.Saved();
        friend.HostGone();
        alone = host;
        friend.Step();
        Compared("the host has gone, this moment", "hen 1:");
        Runs(1f);
        Assert.IsTrue(friend.beasts.HensOut.said.hens[2] is { does: HenDoes.Held, who: 0 }, "the friend's hen is still in the friend's arms");
        friend.feet[0] = foot;
        Runs(0.5f);
        friend.Hand(friend.beasts.all.IndexOf(friend.beasts.OutHens[2]), false);
        friend.RingsAndCastsOff(afloat);
        Assert.AreEqual((0, 1), (friend.rafts.Of(Host), friend.rafts.Of(Friend)), "the friend rings alone, and the host's raft is still the host's");
        string job = Job(friend).id;
        friend.Trade(Token(job));
        friend.Egg(NearIsle, true, default);
        friend.Door(Mawas, 9, false);
        Until("the dog goes for what is thrown", () =>
        {
            var by = friend.beasts.Pose(friend.beasts.all.IndexOf(friend.beasts.dog), friend.t).at;
            friend.Fetches(new VillageBeasts.Thrown(lies.id, new Vector2(by.x, by.z) - toSea * 6f, new Vector2(by.x, by.z) - toSea * 12f), friend.world);
            return friend.beasts.FetchNow(friend.t) != null;
        }, 200f);
        Until("the dog takes it up", () => friend.beasts.HasInHisMouth(friend.t) != null, 30f);

        host.OpensTheirOwn(kept);
        CollectionAssert.AreEqual(kept, host.Saved());
        host.Joins(friend);
        alone = null;
        Runs(6f);
        Assert.AreEqual(lies.id, host.beasts.HasInHisMouth(host.t) != null ? host.beasts.Fetching : 0, "the dog with it in his mouth, seen by who came in the middle");
        Compared("the host has joined the friend, the dog on his way");
        Same("a while after");
        Assert.AreEqual((0, 1), (host.rafts.Of(Host), host.rafts.Of(Friend)));
        Assert.AreEqual(Friend, host.asks.TakerOf(host.asks.Find(job)));

        CollectionAssert.IsEmpty(wrong);
        foreach (var (one, own) in new[] { (host, hosts), (friend, friends) })
        {
            one.OpensTheirOwn(own);
            CollectionAssert.AreEqual(own, one.Saved(), one.player);
            Assert.AreEqual((0, "", HensEvening.Not), (one.doors.Count, one.ashore.Text, one.beasts.HensOut.said.evening), one.player);
        }
    }
}
