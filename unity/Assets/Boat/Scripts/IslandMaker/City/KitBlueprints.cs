using System.Collections.Generic;
using UnityEngine;

// A common building type's four blueprints, each laid either hand (the user's rule, 2026-11-27, "A common building has four blueprints, each mirrored"): a blueprint is the variant's tall and extra (low or tall, without or with its own addition: the guide's lines say what each is for a type), the seed's small differences on top (the door's place and the roof's age), and a recipe mirrored across its plot (x to frontage less x, every turn reflected, the doors and rests with it); a street picks for each plot the seed's first blueprint and hand that fits it and that no neighbour of the same type has, where another fits.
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

    public static KitRecipe Make(string city, string type, float frontage, float depth, int seed, int blueprint, bool mirrored)
    {
        var r = KitBuildings.Make(city, type, frontage, depth, seed, Variant(blueprint, seed));
        return r != null && mirrored ? Mirror(r) : r;
    }

    public static KitRecipe Mirror(KitRecipe r)
    {
        Mirror(r.near, r.frontage);
        Mirror(r.block, r.frontage);
        Mirror(r.inside, r.frontage);
        for (int i = 0; i < r.doors.Count; i++)
        {
            var d = r.doors[i];
            r.doors[i] = new KitDoor(Across(d.at, r.frontage), d.wide, d.high);
        }
        for (int i = 0; i < r.rests.Count; i++)
        {
            var s = r.rests[i];
            r.rests[i] = new KitRest(Across(s.at, r.frontage), -s.facing, s.pose, s.takes, s.piece);
        }
        return r;
    }

    static Vector3 Across(Vector3 p, float frontage) => new Vector3(frontage - p.x, p.y, p.z);

    static void Mirror(List<KitSolid> solids, float frontage)
    {
        for (int i = 0; i < solids.Count; i++)
        {
            var s = solids[i];
            var q = s.turn;
            solids[i] = new KitSolid(s.shape, s.look, s.part, Across(s.at, frontage), s.size, new Quaternion(q.x, -q.y, -q.z, q.w), s.tris, s.course);
        }
    }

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
