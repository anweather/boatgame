// P12's rules as its page has them, played out by search: each craft and what the flax makes, the lane, the cut-through and each crew member's job every turn, for the most coins a crossing can earn when the whole strip is known, on the kit's three strips and on blows that start and last otherwise.
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

public static class PaperKit
{
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public enum Craft { RaftOwn, RaftWoven, CatCord, CatRope }

    public static string Name(Craft c) => c switch
    {
        Craft.RaftOwn => "raft, own sail",
        Craft.RaftWoven => "raft, woven sail (12 flax)",
        Craft.CatCord => "catamaran, cord",
        _ => "catamaran, flax rope (6 flax)",
    };

    public const int North = 12, South = 16, CutNorth = 6, CutSouth = 9, CutCosts = 2, Goods = 4, Hold = 3, Turns = 16, Calm = 2;

    static int Boxes(Craft c, int wind, bool reefed, bool broken)
    {
        if (broken) return 1;
        int b = c == Craft.RaftWoven ? 3 : 2;
        b += wind <= 1 ? -1 : wind >= 3 ? 1 : 0;
        return reefed ? b / 2 : b;
    }

    readonly struct State
    {
        public readonly int turn, lane, box, water, goods;
        public readonly bool reefed, broken;
        public State(int turn, int lane, int box, bool reefed, bool broken, int water, int goods)
        {
            this.turn = turn;
            this.lane = lane;
            this.box = box;
            this.reefed = reefed;
            this.broken = broken;
            this.water = water;
            this.goods = goods;
        }
        public (int, int, int, bool, bool, int, int) Key => (turn, lane, box, reefed, broken, water, goods);
    }

    public sealed class Played
    {
        public int coins, landedAt = -1, goods;
        public string how = "";
    }

    public static int Pay(int turn) => turn <= 5 ? 2 : turn <= 10 ? 1 : 0;

    public static Played Best(Craft c, int[] strip, int crew)
    {
        var memo = new Dictionary<(int, int, int, bool, bool, int, int), (int coins, string how, int at, int goods)>();
        var r = Search(c, strip, crew, new State(1, 0, 0, false, false, 0, Goods), memo);
        return new Played { coins = r.coins, how = r.how, landedAt = r.at, goods = r.goods };
    }

    static int Wind(int[] strip, int turn) => turn - 1 < strip.Length ? strip[turn - 1] : Calm;

    static (int coins, string how, int at, int goods) Search(Craft c, int[] strip, int crew, State s, Dictionary<(int, int, int, bool, bool, int, int), (int, string, int, int)> memo)
    {
        if (s.turn > Turns || s.goods <= 0) return (0, "", -1, 0);
        if (memo.TryGetValue(s.Key, out var known)) return known;
        int wind = Wind(strip, s.turn), jobs = crew - 1;
        (int coins, string how, int at, int goods) best = (-1, "", -1, 0);
        bool raft = c == Craft.RaftOwn || c == Craft.RaftWoven;
        for (int reef = 0; reef <= (c == Craft.RaftWoven && !s.broken ? 1 : 0); reef++)
        {
            bool reefed = reef == 1;
            int changing = reefed != s.reefed ? 1 : 0;
            if (changing > jobs) continue;
            int free = jobs - changing;
            bool broken = s.broken;
            if (c == Craft.RaftWoven && !broken && wind >= 5 && !reefed) broken = true;
            int move = Boxes(c, wind, reefed, broken);
            foreach (var (lane, box, cut) in Moves(s.lane, s.box, move))
            {
                int last = lane == 0 ? North : South;
                if (box > last)
                {
                    int coins = s.goods * Pay(s.turn);
                    if (coins > best.coins) best = (coins, Said(s.turn, lane, cut, reefed, 0, 0, s.goods, true), s.turn, s.goods);
                    continue;
                }
                int sea = lane == 1 ? wind - 2 : wind;
                for (int dry = 0; dry <= (raft ? System.Math.Min(1, free) : 0); dry++)
                    for (int bail = 0; bail <= (raft ? 0 : free); bail++)
                    {
                        int goods = s.goods, water = s.water;
                        if (raft && sea >= 4) goods -= dry == 1 && sea < 5 ? 0 : 1;
                        if (!raft)
                        {
                            if (sea >= (c == Craft.CatCord ? 4 : 7)) continue;
                            if (sea >= 5) water += 1;
                            water = System.Math.Max(0, water - bail);
                            if (water > Hold) continue;
                        }
                        var next = new State(s.turn + 1, lane, box, reefed, broken, water, goods);
                        var r = Search(c, strip, crew, next, memo);
                        if (r.coins > best.coins || r.coins == best.coins && r.at >= 0 && (best.at < 0 || r.at < best.at))
                            best = (r.coins, Said(s.turn, lane, cut, reefed, dry, bail, goods, false) + r.how, r.at, r.goods);
                    }
            }
        }
        if (best.coins < 0) best = (0, string.Format(Inv, "t{0} lost; ", s.turn), -1, 0);
        memo[s.Key] = best;
        return best;
    }

    static string Said(int turn, int lane, bool cut, bool reefed, int dry, int bail, int goods, bool landed) =>
        string.Format(Inv, "t{0} {1}{2}{3}{4}{5}{6}; ", turn, lane == 0 ? "N" : "S", cut ? " cut" : "", reefed ? " reefed" : "", dry > 0 ? " dry" : "", bail > 0 ? " bail" + bail : "", landed ? string.Format(Inv, " LANDS {0}", goods) : "");

