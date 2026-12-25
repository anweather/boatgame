using System.Collections.Generic;

// Who is who in the home village (#149): each of its twenty-four, household by household in the order the plan and the talk's people have them (HomeVillageData, TalkTowns.Household), given one of the forty people by name, always the same one; the cloth they wear above and below, of the village's own dyes and fit for a warm shore; whether they wear a hat out of doors; and for a child, whose child: a child's skin, hair and face are made from both parents' (PersonKin), so they look like them.
public readonly struct HomePerson
{
    public readonly int hut;
    public readonly string is_, upper, lower, dye;
    public readonly int mother, father;
    public readonly bool hat;

    public HomePerson(int hut, string is_, string upper, string lower, string dye, bool hat = false, int mother = -1, int father = -1)
    {
        this.hut = hut;
        this.is_ = is_;
        this.upper = upper;
        this.lower = lower;
        this.dye = dye;
        this.hat = hat;
        this.mother = mother;
        this.father = father;
    }
}

public static class HomeCast
{
    const string Gold = "c08a2e", Indigo = "2f4a72", Linen = "d8cbae", Red = "a8402c", Leaf = "5f6e3c", Mat = "b79a62", Rust = "8c5636", Sky = "5f8296";

    public const int Nel = 0, Kas = 1, Ratasen = 2, Pogok = 3, Vikir = 4, Nek = 5, Riramu = 6, Famer = 7, Moralik = 8, Sano = 9, Tarith = 10, Kal = 11, Sugon = 12, Rar = 13, Niloth = 14, Sukir = 15, Loth = 16, Kemu = 17, Neth = 18, Zer = 19, Zenogok = 20, Viri = 21, Pono = 22, Potath = 23, Count = 24;

    public static readonly HomePerson[] All =
    {
        new(HomeVillageData.Kept, "ten Grower", Gold, Leaf, Red),
        new(HomeVillageData.Kept, "Diver", Leaf, Linen, Gold, true),
        new(HomeVillageData.Kept, "ten Old woman", Red, Indigo, Gold),
        new(HomeVillageData.Kept, "ten Girl", Red, Linen, Gold, false, Nel, Kas),
        new(HomeVillageData.Kept, "Child 4", Indigo, Linen, Red, false, Nel, Kas),
        new(HomeVillageData.Weaver, "ten Weaver", Gold, Linen, Indigo),
        new(HomeVillageData.Weaver, "Lore keeper", Linen, Rust, Gold),
        new(HomeVillageData.NetMender, "Cooper", Leaf, Indigo, Red),
        new(HomeVillageData.FisherFamily, "ten Fisher", Indigo, Linen, Red, true),
        new(HomeVillageData.FisherFamily, "Sailmaker", Red, Mat, Indigo),
        new(HomeVillageData.FisherFamily, "Child 3", Gold, Indigo, Red, false, Sano, Moralik),
        new(HomeVillageData.FisherFamily, "ten Boy", Gold, Linen, Red, false, Sano, Moralik),
        new(HomeVillageData.FisherFamily, "Child 1", Sky, Linen, Gold, false, Sano, Moralik),
        new(HomeVillageData.FisherPair, "ten Cook", Linen, Red, Indigo),
        new(HomeVillageData.FisherPair, "Ferry hand", Sky, Gold, Red),
        new(HomeVillageData.Boatwright, "Boatwright", Mat, Linen, Indigo),
        new(HomeVillageData.Boatwright, "ten Second sailor", Red, Indigo, Gold),
        new(HomeVillageData.Boatwright, "Child 5", Gold, Rust, Indigo, false, Loth, Sukir),
        new(HomeVillageData.Elders, "ten Old man", Linen, Red, Indigo),
        new(HomeVillageData.Elders, "Lamp keeper", Rust, Linen, Red),
        new(HomeVillageData.ReefFamily, "Fisher", Linen, Leaf, Red),
        new(HomeVillageData.ReefFamily, "Salt maker", Gold, Linen, Indigo, true),
        new(HomeVillageData.ReefFamily, "Child 6", Indigo, Gold, Red, false, Zenogok, Viri),
        new(HomeVillageData.ReefFamily, "Child 2", Red, Linen, Sky, false, Zenogok, Viri),
    };

    public static List<int> GrownOf(int hut)
    {
        var got = new List<int>();
        for (int i = 0; i < All.Length; i++) if (All[i].hut == hut && All[i].mother < 0) got.Add(i);
        return got;
    }

    public static List<PersonRow> Rows(PeopleRows rows)
    {
        var got = new List<PersonRow>();
        foreach (var h in All)
        {
            var row = PersonKin.Dressed(PersonKin.Named(rows, h.is_), h.upper, h.lower, h.dye);
            if (got.Count == Famer) row.skin = PersonKin.Named(rows, "Rope maker").skin;
            got.Add(h.mother < 0 ? row : PersonKin.ChildOf(row, got[h.mother], got[h.father], got.Count));
        }
        return got;
    }
}
