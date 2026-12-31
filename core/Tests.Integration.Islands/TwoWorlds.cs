using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// Two players' whole worlds in one process, joined by a line that is a quarter of a second late, for an evening played between them (EveningOfTwoWorldsTests): each has its own village with its animals and people, talk, board, shores, chart, rafts, doors, island animals and loose things, all by the game's own rules; what one tells the other goes in the game's own words and at the game's own times. What joins those rules to Unity (BeastsDrawn, HensInPlay, VillageTalk, TradeInPlay, NetWorld) is written over again here as short as it goes, and Differs says what a player of the one would see that a player of the other does not.
public sealed class OneWorld
{
    public const float Tick = 0.25f, Late = 0.25f;
    const int Seed = 1;

    sealed class Shore : IGroundBetween
    {
        public float Ground(Vector3 at) => 0f;
        public float Sea(Vector3 at) => -5f;
        public Vector3? Stops(Vector3 from, Vector3 to) => null;
    }

    public readonly string player;
    public readonly VillageBeasts beasts;
    public readonly VillageTalking talking;
    public readonly SpokenBook words = new();
    public readonly KnownShores shores = new();
    public readonly OwnRaftBook rafts = new(5);
    public readonly KeptDoors doors = new();
    public readonly AshoreKept ashore = new();
    public readonly BetweenTwo things = new() { Kinds = LooseWays.Of };
    public readonly HomeSea sea;
    public Chart chart = new(Seed);
    public CrewAsks asks;
    public OneWorld friend;
    public double world;
    public float t;
    public bool keeper = true;
    public int me;
    public readonly SortedDictionary<int, string> names = new();
    public readonly SortedDictionary<int, Vector2> feet = new();
    public readonly SortedDictionary<int, bool> lamps = new();
    public Hearer talks;

    readonly List<(double at, Action arrives)> line = new();
    readonly Dictionary<string, (string text, double at)> told = new();
    readonly Shore shore = new();
    bool decided;

    public OneWorld(string player, VillageBeasts beasts, PersonActing acting, HomeSea sea, double world, float t)
    {
        (this.player, this.beasts, this.sea, this.world, this.t) = (player, beasts, sea, world, t);
        talking = new VillageTalking(beasts.alive, acting, words);
        asks = new CrewAsks(Seed, sea);
        asks.Advance(world);
        names[0] = player;
        things.Becomes(0, true, world);
    }

    BeastCrew Body(int who) => new() { who = who, feet = new Vector3(feet[who].x, 0f, feet[who].y), hand = new Vector3(feet[who].x, 1.2f, feet[who].y) };

    public HandsOfOne Hands(int who) => new() { who = who, chest = new Vector3(feet[who].x, 1.1f, feet[who].y), left = new Vector3(feet[who].x - 0.27f, 1.1f, feet[who].y + 0.5f), right = new Vector3(feet[who].x + 0.27f, 1.1f, feet[who].y + 0.5f) };

    void Sends(Action<OneWorld> what)
    {
        if (friend is { } to) to.line.Add((world + Late, () => what(to)));
    }

    void Says(string what, string text, double every, double again, Action<OneWorld, string> hears)
    {
        if (told.TryGetValue(what, out var last) && (world - last.at < every || last.text == text && world - last.at < again)) return;
        told[what] = (text, world);
        Sends(to => hears(to, text));
    }

    public void Step()
    {
        (world, t) = (world + Tick, t + Tick);
        foreach (var one in line.Where(l => l.at <= world).ToList())
        {
            line.Remove(one);
            one.arrives();
        }
        var crew = feet.Keys.Select(Body).ToList();
        beasts.Step(world, t, crew, null);
        beasts.EveningSteps(world, t, crew, lamps.Where(l => l.Value && feet.ContainsKey(l.Key)).Select(l => new HenLight { at = feet[l.Key], reach = HensOut.ShineReach, loose = true }).ToList(), keeper);
        things.Step(world, feet.Keys.Select(Hands).ToList(), shore);
        Talks();
        if (keeper && friend != null) TellsAll();
        if (!keeper && things.Asked() is { } asked) Sends(to => to.things.Hears(me, asked, to.world));
    }

