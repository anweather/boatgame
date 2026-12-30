using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;

// Home's asks as saved text (#1554), for the save and for a friend, with a version of its own as the chart's is: the day, home's chest and stock, each purse, the crew's chest and strongbox, the coins lying and where they fell, the stall's sail, what the village has given and the cloth still on the board, the city's yard (what is owed the wright, when each piece of the ship was paid for, what lies by the slip, the ships launched), the standing kept from asks put away, and each ask of the day's board and the crew's journal with its steps, its pay and who took it. The board is written as it was laid, since what home could pay has moved since. A newer version is refused, a broken text gives a new start and says so (but a yard in another city than this world's is this world's yard, with all that was paid there and how its people think of the crew, and in a world with no yard it alone is passed by), and an empty one (an older save's) is a new start. Version 1 had no chest, strongbox or stall: the two read as empty, the stall with its first sail. Version 3 adds the jobs done, how often each good was traded, what lies given at the mat, how far the crew has come by its raft, the day the gull last came and the near village once its stall is open; to a friend (Into's third word) also what lies on each stall's mat, by the loose things' numbers, which a save does not keep since a load gives them new ones. Version 4 adds the yard and the village's gift; version 5 the coins aboard the trade ship between home and the ship's city, the jobs from people's hands, the purses they are paid from and, to a friend only, which lids are up. Version 6 adds the board of every other village that is open (its day; its asks are written as home's are, each known by its giver) and at which board a thing lies given; a text without it has that village's board laid anew. An ask that names the place it sends the crew to has that place, and what is wondered about it, last on its line, and an older reader passes it by.
public static class AsksSaved
{
    public const int Version = 6;
    public const string Head = "asks";
    const string Nothing = "-", Found = " found";
    const int InTheJournal = 0, OnTheBoard = 1, FromAHand = 2;

    public enum Read
    {
        Read,
        Empty,
        Newer,
        WillNotRead,
    }

    static string D(double v) => double.IsPositiveInfinity(v) ? Nothing : v.ToString("R", CultureInfo.InvariantCulture);

    static double D(string s) => s == Nothing ? double.PositiveInfinity : double.Parse(s, CultureInfo.InvariantCulture);

    static string F(float v) => v.ToString("R", CultureInfo.InvariantCulture);

    static float F(string s) => float.Parse(s, CultureInfo.InvariantCulture);

    static int I(string s) => int.Parse(s, CultureInfo.InvariantCulture);

    static string Word(string s) => s == null ? Nothing : "'" + Uri.EscapeDataString(s);

    static string Unword(string s) => s == Nothing ? null : Uri.UnescapeDataString(s.Substring(1));

    static StringBuilder Line(StringBuilder sb, string head) => sb.Append(head);

    static StringBuilder And(this StringBuilder sb, int v) => sb.Append(' ').Append(v);

    static StringBuilder And(this StringBuilder sb, string v) => sb.Append(' ').Append(v);

    public static string Write(CrewAsks asks, bool toAFriend = false)
    {
        if (!toAFriend && asks.bench.Laid > 0) return asks.bench.AsIfGivenBack(() => Write(asks));
        var sb = new StringBuilder();
        Into(asks, sb, toAFriend);
        return sb.ToString();
    }

