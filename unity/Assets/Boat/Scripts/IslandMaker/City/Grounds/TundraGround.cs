using System;
using System.Collections.Generic;
using UnityEngine;

// The tundra ground (C143's biome test grounds, the user 2026-12-08 "Grounds overnight"): a low arctic plain 400 m square, no seed, its scale in the near ground. Ice wedges crack it into polygons 10 to 30 m across, younger cracks meeting older ones at a T, low-centred and wet with rims where the ground is wet, high-centred with deep troughs where it drains; thaw ponds of differing sizes, long across the wind, their shores scalloped bay by bay, eat into the troughs; a drained thaw basin holds a pingo, a steep cone in patches of heath and lichen with a cracked and breached crater on its summit, and an old pingo has collapsed to a ring round a pond; a beaded stream drains the great pond along its troughs into a braided meltwater stream whose channels split and join round gravel bars standing over the water, cut a metre or two below the plain with a gravel terrace on its north-west side where the quarter stands; late snow lies in the lee of every rise and in the deepest troughs. Every number is chosen by hand and every unevenness is a fixed hash of the place, never a seed. Metres, x east and z north from its south-west corner; past its edges the ground goes on.
public enum TundraCover { Moss, Lichen, Sedge, Shingle, Sand, Earth, Mud, Snow, Water }

public enum TundraZone { Tundra, Floor, Bank, Terrace }

public readonly struct TundraPond
{
    public readonly Vector2 at;
    public readonly float along, across, depth;
    public readonly int salt;

    public TundraPond(Vector2 at, float along, float across, float depth, int salt)
    {
        this.at = at;
        this.along = along;
        this.across = across;
        this.depth = depth;
        this.salt = salt;
    }
}

public struct TundraPlace
{
    public float ground, water, snow, s, u, edge, terrace, lowness, trough, centre, inner, boil, pingo, basin, shore, slump, bead;
    public TundraZone zone;
    public bool pooled;
}

public readonly struct TundraLook
{
    public readonly float water, shingle, sand, earth, mud, snow, sedge, lichen;

    public TundraLook(float water, float shingle, float sand, float earth, float mud, float snow, float sedge, float lichen)
    {
        this.water = water;
        this.shingle = shingle;
        this.sand = sand;
        this.earth = earth;
        this.mud = mud;
        this.snow = snow;
        this.sedge = sedge;
        this.lichen = lichen;
    }

    public float Moss => Mathf.Max(0f, 1f - water - shingle - sand - earth - mud - snow - sedge - lichen);

    public TundraCover Most
    {
        get
        {
            var most = TundraCover.Moss;
            float w = Moss;
            if (lichen > w) { most = TundraCover.Lichen; w = lichen; }
            if (sedge > w) { most = TundraCover.Sedge; w = sedge; }
            if (shingle > w) { most = TundraCover.Shingle; w = shingle; }
            if (sand > w) { most = TundraCover.Sand; w = sand; }
            if (earth > w) { most = TundraCover.Earth; w = earth; }
            if (mud > w) { most = TundraCover.Mud; w = mud; }
            if (snow > w) { most = TundraCover.Snow; w = snow; }
            if (water > w) most = TundraCover.Water;
            return most;
        }
    }
}

public static class TundraGround
{
    public const float Size = 400f, StreamLow = 1f, Fall = 0.003f, BarTop = 0.25f, WaterOver = 0.02f;
    public const float PolygonCell = 21f, Walkable = 0.8f, SiteWanted = 24f;
    public static readonly Vector2 WindTo = new Vector2(-0.92f, -0.38f).normalized;
    public static readonly Vector2 Lengthwise = new Vector2(-0.38f, 0.92f).normalized;

    public static readonly Vector2[] Stream =
    {
        new(-400f, -40f), new(-150f, 45f), new(0f, 95f), new(70f, 116f), new(150f, 146f), new(225f, 181f), new(300f, 226f),
        new(360f, 252f), new(400f, 266f), new(520f, 300f), new(800f, 340f),
    };

    public static readonly (float from, float to, float wide) TerraceStretch = (70f, 265f, 42f);

    public static readonly (float at, float reach, float bite) Slump = (345f, 13f, 13f);

    public static readonly TundraPond[] Ponds =
    {
        new(new Vector2(262f, 346f), 52f, 30f, 2.6f, 801),
        new(new Vector2(52f, 214f), 27f, 17f, 1.8f, 811),
        new(new Vector2(188f, 58f), 33f, 19f, 2f, 821),
        new(new Vector2(352f, 132f), 13f, 8.5f, 1.3f, 831),
        new(new Vector2(36f, 362f), 10f, 6.5f, 1.1f, 841),
        new(new Vector2(108f, 26f), 17f, 10f, 1.4f, 851),
        new(new Vector2(172f, 262f), 11f, 7f, 0.9f, 861),
        new(new Vector2(62f, 318f), 6f, 4.2f, 0.8f, 871),
        new(new Vector2(392f, 46f), 22f, 13f, 1.6f, 881),
    };

    public static readonly (Vector2 at, float along, float across, float drop) Basin = (new Vector2(118f, 300f), 92f, 66f, 0.9f);

    public static readonly (Vector2 at, float reach, float rise) Pingo = (new Vector2(122f, 306f), 31f, 13f);

    public static readonly (Vector2 at, float reach, float rise, float depth) OldPingo = (new Vector2(300f, 92f), 25f, 2.4f, 1.6f);

    public static readonly Vector2[] Beads =
    {
        new(276f, 302f), new(270f, 290f), new(279f, 276f), new(271f, 262f), new(276f, 250f), new(272f, 236f), new(270f, 222f),
    };

    public static readonly Vector2 Site = new(166f, 196f);
    public const float SiteHalf = 13f;

    const int StreamSteps = 16;
    const float Cell = 16f, CellsFrom = -500f, StreamReach = 110f;
    const int Cells = 90;

    static readonly Vector2[] streamLine = Curve(Stream, StreamSteps);
    static readonly float[] streamAlong = AlongOf(streamLine);
    static readonly float streamZero = streamAlong[2 * StreamSteps];
    static readonly int[][] streamCells = CellsOf(streamLine);
    static readonly float[] pondLevels = PondLevels();
    static readonly float oldPingoLevel = Regional(OldPingo.at.x, OldPingo.at.y) - 0.25f;
    static readonly float[] beadLevels = BeadLevels();

    public static Vector2[] StreamLine => streamLine;
    public static float PondLevel(int i) => pondLevels[i];
    public static float OldPingoLevel => oldPingoLevel;
    public static float BeadLevel(int i) => beadLevels[i];

    public static float Height(float x, float z)
    {
        var p = Place(x, z);
        return p.ground + SnowOn(x, z, p);
    }

    public static float Ground(float x, float z) => Place(x, z).ground;

    public static float Water(float x, float z)
    {
        var p = Place(x, z);
        return p.water > p.ground ? p.water : float.NegativeInfinity;
    }