    void Talks()
    {
        if (!keeper && decided) talking.DecidesNoMore(t);
        decided = keeper;
        if (!keeper) return;
        asks.Advance(world);
        talking.LetsGoOfTheUndecided(t);
        var hears = new[] { talks, friend?.talks }.Where(h => h != null).ToList();
        foreach (var s in talking.Decide(world, t, hears))
        {
            talking.Hear(s, world, t);
            Tells(s);
        }
    }

    void Tells(TalkSent s) => Sends(to => to.talking.Hear(s, to.world, to.t));

    void TellsAll()
    {
        Says("rafts", rafts.Text, 0, double.MaxValue, (to, text) => to.rafts.Hears(text));
        Says("words", words.Text(), 5, 20, (to, text) => to.words.Take(text));
        Says("asks", AsksSaved.Write(asks, true), 2, 10, (to, text) => to.asks = Read(text, to.sea));
        Says("shores", shores.Text(), 2, 10, (to, text) => to.shores.Take(text));
        Says("chart", ChartSaved.Write(chart), 2, 10, (to, text) => ChartSaved.Parse(text, Seed, null, out to.chart));
        string hens = beasts.HensOut.said.Text;
        Says("hens", hens, 0, 3, (to, text) => to.beasts.EveningTold(HensOutSaid.Read(text)));
        if (Due("talks", 3))
            foreach (var s in talking.Open) Tells(s);
        if (Due("beasts", 5))
        {
            foreach (var one in beasts.LooseNow(t)) Sends(to => to.beasts.WasLetLoose(new VillageBeasts.LetLoose(one.which, one.at, one.faces, to.t - (float)(to.world - (world - (t - one.t)))), to.t));
            if (beasts.FetchNow(t) is { } fetch) Fetches(fetch.one, world - (t - fetch.from));
        }
        doors.TellAgain(world, d => Sends(to => to.doors.Shown(d.city, d.doorway, d.open, d.under)));
        var said = things.Told();
        Sends(to => to.things.Hears(said));
    }

    bool Due(string what, double every)
    {
        if (told.TryGetValue(what, out var last) && world - last.at < every) return false;
        told[what] = ("", world);
        return true;
    }

    public static CrewAsks Read(string text, HomeSea sea)
    {
        Assert.AreEqual(AsksSaved.Read.Read, AsksSaved.Parse(text, Seed, sea, out var asks));
        return asks;
    }

    void Everywhere(Action<OneWorld> what)
    {
        what(this);
        Sends(what);
    }

    public void Fetches(VillageBeasts.Thrown one, double clock) => Everywhere(m => m.beasts.Fetches(new VillageBeasts.Thrown(one.thing, one.at, one.East, one.North), m.t - (float)(m.world - clock)));

    public void Hand(int which, bool take)
    {
        int who = me;
        double clock = world;
        var at = feet[me];
        Everywhere(m =>
        {
            int hen = m.beasts.HenOf(which);
            if (hen < 0) m.beasts.Told(which, who, take, at, m.t - (float)(m.world - clock));
            else if (m.keeper && take) m.beasts.HensOut.Takes(hen, who, at, m.world);
            else if (m.keeper) m.beasts.HensOut.LetsGo(hen, who, at, m.world);
        });
    }

    public void Egg(long island, bool take, Vector2 at)
    {
        var one = new AshoreTold { island = island, herd = 2, deed = AshoreDeed.Egg, take = take, who = me, clock = world, at = at };
        Everywhere(m => m.ashore.Hears(one));
    }

    void AtTheHost(Action<OneWorld> what)
    {
        if (keeper) what(this);
        else Sends(what);
    }