    public static void Into(CrewAsks asks, StringBuilder sb, bool toAFriend = false)
    {
        sb.Clear();
        Line(sb, Head).And(Version).Append('\n');
        Line(sb, "day").And(asks.day).Append('\n');
        foreach (var s in asks.economy.settlements.Values)
        {
            Line(sb, "place").And(s.place).And(s.chest.coins).And(s.hungryDays).And(s.lastHungryDay).Append('\n');
            Held(sb, s.chest);
        }
        foreach (var t in asks.economy.traders) Line(sb, "trader").And(t.a).And(t.b).And(t.strongbox.coins).Append('\n');
        foreach (var p in asks.purses)
        {
            Line(sb, "purse").And(Word(p.Key)).And(p.Value.coins).Append('\n');
            Held(sb, p.Value);
        }
        Line(sb, "chest").And(asks.hoards.chest.coins).Append('\n');
        Held(sb, asks.hoards.chest);
        Line(sb, "strongbox").And(asks.hoards.strongbox.coins).Append('\n');
        Held(sb, asks.hoards.strongbox);
        if (toAFriend && asks.hoards.lids != 0) Line(sb, "lids").And(asks.hoards.lids).Append('\n');
        if (asks.hands.day >= 0) Line(sb, "hands").And(asks.hands.day).Append('\n');
        foreach (var p in asks.hands.purses) Line(sb, "folk").And(p.Key).And(p.Value.coins).Append('\n');
        Line(sb, "stall").And(asks.stall.sails).Append('\n');
        if (asks.gift.given > 0) Line(sb, "gift").And(asks.gift.given).And(D(asks.gift.lastAt)).And(asks.gift.cloth.coins).And(asks.gift.whySaid).Append('\n');
        Line(sb, "jobs").And(asks.jobs).And(asks.gullDay).And(asks.raft.fish).Append('\n');
        foreach (var (place, trades) in TradesOf(asks))
            foreach (var t in trades) Line(sb, "trade").And(place).And(t.Value).And(Word(t.Key)).Append('\n');
        foreach (var v in asks.villages.Values)
        {
            if (v.place != HomeSea.Home) Line(sb, "board").And(v.place).And(v.day).Append('\n');
            foreach (var g in v.given) Line(sb, "gave").And(Word(g.good)).And(F(g.at.x)).And(F(g.at.y)).And(F(g.at.z)).And(F(g.yaw)).And(v.place).Append('\n');
        }
        for (int k = 0; k < RaftEarned.Count; k++)
            if (asks.raft.steps[k] != RaftHeld.No) Line(sb, "raft").And(k).And((int)asks.raft.steps[k]).Append(k == RaftEarned.Lamp && asks.raft.lampFound ? Found : "").Append('\n');
        if (asks.shore.today != NextShore.None) Line(sb, "shore").And(asks.shore.today).Append('\n');
        foreach (var s in asks.shore.sent) Line(sb, "sent").And(s.Key).And(s.Value).Append('\n');
        foreach (var q in asks.questions) Line(sb, "question").And(q.Key).And(Word(q.Value)).Append('\n');
        foreach (var l in asks.raft.landings) Line(sb, "landed").And(l.Key).And(l.Value).Append('\n');
        if (toAFriend)
            foreach (var s in asks.stalls)
                foreach (var laid in s.Value.Mat.Things) Line(sb, "laid").And(s.Key).And(laid.Key).And(Word(laid.Value.good)).And(D(laid.Value.gotAt)).Append('\n');
        if (asks.yard != null)
        {
            Line(sb, "yard").And(asks.yard.city).And(asks.yard.launched).Append('\n');
            Held(sb, asks.yard.slip);
            if (asks.yard.owed > 0) Line(sb, "owed").And(asks.yard.owed).Append('\n');
            foreach (double at in asks.yard.paidAt) Line(sb, "piece").And(D(at)).Append('\n');
            if (toAFriend && asks.bench.Laid > 0) Line(sb, "bench").And(asks.bench.Laid).And(asks.bench.Bargained ? 1 : 0).Append('\n');
        }
        foreach (var h in asks.economy.lying)
        {
            Line(sb, "lying").And((int)h.kind).And(h.coins);
            var pile = asks.hoards.PileOf(h);
            if (pile != null) sb.And(pile.number).And(F(pile.at.x)).And(F(pile.at.y)).And(F(pile.at.z));
            sb.Append('\n');
            Held(sb, h);
        }
        foreach (var s in asks.journal.standings) Line(sb, "standing").And(s.Key).And(s.Value).Append('\n');
        foreach (var v in asks.villages.Values)
            foreach (var a in v.board) Asked(sb, asks, a, OnTheBoard);
        foreach (var a in asks.journal.asks)
            if (!asks.OnABoard(a)) Asked(sb, asks, a, InTheJournal);
        foreach (var a in asks.hands.all) Asked(sb, asks, a, FromAHand);
    }

    static IEnumerable<(int place, SortedDictionary<string, int> trades)> TradesOf(CrewAsks asks)
    {
        yield return (HomeSea.Home, asks.stall.trades);
        if (asks.stalls.TryGetValue(NearStall.Place, out var near)) yield return (NearStall.Place, ((NearCounter)near).stall.trades);
    }

    static void Held(StringBuilder sb, Hoard hoard)
    {
        foreach (var g in hoard.goods) Line(sb, "has").And(g.Value).And(Word(g.Key)).Append('\n');
    }

