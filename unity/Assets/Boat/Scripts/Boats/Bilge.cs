using UnityEngine;

// The water in the bottom of a hull (docs/design/IDEAS.md: "water in the boat is real mass"). It comes in
// over the side wherever the gunwale dips under the sea (heeled too far, or a wave higher than the
// side), and through leaky seams. It's mass: the boat sits lower and sluggish. It runs to the low
// side and sloshes there (the free-surface effect, which is why a little water makes a boat tippy),
// lagging the boat by its own natural period. Bailing scoops it out. Full, the boat is swamped: it
// floats awash, held up by its wood and crew, and can't sail. A raft (awash) never holds any.
//
// Plain C# (T14, in the core): Boat runs it each physics step on its body (IBody) with the hull's depths (HullWater) from the step before.
public class Bilge
{
    const float WaterDensity = 1025f, Gravity = 9.81f;
    public const float HullHolds = 1.2f, FoughtShare = 0.75f, DeckedShare = 0.25f;

    // Over a gunwale under the water by h, a side of length b passes Q = Cd (2/3) sqrt(2g) b h^1.5
    // (a sharp-crested weir, Cd about 0.62).
    const float Weir = 0.62f * 2f / 3f * 4.429f;

    /// <summary>Water in the hull (m^3).</summary>
    public float Water { get; private set; }

    /// <summary>The most it can hold (m^3): full, the boat floats awash.</summary>
    public float Hold { get; }

    /// <summary>The water coming in over the side and through the seams (m^3/s), last step.</summary>
    public float Inflow { get; private set; }

    /// <summary>The water bailed out (m^3/s), last step.</summary>
    public float Outflow { get; private set; }

    /// <summary>How many of the crew are bailing.</summary>
    public int bailers;

    /// <summary>One scoop of a bucket (m^3), and a scoop every so many seconds.</summary>
    public float scoop = Bucket, scoopPeriod = 1.3f;
    public const float Bucket = 0.008f;
    public int pumpers;
    public float pumpStroke;

    public bool Swamped => Hold > 0f && Water >= Hold * 0.95f;
    public float Fill => Hold > 0f ? Water / Hold : 0f;

    /// <summary>Where the water's middle is now (local).</summary>
    public Vector3 Centre { get; private set; }

    /// <summary>How deep the water is in the bottom of the hull, about (m).</summary>
    public float Depth => floored ? Water / (floorWidth * floorLength) : Water / tankArea;

    public bool Floored => floored;
    public float DownTheHatch { get; } = 1f;

    public float sloshes = Sloshes;
    public const float Sloshes = 0.8f;
    public float FloorY => floorY;
    public float FloorWidth => floorWidth;
    public float FloorLength => floorLength;
    public float FloorMiddleZ => floorMiddle;
    public Vector3 FloorWetAt { get; private set; }
    public Vector3 SurfacePoint { get; private set; }

    public float DeepestOverFloor(Vector3 down)
    {
        if (!floored || Water <= 1e-5f) return 0f;
        float level = Mathf.Max(-down.y, 0.1f);
        float tx = Mathf.Abs(down.x) / level, tz = Mathf.Abs(down.z) / level, h = Depth;
        float across = Rise(Water, floorWidth, floorLength, tx), along = Rise(Water, floorLength, floorWidth, tz);
        return Mathf.Max(h, Mathf.Max(across, along));
    }

    static float Rise(float water, float width, float length, float slope)
    {
        float h = water / (width * length);
        if (slope < 1e-4f) return h;
        float full = width * slope * 0.5f;
        if (h >= full) return h + full;
        return Mathf.Sqrt(2f * water * slope / length);
    }

    /// <summary>The water's surface (local height), and how wide and long it is there, about (m): for drawing it.</summary>
    public (float height, float width, float length) Surface
    {
        get
        {
            float y = Mathf.Min(Centre.y + 0.6f * Depth, 0f);
            float across = Mathf.Sqrt(Mathf.Max(0f, 1f - y * y / (design.depth * design.depth)));
            return (y, tankBeam * across, tankLength * 1.2f * Mathf.Sqrt(across));
        }
    }

    readonly BoatDesign design;
    readonly int[] port, starboard;
    readonly float tankLength, tankBeam, tankArea, bottom;
    readonly bool floored;
    readonly float floorY, floorWidth, floorLength, floorMiddle;
    Vector2 shift, shiftSpeed; // the water's middle off the centreline (x across, y along) and how fast it moves
    Vector3 lastVelocity;
    bool started;
    float scoopClock, pumpClock;
    // A boat just put in the water (or put back) bobs down before it floats: that isn't water shipped.
    float launching = 3f;