    public static float Floor(float s) => StreamLow + Fall * (s - streamZero);

    public static float HalfAt(float s) => 24f + 6f * Mathf.Sin(s / 71f + 0.4f) + 3.5f * Mathf.Sin(s / 29f + 1.9f);

    public static float TerraceWide(float s)
    {
        var (from, to, wide) = TerraceStretch;
        s -= streamZero;
        float ramp = Ease(Mathf.Clamp01((s - from) / 70f)) * Ease(Mathf.Clamp01((to - s) / 90f));
        return ramp * (wide + 7f * TestGround.Noise(s / 37f, 0.5f, 901) + 3f * TestGround.Noise(s / 11f, 0.5f, 902));
    }

    public static float Regional(float x, float z)
    {
        float r = 3.1f + 0.0032f * (0.82f * x + 0.57f * z - 54f) + 0.45f * TestGround.Noise(x / 130f, z / 130f, 701) + 0.2f * TestGround.Noise(x / 50f, z / 50f, 702);
        return r - Basin.drop * (1f - Ease(Mathf.Clamp01((BasinRadius(x, z) - 0.82f) / 0.3f)));
    }

    public static float BasinRadius(float x, float z)
    {
        float rr = Elliptic(x, z, Basin.at, Basin.along, Basin.across);
        return rr * (1f + 0.1f * TestGround.Noise(x / 40f, z / 40f, 711) + 0.04f * TestGround.Noise(x / 9f, z / 9f, 712));
    }

    public static float SnowOn(float x, float z) => SnowOn(x, z, Place(x, z));

    static float SnowOn(float x, float z, TundraPlace p)
    {
        if (p.water > p.ground - 0.05f || p.zone == TundraZone.Floor) return 0f;
        return SnowDepth(x, z, p);
    }

    public static float SnowDepth(float x, float z, TundraPlace p)
    {
        float lee = 0f;
        foreach (float k in Upwind)
        {
            float up = Ground(x - WindTo.x * k, z - WindTo.y * k);
            lee = Mathf.Max(lee, up - p.ground - 0.09f * k);
        }
        float lying = 0.22f + 0.4f * TestGround.Patch(x, z, 45f, 721) + 0.12f * TestGround.Noise(x / 4f, z / 4f, 722);
        float drift = Mathf.Min(1.2f, 0.5f * lee) * Mathf.Clamp01((PingoR(x, z) - 0.78f) / 0.12f) * (1f - 0.6f * Mathf.Clamp01((PingoR(x, z) - 1.05f) / 0.25f) * TestGround.Patch(x, z, 14f, 726)) * (PingoR(x, z) < 1.6f ? 0.35f + 0.65f * TestGround.Patch(x, z, 12f, 727) : 1f) - lying;
        float lumps = Ease(Mathf.Clamp01((TestGround.Noise(x / 4.5f, z / 4.5f, 725) - 0.15f) / 0.3f));
        float troughs = p.trough * (1f - p.lowness) * 0.75f * lumps * Mathf.Clamp01(lee / 0.6f) * TestGround.Patch(x, z, 70f, 724) - 0.3f;
        return Mathf.Max(0f, Mathf.Max(drift, troughs));
    }

    static readonly float[] Upwind = { 2.5f, 5f, 9f, 14f };

    public static TundraPlace Place(float x, float z)
    {
        var p = new TundraPlace { water = float.NegativeInfinity, zone = TundraZone.Tundra };
        float regional = Regional(x, z);
        p.basin = 1f - Ease(Mathf.Clamp01((BasinRadius(x, z) - 0.82f) / 0.3f));
        var river = StreamAt(x, z);
        p.s = river.s;
        p.u = river.u;
        p.edge = river.from < StreamReach ? HalfAt(river.s) + 2f * TestGround.Noise(river.s / 13f, river.u > 0f ? 1f : 3f, 903) + 0.8f * TestGround.Noise(river.s / 4f, river.u > 0f ? 5f : 7f, 904) : 1e6f;
        float wide = river.u > 0f ? TerraceWide(river.s) : 0f;
        float bankOut = p.edge + 2.6f + 1.2f * TestGround.Noise(river.s / 8f, 1f, 905);
        p.terrace = wide > 0.5f && river.u > 0f && Mathf.Abs(river.u) > bankOut && Mathf.Abs(river.u) < bankOut + wide ? Ease(Mathf.Clamp01((wide - 0.5f) / 6f)) : 0f;
        p.pingo = PingoAt(x, z);
        float fade = (1f - 0.55f * p.basin) * (1f - p.pingo) * (1f - 0.7f * p.terrace);
        p.lowness = Mathf.Clamp01(0.15f + 1.1f * TestGround.Patch(x, z, 85f, 731) + 0.6f * p.basin - 0.5f * Mathf.Clamp01(1f - (Mathf.Abs(river.u) - bankOut) / 30f) * (river.from < StreamReach ? 1f : 0f));
        float relief = Polygons(x, z, p.lowness, out p.trough, out p.centre, out int cell, out Vector2 seed, out p.inner, out float sharp);
        relief *= fade;
        p.trough *= fade;
        float dry = (1f - p.lowness) * (1f - p.basin) + p.terrace;
        p.boil = Boil(x, z, Mathf.Clamp01(dry), out float boilRise) * (1f - p.pingo);
        float moist = Mathf.Clamp01(p.lowness * 0.6f + 0.4f * TestGround.Patch(x, z, 30f, 741)) * (1f - p.terrace) * (1f - p.pingo) * (1f - p.boil);
        float hummocks = moist * (0.3f + 0.7f * p.centre) * (0.1f * Ease(Mathf.Clamp01((TestGround.Noise(x / 0.95f + 0.4f * TestGround.Noise(x / 3f, z / 3f, 751), z / 0.95f, 752) + 0.15f) / 0.75f)) + 0.035f * TestGround.Noise(x / 0.45f, z / 0.45f, 753));
        float tundra = regional + relief + hummocks + boilRise * fade + PingoRise(x, z) + OldPingoRise(x, z);
        float wetPatch = TestGround.Noise(x / 24f, z / 24f, 762) + 0.5f * TestGround.Noise(x / 9f, z / 9f, 763);
        float poolDepth = sharp * fade * p.lowness;
        float pingoR = PingoR(x, z);
        p.pooled = p.lowness > 0.45f && pingoR > 1.1f && p.terrace < 0.05f && wetPatch > -0.3f && poolDepth > 0.1f && p.inner > 1.2f;
        float pool = regional - 0.1f * poolDepth - 0.6f * Mathf.Max(0f, 0.6f - poolDepth) - 0.08f * Mathf.Max(0f, 4.5f - p.inner) - 0.5f * Mathf.Max(0f, 0.3f - wetPatch) - 0.6f * Mathf.Max(0f, 0.8f - p.lowness) - Mathf.Max(0f, 1.6f - pingoR) - 2f * p.basin * (1f - p.basin);
        float nearestPond = float.MaxValue;

        for (int i = 0; i < Ponds.Length; i++)
        {
            var pond = Ponds[i];
            float rr = PondRadius(x, z, pond, p.trough);
            nearestPond = Mathf.Min(nearestPond, rr);
            if (rr > 1.6f) continue;
            float level = pondLevels[i];
            float deep = Ease(Mathf.Clamp01((0.8f - rr) / 0.55f));
            float bed = level - 0.3f - (pond.depth - 0.3f) * deep + 0.45f * relief * (1f - deep);
            float bank = 2.2f + 1.6f * (0.5f + 0.5f * TestGround.Noise(x / 11f, z / 11f, pond.salt + 5));
            float t = (rr - 1f) * pond.across / bank;
            float shaped = rr < 1f ? bed : Mathf.Lerp(level - 0.3f + 0.45f * relief, tundra, Ease(Mathf.Clamp01(t)));
            if (shaped < tundra) tundra = shaped;
            float outside = (rr - 1f) * pond.across;
            if (rr >= 1f && outside < 5f) tundra = Mathf.Max(tundra, level + 0.04f - 0.25f * Mathf.Max(0f, outside - 2f));
            p.shore = Mathf.Max(p.shore, 1f - Mathf.Clamp01(Mathf.Abs(rr - 1f) * pond.across / 4f));
            if (rr < 1f) p.water = Mathf.Max(p.water, level);
        }

        float ring = OldPingoRing(x, z);
        pool -= Mathf.Max(0f, 1.9f - nearestPond) + Mathf.Max(0f, 1.8f - ring);
        if (ring < 0.8f)
        {
            float bowl = oldPingoLevel - OldPingo.depth * (1f - Ease(Mathf.Clamp01(ring / 0.72f))) + 0.15f;
            tundra = Mathf.Min(tundra, Mathf.Lerp(bowl, tundra, Ease(Mathf.Clamp01((ring - 0.62f) / 0.18f))));
            p.water = Mathf.Max(p.water, oldPingoLevel);
            p.shore = Mathf.Max(p.shore, 1f - Mathf.Clamp01(Mathf.Abs(ring - 0.66f) * OldPingo.reach / 3f));
        }

        float beadWater = BeadsAt(x, z, ref tundra, out p.bead);
        if (beadWater > float.NegativeInfinity) p.water = Mathf.Max(p.water, beadWater);
        pool -= 1.5f * p.bead;
        if (river.from < StreamReach) pool -= 0.06f * Mathf.Max(0f, 25f - (Mathf.Abs(river.u) - bankOut - (river.u > 0f ? wide + 4.5f : Slump.bite)));
        if (p.pooled) p.water = Mathf.Max(p.water, pool);

        p.ground = tundra;
        if (river.from < StreamReach) Valley(x, z, river, wide, bankOut, relief, boilRise, ref p);
        return p;
    }

