using System;
using System.Collections.Generic;
using UnityEngine;

// The forest island's cliffs as they were cut (C184, the study docs/design/studies/cliffs.md): its beds from the seed (CliffBeds), the rain run over its ground (IslandFlow), its weather shore's cliff worn by the sea, the rain and the frost over a band from 40 m inland to 70 m out (CliffFace), and the step of its waterfall with the recess the falling water cut behind it; made once with the island, in the island's own frame (from its middle); a signed distance over both zones that is the height map's own at their edges and beyond them.
public sealed class ForestCliffs
{
    public const float Inland = 40f, Outward = 70f, Edge = 8f, OldReach = 45f, Target = 4f, LeastCliff = 24f, Taper = 40f;
    public const float Sampled = 2f, LeastExposure = 0.15f, WeatherRain = 0.6f, FlowStep = 4f, FlowMargin = 60f, AngleStep = 0.25f;
    public const int MostSteps = 900, WeatherEvery = 6, Closing = 24, MostFallsSteps = 600;
    public const float SeaRate = 0.9f, WeatherRate = 0.04f, GullyRate = 1f, WearRate = 1f, MostLipArea = 60000f, LeastLipArea = 2500f;
    public const float FaultLeast = 25f, FaultMost = 70f, FaultWeak = 3f, DykeHard = 3f, ArchFrom = 10f, StackFrom = 20f;
    public const float FallsHalfWide = 11f, FallsReach = 22f, FallsInland = 15f, FallsOut = 10f, RecessLeast = 4f, RecessMost = 6.5f, FallsRate = 0.25f, FallsPower = 4000f, FaceAt = 0.75f, NoVoid = 1.25f;
    const int Salt = 7300;

    public readonly int seed;
    public readonly Vector2 centre, weather;
    public readonly CliffBeds beds;
    public readonly IslandFlow flow;
    public readonly CliffFace sea, falls;
    public readonly float fallsArea, recessDepth, recessWanted;
    public readonly int seaSteps, fallsSteps;
    readonly Func<Vector2, float> ground;
    readonly float[] fault;
    int draws;

    public static ForestCliffs Of(IslandPlan plan) => new(plan);

    ForestCliffs(IslandPlan plan)
    {
        var t = plan.tall;
        seed = plan.seed;
        centre = plan.centre;
        weather = t.weather;
        var c = centre;
        ground = local => plan.Height(local + c);
        var step = t.Pool + t.FallsWay * TallLand.PoolBack - centre;
        beds = new CliffBeds(seed, step, t.fallsLow, t.fallsHigh);
        flow = Flow(t);

        sea = Sea(t, out fault);
        seaSteps = Wear(sea);

        fallsArea = flow.AreaNear(t.waterfallTop - centre, 10f);
        float power = Mathf.Sqrt(fallsArea) * t.FallsDrop;
        recessWanted = Mathf.Lerp(RecessLeast, RecessMost, power / (power + FallsPower));
        falls = Falls(t, step);
        fallsSteps = Cut(falls, out recessDepth);
    }

    float Random(int k) => Seeded.Unit(seed, Salt + 500 + k, draws++, k);

    IslandFlow Flow(TallLand t)
    {
        float halfLong = TallLand.Long * 0.5f + FlowMargin, halfWide = TallLand.Wide * 0.5f + FlowMargin;
        var origin = t.World(new Vector2(-halfLong, -halfWide)) - centre;
        int across = Mathf.CeilToInt(2f * halfLong / FlowStep) + 1, up = Mathf.CeilToInt(2f * halfWide / FlowStep) + 1;
        return new IslandFlow(ground, xz => 1f + WeatherRain * Mathf.Clamp(t.Local(xz + centre).y / (TallLand.Wide * 0.5f), -1f, 1f), origin, t.along, t.weather, across, up, FlowStep);
    }