    /// <summary>The water's weight (kg): Boat adds it to the body, at Centre.</summary>
    public float Mass => Water * WaterDensity;

    float Lift(int hands, float stroke, float clock, float dt)
    {
        if (hands <= 0) return 0f;
        clock += dt * hands;
        while (clock >= scoopPeriod)
        {
            clock -= scoopPeriod;
            float out_ = Mathf.Min(stroke, Water);
            Water -= out_;
            Outflow += out_ / dt;
        }
        return clock;
    }

    public Bilge(BoatDesign d, HullWater hull)
    {
        design = d;
        pumpStroke = d.pumpStroke;
        (port, starboard) = HullPlan.Gunwale();
        // Full, the hull's own volume holds up its weight and the water's: it floats awash.
        Hold = d.awash || d.shedsWater ? 0f : Mathf.Max(0f, hull.Volume - d.mass / WaterDensity);
        // Inside, the water lies in something like a box: not quite the beam, a share of the length
        // (the ends are fine), as deep as the hull.
        tankBeam = d.beam * 0.75f;
        tankLength = d.length * (d.endSharpness > 0f ? 0.6f : 0.9f);
        tankArea = Mathf.Max(hull.Volume / Mathf.Max(d.depth, 0.05f), 0.05f);
        bottom = -d.depth * 0.85f;
        floored = d.levels;
        if (floored)
        {
            floorY = ShipPlan.LowerDeck;
            floorLength = ShipPlan.LowerFore - ShipPlan.LowerAft;
            floorMiddle = (ShipPlan.LowerFore + ShipPlan.LowerAft) * 0.5f;
            float sum = 0f;
            const int n = 16;
            for (int k = 0; k < n; k++) sum += 2f * (HullPlan.HalfWidthAt(ShipPlan.Lines, Mathf.Lerp(ShipPlan.LowerAft, ShipPlan.LowerFore, (k + 0.5f) / n), floorY) - ShipPlan.Wall);
            floorWidth = sum / n;
            bottom = floorY;
            DownTheHatch = DeckedShare;
        }
        Centre = new Vector3(0f, bottom, floored ? floorMiddle : 0f);
    }

    public void Step(IBody body, HullWater hull, float dt)
    {
        if (Hold <= 0f) return;
        launching -= dt;

        // In: over each stretch of gunwale that's under the sea, and through the seams.
        float q = (design.leak + holed + fought) * 0.001f + ported;
        Broke = 0f;
        if (launching <= 0f && Vector3.Dot(body.Up, Vector3.up) > 0f)
        {
            q += (OverTheSide(hull, port) + OverTheSide(hull, starboard)) * DownTheHatch;
            if (hull.Breaking)
            {
                var outward = body.TransformDirection(Vector3.right);
                Broke = BrokenAboard(hull, port, -outward) + BrokenAboard(hull, starboard, outward);
                q += Broke;
            }
        }
        Inflow = q;
        Water = Mathf.Min(Hold, Water + q * dt);

        // Out: a bucket at a time, on a steady stroke (D2: no chance). It can't scoop a puddle.
        Outflow = 0f;
        bool deep = Water > tankArea * 0.01f;
        scoopClock = Lift(deep ? bailers : 0, scoop, scoopClock, dt);
        pumpClock = Lift(deep && pumpStroke > 0f ? pumpers : 0, pumpStroke, pumpClock, dt);

        // Capsized: it pours out.
        if (Vector3.Dot(body.Up, Vector3.up) < -0.2f) Water = Mathf.Max(0f, Water - 0.5f * dt);

        Slosh(body, dt);
    }

    public float Broke { get; private set; }

    public static float Facing(Vector3 outward, Vector3 crest)
    {
        outward.y = 0f;
        crest.y = 0f;
        if (outward.sqrMagnitude < 1e-6f || crest.sqrMagnitude < 1e-6f) return 0f;
        return Mathf.Max(0f, -Vector3.Dot(outward.normalized, crest.normalized));
    }