    static void Valley(float x, float z, (float from, float s, float u) river, float wide, float bankOut, float relief, float boilRise, ref TundraPlace p)
    {
        float a = Mathf.Abs(river.u), s = river.s, floorLevel = Floor(s);
        float tundra = p.ground;
        float floorHere = FloorAt(x, z, s, river.u, p.edge);
        float edgeFloor = floorLevel + BarTop + 0.15f;
        if (a < p.edge)
        {
            p.zone = TundraZone.Floor;
            p.ground = floorHere;
            p.water = floorLevel + WaterOver;
            p.trough = 0f;
            p.boil = 0f;
            p.pooled = false;
            return;
        }
        if (river.u > 0f)
        {
            float terraceLevel = Mathf.Min(floorLevel + 0.95f + 0.012f * (a - bankOut) + 0.06f * TestGround.Noise(x / 9f, z / 9f, 911) + 0.3f * relief + 0.5f * boilRise, tundra - 0.25f);
            float upperOut = bankOut + wide;
            float scarp = 3.2f + 1.3f * TestGround.Noise(s / 10f, 2f, 912);
            float h;
            if (a < bankOut) h = Mathf.Lerp(edgeFloor, terraceLevel, Bank((a - p.edge) / (bankOut - p.edge)));
            else if (a < upperOut) h = terraceLevel;
            else if (a < upperOut + scarp) h = Mathf.Lerp(terraceLevel, tundra, Bank((a - upperOut) / scarp));
            else h = tundra;
            if (a < upperOut + scarp)
            {
                p.zone = a < bankOut || a >= upperOut ? TundraZone.Bank : TundraZone.Terrace;
                p.ground = Mathf.Min(h, tundra);
                p.pooled = false;
                p.water = p.bead > 0f ? Mathf.Min(p.water, p.ground + 0.06f) : float.NegativeInfinity;
                if (a < bankOut) p.water = Mathf.Max(p.water, floorLevel + WaterOver);
            }
            return;
        }
        float slumpAt = Slump.at + streamZero;
        float bite = Slump.bite * Mathf.Exp(-Sq((s - slumpAt) / Slump.reach)) * Mathf.Clamp01(1f + 0.3f * TestGround.Noise(x / 5f, z / 5f, 921));
        float headOut = bankOut + bite;
        float slumpEnd = Mathf.Lerp(edgeFloor, tundra - 1.1f, Ease(Mathf.Clamp01(bite / Slump.bite)));
        float g;
        if (a < p.edge + 0.01f + bite && bite > 0.5f)
        {
            float t = (a - p.edge) / Mathf.Max(0.5f, bite);
            g = Mathf.Lerp(edgeFloor, slumpEnd, t) + 0.25f * TestGround.Noise(x / 3f, z / 3f, 922) * t;
            p.slump = Ease(Mathf.Clamp01(bite / 3f));
        }
        else if (a < headOut) g = Mathf.Lerp(bite > 0.5f ? slumpEnd : edgeFloor, tundra, Bank((a - p.edge - bite) / (bankOut - p.edge)));
        else g = tundra;
        if (a < headOut)
        {
            p.zone = TundraZone.Bank;
            p.ground = Mathf.Min(g, tundra);
            p.pooled = false;
            p.water = p.bead > 0f ? Mathf.Min(p.water, p.ground + 0.06f) : float.NegativeInfinity;
            if (a < p.edge + 1.5f) p.water = Mathf.Max(p.water, floorLevel + WaterOver);
        }
    }

