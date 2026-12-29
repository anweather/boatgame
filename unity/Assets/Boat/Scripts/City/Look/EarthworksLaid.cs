using System.Collections.Generic;
using UnityEngine;

// The walls and cut faces that hold a city's worked ground (#1783, briefs 491 and 495), one unbroken line on each of the runs its beds decided (EarthRuns): a retaining wall whose foot follows the ground before it, or a cut whose head follows the ground over it, each measured on the ground as it was cut and filled; its two ends turn into the hill over TurnsIn metres and go under (Turned), but along a street's edge, where the bank rises to it. Each is cut into stretches of about Stretch metres (EarthworkWall and EarthworkFace, a kit recipe each), as old and as kept as the paving there (StreetUpkeep).
public sealed class EarthworksLaid
{
    public const float Stretch = 3f, SampleEvery = 0.5f, ParapetFrom = 1.1f, OutsideBy = 1f, SideOut = 1.1f, TallestSide = 5.2f, TallestCut = 16f, FaceOut = SquareShelf.FaceHigh * SquareShelf.Lean + 0.45f, TurnsIn = 1.4f;
    public const int TurnsBy = 3;
    public const int SeedFrom = 491;
    public const float WholeTo = 40f, Tile = 16f;

    public static float PaintedTo => LandFirst.By != null ? 320f : 150f;

    public static bool Is(KitRecipe r) => r.type is EarthworkWall.Name or EarthworkFace.Name or StreetSteps.Name;

    public sealed class Piece
    {
        public Vector2 mid, front;
        public float length, high, y, foot;
        public bool face, street;
        public string what;
    }

    public readonly List<Piece> pieces = new();
    public const float HoldsLeast = 0.45f;
    public int heldNothing;
    readonly CityPlan plan;
    readonly CityBlocks blocks;
    readonly System.Func<Vector2, float> ground;
    readonly StreetUpkeep upkeep;
    readonly string kit;
    readonly EarthworkLooks looks;

    public float Metres(bool face, bool street)
    {
        float sum = 0f;
        foreach (var p in pieces)
            if (p.face == face && p.street == street) sum += p.length;
        return sum;
    }

    public float Highest(bool face)
    {
        float most = 0f;
        foreach (var p in pieces)
            if (p.face == face) most = Mathf.Max(most, p.high);
        return most;
    }

    public string Said() => string.Format(System.Globalization.CultureInfo.InvariantCulture, "earthworks: {0} pieces; round the squares {1:0} m of wall and {2:0} m of cut face, {3:0} m of street sides; the highest wall {4:0.0} m, the highest face {5:0.0} m; {6} stretches of cut with nothing to hold left out", pieces.Count, Metres(false, false), Metres(true, false), Metres(false, true), Highest(false), Highest(true), heldNothing);

    EarthworksLaid(CityPlan plan, CityBlocks blocks, System.Func<Vector2, float> ground)
    {
        (this.plan, this.blocks, this.ground) = (plan, blocks, ground);
        upkeep = new StreetUpkeep(plan);
        var city = CityThemes.KitOf(plan.theme);
        (kit, looks) = (city?.id, city?.earthwork ?? EarthworkLooks.Plain);
        if (plan.rock) looks = looks.Living(city?.livingRock);
        if (CityFloors.Earthen(plan)) looks = looks.OnEarth();
    }

    public static EarthworksLaid Lay(CityPlan plan, CityBlocks blocks, IReadOnlyList<EarthRun> runs, System.Func<Vector2, float> ground)
    {
        var e = new EarthworksLaid(plan, blocks, ground);
        foreach (var r in runs) e.Run(r);
        return e;
    }

    struct Spot
    {
        public Vector2 at;
        public float level, other;
    }