    float BrokenAboard(HullWater hull, int[] side, Vector3 outward)
    {
        float facing = Mathf.Pow(Facing(outward, hull.CrestVelocity), hull.Square);
        if (facing <= 0f) return 0f;
        float q = 0f;
        for (int i = 0; i + 1 < side.Length; i++)
        {
            float b = (hull.BreakingOf(side[i]) + hull.BreakingOf(side[i + 1])) * 0.5f;
            if (b <= 0f) continue;
            float over = -(hull.DepthOf(side[i]) + hull.DepthOf(side[i + 1])) * 0.5f;
            if (over > hull.Reach) continue;
            q += hull.Inflow * Vector3.Distance(hull.CornerOf(side[i]), hull.CornerOf(side[i + 1])) * b * facing;
        }
        return q;
    }

    float OverTheSide(HullWater hull, int[] side)
    {
        float q = 0f;
        for (int i = 0; i + 1 < side.Length; i++)
        {
            float a = Mathf.Max(hull.DepthOf(side[i]), 0f), b = Mathf.Max(hull.DepthOf(side[i + 1]), 0f);
            if (a <= 0f && b <= 0f) continue;
            float h = (a + b) * 0.5f;
            float length = Vector3.Distance(hull.CornerOf(side[i]), hull.CornerOf(side[i + 1]));
            q += Weir * length * h * Mathf.Sqrt(h);
        }
        return q;
    }

    // The water runs to the low point of the hull. Across, the section is near an ellipse (half the beam
    // by the depth): tilted by an angle a, its lowest point is where its side lies level,
    // tan(theta) = (half beam / depth) tan(a), so the water climbs the low side the way a weight hung
    // from the gunwale would swing (the free-surface effect: a little water makes a boat tippier).
    // Along, it runs down the rocker to the low end. A deeper pool's middle sits nearer the centre.
    // It gets there at its own sloshing rate (a pendulum as long as the depth across, a shallow tank
    // along), so it surges when the boat stops short and sloshes back when it rolls. "Down" is gravity
    // less the boat's own acceleration.
    void Slosh(IBody body, float dt)
    {
        var v = body.Velocity;
        var accel = started ? (v - lastVelocity) / dt : Vector3.zero;
        lastVelocity = v;
        started = true;
        if (Water <= 1e-5f)
        {
            shift = shiftSpeed = Vector2.zero;
            Centre = new Vector3(0f, bottom, floored ? floorMiddle : 0f);
            FloorWetAt = SurfacePoint = Centre;
            return;
        }
        if (floored)
        {
            OnTheFloor(body, accel, dt);
            return;
        }

        var down = body.InverseTransformDirection(body.Gravity - accel);
        float level = Mathf.Max(-down.y, 0.1f);
        float halfBeam = tankBeam * 0.5f, deep = design.depth;
        float h = Mathf.Max(Water / tankArea, 0.005f);
        float pool = 1f - Mathf.Clamp01(0.6f * h / deep); // a deep pool's middle is nearer the centre
        float theta = Mathf.Atan(halfBeam / deep * (down.x / level));
        float rocker = design.endSharpness > 0f ? 0.35f : 0f;
        float along = rocker > 0f
            ? (down.z / level) * design.length * design.length / (2.8f * rocker / 0.35f * deep)
            : Mathf.Sign(down.z) * tankLength;
        var target = new Vector2(
            halfBeam * Mathf.Sin(theta) * pool,
            Mathf.Clamp(along * pool, -tankLength / 3f, tankLength / 3f));
        float wx = Mathf.Sqrt(Gravity / deep), wz = Mathf.PI / tankLength * Mathf.Sqrt(Gravity * h);
        const float damping = 0.15f;
        shiftSpeed.x += (wx * wx * (target.x - shift.x) - 2f * damping * wx * shiftSpeed.x) * dt;
        shiftSpeed.y += (wz * wz * (target.y - shift.y) - 2f * damping * wz * shiftSpeed.y) * dt;
        shift += shiftSpeed * dt;
        float side = halfBeam * pool;
        shift.x = Mathf.Clamp(shift.x, -side, side);
        shift.y = Mathf.Clamp(shift.y, -tankLength / 3f, tankLength / 3f);
        // On the ellipse, as high up the side as it has swung.
        float s = side > 0f ? shift.x / side : 0f;
        Centre = new Vector3(shift.x, -deep * pool * Mathf.Sqrt(Mathf.Max(0f, 1f - s * s)), shift.y);
    }

    public void Still(Vector3 downLocal)
    {
        if (!floored) return;
        if (Water <= 1e-5f)
        {
            Centre = FloorWetAt = SurfacePoint = new Vector3(0f, bottom, floorMiddle);
            return;
        }
        float level = Mathf.Max(-downLocal.y, 0.1f);
        float sx = downLocal.x / level, sz = downLocal.z / level;
        shift = new Vector2(Pool(Water, floorWidth, floorLength, sx).shift, Pool(Water, floorLength, floorWidth, sz).shift);
        shiftSpeed = Vector2.zero;
        Lay(sx, sz);
    }

