using UnityEngine;

// A raft on the sand (#1705, behind -pulled-up, off), as plain sums that the game and the core both run: two hands on her and a walk up the beach bring her in tugs; once her lower end lies clear of the common wash she drops over the ridge her bow has pushed up, the hands let go, and she lies there until hands take her down again, whatever the sea does. Left with the waves still lifting her she knocks and slips a hand's breadth with each, for a minute at least, before the sea has her; held by neither, she is an ordinary boat and the physics has her, but that one drifting alone off an island whose crew is ashore sets off round it too.
public sealed class PulledUp
{
    public const string Flag = "-pulled-up";
    public static readonly bool On = CommandLine.Has(Flag);

    public enum Lies : byte { Free, Heaved, Up, Taken }

    public const float Clear = 0.45f, LiesAt = 0.8f, Tug = 1f, Comes = 0.45f, Stride = 0.75f, WetCosts = 0.3f, Downhill = 1.5f, MostHands = 2f, Steepest = 0.7f, SandEnds = 0.02f, LeastHigh = 0.08f, DrySand = 4f;
    public const float Ridge = 0.12f, Drops = 0.25f, DriesIn = 600f, FloatPull = 450f, Wading = 1f, HoldsAfloat = 900f, SetsOff = 45f, Deep = 1.4f, ThudsAfter = 0.5f;
    public const float Slip = 0.1f, WaveAtLeast = 1.6f, WaveOver = 0.04f, MeanOver = 8f, WarnsFor = 60f, WarnsWaves = 8, Forgets = 60f, HoldsBy = 3f, HoldsTurn = 2f, HoldsAtMost = 6f, NeverPast = 0.5f, DugIn = 0.6f, SameWeight = 1f;

    public readonly struct Sand
    {
        public readonly System.Func<Vector2, float> bed, sea;
        public readonly System.Func<Vector2, bool> blocked;
        public readonly float level, floats;

        public Sand(System.Func<Vector2, float> bed, System.Func<Vector2, float> sea, float level, float floats, System.Func<Vector2, bool> blocked = null) =>
            (this.bed, this.sea, this.level, this.floats, this.blocked) = (bed, sea, level, floats, blocked);

        public Vector2 Seaward(Vector2 at)
        {
            const float e = 2f;
            var down = new Vector2(bed(at - Vector2.right * e) - bed(at + Vector2.right * e), bed(at - Vector2.up * e) - bed(at + Vector2.up * e));
            return down.sqrMagnitude > 1e-6f ? down.normalized : Vector2.zero;
        }
    }

    readonly float length, beam, depth;

    public PulledUp(BoatDesign d) => (length, beam, depth) = (d.length, d.beam, d.depth);

    public static bool Can(BoatDesign d) => d.awash;

    public float Floats(HullWater water, float mass)
    {
        if (!water.Loaded) return 0f;
        if (Mathf.Abs(mass - weighed) > SameWeight) (weighed, floats) = (mass, water.Afloat(mass));
        return floats;
    }

    public Lies Now { get; private set; }
    public Vector3 At { get; private set; }
    public Quaternion Turned { get; private set; } = Quaternion.identity;
    public float Wet { get; private set; } = 1f;
    public int Tugs { get; private set; }
    public int Knocks { get; private set; }
    public int Thuds { get; private set; }
    public float HalfInFor { get; private set; }
    public bool Slipping { get; private set; }
    public bool Kinematic => Now is Lies.Heaved or Lies.Up;

    Vector2 at, stride, lie;
    float yaw, tug = Tug, begun = Tug, drop, adrift, sinceWave = Forgets, slipped, lieYaw;
    int waves;
    bool uphill, wasLifted, dropped, already;
    float meanWater, weighed, floats;

    public static float StrideFor(int people, float wet, float grade)
    {
        float s = Stride * Mathf.Min(people, MostHands) * (1f - WetCosts * wet);
        return grade < 0f ? s * Downhill : s / (1f + 2f * grade);
    }

    public bool Enough(Vector2 at, Vector2 way, in Sand sand)
    {
        float here = sand.bed(at) - sand.level;
        float lower = LowerEnd(at, sand);
        if (lower >= Clear || lower >= LeastHigh && sand.bed(at + sand.Seaward(at) * (length * 0.5f + DrySand)) >= sand.level) return true;
        return here >= LeastHigh && sand.bed(at + way * 2f) - sand.level < here + SandEnds;
    }