    void Run(EarthRun r)
    {
        var spots = new List<Spot>();
        for (int k = 1; k < r.line.Count; k++)
        {
            Vector2 a = new(r.line[k - 1].x, r.line[k - 1].z), b = new(r.line[k].x, r.line[k].z);
            int steps = Mathf.Max(1, Mathf.CeilToInt((b - a).magnitude / SampleEvery));
            for (int j = k == 1 ? 0 : 1; j <= steps; j++)
            {
                float t = j / (float)steps;
                spots.Add(Measured(r, Vector2.Lerp(a, b, t), Mathf.Lerp(r.line[k - 1].y, r.line[k].y, t), Vector2.Lerp(r.outward[k - 1], r.outward[k], t).normalized));
            }
        }
        if (spots.Count < 2) return;
        if (!r.closed) Turned(r, spots);
        Stood(spots, r);
    }

    Spot Measured(EarthRun r, Vector2 at, float level, Vector2 outward)
    {
        float back = r.face && r.area?.shelf != null ? r.area.shelf.behind : 0f, other = ground(at + outward * (r.face ? FaceOut + back : OutsideBy));
        if (!r.face) return new Spot { at = at, level = level, other = Mathf.Clamp(other, level - (plan.rock ? TallestCut : TallestSide), level) };
        for (float off = 0.5f; off < FaceOut; off += 0.25f) other = Mathf.Max(other, Mathf.Min(ground(at + outward * (off + back)), level + off / SquareShelf.Lean));
        return new Spot { at = at, level = level, other = Mathf.Clamp(other, level, level + SquareShelf.FaceHigh) };
    }

    void Turned(EarthRun r, List<Spot> spots)
    {
        var into = r.face ? 1f : -1f;
        if (r.street && !r.face) return;
        Spot first = spots[0], last = spots[^1];
        Vector2 back = (spots[0].at - spots[1].at).normalized, on = (spots[^1].at - spots[^2].at).normalized;
        for (int k = 1; k <= TurnsBy; k++)
        {
            float t = k / (float)TurnsBy, along = Mathf.Sin(t * Mathf.PI * 0.5f) * TurnsIn, aside = (1f - Mathf.Cos(t * Mathf.PI * 0.5f)) * TurnsIn;
            spots.Insert(0, new Spot { at = first.at + back * along + r.outward[0] * (into * aside), level = first.level, other = Mathf.Lerp(first.other, first.level, t) });
            spots.Add(new Spot { at = last.at + on * along + r.outward[^1] * (into * aside), level = last.level, other = Mathf.Lerp(last.other, last.level, t) });
        }
    }

    (float age, float upkeep) Kept(EarthRun r, Vector2 at) => r.of != null ? upkeep.At(r.of, at) : upkeep.Square(r.area, at);

    static List<float> Breaks(float length, bool turned)
    {
        var at = new List<float> { 0f };
        float from = turned && length > TurnsIn * 4f && CityFloors.On ? TurnsIn * 1.7f : 0f;
        if (from > 0f)
            for (int k = 1; k <= TurnsBy; k++) at.Add(from * k / TurnsBy);
        int middle = Mathf.Max(1, Mathf.RoundToInt((length - from * 2f) / Stretch));
        for (int k = 1; k <= middle; k++) at.Add(from + (length - from * 2f) * k / middle);
        if (from > 0f)
            for (int k = 1; k <= TurnsBy; k++) at.Add(length - from + from * k / TurnsBy);
        return at;
    }

