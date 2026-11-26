using System.Collections.Generic;

// Who gives each ask on the board (K32, the owner's answer of 2026-11-26: "every job comes from a person"): the board is where the town's people hang their tokens, and every ask on it is one person's real need: a fetch by one whose trade uses the good (the cook for food, a stallholder for a ware no trade uses), a gathering by the cook or the weaver short of hands, a parcel or a passage by one with kin over there, the birds' roost by an elder who keeps the old tales, a chart, a race or a sounding by a boatwright who wants the way known or the boat proved, a feast's catch by the cook, the bell or the anchor off a wreck by the household whose old one lost that boat (the grandchild asks, or the old one when no grandchild is grown), a beast driven off by the fishers or gatherers whose ground it troubles, the jars for the hermit by a cook who sends them, a storm ridden out by an elder who holds that no one is a sailor until then; the asks the people's own needs make (Needs.Board) are theirs already. Of those who fit, the one the ask's id picks (Seeded), never a child and nobody twice on a board when another fits; the giver can offer it face to face (their Talker's ask), and is the one who thanks and pays when it is done.
public sealed class AskGiver
{
    public Ask ask;
    public Person who;
    public string because;
    public Need need;

    public override string ToString() => $"{who?.name}, {who?.trade}: {because}";
}

public static class AskGivers
{
    public const int Salt = 5407;

    public static readonly Dictionary<string, (Job[] jobs, string because)> ByKind = new()
    {
        ["fetch"] = (new[] { Job.Cook, Job.Grower }, "their trade wants it"),
        ["gather"] = (new[] { Job.Cook, Job.Weaver }, "their hands are all at the nets"),
        ["carry"] = (new[] { Job.Weaver, Job.Gatherer, Job.Grower, Job.Cook }, "their kin live over there"),
        ["ferry"] = (new[] { Job.Grower, Job.Weaver, Job.Gatherer, Job.Cook, Job.Fisher }, "they must get across to their kin"),
        ["find"] = (new[] { Job.Elder }, "the old tales say the birds go somewhere"),
        ["chart"] = (new[] { Job.Boatwright, Job.Elder }, "their boats want the way known"),
        ["catch"] = (new[] { Job.Cook }, "they cook the feast tonight"),
        ["raise"] = (new[] { Job.Fisher, Job.Boatwright, Job.Grower, Job.Weaver, Job.Gatherer, Job.Cook, Job.Elder }, "their old one's boat went down there"),
        ["hunt"] = (new[] { Job.Fisher, Job.Gatherer }, "the beast troubles their ground"),
        ["race"] = (new[] { Job.Boatwright, Job.Fisher }, "they built a boat to prove"),
        ["supply"] = (new[] { Job.Cook, Job.Elder }, "they send the hermit water"),
        ["sound"] = (new[] { Job.Boatwright }, "a ship of theirs would go in there"),
        ["weather"] = (new[] { Job.Elder }, "no one is a sailor until then"),
    };

    static bool Grown(Person p) => p.age != AgeBand.Child;

    static List<Person> Fit(List<Person> people, Ask ask, PeopleSettings ps)
    {
        var fit = new List<Person>();
        if (!ByKind.TryGetValue(ask.archetype ?? "", out var row)) return fit;
        string good = ask.steps.Count > 0 ? ask.steps[0].what : null;
        if (ask.archetype == "fetch" && good != null)
        {
            foreach (var p in people)
                if (Grown(p) && System.Array.IndexOf(ps.Uses(p.job), good) >= 0) fit.Add(p);
            if (fit.Count > 0) return fit;
            if (Goods.Food(good))
            {
                fit = people.FindAll(p => Grown(p) && p.job == Job.Cook);
                if (fit.Count > 0) return fit;
            }
        }
        if (ask.archetype == "raise")
        {
            var oldHomes = new HashSet<int>();
            foreach (var p in people)
                if (p.age == AgeBand.Old && p.household >= 0) oldHomes.Add(p.household);
            fit = people.FindAll(p => p.age == AgeBand.Grown && oldHomes.Contains(p.household));
            if (fit.Count == 0) fit = people.FindAll(p => p.age == AgeBand.Old);
            if (fit.Count > 0) return fit;
        }
        if (ask.archetype == "hunt")
        {
            fit = people.FindAll(p => Grown(p) && System.Array.IndexOf(row.jobs, p.job) >= 0 && p.work != null && (p.work.zone == TalkZone.Waterfront || p.work.zone == TalkZone.Garden));
            if (fit.Count > 0) return fit;
        }
        foreach (var j in row.jobs)
        {
            fit = people.FindAll(p => Grown(p) && p.job == j);
            if (fit.Count > 0) return fit;
        }
        return people.FindAll(Grown);
    }

    public static Person GiverOf(List<Person> people, Ask ask, PeopleSettings ps = null, ICollection<Person> busy = null)
    {
        ps ??= PeopleSettings.Default;
        var fit = Fit(people, ask, ps);
        if (fit.Count == 0) fit = people;
        if (fit.Count == 0) return null;
        if (busy != null && busy.Count > 0)
        {
            var free = fit.FindAll(p => !busy.Contains(p));
            if (free.Count > 0) fit = free;
        }
        var t = fit[0].town;
        int key = 17;
        foreach (char c in ask.id ?? "") key = unchecked(key * 31 + c);
        float u = Seeded.Unit(t.seed, t.place, key, Salt);
        return fit[System.Math.Min(fit.Count - 1, (int)(u * fit.Count))];
    }

    public static string Because(Ask ask) => ByKind.TryGetValue(ask.archetype ?? "", out var row) ? row.because : "they need it";

    public static List<AskGiver> Board(Folk folk, IList<Ask> board, int day, DaySky sky, Settlement stock)
    {
        var all = new List<AskGiver>();
        var busy = new HashSet<Person>();
        foreach (var pa in folk.Asks(day, sky, stock))
        {
            pa.ask.by = pa.who.name;
            busy.Add(pa.who);
            all.Add(new AskGiver { ask = pa.ask, who = pa.who, need = pa.need, because = pa.need.ToString() });
        }
        if (board != null)
            foreach (var ask in board)
            {
                var who = GiverOf(folk.people, ask, folk.settings, busy);
                if (who == null) continue;
                folk.Household(who.household);
                busy.Add(who);
                ask.by = who.name;
                all.Add(new AskGiver { ask = ask, who = who, because = Because(ask) });
            }
        return all;
    }
}
