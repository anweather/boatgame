using System.Collections.Generic;

// Casino's rules (D40), the fishing game, for two to four players with the carved tallies, each worth its rank (1 to 13): four to each hand and four face up on the mat, four more each when the hands are empty. A turn plays one tally from the hand: to take (fish) mat tallies of its value and sets of them that add up to it, and whole builds of its value; to build, laying it on mat tallies (or onto another's single build) to make a pile of a value the player still holds a tally for; or to trail it onto the mat, which a player who owns a build and holds its value may not do. Clearing the mat is a sweep, but on the round's last play. At the end the mat goes to the last to take. Points: most tallies 3, most fish 1 (none for a tie), the shell 10 two, the fish 2 one, each 1 one, each sweep one; the most points win, a tie shared.
public sealed class Casino : IGameBoard
{
    public const int PlayersLeast = 2, PlayersMost = 4, HandSize = 4, MatFirst = 4;
    public const int MostTalliesPoints = 3, MostFishPoints = 1, BigTallyPoints = 2, LittleTallyPoints = 1, OnePoints = 1, SweepPoints = 1;
    public const Suit CountedSuit = Suit.Fish, BigTallySuit = Suit.Shell, LittleTallySuit = Suit.Fish;
    public const int BigTallyRank = 10, LittleTallyRank = 2, OneRank = 1, BuildLeast = 2, BuildMost = Cards.HighRank;
    public const int Kinds = 3;

    public enum Kind { Trail, Take, Build }

    public sealed class Pile
    {
        public readonly List<int> tallies = new List<int>();
        public int value, owner = GameBoard.NoOne;
        public bool compound;

        public bool Loose => owner == GameBoard.NoOne;
    }

    readonly Deck deck;
    readonly List<int>[] hands;
    readonly List<int>[] taken;
    readonly int[] sweeps;
    readonly int[] points;
    readonly List<Pile> mat = new List<Pile>();
    readonly List<int> winners = new List<int>();

    public int Players { get; }
    public int Dealer { get; }
    public int Mover { get; private set; }
    public int LastTaker { get; private set; } = GameBoard.NoOne;
    public int Played { get; private set; }
    public bool Over { get; private set; }
    public IReadOnlyList<int> Winners => winners;
    public IReadOnlyList<Pile> Mat => mat;
    public int DeckLeft => deck.Left;

    public Casino(int players, int dealer, int[] order)
    {
        if (players < PlayersLeast || players > PlayersMost) throw new System.ArgumentException("two to four players", nameof(players));
        Players = players;
        Dealer = dealer;
        deck = new Deck(order);
        hands = new List<int>[players];
        taken = new List<int>[players];
        sweeps = new int[players];
        points = new int[players];
        for (int p = 0; p < players; p++)
        {
            hands[p] = new List<int>();
            taken[p] = new List<int>();
        }
        Mover = (dealer + 1) % players;
        deck.Deal(hands, Mover, HandSize);
        for (int i = 0; i < MatFirst; i++) mat.Add(LooseOf(deck.Draw()));
    }

    public Casino(int players, int dealer, int[][] start, int[] matTallies, int mover) : this(players, dealer, Cards.Fresh())
    {
        for (int p = 0; p < players; p++)
        {
            hands[p].Clear();
            hands[p].AddRange(start[p]);
        }
        mat.Clear();
        foreach (var t in matTallies) mat.Add(LooseOf(t));
        while (deck.Left > 0) deck.Draw();
        Mover = mover;
    }

    public static BoardMove Trail(int slot) => new BoardMove(slot, 0);

    public static BoardMove Take(int slot, long piles) => new BoardMove(slot + HandSize * (int)Kind.Take, piles);

    public static BoardMove Build(int slot, int value, long piles) => new BoardMove(slot + HandSize * ((int)Kind.Build + Kinds * value), piles);

    public static int SlotOf(BoardMove m) => m.A % HandSize;

    public static Kind KindOf(BoardMove m) => (Kind)(m.A / HandSize % Kinds);

    public static int BuildValueOf(BoardMove m) => m.A / (HandSize * Kinds);

    public static int Value(int tally) => Cards.RankOf(tally);

    public IReadOnlyList<int> Hand(int player) => hands[player];

    public IReadOnlyList<int> TakenBy(int player) => taken[player];

    public int Sweeps(int player) => sweeps[player];

    public int Points(int player) => points[player];

    public bool ToMove(int player) => !Over && player == Mover;

