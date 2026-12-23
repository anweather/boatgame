using System.Collections.Generic;
using UnityEngine;

// The herds of long-necks at any moment (K44, D14), a plain sum of the seed and the clock: two or three herds, each with its own water, its beds and the stands about them. A day is one round: up at the bed's stand at dawn, necks over the trees, to a second stand in the forenoon and a third after noon, at the water by dusk, and to the next night's bed, where they lie. They walk in file, each from its own place to its own place. They take no notice of a crew and do not step round one: a foot coming down is the danger, and the shake in the ground is its sign.
public enum LongNeckDoing
{
    Lying,
    Browsing,
    Walking,
    Drinking,
}

public struct LongNeckAt
{
    public Vector2 at, heading;
    public LongNeckDoing doing;
    public float neck, lying, gone;
    public Trail trail;
}

public sealed class LongNecks
{
    public const float Tons = 80f, FootAcross = 1.1f, TurnOver = 9f, PoseSeconds = 12f, RiseSeconds = 16f, FeltFor = 0.45f, TreadsWithin = 0.8f, HuddleStorm = 0.45f, KeepsApart = 12f, HerdsApart = 75f, WatersApart = 95f;
    const int SpotTries = 4;
    public const float NeckWalking = 0.42f, NeckLying = 0.18f, NeckDrinking = -0.5f, NeckBrowsing = 0.9f;

    sealed class Herd
    {
        public int water, count;
        public bool stream;
        public readonly List<int> stands = new(), beds = new();
        public readonly Dictionary<long, DayRounds[]> days = new();
    }

    readonly DinosaurRange range;
    readonly LegendSettings s;
    readonly List<Herd> herds = new();

    public int Herds => herds.Count;

    public int Count(int herd) => herds[herd].count;

    public bool AtAStream(int herd) => herds[herd].stream;

    public float LegMost => (float)(4.0 * range.HourSeconds) * s.longNeckPace - s.herdMost * s.longNeckApartSeconds * s.longNeckPace;

    public LongNecks(DinosaurRange range)
    {
        this.range = range;
        s = range.settings;
        int want = s.herdsLeast + Mathf.Min(s.herdsMost - s.herdsLeast, (int)(U(0, 0, 0) * (s.herdsMost - s.herdsLeast + 1)));
        Settle(range.waters, want, true, WatersApart);
        if (herds.Count < s.herdsLeast) Settle(range.Wallows(), s.herdsLeast, false, WatersApart);
        if (herds.Count < s.herdsLeast) Settle(range.Wallows(), s.herdsLeast, false, 25f);
    }

    void Settle(List<int> waters, int want, bool stream, float least)
    {
        for (float apart = 260f; herds.Count < want && apart > least; apart *= 0.8f)
            for (int k = 0; k < 40 && herds.Count < want && waters.Count > 0; k++)
            {
                int water = waters[Mathf.Min(waters.Count - 1, (int)(U(herds.Count, k, 1) * waters.Count))];
                if (!Fits(water, apart, stream, out var stands)) continue;
                var h = new Herd { water = water, stream = stream, count = s.herdLeast + Mathf.Min(s.herdMost - s.herdLeast, (int)(U(herds.Count, 0, 2) * (s.herdMost - s.herdLeast + 1))) };
                h.stands.AddRange(stands);
                foreach (int c in stands)
                    if (range.SeenFromTheSea(c)) h.beds.Add(c);
                if (h.beds.Count == 0) h.beds.AddRange(stands);
                herds.Add(h);
            }
    }

    float U(int herd, int k, int salt) => Seeded.Unit(range.Mix(100 + salt), range.key, herd, k);

    bool Fits(int water, float apart, bool stream, out List<int> stands)
    {
        stands = new List<int>();
        var at = range.wide.At(water);
        if (stream && !range.OffTheLandings(at, s.packOffTheLanding)) return false;
        foreach (var h in herds)
            if ((range.wide.At(h.water) - at).magnitude < apart) return false;
        foreach (int c in range.stands)
        {
            if ((range.wide.At(c) - at).magnitude > LegMost) continue;
            if (Taken(c, apart > 60f ? HerdsApart : 1f)) continue;
            var way = range.wide.Route(range.wide.At(c), at);
            if (way != null && new Trail(way).length <= LegMost * 0.9f) stands.Add(c);
        }
        return stands.Count >= (apart > 60f ? 3 : 1);
    }