    void Stood(List<Spot> run, EarthRun r)
    {
        var along = new float[run.Count];
        for (int i = 1; i < run.Count; i++) along[i] = along[i - 1] + (run[i].at - run[i - 1].at).magnitude;
        float length = along[run.Count - 1];
        var breaks = Breaks(length, !r.closed && !(r.street && !r.face));
        int count = breaks.Count - 1;
        Vector2 Chord(int k)
        {
            k = r.closed ? (k + count) % count : Mathf.Clamp(k, 0, count - 1);
            return (At(run, along, breaks[k + 1]).at - At(run, along, breaks[k]).at).normalized;
        }
        for (int k = 0; k < count; k++)
        {
            Spot a = At(run, along, breaks[k]), b = At(run, along, breaks[k + 1]);
            var chord = b.at - a.at;
            float wide = chord.magnitude;
            if (wide < 0.2f) continue;
            var heights = new List<float>();
            float highest = 0f;
            for (int j = 0; j <= 4; j++)
            {
                var m = At(run, along, Mathf.Lerp(breaks[k], breaks[k + 1], j / 4f));
                heights.Add(Mathf.Max(0.05f, Mathf.Abs(m.level - m.other)));
                highest = Mathf.Max(highest, heights[j]);
            }
            if (r.face && highest < HoldsLeast)
            {
                heldNothing++;
                continue;
            }
            var mid = (a.at + b.at) * 0.5f;
            var (age, keep) = Kept(r, mid);
            int seed = Mathf.FloorToInt(Seeded.Unit(SeedFrom, Mathf.RoundToInt(mid.x * 4f), Mathf.RoundToInt(mid.y * 4f)) * 1e6f);
            Set(a, b, chord / wide, wide, heights, highest, breaks[k], r.face, r.terrace == 0, r.street, r.name, new EarthworkWear(age, keep), seed, Chord(k - 1), Chord(k + 1));
        }
    }

    void Set(Spot a, Spot b, Vector2 dir, float wide, List<float> heights, float highest, float from, bool face, bool walked, bool street, string what, EarthworkWear wear, int seed, Vector2 before, Vector2 after)
    {
        Vector2 outward = new(dir.y, -dir.x), front = face ? -outward : outward;
        Spot left = face ? b : a;
        if (face) heights.Reverse();
        var ends = face ? Mitred(-after, -dir, -before, outward) : Mitred(before, dir, after, -outward);
        KitRecipe recipe;
        float y;
        Vector2 corner;
        if (face)
        {
            y = left.level;
            corner = left.at;
            recipe = EarthworkFace.Make(kit, looks, wide, heights, y, from, wear, seed, ends);
        }
        else
        {
            y = left.level + CityPaving.Above;
            corner = left.at + outward * EarthworkWall.WallThick;
            recipe = EarthworkWall.Make(kit, looks, wide, heights, (b.level - a.level) / wide, y, walked && highest > ParapetFrom, wear, seed, ends);
        }
        var turn = CityBlocks.Facing(front);
        blocks.kits.Add(new CityBlocks.Laid(recipe, new Vector3(corner.x, y, corner.y), turn, false));
        pieces.Add(new Piece { mid = (a.at + b.at) * 0.5f, front = front, length = wide, high = highest, y = y, foot = (a.level + b.level) * 0.5f - (face ? 0f : heights[2]), face = face, street = street, what = what });
    }

    static Vector2 Mitred(Vector2 before, Vector2 own, Vector2 after, Vector2 into)
    {
        float Half(Vector2 from, Vector2 to) => Mathf.Clamp(Mathf.Tan(0.5f * Mathf.Atan2(Vector2.Dot(to, into) * Vector2.Dot(from, own) - Vector2.Dot(from, into) * Vector2.Dot(to, own), Vector2.Dot(to, from))), -1f, 1f);
        return new Vector2(Half(before, own), -Half(own, after));
    }

    static Spot At(List<Spot> run, float[] along, float t)
    {
        int k = 1;
        while (k < run.Count - 1 && along[k] < t) k++;
        float u = Mathf.Clamp01((t - along[k - 1]) / Mathf.Max(1e-4f, along[k] - along[k - 1]));
        Spot a = run[k - 1], b = run[k];
        return new Spot { at = Vector2.Lerp(a.at, b.at, u), level = Mathf.Lerp(a.level, b.level, u), other = Mathf.Lerp(a.other, b.other, u) };
    }
}