    List<Vector2> Shore(TallLand t)
    {
        var all = new List<(Vector2 at, bool cliff)>();
        int count = Mathf.RoundToInt(360f / AngleStep);
        float last = 60f;
        for (int a = 0; a < count; a++)
        {
            float th = Mathf.PI * 0.5f - Mathf.PI + a * AngleStep * Mathf.Deg2Rad;
            var dir = t.along * Mathf.Cos(th) + t.weather * Mathf.Sin(th);
            float r = Mathf.Max(60f, last - 30f);
            while (r > 60f && Ashore(t, dir * r) < 0f) r = Mathf.Max(60f, r - 30f);
            while (r < 900f && Ashore(t, dir * r) >= 0f) r += 2f;
            float lo = r - 2f, hi = r;
            for (int it = 0; it < 14; it++)
            {
                float mid = (lo + hi) * 0.5f;
                if (Ashore(t, dir * mid) >= 0f) lo = mid;
                else hi = mid;
            }
            var at = dir * lo;
            last = lo;
            bool cliff = Mathf.Sin(th) > -0.2f && ground(at - dir * 1.5f) > LeastCliff;
            all.Add((at, cliff));
        }
        int middle = count / 2, from = middle, to = middle;
        while (from > 0 && all[from - 1].cliff) from--;
        while (to < count - 1 && all[to + 1].cliff) to++;
        var line = new List<Vector2>();
        for (int a = from; a <= to; a++) line.Add(all[a].at);
        return line;
    }

    float Ashore(TallLand t, Vector2 local)
    {
        t.Shape(local + centre, out _, out _, out float ashore);
        return ashore;
    }