    bool Taken(int stand, float by)
    {
        foreach (var h in herds)
            foreach (int c in h.stands)
                if ((range.wide.At(c) - range.wide.At(stand)).magnitude < by) return true;
        return false;
    }

    public Vector2 WaterOf(int herd) => range.wide.At(herds[herd].water);

    public int BedOf(int herd, long day)
    {
        var h = herds[herd];
        return h.beds[Mathf.Min(h.beds.Count - 1, (int)(U(herd, (int)day, 3) * h.beds.Count))];
    }

    public int[] StandsOf(int herd, long day)
    {
        var h = herds[herd];
        int from = BedOf(herd, day), last = Pick(h, herd, day, 4, from, from), first = Pick(h, herd, day, 5, from, last);
        return new[] { from, first, last };
    }

    int Pick(Herd h, int herd, long day, int salt, int nearA, int nearB)
    {
        for (int k = 0; k < 8; k++)
        {
            int c = h.stands[Mathf.Min(h.stands.Count - 1, (int)(U(herd, unchecked((int)day * 8 + k), salt) * h.stands.Count))];
            if (c != nearA && c != nearB && Within(c, nearA) && Within(c, nearB)) return c;
        }
        return nearB;
    }

    bool Within(int a, int b)
    {
        if ((range.wide.At(a) - range.wide.At(b)).magnitude > LegMost * 0.8f) return false;
        var way = range.wide.Route(range.wide.At(a), range.wide.At(b));
        return way != null && new Trail(way).length <= LegMost * 0.9f;
    }

    public DayRounds RoundsOf(int herd, int member, long day)
    {
        var h = herds[herd];
        lock (h.days)
        {
            if (h.days.TryGetValue(day, out var known)) return known[member];
            if (h.days.Count > 12) h.days.Clear();
            var made = new DayRounds[h.count];
            for (int m = 0; m < h.count; m++) made[m] = new DayRounds(s.longNeckPace, TurnOver);
            var stands = StandsOf(herd, day);
            var from = SpotsAt(stands[0], h.count, 0);
            float set = 0.4f * U(herd, (int)day, 6);
            for (int k = 0; k < 4; k++) from = InFile(herd, day, made, from, k, k < 2 ? stands[k + 1] : k == 2 ? h.water : BedOf(herd, day + 1), set);
            h.days[day] = made;
            return made[member];
        }
    }

    List<int> InFile(int herd, long day, DayRounds[] made, List<int> from, int k, int place, float set)
    {
        int n = made.Length;
        bool bed = k == 3;
        Trail[] bestTrails = null;
        double[] bestLeaves = null;
        List<int> bestTo = null;
        float widest = -1f;
        for (int salt = 0; salt < (bed ? 1 : SpotTries) && widest < KeepsApart; salt++)
        {
            var spots = k == 2 ? range.Spots(range.wide, range.wide.At(place), n, 16f, 15f, 21 + salt * 100, herds[herd].stream) : SpotsAt(place, n, bed ? 0 : salt);
            var trails = new Trail[n, n];
            foreach (var order in Orders(n))
            {
                var to = new Trail[n];
                for (int m = 0; m < n; m++) to[m] = bed ? trails[m, m] ??= Between(from[m], spots[m]) : trails[m, order[m]] ??= Between(from[m], spots[order[m]]);
                for (int spread = 0; spread < 2 && widest < KeepsApart; spread++)
                {
                    var leaves = new double[n];
                    for (int m = 0; m < n; m++) leaves[m] = System.Math.Max(made[m].legs.Count > 0 ? made[m].legs[made[m].legs.Count - 1].arrives : 0.0, Leaves(k, set, (bed ? order[m] : m) * (1f + 0.7f * spread), to[m]));
                    float wide = Least(herd, day, to, leaves);
                    if (wide <= widest) continue;
                    widest = wide;
                    bestTrails = to;
                    bestLeaves = leaves;
                    bestTo = new List<int>();
                    for (int m = 0; m < n; m++) bestTo.Add(spots[bed ? m : order[m]]);
                }
                if (widest >= KeepsApart) break;
            }
        }
        for (int m = 0; m < n; m++) made[m].Go(bestTrails[m], bestLeaves[m]);
        return bestTo;
    }