    float LowerEnd(Vector2 at, in Sand sand) => sand.bed(at + sand.Seaward(at) * (length * 0.5f)) - sand.level;

    bool OnSand(Vector2 p, Vector2 ahead, float underside, in Sand sand)
    {
        var across = new Vector2(ahead.y, -ahead.x);
        for (int z = -1; z <= 1; z++)
            for (int x = -1; x <= 1; x++)
                if (sand.bed(p + ahead * (z * length * 0.48f) + across * (x * beam * 0.45f)) > underside - 0.06f) return true;
        return false;
    }

    static Vector2 Ahead(float yaw) => new(Mathf.Sin(yaw * Mathf.Deg2Rad), Mathf.Cos(yaw * Mathf.Deg2Rad));

    float Rests(Vector2 p, in Sand sand) => Now == Lies.Up ? sand.bed(p) + depth : Mathf.Max(sand.bed(p) + depth, sand.sea(p) + sand.floats);

    public (Vector3 at, Quaternion turned) Pose(Vector2 p, float yaw, in Sand sand, float bowLift = 0f)
    {
        var ahead = Ahead(yaw);
        var across = new Vector2(ahead.y, -ahead.x);
        float bow = Rests(p + ahead * (length * 0.45f), sand) + bowLift, stern = Rests(p - ahead * (length * 0.45f), sand);
        float starboard = Rests(p + across * (beam * 0.45f), sand), port = Rests(p - across * (beam * 0.45f), sand), middle = Rests(p, sand) + bowLift * 0.5f;
        var along = new Vector3(ahead.x * length * 0.9f, bow - stern, ahead.y * length * 0.9f);
        var beside = new Vector3(across.x * beam * 0.9f, starboard - port, across.y * beam * 0.9f);
        return (new Vector3(p.x, Mathf.Max((bow + stern) * 0.5f, middle - 0.03f), p.y), Quaternion.LookRotation(along, Vector3.Cross(along, beside)));
    }

    public static float YawOf(Quaternion turned)
    {
        var f = turned * Vector3.forward;
        return Mathf.Atan2(f.x, f.z) * Mathf.Rad2Deg;
    }

    public Vector3 Step(Vector3 position, Quaternion rotation, int people, Vector2 way, in Sand sand, float dt, Vector3 going = default)
    {
        if (!Kinematic)
        {
            at = new Vector2(position.x, position.z);
            yaw = YawOf(rotation);
        }
        bool pulls = people > 0 && way.sqrMagnitude > 0.04f;
        bool heaved = people > 0 && !Kinematic, aground = Kinematic || heaved && OnSand(at, Ahead(yaw), position.y - depth, sand);
        Wet = Mathf.MoveTowards(Wet, Now == Lies.Up ? 0f : 1f, dt / (Now == Lies.Up ? DriesIn : 5f));
        if (pulls) way.Normalize();
        begun += dt;
        if (heaved && (!aground || begun < Tug))
        {
            Now = Lies.Free;
            var to = pulls ? way * Wading : Vector2.zero;
            return Vector3.ClampMagnitude(new Vector3(to.x - going.x, 0f, to.y - going.z) * HoldsAfloat, FloatPull * Mathf.Min(people, MostHands));
        }
        if (tug >= Tug && pulls) Begin(way, people, sand);
        bool comes = Now == Lies.Heaved;
        if (comes) Heave(pulls, sand, dt);
        if (comes && Kinematic) (At, Turned) = Pose(at, yaw, sand, drop * Ridge);
        return Vector3.zero;
    }

    void Begin(Vector2 way, int people, in Sand sand)
    {
        float grade = (sand.bed(at + way) - sand.bed(at - way)) * 0.5f;
        var by = way * StrideFor(people, Wet, grade);
        if (grade > Steepest || sand.blocked != null && sand.blocked(at + by + way * (length * 0.5f))) return;
        uphill = grade >= 0f;
        already = dropped && Enough(at, way, sand);
        stride = by;
        Now = Lies.Heaved;
        tug = begun = 0f;
        Tugs++;
    }

