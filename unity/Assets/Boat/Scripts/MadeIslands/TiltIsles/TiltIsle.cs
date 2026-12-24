using System;
using System.Collections.Generic;
using UnityEngine;

// The tilted island (brief 441), a kind of the island maker's own, made from a seed: one block of old land whose layers all dip to the east, so that a meadow climbs from a beach for a mile and more and ends in the air, two hundred metres straight over the sea. The edge swings in and out with headlands, one stack has parted from it, blocks as big as houses lie at its foot, a fold with a stream runs away from it, and in a few places the sea and the wind have eaten in under the turf, where a crack runs through the grass. Rock is the solid of the walls, Ground what a height map can hold: the meadow as far as the solid hides the map's own steep faces, and the sea's bed. Metres from the island's middle, x east, z north, heights from the sea. A pure function of the seed; any thread.
public sealed partial class TiltIsle : ILayeredIsle, ILip
{
    public const float Deep = 34f, Edge = 12f, Dip = 0.09f, NoWall = 1e6f, SunkIn = 6f, ReliefMost = 13f, CrackBehind = 2.9f, CrackWide = 0.55f, CrackDeep = 1.3f, EatenIn = 4.4f, TurfThick = 1.1f, SpotClear = 75f;
    public static readonly Vector3 Turf = new(0.105f, 0.15f, 0.04f);

    public readonly int seed;
    public readonly float inside, high, longWay, shore, wide, crest, half, reach, peak, lipHigh, landingBearing, skew;
    public readonly Vector2 landing, lip, lipOut;
    public readonly StoneLayers layers;
    public readonly CutLine stream, way;
    readonly CutLine lipLine;
    public readonly Headland[] headlands;
    public readonly CutIsle.Stack[] stacks;
    public readonly FallenBlock[] blocks;
    public readonly Undercut[] undercuts;
    public readonly Color tint;

    readonly Vector2 noiseAt;
    readonly float spotAt;

    public readonly struct Headland
    {
        public readonly float at, wide, far;

        public Headland(float at, float wide, float far) => (this.at, this.wide, this.far) = (at, wide, far);
    }

    public readonly struct Undercut
    {
        public readonly float at, half;

        public Undercut(float at, float half) => (this.at, this.half) = (at, half);
    }

    float U(int k) => Seeded.Plan(seed, 4410 + k);

    public TiltIsle(int seed)
    {
        this.seed = seed;
        noiseAt = new Vector2(U(1) * 900f, U(2) * 900f);
        high = Mathf.Lerp(172f, 214f, U(3));
        longWay = Mathf.Lerp(1380f, 1720f, U(4));
        wide = Mathf.Lerp(430f, 730f, U(5));
        crest = (U(6) < 0.5f ? -1f : 1f) * Mathf.Lerp(0.05f, 0.55f, U(28)) * wide;
        skew = (U(29) - 0.5f) * 0.8f;
        shore = 0.47f * longWay;
        layers = new StoneLayers(Page(U(7)), seed, 220f);
        tint = Color.Lerp(new Color(0.355f, 0.31f, 0.235f), new Color(0.24f, 0.19f, 0.17f), U(8));
        headlands = HeadlandsAt();
        spotAt = FarthestOut(headlands[0]);
        float streamAt = crest * 0.5f + (crest > 0f ? -1f : 1f) * Mathf.Lerp(0.18f, 0.34f, U(10)) * wide, side = streamAt > crest ? -1f : 1f;
        var mouth = new Vector2(ShoreAt(streamAt + side * 30f) + 25f, streamAt + side * 30f);
        stream = CutLine.Rounded(3, new Vector2(West(streamAt) + 260f, streamAt - side * 40f), new Vector2(-0.18f * longWay, streamAt + side * 50f), new Vector2(0.08f * longWay, streamAt - side * 45f), new Vector2(0.28f * longWay, streamAt + side * 35f), mouth);
        float landAt = streamAt + side * 105f;
        landing = new Vector2(ShoreAt(landAt), landAt);
        reach = 0.5f * longWay + 300f;
        reach = Mathf.Max(reach, wide * 1.12f);
        half = Mathf.Ceil((reach + 170f) / 8f) * 8f;
        inside = ReliefMost + half * 2f / 640f * 1.25f + 2f;
        landingBearing = IslandShape.Bearing(landing);
        undercuts = UndercutsAt();
        stacks = StacksAt();
        float most = 0f;
        for (float x = -reach; x <= reach; x += 20f)
            for (float z = -reach; z <= reach; z += 20f)
                if (Off(new Vector2(x, z)) > 0f) most = Mathf.Max(most, TopAt(new Vector2(x, z)));
        peak = most;
        lipLine = new CutLine(LineOfTheLip());
        lip = LipAt(spotAt);
        lipOut = Outward(lip);
        lipHigh = TopAt(lip);
        way = CutLine.Rounded(3, landing, landing + new Vector2(-130f, -side * 10f), new Vector2(0.14f * longWay, Mathf.Lerp(landAt, spotAt, 0.12f)), new Vector2(-0.1f * longWay, Mathf.Lerp(landAt, spotAt, 0.6f)), lip - lipOut * 150f, lip - lipOut * 1.2f);
        blocks = BlocksAt();
    }

