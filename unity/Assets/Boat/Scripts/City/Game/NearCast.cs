using System.Collections.Generic;

// Who is who in the near village (#1571, D61): each of its twelve (NearVillageFolk.People, by the same numbers) given one of the forty people by name, none of them the home village's (HomeCast), in the cloth this isle wears, linen and flax blue with a thread of red; and for a child whose child, so they look like both.
public static class NearCast
{
    const string Blue = "4f6fa3", Linen = "ddd2b8", Red = "b0412c", White = "e8e4d8", Saffron = "c98f2e", Coral = "c9705a", Leaf = "56683a", Mat = "b79a62", Indigo = "2f4a72";

    public static readonly HomePerson[] All =
    {
        new(NearVillage.Salters, "Healer", White, Blue, Red, true),
        new(NearVillage.Salters, "Carpenter", Blue, Linen, Red),
        new(NearVillage.Salters, "ten Girl", Saffron, Linen, Red, false, NearVillageFolk.Vaea, NearVillageFolk.Tovi),
        new(NearVillage.Salters, "Child 5", Linen, Blue, Red, false, NearVillageFolk.Vaea, NearVillageFolk.Tovi),
        new(NearVillage.FlaxGrowers, "Smith", Leaf, Linen, Blue, true),
        new(NearVillage.FlaxGrowers, "Baker", Blue, Linen, Red),
        new(NearVillage.FlaxGrowers, "Child 3", Red, Linen, Blue, false, NearVillageFolk.Meri, NearVillageFolk.Hano),
        new(NearVillage.RopeMaker, "Weaver", Red, Mat, Linen),
        new(NearVillage.RopeMaker, "Rope maker", Mat, Linen, Red),
        new(NearVillage.Gleaners, "Sled maker", Coral, Indigo, Linen, true),
        new(NearVillage.Gleaners, "ten Sailor", Indigo, Linen, Red),
        new(NearVillage.StallKeeper, "Cook", Saffron, Linen, Blue),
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
        for (int i = 0; i < All.Length; i++)
        {
            var h = All[i];
            var row = PersonKin.Dressed(PersonKin.Named(rows, h.is_), h.upper, h.lower, h.dye);
            got.Add(h.mother < 0 ? row : PersonKin.ChildOf(row, got[h.mother], got[h.father], 100 + i));
        }
        return got;
    }
}
