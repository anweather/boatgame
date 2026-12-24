using System;
using UnityEngine;

// A ring of rock with one gap (brief 440), a kind of the island maker's own, made from a seed and the side the storms come from: the rim of a drowned crater, dark lava in layers with red ash between, high and toothed toward the storms and low on the far side; one gap goes through it, some two ships' beams wide, bent once, with a rock under the water of its mouth; within, a round lagoon with a black beach, green slopes under the inner walls and a small hill in its middle; by the landing a low cliff hangs over a dry floor, and a path climbs to a notch in the low rim, from where one sees both seas. Rock is the solid, Ground what a height map holds of it: every floor, and a core inside the rock wherever that hides it. Metres from the island's middle, x east, z north, heights from the sea. A pure function of its two numbers; any thread.
public sealed partial class RingIsle
{
    public const float Deep = 34f, Edge = 12f, Dip = 0.09f, ReliefMost = 12f, SunkIn = 6f, ChannelDeep = 13f, GapHalf = 8.2f, MouthHalf = 21f, Gate = 105f, WayHalf = 3.6f, Talus = 0.72f, SeaFalls = 0.2f, BeachRises = 0.1f, LagoonDeep = 17f, UnderTheWallDeep = 27f, FallsAwayBy = 0.36f;
    public const int Bearings = 1440;

    public readonly int seed;
    public readonly float stormFrom, side, gapBearing, landingBearing, colBearing, colHigh, lagoon, half, reach, inside, peak;
    public readonly Vector2 landing, mouth, within, col, hill, berth, wrongBerth;
    public readonly float hillHigh;
    public readonly Vector3 reef;
    public readonly CutLine gap, way;
    public readonly StoneLayers layers;
    public readonly Color tint;
    public readonly RingShelter shelter;

    readonly Vector2 noiseAt;
    readonly float[] rim = new float[Bearings + 1], broad = new float[Bearings + 1], shore = new float[Bearings + 1], edge = new float[Bearings + 1];

    float U(int k) => Seeded.Plan(seed, 4400 + k);

    public RingIsle(int seed, float stormFrom)
    {
        this.seed = seed;
        this.stormFrom = Mathf.Repeat(stormFrom, 360f);
        noiseAt = new Vector2(U(1) * 900f, U(2) * 900f);
        side = U(3) < 0.5f ? -1f : 1f;
        gapBearing = Mathf.Repeat(this.stormFrom + side * Mathf.Lerp(98f, 122f, U(4)), 360f);
        landingBearing = Mathf.Repeat(this.stormFrom + 180f + side * Mathf.Lerp(-4f, 14f, U(5)), 360f);
        colBearing = landingBearing + side * Mathf.Lerp(9f, 15f, U(6));
        colHigh = Mathf.Lerp(58f, 72f, U(7));
        lagoon = Mathf.Lerp(420f, 475f, U(8));
        tint = Color.Lerp(new Color(0.175f, 0.128f, 0.105f), new Color(0.225f, 0.128f, 0.088f), U(9));
        LayTheRim();
        Broaden();
        float far = 0f, high = 0f;
        for (int k = 0; k < Bearings; k++) (far, high) = (Mathf.Max(far, shore[k]), Mathf.Max(high, rim[k]));
        reach = far + 20f;
        peak = high + 6f;
        half = Mathf.Ceil((reach + 170f) / 8f) * 8f;
        inside = ReliefMost + half * 2f / 640f * 1.25f + 2f;
        layers = new StoneLayers(Page(U(10)), seed, 90f);

        Vector2 Turned(float by, float off) => IslandShape.Compass(gapBearing + by) * off;
        float s = ShoreAt(gapBearing), l = EdgeAt(gapBearing), through = s - l;
        float bend = side * Mathf.Lerp(12f, 15f, U(11));
        gap = CutLine.Rounded(3, Turned(-0.12f * bend, s + 90f), Turned(0f, s - 0.12f * through), Turned(0.1f * bend, s - 0.34f * through), Turned(0.95f * bend, l + 0.4f * through), Turned(1.05f * bend, l + 0.16f * through), Turned(0.9f * bend, l - 70f));
        mouth = gap.First;
        within = gap.Last;
        reef = On(gap.Along(MouthAt + 24f), -1.5f);

        landing = LandingAt();
        berth = IslandShape.Compass(landingBearing) * (EdgeAt(landingBearing) - 78f);
        wrongBerth = IslandShape.Compass(this.stormFrom) * (EdgeAt(this.stormFrom) - 78f);
        shelter = new RingShelter(this, landingBearing - side * Mathf.Lerp(5f, 7f, U(12)));
        float c = CrestAt(colBearing), from = EdgeAt(landingBearing) + 16f;
        Vector2 At(float t, float turned) => IslandShape.Compass(Mathf.LerpAngle(landingBearing, colBearing, t) + turned) * Mathf.Lerp(from, c, t);
        way = CutLine.Rounded(2, At(0f, 0f), At(0.25f, side * 3f), At(0.5f, side * -2.5f), At(0.75f, side * 2f), At(0.93f, 0f), IslandShape.Compass(colBearing) * (c + 9f));
        col = IslandShape.Compass(colBearing) * c;
        hill = IslandShape.Compass(U(13) * 360f) * Mathf.Lerp(10f, 55f, U(14));
        hillHigh = Mathf.Lerp(32f, 48f, U(15));
    }