    public static float FloorAt(float x, float z, float s, float u, float edge)
    {
        float water = Floor(s) + WaterOver;
        float inside = BarAt(s, u, out float top);
        float rough = 0.035f * TestGround.Noise(x / 0.9f, z / 0.9f, 933) + 0.03f * TestGround.Noise(s / 2.5f, u / 1.1f, 934);
        float g;
        if (inside > 0f)
        {
            float ramp = 1.2f + 1.6f * (0.5f + 0.5f * TestGround.Noise(s / 11f, u / 5f, 935));
            g = water + top * Bank(inside / ramp) + 0.07f * TestGround.Noise(s / 9f, u / 4f, 931) * Ease(Mathf.Clamp01(inside / ramp));
        }
        else
        {
            float deepest = 0.45f + 0.35f * (0.5f + 0.5f * TestGround.Noise(s / 50f, 1f, 936));
            g = water - Mathf.Min(deepest, 0.06f + 0.22f * -inside);
        }
        float beyond = Mathf.Abs(u) - edge * (0.8f + 0.06f * TestGround.Noise(s / 17f, u > 0f ? 1f : 2f, 937));
        if (beyond > -1.5f) g = Mathf.Max(g, water + (0.22f + 0.2f * Ease(Mathf.Clamp01(beyond / (0.2f * edge)))) * Bank((beyond + 1.5f) / 2.5f));
        for (int k = 0; k < Channels.Length; k++)
        {
            var (wave, wave2, phase, wideAt, deepAt) = Channels[k];
            float centre = HalfAt(s) * (0.62f * Mathf.Sin(s / wave + phase) + 0.18f * Mathf.Sin(s / wave2 + 2f * phase)) + 0.8f * TestGround.Noise(s / 13f, k + 0.25f, 945);
            float live = k == 0 ? 1f : Mathf.Clamp01(0.3f + 1.6f * TestGround.Noise(s / 80f, k, 942));
            float w = wideAt * (0.7f + 0.3f * (0.5f + 0.5f * TestGround.Noise(s / 40f, k, 943))) * (0.4f + 0.6f * live) * (1f + 0.15f * TestGround.Noise(s / 7f, k + 0.5f, 944));
            float dd = Mathf.Abs(u - centre);
            if (dd >= w || live <= 0f) continue;
            float t = dd / w;
            float through = 1f - Ease(Mathf.Clamp01((inside - 1.5f) / 3f));
            float cut = water - 0.05f - deepAt * live * (1f - t * t);
            g = Mathf.Min(g, Mathf.Lerp(g, cut, through));
        }
        return g + rough * Mathf.Clamp01(Mathf.Abs(g - water) / 0.15f);
    }

    public const float BarRow = 32f;

    public static float BarAt(float s, float u, out float top)
    {
        top = 0f;
        float best = -1e6f;
        int k0 = Mathf.FloorToInt(s / BarRow);
        Span<float> weights = stackalloc float[9];
        for (int k = k0 - 3; k <= k0 + 3; k++)
        {
            float rowAt = (k + 0.5f + 0.4f * TestGround.Hash(k, 1, 961)) * BarRow;
            float half = HalfAt(rowAt) * 0.9f;
            int bars = 1 + Mathf.Min(3, (int)((0.5f + 0.5f * TestGround.Hash(k, 2, 962)) * 4f));
            int main = Mathf.Min(bars, (int)((0.5f + 0.5f * TestGround.Hash(k, 3, 962)) * (bars + 1)));
            float total = 0f;
            for (int i = 0; i <= 2 * bars; i++)
            {
                float v = 0.5f + 0.5f * TestGround.Hash(k, 10 + i, 963);
                weights[i] = i % 2 == 0 ? (i / 2 == main ? 1.3f + 1.3f * v : 0.3f + 0.7f * v) : 1.2f + 1.6f * v;
                if (i % 2 == 0 && (i == 0 || i == 2 * bars)) weights[i] *= 0.5f;
                total += weights[i];
            }
            float from = -half;
            for (int i = 0; i <= 2 * bars; i++)
            {
                float wide = weights[i] / total * 2f * half;
                if (i % 2 == 1)
                {
                    int b = i / 2;
                    float v = 0.5f + 0.5f * TestGround.Hash(k, 30 + b, 964);
                    float length = Mathf.Clamp(wide * (2.4f + 2.2f * v), 14f, 95f);
                    float at = rowAt + 0.35f * BarRow * TestGround.Hash(k, 40 + b, 964);
                    float a = (s - at) / (length * 0.5f);
                    float skew = 0.22f * TestGround.Hash(k, 90 + b, 964);
                    float middle = from + wide * 0.5f + 0.18f * wide * a * a * TestGround.Hash(k, 50 + b, 964) + skew * a * length * 0.5f;
                    float du = Mathf.Abs(u - middle);
                    float inside;
                    if (a > -1f && a < 1f)
                    {
                        float head = 0.3f + 0.3f * (0.5f + 0.5f * TestGround.Hash(k, 70 + b, 964)), tail = 0.9f + 0.9f * (0.5f + 0.5f * TestGround.Hash(k, 80 + b, 964));
                        float most = (tail - head) / (tail + head);
                        float shape = Mathf.Pow(1f - a, head) * Mathf.Pow(1f + a, tail) / (Mathf.Pow(1f - most, head) * Mathf.Pow(1f + most, tail));
                        inside = 0.5f * wide * shape - du;
                    }
                    else inside = -((Mathf.Abs(a) - 1f) * length * 0.5f + Mathf.Max(0f, du - 0.2f * wide));
                    if (a < 0f) inside -= 2.5f * Ease(Mathf.Clamp01(-a / 0.8f)) * Ease(Mathf.Clamp01(1f - 2f * inside / wide));
                    inside += 0.9f * TestGround.Noise(s / 7f, u / 3f, 965 + b);
                    if (inside > best)
                    {
                        best = inside;
                        float high = 0.32f + 0.4f * Mathf.Clamp01((wide - 5f) / 12f) + 0.14f * (0.5f + 0.5f * TestGround.Hash(k, 60 + b, 964));
                        top = high * (0.75f + 0.25f * Mathf.Clamp01((a + 1f) * 0.5f));
                    }
                }
                from += wide;
            }
        }
        return best;
    }

    static readonly (float wave, float wave2, float phase, float wide, float deep)[] Channels =
    {
        (58f, 23f, 0.3f, 5.5f, 0.75f),
        (73f, 31f, 4.1f, 2.6f, 0.45f),
    };

