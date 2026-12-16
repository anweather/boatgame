using UnityEngine;

// The weather over the map (D11), at three sizes, all a pure function of the seed, the shared clock and
// the place (D2, D3): nothing is rolled or stored, so every player sees the same sky.
//
// - Pressure systems: lows and highs on a staggered grid that drifts over the map the steering way at
//   SystemSpeed. Each slot lives out a life (deepens, then fills) and is born again elsewhere in its slot:
//   anywhere across it (Pace.TrackSpread, B48), so its track differs each life and every place is crossed by
//   storms now and then. The wind blows round them (Wind).
// - Fronts: each low drags a warm front (ahead, on its right) and a cold front (trailing, on its right),
//   with the warm sector between. The sky at a place is how far ahead of or behind each front it is: ahead
//   of a warm front cirrus, the high veil, the grey veil, then the rain sheet; behind it damp, dull air
//   (stratus, a deck); at the cold front a line of towers and a squall; behind it clear air.
// - Weather cells (D10): towers that build, then storm or fade, born only where the air is unstable: two
//   on each cold front (out of step; Pace.StormShare of them storm, none since B50, and none that lives in the
//   quiet start) and one in the warm sector. Plus, for the
//   first hour, a low whose warm front's veil is overhead at the start in the first minute, and a cell
//   building in sight of the start ahead of that front, so a new crew has something to read.
// - Storms of their own (Storms, B50): one over each place about every so many days of the pace, with their
//   signs, wherever the fronts are; none over the home waters (B55), where the fronts' wind is eased too
//   (Storms.Calmed).
//
// Sizes and speeds are the game's (D11, "quick, not hyper-real"): a warm front's veil is overhead about
// ten minutes before its rain. The background damp still drifts with the clouds and wraps at MapSize as
// the cloud map does. The world wraps east to west (World, W02): the systems' slots lie on a grid square to the
// map, GridEast by GridNorth, that drifts the steering way, SlotsAround slots to a row around the world, so the
// systems, fronts and cells repeat every World.Around and nothing jumps at the seam. Near home the old grid along the
// steering way (HomeAlong by HomeAcross) stands instead, handing over to the wrapping one from HomeKeep to HomeFade east
// or west of the home island, so the home waters' weather is as it was before the world wrapped.
public static class WeatherCells
{
    public const float MapSize = Sky.MapSize;

    /// <summary>How fast the pressure systems drift the steering way (m/s).</summary>
    public const float SystemSpeed = 20f;
    /// <summary>The grid of low slots, along and across the steering way (m). Highs sit between them.</summary>
    public const float GridEast = World.Around / SlotsAround, GridNorth = 100000f;
    public const int SlotsAround = 2;
    public const float HomeAlong = 100000f, HomeAcross = 120000f, HomeJitter = 0.12f, HomeKeep = 100000f, HomeFade = World.Half;
    /// <summary>How long a low slot lives before it's born again (s, about; each slot differs).</summary>
    public const float LowLife = 9000f;
    /// <summary>How far a front reaches from its low (m).</summary>
    public const float FrontLength = 70000f;
    // The fronts' angles from the steering way toward the right (deg): the warm sector lies between.
    const float WarmAngle = 55f, ColdAngle = 125f;
    // Beyond this from a low (m) none of its weather reaches.
    const float Reach = 95000f;
    // The start's low and tower live only in the clock's first hour.
    const float StartLow = 3600f;
    const float CellSize = 0.75f;

    /// <summary>A low now: where (world x, z), how deep (0..1), and the shape of its fronts.</summary>
    public struct Low
    {
        public Vector2 at;
        public float depth;
        /// <summary>How far each front's far end lags (m at the front's length), and its wobble's seed.</summary>
        public float bendWarm, bendCold;
        public float wobbleWarm, wobbleCold;
    }

    /// <summary>A high now: where, how strong (0..1), how big (m).</summary>
    public struct High
    {
        public Vector2 at;
        public float strength, radius;
    }

    /// <summary>One cell now: where it is (world x, z), how big, and how far along its life.</summary>
    public struct Cell
    {
        public Vector2 at;
        public float radius;
        /// <summary>How strong it is now (0 none, 1 a mature storm).</summary>
        public float intensity;
        /// <summary>How much of a storm it is now (0 building cumulus, 1 a thunderstorm).</summary>
        public float storm;
        /// <summary>It will become a storm (else it dissipates).</summary>
        public bool fate;
        /// <summary>How far through its life (0..1).</summary>
        public float age;
    }

    /// <summary>The weather at a place: how damp the air is (0 clear, 1 cloud everywhere), how stormy,
    /// how much grey sheet overhead, and how tall a building cell's towers stand there (0..1 of the sky).</summary>
    public struct Local
    {
        public float humidity, storm, overcast, tops;
        /// <summary>The sheets a front brings (D11), each 0..1: a high milky veil (cirrostratus; thin, it
        /// breaks into ripples, cirrocumulus), a grey middle veil (altostratus), a thick dark sheet
        /// that rains (nimbostratus), and a low featureless sheet (stratus; fog near 1).</summary>
        public float high, mid, rainSheet, stratus;
        public float spreadDeck, spreadRain;