    static void Asked(StringBuilder sb, CrewAsks asks, Ask a, int kept)
    {
        Line(sb, "ask").And(kept).And(Word(a.id)).And(Word(a.archetype)).And(a.giver).And((int)a.state).And(D(a.offered)).And(D(a.until))
            .And(a.inOrder ? 1 : 0).And(a.onDelivery ? 1 : 0).And(a.reward.coins).And(a.reward.standing).And(a.standingGot).And(a.standingThere)
            .And(Word(asks.TakerOf(a))).And(Word(a.by)).And(Word(a.reward.unlock)).And(Word(a.words)).And(D(a.lasts));
        if (a.sends != Ask.Nowhere) sb.And(a.sends).And(Word(a.wonder));
        sb.Append('\n');
        foreach (var s in a.steps) Line(sb, "step").And((int)s.kind).And(Word(s.what)).And(s.where).And(s.need).And(s.done).Append('\n');
        foreach (var g in a.reward.goods) Line(sb, "pays").And(g.Value).And(Word(g.Key)).Append('\n');
    }

    public static Read Parse(string text, int worldSeed, IAskWorld sea, out CrewAsks asks, AskPace pace = null, ShipCity city = null)
    {
        asks = new CrewAsks(worldSeed, sea, pace, city);
        if (string.IsNullOrEmpty(text)) return Read.Empty;
        try
        {
            var lines = text.Split('\n');
            var head = lines[0].Split(' ');
            if (head.Length < 2 || head[0] != Head) return Read.WillNotRead;
            if (I(head[1]) > Version) return Read.Newer;
            Hoard open = null;
            Ask ask = null;
            Shipyard yardsHere = asks.yard, yard = yardsHere;
            int yardWas = YardIn(lines);
            int Now(string place) => yardsHere != null && I(place) == yardWas ? yardsHere.city : I(place);
            for (int n = 1; n < lines.Length; n++)
            {
                if (lines[n].Length == 0) continue;
                var w = lines[n].Split(' ');
                switch (w[0])
                {
                    case "day":
                        asks.HomesAsks.day = asks.day = I(w[1]);
                        asks.economy.day = Math.Max(0, asks.day);
                        break;
                    case "place":
                        if (I(w[1]) == NearStall.Place) asks.OpenNear();
                        var s = asks.economy.At(Now(w[1])) ?? (I(w[1]) == yardWas ? new Settlement(yardWas, SettlementKind.City, 1, null, null) : throw new FormatException(lines[n]));
                        s.hungryDays = I(w[3]);
                        s.lastHungryDay = I(w[4]);
                        open = Opened(s.chest, I(w[2]));
                        break;
                    case "trader":
                        var trader = asks.economy.traders.Find(t => t.a == Now(w[1]) && t.b == Now(w[2]));
                        if (trader != null) trader.strongbox.coins = I(w[3]);
                        else if (asks.yard != null || I(w[1]) != yardWas && I(w[2]) != yardWas) throw new FormatException(lines[n]);
                        break;
                    case "purse":
                        open = Opened(asks.Purse(Unword(w[1])), I(w[2]));
                        break;
                    case "lids":
                        asks.hoards.lids = I(w[1]);
                        break;
                    case "hands":
                        asks.hands.day = I(w[1]);
                        break;
                    case "folk":
                        asks.hands.Purse(I(w[1])).coins = I(w[2]);
                        break;
                    case "stall":
                        asks.stall.sails = I(w[1]);
                        break;
                    case "gift":
                        asks.gift.given = I(w[1]);
                        asks.gift.lastAt = D(w[2]);
                        asks.gift.cloth.coins = I(w[3]);
                        asks.gift.whySaid = I(w[4]);
                        asks.Vouched();
                        break;
                    case "yard":
                        yard ??= new Shipyard(yardWas);
                        yard.launched = I(w[2]);
                        open = yard.slip;
                        break;
                    case "owed":
                        yard.owed = I(w[1]);
                        break;
                    case "piece":
                        yard.paidAt.Add(D(w[1]));
                        break;
                    case "bench":
                        asks.bench.Show(I(w[1]), w[2] == "1");
                        break;
                    case "jobs":
                        asks.jobs = I(w[1]);
                        asks.gullDay = I(w[2]);
                        asks.raft.fish = I(w[3]);
                        break;
                    case "trade":
                        if (I(w[1]) == NearStall.Place) asks.OpenNear().stall.trades[Unword(w[3])] = I(w[2]);
                        else asks.stall.trades[Unword(w[3])] = I(w[2]);
                        break;
                    case "board":
                        (asks.AsksOf(I(w[1])) ?? throw new FormatException(lines[n])).day = I(w[2]);
                        break;
                    case "gave":
                        (asks.AsksOf(w.Length > 6 ? I(w[6]) : HomeSea.Home) ?? throw new FormatException(lines[n])).given.Add(new GivenThing(Unword(w[1]), new Vector3(F(w[2]), F(w[3]), F(w[4])), F(w[5])));
                        break;
                    case "raft":
                        asks.raft.steps[I(w[1])] = (RaftHeld)I(w[2]);
                        if (w.Length > 3 && w[3] == Found.Trim()) asks.raft.lampFound = true;
                        break;
                    case "shore":
                        asks.shore.today = I(w[1]);
                        break;
                    case "sent":
                        asks.shore.sent[I(w[1])] = I(w[2]);
                        break;
                    case "question":
                        asks.questions[I(w[1])] = Unword(w[2]);
                        break;
                    case "landed":
                        asks.raft.landings[I(w[1])] = I(w[2]);
                        break;
                    case "laid":
                        if (asks.stalls.TryGetValue(I(w[1]), out var stall)) stall.Mat.Lay(I(w[2]), Unword(w[3]), D(w[4]));
                        break;
                    case "chest":
                        open = Opened(asks.hoards.chest, I(w[1]));
                        break;
                    case "strongbox":
                        open = Opened(asks.hoards.strongbox, I(w[1]));
                        break;
                    case "lying":
                        open = Opened(new Hoard((HoardKind)I(w[1])) { ledger = asks.economy.ledger }, I(w[2]));
                        if (w.Length > 3) asks.hoards.Lies(new LyingCoins(I(w[3]), open, new Vector3(F(w[4]), F(w[5]), F(w[6]))));
                        else asks.economy.Lies(open);
                        break;
                    case "has":
                        open.Add(Unword(w[2]), I(w[1]));
                        break;
                    case "standing":
                        asks.journal.standings[Now(w[1])] = I(w[2]);
                        break;
                    case "ask":
                        ask = AskOf(w);
                        int kept = I(w[1]);
                        if (kept == FromAHand) asks.hands.all.Add(ask);
                        if (kept == OnTheBoard) (asks.AsksOf(ask.giver) ?? throw new FormatException(lines[n])).board.Add(ask);
                        if (kept != FromAHand && ask.state != AskState.Offered) asks.journal.asks.Add(ask);
                        if (w[14] != Nothing) asks.takers[ask.id] = Unword(w[14]);
                        break;
                    case "step":
                        ask.steps.Add(new AskStep { kind = (DeedKind)I(w[1]), what = Unword(w[2]), where = I(w[3]), need = I(w[4]), done = I(w[5]) });
                        break;
                    case "pays":
                        ask.reward.goods.Add(new KeyValuePair<string, int>(Unword(w[2]), I(w[1])));
                        break;
                }
            }
        }
        catch (Exception)
        {
            asks = new CrewAsks(worldSeed, sea, pace, city);
            return Read.WillNotRead;
        }
        return Read.Read;
    }

    static int YardIn(string[] lines)
    {
        foreach (string line in lines)
            if (line.StartsWith("yard ", StringComparison.Ordinal)) return I(line.Split(' ')[1]);
        return int.MinValue;
    }

    static Hoard Opened(Hoard hoard, int coins)
    {
        hoard.coins = coins;
        hoard.goods.Clear();
        return hoard;
    }

    static Ask AskOf(string[] w)
    {
        var ask = new Ask
        {
            id = Unword(w[2]),
            archetype = Unword(w[3]),
            giver = I(w[4]),
            state = (AskState)I(w[5]),
            offered = D(w[6]),
            until = D(w[7]),
            inOrder = w[8] == "1",
            onDelivery = w[9] == "1",
            standingGot = I(w[12]),
            standingThere = I(w[13]),
            by = Unword(w[15]),
            words = Unword(w[17]),
        };
        ask.reward.coins = I(w[10]);
        ask.reward.standing = I(w[11]);
        ask.reward.unlock = Unword(w[16]);
        if (w.Length > 18) ask.lasts = D(w[18]);
        if (w.Length > 19) ask.sends = I(w[19]);
        if (w.Length > 20) ask.wonder = Unword(w[20]);
        return ask;
    }
}
