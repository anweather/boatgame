using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

// The beds of a farmstead, a hamlet or a small village and who lies in each (HomesAlive.NightLaid): the beds a house was furnished with and the mats laid where they were too few (HouseMats), read once for each place from the recipes it is drawn from; a couple in a bed for two if there is one, the old alone, children two together, and the way from each to its door (RoomFloor).
public static class HomesNights
{
    public const float Hips = 0.12f, Apart = 0.21f, PastTheDoor = 0.6f;

    public sealed class Bed
    {
        public int takes;
        public Vector3 at;
        public Vector2 feet;
        public List<Vector3> toTheDoor;
    }

    static readonly ConditionalWeakTable<HomesLaid, Dictionary<HomesHouse, List<Bed>>> known = new();

    public static Dictionary<int, HomeBed> Beds(HomesLaid laid, IReadOnlyList<HomesCast.One> people, Vector2 shift)
    {
        var all = new Dictionary<int, HomeBed>();
        var houses = known.GetValue(laid, Read);
        var by = new Vector3(shift.x, 0f, shift.y);
        foreach (var (house, beds) in houses)
        {
            var own = new List<int>();
            foreach (var one in people) if (one.home == house) own.Add(one.index);
            var free = beds.ConvertAll(b => b.takes);
            var left = new List<int>();
            foreach (var group in Nights.Together(own, p => people[p].age < 0, p => people[p].age > 0))
            {
                int k = Fits(beds, free, group.Count);
                if (k < 0)
                {
                    left.AddRange(group);
                    continue;
                }
                foreach (int who in group) all[who] = Lies(who, beds[k], beds[k].takes - free[k]--, by, laid.home.Seed);
                if (group.Count == 1 && people[group[0]].age >= 0 && free[k] > 0 && left.Count == 0 && beds.Count >= own.Count) free[k] = 0;
            }
            foreach (int who in left)
            {
                int k = free.FindIndex(f => f > 0);
                if (k >= 0) all[who] = Lies(who, beds[k], beds[k].takes - free[k]--, by, laid.home.Seed);
            }
        }
        return all;
    }

    static int Fits(List<Bed> beds, List<int> free, int many)
    {
        int best = -1;
        for (int k = 0; k < beds.Count; k++)
            if (free[k] == beds[k].takes && free[k] >= many && (best < 0 || beds[k].takes < beds[best].takes)) best = k;
        return best;
    }

    static HomeBed Lies(int who, Bed bed, int nth, Vector3 by, int seed)
    {
        var across = new Vector3(bed.feet.y, 0f, -bed.feet.x);
        var at = bed.at + new Vector3(bed.feet.x, 0f, bed.feet.y) * Hips + across * (bed.takes < 2 ? 0f : nth == 0 ? Apart : -Apart) + by;
        var way = bed.toTheDoor.ConvertAll(p => p + by);
        return new HomeBed { who = who, at = at, heading = bed.feet, side = bed.takes < 2 ? Seeded.Unit(seed, who, 3, Nights.Salt) < 0.5f : nth > 0, toTheDoor = way };
    }

    static Dictionary<HomesHouse, List<Bed>> Read(HomesLaid laid)
    {
        var all = new Dictionary<HomesHouse, List<Bed>>();
        var plan = laid.Plan();
        for (int i = 0; i < laid.houses.Count; i++)
        {
            if (laid.houses[i].lot.People == 0) continue;
            all[laid.houses[i]] = Of(plan.buildings[i], laid);
        }
        return all;
    }

    static List<Bed> Of(SettlementBuilding b, HomesLaid laid)
    {
        var r = SettlementKinds.Make(b, CottageDress.Below(b, (x, z) => laid.level(new Vector2(x, z))));
        var (corner, turn) = MadePlace.Upright(b);
        var beds = new List<Bed>();
        RoomFloor floor = null;
        Vector3 At(Vector3 p) => corner + turn * (b.mirrored ? new Vector3(r.frontage - p.x, p.y, p.z) : p);
        foreach (var rest in r.rests)
        {
            if (!HouseMats.Counts(rest)) continue;
            var way = (floor ??= new RoomFloor(r)).ToTheDoor(rest.at);
            if (way == null) continue;
            way = way.ConvertAll(At);
            var out_ = way[^1] + new Vector3(b.front.x, 0f, b.front.y) * PastTheDoor;
            way.Add(new Vector3(out_.x, laid.level(new Vector2(out_.x, out_.z)) + HomesAlive.Lifted, out_.z));
            float facing = KitRest.Bearing(turn, b.mirrored ? -rest.facing : rest.facing) * Mathf.Deg2Rad;
            beds.Add(new Bed { takes = Mathf.Clamp(rest.takes, 1, 2), at = At(rest.at), feet = new Vector2(Mathf.Sin(facing), Mathf.Cos(facing)), toTheDoor = way });
        }
        return beds;
    }
}
