using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The people of the fjord town at home by the hour of their day, set down in the rooms as they are furnished (FjordHomes): at first light somebody blows on the stove while the others sleep; by day one cooks, one is at the household's own work, the old one sits on the stove's bench and a child plays on the rug, and the rest are out; in the evening they sit round the table, and the smallest are in bed. Nobody is ever where nobody can get to, and somebody nobody visits is alone.
public static class FjordFolk
{
    public readonly struct AtHome
    {
        public readonly string home, does;
        public readonly PlacePerson person;

        public AtHome(string home, string does, PlacePerson person)
        {
            this.home = home;
            this.does = does;
            this.person = person;
        }
    }

    const float Under = 0.05f;

    static readonly string[] Wools = { CityLooks.Madder, CityLooks.Woad, CityLooks.Cloth, CityLooks.Russet, CityLooks.HullWeed, CityLooks.Smoked };

    static readonly Dictionary<PlaceHour, Lazy<List<AtHome>>> days = new[] { PlaceHour.Dawn, PlaceHour.Noon, PlaceHour.Dusk }.ToDictionary(h => h, h => new Lazy<List<AtHome>>(() => Lay(h)));

    static readonly Lazy<List<(SettlementBuilding b, KitRecipe r)>> homes = new(() =>
    {
        var place = PlaceList.Find(FjordTown.Key);
        return place.Plan.buildings.Where(b => b.kit != null && FjordHomes.Furnishes(b)).Select(b => (b, FjordTownKit.Make(b, CottageDress.Below(b, place.Ground.Height)))).ToList();
    });

    public static IReadOnlyList<AtHome> Of(PlaceHour hour) => days[hour].Value;

    public static IEnumerable<PlacePerson> At(PlaceHour hour) => Of(hour).Select(p => p.person);

    static List<AtHome> Lay(PlaceHour hour)
    {
        var all = new List<AtHome>();
        int number = 1;
        foreach (var (b, r) in homes.Value)
        {
            var who = FjordHousehold.Of(b.household.name);
            var (corner, turn) = MadePlace.Upright(b);
            int left = who.people;
            var taken = new List<Vector3>();
            void Put(string does, Vector3 at, float facing, PlacePose pose, float tall = 0f, bool old = false)
            {
                if (left <= 0 || taken.Exists(t => Vector3.Distance(t, at) < 0.3f)) return;
                left--;
                taken.Add(at);
                do number++; while (PersonBody.Hatted(number));
                float grown = tall > 0f ? tall : 1.58f + 0.2f * RigShapes.U(number, 3, 9731);
                all.Add(new AtHome(who.home, does, new PlacePerson(corner + turn * at, b.Turn + facing, pose, number, grown, KitMesh.ColourOf(pose == PlacePose.Sleep ? who.cover : Wools[(int)(5.99f * RigShapes.U(number, 5, 9731))]), old, PersonDress.Tunic)));
            }
            static float Yaw(Vector3 v) => Mathf.Atan2(v.x, v.z) * Mathf.Rad2Deg;
            (string type, Vector3 front, Vector3 faces)? Thing(params string[] words)
            {
                foreach (string w in words)
                    foreach (var q in r.placedAt)
                        if (q.type.Contains(w)) return q;
                return null;
            }
            List<KitRest> Seats(string word)
            {
                if (Thing(word) is not { } t) return new List<KitRest>();
                return r.rests.Where(q => !q.lying && new Vector2(q.at.x - t.front.x, q.at.z - t.front.z).magnitude < 1.9f && Mathf.Abs(q.at.y - t.front.y) < 0.8f && Vector3.Dot(q.at - t.front, t.faces) > -0.1f).ToList();
            }
            var beds = r.rests.Where(q => q.lying).ToList();
            void Asleep(int most)
            {
                int n = 0;
                foreach (var q in beds)
                    for (int k = 0; k < q.takes && n < most; k++, n++)
                    {
                        var across = Quaternion.Euler(0f, q.facing + 90f, 0f) * Vector3.forward * ((k - (q.takes - 1) * 0.5f) * 0.46f);
                        Put("asleep", q.at + across - Vector3.up * Under, q.facing, PlacePose.Sleep, n % 3 == 2 ? 1.12f : 0f);
                    }
            }
            var fire = Thing("the stove", "the hearth");
            var work = Thing("net being mended", "sea bags", "washtub", "anvil", "joiner", "counter", "writing desk", "loom", "shavings");
            bool alone = who.living == FjordLiving.Alone;
            int before = all.Count;
            switch (hour)
            {
                case PlaceHour.Dawn:
                    if (fire is { } cold) Put("blows on the fire", cold.front, Yaw(cold.faces), PlacePose.Squat);
                    Asleep(alone ? 0 : who.people - 1);
                    break;
                case PlaceHour.Noon:
                    if (fire is { } hot && !alone) Put("cooks", hot.front, Yaw(hot.faces), PlacePose.Reach);
                    if (work is { } at)
                    {
                        var seat = r.rests.Where(q => !q.lying && (q.at - at.front).magnitude < 1.1f).Take(1).ToList();
                        if (seat.Count > 0) Put(at.type, seat[0].at, Yaw(at.faces), PlacePose.Mend);
                        else Put(at.type, at.front, Yaw(at.faces), PlacePose.Work);
                    }
                    if (alone) break;
                    foreach (var q in Seats("bench by the stove").Take(1)) Put("sits by the stove", q.at, q.facing, PlacePose.Sit, 0f, true);
                    if (who.people > 5 && r.storeys.Count > 0) Play(r, Put);
                    break;
                default:
                    var round = Seats("table");
                    foreach (var q in round.Take(alone ? 1 : Mathf.Max(1, who.people - 2))) Put("eats", q.at, q.facing, PlacePose.Sit);
                    if (fire is { } supper && !alone) Put("cooks", supper.front, Yaw(supper.faces), PlacePose.Reach);
                    if (who.people > 6) Asleep(2);
                    break;
            }
            if (all.Count == before && Thing(who.own) is { } own) Put($"stands before {who.own}", own.front, Yaw(own.faces), PlacePose.Stand);
        }
        return all;
    }

    static void Play(KitRecipe r, Action<string, Vector3, float, PlacePose, float, bool> put)
    {
        var q = r.storeys.SelectMany(s => s.clear).Where(c => Mathf.Abs(c.lo.y - r.doors[0].at.y) < 0.4f).OrderByDescending(c => (c.hi.x - c.lo.x) * (c.hi.z - c.lo.z)).Take(1).ToList();
        if (q.Count > 0) put("plays on the floor", q[0].Middle, 37f * r.seed, PlacePose.Floor, 1.08f, false);
    }
}
