using System.Collections.Generic;

// Why a person is doing what they are doing (K31), in a short line in their city's voice: each part of their day carries a reason (asleep, at home, at the market, at work, at the well, out at dusk, sheltering, sent home by a storm's sign, holding still, calling on someone who owes them, hungry, short of what their trade uses, worried by their city's creature, or the city's own custom), and the line is the compendium's (its voice.json's days block): a trade's own line at work, else the reason's. A walk gives the reason of where it goes. Which line is Seeded by the person, the day and the part, never a roll.
public static class Reasons
{
    public const int Salt = 5203;

    public static string[] LinesOf(CityVoice v, string why)
    {
        if (v == null || why == null) return null;
        if (why.StartsWith("work:"))
        {
            string trade = why.Substring(5);
            if (v.work != null && v.work.TryGetValue(trade, out var own)) return own;
            why = "work";
        }
        return v.reasons != null && v.reasons.TryGetValue(why, out var l) ? l : null;
    }

    public static string Line(Person p, DayPart part, int day)
    {
        var v = p.town.CityVoice;
        var lines = LinesOf(v, part.why) ?? LinesOf(v, part.Walking ? part.toward.ToString().ToLowerInvariant() : part.doing.ToString().ToLowerInvariant()) ?? LinesOf(v, "home");
        if (lines == null || lines.Length == 0) return "";
        int k = System.Math.Min(lines.Length - 1, (int)(Seeded.Unit(p.town.seed, p.town.place, p.index, Salt + day * 37 + (int)(part.from * 4f)) * lines.Length));
        var slots = new Dictionary<string, string> { ["good"] = part.good ?? "", ["name"] = part.name ?? "", ["trade"] = p.trade ?? "" };
        return TalkWords.Fill(lines[k], slots);
    }
}