    public void Door(Vector2 city, int doorway, bool open) => AtTheHost(m =>
    {
        if (m.doors.KeepsWhatIsAsked(city, doorway, open, 1)) m.Sends(to => to.doors.Shown(city, doorway, open, 1));
    });

    public void Trade(TradeDeed deed)
    {
        string who = player, packed = deed.Pack();
        AtTheHost(m =>
        {
            Assert.IsTrue(TradeDeed.Open(packed, out var opened));
            Assert.IsTrue(TradeRound.Do(m.asks, opened, who, m.world).done, $"{who}: {opened.act} {opened.what}");
        });
    }

    public void RingsAndCastsOff(HashSet<int> afloat)
    {
        string who = player;
        AtTheHost(m =>
        {
            int raft = m.rafts.BroughtTo(who, i => !afloat.Contains(i), _ => true);
            Assert.GreaterOrEqual(raft, 0, who);
            afloat.Add(raft);
            if (m.rafts.Of(who) < 0) m.rafts.Set(raft, who);
        });
    }

    public string[] Saved() => new[] { words.Text(), AsksSaved.Write(asks), shores.Text(), ChartSaved.Write(chart), rafts.Text };

    public void Joins(OneWorld host)
    {
        (friend, host.friend, keeper, me, world, t) = (host, this, false, 1, host.world, host.t);
        line.Clear();
        host.told.Clear();
        doors.AnotherWorld();
        beasts.Becomes(0, me, t, world);
        beasts.EveningTold(new HensOutSaid());
        things.Becomes(me, false, world);
        ashore.Takes("");
        string kept = host.ashore.Text;
        host.Sends(to => to.ashore.Takes(kept));
        var at = feet[0];
        feet.Clear();
        names.Clear();
        foreach (var m in new[] { this, host })
        {
            (m.feet[0], m.feet[1]) = (host.feet[0], at);
            (m.names[0], m.names[1]) = (host.player, player);
        }
    }

    public void HostGone()
    {
        (friend.friend, friend) = (null, null);
        line.Clear();
        beasts.Becomes(1, 0, t, world);
        ashore.Becomes(1, 0);
        things.Becomes(0, true, world);
        var at = feet[1];
        feet.Clear();
        names.Clear();
        lamps.Remove(1, out bool lit);
        (feet[0], names[0], lamps[0], keeper, me) = (at, player, lit, true, 0);
        if (talks != null) talks.id = 0;
    }

    public void OpensTheirOwn(string[] saved)
    {
        words.Take(saved[0]);
        asks = Read(saved[1], sea);
        shores.Take(saved[2]);
        ChartSaved.Parse(saved[3], Seed, null, out chart);
        rafts.Hears(saved[4]);
        doors.AnotherWorld();
        ashore.Takes("");
        beasts.EveningOpens(new HensOutSaid(), world);
    }

    string Name(int who) => names.TryGetValue(who, out string name) ? name : "nobody here";

    static string First(string a, string b)
    {
        string[] x = a.Split('\n', ';'), y = b.Split('\n', ';');
        int k = 0;
        while (k < x.Length && k < y.Length && x[k] == y[k]) k++;
        string Of(string[] of) => k < of.Length ? of[k] : "nothing";
        return $"\"{Of(x)}\" for the one, \"{Of(y)}\" for the other";
    }

    static string TownOf(KeptDoors doors, IEnumerable<(Vector2 city, int doorway)> all) => string.Join(";", all.Select(d => $"door {d.doorway} by {d.city.x:0}: {(doors.Holds(d.city, d.doorway, out bool open) ? open ? "open" : "shut" : "as its hour has it")}"));