    void Heave(bool pulls, in Sand sand, float dt)
    {
        if (tug >= Tug)
        {
            if (!pulls) Now = Enough(at, stride.normalized, sand) ? Lies.Up : Lies.Free;
            return;
        }
        float was = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(tug / Comes));
        tug += dt;
        at += stride * (Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(tug / Comes)) - was);
        bool enough = uphill && !already && Enough(at, stride.normalized, sand);
        drop = enough ? Mathf.Clamp01((ThudsAfter + Drops - tug) / Drops) : uphill && !already ? Mathf.Clamp01(tug / Comes) * Mathf.Clamp01((LowerEnd(at, sand) + 0.5f) / (Clear + 0.5f)) : 0f;
        if (enough && tug >= ThudsAfter + Drops)
        {
            Thuds++;
            dropped = true;
            drop = 0f;
            tug = Tug;
            Now = Lies.Up;
        }
        else if (!uphill && sand.bed(at) + depth < sand.sea(at) + sand.floats) Free();
    }

    void Free()
    {
        Now = Lies.Free;
        tug = Tug;
        drop = 0f;
        dropped = false;
        Forget();
    }

    void Forget()
    {
        HalfInFor = slipped = 0f;
        waves = 0;
        sinceWave = Forgets;
        Slipping = false;
    }

    public (Vector3 push, float turn) HalfIn(Vector3 position, Quaternion rotation, Vector3 going, float turning, bool alone, bool aground, bool neverTaken, in Sand sand, float dt)
    {
        if (Now != Lies.Free) return default;
        if (!alone || !aground && !Slipping)
        {
            Forget();
            return default;
        }
        var here = new Vector2(position.x, position.z);
        if (!Slipping)
        {
            Slipping = true;
            lie = here;
            lieYaw = YawOf(rotation);
            wasLifted = true;
            meanWater = sand.sea(End(here, sand));
        }
        float water = sand.sea(End(here, sand));
        meanWater = Mathf.Lerp(meanWater, water, dt / MeanOver);
        bool lifted = water > meanWater + WaveOver && water > position.y - depth;
        sinceWave += dt;
        if (waves > 0) HalfInFor += dt;
        if (lifted && !wasLifted && (waves == 0 || sinceWave >= WaveAtLeast))
        {
            waves++;
            sinceWave = 0f;
            Knocks++;
            if (!neverTaken || slipped < NeverPast)
            {
                slipped += Slip;
                lie += sand.Seaward(here) * Slip;
            }
        }
        wasLifted = lifted;
        if (sinceWave > Forgets && waves > 0)
        {
            Forget();
            return default;
        }
        if (!neverTaken && HalfInFor >= WarnsFor && waves >= WarnsWaves)
        {
            Forget();
            Now = Lies.Taken;
            return default;
        }
        var back = Vector2.ClampMagnitude((lie - here) * HoldsBy * HoldsBy - new Vector2(going.x, going.z) * (2f * HoldsBy), HoldsAtMost);
        float turn = Mathf.Clamp(Mathf.DeltaAngle(YawOf(rotation), lieYaw) * Mathf.Deg2Rad * HoldsTurn * HoldsTurn - turning * 2f * HoldsTurn, -4f, 4f);
        return (new Vector3(back.x, 0f, back.y), turn);
    }

    Vector2 End(Vector2 here, in Sand sand) => here + sand.Seaward(here) * (length * 0.4f);

    public bool GoesRound(bool alone, bool aground, bool swimmerNear, Vector2 here, in Sand sand, float dt)
    {
        bool taken = Now == Lies.Taken;
        if (!alone || Kinematic || !taken && (aground || swimmerNear))
        {
            adrift = 0f;
            return false;
        }
        adrift += dt;
        if (adrift < SetsOff && !(taken && sand.level - sand.bed(here) >= Deep)) return false;
        adrift = 0f;
        return true;
    }

    public static Vector3 StoneFollows(Vector3 stone, Vector3 post, float line, System.Func<Vector2, float> bed)
    {
        var off = new Vector2(stone.x - post.x, stone.z - post.z);
        float reach = Mathf.Max(0.3f, Mathf.Sqrt(Mathf.Max(0f, line * line - (post.y - stone.y) * (post.y - stone.y))));
        if (off.magnitude <= reach) return stone;
        var to = new Vector2(post.x, post.z) + off.normalized * reach;
        return new Vector3(to.x, bed(to) + 0.15f, to.y);
    }

    public static bool StoneDugIn(float stoneBed, float level) => stoneBed > level - DugIn;

    public void Lay(Lies lies, Vector3 position, Quaternion rotation)
    {
        Free();
        at = new Vector2(position.x, position.z);
        yaw = YawOf(rotation);
        Now = lies == Lies.Heaved ? Lies.Free : lies;
        dropped = Now == Lies.Up;
        (At, Turned) = (position, rotation);
    }
}