    CliffFace Sea(TallLand t, out float[] faultOf)
    {
        var frame = CliffFrame.Curve(Shore(t), Vector2.zero);
        float highest = 0f;
        for (float s = 0f; s <= frame.length; s += 2f)
            for (float n = -Inland; n <= 0f; n += 2f) highest = Mathf.Max(highest, ground(frame.World(s, n)));
        var coarse = Coarse(frame, -Inland, Outward);
        float Top(float s, float n) => coarse(s, Mathf.Min(n, -0.5f));
        float Floor(float s, float n) => coarse(s, Mathf.Max(n, 3f));
        var face = new CliffFace(frame, beds, seed, Salt, Inland, Outward, -8f, highest + 3f, Top, Floor, 0f);
        int ns = face.ns;
        faultOf = new float[ns];
        for (int i = 0; i < ns; i++)
        {
            float s = i * CliffFace.Ds;
            float ends = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(Mathf.Min(s, frame.length - s) / Taper));
            float facing = Vector2.Dot(frame.Out(s), weather);
            float exposed = Mathf.Max(LeastExposure, Mathf.Pow(Mathf.Clamp01((facing + 0.35f) / 1.35f), 1.3f));
            float bend = Vector2.Dot(frame.Out(Mathf.Min(s + 10f, frame.length)) - frame.Out(Mathf.Max(s - 10f, 0f)), frame.Along(s)) / 20f;
            face.exposure[i] = exposed * (1f + Mathf.Clamp(bend * 80f, -0.4f, 0.5f));
            face.weight[i] = ends;
            face.oldReach[i] = OldReach * (0.35f + 0.65f * face.exposure[i]) * ends;
            face.SetFront(i, face.oldReach[i]);
        }
        int k = 0;
        for (float s = 10f + Seeded.Unit(seed, Salt + 1) * FaultLeast; s < frame.length - 10f; s += Mathf.Lerp(FaultLeast, FaultMost, Seeded.Unit(seed, Salt + 2, k++)))
        {
            float half = Mathf.Lerp(0.8f, 2f, Seeded.Unit(seed, Salt + 3, k));
            for (int i = 0; i < ns; i++)
            {
                float p = 1f - Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((Mathf.Abs(i * CliffFace.Ds - s) - half) / 1.5f));
                faultOf[i] = Mathf.Max(faultOf[i], p);
            }
        }
        for (int i = 0; i < ns; i++) face.weak[i] = 1f + FaultWeak * faultOf[i];
        int dykes = Seeded.Unit(seed, Salt + 4) < 0.5f ? 1 : 2;
        for (int d = 0; d < dykes; d++)
        {
            float s = frame.length * (0.25f + 0.5f * Seeded.Unit(seed, Salt + 5, d)), half = Mathf.Lerp(1f, 2f, Seeded.Unit(seed, Salt + 6, d));
            face.dykes.Add(new CliffFace.Dyke(s, half));
            for (int i = 0; i < ns; i++)
                if (Mathf.Abs(i * CliffFace.Ds - s) < half)
                {
                    face.hardness[i] = DykeHard;
                    faultOf[i] = 0f;
                    face.weak[i] = 1f;
                }
        }
        var lip = new float[ns];
        for (int cell = 0; cell < flow.area.Length; cell++)
        {
            if (flow.height[cell] < 0f || flow.to[cell] < 0 || flow.height[flow.to[cell]] >= 0f) continue;
            frame.Frame(flow.At(cell % flow.across, cell / flow.across), out float s, out float n);
            if (s < 0f || s > frame.length || n < -15f || n > 10f) continue;
            float a = flow.area[cell];
            if (a < LeastLipArea) continue;
            float wide = 1f + 0.04f * Mathf.Sqrt(a);
            int i0 = Mathf.Max(0, Mathf.FloorToInt((s - wide) / CliffFace.Ds)), i1 = Mathf.Min(ns - 1, Mathf.CeilToInt((s + wide) / CliffFace.Ds));
            for (int i = i0; i <= i1; i++)
            {
                float q = (i * CliffFace.Ds - s) / wide;
                lip[i] = Mathf.Max(lip[i], a * Mathf.Exp(-q * q * 2f));
            }
        }
        int seepReach = Mathf.RoundToInt(30f / CliffFace.Ds);
        for (int i = 0; i < ns; i++)
        {
            face.lipArea[i] = lip[i] * face.weight[i];
            float sum = 0f;
            for (int j = Mathf.Max(0, i - seepReach); j <= Mathf.Min(ns - 1, i + seepReach); j += 4) sum += lip[j];
            face.seep[i] = Mathf.Clamp01(sum / 200000f);
        }
        return face;
    }

    Func<float, float, float> Coarse(CliffFrame frame, float from, float to)
    {
        int ns = Mathf.FloorToInt(frame.length / Sampled) + 2, nn = Mathf.CeilToInt((to - from) / Sampled) + 1;
        var h = new float[ns * nn];
        for (int a = 0; a < ns; a++)
            for (int b = 0; b < nn; b++)
            {
                float n = from + b * Sampled;
                h[a * nn + b] = ground(frame.World(Mathf.Min(a * Sampled, frame.length), n > -0.5f && n < 3f ? (n < 1.25f ? -0.5f : 3f) : n));
            }
        return (s, n) =>
        {
            float fa = Mathf.Clamp(s / Sampled, 0f, ns - 1.001f), fb = Mathf.Clamp((n - from) / Sampled, 0f, nn - 1.001f);
            int a = (int)fa, b = (int)fb;
            float ta = fa - a, tb = fb - b;
            int c = a * nn + b;
            return Mathf.Lerp(Mathf.Lerp(h[c], h[c + 1], tb), Mathf.Lerp(h[c + nn], h[c + nn + 1], tb), ta);
        };
    }

    int Wear(CliffFace face)
    {
        float Fault(int i) => fault[i];
        int stepsTaken = 0;
        for (int step = 0; step < MostSteps; step++)
        {
            stepsTaken++;
            face.Tops();
            face.Sea(SeaRate);
            bool whole = step % WeatherEvery == 0;
            if (whole)
            {
                face.Gullies(GullyRate, MostLipArea);
                face.Weather(WeatherRate, Fault);
            }
            face.Collapse(Random, whole ? float.MaxValue : CliffFace.WaveHigh);
            face.Wear(WearRate);
            if (step % 3 == 2 && face.Reached(Target) <= face.ns / 200) break;
        }
        for (int step = 0; step < Closing; step++)
        {
            face.Tops();
            face.Weather(WeatherRate, Fault);
            face.Collapse(Random);
            face.Wear(WearRate * 0.5f);
        }
        face.Tops();
        Pierce(face);
        face.Platform((s, n) => 2f * IslandPlan.Noise(new Vector2(s, n) * 0.23f + new Vector2(seed % 97 * 3.1f, 11f)));
        face.CarveGullies(MostLipArea);
        face.Settle();
        return stepsTaken;
    }

    void Pierce(CliffFace face)
    {
        for (int d = 0; d < face.dykes.Count; d++)
        {
            var dyke = face.dykes[d];
            float inDyke = 0f, beside = 0f;
            int a = 0, b = 0;
            for (int i = 0; i < face.ns; i++)
            {
                float q = Mathf.Abs(i * CliffFace.Ds - dyke.s);
                if (q < dyke.half)
                {
                    inDyke += face.MidFront(i);
                    a++;
                }
                else if (q > dyke.half + 4f && q < dyke.half + 16f)
                {
                    beside += face.MidFront(i);
                    b++;
                }
            }
            if (a == 0 || b == 0) continue;
            float near = beside / b, stands = inDyke / a - near;
            if (stands < ArchFrom) continue;
            int at = Mathf.Clamp(Mathf.RoundToInt(dyke.s / CliffFace.Ds), 0, face.ns - 1);
            bool stack = stands > StackFrom && Seeded.Unit(seed, Salt + 7, d) < 0.5f;
            float middle = near + 0.45f * stands;
            if (stack) face.cuts.Add(new CliffFace.Cut(dyke.s, dyke.half + 1f, middle, Mathf.Clamp(0.2f * stands, 4f, 8f), -3f, face.zHigh));
            else face.cuts.Add(new CliffFace.Cut(dyke.s, dyke.half + 1f, middle, Mathf.Clamp(0.3f * stands, 3f, 7f), -1.5f, Mathf.Min(2.5f + 0.15f * stands, face.topZ[at] - 4f)));
        }
    }

    CliffFace Falls(TallLand t, Vector2 step)
    {
        var across = new Vector2(-t.FallsWay.y, t.FallsWay.x);
        var frame = CliffFrame.Straight(step - across * FallsReach, across, -t.FallsWay, 2f * FallsReach);
        float Ground(float s, float n) => ground(frame.World(s, n));
        var face = new CliffFace(frame, beds, seed, Salt + 1, FallsInland, FallsOut, t.fallsLow - 4f, t.fallsHigh + 6f, Ground, Ground, NoVoid);
        for (int i = 0; i < face.ns; i++) face.exposure[i] = 0f;
        return face;
    }

    int Cut(CliffFace face, out float depth)
    {
        face.TopsAt(-3f);
        float mid = beds.bench + CliffBeds.RecessHigh * 0.45f;
        int stepsTaken = 0;
        depth = 0f;
        for (int step = 0; step < MostFallsSteps; step++)
        {
            stepsTaken++;
            face.Recess(FallsRate, FallsReach, FallsHalfWide, beds.bench, beds.recessTop);
            face.Collapse(Random);
            depth = -face.Front(FallsReach, mid);
            if (depth >= recessWanted) break;
        }
        face.Settle();
        return stepsTaken;
    }

    public bool InSea(Vector2 local, out float s, out float n)
    {
        sea.frame.Frame(local, out s, out n);
        return s >= 0f && s <= sea.frame.length && n >= -Inland && n <= Outward;
    }

    public bool InFalls(Vector2 local, out float s, out float n)
    {
        falls.frame.Frame(local, out s, out n);
        return s >= 0f && s <= falls.frame.length && n >= -FallsInland && n <= FallsOut;
    }

    public bool InZone(Vector2 local) => InSea(local, out _, out _) || InFalls(local, out _, out _);

    public float HeightDistance(Vector3 local)
    {
        var xz = new Vector2(local.x, local.z);
        float h = ground(xz);
        const float e = 0.5f;
        float gx = (ground(xz + new Vector2(e, 0f)) - ground(xz - new Vector2(e, 0f))) / (2f * e);
        float gz = (ground(xz + new Vector2(0f, e)) - ground(xz - new Vector2(0f, e))) / (2f * e);
        return (local.y - h) / Mathf.Sqrt(1f + gx * gx + gz * gz);
    }

    public float EdgeWeight(float s, float n)
    {
        float inner = Mathf.Min(Mathf.Min(s, sea.frame.length - s), Mathf.Min(n + Inland, Outward - n));
        return 1f - Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(inner / Edge));
    }

    public float Distance(Vector3 local)
    {
        var xz = new Vector2(local.x, local.z);
        if (InFalls(xz, out float fs, out float fn)) return Mathf.Max(HeightDistance(local), -falls.Void(fs, fn, local.y, FaceAt));
        if (!InSea(xz, out float s, out float n)) return HeightDistance(local);
        float d = sea.Rock(s, n, local.y);
        float w = EdgeWeight(s, n);
        return w <= 0f ? d : Mathf.Lerp(d, HeightDistance(local), w);
    }

    public CliffBed BedAt(Vector3 local) => beds.Bed(new Vector2(local.x, local.z), local.y);

    public const float UnderLipMost = 50f, UnderLipBest = 38f;

    public static (Vector2 spot, float ground) UnderOverhang(ForestCliffs cliffs, float near)
    {
        var sea = cliffs.sea;
        var best = (sea.frame.World(near, -2f), 1f);
        float most = float.MinValue;
        for (float s = Mathf.Max(10f, near - 300f); s < Mathf.Min(sea.frame.length - 10f, near + 300f); s += 1f)
            for (float o = -14f; o <= 4f; o += 0.5f)
            {
                if (cliffs.EdgeWeight(s, o) > 0f) continue;
                var xz = sea.frame.World(s, o);
                float ground = 0f;
                for (float y = 4f; y > 0.4f; y -= 0.25f)
                    if (cliffs.Distance(new Vector3(xz.x, y, xz.y)) < 0f) { ground = y; break; }
                if (ground < 0.6f || cliffs.Distance(new Vector3(xz.x, ground + 0.3f, xz.y)) < 0f) continue;
                float room = 0f;
                while (room < 12f && cliffs.Distance(new Vector3(xz.x, ground + 0.3f + room, xz.y)) > 0f) room += 0.25f;
                if (room < 2.4f || room > 9f || sea.PartAt(s, o, ground + 0.3f + room) != CliffPart.Face) continue;
                var eye = new Vector3(xz.x, ground + 1.6f, xz.y);
                var out2 = sea.frame.Out(s);
                if (!Clear(cliffs, eye, out2, 0f, 16f) || !Clear(cliffs, eye, out2, 25f, 8f) && !Clear(cliffs, eye, out2, -25f, 8f)) continue;
                var side = new Vector2(-out2.y, out2.x);
                if (!Clear(cliffs, eye, side, 0f, 4f) && !Clear(cliffs, eye, -side, 0f, 4f)) continue;
                float reach = 0f;
                var outward3 = new Vector3(out2.x, 0f, out2.y);
                while (reach < 12f && cliffs.Distance(new Vector3(xz.x, ground + room + 1f, xz.y) + outward3 * reach) < 0f) reach += 0.5f;
                float lip = Mathf.Atan2(room - 1.3f, Mathf.Max(reach, 0.1f)) * Mathf.Rad2Deg;
                if (reach < 1.5f || lip > UnderLipMost) continue;
                float score = reach + 0.5f * Mathf.Min(room, 6f) - Mathf.Abs(lip - UnderLipBest) * 0.1f - Mathf.Abs(s - near) * 0.01f;
                if (score > most) { most = score; best = (xz, ground); }
            }
        return best;
    }

    static bool Clear(ForestCliffs cliffs, Vector3 eye, Vector2 way, float turn, float far)
    {
        float r = turn * Mathf.Deg2Rad, c = Mathf.Cos(r), sn = Mathf.Sin(r);
        var d = new Vector3(way.x * c - way.y * sn, 0f, way.x * sn + way.y * c);
        for (float k = 1f; k <= far; k += 1f)
            if (cliffs.Distance(eye + d * k) < 0.2f) return false;
        return true;
    }
}