        public readonly Local Seen
        {
            get
            {
                var l = this;
                l.overcast = Mathf.Max(overcast, spreadDeck * Storms.DeckOvercast);
                l.humidity = Mathf.Max(humidity, spreadDeck * Storms.DeckHumidity);
                l.rainSheet = Mathf.Max(rainSheet, spreadRain * Storms.DeckRain);
                return l;
            }
        }
        /// <summary>Cirrus streaks thickening, far ahead of a warm front: the first sign (0..1). The sky
        /// draws cirrus everywhere; this sets how much, from the weather where the camera is.</summary>
        public float cirrus;
        public float size;

        public readonly float Dark => storm * Mathf.Lerp(0.45f, 1f, size);

        public readonly float Rain => Mathf.Clamp01((storm - 0.35f) * 2.5f) * Mathf.Lerp(0.5f, 1f, size);
    }

    /// <summary>The systems and cells near a place at a time (Now fills it; At and Wind read it).</summary>
    public sealed class Systems
    {
        public const int MostLows = 48, MostHighs = 48, MostCells = 160;
        public readonly Low[] lows = new Low[MostLows];
        public readonly High[] highs = new High[MostHighs];
        public readonly Cell[] cells = new Cell[MostCells];
        public int lowCount, highCount, cellCount, leftOut;
        /// <summary>Where they were gathered round, and the steering way (unit) and its right.</summary>
        public Vector2 around, ahead, right;
        public float radius;
        public Storms.Site[] sites;
        public long siteI0, siteJ0;
        public int siteNi, siteNj;
        public PaceSettings pace;
        public Vector2 homeAt;
        public Local? background;
        public double weatherTime = double.NaN;
        public float hourShift;
    }

    /// <summary>The way the systems and the clouds drift (unit, world x z): fixed by the seed, so the
    /// clouds never jump when the wind turns.</summary>
    public static Vector2 Steering(int seed) => WeatherSteering.Of(seed);

    /// <summary>Gathers the lows, highs and cells that can reach within <paramref name="radius"/> of a
    /// place at a time.</summary>
    public static void Now(int seed, double time, Vector2 around, Systems into, float radius = 90000f) =>
        Now(seed, time, Pace.Settings, around, into, radius);

    public static void Now(int seed, double time, PaceSettings pace, Vector2 around, Systems into, float radius = 90000f, float hourShift = 0f)
    {
        into.hourShift = hourShift;
        double quiet = Storms.QuietSeconds(pace) * pace.weatherPace;
        into.lowCount = into.highCount = into.cellCount = into.leftOut = 0;
        into.background = null;
        into.weatherTime = time;
        into.around = around;
        into.radius = radius;
        var ahead = Steering(seed);
        var right = new Vector2(ahead.y, -ahead.x);
        into.ahead = ahead;
        into.right = right;
        double moved = time * SystemSpeed;
        double mx = around.x - ahead.x * moved, mz = around.y - ahead.y * moved;
        float span = radius + Reach;
        float homeX = World.HomeCentre.x;
        var east = new Vector2(1f, 0f);
        var north = new Vector2(0f, 1f);
        long j0 = (long)System.Math.Floor((mz - span) / GridNorth), j1 = (long)System.Math.Floor((mz + span) / GridNorth);
        for (long j = j0; j <= j1; j++)
        {
            double shift = (j & 1) == 0 ? 0.0 : 0.5;
            long i0 = (long)System.Math.Floor((mx - span) / GridEast - shift), i1 = (long)System.Math.Floor((mx + span) / GridEast - shift);
            for (long i = i0; i <= i1; i++)
                AddSlot(seed, into, time, quiet, Slot(World.Column(i, SlotsAround), j), i + shift, j, GridEast, GridNorth, Pace.TrackSpread,
                    mx, mz, east, north, around, false, homeX, Vector2.zero);
        }

        var near = new Vector2(World.Near(around.x, homeX), around.y);
        for (int n = -1; n <= 1; n++)
        {
            var q = near - new Vector2(n * World.Around, 0f);
            var image = new Vector2(around.x - q.x, 0f);
            double qa = q.x * (double)ahead.x + q.y * (double)ahead.y - moved;
            double qc = q.x * (double)right.x + q.y * (double)right.y;
            long hj0 = (long)System.Math.Floor((qc - span) / HomeAcross), hj1 = (long)System.Math.Floor((qc + span) / HomeAcross);
            for (long j = hj0; j <= hj1; j++)
            {
                double shift = (j & 1) == 0 ? 0.0 : 0.5;
                long i0 = (long)System.Math.Floor((qa - span) / HomeAlong - shift), i1 = (long)System.Math.Floor((qa + span) / HomeAlong - shift);
                for (long i = i0; i <= i1; i++)
                    AddSlot(seed, into, time, quiet, Slot(i, j), i + shift, j, HomeAlong, HomeAcross, HomeJitter, qa, qc, ahead, right, q, true, homeX, image);
            }
        }

        if (time >= 0.0 && time < StartLow)
        {
            // The start's low: its warm front's veil is overhead at the start a minute in, its rain about
            // ten minutes later, its cold front about half an hour in. The start is 27 km out along the
            // warm front, 12.8 km ahead of it, at clock 60.
            float s = 27000f, d = 12800f, w = WarmAngle * Mathf.Deg2Rad;
            var alongW = ahead * Mathf.Cos(w) + right * Mathf.Sin(w);
            var normalW = ahead * Mathf.Sin(w) - right * Mathf.Cos(w);
            var at = World.Near(-(alongW * s + normalW * d) + ahead * (float)((time - 60.0) * SystemSpeed), around);
            float depth = 1f - Mathf.SmoothStep(0f, 1f, (float)(time - 2400.0) / 1200f);
            AddLow(seed, into, new Low { at = at, depth = depth, wobbleWarm = 0f, wobbleCold = 0f, bendWarm = 0f, bendCold = 0f }, time, -1, 0, quiet);
        }
        Storms.Gather(seed, time, pace, around, radius, into, hourShift);
    }