    double Leaves(int k, float set, float place, Trail trail)
    {
        double hour = range.HourSeconds, behind = place * s.longNeckApartSeconds, takes = trail.length / s.longNeckPace;
        return k == 0 ? (s.leaveBed + set) * hour + behind : k == 1 ? (s.leaveStand + set) * hour + behind : k == 2 ? s.atWater * hour - takes + behind * 0.5 : System.Math.Min(s.leaveWater * hour + behind, s.abedBy * hour - takes);
    }

    float Least(int herd, long day, Trail[] trails, double[] leaves)
    {
        double first = double.MaxValue, last = 0.0;
        for (int m = 0; m < trails.Length; m++)
        {
            first = System.Math.Min(first, leaves[m]);
            last = System.Math.Max(last, leaves[m] + trails[m].length / s.longNeckPace);
        }
        float least = float.MaxValue;
        var at = new Vector2[trails.Length];
        for (double t = first; t <= last; t += 3.0)
        {
            for (int a = 0; a < trails.Length; a++)
            {
                at[a] = trails[a].At((float)(t - leaves[a]) * s.longNeckPace);
                for (int b = 0; b < a; b++) least = Mathf.Min(least, (at[a] - at[b]).magnitude);
            }
            for (int h = 0; h < herd; h++)
                for (int m = 0; m < herds[h].count; m++)
                {
                    var other = RoundsOf(h, m, day).At(t, Vector2.up).at;
                    foreach (var p in at) least = Mathf.Min(least, (p - other).magnitude);
                }
        }
        return least;
    }

    static List<int[]> Orders(int n)
    {
        var all = new List<int[]>();
        void Place(List<int> taken)
        {
            if (taken.Count == n) all.Add(taken.ToArray());
            for (int k = 0; k < n; k++)
                if (!taken.Contains(k)) Place(new List<int>(taken) { k });
        }
        Place(new List<int>());
        return all;
    }

    List<int> SpotsAt(int stand, int count, int salt) => range.Spots(range.wide, range.wide.At(stand), count, 20f, 20f, 20 + salt * 100);

    Trail Between(int a, int b)
    {
        if (a == b) return new Trail(new List<Vector2> { range.wide.At(a) });
        return new Trail(range.wide.Eased(range.wide.Route(range.wide.At(a), range.wide.At(b))));
    }

    public LongNeckAt At(int herd, int member, double world, float storm = 0f)
    {
        double days = range.DaysAt(world);
        long day = (long)System.Math.Floor(days);
        double second = (days - day) * range.pace.DaySeconds, wakes = s.bedUntil * range.HourSeconds;
        var r = RoundsOf(herd, member, day);
        int stay = 0;
        while (stay < r.legs.Count && second >= r.legs[stay].arrives) stay++;
        long night = stay == r.legs.Count ? day + 1 : day;
        var m = r.At(second, Facing(herd, member, night, stay % r.legs.Count));
        var now = new LongNeckAt { at = m.at, heading = m.heading, gone = m.gone, trail = m.trail };
        float calls = 0.1f * Mathf.Sin((float)(world * 0.21 % (System.Math.PI * 2.0)) + member * 1.7f + herd);
        float browsing = NeckBrowsing + calls - (storm > HuddleStorm ? 0.5f : 0f);
        if (m.walking)
        {
            now.doing = LongNeckDoing.Walking;
            now.neck = NeckWalking;
            return now;
        }
        bool abed = m.stay == r.legs.Count || m.stay == 0 && second < wakes + RiseSeconds;
        if (abed)
        {
            now.doing = m.stay == 0 && second >= wakes ? LongNeckDoing.Browsing : LongNeckDoing.Lying;
            now.lying = m.stay == 0 ? 1f - Mathf.SmoothStep(0f, 1f, (float)((second - wakes) / RiseSeconds)) : Mathf.SmoothStep(0f, 1f, (float)(m.since / RiseSeconds));
            now.neck = Mathf.Lerp(m.stay == 0 ? browsing : NeckWalking, NeckLying, now.lying);
            return now;
        }
        now.doing = m.stay == 3 ? LongNeckDoing.Drinking : LongNeckDoing.Browsing;
        float posed = Mathf.SmoothStep(0f, 1f, (float)(System.Math.Min(m.since, m.until) / PoseSeconds));
        now.neck = Mathf.Lerp(NeckWalking, now.doing == LongNeckDoing.Drinking ? NeckDrinking : browsing, posed);
        return now;
    }

