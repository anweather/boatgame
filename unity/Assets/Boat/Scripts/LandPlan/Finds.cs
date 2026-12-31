using System;
using System.Collections.Generic;

// What one finds where a view pointed (D36, -trails-to-views): the one table of the things somebody left on a raft on a reef, a canoe on a far shore, the shore of an island behind and beside the landing of somebody's home; each is something to use, something to give to one of the near isle's people (To, who keeps it and says a line to it, and another line to the next; but Maru gives the sail back) or something to know, a mark for the crew's chart. Which of them lies where is TrailFinds'; how it is held, taken once, shared and saved is the loose things' (FoundThings).
public enum Find
{
    None,
    MarusSail,
    BoatHook,
    CarvedTern,
    MarkedBark,
    SpareOar,
    RopeFid,
    WarningStick,
    Torch,
    ShellString,
    NameBoard,
    Flax,
    CountCord,
    KnottedWay,
}

public enum FindSort
{
    Use,
    Give,
    Know,
}

public enum FindPlace
{
    MarusRaft,
    Raft,
    Canoe,
    Isle,
    Homes,
}

public sealed class FindRow
{
    public readonly Find find;
    public readonly FindSort sort;
    public readonly FindPlace place;
    public readonly string what, to, says, again, home;

    public FindRow(Find find, FindSort sort, FindPlace place, string what, string to = null, string says = null, string again = null, string home = null)
    {
        this.find = find;
        this.sort = sort;
        this.place = place;
        this.what = what;
        this.to = to;
        this.says = says;
        this.again = again;
        this.home = home;
    }

    public bool TheirsToKeep => again != null;
}

public static class Finds
{
    public static readonly FindRow[] All =
    {
        new(Find.MarusSail, FindSort.Use, FindPlace.MarusRaft, "a new sail, rolled and never bent on", "Maru", "I wove that sail to leave with. I stopped here; you go on."),
        new(Find.BoatHook, FindSort.Use, FindPlace.Raft, "a boat hook, laid ready by the rail"),
        new(Find.CarvedTern, FindSort.Give, FindPlace.Raft, "a small tern, cut from driftwood", "Keo", "That is our tern, only small! Somebody could see her from out there.", "Another one! Now they are a flock.",
            "I know that bird. She stands on the hill across the water, only big. Who over there would want her small?"),
        new(Find.MarkedBark, FindSort.Know, FindPlace.Raft, "a piece of bark with a shore scratched in it"),
        new(Find.SpareOar, FindSort.Use, FindPlace.Canoe, "a second oar, laid along the thwarts"),
        new(Find.RopeFid, FindSort.Give, FindPlace.Canoe, "a rope maker's bone fid", "Isako", "My thumb wore that hollow. I lent it to somebody who said a week.", "And here is its mate. I was a great one for lending.",
            "A rope maker's bone, with somebody's thumb in it. We only knot here. Across the water they turn a wheel."),
        new(Find.WarningStick, FindSort.Know, FindPlace.Canoe, "a stick with a ring cut round it, and round again"),
        new(Find.Torch, FindSort.Use, FindPlace.Isle, "a torch kept dry under a stone"),
        new(Find.ShellString, FindSort.Give, FindPlace.Isle, "a string of white shells, the last one red", "Vaea", "My sister strings them so, the red one last. She has been out farther than she told me.", "One more of hers. How many beaches has she walked?",
            "The red one last. I have seen that done across the water, by hands with salt on them."),
        new(Find.NameBoard, FindSort.Know, FindPlace.Isle, "a board with the island's name cut in it"),
        new(Find.Flax, FindSort.Use, FindPlace.Homes, "a bundle of flax, tied for carrying"),
        new(Find.CountCord, FindSort.Give, FindPlace.Homes, "a cord with a knot for every day", "Sina", "Every knot is a day somebody looked for my sail. I had better go and be seen.", "Another cord. I must learn to come home sooner.",
            "A knot a day, so somebody was waited for. Across the water one stands out on the reef all day. Ask there."),
        new(Find.KnottedWay, FindSort.Know, FindPlace.Homes, "two sticks and a shell tied for a way over the sea"),
    };

    static readonly Dictionary<Find, FindRow> rows = new();

    static Finds()
    {
        foreach (var r in All) rows[r.find] = r;
    }

    public static FindRow Of(Find find) => rows.TryGetValue(find, out var r) ? r : null;

    public static string AtHome(int find) => Of((Find)find)?.home;

    public static List<Find> At(FindPlace place)
    {
        var all = new List<Find>();
        foreach (var r in All)
            if (r.place == place) all.Add(r.find);
        return all;
    }
}
