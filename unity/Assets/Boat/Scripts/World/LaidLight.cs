// The light laid once into a dark place when it is made, on a worker: how much of the sky each corner sees, straight and off the walls; every lamp that stands still, with the shadows of rock and house, in its group; and what the sun's beam throws back at a few moments of its way; each after two bounces. A place people live in is also laid as it is by day (LaidPlace.sunlit), with the sunlit ground before its windows and every bounce that still counts. The solid's own corners are lit first (their first bounce with them), then any place asked for (Of) gathers from them: a finer skin of the same rock, or the cells of a DarkBox.
using System;
using UnityEngine;

public struct LaidLamp
{
    public Vector3 at, colour;
    public float clear;
    public int group;
}

public struct LaidHole
{
    public Vector3 at, across, along;
}

public sealed class LaidPlace
{
    public Vector3[] at, way, white;
    public int[] tris;
    public LaidLamp[] lamps = Array.Empty<LaidLamp>();
    public LaidHole[] holes = Array.Empty<LaidHole>();
    public Func<Vector3, bool> indoors;
    public SunBeam beam;
    public int rays = 96, evened, dayBounces = 5;
    public float ground = 0.12f, sunlit, reach = 200f;

    public void Open(Vector3 middle, Vector3 outward, float wide, float high)
    {
        bool lies = outward.y > 0.5f;
        var across = lies ? Vector3.right : new Vector3(-outward.z, 0f, outward.x);
        Array.Resize(ref holes, holes.Length + 1);
        holes[holes.Length - 1] = new LaidHole { at = middle, across = across * (wide * 0.5f), along = (lies ? Vector3.forward : Vector3.up) * (high * 0.5f) };
    }
}

public sealed class LaidShapes
{
    readonly System.Collections.Generic.List<Vector3> at = new(), way = new(), white = new();
    readonly System.Collections.Generic.List<int> tris = new();

    public void Add(System.Collections.Generic.List<Vector3> corners, System.Collections.Generic.List<Vector3> ways, System.Collections.Generic.List<int> triangles, Vector3 colour)
    {
        int first = at.Count;
        for (int i = 0; i < corners.Count; i++)
        {
            at.Add(corners[i]);
            way.Add(ways[i]);
            white.Add(colour);
        }
        foreach (int t in triangles) tris.Add(first + t);
    }

    public LaidPlace Place(int rays, float reach) => new() { at = at.ToArray(), way = way.ToArray(), white = white.ToArray(), tris = tris.ToArray(), rays = rays, reach = reach };
}

public struct Laid
{
    public Vector3 first, second, way;
    public int firstGroup, secondGroup;
    public float sky, day;
    public Vector4 thrown;

    public Vector3 Lamps => first + second;
}

public sealed class LaidLight
{
    const int Part = 256, SpotPoints = 9, HolePoints = 3;
    public const float Dull = 1.5e-4f, Off = 0.03f, WholeWithin = 34f, HeapWide = 11f, LampWide = 0.05f, SpotWide = 5f, BrightestBounce = 3f;

    sealed class Heap
    {
        public Vector3 middle, colour;
        public int[] own;
        public int strongest;
    }

    struct Thrown
    {
        public Vector3 at, way;
        public float share;
    }

    public readonly RayTree tree;
    readonly LaidPlace place;
    readonly Laid[] straight, bounced;
    readonly Vector3[] starts;
    readonly Heap[] heaps;
    readonly Vector3[] ways;
    readonly Thrown[][] thrown;

    public LaidLight(LaidPlace place)
    {
        this.place = place;
        tree = new RayTree(place.at, place.tris);
        ways = Round(place.rays);
        heaps = Heaped(place.lamps);
        thrown = Spots();
        starts = Inward();
        straight = new Laid[place.at.Length];
        bounced = new Laid[place.at.Length];
        Each(place.at.Length, (i, sum) => straight[i] = Straight(starts[i], place.way[i], sum));
        var once = new Laid[place.at.Length];
        Each(place.at.Length, (i, sum) => once[i] = Gathered(starts[i], place.way[i], i, sum));
        Even(once);
        bounced = once;
        if (place.sunlit <= 0f) return;
        for (int bounce = 2; bounce < place.dayBounces; bounce++)
        {
            var next = new float[place.at.Length];
            Each(next.Length, (i, sum) => next[i] = DayGathered(starts[i], place.way[i], i, sum));
            EvenDay(next);
            for (int i = 0; i < next.Length; i++) bounced[i].day = next[i];
        }
    }