    Vector2 Facing(int herd, int member, long day, int stay)
    {
        float a = U(herd, unchecked((int)day * 4 + stay), 30 + member) * Mathf.PI * 2f;
        return new Vector2(Mathf.Cos(a), Mathf.Sin(a));
    }

    public static float Felt(float metres, float pace, float within) => metres >= within ? 0f : Tons / 80f * (pace / 2f) * (1f - metres / within) * (1f - metres / within);

    public float Shake(Vector2 at, double world)
    {
        float most = 0f;
        for (int h = 0; h < herds.Count; h++)
            for (int m = 0; m < herds[h].count; m++)
            {
                var a = At(h, m, world);
                if (a.doing != LongNeckDoing.Walking || (a.at - at).magnitude > s.shakeWithin + 10f) continue;
                for (int f = 0; f < Gait.LongNeck.phase.Length; f++)
                {
                    var foot = Gait.LongNeck.At(f, a.gone, a.trail, TurnOver);
                    float since = foot.sinceDown / s.longNeckPace;
                    if (since < FeltFor) most = Mathf.Max(most, Felt((foot.at - at).magnitude, s.longNeckPace, s.shakeWithin) * (1f - since / FeltFor));
                }
            }
        return most;
    }

    public bool Treads(Vector2 at, double world)
    {
        for (int h = 0; h < herds.Count; h++)
            for (int m = 0; m < herds[h].count; m++)
            {
                var a = At(h, m, world);
                if (a.doing != LongNeckDoing.Walking || (a.at - at).magnitude > 12f) continue;
                for (int f = 0; f < Gait.LongNeck.phase.Length; f++)
                {
                    var foot = Gait.LongNeck.At(f, a.gone, a.trail, TurnOver);
                    if (foot.down && foot.sinceDown / s.longNeckPace < 0.2f && (foot.at - at).magnitude < TreadsWithin) return true;
                }
            }
        return false;
    }

    public struct Print
    {
        public Vector2 at, heading;
        public double made;
    }

    public List<Print> Prints(double world, double within)
    {
        var prints = new List<Print>();
        double days = range.DaysAt(world), from = System.Math.Max(range.DaysAt(System.Math.Max(0.0, world - within)), 0.0);
        for (long day = (long)System.Math.Floor(from); day <= (long)System.Math.Floor(days); day++)
            for (int h = 0; h < herds.Count; h++)
                for (int m = 0; m < herds[h].count; m++)
                    foreach (var leg in RoundsOf(h, m, day).legs)
                        for (int f = 0; f < Gait.LongNeck.phase.Length; f++)
                            for (float gone = Gait.LongNeck.phase[f] * Gait.LongNeck.stride; gone < leg.trail.length; gone += Gait.LongNeck.stride)
                            {
                                double made = range.WorldAt(day) + leg.leaves + gone / s.longNeckPace;
                                if (made > world || made < world - within) continue;
                                var foot = Gait.LongNeck.At(f, gone + 0.01f, leg.trail, TurnOver);
                                prints.Add(new Print { at = foot.at, heading = foot.heading, made = made });
                            }
        return prints;
    }

    public Dictionary<int, float> Stripped(double world)
    {
        var bare = new Dictionary<int, float>();
        double days = range.DaysAt(world);
        for (long day = (long)System.Math.Floor(days - s.strippedDays); day <= (long)System.Math.Floor(days); day++)
            for (int h = 0; h < herds.Count; h++)
            {
                var stands = StandsOf(h, day);
                for (int k = 0; k < stands.Length; k++)
                {
                    double ate = day + (k == 0 ? s.bedUntil : k == 1 ? s.leaveBed + 2f : s.leaveStand + 2f) / 24.0;
                    if (ate > days || days - ate > s.strippedDays) continue;
                    float left = 1f - (float)((days - ate) / s.strippedDays);
                    bare[stands[k]] = Mathf.Max(bare.TryGetValue(stands[k], out float was) ? was : 0f, left);
                }
            }
        return bare;
    }
}
