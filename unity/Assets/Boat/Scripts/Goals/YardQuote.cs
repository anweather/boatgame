using System.Collections.Generic;

// What the ship's yard asks, line by line (#1654): the coins for the building, and for each of the goods she needs how many, how many of them the crew brings itself and the rest sold by the yard at its worth, from its own store, kept for ships and never out of them (the city's market has a stock of its own, which can run out); the standing she wants there, and the quote as the yard says it, with what the crew's own goods saved it.
public readonly struct YardLine
{
    public readonly string good;
    public readonly int wanted, own, each;

    public YardLine(string good, int wanted, int own, int each)
    {
        this.good = good;
        this.wanted = wanted;
        this.own = own;
        this.each = each;
    }

    public int Sold => wanted - own;

    public int Coins => Sold * each;

    public int Saved => own * each;
}

public sealed class YardQuote
{
    public readonly List<YardLine> lines = new();
    public int building, standing, stands;
    public string refused;

    public int ForGoods
    {
        get
        {
            int sum = 0;
            foreach (var l in lines) sum += l.Coins;
            return sum;
        }
    }

    public int Saved
    {
        get
        {
            int sum = 0;
            foreach (var l in lines) sum += l.Saved;
            return sum;
        }
    }

    public int Total => building + ForGoods;

    public bool StandingEnough => stands >= standing;

    public bool Open => refused == null && StandingEnough;

    public List<string> Said()
    {
        var said = new List<string>();
        if (refused != null)
        {
            said.Add(refused);
            return said;
        }
        said.Add($"the building: {Coins.Say(building)}");
        foreach (var l in lines)
        {
            if (l.wanted == 0) continue;
            string yours = l.own > 0 ? $", {l.own} of them yours" : "";
            string ours = l.Sold > 0 ? $", {l.Sold} from the yard at {Coins.Say(l.each)}: {Coins.Say(l.Coins)}" : "";
            said.Add($"{l.wanted} {l.good}{yours}{ours}");
        }
        said.Add($"in all: {Coins.Say(Total)}{(Saved > 0 ? $" ({Coins.Say(Saved)} less for what you bring)" : "")}");
        if (!StandingEnough) said.Add($"standing {standing} here, and yours is {stands}");
        return said;
    }
}