    static LayerPage Page(float share) => new()
    {
        name = "the tilt's flagstone and shale", rock = "sandstone", like = "the Cliffs of Moher, Vagar",
        thick = Mathf.Lerp(9f, 14f, share), uneven = 0.95f, dip = Dip, dipEast = -1f, dipNorth = 0f, swell = 0f,
        softLeast = 1.4f, softMost = 3.4f, softBack = 3.4f, softOneIn = 1.7f, runsOn = 0.8f, brow = 0f, turfToTheRim = true,
        breaks = LayerBreak.Buttresses, wide = 9f, standing = 1f, relief = 2.4f, stubs = 0f, proud = 2.3f,
        cleft = 1.4f, cleftDeep = 3f, geo = 4.2f, geoDeep = 6f,
        upright = 0.6f, ledge = 1.3f, climbs = 0f, nose = 2.6f, noseWide = 33f, gully = 0f, gullyWide = 0.13f, worn = 0f, notch = 1f,
        lineEvery = 0f, lineWide = 1f, lineDark = 0f, stripes = 0.3f, runs = 0.5f, threads = 0f, birds = 0.9f, plants = 0.4f,
        colour = new Vector3(0.27f, 0.225f, 0.17f), softColour = new Vector3(0.09f, 0.08f, 0.075f), own = 0.85f,
    };

    public float Lumps(float x, float y, float z, int salt) => PeakRock.Noise(x + noiseAt.x, y, z + noiseAt.y, 4410 + salt);

    public float Ground(Vector2 p) => Ground(p, inside);

    public float Ground(Vector2 p, float inside)
    {
        float top = Meadow(p), off = Off(p);
        if (off < inside + 40f)
        {
            float bed = BedAt(p, off);
            if (bed < top && Least(p, bed, top) < inside) top = bed;
        }
        return Mathf.Max(top, -Deep);
    }

    float Least(Vector2 p, float floor, float top)
    {
        float least = float.MaxValue;
        for (int k = 0; k <= 6; k++) least = Mathf.Min(least, Wall(p, Mathf.Lerp(Mathf.Min(floor, top) + 1f, top, k / 6f), top));
        return least;
    }

    float Set(Vector3 p, float depth)
    {
        p.y = Mathf.Max(p.y, 5f);
        var here = layers.At(p.x, p.y, p.z);
        return 0.85f * Smooth(0f, 9f, depth) * layers.StandsBack(here, layers.JointAt(here, p.x, p.z), p.x, p.y, p.z, 0f);
    }

    public float Rock(Vector3 p) => Rock(p, inside);

    public float Rock(Vector3 p, float inside)
    {
        var flat = new Vector2(p.x, p.z);
        float off = Off(flat), top = TopAt(flat), solid = top - p.y;
        if (solid > -SunkIn - 1f)
        {
            float bed = BedAt(flat, off);
            if (solid < SunkIn + 1f) solid -= SunkIn * Smooth(inside + 4f, inside + 16f, off < inside + 60f && bed < top ? Least(flat, bed, top) : NoWall);
            else solid -= SunkIn;
            if (off < 140f)
            {
                float wall = Wall(flat, p.y, top);
                if (wall > -4f && wall < ReliefMost + 4f) wall -= Set(p, top - p.y);
                solid = Mathf.Min(solid, Mathf.Max(wall, bed - p.y - SunkIn));
            }
        }
        else solid = Mathf.Max(solid, -40f);
        return Mathf.Max(solid, Mathf.Max(Standing(p), Fallen(p, off)));
    }