    static LayerPage Page(float share)
    {
        var p = LayerPage.BasaltFlows;
        return new()
        {
            name = "the crater's lava and ash", rock = "basalt", like = "Skaros and the caldera wall of Santorini",
            thick = Mathf.Lerp(9f, 13f, share), uneven = 0.95f, dip = Dip, dipEast = -1f, dipNorth = 0f, swell = 0f,
            softLeast = 0.9f, softMost = 2.6f, softBack = 2.2f, softOneIn = 1.8f, runsOn = 0.6f,
            breaks = LayerBreak.Columns, wide = 2.6f, standing = 0.6f, relief = 1.1f, stubs = 0f,
            upright = p.upright, ledge = 1.7f, climbs = 0f, nose = 3f, noseWide = 27f, gully = 2.6f, gullyWide = 0.15f, worn = 1.2f, notch = 0.8f,
            stripes = p.stripes, runs = p.runs, threads = 0f, birds = 0f, plants = 1f, colour = p.colour, softColour = p.softColour, own = p.own,
        };
    }

    static Vector3 On(Vector2 p, float y) => new(p.x, y, p.y);

    public const float MouthAt = 80f;

    public float Lumps(float x, float y, float z, int salt) => PeakRock.Noise(x + noiseAt.x, y, z + noiseAt.y, 4400 + salt);

    static float Smooth(float a, float b, float x)
    {
        float t = Mathf.Clamp01((x - a) / (b - a));
        return t * t * (3f - 2f * t);
    }

    static float Read(float[] by, float bearing)
    {
        float k = Mathf.Repeat(bearing, 360f) * (Bearings / 360f);
        int i = Mathf.Min((int)k, Bearings - 1);
        return Mathf.Lerp(by[i], by[i + 1], k - i);
    }

    public float RimAt(float bearing) => Read(rim, bearing);
    public float ShoreAt(float bearing) => Read(shore, bearing);
    public float EdgeAt(float bearing) => Read(edge, bearing);
    public float CrestAt(float bearing) => ShoreAt(bearing) - Falls * RimAt(bearing);

    public const float Falls = 0.68f, Leans = 0.27f, TalusShare = 0.52f;