    static float Kept(float x, float homeX, bool home) =>
        home ? Kept(Mathf.Abs(x - homeX)) : 1f - Kept(Mathf.Abs(World.Toward(homeX, x)));

    static float Kept(float apart) => 1f - Mathf.SmoothStep(0f, 1f, (apart - HomeKeep) / (HomeFade - HomeKeep));

    static void AddSlot(int seed, Systems into, double time, double quiet, int slot, double a, double c, double sizeA, double sizeC, double jitterA,
        double qa, double qc, Vector2 u, Vector2 v, Vector2 anchor, bool home, float homeX, Vector2 image)
    {
        float period = LowLife * Mathf.Lerp(0.85f, 1.15f, Seeded.Cell(seed, slot, 0, 1));
        double t = time + Seeded.Cell(seed, slot, 0, 2) * period;
        long generation = (long)System.Math.Floor(t / period);
        float life = (float)(t - generation * period) / period;
        int g = (int)(generation & 0x7fffffff);
        double la = (a + 0.5 + (Seeded.Cell(seed, slot, g, 3) - 0.5) * 2f * jitterA) * sizeA;
        double lc = (c + 0.5 + (Seeded.Cell(seed, slot, g, 4) - 0.5) * 2f * Pace.TrackSpread) * sizeC;
        var at = u * (float)(la - qa) + v * (float)(lc - qc) + anchor;
        float kept = Kept(at.x, homeX, home);
        if (kept > 0f && Seeded.Cell(seed, slot, g, 5) >= 0.2f)
        {
            float depth = Mathf.SmoothStep(0f, 1f, life / 0.25f) * (1f - Mathf.SmoothStep(0f, 1f, (life - 0.75f) / 0.25f))
                * Mathf.Lerp(0.65f, 1f, Seeded.Cell(seed, slot, g, 6)) * kept;
            AddLow(seed, into, new Low
            {
                at = at + image,
                depth = depth,
                wobbleWarm = Seeded.Cell(seed, slot, g, 9) * 100f,
                wobbleCold = Seeded.Cell(seed, slot, g, 10) * 100f,
                bendWarm = Mathf.Lerp(2000f, 9000f, Seeded.Cell(seed, slot, g, 7)),
                bendCold = Mathf.Lerp(2000f, 9000f, Seeded.Cell(seed, slot, g, 8)),
            }, time, slot, g, quiet);
        }
        float hp = LowLife * Mathf.Lerp(1.2f, 1.6f, Seeded.Cell(seed, slot, 0, 20));
        double ht = time + Seeded.Cell(seed, slot, 0, 21) * hp;
        long hg = (long)System.Math.Floor(ht / hp);
        float hl = (float)(ht - hg * hp) / hp;
        int hgi = (int)(hg & 0x7fffffff);
        double ha = (a + 0.25 + (Seeded.Cell(seed, slot, hgi, 22) - 0.5) * 0.3) * sizeA;
        double hc = (c + 1.0 + (Seeded.Cell(seed, slot, hgi, 23) - 0.5) * 0.3) * sizeC;
        var highAt = u * (float)(ha - qa) + v * (float)(hc - qc) + anchor;
        float highKept = Kept(highAt.x, homeX, home);
        if (highKept <= 0f) return;
        float strength = Mathf.Sin(hl * Mathf.PI) * Mathf.Lerp(0.6f, 1f, Seeded.Cell(seed, slot, hgi, 24)) * highKept;
        float radius = Mathf.Lerp(50000f, 70000f, Seeded.Cell(seed, slot, hgi, 25));
        var high = new High { at = highAt + image, strength = strength, radius = radius };
        if ((high.at - into.around).sqrMagnitude >= Sq(into.radius + 2f * high.radius)) return;
        if (into.highCount < into.highs.Length) into.highs[into.highCount++] = high;
        else into.leftOut++;
    }