    public static List<string> Differs(OneWorld a, OneWorld b, IReadOnlyList<(Vector2 city, int doorway)> doorways)
    {
        var all = new List<string>();
        void Text(string what, string x, string y)
        {
            if (x != y) all.Add($"{what}: {First(x, y)}");
        }
        void Apart(string what, Vector3 x, Vector3 y, float most)
        {
            float d = (x - y).magnitude;
            if (d > most) all.Add($"{what}: {d:0.0} m apart");
        }
        for (int k = 0; k < a.beasts.all.Count; k++)
        {
            int hen = a.beasts.HenOf(k);
            string what = hen >= 0 ? $"hen {hen + 1}" : $"the {a.beasts.all[k].kind} {k}".ToLowerInvariant();
            Apart(what, a.beasts.Pose(k, a.t).at, b.beasts.Pose(k, b.t).at, 0.8f);
        }
        HensOutSaid h = a.beasts.HensOut.said, g = b.beasts.HensOut.said;
        Text("the hens' evening", $"{h.evening}, {h.brought} brought", $"{g.evening}, {g.brought} brought");
        for (int k = 0; k < HensOutSaid.Hens; k++) Text($"hen {k + 1}", Hen(a, h.hens[k]), Hen(b, g.hens[k]));
        Text("what the dog carries", $"{(a.beasts.HasInHisMouth(a.t) != null ? a.beasts.Fetching : 0)}", $"{(b.beasts.HasInHisMouth(b.t) != null ? b.beasts.Fetching : 0)}");
        for (int i = 0; i < a.beasts.alive.life.people.Count; i++)
        {
            string who = a.beasts.alive.Folk.people[i].name;
            LiveNow x = a.talking.shown.Now(i, a.t, null), y = b.talking.shown.Now(i, b.t, null);
            Text($"{who} is about", x.seen.ToString(), y.seen.ToString());
            if (x.seen && y.seen) Apart(who, x.at, y.at, 0.8f);
            Text($"whom {who} talks with", Talked(a, i), Talked(b, i));
        }
        Text("what the village has said", a.words.Text(), b.words.Text());
        Text("the board, the jobs and the purses", AsksSaved.Write(a.asks, true), AsksSaved.Write(b.asks, true));
        Text("the shores told of", a.shores.Text(), b.shores.Text());
        Text("the chart", ChartSaved.Write(a.chart), ChartSaved.Write(b.chart));
        Text("whose raft is whose", a.rafts.Text, b.rafts.Text);
        Text("a city's doors", TownOf(a.doors, doorways), TownOf(b.doors, doorways));
        Text("another island's eggs", Eggs(a), Eggs(b));
        Text("the loose things there are", string.Join(";", a.things.things.Select(x => x.id).OrderBy(i => i)), string.Join(";", b.things.things.Select(x => x.id).OrderBy(i => i)));
        foreach (var x in a.things.things)
        {
            if (b.things.Find(x.id) is not { } y) continue;
            string what = $"the {LooseWays.Kind(x)}".ToLowerInvariant();
            Text($"who holds {what}", x.Held ? a.Name(x.grips[0].who) : "nobody", y.Held ? b.Name(y.grips[0].who) : "nobody");
            if (!x.Held && !y.Held) Apart(what, x.EndAt(0, a.world), y.EndAt(0, b.world), 0.3f);
        }
        return all;
    }

    static string Hen(OneWorld m, HenSaid h) => h.does == HenDoes.Held ? "in the arms of " + m.Name(h.who) : h.does.ToString();

    static string Talked(OneWorld m, int person) => m.talking.shown.Talks(person) ? m.Name(m.talking.shown.TalksTo(person)) : "nobody";

    static string Eggs(OneWorld m)
    {
        var nests = new SortedDictionary<string, (int taken, string by)>();
        foreach (string line in m.ashore.Text.Split(';').Where(l => l.Length > 0))
        {
            var w = line.Split(' ');
            string nest = $"nest {w[1]} of island {w[0]}";
            nests.TryGetValue(nest, out var n);
            nests[nest] = w[5] == "1" ? (n.taken + 1, m.Name(int.Parse(w[3]))) : (n.taken, null);
        }
        return string.Join(";", nests.Select(n => $"{n.Key}: {n.Value.taken} taken, {(n.Value.by == null ? "none in a hand" : "one in the hand of " + n.Value.by)}"));
    }
}