    public static float PondRadius(float x, float z, TundraPond pond, float trough)
    {
        float core = Mathf.Lerp(0.86f, 0.7f, Mathf.Clamp01((pond.across - 8f) / 14f));
        float along = pond.along * core, across = pond.across * core;
        float rr = Elliptic(x, z, pond.at, along, across);
        float lobe = pond.along * 0.45f;
        rr *= 1f + 0.07f * TestGround.Noise(x / lobe, z / lobe, pond.salt);
        float outside = (rr - 1f) * across;
        if (rr < 2.2f)
        {
            var side = new Vector2(Lengthwise.y, -Lengthwise.x);
            float round = Mathf.PI * (along + across);
            int n = Mathf.Clamp(Mathf.RoundToInt(round / Mathf.Lerp(14f, 9f, Mathf.Clamp01((pond.across - 15f) / 12f))), 4, 30);
            float spacing = round / n;
            var here = new Vector2(x, z);
            for (int k = 0; k < n; k++)
            {
                float turn = 2f * Mathf.PI * (k + 0.4f * TestGround.Hash(k, pond.salt, 801)) / n;
                float c = Mathf.Cos(turn), sn = Mathf.Sin(turn);
                var rim = pond.at + Lengthwise * (c * along) + side * (sn * across);
                var outward = (Lengthwise * (c / along) + side * (sn / across)).normalized;
                float size = 0.5f + 0.5f * TestGround.Hash(k, pond.salt, 802);
                float radius = Mathf.Min(spacing * (0.7f + 0.7f * size * size), 0.4f * across);
                var middle = rim + outward * (radius * (0.05f + 0.45f * (0.5f + 0.5f * TestGround.Hash(k, pond.salt, 803))) * Mathf.Clamp01((pond.across - 6f) / 24f));
                outside = Mathf.Min(outside, Vector2.Distance(here, middle) - radius);
            }
            int lobes = pond.across > 22f ? 1 + (int)((0.5f + 0.5f * TestGround.Hash(pond.salt, 3, 804)) * 2.5f) : 0;
            for (int k = 0; k < lobes; k++)
            {
                float turn = 2f * Mathf.PI * (0.5f + 0.5f * TestGround.Hash(k, pond.salt, 805));
                float c = Mathf.Cos(turn), sn = Mathf.Sin(turn);
                var rim = pond.at + Lengthwise * (c * along) + side * (sn * across);
                var outward = (Lengthwise * (c / along) + side * (sn / across)).normalized;
                float radius = across * (0.3f + 0.25f * (0.5f + 0.5f * TestGround.Hash(k, pond.salt, 806)));
                outside = Mathf.Min(outside, Vector2.Distance(here, rim + outward * (0.45f * radius)) - radius);
            }
        }
        rr = 1f + (outside + 0.35f * TestGround.Noise(x / 4f, z / 4f, pond.salt + 1)) / pond.across;
        if (rr > 0.85f && rr < 1.4f) rr -= 0.12f * trough * Ease(Mathf.Clamp01((1.4f - rr) / 0.3f));
        return rr;
    }

    public static float Polygons(float x, float z, float lowness, out float trough, out float centre, out int cell, out Vector2 seed, out float inner, out float sharp)
    {
        float older = Mathf.Clamp01(TestGround.Patch(x, z, 75f, 621) * 1.15f);
        float edge = Net(x, z, PolygonCell, 601, out cell, out seed, out float crack, out float across);
        bool second = crack < edge;
        float d = second ? crack : edge;
        inner = d;
        float faint = 0.45f + 0.55f * TestGround.Patch(x, z, 70f, 642);
        float strength = (second ? 0.6f + 0.25f * older : 1f) * (0.85f + 0.3f * (0.5f + 0.5f * TestGround.Hash(cell, 3, 631))) * faint;
        sharp = faint;
        float middle = Mathf.Clamp01((across - 8f) / 20f);
        float low = -0.32f * (1f - Ease(Mathf.Clamp01(d / 1f))) + 0.34f * Mathf.Exp(-Sq((d - 1.7f) / 0.85f)) - (0.14f + 0.12f * middle) * Ease(Mathf.Clamp01((d - 2.6f) / 3.5f));
        float high = -0.62f * (1f - Ease(Mathf.Clamp01(d / 2.6f))) + (0.14f + 0.12f * middle) * Ease(Mathf.Clamp01((d - 1.5f) / 7f));
        trough = (1f - Ease(Mathf.Clamp01(d / 2.2f))) * strength;
        centre = Ease(Mathf.Clamp01((d - 3f) / 3.5f));
        return Mathf.Lerp(high, low, lowness) * strength;
    }

    public static float Net(float x, float z, float size, int salt, out int cell, out Vector2 seed, out float crack, out float across)
    {
        float wx = x + 0.12f * size * TestGround.Noise(x / (size * 1.3f), z / (size * 1.3f), salt + 1) + 0.04f * size * TestGround.Noise(x / (size * 0.35f), z / (size * 0.35f), salt + 3);
        float wz = z + 0.12f * size * TestGround.Noise(x / (size * 1.3f), z / (size * 1.3f), salt + 2) + 0.04f * size * TestGround.Noise(x / (size * 0.35f), z / (size * 0.35f), salt + 4);
        var p = new Vector2(wx, wz);
        int ci = Mathf.FloorToInt(wx / size), cj = Mathf.FloorToInt(wz / size);
        var points = new Vector2[25];
        int n = 0, best = 0, bi = 0, bj = 0;
        float nearest = float.MaxValue;
        for (int dj = -2; dj <= 2; dj++)
            for (int di = -2; di <= 2; di++)
            {
                int i = ci + di, j = cj + dj;
                if (TestGround.Hash(i, j, salt + 9) > 0.62f) continue;
                var q = new Vector2((i + 0.5f + 0.48f * TestGround.Hash(i, j, salt)) * size, (j + 0.5f + 0.48f * TestGround.Hash(i, j, salt + 7)) * size);
                float dd = (q - p).sqrMagnitude;
                if (dd < nearest) { nearest = dd; best = n; bi = i; bj = j; }
                points[n++] = q;
            }
        var a = points[best];
        cell = bi * 7919 + bj;
        seed = a;
        float edge = float.MaxValue, far = 0f;
        for (int k = 0; k < n; k++)
        {
            if (k == best) continue;
            var b = points[k];
            var ab = b - a;
            float len = ab.magnitude;
            if (len > 3f * size) continue;
            edge = Mathf.Min(edge, Vector2.Dot(p - (a + b) * 0.5f, -ab / len));
            far = Mathf.Max(far, len);
        }
        float nearestOther = float.MaxValue;
        for (int k = 0; k < n; k++) if (k != best) nearestOther = Mathf.Min(nearestOther, (points[k] - a).magnitude);
        across = nearestOther;
        float older = Mathf.Clamp01(TestGround.Patch(a.x, a.y, 75f, 621) * 1.15f);
        float split = 0.5f + 0.5f * TestGround.Hash(bi, bj, salt + 11);
        float chance = Mathf.Clamp01(0.25f + 0.55f * older + 0.5f * Mathf.Clamp01((across - 18f) / 12f));
        crack = float.MaxValue;
        if (split < chance)
        {
            float turn = Mathf.PI * (0.5f + 0.5f * TestGround.Hash(bi, bj, salt + 12));
            var along = new Vector2(Mathf.Cos(turn), Mathf.Sin(turn));
            var normal = new Vector2(-along.y, along.x);
            var o1 = a + along * (0.25f * size * TestGround.Hash(bi, bj, salt + 13)) + normal * (0.2f * size * TestGround.Hash(bi, bj, salt + 14));
            float s1 = Vector2.Dot(p - o1, normal);
            crack = Mathf.Abs(s1);
            if (split < chance * 0.45f)
            {
                var o2 = o1 + along * (0.3f * size * TestGround.Hash(bi, bj, salt + 15));
                float s2 = Vector2.Dot(p - o2, along);
                if (s1 * TestGround.Hash(bi, bj, salt + 16) > 0f) crack = Mathf.Min(crack, Mathf.Abs(s2));
            }
        }
        return Mathf.Max(0f, edge);
    }