    // A low and its cells: two on its cold front, out of step, and one in the warm sector.
    static void AddLow(int seed, Systems into, Low low, double time, int slot, int g, double quietStart)
    {
        if (low.depth <= 0.001f || (low.at - into.around).sqrMagnitude > Sq(into.radius + Reach)) return;
        if (into.lowCount >= into.lows.Length)
        {
            into.leftOut++;
            return;
        }
        into.lows[into.lowCount++] = low;
        var ahead = into.ahead;
        var right = into.right;
        float c = ColdAngle * Mathf.Deg2Rad;
        var alongC = ahead * Mathf.Cos(c) + right * Mathf.Sin(c);
        var normalC = ahead * Mathf.Sin(c) - right * Mathf.Cos(c);
        for (int k = 0; k < 3; k++)
        {
            int cs = slot * 3 + k + 1000;
            float period = Mathf.Lerp(1800f, 2400f, Seeded.Cell(seed, k < 2 ? slot * 3 + 1000 : cs, 0, 30));
            // The two on the cold front are half a life apart, so one storms while the other builds or fades.
            float offset = k == 1 ? Seeded.Cell(seed, slot * 3 + 1000, 0, 31) + 0.5f : Seeded.Cell(seed, cs, 0, 31);
            double t = time + offset * period;
            long cg = (long)System.Math.Floor(t / period);
            float life = (float)(t - cg * period) / period;
            int cgi = (int)(cg & 0x7fffffff) ^ (g * 131);
            Vector2 at;
            bool fate;
            if (k < 2)
            {
                // On the cold front, a little ahead of it, in the warm air it lifts.
                float s = (k == 0 ? 0.3f : 0.62f) + (Seeded.Cell(seed, cs, cgi, 32) - 0.5f) * 0.16f;
                at = low.at + alongC * (s * FrontLength) + normalC * 2500f;
                at -= normalC * (low.bendCold * s * s);
                double bornAt = time - (t - cg * period);
                bool quiet = slot >= 0 && bornAt < quietStart && bornAt + period > 0.0;
                fate = !quiet && Seeded.Cell(seed, cs, cgi, 33) < Pace.StormShare;
            }
            else
            {
                // In the warm sector, warm damp air: a tower that showers (never a storm, so a low has one
                // storm at a time; the start's low is the exception).
                float a = Mathf.Lerp(WarmAngle + 15f, ColdAngle - 15f, Seeded.Cell(seed, cs, cgi, 32)) * Mathf.Deg2Rad;
                float r = Mathf.Lerp(0.35f, 0.6f, Seeded.Cell(seed, cs, cgi, 34)) * FrontLength;
                fate = false;
                at = low.at + (ahead * Mathf.Cos(a) + right * Mathf.Sin(a)) * r;
                if (slot < 0)
                {
                    // The start's low: instead, a tower in sight of the start in the first minutes,
                    // building already, that becomes a storm. It stands in the clearer air ahead of the
                    // warm front (45 km along it, 16 km ahead), where a deck can't hide it: the one
                    // cell born outside unstable air, so a new crew has something to read.
                    float w = WarmAngle * Mathf.Deg2Rad;
                    at = low.at + (ahead * Mathf.Cos(w) + right * Mathf.Sin(w)) * 45000f + (ahead * Mathf.Sin(w) - right * Mathf.Cos(w)) * 16000f;
                    fate = true;
                    life = (float)(time / period) + 0.22f;
                    if (life >= 1f) continue;
                }
            }
            if (into.cellCount < into.cells.Length)
            {
                var cell = Life(at, Mathf.Lerp(8000f, 12000f, Seeded.Cell(seed, cs, cgi, 35)), life, fate, Mathf.Lerp(0.45f, 0.65f, Seeded.Cell(seed, cs, cgi, 36)));
                cell.intensity *= low.depth;
                cell.storm *= Mathf.Clamp01(low.depth * 1.5f);
                into.cells[into.cellCount++] = cell;
            }
            else into.leftOut++;
        }
    }

    // A cell at a point in its life: builds over the first 40%, a storm's peak from 45% to 75%, gone by the end.
    static Cell Life(Vector2 at, float radius, float life, bool fate, float showerPeak)
    {
        var c = new Cell { at = at, radius = radius, age = life, fate = fate };
        float build = Mathf.SmoothStep(0f, 1f, life / 0.4f);
        float fade = 1f - Mathf.SmoothStep(0f, 1f, (life - 0.75f) / 0.25f);
        c.intensity = build * fade * (fate ? 1f : showerPeak);
        c.storm = fate ? Mathf.SmoothStep(0f, 1f, (life - 0.38f) / 0.15f) * fade : 0f;
        return c;
    }

