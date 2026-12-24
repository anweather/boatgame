using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Who lives in each house of the fjord town, by what its plan says of it: eight kinds of household (a fisher, somebody with lodgers, the smith, the boat builder, a shopkeeper, the priest, a sheep farmer, somebody nobody visits), its people, its paints and cloth, the hand its rooms are laid by, and the one thing that is only theirs. A household takes what its nearest houses of the same kind do not have, so no two neighbours are alike.
public enum FjordLiving { Fisher, Lodgers, Smith, BoatBuilder, Shopkeeper, Priest, SheepFarmer, Alone }

public sealed class FjordHousehold
{
    public readonly string home, own;
    public readonly FjordLiving living;
    public readonly int people, seed;
    public readonly bool left;
    public readonly int hand;
    public readonly string dado, wall, wood, cloth, cover, second;

    FjordHousehold(string home, FjordLiving living, string own, int people, int seed, bool left, int hand, int paint, int dye)
    {
        this.hand = hand;
        this.home = home;
        this.living = living;
        this.own = own;
        this.people = people;
        this.seed = seed;
        this.left = left;
        (dado, wall, wood) = Paints[paint];
        (cloth, cover, second) = Dyes[dye];
    }

    public static readonly (string dado, string wall, string wood)[] Paints =
    {
        (CityLooks.StoodBlue, CityLooks.StoodWorn, CityLooks.RustBoard), (CityLooks.StoodGreen, CityLooks.StoodOchre, CityLooks.BlueBoard), (CityLooks.StoodWorn, CityLooks.StoodWorn, CityLooks.BlueBoard),
        (CityLooks.StoodRed, CityLooks.StoodWorn, CityLooks.GreenBoard), (CityLooks.StoodGreen, CityLooks.StoodWhite, CityLooks.RustBoard), (CityLooks.StoodBlue, CityLooks.StoodWhite, CityLooks.GoldBoard),
        (CityLooks.StoodOchre, CityLooks.StoodWorn, CityLooks.GreenBoard),
    };

    static readonly (string cloth, string cover, string second)[] Dyes =
    {
        (CityLooks.Madder, CityLooks.Woad, CityLooks.Linen), (CityLooks.Woad, CityLooks.Madder, CityLooks.Cloth), (CityLooks.Linen, CityLooks.Russet, CityLooks.Woad), (CityLooks.Saffron, CityLooks.Woad, CityLooks.Madder), (CityLooks.Russet, CityLooks.Linen, CityLooks.Saffron),
    };

    public static readonly Dictionary<FjordLiving, string[]> Owns = new()
    {
        [FjordLiving.Fisher] = new[] { "a boat in full sail hung from a beam", "a whale's backbone to sit on", "a string of floats, one for every lost net", "a halibut's tail nailed over the door" },
        [FjordLiving.Lodgers] = new[] { "seven spoons on the wall, a hook empty", "a man's boots nobody may move", "a board of the lodgers' marks", "a fiddle left for the rent" },
        [FjordLiving.Smith] = new[] { "a rose of iron", "a candle tree with twelve arms", "a cockerel of iron" },
        [FjordLiving.BoatBuilder] = new[] { "a bed that is a boat", "half hulls of every boat built", "a child's boat on the stocks" },
        [FjordLiving.Shopkeeper] = new[] { "a clock taller than a man", "a globe with the sea worn off", "a wall of little drawers", "a glass jar of foreign shells" },
        [FjordLiving.Priest] = new[] { "a wall of books", "a spyglass on three legs" },
        [FjordLiving.SheepFarmer] = new[] { "a lamb asleep by the stove", "a ram's horns with a hat on each", "a quilt of forty fleeces", "seven sheep bells, big to small" },
        [FjordLiving.Alone] = new[] { "a second place laid for years", "a hundred carved birds" },
    };

    static FjordLiving Lives(FjordTownBuilding b) => b.name is "the top cotter's house" or "the customs house" ? FjordLiving.Alone : b.trade switch
    {
        "fisherman" or "net maker" or "pilot" or "skipper" or "ropemaker" => FjordLiving.Fisher,
        "widow taking lodgers" or "wharf hand" or "innkeeper" or "day labourer" => FjordLiving.Lodgers,
        "smith" => FjordLiving.Smith,
        "boatwright" or "carpenter" or "cooper" or "sailmaker" => FjordLiving.BoatBuilder,
        "priest" or "schoolmaster" => FjordLiving.Priest,
        "farmer" or "miller" or "carter" => FjordLiving.SheepFarmer,
        _ => b.trade.StartsWith("cotter", StringComparison.Ordinal) ? FjordLiving.SheepFarmer : FjordLiving.Shopkeeper,
    };

    static readonly Lazy<Dictionary<string, FjordHousehold>> all = new(() => Lay(FjordTownDrawn.Plan));

    public static IEnumerable<FjordHousehold> All => all.Value.Values;

    public static FjordHousehold Of(string home) => home != null && all.Value.TryGetValue(home, out var h) ? h : null;

    public const int Beside = 5;

    static Dictionary<string, FjordHousehold> Lay(FjordTownPlan plan)
    {
        var laid = new List<(FjordTownBuilding b, FjordHousehold h, int own, int paint, int dye)>();
        var homes = plan.buildings.Where(b => b.Home).ToList();
        var near = homes.ToDictionary(b => b.name, b => homes.Where(o => o.name != b.name).OrderBy(o => Vector2.Distance(o.pad.centre, b.pad.centre)).Take(Beside).Select(o => o.name).ToHashSet());
        foreach (var b in homes)
        {
            var living = Lives(b);
            int seed = Mathf.RoundToInt(b.pad.centre.x * 7f) * 31 + Mathf.RoundToInt(b.pad.centre.y * 7f);
            int Least(int count, Func<(FjordTownBuilding b, FjordHousehold h, int own, int paint, int dye), int> which, bool sameKind)
            {
                int best = 0, from = Mathf.Abs(seed) % count;
                float least = float.MaxValue;
                for (int i = 0; i < count; i++)
                {
                    int k = (from + i) % count;
                    float used = 0f;
                    foreach (var o in laid)
                        if (which(o) == k && (!sameKind || o.h.living == living)) used += 1f / (100f + (o.b.pad.centre - b.pad.centre).sqrMagnitude) + (near[b.name].Contains(o.b.name) || near[o.b.name].Contains(b.name) ? 1f : 0f);
                    if (used < least - 1e-9f) (best, least) = (k, used);
                }
                return best;
            }
            int own = Least(Owns[living].Length, o => o.own, true), paint = Least(Paints.Length, o => o.paint, false), dye = Least(Dyes.Length, o => o.dye, false);
            bool left = Least(2, o => o.h.left ? 1 : 0, true) == 1;
            int hand = Least(4, o => o.h.hand, true);
            laid.Add((b, new FjordHousehold(b.name, living, Owns[living][own], b.people, seed, left, hand, paint, dye), own, paint, dye));
        }
        return laid.ToDictionary(o => o.b.name, o => o.h);
    }
}