    public bool Legal(int player, BoardMove move)
    {
        if (!ToMove(player) || move.A < 0 || move.B < 0) return false;
        int slot = SlotOf(move);
        if (slot >= hands[player].Count) return false;
        var chosen = Chosen(move.B);
        if (chosen == null) return false;
        int value = Value(hands[player][slot]);
        switch (KindOf(move))
        {
            case Kind.Trail:
                return move.A == slot && chosen.Count == 0 && !MustKeepBuild(player);
            case Kind.Take:
                return move.A == slot + HandSize * (int)Kind.Take && chosen.Count > 0 && Takes(value, chosen);
            default:
                int v = BuildValueOf(move);
                return v >= BuildLeast && v <= BuildMost && chosen.Count > 0 && HoldsBesides(player, slot, v) && Builds(value, v, chosen);
        }
    }

    public bool Play(int player, BoardMove move)
    {
        if (!Legal(player, move)) return false;
        int slot = SlotOf(move), tally = hands[player][slot];
        hands[player].RemoveAt(slot);
        var chosen = Chosen(move.B);
        Played++;
        bool last = deck.Left == 0 && AllEmpty();
        switch (KindOf(move))
        {
            case Kind.Trail:
                mat.Add(LooseOf(tally));
                break;
            case Kind.Take:
                taken[player].Add(tally);
                foreach (var pile in chosen) taken[player].AddRange(pile.tallies);
                RemoveAll(chosen);
                LastTaker = player;
                if (mat.Count == 0 && !last) sweeps[player]++;
                break;
            default:
                var built = new Pile { value = BuildValueOf(move), owner = player };
                built.tallies.Add(tally);
                int sum = Value(tally);
                foreach (var pile in chosen)
                {
                    built.tallies.AddRange(pile.tallies);
                    sum += pile.value;
                }
                built.compound = sum > built.value;
                RemoveAll(chosen);
                mat.Add(built);
                break;
        }
        Mover = (Mover + 1) % Players;
        if (!AllEmpty()) return true;
        if (deck.Left >= Players * HandSize) deck.Deal(hands, (Dealer + 1) % Players, HandSize);
        else EndRound();
        return true;
    }

    public void Choices(int player, List<BoardMove> into)
    {
        into.Clear();
        if (!ToMove(player)) return;
        var hand = hands[player];
        for (int s = 0; s < hand.Count; s++)
        {
            int v = Value(hand[s]);
            long all = 0;
            for (int i = 0; i < mat.Count; i++)
            {
                if (mat[i].value == v)
                {
                    all |= 1L << i;
                    Add(into, player, Take(s, 1L << i));
                }
                for (int j = i + 1; j < mat.Count; j++)
                    if (mat[i].Loose && mat[j].Loose && mat[i].value + mat[j].value == v) Add(into, player, Take(s, (1L << i) | (1L << j)));
                for (int o = 0; o < hand.Count; o++)
                    if (o != s && (Value(hand[o]) == v + mat[i].value || Value(hand[o]) == mat[i].value)) Add(into, player, Build(s, Value(hand[o]), 1L << i));
            }
            if (all != 0) Add(into, player, Take(s, all));
            Add(into, player, Trail(s));
        }
    }

    public int[] SeenBy(int player)
    {
        var seen = new List<int> { Mover, Dealer, deck.Left, Over ? 1 : 0, Players, LastTaker };
        for (int p = 0; p < Players; p++)
        {
            seen.Add(hands[p].Count);
            foreach (var t in hands[p]) seen.Add(player == GameBoard.Everyone || player == p ? t : Cards.Hidden);
            seen.Add(taken[p].Count);
            seen.Add(sweeps[p]);
            seen.Add(points[p]);
        }
        seen.Add(mat.Count);
        foreach (var pile in mat)
        {
            seen.Add(pile.tallies.Count);
            seen.Add(pile.value);
            seen.Add(pile.owner);
            seen.Add(pile.compound ? 1 : 0);
            seen.AddRange(pile.tallies);
        }
        return seen.ToArray();
    }

    void Add(List<BoardMove> into, int player, BoardMove m)
    {
        if (Legal(player, m) && !into.Contains(m)) into.Add(m);
    }

    static Pile LooseOf(int tally)
    {
        var pile = new Pile { value = Value(tally) };
        pile.tallies.Add(tally);
        return pile;
    }

    List<Pile> Chosen(long mask)
    {
        var chosen = new List<Pile>();
        if (mask < 0 || mask >> mat.Count != 0) return null;
        for (int i = 0; i < mat.Count; i++)
            if ((mask >> i & 1) != 0) chosen.Add(mat[i]);
        return chosen;
    }