    Vector3[] Inward()
    {
        var sum = new Vector3[place.at.Length];
        for (int t = 0; t < place.tris.Length; t += 3)
        {
            var middle = (place.at[place.tris[t]] + place.at[place.tris[t + 1]] + place.at[place.tris[t + 2]]) / 3f;
            for (int c = 0; c < 3; c++)
            {
                int corner = place.tris[t + c];
                sum[corner] += (middle - place.at[corner]).normalized;
            }
        }
        for (int i = 0; i < sum.Length; i++) sum[i] = place.at[i] + (sum[i].magnitude > 0.2f ? sum[i].normalized * Off : Vector3.zero);
        return sum;
    }

    public Laid[] OfSolid()
    {
        var twice = new Laid[place.at.Length];
        Each(twice.Length, (i, sum) => twice[i] = Gathered(starts[i], place.way[i], i, sum));
        Even(twice);
        Each(twice.Length, (i, sum) => twice[i] = Both(straight[i], twice[i], sum));
        return twice;
    }

    public Laid[] Of(Vector3[] at, Vector3[] way = null)
    {
        var all = new Laid[at.Length];
        Each(all.Length, (i, sum) =>
        {
            var n = way == null ? Vector3.zero : way[i];
            var one = Straight(at[i], n, sum);
            all[i] = Both(one, Gathered(at[i], n, i, sum), sum);
        });
        return all;
    }

    static void Each(int many, Action<int, LaidSum> work) => LowWork.For(0, (many + Part - 1) / Part, part =>
    {
        var sum = new LaidSum();
        for (int i = part * Part, end = Math.Min(many, i + Part); i < end; i++) work(i, sum);
    });

    static Vector3[] Round(int many)
    {
        var all = new Vector3[many];
        for (int i = 0; i < many; i++)
        {
            float y = 1f - 2f * (i + 0.5f) / many, r = Mathf.Sqrt(1f - y * y), a = i * 2.39996f;
            all[i] = new Vector3(Mathf.Cos(a) * r, y, Mathf.Sin(a) * r);
        }
        return all;
    }

    static Heap[] Heaped(LaidLamp[] lamps)
    {
        var near = new System.Collections.Generic.Dictionary<(int, int, int, int), System.Collections.Generic.List<int>>();
        for (int i = 0; i < lamps.Length; i++)
        {
            var p = lamps[i].at / HeapWide;
            var key = (Mathf.FloorToInt(p.x), Mathf.FloorToInt(p.y), Mathf.FloorToInt(p.z), lamps[i].group);
            if (!near.TryGetValue(key, out var own)) near[key] = own = new System.Collections.Generic.List<int>();
            own.Add(i);
        }
        var heaps = new System.Collections.Generic.List<Heap>();
        foreach (var own in near.Values)
        {
            var heap = new Heap { own = own.ToArray(), strongest = own[0] };
            float all = 0f;
            foreach (int i in own)
            {
                float much = Bright(lamps[i].colour);
                heap.middle += lamps[i].at * much;
                heap.colour += lamps[i].colour;
                all += much;
                if (much > Bright(lamps[heap.strongest].colour)) heap.strongest = i;
            }
            heap.middle /= Mathf.Max(all, 1e-9f);
            heaps.Add(heap);
        }
        return heaps.ToArray();
    }

    public Vector3 WallsColour()
    {
        var sum = Vector3.zero;
        foreach (var w in place.white) sum += w;
        return sum / Mathf.Max(Vector3.Dot(sum, new Vector3(0.2126f, 0.7152f, 0.0722f)), 1e-6f);
    }

    public static float Bright(Vector3 c) => c.x + c.y + c.z;

    float White(int corner)
    {
        var w = place.white[corner];
        return Bright(w) / 3f;
    }

