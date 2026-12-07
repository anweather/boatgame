using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// A terrace stair laid as a switchback (C91, the user's pick: "switchback down the face"): from the plan's stair (CityStair: the street's end at the terrace's top, the foot of the drop) a head landing at the street's end (at the rim of the ground under it where that lies under the plan's top, with a ramp up to it from the street where the street lies lower), then flights of the bone city's vertebra stair (BoneKit.Flight, at most MostSteps steps, 5.4 m over 9.9 m) each turning back on a landing at its foot, every flight a lane farther out than the one above it, the steps shared evenly among the flights so the last ends at the foot's height; the arch on the first flight's head, the fan and bollards at the last one's foot, and (the user: "rib rail on high landings") a rib rail along the outer side of each flight or landing standing more than RailOver over the ground. Four layouts are tried, running along the face either way or straight off the edge with the lanes to either side (Runs), each flight in the lane (searched a Search at a time to OutMost) where its treads lie closest over the ground without any under it (Buried), and the one that fits best is kept. A stair Fits where no tread is buried, none stands more than ProudMost over the ground, and its foot ends within FootOffMost of the ground; one that does not (the face falls to the sea, or nothing lies at the foot's height) is left for the plan to mend. Each flight's and landing's collider boxes in its own frame; the way a walker takes from the street down to the foot, in line off each flight onto its landing's middle, along it and in line onto the next flight (never to a landing's middle: Rik's is 20 m wide), followed to within WayReach of each point; and each piece carried down to the ground under it (CarryDown, as the city's plots are), a landing's only where its support stands on the ground and not on a face (the ground under its foot, or within FaceReach of it, falling more than FaceDrop: one ending on or across a steep face reads as hanging in the air). Plain sums on the plan and a ground; play lays the ones that fit (CityStairs).
public static class TerraceFlights
{
    public const int MostSteps = 18;
    public const float Lane = BoneKit.StairWide + 0.2f, Search = 0.25f, OutMost = 30f, Buried = 0.15f, StreetIn = 4f, PastTheFoot = 1.5f, OffTheEdgeFrom = 0.3f, RampThick = 0.3f, Kerb = 1.1f, KerbThick = 0.15f, Overlap = 0.4f, Gap = 0.3f, FootOffMost = 1f, ProudMost = 6f, RailOver = 2f, LandingUnder = 0.6f, EdgeIn = 1.1f, WayReach = 0.5f, RampFrom = 0.02f;

    public sealed class Flight
    {
        public Vector2 headAt, footAt;
        public float y0, lane;
        public int steps, rail;
        public bool head, foot;

        public float Rise => steps * BoneKit.StairRiser;
        public float Run => steps * BoneKit.StairTread;
        public Vector2 Up => (headAt - footAt).normalized;
        public Quaternion Turn => Quaternion.LookRotation(new Vector3(Up.x, 0f, Up.y));
        public Vector3 Corner => new Vector3(footAt.x, y0, footAt.y) - Turn * new Vector3(BoneKit.StairWide * 0.5f, 0f, 0f);
    }

    public sealed class Landing
    {
        public Vector2 centre, across;
        public float y, wide, deep;
        public bool rail;
        public (Vector3 from, Vector3 to)? ramp;
        public readonly List<(Vector2 at, float half)> open = new();

        public Quaternion Turn => Quaternion.LookRotation(new Vector3(across.y, 0f, -across.x));
        public Vector3 Corner => new Vector3(centre.x, y - BoneKit.LandingHigh, centre.y) - Turn * new Vector3(wide * 0.5f, 0f, deep * 0.5f);
    }

    public sealed class Way
    {
        public CityStair stair;
        public string street;
        public readonly List<Flight> flights = new();
        public readonly List<Landing> landings = new();
        public readonly List<Vector3> way = new();
        public int side;
        public Runs runs;
        public bool room = true;
        public float buried, proud, footOff, hangs;

        public bool Fits => room && footOff <= FootOffMost && proud <= ProudMost;