    void RemoveAll(List<Pile> chosen)
    {
        foreach (var pile in chosen) mat.Remove(pile);
    }

    bool AllEmpty()
    {
        foreach (var h in hands) if (h.Count > 0) return false;
        return true;
    }

    bool MustKeepBuild(int player)
    {
        foreach (var pile in mat)
            if (pile.owner == player)
                foreach (var t in hands[player])
                    if (Value(t) == pile.value) return true;
        return false;
    }

    bool HoldsBesides(int player, int slot, int value)
    {
        for (int s = 0; s < hands[player].Count; s++)
            if (s != slot && Value(hands[player][s]) == value) return true;
        return false;
    }

    static bool Takes(int value, List<Pile> chosen)
    {
        var loose = new List<int>();
        foreach (var pile in chosen)
        {
            if (!pile.Loose) { if (pile.value != value) return false; }
            else loose.Add(pile.value);
        }
        return Splits(loose, value);
    }

    static bool Builds(int played, int value, List<Pile> chosen)
    {
        var loose = new List<int>();
        int raised = 0, raisedCount = 0;
        foreach (var pile in chosen)
        {
            if (pile.Loose) { loose.Add(pile.value); continue; }
            if (pile.value == value) continue;
            if (pile.compound || pile.value > value) return false;
            raised += pile.value;
            raisedCount++;
        }
        if (raisedCount > 1) return false;
        int need = value - played - raised;
        if (need < 0) return false;
        return WithGroup(loose, need, value);
    }

    static bool WithGroup(List<int> loose, int need, int value)
    {
        var used = new bool[loose.Count];
        return Group(loose, used, 0, need, value);
    }

    static bool Group(List<int> loose, bool[] used, int from, int need, int value)
    {
        if (need == 0) return Splits(Rest(loose, used), value);
        for (int i = from; i < loose.Count; i++)
        {
            if (used[i] || loose[i] > need) continue;
            used[i] = true;
            bool ok = Group(loose, used, i + 1, need - loose[i], value);
            used[i] = false;
            if (ok) return true;
        }
        return false;
    }

    static List<int> Rest(List<int> loose, bool[] used)
    {
        var rest = new List<int>();
        for (int i = 0; i < loose.Count; i++) if (!used[i]) rest.Add(loose[i]);
        return rest;
    }

    public static bool Splits(List<int> values, int value)
    {
        var sorted = new List<int>(values);
        sorted.Sort((a, b) => b.CompareTo(a));
        return Fill(sorted, new bool[sorted.Count], value);
    }

    static bool Fill(List<int> values, bool[] used, int value)
    {
        int first = System.Array.IndexOf(used, false);
        if (first < 0) return true;
        used[first] = true;
        bool ok = Complete(values, used, value, value - values[first], first + 1);
        used[first] = false;
        return ok;
    }

    static bool Complete(List<int> values, bool[] used, int value, int need, int from)
    {
        if (need == 0) return Fill(values, used, value);
        if (need < 0) return false;
        for (int i = from; i < values.Count; i++)
        {
            if (used[i] || values[i] > need) continue;
            used[i] = true;
            bool ok = Complete(values, used, value, need - values[i], i + 1);
            used[i] = false;
            if (ok) return true;
        }
        return false;
    }

    void EndRound()
    {
        if (LastTaker != GameBoard.NoOne)
            foreach (var pile in mat) taken[LastTaker].AddRange(pile.tallies);
        mat.Clear();
        var counts = new int[Players];
        var counted = new int[Players];
        for (int p = 0; p < Players; p++)
        {
            counts[p] = taken[p].Count;
            int score = sweeps[p] * SweepPoints;
            foreach (var t in taken[p])
            {
                if (Cards.SuitOf(t) == CountedSuit) counted[p]++;
                if (t == Cards.Of(BigTallySuit, BigTallyRank)) score += BigTallyPoints;
                if (t == Cards.Of(LittleTallySuit, LittleTallyRank)) score += LittleTallyPoints;
                if (Cards.RankOf(t) == OneRank) score += OnePoints;
            }
            points[p] = score;
        }
        var most = GameBoard.Best(counts);
        if (most.Count == 1) points[most[0]] += MostTalliesPoints;
        var mostFish = GameBoard.Best(counted);
        if (mostFish.Count == 1) points[mostFish[0]] += MostFishPoints;
        Over = true;
        winners.AddRange(GameBoard.Best(points));
    }
}
