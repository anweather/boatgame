using System.Collections.Generic;
using UnityEngine;

// A common building type's four blueprints, each laid either hand (the user's rule, 2026-11-27, "A common building has four blueprints, each mirrored"): a blueprint is the variant's tall and extra (low or tall, without or with its own addition: the guide's lines say what each is for a type), the seed's small differences on top (the door's place and the roof's age), laid either hand by the drawer (KitMesh.Add's mirrored); a street picks for each plot the seed's first blueprint and hand that fits it and that no neighbour of the same type has, where another fits.
public static class KitBlueprints
{
    public const int Count = 4, Hands = 2, Laid = Count * Hands, DoorFrom = 84, AgeFrom = 85, OrderFrom = 86;
    public const float Beside = 12f;

    public static readonly Dictionary<string, System.Func<int, float, float, bool>> Fits = new()
    {
        ["rib house"] = BoneKit.HouseFits,
    };

    public static bool Has(string type) => type != null && Fits.ContainsKey(type);

    public static bool Fit(string type, int blueprint, float frontage, float depth) => !Fits.TryGetValue(type, out var f) || f(blueprint, frontage, depth);

    public static int Variant(int blueprint, int seed)
    {
        int door = Mathf.FloorToInt(Seeded.Unit(seed, DoorFrom) * KitVariant.DoorSides) % KitVariant.DoorSides;
        int age = Mathf.FloorToInt(Seeded.Unit(seed, AgeFrom) * KitVariant.Ages) % KitVariant.Ages;
        int tall = blueprint / 2, extra = blueprint % 2;
        return ((tall * KitVariant.DoorSides + door) * KitVariant.Extras + extra) * KitVariant.Ages + age;
    }

    public static KitRecipe Make(string city, string type, float frontage, float depth, int seed, int blueprint) =>
        KitBuildings.Make(city, type, frontage, depth, seed, Variant(blueprint, seed));

    public static int Order(int seed, int k)
    {
        int step = 1 + 2 * (Mathf.FloorToInt(Seeded.Unit(seed, OrderFrom) * (Laid / 2)) % (Laid / 2));
        int from = Mathf.FloorToInt(Seeded.Unit(seed, OrderFrom + 1) * Laid) % Laid;
        return (from + step * k) % Laid;
    }

    public static int Pick(string type, float frontage, float depth, int seed, ICollection<int> beside)
    {
        int first = -1;
        for (int k = 0; k < Laid; k++)
        {
            int laid = Order(seed, k);
            if (!Fit(type, laid / Hands, frontage, depth)) continue;
            if (first < 0) first = laid;
            if (!beside.Contains(laid)) return laid;
        }
        return first >= 0 ? first : 0;
    }
}