    Thrown[][] Spots()
    {
        if (place.beam == null) return Array.Empty<Thrown[]>();
        var all = new Thrown[place.beam.ways.Length][];
        var stack = new int[RayTree.Deepest];
        for (int k = 0; k < all.Length; k++)
        {
            var toSun = place.beam.ways[k];
            var list = new System.Collections.Generic.List<Thrown>();
            for (int i = 0; i < SpotPoints; i++)
            {
                float r = place.beam.radius * Mathf.Sqrt((i + 0.5f) / SpotPoints) * 0.95f, a = i * 2.39996f;
                var from = place.beam.mouth + new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r) - toSun * 0.05f;
                int met = tree.Met(from, -toSun, place.reach * 3f, false, stack, out float far, out _, out _);
                if (met < 0) continue;
                Vector3 p = place.at[place.tris[met * 3]], way = Vector3.Cross(place.at[place.tris[met * 3 + 1]] - p, place.at[place.tris[met * 3 + 2]] - p).normalized;
                if (Vector3.Dot(way, toSun) < 0f) way = -way;
                list.Add(new Thrown { at = from - toSun * far + way * 0.05f, way = way, share = White(place.tris[met * 3]) * Mathf.PI * place.beam.radius * place.beam.radius * toSun.y / SpotPoints });
            }
            all[k] = list.ToArray();
        }
        return all;
    }

    Laid Straight(Vector3 at, Vector3 way, LaidSum sum)
    {
        bool round = way == Vector3.zero;
        var from = at + way * Off;
        sum.Clear();
        foreach (var heap in heaps)
        {
            if ((heap.middle - at).sqrMagnitude < WholeWithin * WholeWithin)
                foreach (int l in heap.own) Lamp(l, place.lamps[l].colour, from, way, round, sum);
            else if (round || Vector3.Dot(heap.middle - at, way) > -HeapWide) Lamp(heap.strongest, heap.colour, from, way, round, sum);
        }
        var laid = sum.Two();
        if (ByHoles(from))
            foreach (var hole in place.holes)
            {
                var (sky, day) = Through(hole, from, way, round, sum);
                (laid.sky, laid.day) = (laid.sky + sky, laid.day + day);
            }
        laid.thrown = new Vector4(ThrownBack(0, from, way, round, sum), ThrownBack(1, from, way, round, sum), ThrownBack(2, from, way, round, sum), ThrownBack(3, from, way, round, sum));
        return laid;
    }

    bool ByHoles(Vector3 at) => place.holes.Length > 0 && (place.indoors == null || place.indoors(at));

    void Lamp(int l, Vector3 colour, Vector3 from, Vector3 way, bool round, LaidSum sum)
    {
        var lamp = place.lamps[l];
        var to = lamp.at - from;
        float far2 = to.sqrMagnitude, far = Mathf.Sqrt(far2), faces = round ? 1f : Vector3.Dot(to, way) / Mathf.Max(far, 1e-4f);
        if (faces <= 0f) return;
        var lit = colour * (faces / (far2 + LampWide));
        if (Bright(lit) < Dull) return;
        var toward = to / Mathf.Max(far, 1e-4f);
        if (far > lamp.clear + 0.02f && !tree.Free(from, toward, far - lamp.clear, sum.stack)) return;
        sum.Add(lamp.group, lit);
        sum.way += toward * Bright(lit);
    }

    (float sky, float day) Through(LaidHole hole, Vector3 from, Vector3 way, bool round, LaidSum sum)
    {
        var faces = Vector3.Cross(hole.across, hole.along);
        float area = faces.magnitude * 4f, all = 0f, day = 0f;
        faces = faces.normalized;
        for (int i = 0; i < HolePoints * HolePoints; i++)
        {
            var to = hole.at + hole.across * ((i % HolePoints + 0.5f) * 2f / HolePoints - 1f) + hole.along * ((i / HolePoints + 0.5f) * 2f / HolePoints - 1f) - from;
            float far = to.magnitude, meets = round ? 0.5f : Vector3.Dot(to, way) / Mathf.Max(far, 1e-3f);
            if (meets <= 0f || far > 1e-3f && !tree.Free(from, to / far, far, sum.stack)) continue;
            float each = area / (HolePoints * HolePoints);
            float comes = meets * Mathf.Abs(Vector3.Dot(to, faces)) / Mathf.Max(far, 1e-3f) * each / (Mathf.PI * far * far + each), above = Mathf.Clamp01(to.y / Mathf.Max(far, 1e-3f) * 8f + 0.5f);
            all += comes * Mathf.Lerp(place.ground, 1f, above);
            day += comes * Mathf.Lerp(place.sunlit, 1f, above);
        }
        return (all, day);
    }

    float ThrownBack(int k, Vector3 from, Vector3 way, bool round, LaidSum sum)
    {
        if (k >= thrown.Length) return 0f;
        float all = 0f;
        foreach (var spot in thrown[k])
        {
            var to = spot.at - from;
            float far2 = to.sqrMagnitude, far = Mathf.Sqrt(far2), faces = round ? 0.5f : Vector3.Dot(to, way) / Mathf.Max(far, 1e-3f), leaves = -Vector3.Dot(to, spot.way) / Mathf.Max(far, 1e-3f);
            if (faces <= 0f || leaves <= 0f || far > 0.3f && !tree.Free(from, to / far, far - 0.12f, sum.stack)) continue;
            all += spot.share * faces * leaves / (Mathf.PI * (far2 + SpotWide));
        }
        return all;
    }

    Laid Gathered(Vector3 at, Vector3 way, int number, LaidSum sum)
    {
        bool round = way == Vector3.zero;
        var from = at + way * Off;
        bool open = !ByHoles(from);
        sum.Clear();
        float all = 0f, whole = 0f, sky = 0f, day = 0f, turn = Turned(number), c = Mathf.Cos(turn), s = Mathf.Sin(turn);
        var spot = Vector4.zero;
        foreach (var w in ways)
        {
            var ray = new Vector3(w.x * c - w.z * s, w.y, w.x * s + w.z * c);
            float faces = round ? 0.5f : Vector3.Dot(ray, way);
            if (faces <= 0.02f) continue;
            all += faces;
            float outside = ray.y > 0f ? 1f : place.ground;
            whole += faces * outside;
            int met = tree.Met(from, ray, place.reach, false, sum.stack, out _, out float u, out float v);
            if (met < 0)
            {
                if (open) (sky, day) = (sky + faces * outside, day + faces * (ray.y > 0f ? 1f : place.sunlit));
                continue;
            }
            if (Vector3.Dot(ray, place.way[place.tris[met * 3]]) > 0f) continue;
            for (int k = 0; k < 3; k++)
            {
                int corner = place.tris[met * 3 + k];
                float share = (k == 0 ? 1f - u - v : k == 1 ? u : v) * faces;
                Laid a = straight[corner], b = bounced[corner];
                var white = place.white[corner];
                sum.Add(a.firstGroup, Held(a.first, white) * share);
                sum.Add(a.secondGroup, Held(a.second, white) * share);
                sum.Add(b.firstGroup, Held(b.first, white) * share);
                sum.Add(b.secondGroup, Held(b.second, white) * share);
                float grey = White(corner) * share;
                sky += (a.sky + b.sky) * grey;
                day += (a.day + b.day) * grey;
                spot += (a.thrown + b.thrown) * grey;
            }
        }
        if (all <= 0f) return default;
        var laid = sum.Two();
        laid.first /= all;
        laid.second /= all;
        laid.sky = Mathf.Clamp01(sky / whole);
        laid.day = Mathf.Clamp01(day / whole);
        laid.thrown = spot / all;
        return laid;
    }

    float DayGathered(Vector3 at, Vector3 way, int number, LaidSum sum)
    {
        var from = at + way * Off;
        bool open = !ByHoles(from);
        float whole = 0f, day = 0f, turn = Turned(number), c = Mathf.Cos(turn), s = Mathf.Sin(turn);
        foreach (var w in ways)
        {
            var ray = new Vector3(w.x * c - w.z * s, w.y, w.x * s + w.z * c);
            float faces = Vector3.Dot(ray, way);
            if (faces <= 0.02f) continue;
            whole += faces * (ray.y > 0f ? 1f : place.ground);
            int met = tree.Met(from, ray, place.reach, false, sum.stack, out _, out float u, out float v);
            if (met < 0 && open) day += faces * (ray.y > 0f ? 1f : place.sunlit);
            if (met < 0 || Vector3.Dot(ray, place.way[place.tris[met * 3]]) > 0f) continue;
            for (int k = 0; k < 3; k++)
            {
                int corner = place.tris[met * 3 + k];
                day += (straight[corner].day + bounced[corner].day) * White(corner) * (k == 0 ? 1f - u - v : k == 1 ? u : v) * faces;
            }
        }
        return whole > 0f ? Mathf.Clamp01(day / whole) : 0f;
    }

    void EvenDay(float[] all)
    {
        for (int round = 0; round < place.evened; round++)
        {
            var sum = new float[all.Length];
            var many = new int[all.Length];
            for (int t = 0; t < place.tris.Length; t++)
            {
                int p = place.tris[t], first = t - t % 3;
                sum[p] += all[place.tris[first + (t + 1) % 3]] + all[place.tris[first + (t + 2) % 3]];
                many[p] += 2;
            }
            for (int i = 0; i < all.Length; i++)
                if (many[i] > 0) all[i] += (sum[i] / many[i] - all[i]) * 0.6f;
        }
    }

    static Vector3 Held(Vector3 light, Vector3 white)
    {
        float most = Mathf.Max(light.x, Mathf.Max(light.y, light.z)), k = most > BrightestBounce ? BrightestBounce / most : 1f;
        return new Vector3(light.x * white.x, light.y * white.y, light.z * white.z) * k;
    }

    static float Turned(int number)
    {
        uint x = (uint)number * 2654435769u;
        x ^= x >> 15;
        x *= 2246822519u;
        return (x >> 8) * (Mathf.PI * 2f / 16777216f);
    }

    static Laid Both(Laid a, Laid b, LaidSum sum)
    {
        sum.Clear();
        sum.Add(a.firstGroup, a.first);
        sum.Add(a.secondGroup, a.second);
        sum.Add(b.firstGroup, b.first);
        sum.Add(b.secondGroup, b.second);
        var laid = sum.Two();
        laid.sky = Mathf.Clamp01(a.sky + b.sky);
        laid.day = Mathf.Clamp01(a.day + b.day);
        laid.thrown = a.thrown + b.thrown;
        float whole = Bright(laid.Lamps);
        laid.way = whole > 0f ? a.way * (Bright(a.Lamps) / whole) : Vector3.zero;
        return laid;
    }

    void Even(Laid[] all)
    {
        for (int round = 0; round < place.evened; round++)
        {
            var sky = new float[all.Length];
            var day = new float[all.Length];
            var spot = new Vector4[all.Length];
            var lamps = new Vector3[all.Length];
            var many = new int[all.Length];
            for (int t = 0; t < place.tris.Length; t++)
            {
                int p = place.tris[t], q = place.tris[t - t % 3 + (t + 1) % 3], r = place.tris[t - t % 3 + (t + 2) % 3];
                sky[p] += all[q].sky + all[r].sky;
                day[p] += all[q].day + all[r].day;
                spot[p] += all[q].thrown + all[r].thrown;
                lamps[p] += all[q].Lamps + all[r].Lamps;
                many[p] += 2;
            }
            for (int i = 0; i < all.Length; i++)
            {
                if (many[i] == 0) continue;
                all[i].sky += (sky[i] / many[i] - all[i].sky) * 0.6f;
                all[i].day += (day[i] / many[i] - all[i].day) * 0.6f;
                all[i].thrown += (spot[i] / many[i] - all[i].thrown) * 0.6f;
                float was = Bright(all[i].Lamps), to = Bright(lamps[i]) / many[i];
                if (was <= 0f) continue;
                all[i].first *= 1f + (to / was - 1f) * 0.6f;
                all[i].second *= 1f + (to / was - 1f) * 0.6f;
            }
        }
    }
}