        public override string ToString() => string.Format(System.Globalization.CultureInfo.InvariantCulture, "{11}{0}: {1:0.0} to {2:0.0} m in {3} flights ({10}), {4} landings, {5}; deepest tread under the ground {6:0.00} m, the most a tread stands over it {7:0.0} m, the most a landing's edge stands over it {8:0.0} m, its foot {9:0.00} m off the ground", street, stair.top.y, stair.foot.y, flights.Count, landings.Count, room ? "on the face" : "NO ROOM on the face", buried, proud, hangs, footOff, runs == Runs.AlongTheFace ? "along the face" : "off the edge", Fits ? "" : "LEFT OUT ");
    }

    public static Vector2 Out(CityStair t)
    {
        var d = new Vector2(t.foot.x - t.top.x, t.foot.z - t.top.z);
        if (d.sqrMagnitude > 0.25f) return d.normalized;
        var pts = t.street.way.points;
        for (int k = pts.Count - 1; k >= 1; k--)
        {
            var e = new Vector2(t.top.x - pts[k - 1].x, t.top.z - pts[k - 1].z);
            if (e.sqrMagnitude > 1f) return e.normalized;
        }
        return Vector2.right;
    }

    public static int[] Steps(float drop)
    {
        int all = Mathf.Max(1, Mathf.RoundToInt(drop / BoneKit.StairRiser));
        int n = (all + MostSteps - 1) / MostSteps;
        var each = new int[n];
        for (int i = 0; i < n; i++) each[i] = all / n + (i < all % n ? 1 : 0);
        return each;
    }

    public enum Runs { AlongTheFace, OffTheEdge }

    public static Way Lay(CityStair t, System.Func<Vector2, float> ground)
    {
        Way best = null;
        float bestScore = float.MaxValue;
        foreach (var runs in new[] { Runs.AlongTheFace, Runs.OffTheEdge })
            foreach (int side in new[] { 1, -1 })
            {
                var w = Try(t, ground, runs, side, out float score);
                if (score < bestScore - 1e-3f)
                {
                    best = w;
                    bestScore = score;
                }
            }
        return best;
    }