    static IEnumerable<(int lane, int box, bool cut)> Moves(int lane, int box, int move)
    {
        yield return (lane, box + move, false);
        int at = lane == 0 ? CutNorth : CutSouth, to = lane == 0 ? CutSouth : CutNorth;
        if (box <= at && box + move >= at + CutCosts) yield return (1 - lane, to + (move - (at - box) - CutCosts), true);
    }

    public static readonly (string name, int[] winds)[] Strips =
    {
        ("A", new[] { 2, 2, 3, 3, 2, 2, 2, 2, 2, 2 }),
        ("B", new[] { 2, 2, 5, 5, 5, 5, 3, 2, 2, 2 }),
        ("C", new[] { 2, 2, 2, 2, 2, 2, 2, 2, 2, 2 }),
    };

    static int[] Blow(int from, int lasts, int level)
    {
        var w = Enumerable.Repeat(2, 12).ToArray();
        for (int t = from; t < from + lasts && t <= 12; t++) w[t - 1] = level;
        if (from + lasts <= 12) w[from + lasts - 1] = 3;
        return w;
    }

    public static void Report(StringBuilder md)
    {
        var crafts = new[] { Craft.RaftOwn, Craft.RaftWoven, Craft.CatCord, Craft.CatRope };
        md.AppendLine("## P12 played out by search").AppendLine();
        md.AppendLine("The most coins each craft can earn with the whole strip known (every lane, cut-through and job tried), and how. Read on the page's own rules: a raft keeps its goods dry at sea 4 but not at 5; the catamaran's beams and its shipping both count the south lane's sea 2 lower; past turn 10 the wind is 2.").AppendLine();
        foreach (int crew in new[] { 2, 3, 4 })
        {
            md.AppendLine($"### A crew of {crew}").AppendLine();
            md.AppendLine("| strip | " + string.Join(" | ", crafts.Select(Name)) + " | best |").AppendLine("|---|" + string.Concat(Enumerable.Repeat("---|", crafts.Length + 1)));
            foreach (var (name, winds) in Strips)
            {
                var got = crafts.Select(c => Best(c, winds, crew)).ToList();
                int most = got.Max(g => g.coins);
                md.AppendLine(string.Format(Inv, "| {0} | {1} | {2} |", name, string.Join(" | ", got.Select(g => string.Format(Inv, "{0} (t{1}, {2} goods)", g.coins, g.landedAt, g.goods))), string.Join(", ", crafts.Where((c, i) => got[i].coins == most).Select(Name))));
            }
            md.AppendLine();
        }
        md.AppendLine("How the best play goes on B and C (a crew of 3):").AppendLine();
        foreach (var (name, winds) in Strips.Skip(1))
            foreach (var c in crafts)
                md.AppendLine($"- {name}, {Name(c)}: `{Best(c, winds, 3).how.Trim()}`");
        md.AppendLine();

        md.AppendLine("### When the blow comes and how long it lasts (a crew of 3)").AppendLine();
        md.AppendLine("Wind 2, then wind 5 from the turn shown for the turns shown, then 3, then 2 (the lore: \"a blow in 1 to 4 turns that lasts several\"). Each cell: the sail's coins against the rope's, and which wins.").AppendLine();
        md.AppendLine("| blow from turn | lasts 1 | lasts 2 | lasts 3 | lasts 4 | lasts 6 |").AppendLine("|---|---|---|---|---|---|");
        var tally = new Dictionary<string, int>();
        foreach (int from in new[] { 2, 3, 4, 5, 6, 7 })
        {
            var cells = new List<string>();
            foreach (int lasts in new[] { 1, 2, 3, 4, 6 })
            {
                var w = Blow(from, lasts, 5);
                int sail = Best(Craft.RaftWoven, w, 3).coins, rope = Best(Craft.CatRope, w, 3).coins, own = Best(Craft.RaftOwn, w, 3).coins;
                string win = sail > rope ? "sail" : rope > sail ? "rope" : "even";
                tally[win] = tally.GetValueOrDefault(win) + 1;
                cells.Add(string.Format(Inv, "{0} / {1}: {2}", sail, rope, win));
            }
            md.AppendLine($"| {from} | " + string.Join(" | ", cells) + " |");
        }
        md.AppendLine();
        md.AppendLine("Of these 30 blows: " + string.Join(", ", tally.OrderBy(k => k.Key).Select(k => $"{k.Value} {k.Key}")) + ".").AppendLine();
        md.AppendLine("The same at wind 4 (a lesser blow):").AppendLine();
        md.AppendLine("| blow from turn | lasts 1 | lasts 2 | lasts 3 | lasts 4 | lasts 6 |").AppendLine("|---|---|---|---|---|---|");
        foreach (int from in new[] { 2, 3, 4, 5, 6, 7 })
        {
            var cells = new List<string>();
            foreach (int lasts in new[] { 1, 2, 3, 4, 6 })
            {
                var w = Blow(from, lasts, 4);
                int sail = Best(Craft.RaftWoven, w, 3).coins, rope = Best(Craft.CatRope, w, 3).coins;
                cells.Add(string.Format(Inv, "{0} / {1}: {2}", sail, rope, sail > rope ? "sail" : rope > sail ? "rope" : "even"));
            }
            md.AppendLine($"| {from} | " + string.Join(" | ", cells) + " |");
        }
        md.AppendLine();
    }
}