    public bool Bare(Vector2 p, float room)
    {
        float ground = Ground(p, inside);
        return Rock(new Vector3(p.x, ground + 1f, p.y)) > -room || Rock(new Vector3(p.x, ground + 4f, p.y)) > -room;
    }

    public float StandsOn(Vector2 p, float ground)
    {
        if (Off(p) is > 70f or < -90f) return ground;
        float from = Mathf.Max(ground, TopAt(p)) + 2.5f;
        for (float y = from; y > ground; y -= 0.5f)
        {
            if (Rock(new Vector3(p.x, y, p.y)) <= 0f) continue;
            float low = y, up = y + 0.5f;
            for (int k = 0; k < 6; k++)
            {
                float mid = 0.5f * (low + up);
                if (Rock(new Vector3(p.x, mid, p.y)) > 0f) low = mid;
                else up = mid;
            }
            return Mathf.Max(low, ground);
        }
        return ground;
    }

    float FarthestOut(Headland h)
    {
        float best = h.at, most = float.MaxValue;
        for (float z = h.at - 0.8f * h.wide; z <= h.at + 0.8f * h.wide; z += 2f)
        {
            float x = West(z) - skew * z;
            if (x < most) (best, most) = (z, x);
        }
        return best;
    }

    Vector2[] LineOfTheLip()
    {
        const float apart = 5f;
        int many = Mathf.CeilToInt(2.1f * wide / apart) + 1;
        var line = new Vector2[many];
        for (int k = 0; k < many; k++)
        {
            float z = -1.05f * wide + apart * k;
            line[k] = Mathf.Abs(z) < 0.85f * wide ? LipAt(z) : new Vector2(West(z), z);
        }
        return line;
    }

    public Vector2 LipAt(float z)
    {
        float from = West(z) - 30f;
        for (float x = from; x < from + 70f; x += 0.25f)
            if (Rock(new Vector3(x, TopAt(new Vector2(x, z)) - 0.5f, z)) > 0f) return new Vector2(x, z);
        return new Vector2(West(z), z);
    }

    float ILayeredIsle.Half => half;
    float ILayeredIsle.Highest => peak;
    CliffLook ILayeredIsle.Look => CliffLook.Banded(tint, Turf);

    public float Tone(Vector3 p)
    {
        float level = LevelAt(p.x, p.y) + 1.2f * Lumps(p.x / 60f, 0f, p.z / 60f, 40);
        return Mathf.Clamp01(0.2f + 0.9f * StoneLayers.Bands(level, seed) - 0.4f * SoftBand(p.x, p.y));
    }

    float ILayeredIsle.Soil(Vector3 p) => CrackAt(new Vector2(p.x, p.z)) > 0.35f ? 0f : p.y < 24f && Fallen(p, 0f) > -1f ? 0.1f : 0.9f + 0.25f * Lumps(p.x / 7f, 0f, p.z / 7f, 42);

    float ILayeredIsle.Shaded(Vector3 p) => 0.95f * SoftBand(p.x, p.y) * Mathf.Clamp01(0.75f + 0.5f * Lumps(p.x / 30f, p.y / 60f, p.z / 30f, 43));

    bool ILayeredIsle.Walled(Vector2 p, float ground, float top)
    {
        if (Off(p) > -10f && ground < top - 3f || Array.Exists(stacks, o => (o.at - p).magnitude < o.round * 1.6f + 6f)) return true;
        return Array.Exists(blocks, o => Mathf.Abs(o.at.x - p.x) + Mathf.Abs(o.at.z - p.y) < o.reach);
    }

    bool ILayeredIsle.Fine(Vector3 middle, float round)
    {
        var p = new Vector2(middle.x, middle.z);
        return p.x < -0.1f * longWay && Mathf.Abs(Off(p)) < round + 14f && Mathf.Abs(middle.y - TopAt(p)) < round + 10f && (round > 20f || Mathf.Abs(p.y - lip.y) < 45f + round || Array.Exists(undercuts, o => Mathf.Abs(o.at - p.y) < o.half + round));
    }

    bool ILayeredIsle.Finer(Vector2 middle, float round) => false;
}