    public static void Hold(int seed, Vector2 around, Local background, Systems into, float radius = 90000f)
    {
        into.lowCount = into.highCount = into.cellCount = into.leftOut = 0;
        into.around = around;
        into.radius = radius;
        into.ahead = Steering(seed);
        into.right = new Vector2(into.ahead.y, -into.ahead.x);
        into.siteNi = into.siteNj = 0;
        into.weatherTime = double.NaN;
        var pace = PaceSettings.Default;
        pace[Storms.HomeShare] = 1f;
        into.pace = pace;
        into.homeAt = World.HomeCentre;
        into.background = background;
    }

    static Local HeldAt(Local held, Vector2 xz, Systems s)
    {
        var l = held;
        float sized = 0f, sizes = 0f;
        Storms.Add(xz, s, ref l, ref sized, ref sizes);
        l.size = sized > 1e-4f ? Mathf.Clamp01(sizes / sized) : held.size;
        l.cirrus = Mathf.Clamp01(l.cirrus);
        l.humidity = Mathf.Clamp01(l.humidity);
        l.overcast = Mathf.Clamp01(l.overcast);
        l.tops = Mathf.Clamp01(l.tops);
        return l;
    }

    /// <summary>The weather at a place, from the systems and cells gathered round it, and the background
    /// damp drifting with the clouds (the drift, m).</summary>
    public static Local At(int seed, Vector2 xz, Vector2 drift, Systems s)
    {
        if (s.background is { } held) return HeldAt(held, xz, s);
        // The background: damper and drier regions, moving with the clouds, tens of kilometres across.
        var p = (xz - drift) / MapSize;
        float damp = 0.65f * Lattice(p.x, p.y, 4, seed) + 0.35f * Lattice(p.x, p.y, 8, seed + 1);
        float humidity = Mathf.Clamp01((damp - 0.05f) * 1.6f);
        float overcast = Mathf.Clamp01((damp - 0.45f) * 3f) * 0.6f; // the damper regions deck over

        // Highs: dry and fair in the middle, a deck round the rim where the air is damp.
        for (int i = 0; i < s.highCount; i++)
        {
            var h = s.highs[i];
            float rr = (xz - h.at).sqrMagnitude;
            if (rr >= h.radius * h.radius) continue;
            float r = Mathf.Sqrt(rr) / h.radius;
            float core = h.strength * Bump(r / 0.7f);
            humidity *= 1f - 0.55f * core;
            overcast *= 1f - core;
            float rim = h.strength * S(0.45f, 0.75f, r) * S(1f, 0.8f, r);
            overcast = Mathf.Max(overcast, rim * 0.55f * S(0.35f, 0.6f, humidity));
        }

        var l = new Local();
        float clearTo = 1f; // behind a cold front the damp is held down to this
        var ahead = s.ahead;
        var right = s.right;
        for (int i = 0; i < s.lowCount; i++)
        {
            var low = s.lows[i];
            var rel = xz - low.at;
            float rr = rel.sqrMagnitude;
            if (rr > Reach * Reach) continue;
            float r = Mathf.Sqrt(rr) * 0.001f; // km from here on
            Geometry(low, rel, ahead, right, out float sw, out float dw, out float sc, out float dc);
            float depth = low.depth;
            const float km = 0.001f, length = FrontLength * km;
            float x = dw * km, y = dc * km, u = sw * km, v = sc * km;
            // How much each front is there along its length: from just behind the low to its far end.
            float ww = u > -15f && u < length ? depth * S(-15f, 0f, u) * S(length, length - 20f, u) : 0f;
            float wc = v > -10f && v < length ? depth * S(-10f, 0f, v) * S(length, length - 20f, v) : 0f;

            if (ww > 0f && x < 28f && x > -2f)
            {
                // Ahead of the warm front: cirrus, the high veil, the grey veil, the rain sheet; they end just behind it.
                l.cirrus = Mathf.Max(l.cirrus, ww * Band(x, 22f, 16f, 4f, 0f));
                l.high = Mathf.Max(l.high, ww * Band(x, 14f, 10f, 0.5f, -2f));
                if (x < 9f)
                {
                    l.mid = Mathf.Max(l.mid, ww * Band(x, 9f, 6f, -0.5f, -2f));
                    l.rainSheet = Mathf.Max(l.rainSheet, ww * Band(x, 3.5f, 1.5f, -0.5f, -2f));
                }
                l.humidity = Mathf.Max(l.humidity, ww * Band(x, 10f, 3f, -0.5f, -2f) * 0.75f);
                // Further ahead the low air is drier (a ridge before the low), so the first signs can be seen.
                if (x > 5f) clearTo = Mathf.Min(clearTo, 1f - ww * Band(x, 28f, 20f, 10f, 5f) * 0.55f);
            }

            if (x < 0f && y > 0f && u > -5f && r < length + 10f)
            {
                // The warm sector: damp and dull, stratus low down and a deck over it, thinning toward the cold front.
                float sector = depth * S(length + 10f, length - 10f, r) * S(0f, -1.5f, x) * S(0f, 1.5f, y) * S(-5f, 5f, u);
                l.humidity = Mathf.Max(l.humidity, sector * 0.88f);
                l.overcast = Mathf.Max(l.overcast, sector * 0.6f);
                l.stratus = Mathf.Max(l.stratus, sector * 0.7f * S(1f, 6f, y));
            }

            float behind = 0f;
            if (wc > 0f && y < 5f && y > -40f)
            {
                // The cold front: a band of heaped cloud (its towers are the cells), then clear air behind.
                float band = wc * Band(y, 5f, 2f, -0.5f, -2f);
                l.humidity = Mathf.Max(l.humidity, band * 0.92f);
                l.tops = Mathf.Max(l.tops, band * 0.3f);
                behind = wc * Band(y, -1f, -3f, -25f, -40f);
                clearTo = Mathf.Min(clearTo, 1f - behind * 0.85f);
            }

            if (r < 40f)
            {
                // Round the low itself: the rain shield at its middle, veils and a deck round that.
                float aroundW = depth * (1f - behind);
                l.humidity = Mathf.Max(l.humidity, aroundW * S(40f, 15f, r) * 0.82f);
                l.overcast = Mathf.Max(l.overcast, aroundW * S(30f, 12f, r) * 0.5f);
                if (r < 16f)
                {
                    l.rainSheet = Mathf.Max(l.rainSheet, aroundW * S(7f, 4f, r) * 0.85f);
                    l.mid = Mathf.Max(l.mid, aroundW * S(12f, 6f, r) * 0.9f);
                    l.high = Mathf.Max(l.high, aroundW * S(16f, 8f, r) * 0.8f);
                }
            }
        }
        l.humidity = Mathf.Max(Mathf.Min(humidity, 0.3f + 0.7f * clearTo), l.humidity);
        l.overcast = Mathf.Max(overcast * clearTo, l.overcast);

        float sized = 0f, sizes = 0f;
        // The cells' own cloud: a mass of towers in the middle, taller as it builds, lower as it fades.
        for (int i = 0; i < s.cellCount; i++)
        {
            var c = s.cells[i];
            if (c.intensity <= 0f) continue;
            float dd = (xz - c.at).sqrMagnitude;
            if (dd >= Sq(1.3f * c.radius)) continue;
            float r = Mathf.Sqrt(dd) / c.radius;
            float f = Bump(r);
            float core = Bump(r / 0.8f);
            l.humidity = Mathf.Max(l.humidity, Mathf.Clamp01(l.humidity + c.intensity * f));
            l.tops = Mathf.Max(l.tops, c.intensity * 0.9f * Bump(r / 0.45f));
            l.storm = Mathf.Max(l.storm, c.storm * c.intensity * core);
            sized += c.storm * c.intensity * core;
            sizes += c.storm * c.intensity * core * CellSize;
            l.overcast = Mathf.Max(l.overcast, c.storm * c.intensity * Bump(r / 1.3f) * 0.7f);
        }
        Storms.Add(xz, s, ref l, ref sized, ref sizes);
        l.size = sized > 1e-4f ? Mathf.Clamp01(sizes / sized) : 0f;
        l.cirrus = Mathf.Clamp01(l.cirrus);
        l.humidity = Mathf.Clamp01(l.humidity);
        l.overcast = Mathf.Clamp01(l.overcast);
        l.tops = Mathf.Clamp01(l.tops);
        return l;
    }

