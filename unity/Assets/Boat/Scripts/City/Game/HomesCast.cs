using System.Collections.Generic;
using UnityEngine;

// Who is who on an ordinary island (HomesLand): each of a place's people given one of the people by name from the seed, a man and a woman to a home that has two, the old ones old, a child its parents' child, everyone's face a little their own (PersonKin.Another) and in the cloth their people wear there (HomesHand.Cloths). Who comes in which order is HomesFolk's: a home at a time, its old, its children, its grown.
public static class HomesCast
{
    public const int Salt = 9981;

    public static readonly string[] Women = { "ten Weaver", "ten Grower", "ten Second sailor", "Pilot", "Baker", "Weaver", "Sailmaker", "Healer", "Fisher", "Ferry hand", "Grower", "Sled maker" };
    public static readonly string[] Men = { "ten Sailor", "ten Fisher", "ten Cook", "Ice cutter", "Herder", "Carpenter", "Cook", "Boatwright", "Trader", "Diver", "Smith", "Salt maker" };
    public static readonly string[] OldWomen = { "ten Old woman", "Net mender", "Lamp keeper", "Lore keeper" }, OldMen = { "ten Old man", "Cooper", "Rope maker" };
    public static readonly string[] Children = { "ten Boy", "ten Girl", "Child 1", "Child 2", "Child 3", "Child 4", "Child 5", "Child 6" };

    public sealed class One
    {
        public int index, age;
        public HomesHouse home;
        public PersonRow row;
        public bool hat;
    }

    static string Hex(Color c)
    {
        Color32 b = c;
        return b.r.ToString("x2") + b.g.ToString("x2") + b.b.ToString("x2");
    }

    public static List<One> Of(HomesLaid laid, PeopleRows rows)
    {
        int seed = laid.home.Seed;
        var all = new List<One>();
        string Cloth(int who, int k) => Hex(KitMesh.ColourOf(laid.hand.Cloths[HomesHands.Pick(seed + who, k, Salt, laid.hand.Cloths.Length)]));
        PersonRow Row(int who, string[] from, int k) => PersonKin.Another(PersonKin.Dressed(PersonKin.Named(rows, from[(HomesHands.Pick(seed, k, Salt + 1, from.Length) + who) % from.Length]), Cloth(who, 3), Cloth(who, 4), Cloth(who, 5)), seed + who * 17);
        foreach (var h in laid.Homes)
        {
            if (h.lot.People == 0) continue;
            int first = all.Count, grownFrom = first + h.lot.old + h.lot.children;
            var parents = new PersonRow[2];
            for (int k = 0; k < h.lot.grown; k++)
            {
                bool woman = h.lot.grown == 1 ? HomesHands.U(h.seed, 6, Salt) < 0.5f : k == 0;
                parents[Mathf.Min(k, 1)] = Row(grownFrom + k, woman ? Women : Men, woman ? 1 : 2);
            }
            void Add(int age, PersonRow row) => all.Add(new One { index = all.Count, age = age, home = h, row = row, hat = age >= 0 && HomesHands.U(seed + all.Count, 7, Salt) < 0.35f });
            for (int k = 0; k < h.lot.old; k++) Add(1, HomesHands.U(h.seed, 8 + k, Salt) < 0.5f ? Row(first + k, OldWomen, 3) : Row(first + k, OldMen, 4));
            for (int k = 0; k < h.lot.children; k++)
            {
                var child = Row(first + h.lot.old + k, Children, 5);
                Add(-1, parents[0] == null ? child : PersonKin.ChildOf(child, parents[0], parents[1] ?? parents[0], seed + first + k));
            }
            for (int k = 0; k < h.lot.grown; k++) Add(0, parents[Mathf.Min(k, 1)]);
        }
        return all;
    }
}