    static Way Try(CityStair t, System.Func<Vector2, float> ground, Runs runs, int sign, out float score)
    {
        var w = new Way { stair = t, street = t.street.name, side = sign, runs = runs };
        var top = new Vector2(t.top.x, t.top.z);
        var o = Out(t);
        var s = new Vector2(o.y, -o.x) * sign;
        bool face = runs == Runs.AlongTheFace;
        var along = face ? s : o;
        var lanes = face ? o : s;
        Vector2 At(float lane, float u) => top + lanes * lane + along * u;
        float headY = Mathf.Min(t.top.y, Rim(top, o, s, face, ground));
        var steps = Steps(headY - t.foot.y);
        float y = headY, u = face ? BoneKit.StairWide * 0.5f : OffTheEdgeFrom, least = face ? BoneKit.StairWide * 0.5f : 0f;
        score = 0f;
        for (int i = 0; i < steps.Length; i++)
        {
            int n = steps[i];
            float dir = i % 2 == 0 ? 1f : -1f, run = n * BoneKit.StairTread;
            float cost = float.MaxValue, worst = 0f, lane = least;
            for (float l = least; l <= least + OutMost; l += Search)
            {
                float c = Fit(ground, At(l, u), along * dir, lanes, y, n, out float deep);
                if (c < cost - 1e-4f)
                {
                    cost = c;
                    lane = l;
                    worst = deep;
                }
            }
            if (worst > Buried) w.room = false;
            var f = new Flight { headAt = At(lane, u), footAt = At(lane, u + dir * run), y0 = y - n * BoneKit.StairRiser, lane = lane, steps = n, head = i == 0, foot = i == steps.Length - 1 };
            w.flights.Add(f);
            w.buried = Mathf.Max(w.buried, Mathf.Max(0f, worst));
            float proud = Proud(ground, f);
            w.proud = Mathf.Max(w.proud, proud);
            var right = f.Turn * Vector3.right;
            if (proud > RailOver) f.rail = right.x * lanes.x + right.z * lanes.y > 0f ? 1 : -1;
            score += cost + (worst > Buried ? 1000f : 0f);
            y = f.y0;
            u += dir * run;
            least = lane + Lane;
        }
        var first = w.flights[0];
        float laneLo = face ? -EdgeIn : -BoneKit.StairWide * 0.5f, laneHi = first.lane + BoneKit.StairWide * 0.5f;
        float uLo = face ? -BoneKit.StairWide * 0.5f : -EdgeIn, uHi = face ? BoneKit.StairWide * 0.5f : OffTheEdgeFrom;
        var head = new Landing { centre = At((laneLo + laneHi) * 0.5f, (uLo + uHi) * 0.5f), across = lanes, y = headY, wide = laneHi - laneLo, deep = uHi - uLo };
        var street = top - o * StreetIn;
        float streetY = ground(street);
        if (streetY < headY - RampFrom)
        {
            var to = top - o * (EdgeIn + Overlap);
            head.ramp = (new Vector3(street.x, streetY, street.y), new Vector3(to.x, headY, to.y));
        }
        w.landings.Add(head);
        for (int i = 0; i + 1 < w.flights.Count; i++)
        {
            var a = w.flights[i];
            var b = w.flights[i + 1];
            float dir = i % 2 == 0 ? 1f : -1f;
            float uFoot = Vector2.Dot(a.footAt - top, along);
            float inner = a.lane - BoneKit.StairWide * 0.5f, outer = b.lane + BoneKit.StairWide * 0.5f;
            var centre = At((inner + outer) * 0.5f, uFoot + dir * BoneKit.StairWide * 0.5f);
            var l = new Landing { centre = centre, across = lanes, y = a.y0, wide = outer - inner, deep = BoneKit.StairWide };
            w.landings.Add(l);
        }
        w.landings[0].open.Add((top - o * StreetIn, t.street.way.halfWidth + Gap));
        w.landings[0].open.Add((first.headAt, BoneKit.StairWide * 0.5f + Gap));
        for (int i = 1; i < w.landings.Count; i++)
        {
            w.landings[i].open.Add((w.flights[i - 1].footAt, BoneKit.StairWide * 0.5f + Gap));
            w.landings[i].open.Add((w.flights[i].headAt, BoneKit.StairWide * 0.5f + Gap));
        }
        foreach (var l in w.landings)
        {
            float hangs = Hangs(ground, l);
            l.rail = hangs > RailOver;
            w.hangs = Mathf.Max(w.hangs, hangs);
        }
        w.way.Add(new Vector3(top.x - o.x * StreetIn, headY, top.y - o.y * StreetIn));
        w.way.Add(new Vector3(top.x, headY, top.y));
        for (int i = 0; i < w.flights.Count; i++)
        {
            var f = w.flights[i];
            var h = f.headAt;
            if (i == 0) w.way.Add(InLine(f, f.headAt, w.landings[0]));
            w.way.Add(new Vector3(h.x, f.y0 + f.Rise, h.y));
            w.way.Add(new Vector3(f.footAt.x, f.y0, f.footAt.y));
            if (i + 1 < w.flights.Count)
            {
                var b = w.flights[i + 1];
                w.way.Add(InLine(f, f.footAt, w.landings[i + 1]));
                w.way.Add(InLine(b, b.headAt, w.landings[i + 1]));
            }
        }
        var last = w.flights[w.flights.Count - 1];
        var end = last.footAt - last.Up * PastTheFoot;
        w.way.Add(new Vector3(end.x, last.y0, end.y));
        w.footOff = Mathf.Abs(ground(end) - last.y0);
        score += w.footOff * 10f;
        return w;
    }

    static float Rim(Vector2 top, Vector2 o, Vector2 s, bool face, System.Func<Vector2, float> ground)
    {
        float most = ground(top);
        foreach (float a in face ? new[] { -EdgeIn, 0f, OffTheEdgeFrom, 1f, BoneKit.StairWide * 0.5f } : new[] { -EdgeIn, 0f, OffTheEdgeFrom })
            foreach (float b in new[] { -BoneKit.StairWide * 0.5f, 0f, BoneKit.StairWide * 0.5f })
                most = Mathf.Max(most, ground(top + o * a + s * b));
        return most;
    }

    static Vector3 InLine(Flight f, Vector2 end, Landing l)
    {
        var p = end + f.Up * Vector2.Dot(l.centre - end, f.Up);
        return new Vector3(p.x, l.y, p.y);
    }