    /// <summary>The wind at a place (m/s, world x z, the way it blows toward): round the lows and highs
    /// (along the lines of equal pressure, turned a little in toward the low), sharply turned in the
    /// trough at each front, and a squall at a cold front.</summary>
    public static Vector2 Wind(int seed, Vector2 xz, Systems s) => Wind(seed, xz, s, out _, out _);

    public static Vector2 Wind(int seed, Vector2 xz, Systems s, out float still) => Wind(seed, xz, s, out still, out _);

    public static Vector2 Wind(int seed, Vector2 xz, Systems s, out float still, out float calm) => Wind(seed, xz, s, true, out still, out calm);

    public static Vector2 Unbelted(int seed, Vector2 xz, Systems s) => Wind(seed, xz, s, false, out _, out _);

    static Vector2 Wind(int seed, Vector2 xz, Systems s, bool belted, out float still, out float calm)
    {
        const float e = 400f;
        float px = Pressure(xz + new Vector2(e, 0f), s) - Pressure(xz - new Vector2(e, 0f), s);
        float pz = Pressure(xz + new Vector2(0f, e), s) - Pressure(xz - new Vector2(0f, e), s);
        var g = new Vector2(px, pz) / (2f * e);
        // Northern hemisphere (the test's latitude): the low on the left with the wind at your back.
        var wind = new Vector2(-g.y, g.x) - 0.35f * g;
        // A steady breeze under it all, so the sea is never long becalmed.
        float a = Mathf.Atan2(s.ahead.y, s.ahead.x) - 0.5f;
        wind += new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 3f;
        var broad = wind;
        var squalls = Vector2.zero;
        float rise = 0f, front = 0f;
        for (int i = 0; i < s.lowCount; i++)
        {
            var low = s.lows[i];
            var rel = xz - low.at;
            if (rel.sqrMagnitude > Reach * Reach) continue;
            Geometry(low, rel, s.ahead, s.right, out float sw, out float dw, out float sc, out float dc);
            // The wind rises under the rain sheet ahead of a warm front.
            float ww = low.depth * S(-15000f, 0f, sw) * S(FrontLength, FrontLength - 20000f, sw);
            rise = Mathf.Max(rise, ww * Band(dw * 0.001f, 6f, 2f, -0.5f, -2f));
            float wc = low.depth * S(-10000f, 0f, sc) * S(FrontLength, FrontLength - 20000f, sc);
            float squall = wc * Band(dc * 0.001f, 2.5f, 0.8f, -0.3f, -2f);
            front = Mathf.Max(front, Mathf.Max(ww * Band(dw * 0.001f, 9f, 6f, -0.5f, -3f), wc * Band(dc * 0.001f, 6f, 3f, -3f, -6f)));
            float c = ColdAngle * Mathf.Deg2Rad;
            var normalC = s.ahead * Mathf.Sin(c) - s.right * Mathf.Cos(c);
            wind += normalC * (9f * squall);
            squalls += normalC * (9f * squall);
        }
        wind *= 1f + 0.7f * rise;
        float calmed = Calm.Factor(seed, xz, s.weatherTime, s.pace, s.hourShift, s, wind.magnitude), fogged = Fog.Eased(seed, xz, s.weatherTime, s.pace);
        calm = Calm.Level(calmed);
        still = Calm.Level(calmed * fogged);
        if (belted && Belted(seed, s, out var belts)) wind = (belts.Blown(broad, xz, StormAt(xz, s), s.pace.HourAt(s.pace.WorldAt(s.weatherTime), s.hourShift, xz), front) + squalls) * (1f + 0.7f * rise);
        return Storms.Calmed(wind * (calmed * fogged), xz, s);
    }