    void OnTheFloor(IBody body, Vector3 accel, float dt)
    {
        var down = body.InverseTransformDirection(body.Gravity - accel);
        float level = Mathf.Max(-down.y, 0.1f);
        float sx = down.x / level, sz = down.z / level;
        var (x, yx, wetX) = Pool(Water, floorWidth, floorLength, sx);
        var (z, yz, wetZ) = Pool(Water, floorLength, floorWidth, sz);
        var target = new Vector2(x, z);
        float h = Mathf.Max(Depth, 0.005f);
        float wx = Mathf.PI / floorWidth * Mathf.Sqrt(Gravity * h), wz = Mathf.PI / floorLength * Mathf.Sqrt(Gravity * h);
        const float damping = 0.3f;
        shiftSpeed.x += (wx * wx * (target.x - shift.x) - 2f * damping * wx * shiftSpeed.x) * dt;
        shiftSpeed.y += (wz * wz * (target.y - shift.y) - 2f * damping * wz * shiftSpeed.y) * dt;
        shift += shiftSpeed * dt;
        Lay(sx, sz);
    }

    void Lay(float sx, float sz)
    {
        var (_, yx, wetX) = Pool(Water, floorWidth, floorLength, sx);
        var (_, yz, wetZ) = Pool(Water, floorLength, floorWidth, sz);
        shift.x = Mathf.Clamp(shift.x, -floorWidth * 0.5f, floorWidth * 0.5f);
        shift.y = Mathf.Clamp(shift.y, -floorLength * 0.5f, floorLength * 0.5f);
        Centre = new Vector3(shift.x * sloshes, floorY + Mathf.Min(Mathf.Max(yx, yz), -floorY), floorMiddle + shift.y * sloshes);
        FloorWetAt = new Vector3(wetX, floorY, floorMiddle + wetZ);
        bool fullAcross = wetX == 0f, fullAlong = wetZ == 0f;
        SurfacePoint = fullAcross && fullAlong ? new Vector3(0f, floorY + Depth, floorMiddle)
            : !fullAcross && (fullAlong || Mathf.Abs(sx) * floorWidth >= Mathf.Abs(sz) * floorLength) ? new Vector3(wetX, floorY, floorMiddle) : new Vector3(0f, floorY, floorMiddle + wetZ);
    }

    static (float shift, float up, float wet) Pool(float water, float width, float length, float slope)
    {
        float h = water / (width * length);
        float s = Mathf.Abs(slope), sign = Mathf.Sign(slope);
        if (s < 1e-4f) return (0f, h * 0.5f, 0f);
        if (h >= width * s * 0.5f) return (sign * width * width * s / (12f * h), h * 0.5f, 0f);
        float b = Mathf.Sqrt(2f * water / (length * s));
        return (sign * (width * 0.5f - b / 3f), b * s / 3f, sign * (width * 0.5f - b));
    }

    /// <summary>Water in from somewhere else (a wave breaking aboard, a test), m^3.</summary>
    public void Pour(float volume) => Water = Mathf.Clamp(Water + volume, 0f, Hold);

    /// <summary>Empty it (the boat was put back at its start).</summary>
    /// <summary>Water coming in through holes knocked in the hull (litres a second): Boat.Strike adds to it.</summary>
    public float holed;
    public float ported;
    public float fought;

    public static float HoledBy(float struckBy) => struckBy <= HullHolds ? 0f : Mathf.Min((struckBy - HullHolds) * (struckBy - HullHolds) * 0.5f, 12f);

    public float FullCrewBails => Mathf.Max(1, design.rowers) * scoop / scoopPeriod * 1000f;

    public float FoughtMost => Mathf.Max(0f, FoughtShare * FullCrewBails - design.leak);

    public void Fought(float litres)
    {
        if (Hold > 0f) fought = Mathf.Min(fought + Mathf.Max(0f, litres), FoughtMost);
    }

    /// <summary>The water in it as another machine has it (a copy of its boat).</summary>
    public void Show(float water) => Water = Mathf.Clamp(water, 0f, Mathf.Max(Hold, 0f));

    public void Empty()
    {
        holed = 0f;
        fought = 0f;
        Water = 0f;
        shift = shiftSpeed = Vector2.zero;
        started = false;
        launching = 3f;
    }
}