    static float Fit(System.Func<Vector2, float> ground, Vector2 head, Vector2 down, Vector2 o, float top, int n, out float deepest)
    {
        deepest = float.MinValue;
        float cost = 0f;
        for (int k = 0; k < n; k++)
        {
            float tread = top - k * BoneKit.StairRiser;
            var q = head + down * ((k + 0.5f) * BoneKit.StairTread);
            float deep = float.MinValue, low = float.MaxValue;
            for (int e = -1; e <= 1; e++)
            {
                float g = ground(q + o * (e * (BoneKit.StairWide * 0.5f - 0.3f)));
                deep = Mathf.Max(deep, g - tread);
                low = Mathf.Min(low, g);
            }
            deepest = Mathf.Max(deepest, deep);
            cost += deep > Buried ? deep * 100f : Mathf.Max(0f, tread - BoneKit.StairRiser - low);
        }
        return cost;
    }

    static float Proud(System.Func<Vector2, float> ground, Flight f)
    {
        float most = 0f;
        var down = -f.Up;
        for (int k = 0; k < f.steps; k++)
        {
            float under = f.y0 + (f.steps - k - 1) * BoneKit.StairRiser;
            var q = f.headAt + down * ((k + 0.5f) * BoneKit.StairTread);
            most = Mathf.Max(most, under - ground(q));
        }
        return most;
    }

    static float Hangs(System.Func<Vector2, float> ground, Landing l)
    {
        var s = new Vector2(l.across.y, -l.across.x);
        float most = 0f;
        for (int i = -1; i <= 1; i++)
            for (int j = -1; j <= 1; j++)
                most = Mathf.Max(most, l.y - ground(l.centre + l.across * (i * l.wide * 0.5f) + s * (j * l.deep * 0.5f)));
        return most;
    }

    public const float OnTheGround = 0.05f, CarriedUnder = 0.3f, CarriedFrom = 0.004f, FaceReach = 1f, FaceDrop = 1.5f;
    public const int CarriedCourses = 4;
    const string Vertebra = "bone.vertebra";

    public static int CarryDown(KitRecipe r, Vector3 corner, Quaternion turn, System.Func<Vector2, float> ground, bool onlyWhereItStands)
    {
        var under = new List<KitSolid>();
        foreach (var s in r.near)
        {
            s.Bounds(out var lo, out var hi);
            if (lo.y > OnTheGround) continue;
            float low = float.MaxValue;
            foreach (var q in Foot(corner, turn, lo, hi, 0f)) low = Mathf.Min(low, ground(q));
            float drop = corner.y + lo.y - low;
            if (drop < CarriedFrom) continue;
            if (onlyWhereItStands && OnTheFace(corner, turn, lo, hi, low, ground)) continue;
            float from = lo.y - drop - CarriedUnder, to = lo.y;
            var size = new Vector3(hi.x - lo.x, 0f, hi.z - lo.z);
            var mid = new Vector3((lo.x + hi.x) * 0.5f, 0f, (lo.z + hi.z) * 0.5f);
            int n = Mathf.Clamp(Mathf.CeilToInt((to - from) / Mathf.Max(0.2f, Mathf.Min(size.x, size.z))), 1, CarriedCourses);
            float each = (to - from) / n;
            for (int k = 0; k < n; k++)
                under.Add(new KitSolid(SolidShape.Box, Vertebra, s.part, new Vector3(mid.x, to - each * (k + 0.5f), mid.z), new Vector3(size.x, each, size.z), Quaternion.identity, 0, 0f, BoneForm.AlongY));
        }
        r.near.AddRange(under);
        return under.Count;
    }

    static bool OnTheFace(Vector3 corner, Quaternion turn, Vector3 lo, Vector3 hi, float low, System.Func<Vector2, float> ground)
    {
        foreach (var q in Foot(corner, turn, lo, hi, 0f))
            if (ground(q) - low > FaceDrop) return true;
        foreach (var q in Foot(corner, turn, lo, hi, FaceReach))
            if (low - ground(q) > FaceDrop) return true;
        return false;
    }

    public static IEnumerable<Vector2> Foot(Vector3 corner, Quaternion turn, Vector3 lo, Vector3 hi, float around)
    {
        for (int i = 0; i < 5; i++)
        {
            float x = i == 4 ? (lo.x + hi.x) * 0.5f : (i & 1) == 0 ? lo.x - around : hi.x + around, z = i == 4 ? (lo.z + hi.z) * 0.5f : (i & 2) == 0 ? lo.z - around : hi.z + around;
            var p = corner + turn * new Vector3(x, 0f, z);
            yield return new Vector2(p.x, p.z);
        }
    }

