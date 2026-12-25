using System;

// Paying the wright for the next piece of the ship with the hands (-ship-on-the-slip with -trade, #1655): coins laid on the bench beside the tallies, a hand at a time, by whoever has them; nothing is taken until the whole of the piece's price lies there and the crew stands well enough; then the wright's hand comes down on it (Takes), the tally is cut (Cuts), and only when the knife is through is the piece paid for (Shipyard.Pay), what lay over given back. A crew its village has given to (VillageGift) that cannot pay has the next piece begun on its word (OnTheirWord, or all it has laid down and it is not enough): its coins go back to it, and what is owed is what the bench asks for next, paid the same way (Settled) before any other piece. Taken back before the knife begins, the bargain is off. No words here: Answer says what happened, and the wright's lines are the city's. Kept by the host, as the coins are; what lies on the bench goes back into the purses it came from when the crew sails (GiveBack) and is written so by a save, though it lies there still (AsIfGivenBack), so no coin is ever only on a bench.
public sealed class SlipPay
{
    public enum Answer { None, NotYet, StandingLow, Building, Taken, Cut, Refused, GivenBack, OnYourWord, Settled }

    public const float Takes = 1.4f, Cuts = 2.6f;

    readonly CrewAsks asks;
    readonly System.Collections.Generic.SortedDictionary<string, int> from = new(StringComparer.Ordinal);
    readonly Hoard bench = new(HoardKind.Chest);
    double begun = double.NaN;

    public SlipPay(CrewAsks asks) => this.asks = asks;

    public int Laid => bench.coins;

    public bool Bargained => !double.IsNaN(begun);

    public Hoard Bench => bench;

    int Asked(out bool open)
    {
        if (asks.yard is { owed: > 0 } owing)
        {
            open = true;
            return owing.owed;
        }
        var q = asks.yard?.Quote(asks.economy, asks.yard.city, asks.journal, null);
        open = q != null && q.Open && q.pieces.Count > 0;
        return q == null ? 0 : q.Total;
    }

    public int Price => Asked(out _);

    public Answer Lay(string player, int coins, double now)
    {
        if (asks.yard == null || asks.yard.Left == 0 && asks.yard.owed == 0 || Bargained || coins <= 0) return Answer.Refused;
        int moved = Math.Min(coins, asks.Purse(player).coins);
        if (moved <= 0 || !asks.Purse(player).MoveCoins(bench, moved)) return Answer.Refused;
        from[player] = (from.TryGetValue(player, out int had) ? had : 0) + moved;
        int price = Asked(out bool open);
        if (!open) return asks.yard.Stands(asks.journal) < asks.yard.Next.standing ? Answer.StandingLow : Answer.Refused;
        if (bench.coins < price) return asks.Purse(player).coins == 0 && OnTheirWord(player, now) ? Answer.OnYourWord : Answer.NotYet;
        begun = now;
        return Answer.Taken;
    }

    public bool Trusted => asks.yard != null && !Bargained && asks.yard.Trusts(asks.yard.city) && Asked(out bool open) > 0 && open;

    public bool OnTheirWord(string player, double now)
    {
        if (!Trusted) return false;
        GiveBack();
        return asks.BeginOnTheirWord(player, now) > 0;
    }

    public Answer Pour(string player, double now) => Lay(player, Price - Laid, now);

    public Answer Hand(string player, double now)
    {
        if (Laid == 0 && asks.Purse(player).coins == 0 && OnTheirWord(player, now)) return Answer.OnYourWord;
        if (Price > Laid && asks.Purse(player).coins > 0) return Pour(player, now);
        return TakeBack(player, now) > 0 ? Answer.GivenBack : Answer.Refused;
    }

    public bool StandingLow => asks.yard is { owed: 0, Left: > 0 } && asks.yard.Stands(asks.journal) < asks.yard.Next.standing;

    public void Show(int laid, bool bargained) => (bench.coins, begun) = (laid, bargained ? 0.0 : double.NaN);

    public int TakeBack(string player, double now)
    {
        if (Bargained && now - begun >= Takes || !from.TryGetValue(player, out int mine)) return 0;
        begun = double.NaN;
        from.Remove(player);
        return bench.MoveCoins(asks.Purse(player), mine) ? mine : 0;
    }

    public void GiveBack()
    {
        begun = double.NaN;
        foreach (var (player, coins) in from) bench.MoveCoins(asks.Purse(player), coins);
        from.Clear();
    }

    public string AsIfGivenBack(Func<string> written)
    {
        var (laid, bargain) = (new System.Collections.Generic.SortedDictionary<string, int>(from, StringComparer.Ordinal), begun);
        GiveBack();
        try { return written(); }
        finally
        {
            foreach (var (player, coins) in laid)
                if (asks.Purse(player).MoveCoins(bench, coins)) from[player] = coins;
            begun = bargain;
        }
    }

    public float Cutting(double now) => !Bargained ? 0f : (float)Math.Clamp((now - begun - Takes) / Cuts, 0.0, 1.0);

    public Answer Step(double now)
    {
        if (!Bargained || Cutting(now) < 1f) return Answer.None;
        begun = double.NaN;
        bool settles = asks.yard.owed > 0;
        int paid = settles ? asks.yard.Settle(asks.economy, asks.yard.city, bench) : asks.yard.Pay(asks.economy, asks.yard.city, asks.journal, bench, null, now);
        if (paid < 0)
        {
            GiveBack();
            return Answer.Refused;
        }
        int left = bench.coins;
        foreach (string player in new System.Collections.Generic.List<string>(from.Keys))
        {
            int back = Math.Min(left, from[player]);
            if (back > 0) bench.MoveCoins(asks.Purse(player), back);
            left -= back;
        }
        from.Clear();
        return settles ? Answer.Settled : Answer.Cut;
    }
}
