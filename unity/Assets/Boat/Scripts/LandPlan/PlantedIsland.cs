using System.Collections.Generic;
using UnityEngine;

// What the planting is told of an ordinary island (#202) besides its ground: its kind, its seed, the side the weather comes from, the houses and wells built on it, the lines nothing stands on (its ways and the trail from its landing, each with its half width and more), the rounds kept clear (its landings, its sites, the trail's view), how high it stands, its landings (a strip of trodden earth from the shore in, or from where its sand ends, wide where boats are drawn up, with short grass round it, as a landing people use is) and how steep the ground is at its trail's points, where the trail is narrower. The island maker's side fills it (IslandPlantsInPlay); none on an island means none of this is planted.
public sealed class PlantedIsland
{
    public struct Line
    {
        public Vector2 a, b;
        public float half;
    }

    public struct Round
    {
        public Vector2 at;
        public float reach;
    }

    public struct Street
    {
        public List<Vector2> line;
        public float half, wear;
    }

    public const float LineCell = 16f, Beside = 12f;

    public string biome = "";
    public int seed;
    public Vector2 weatherFrom = Vector2.up;
    public Vector2 wind;
    public float peak = 1f;
    public Vector2? view, landing;
    public readonly List<Round> built = new();
    public HomePlanted home;
    public float Clings { get; set; }
    public bool bySquares;
    public List<Round> tors { get; } = new();
    public IMadeGround over;
    public ILivingGround living;
    public PlantRule[] rules;
    public bool walls, lakes;
    public readonly List<Line> lines = new();
    public readonly List<Round> rounds = new();
    public readonly List<List<Vector2>> trodden = new();
    public readonly List<Street> streets = new();
    public System.Func<List<Vector3>, System.Func<Vector2, bool>, IWildWood> wild;
    readonly Dictionary<long, List<int>> near = new();

    public float Grain => Seeded.Grain(seed, 3, 17) * 360f;

    public const float TroddenHalf = 0.55f, TroddenWear = 0.8f, PathDrawnWide = PathNear.MostHalfWide;
    public const float SteepFrom = 0.3f, SteepWhole = 0.75f, SteepNarrows = 0.62f, SteepWear = 0.25f;
    public const float LandingWear = 0.41f, LandingWearIn = 0.66f, LandingOut = 5.5f, LandingIn = 3f, LandingWide = 1.75f, LandingToAWay = 26f, TrackShore = 0.78f, TrackIn = 0.55f, TrackSide = 0.36f, TrackAside = 2.1f, StoodRound = 1.05f, LandingBare = 2f, LandingGrown = 9f, LandingGrass = 0.7f;
    public const int LandingPoints = 11, LandingTracks = 3;

    public readonly List<Round> landings = new();
    public readonly Dictionary<Vector2, float> steep = new();

    public float GrassLeftByLandings(Vector2 p)
    {
        float left = 1f;
        foreach (var landing in landings) left = Mathf.Min(left, Mathf.Lerp(LandingGrass, 1f, PlantFields.Step(LandingBare, LandingGrown, (p - landing.at).magnitude)));
        return left;
    }

    float SteepAt(Vector2 p) => steep.TryGetValue(p, out float slope) ? PlantFields.Step(SteepFrom, SteepWhole, slope) : 0f;

    float HalfAt(Vector2 p) => TroddenHalf * Mathf.Lerp(0.8f, 1.15f, PlantFields.At(seed, 23, p, 9f)) * Mathf.Lerp(1f, SteepNarrows, SteepAt(p));

    public Vector2 WayFrom(Vector2 landing, Vector2 inland)
    {
        float best = LandingToAWay;
        var to = landing + inland * LandingIn;
        foreach (var l in lines)
        {
            var ab = l.b - l.a;
            var on = l.a + ab * Mathf.Clamp01(Vector2.Dot(landing - l.a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f));
            if ((on - landing).magnitude >= best || Vector2.Dot(on - landing, inland) < 0f) continue;
            best = (on - landing).magnitude;
            to = on;
        }
        return to;
    }

    IEnumerable<WornPath> LandingsWorn(Vector2 centre, int k)
    {
        foreach (var landing in landings)
        {
            var out_ = landing.at.sqrMagnitude > 1f ? landing.at.normalized : Vector2.up;
            var side = new Vector2(-out_.y, out_.x);
            Vector2 shore = landing.at + out_ * landing.reach, to = WayFrom(landing.at, -out_), ahead = (to - shore).normalized, across = new Vector2(-ahead.y, ahead.x);
            float bow = (Seeded.Grain(seed, k, 40) - 0.5f) * 0.3f * (to - shore).magnitude;
            Vector2 On(float t) => Vector2.Lerp(shore, to, t) + across * (bow * Mathf.Sin(t * Mathf.PI));
            var main = new WornPath { wear = LandingWear, ground = PathGround.Lawn, seed = seed + ++k, stony = false };
            for (int j = 0; j < LandingPoints; j++)
            {
                float t = j / (LandingPoints - 1f);
                main.line.Add(centre + On(t) + across * ((Seeded.Grain(seed, j, 41) - 0.5f) * 0.7f * Mathf.Sin(t * Mathf.PI)));
                main.halfWide.Add(Mathf.Lerp(TrackShore, TrackIn, t) * Mathf.Lerp(0.65f, 1.45f, Seeded.Grain(seed, j, 43)));
                main.wearAt.Add(Mathf.Lerp(LandingWear, LandingWearIn, t));
            }
            yield return main;
            for (int track = 0; track < LandingTracks; track++)
            {
                float aside = (track % 2 == 0 ? 1f : -1f) * TrackAside * Mathf.Lerp(0.5f, 1.3f, Seeded.Grain(seed, track, 44)), joins = Mathf.Lerp(0.3f, 0.85f, Seeded.Grain(seed, track, 45));
                Vector2 from = shore + side * aside - out_ * (landing.reach * 0.35f * Seeded.Grain(seed, track, 46)), at = On(joins);
                var worn = new WornPath { wear = LandingWear, ground = PathGround.Lawn, seed = seed + ++k, stony = false };
                for (int j = 0; j < LandingPoints / 2; j++)
                {
                    float t = j / (LandingPoints / 2 - 1f);
                    worn.line.Add(centre + Vector2.Lerp(from, at, t) + side * (aside * 0.25f * Mathf.Sin(t * Mathf.PI)));
                    worn.halfWide.Add(TrackSide * Mathf.Lerp(0.6f, 1.4f, Seeded.Grain(seed, j + 20 * track, 47)));
                    worn.wearAt.Add(LandingWear * Mathf.Lerp(0.75f, 1f, t));
                }
                yield return worn;
            }
            var stood = WornPath.Trodden(centre + On(0.42f) + side * (0.5f * (Seeded.Grain(seed, k, 48) - 0.5f)), StoodRound, LandingWear, PathGround.Lawn, seed + ++k);
            stood.stony = false;
            yield return stood;
        }
    }

