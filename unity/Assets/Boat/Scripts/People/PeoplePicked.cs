using System.Collections.Generic;
using UnityEngine;

// Who gets which person, by the seed and the same on every machine: the players each another grown person, whoever joins when; a village's people by their ages, most of them from near how far north the place lies (more from everywhere the more mixed it is), none twice while any is left; a hired hand by their own number. A player's own choice comes before all of this once there is one.
public static class PeoplePicked
{
    public const string Flag = "-people";
    public const int PlayerSalt = 1491, VillageSalt = 1492, HiredSalt = 1493;

    static List<PersonRow> Of(PeopleRows rows, PersonAge age)
    {
        var some = new List<PersonRow>();
        foreach (var p in rows.All)
            if (p.Age == age) some.Add(p);
        return some;
    }

    public static PersonRow Player(PeopleRows rows, int seed, int player, string chosen = null)
    {
        if (chosen != null)
            foreach (var p in rows.All)
                if (p.name == chosen) return p;
        var pool = Of(rows, PersonAge.Grown);
        int turn = player % pool.Count;
        for (int i = 0; ; i++)
        {
            int at = Mathf.Min(pool.Count - 1, (int)(Seeded.Unit(seed, i, PlayerSalt) * pool.Count));
            if (i == turn) return pool[at];
            pool.RemoveAt(at);
        }
    }

    public static PersonRow[] Village(PeopleRows rows, int seed, IReadOnlyList<PersonAge> ages, float lat, float mixed)
    {
        var left = new Dictionary<PersonAge, List<PersonRow>>();
        var got = new PersonRow[ages.Count];
        float wide = 0.1f + 1.4f * mixed * mixed;
        for (int i = 0; i < got.Length; i++)
        {
            if (!left.TryGetValue(ages[i], out var pool) || pool.Count == 0) left[ages[i]] = pool = Of(rows, ages[i]);
            float sum = 0f;
            foreach (var p in pool) sum += Near(p, lat, wide);
            float at = Seeded.Unit(seed, i, VillageSalt) * sum;
            int k = 0;
            while (k < pool.Count - 1 && (at -= Near(pool[k], lat, wide)) > 0f) k++;
            got[i] = pool[k];
            pool.RemoveAt(k);
        }
        return got;
    }

    static float Near(PersonRow p, float lat, float wide) => 0.01f + Mathf.Exp(-(p.lat - lat) * (p.lat - lat) / (wide * wide));

    public static PersonRow Hired(PeopleRows rows, int seed, int hand)
    {
        var pool = Of(rows, PersonAge.Grown);
        return pool[Mathf.Min(pool.Count - 1, (int)(Seeded.Unit(seed, hand, HiredSalt) * pool.Count))];
    }
}
