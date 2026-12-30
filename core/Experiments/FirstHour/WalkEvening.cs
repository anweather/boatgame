// The hens of the first evening (-first-evening) in the walked hour: the rule runs from dusk with the crew where the hour has them, so the pole slips when they are near enough to hear it, whatever they are at; once their hands are free they go after the hens (EveningCrew), and what then happens is written among the hour's moments.
using System.Linq;

public sealed partial class Walk
{
    EveningCrew hens;
    int hensDay = -1, hensBook;
    bool hensTried;

    void Beasts(EveningKind kind)
    {
        var beasts = new VillageBeasts(alive, true);
        if (hens == null) hens = new EveningCrew(beasts, kind, at) { acts = false };
        else hens.Midnight(beasts);
        hensDay = alive.day;
    }

    void Night()
    {
        if (hens == null || hensTried) return;
        if (!hens.acts) hens.Stands(at);
        hens.Steps(world, Seconds);
        for (; hensBook < hens.book.Count; hensBook++) Tells(hens.book[hensBook][7..]);
    }

    void Tells(string what)
    {
        if (what.Contains("creaks")) Meets(Kind.Sees, "the hens' pole creaks and slips at one end");
        else if (what.Contains("flies out")) Meets(Kind.Sees, "three hens fly squawking out of the dark, past their legs");
        else if (what.Contains("arms again")) Meets(Kind.Friend, "the lamp came too close: the hen is out of the arms again");
        else if (what.Contains("fright")) Meets(Kind.Friend, $"{what}, and somebody laughs");
        else if (what.Contains("in somebody's arms")) Meets(Kind.Does, $"{what}, and no lamp near her");
        else if (what.Contains("pole")) Meets(Kind.Given, $"{what}, home");
        else if (what.Contains("herself")) Meets(Kind.Sees, what);
        else Meets(Kind.Friend, "all three on their pole");
    }

    bool Hens()
    {
        if (hens == null || hensTried || double.IsNaN(hens.Began)) return false;
        double from = played;
        Meets(Kind.Does, "off after the hens, with a lamp");
        hens.acts = true;
        while (double.IsNaN(hens.Ended) && !Over)
        {
            Passes(HensOut.Tick);
            at = hens.Middle;
        }
        hensTried = true;
        Notes(Kind.Friend, $"the hens took {(played - from) / 60.0:0.0} min, {hens.Brought} by hand, {hens.Frights} frights");
        return true;
    }
}