    public static List<(Vector3 centre, Vector3 size, Quaternion turn)> RampOf(Flight f)
    {
        float run = f.Run, rise = f.Rise, from = -BoneKit.StairTread * 0.5f, to = run - BoneKit.StairTread * 0.5f;
        float along = to - from, length = Mathf.Sqrt(along * along + rise * rise), angle = Mathf.Atan2(rise, along) * Mathf.Rad2Deg;
        var turn = Quaternion.Euler(-angle, 0f, 0f);
        var up = turn * Vector3.up;
        var middle = new Vector3(BoneKit.StairWide * 0.5f, rise * 0.5f, (from + to) * 0.5f);
        var boxes = new List<(Vector3, Vector3, Quaternion)> { (middle - up * (RampThick * 0.5f), new Vector3(BoneKit.StairWide - 0.6f, RampThick, length), turn) };
        return boxes;
    }

    public static Vector3 Local(Landing l, Vector3 p)
    {
        var d = p - l.Corner;
        return new Vector3(Vector3.Dot(d, l.Turn * Vector3.right), d.y, Vector3.Dot(d, l.Turn * Vector3.forward));
    }

    public static List<(Vector3 centre, Vector3 size, Quaternion turn)> FloorOf(Landing l)
    {
        float high = BoneKit.LandingHigh + LandingUnder;
        var boxes = new List<(Vector3, Vector3, Quaternion)> { (new Vector3(l.wide * 0.5f, BoneKit.LandingHigh - high * 0.5f, l.deep * 0.5f), new Vector3(l.wide + Overlap * 2f, high, l.deep + Overlap * 2f), Quaternion.identity) };
        var gaps = new List<(float from, float to)>[4];
        for (int e = 0; e < 4; e++) gaps[e] = new List<(float, float)>();
        var xAxis = l.Turn * Vector3.right;
        var zAxis = l.Turn * Vector3.forward;
        foreach (var (q, half) in l.open)
        {
            var d = new Vector3(q.x, l.Corner.y, q.y) - l.Corner;
            float x = Vector3.Dot(d, xAxis), z = Vector3.Dot(d, zAxis);
            bool withinWide = x > 0.05f && x < l.wide - 0.05f, withinDeep = z > 0.05f && z < l.deep - 0.05f;
            if (withinWide || !withinDeep) gaps[z < l.deep * 0.5f ? 2 : 3].Add((x - half, x + half));
            if (withinDeep || !withinWide) gaps[x < l.wide * 0.5f ? 0 : 1].Add((z - half, z + half));
        }
        for (int e = 0; e < 4; e++)
        {
            bool alongZ = e < 2;
            float length = alongZ ? l.deep : l.wide, across = e == 0 || e == 2 ? 0f : alongZ ? l.wide : l.deep;
            gaps[e].Sort((a, b) => a.from.CompareTo(b.from));
            float at = 0f;
            foreach (var (from, to) in gaps[e].Concat(new[] { (length, length) }))
            {
                float end = Mathf.Min(from, length);
                if (end - at > KerbThick)
                {
                    float mid = (at + end) * 0.5f, run = end - at;
                    var centre = alongZ ? new Vector3(across, 0f, mid) : new Vector3(mid, 0f, across);
                    boxes.Add((centre + Vector3.up * (BoneKit.LandingHigh + Kerb * 0.5f), alongZ ? new Vector3(KerbThick, Kerb, run) : new Vector3(run, Kerb, KerbThick), Quaternion.identity));
                }
                at = Mathf.Max(at, to);
            }
        }
        if (l.ramp is var (rampFrom, rampTo))
        {
            var a = Local(l, rampFrom);
            var b = Local(l, rampTo);
            var along = b - a;
            var turn = Quaternion.LookRotation(along);
            boxes.Add(((a + b) * 0.5f - turn * (Vector3.up * (RampThick * 0.5f)), new Vector3(BoneKit.StairWide, RampThick, along.magnitude), turn));
        }
        return boxes;
    }
}