    public IEnumerable<WornPath> Worn(Vector2 centre)
    {
        home?.Ready();
        int k = 0;
        foreach (var run in trodden)
        {
            var worn = new WornPath { wear = TroddenWear, ground = PathGround.Lawn, seed = seed + ++k, steps = !IslandWorld.Current.PathSteps };
            foreach (var p in run)
            {
                worn.line.Add(p + centre);
                worn.halfWide.Add(HalfAt(p));
                worn.wearAt.Add(Mathf.Lerp(TroddenWear, SteepWear, SteepAt(p)));
            }
            yield return worn;
        }
        foreach (var street in streets)
        {
            var worn = new WornPath { wear = street.wear, ground = PathGround.Lawn, seed = seed + ++k };
            foreach (var p in street.line)
            {
                worn.line.Add(p + centre);
                worn.halfWide.Add(street.half * Mathf.Lerp(0.7f, 1.25f, PlantFields.At(seed, 24, p, 11f)));
            }
            yield return worn;
        }
        foreach (var worn in LandingsWorn(centre, k)) yield return worn;
    }

    static long Key(int i, int j) => ((long)i << 32) ^ (uint)j;

    public void Add(Vector2 a, Vector2 b, float half)
    {
        int k = lines.Count;
        lines.Add(new Line { a = a, b = b, half = half });
        float reach = half + Beside;
        int i0 = Mathf.FloorToInt((Mathf.Min(a.x, b.x) - reach) / LineCell), i1 = Mathf.FloorToInt((Mathf.Max(a.x, b.x) + reach) / LineCell);
        int j0 = Mathf.FloorToInt((Mathf.Min(a.y, b.y) - reach) / LineCell), j1 = Mathf.FloorToInt((Mathf.Max(a.y, b.y) + reach) / LineCell);
        for (int j = j0; j <= j1; j++)
            for (int i = i0; i <= i1; i++)
            {
                if (!near.TryGetValue(Key(i, j), out var list)) near[Key(i, j)] = list = new List<int>();
                list.Add(k);
            }
    }

    public float FromAWay(Vector2 p)
    {
        float best = Beside;
        if (near.TryGetValue(Key(Mathf.FloorToInt(p.x / LineCell), Mathf.FloorToInt(p.y / LineCell)), out var list))
            foreach (int k in list)
            {
                var l = lines[k];
                var ab = l.b - l.a;
                float t = Mathf.Clamp01(Vector2.Dot(p - l.a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f));
                best = Mathf.Min(best, (l.a + ab * t - p).magnitude - l.half);
            }
        return best;
    }

    public float FromAWayWithin(Vector2 p, float most)
    {
        float best = most;
        foreach (var l in lines)
        {
            var ab = l.b - l.a;
            float t = Mathf.Clamp01(Vector2.Dot(p - l.a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f));
            best = Mathf.Min(best, (l.a + ab * t - p).magnitude - l.half);
        }
        return best;
    }

    public Vector2 overlook { get; set; }
    public Vector2? stoodAt { get; set; }
    public Vector2 looksOver { get; set; }
    public float viewStands { get; set; }
    public const float LaneReach = 70f, LaneWide = 0.78f, LaneTall = 10f;

    public bool InTheView(Vector2 p, float height)
    {
        if (overlook == Vector2.zero || !view.HasValue || height < viewStands - LaneTall) return false;
        var to = p - view.Value;
        float far = to.magnitude;
        return far < LaneReach && Vector2.Dot(to, overlook) > far * LaneWide;
    }

    public float FromATor(Vector2 p)
    {
        float best = PlantRules.TorReach;
        foreach (var t in tors) best = Mathf.Min(best, (t.at - p).magnitude - t.reach);
        return best;
    }

    public float InARound(Vector2 p)
    {
        float most = 0f;
        foreach (var r in rounds) most = Mathf.Max(most, 1f - (r.at - p).magnitude / Mathf.Max(r.reach, 0.1f));
        return most;
    }

    public float FromARound(Vector2 p)
    {
        float best = float.MaxValue;
        foreach (var r in rounds) best = Mathf.Min(best, (r.at - p).magnitude - r.reach);
        return best;
    }
}