    public static bool Belted(int seed, Systems s, out WindBelts belts)
    {
        belts = s.background != null ? null : WindBelts.For(seed, s.pace);
        return belts != null && belts.share > 0f;
    }

    public static float StormAt(Vector2 xz, Systems s)
    {
        float storm = 0f;
        for (int i = 0; i < s.cellCount; i++)
        {
            var c = s.cells[i];
            if (c.intensity <= 0f || c.storm <= 0f) continue;
            float dd = (xz - c.at).sqrMagnitude;
            if (dd >= Sq(1.3f * c.radius)) continue;
            storm = Mathf.Max(storm, c.storm * c.intensity * Bump(Mathf.Sqrt(dd) / c.radius / 0.8f));
        }
        return Mathf.Max(storm, Storms.StormAt(xz, s));
    }

    /// <summary>The wind's speed (m/s) as the sea's strength (0 calm .. 6 hurricane; GLOSSARY: Strength).</summary>
    public static float Strength(float speed)
    {
        var at = SeaWeather.Speeds;
        if (speed <= at[0]) return 0f;
        for (int i = 1; i < at.Length; i++)
            if (speed <= at[i]) return i - 1 + (speed - at[i - 1]) / (at[i] - at[i - 1]);
        return SeaWeather.MaxStrength;
    }

    /// <summary>How far the place is ahead of the nearest warm and cold fronts that reach it (m; positive
    /// ahead, the front still to come), or NaN where none does: the readout names the signs by these.</summary>
    public static void Fronts(Vector2 xz, Systems s, out float warm, out float cold)
    {
        warm = cold = float.NaN;
        for (int i = 0; i < s.lowCount; i++)
        {
            var low = s.lows[i];
            if (low.depth < 0.3f) continue;
            var rel = xz - low.at;
            if (rel.sqrMagnitude > Reach * Reach) continue;
            Geometry(low, rel, s.ahead, s.right, out float sw, out float dw, out float sc, out float dc);
            if (sw > 0f && sw < FrontLength - 10000f && (float.IsNaN(warm) || Mathf.Abs(dw) < Mathf.Abs(warm))) warm = dw;
            if (sc > 0f && sc < FrontLength - 10000f && (float.IsNaN(cold) || Mathf.Abs(dc) < Mathf.Abs(cold))) cold = dc;
        }
    }