    public static float Boil(float x, float z, float dry, out float rise)
    {
        const float size = 6.5f;
        rise = 0f;
        int ci = Mathf.FloorToInt(x / size), cj = Mathf.FloorToInt(z / size);
        float most = 0f;
        for (int dj = -1; dj <= 1; dj++)
            for (int di = -1; di <= 1; di++)
            {
                int i = ci + di, j = cj + dj;
                if (TestGround.Hash(i, j, 651) * 0.5f + 0.5f > 0.7f * dry * TestGround.Patch(i * size, j * size, 28f, 656)) continue;
                var q = new Vector2((i + 0.5f + 0.4f * TestGround.Hash(i, j, 652)) * size, (j + 0.5f + 0.4f * TestGround.Hash(i, j, 653)) * size);
                float u = 0.5f + 0.5f * TestGround.Hash(i, j, 654);
                float radius = 0.5f + 1.4f * u * u;
                float r = Vector2.Distance(new Vector2(x, z), q) / radius * (1f + 0.15f * TestGround.Noise(x / 0.6f, z / 0.6f, 655));
                if (r >= 1.2f) continue;
                float on = 1f - Ease(Mathf.Clamp01((r - 0.75f) / 0.35f));
                if (on > most) { most = on; rise = 0.07f * (1f - r * r) * on; }
            }
        return most;
    }

    public static float PingoAt(float x, float z)
    {
        float r = PingoR(x, z);
        return r >= 1f ? 0f : 1f - Ease(Mathf.Clamp01((r - 0.75f) / 0.25f));
    }

    static float PingoR(float x, float z)
    {
        var d = new Vector2(x, z) - Pingo.at;
        float lean = 0.06f * Vector2.Dot(d.normalized, WindTo);
        float angle = Mathf.Atan2(d.y, d.x);
        float lobes = 0.05f * Mathf.Sin(3f * angle + 1.3f) + 0.03f * Mathf.Sin(5f * angle + 0.4f);
        return d.magnitude / Pingo.reach * (1f + lean + lobes + 0.04f * TestGround.Noise(x / 16f, z / 16f, 661) + 0.02f * TestGround.Noise(x / 5f, z / 5f, 662));
    }

    static readonly float[] PingoT = { 0f, 0.1f, 0.19f, 0.27f, 0.5f, 0.72f, 0.88f, 1f };
    static readonly float[] PingoH = { 0.77f, 0.79f, 1f, 0.94f, 0.6f, 0.27f, 0.065f, 0f };
    static readonly float[] PingoSlopes = Monotone(PingoT, PingoH);

    public const float PingoBreach = -70f;

    public static float PingoRise(float x, float z)
    {
        float r = PingoR(x, z);
        if (r >= 1f) return 0f;
        var d = new Vector2(x, z) - Pingo.at;
        float angle = Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg;
        float h = Pingo.rise * Hermite(PingoT, PingoH, PingoSlopes, r);
        float rim = Mathf.Exp(-Sq((r - 0.19f) / 0.07f));
        float breach = Mathf.Exp(-Sq(Mathf.DeltaAngle(angle, PingoBreach) / 24f));
        h -= Pingo.rise * 0.13f * breach * rim + 0.5f * rim * TestGround.Noise(angle / 25f, 1f, 663);
        float gullyOff = Mathf.Abs(Mathf.DeltaAngle(angle, PingoBreach + 8f * TestGround.Noise(r * 6f, 2f, 664))) * Mathf.Deg2Rad * d.magnitude;
        float gullyHalf = 2.5f + 6f * r;
        h -= 1.4f * Mathf.Clamp01((r - 0.18f) / 0.15f) * (1f - Ease(Mathf.Clamp01((r - 0.75f) / 0.25f))) * Mathf.Exp(-Sq(gullyOff / gullyHalf));
        float cracks = 0f;
        for (int k = 0; k < 5; k++)
        {
            float toward = 360f * (0.5f + 0.5f * TestGround.Hash(k, 1, 671));
            float from = 0.1f + 0.1f * (0.5f + 0.5f * TestGround.Hash(k, 4, 671));
            float reach = from + 0.1f + 0.15f * (0.5f + 0.5f * TestGround.Hash(k, 2, 671));
            if (r > reach || r < from - 0.03f) continue;
            float wobble = 14f * TestGround.Noise(r * 7f, k, 672) + 40f * (r - from) * TestGround.Hash(k, 5, 671);
            float off = Mathf.Abs(Mathf.DeltaAngle(angle, toward + wobble)) * Mathf.Deg2Rad * d.magnitude;
            float along = (r - from) / (reach - from);
            float half = (0.35f + 0.6f * (0.5f + 0.5f * TestGround.Hash(k, 6, 671))) * (1f - 0.7f * along);
            float deep = (0.4f + 0.7f * (0.5f + 0.5f * TestGround.Hash(k, 3, 671))) * Ease(Mathf.Clamp01((r - from + 0.03f) / 0.05f)) * (1f - Ease(Mathf.Clamp01((along - 0.55f) / 0.45f)));
            cracks = Mathf.Max(cracks, deep * (1f - Ease(Mathf.Clamp01(off / half))));
        }
        return h - cracks;
    }

    public static float OldPingoRing(float x, float z)
    {
        var here = new Vector2(x, z);
        float ring = Elliptic(x, z, OldPingo.at, OldPingo.reach, OldPingo.reach) * (1f + 0.04f * TestGround.Noise(x / 7f, z / 7f, 771));
        if (ring > 1.4f) return ring;
        for (int k = 0; k < 9; k++)
        {
            float turn = 2f * Mathf.PI * (k + 0.45f * TestGround.Hash(k, 1, 773)) / 9f;
            float radius = OldPingo.reach * (0.13f + 0.1f * (0.5f + 0.5f * TestGround.Hash(k, 2, 773)));
            var middle = OldPingo.at + new Vector2(Mathf.Cos(turn), Mathf.Sin(turn)) * (OldPingo.reach * 0.56f);
            ring = Mathf.Min(ring, 0.66f + (Vector2.Distance(here, middle) - radius) / OldPingo.reach);
        }
        return ring;
    }

    public static float OldPingoRise(float x, float z)
    {
        var d = new Vector2(x, z) - OldPingo.at;
        float r = d.magnitude / OldPingo.reach * (1f + 0.07f * TestGround.Noise(x / 7f, z / 7f, 771));
        if (r > 1.6f) return 0f;
        float breach = Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg;
        float gap = 1f - 0.8f * Mathf.Exp(-Sq(Mathf.DeltaAngle(breach, 105f) / 22f));
        return OldPingo.rise * Mathf.Exp(-Sq((r - 0.86f) / 0.27f)) * gap * (0.8f + 0.2f * TestGround.Noise(x / 5f, z / 5f, 772));
    }