    void LayTheRim()
    {
        int many = 17 + (int)(U(20) * 7f);
        var teeth = new (float at, float wide, float high, float lean)[many];
        float at = U(21) * 360f;
        for (int k = 0; k < many; k++)
        {
            at += 360f / many * Mathf.Lerp(0.45f, 1.55f, U(30 + k));
            teeth[k] = (at, Mathf.Lerp(5.6f, 14f, U(50 + k) * U(50 + k)), Mathf.Lerp(0.2f, 1f, U(70 + k)), Mathf.Lerp(0.22f, 0.78f, U(90 + k)));
        }
        float low = Mathf.Lerp(84f, 104f, U(22)), top = Mathf.Lerp(160f, 185f, U(23)), blade = Mathf.Lerp(170f, 215f, U(24)), round = Mathf.Lerp(850f, 910f, U(25)), long_ = U(26) * 180f;
        for (int k = 0; k <= Bearings; k++)
        {
            float b = 360f * (k % Bearings) / Bearings, storm = Mathf.Pow(0.5f + 0.5f * Mathf.Cos((b - stormFrom) * Mathf.Deg2Rad), 0.8f);
            var w = IslandShape.Compass(b);
            float most = 0f, sum = 0f;
            foreach (var t in teeth)
            {
                float off = Mathf.DeltaAngle(t.at, b), x = off < 0f ? -off / (2f * t.wide * t.lean) : off / (2f * t.wide * (1f - t.lean));
                if (x >= 1f) continue;
                float h = t.high * Mathf.Pow(1f - x, Mathf.Lerp(0.6f, 1.25f, Mathf.Repeat(7.3f * t.high + 3.1f * t.wide, 1f))) * (1f + 0.2f * Lumps(w.x * 31f, 9f, w.y * 31f, 25) * Mathf.Clamp01(3f * x));
                most = Mathf.Max(most, h);
                sum += h;
            }
            float h0 = Mathf.Lerp(low, top, storm) * (1f + 0.13f * Lumps(w.x * 2.6f, 1f, w.y * 2.6f, 1)) + blade * Mathf.Lerp(0.2f, 1f, storm) * (most + 0.15f * (sum - most)) + (7f + 12f * storm) * Lumps(w.x * 22f, 2f, w.y * 22f, 2) + (3f + 9f * storm) * Lumps(w.x * 49f, 2f, w.y * 49f, 26);
            float gate = Mathf.DeltaAngle(gapBearing + side * 5f, b) / 13f;
            h0 = Mathf.Max(h0, 176f * Mathf.Exp(-gate * gate) + 10f * Lumps(w.x * 13f, 3f, w.y * 13f, 3));
            float notch = Mathf.DeltaAngle(colBearing, b) / 5.5f;
            rim[k] = Mathf.Lerp(h0, Mathf.Min(h0, colHigh), Mathf.Exp(-notch * notch * notch * notch));
            shore[k] = round * (1f + 0.045f * Mathf.Cos(2f * (b - long_) * Mathf.Deg2Rad)) + 70f * Lumps(w.x * 2.1f, 4f, w.y * 2.1f, 4) + 38f * Lumps(w.x * 6f, 5f, w.y * 6f, 5) + 14f * Lumps(w.x * 17f, 6f, w.y * 17f, 6);
            edge[k] = lagoon + 26f * Lumps(w.x * 1.8f, 7f, w.y * 1.8f, 7) + 9f * Lumps(w.x * 7f, 8f, w.y * 7f, 8);
        }
    }

    void Broaden()
    {
        const int least = 14, over = 26;
        var low = new float[Bearings];
        static int Round(int k) => (k % Bearings + Bearings) % Bearings;
        for (int k = 0; k < Bearings; k++)
        {
            low[k] = float.MaxValue;
            for (int j = -least; j <= least; j++) low[k] = Mathf.Min(low[k], rim[Round(k + j)]);
        }
        for (int k = 0; k <= Bearings; k++)
        {
            float sum = 0f;
            for (int j = -over; j <= over; j++) sum += low[Round(k + j)];
            broad[k] = 1.12f * sum / (2 * over + 1);
        }
    }

    Vector2 LandingAt()
    {
        var w = IslandShape.Compass(landingBearing);
        for (float r = EdgeAt(landingBearing) - 12f; r < lagoon + 80f; r += 0.5f)
            if (LagoonGround(w * r, r, landingBearing) > 0.7f) return w * r;
        return w * lagoon;
    }

    public float LevelAt(float x, float y) => y + Dip * x;

    public float TopAt(Vector2 p) => RimAt(IslandShape.Bearing(p));

    public float Off(Vector2 p) => ShoreAt(IslandShape.Bearing(p)) - p.magnitude;

    public bool Lagoon(Vector2 p) => p.magnitude < EdgeAt(IslandShape.Bearing(p));
}