    // A place relative to a low as distances along and ahead of each front (m). Ahead is positive: for the
    // warm front into the cold air it's coming to, for the cold front into the warm sector. Each front bends
    // back toward its far end and wobbles a little along it.
    static void Geometry(Low low, Vector2 rel, Vector2 ahead, Vector2 right, out float sw, out float dw, out float sc, out float dc)
    {
        float a = Vector2.Dot(rel, ahead), c = Vector2.Dot(rel, right);
        const float cw = 0.5735764f, sw55 = 0.8191520f; // cos, sin 55
        const float cc = -0.5735764f, sc125 = 0.8191520f; // cos, sin 125
        sw = a * cw + c * sw55;
        dw = a * sw55 - c * cw;
        sc = a * cc + c * sc125;
        dc = a * sc125 - c * cc;
        float uw = Mathf.Max(sw, 0f) / FrontLength, uc = Mathf.Max(sc, 0f) / FrontLength;
        dw += low.bendWarm * uw * uw + Wobble(uw, low.wobbleWarm);
        dc += low.bendCold * uc * uc + Wobble(uc, low.wobbleCold);
    }

    // The pressure (in m/s of wind it drives per m, times m): highs a dome, lows a bowl, each front a trough.
    static float Pressure(Vector2 xz, Systems s)
    {
        float p = 0f;
        for (int i = 0; i < s.highCount; i++)
        {
            var h = s.highs[i];
            float sigma = h.radius * 0.8f;
            p += 3f * sigma * h.strength * Mathf.Exp(-(xz - h.at).sqrMagnitude / (sigma * sigma));
        }
        for (int i = 0; i < s.lowCount; i++)
        {
            var low = s.lows[i];
            var rel = xz - low.at;
            if (rel.sqrMagnitude > Sq(Reach + 30000f)) continue;
            const float sigma = 40000f;
            p -= 7f * sigma * low.depth * Mathf.Exp(-rel.sqrMagnitude / (sigma * sigma));
            Geometry(low, rel, s.ahead, s.right, out float sw, out float dw, out float sc, out float dc);
            float ww = low.depth * S(-15000f, 0f, sw) * S(FrontLength, FrontLength - 20000f, sw);
            float wc = low.depth * S(-10000f, 0f, sc) * S(FrontLength, FrontLength - 20000f, sc);
            p += 5f * ww * Trough(dw) + 8f * wc * Trough(dc);
        }
        return p;
    }

    // A V-shaped trough along a front (its sides slope 1), rounded over half a kilometre and filling in
    // far from it, so a far front adds nothing.
    static float Trough(float d)
    {
        const float reach = 12000f;
        float soft = Mathf.Sqrt(d * d + 500f * 500f) - 500f;
        return -reach * Mathf.Exp(-soft / reach);
    }

    static float Sq(float v) => v * v;

    // 0 at a, 1 at b (either way round), smooth.
    static float S(float a, float b, float x)
    {
        float t = Mathf.Clamp01((x - a) / (b - a));
        return t * t * (3f - 2f * t);
    }

    // For a distance ahead x: 0 beyond outerStart, 1 from outerFull in to innerFull, 0 behind innerEnd.
    static float Band(float x, float outerStart, float outerFull, float innerFull, float innerEnd) =>
        S(outerStart, outerFull, x) * S(innerEnd, innerFull, x);

    // 1 in the middle, 0 at r = 1, smooth.
    static float Bump(float r) => r >= 1f ? 0f : (1f - r * r) * (1f - r * r);

    static int Slot(long i, long j)
    {
        unchecked { return (int)(i * 73856093L ^ j * 19349663L) & 0x3fffffff; }
    }

    // A front's wobble along its length (m), none at the low, up to about 2 km out along it.
    static float Wobble(float u, float phase) =>
        phase == 0f ? 0f : Mathf.Min(u * 4f, 1f) * (1400f * Mathf.Sin(u * 17f + phase) + 800f * Mathf.Sin(u * 41f + phase * 1.7f));

    // Smooth value noise tiling over [0,1)^2 with n cells.
    static float Lattice(float u, float v, int n, int seed)
    {
        float x = Mathf.Repeat(u, 1f) * n, y = Mathf.Repeat(v, 1f) * n;
        int x0 = Mathf.FloorToInt(x), y0 = Mathf.FloorToInt(y);
        float fx = x - x0, fy = y - y0;
        fx = fx * fx * (3f - 2f * fx);
        fy = fy * fy * (3f - 2f * fy);
        float V(int a, int b) => Seeded.Cell(seed, ((a % n) + n) % n, ((b % n) + n) % n, 40 + n);
        return Mathf.Lerp(Mathf.Lerp(V(x0, y0), V(x0 + 1, y0), fx), Mathf.Lerp(V(x0, y0 + 1), V(x0 + 1, y0 + 1), fx), fy);
    }
}