    static float BeadsAt(float x, float z, ref float ground, out float near)
    {
        near = 0f;
        var p = new Vector2(x, z);
        float best = float.MaxValue, level = 0f;
        int seg = -1;
        float segT = 0f;
        for (int i = 0; i < Beads.Length - 1; i++)
        {
            var a = Beads[i];
            var ab = Beads[i + 1] - a;
            float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude);
            float d = Vector2.Distance(p, a + ab * t);
            if (d < best) { best = d; seg = i; segT = t; }
        }
        if (best > 12f) return float.NegativeInfinity;
        level = Mathf.Lerp(beadLevels[seg], beadLevels[seg + 1], segT);
        float half = 0.45f + 0.25f * (0.5f + 0.5f * TestGround.Noise(x / 3f, z / 3f, 781));
        float bed = level - 0.3f;
        float raise = best < half + 4f ? level + 0.04f : float.NegativeInfinity;
        for (int i = 1; i < Beads.Length - 1; i++)
            if (Vector2.Distance(p, Beads[i]) < 7.5f) raise = Mathf.Max(raise, beadLevels[i] + 0.04f);
        ground = Mathf.Max(ground, raise);
        float channel = best < half + 1.2f ? Mathf.Lerp(bed, ground, Ease(Mathf.Clamp01((best - half) / 1.2f))) : ground;
        float pool = ground;
        for (int i = 1; i < Beads.Length - 1; i++)
        {
            float radius = 2.4f + 2.2f * (TestGround.Hash(i, 1, 782) * 0.5f + 0.5f);
            float r = Vector2.Distance(p, Beads[i]) / radius * (1f + 0.12f * TestGround.Noise(x / 2f, z / 2f, 783 + i));
            if (r >= 1.5f) continue;
            float poolBed = beadLevels[i] - 0.3f - 1.1f * (1f - Ease(Mathf.Clamp01(r / 0.9f)));
            pool = Mathf.Min(pool, r < 1f ? poolBed : Mathf.Lerp(beadLevels[i] - 0.3f, ground, Ease(Mathf.Clamp01((r - 1f) / 0.5f))));
            if (r < 1.2f) level = Mathf.Max(level, beadLevels[i]);
        }
        float cut = Mathf.Min(channel, pool);
        near = 1f - Mathf.Clamp01((best - 1f) / 6f);
        if (cut < ground) ground = cut;
        return best < half + 1.5f || pool < level ? level : float.NegativeInfinity;
    }

    public static float Slope(float x, float z)
    {
        const float h = 0.5f;
        float dx = (Height(x + h, z) - Height(x - h, z)) / (2f * h);
        float dz = (Height(x, z + h) - Height(x, z - h)) / (2f * h);
        return Mathf.Sqrt(dx * dx + dz * dz);
    }

    public static float Hollow(float x, float z)
    {
        const float h = 3f;
        float around = (Height(x + h, z) + Height(x - h, z) + Height(x, z + h) + Height(x, z - h)) * 0.25f;
        return around - Height(x, z);
    }

    public static TundraCover Cover(float x, float z) => Look(x, z, Height(x, z), Slope(x, z), Hollow(x, z)).Most;

    public static TundraLook Look(float x, float z, float height, float slope, float hollow)
    {
        var p = Place(x, z);
        float water = p.water > height ? Ease(Mathf.Clamp01((p.water - height) / 0.04f)) : 0f;
        float snow = p.zone == TundraZone.Floor ? 0f : Ease(Mathf.Clamp01((height - p.ground - 0.02f) / 0.08f));
        float shingle = 0f, sand = 0f, earth = 0f, mud = 0f, sedge = 0f, lichen = 0f;
        float grain = 0.15f * TestGround.Noise(x / 3f, z / 3f, 951) + 0.06f * TestGround.Noise(x / 0.8f, z / 0.8f, 952);
        if (p.zone == TundraZone.Floor)
        {
            float above = height - Floor(p.s);
            float old = Ease(Mathf.Clamp01((Mathf.Abs(p.u) / p.edge - 0.72f) / 0.25f)) * TestGround.Patch(x, z, 18f, 953);
            sand = Ease(Mathf.Clamp01((0.18f - above) / 0.1f)) * TestGround.Patch(x, z, 12f, 954) * 0.9f;
            float green = old * 0.85f;
            lichen = green * 0.4f;
            shingle = Mathf.Max(0f, 1f - sand - green);
        }
        else if (p.zone == TundraZone.Bank)
        {
            float face = Ease(Mathf.Clamp01((slope - 0.35f) / 0.3f));
            float bare = Ease(Mathf.Clamp01(0.35f + 2.2f * TestGround.Noise(x / 6f, z / 6f, 955) + 0.8f * grain));
            mud = face * bare * Mathf.Clamp01(0.3f + 1.4f * grain) + p.slump * 0.7f;
            earth = face * bare * (1f - mud) * 0.7f;
            shingle = height - Floor(p.s) < 0.6f ? 0.6f : 0f;
        }
        else
        {
            float wet = 0.3f + 0.4f * p.lowness * p.centre + 0.45f * p.trough * p.lowness + 0.25f * p.trough + 0.35f * p.basin + 0.5f * p.shore + 0.6f * p.bead;
            wet += hollow * 0.5f - slope * 1.2f - 0.35f * p.pingo - 0.4f * p.terrace + grain * 1.3f;
            if (p.pooled) wet += 0.35f;
            if (p.water > float.NegativeInfinity && height - p.water < 0.25f) wet += 0.6f;
            float rim = p.lowness * (1f - p.centre) * (1f - p.trough);
            wet -= 0.3f * rim + 0.25f * (1f - p.lowness) * p.centre;
            sedge = Ease(Mathf.Clamp01((wet - 0.62f) / 0.18f));
            lichen = Ease(Mathf.Clamp01((0.12f - wet) / 0.15f));
            lichen *= 1f - p.pingo * Mathf.Clamp01(0.15f + 1.1f * TestGround.Patch(x, z, 7f, 962));
            earth = Mathf.Max(p.boil * 0.95f, p.pingo > 0.2f ? (slope > 0.95f ? 0.7f : hollow > 0.35f ? 0.7f * TestGround.Patch(x, z, 5f, 963) : 0f) : 0f);
            float bankFace = p.shore * Ease(Mathf.Clamp01((slope - 0.3f) / 0.3f));
            mud = Mathf.Max(bankFace * 0.8f, p.pingo > 0.7f && hollow > 0.6f ? 0.6f : 0f);
            if (p.terrace > 0f)
            {
                float churned = TestGround.Patch(x, z, 9f, 961) * 0.6f;
                shingle = churned * p.terrace;
                lichen = Mathf.Max(lichen, (1f - churned) * 0.75f * p.terrace);
            }
        }
        float rest = 1f - water;
        snow = Mathf.Min(snow, rest);
        rest -= snow;
        earth = Mathf.Min(earth, rest);
        rest -= earth;
        mud = Mathf.Min(mud, rest);
        rest -= mud;
        shingle = Mathf.Min(shingle, rest);
        rest -= shingle;
        sand = Mathf.Min(sand, rest);
        rest -= sand;
        sedge = Mathf.Min(sedge, rest);
        rest -= sedge;
        lichen = Mathf.Min(lichen, rest);
        return new TundraLook(water, shingle, sand, earth, mud, snow, sedge, lichen);
    }

    public static (float from, float s, float u) StreamAt(float x, float z)
    {
        var p = new Vector2(x, z);
        float cx = Mathf.Clamp(x, CellsFrom, CellsFrom + Cells * Cell - 1f), cz = Mathf.Clamp(z, CellsFrom, CellsFrom + Cells * Cell - 1f);
        int ci = Mathf.FloorToInt((cx - CellsFrom) / Cell), cj = Mathf.FloorToInt((cz - CellsFrom) / Cell);
        var near = streamCells[cj * Cells + ci];
        if (near.Length == 0) return (float.MaxValue, 0f, 1e6f);
        float best = float.MaxValue, side = 1f, along = 0f;
        foreach (int i in near)
        {
            var a = streamLine[i];
            var ab = streamLine[i + 1] - a;
            float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude);
            float d = Vector2.Distance(p, a + ab * t);
            if (d >= best) continue;
            best = d;
            side = ab.x * (p.y - a.y) - ab.y * (p.x - a.x) >= 0f ? 1f : -1f;
            along = Mathf.Lerp(streamAlong[i], streamAlong[i + 1], t);
        }
        return (best, along, side * best);
    }

    public static float SAt(Vector2 point) => StreamAt(point.x, point.y).s;

    public static Vector2 StreamPoint(float s, float u)
    {
        int i = System.Array.BinarySearch(streamAlong, s);
        if (i < 0) i = ~i - 1;
        i = Mathf.Clamp(i, 0, streamLine.Length - 2);
        var a = streamLine[i];
        var ab = streamLine[i + 1] - a;
        float t = (s - streamAlong[i]) / (streamAlong[i + 1] - streamAlong[i]);
        var left = new Vector2(-ab.y, ab.x).normalized;
        return a + ab * t + left * u;
    }

    static float Elliptic(float x, float z, Vector2 at, float along, float across)
    {
        var d = new Vector2(x, z) - at;
        float a = Vector2.Dot(d, Lengthwise) / along, b = (d.x * Lengthwise.y - d.y * Lengthwise.x) / across;
        return Mathf.Sqrt(a * a + b * b);
    }

    static float Bank(float t)
    {
        t = Mathf.Clamp01(t);
        return Mathf.Lerp(Ease(t), 1f - Mathf.Pow(1f - t, 2.2f), 0.6f);
    }

    static float[] PondLevels()
    {
        var levels = new float[Ponds.Length];
        for (int i = 0; i < Ponds.Length; i++) levels[i] = Regional(Ponds[i].at.x, Ponds[i].at.y) - 0.35f - 0.1f * (TestGround.Hash(i, 1, 791) * 0.5f + 0.5f);
        return levels;
    }

    static float[] BeadLevels()
    {
        var levels = new float[Beads.Length];
        levels[0] = pondLevels[0];
        for (int i = 1; i < Beads.Length; i++)
        {
            var b = Beads[i];
            float under = Regional(b.x, b.y) - 0.45f;
            var river = StreamAt(b.x, b.y);
            if (river.from < HalfAt(river.s) + 4f) under = Floor(river.s) + 0.15f;
            levels[i] = Mathf.Min(levels[i - 1] - 0.05f, under);
        }
        return levels;
    }

    static float[] Monotone(float[] t, float[] h)
    {
        int n = t.Length;
        var m = new float[n];
        var d = new float[n - 1];
        for (int i = 0; i < n - 1; i++) d[i] = (h[i + 1] - h[i]) / (t[i + 1] - t[i]);
        for (int i = 1; i < n - 1; i++) m[i] = d[i - 1] * d[i] <= 0f ? 0f : 2f / (1f / d[i - 1] + 1f / d[i]);
        m[0] = 0f;
        m[n - 1] = 0f;
        return m;
    }

    static float Hermite(float[] t, float[] h, float[] m, float x)
    {
        int i = 0;
        while (i < t.Length - 2 && x > t[i + 1]) i++;
        float w = t[i + 1] - t[i], u = Mathf.Clamp01((x - t[i]) / w), u2 = u * u, u3 = u2 * u;
        return (2f * u3 - 3f * u2 + 1f) * h[i] + (u3 - 2f * u2 + u) * w * m[i] + (-2f * u3 + 3f * u2) * h[i + 1] + (u3 - u2) * w * m[i + 1];
    }

    static float Ease(float t) => t * t * (3f - 2f * t);

    static float Sq(float v) => v * v;

    static Vector2[] Curve(Vector2[] points, int steps)
    {
        var line = new List<Vector2>();
        for (int i = 0; i < points.Length - 1; i++)
        {
            var p0 = points[Mathf.Max(0, i - 1)];
            var p1 = points[i];
            var p2 = points[i + 1];
            var p3 = points[Mathf.Min(points.Length - 1, i + 2)];
            for (int s = 0; s < steps; s++)
            {
                float t = s / (float)steps, t2 = t * t, t3 = t2 * t;
                line.Add(0.5f * (2f * p1 + (p2 - p0) * t + (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2 + (3f * p1 - p0 - 3f * p2 + p3) * t3));
            }
        }
        line.Add(points[points.Length - 1]);
        return line.ToArray();
    }

    static float[] AlongOf(Vector2[] line)
    {
        var along = new float[line.Length];
        for (int i = 1; i < line.Length; i++) along[i] = along[i - 1] + Vector2.Distance(line[i - 1], line[i]);
        return along;
    }

    static int[][] CellsOf(Vector2[] line)
    {
        var cells = new int[Cells * Cells][];
        float pad = StreamReach + Cell * 0.75f;
        for (int j = 0; j < Cells; j++)
            for (int i = 0; i < Cells; i++)
            {
                var middle = new Vector2(CellsFrom + (i + 0.5f) * Cell, CellsFrom + (j + 0.5f) * Cell);
                var near = new List<int>();
                for (int s = 0; s < line.Length - 1; s++)
                {
                    var ab = line[s + 1] - line[s];
                    float t = Mathf.Clamp01(Vector2.Dot(middle - line[s], ab) / ab.sqrMagnitude);
                    if (Vector2.Distance(middle, line[s] + ab * t) <= pad) near.Add(s);
                }
                cells[j * Cells + i] = near.ToArray();
            }
        return cells;
    }
}
