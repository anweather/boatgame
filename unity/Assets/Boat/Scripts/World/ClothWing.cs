using UnityEngine;

// A wing of sailcloth and bamboo that one person hangs under (brief 334, docs/design/studies/334-a-wing-of-sailcloth/README.md): a true polar (lift and drag by how steep the cloth meets the air, the stall, the ground's help close over water), a body that hangs below and shifts, and nothing else to steer by: two hands on a bar, pulled in is steep and fast, pushed out is slow, a lean to a side banks it. Whoever sees the horizon comes level again without thinking of it, as soon as the hands ask for nothing (sees, 1); within a cloud nobody does, and the least lean winds itself in. It slides a little into every turn, so drops run across the cloth to the low side and a ribbon streams to the high one, which is all one has within a cloud. It never kills: too slow is a mush down into water or trees. Metres, seconds and radians, but for how steep the cloth meets the air, in degrees.
public enum WingStage { Afoot, Aloft, Skims, Down }

public enum WingEnd { None, Stood, RanTheWaves, Plunged, InTheTrees }

public sealed class ClothWing
{
    public const float Span = 9.2f, Area = 17f, Weighs = 24f, Body = 74f, Second = 70f, G = 9.81f;
    public const float AirAtSea = 1.225f, AirThins = 9300f;
    public const float LiftEach = 0.062f, NoLift = -3f, StallFrom = 15f, StallTo = 23f, Flat = 0.95f;
    public const float Bare = 0.115f, Induced = 0.088f, Torn = 1.15f, TornBare = 0.1f;
    public const float Pulled = 3.5f, Eased = 10f, Pushed = 26f, Answers = 0.45f;
    public const float Rolls = 0.42f, Leans = 0.4f, Winds = 0.075f, WindsTo = 0.32f, Levels = 0.55f, MostBank = 0.85f, OneHand = 0.4f, OneHandPulls = 0.14f, LookLeans = 0.12f;
    public const float Slides = 0.32f, SlidesIn = 1.1f, Holds = 3.4f;
    public const float RunMost = 6.4f, RunGathers = 4.2f, Head = 1.5f, WingOverHead = 0.9f;
    public const float SoftSink = 1.9f, SoftFast = 9.5f, SkimSlows = 3f, SkimEnds = 4.2f, StandsFast = 11f;

    public Vector3 at;
    public WingStage stage;
    public WingEnd end;
    public float fast, climb, heading, bank, slip, steep, load, foot, sinks, steps;
    public bool lent;

    public ClothWing(Vector3 at, float heading)
    {
        this.at = at;
        this.heading = heading;
        steep = Eased;
        load = Body;
        lent = true;
    }

    public static float Smooth(float from, float to, float x)
    {
        float t = Mathf.Clamp01((x - from) / (to - from));
        return t * t * (3f - 2f * t);
    }

    public static float AirAt(float overSea) => AirAtSea * Mathf.Exp(-Mathf.Max(0f, overSea) / AirThins);

    public static float Stalled(float steep) => Smooth(StallFrom, StallTo, steep);

    public static float LiftOf(float steep) => Mathf.Lerp(LiftEach * (steep - NoLift), Flat * Mathf.Sin(2f * steep * Mathf.Deg2Rad), Stalled(steep));

    public static float NearTheGround(float over)
    {
        float h = Mathf.Max(0f, over) / Span;
        return 1f - Mathf.Clamp01((1f - 1.32f * h) / (1.05f + 7.4f * h));
    }

    public static float DragOf(float steep, float over)
    {
        float lift = LiftOf(steep), s = Mathf.Sin(steep * Mathf.Deg2Rad);
        return Bare + Induced * lift * lift * NearTheGround(over) + Stalled(steep) * (Torn * s * s + TornBare);
    }

    public static float SteadySpeed(float steep, float load, float overSea)
    {
        float lift = LiftOf(steep), drag = DragOf(steep, 1000f);
        return Mathf.Sqrt(2f * (load + Weighs) * G / (AirAt(overSea) * Area * Mathf.Sqrt(lift * lift + drag * drag)));
    }

    public static float SteadySink(float steep, float load, float overSea)
    {
        float lift = LiftOf(steep), drag = DragOf(steep, 1000f);
        return SteadySpeed(steep, load, overSea) * drag / Mathf.Sqrt(lift * lift + drag * drag);
    }

    public static float Glide(float steep) => LiftOf(steep) / DragOf(steep, 1000f);

    public static float SteepFor(float pull) => pull >= 0f ? Mathf.Lerp(Eased, Pulled, Mathf.Clamp01(pull)) : Mathf.Lerp(Eased, Pushed, Mathf.Clamp01(-pull));

    public float Flutters => stage == WingStage.Aloft ? Mathf.Clamp01(Stalled(steep) + 0.6f * Smooth(13f, 20f, fast)) : 0f;

    public float DropsRun => slip * Holds / G;

    public float RibbonTo => -slip;

    public float Carried(float overSea) => Mathf.Clamp01(AirAt(overSea) * fast * fast * Area * LiftOf(steep) / (2f * (load + Weighs) * G));

    public Vector3 Way => new Vector3(Mathf.Sin(heading) * Mathf.Cos(climb), Mathf.Sin(climb), Mathf.Cos(heading) * Mathf.Cos(climb));

    public void Runs(float dt, float wish, float side, float floor, bool boards, Vector3 air, float overSea)
    {
        float into = -(air.x * Mathf.Sin(heading) + air.z * Mathf.Cos(heading));
        foot += Mathf.Clamp(wish * RunMost - foot, -9f * dt, RunGathers * dt);
        at += new Vector3(Mathf.Sin(heading) * foot + Mathf.Cos(heading) * side, 0f, Mathf.Cos(heading) * foot - Mathf.Sin(heading) * side) * dt;
        steps += Mathf.Abs(foot) * dt / 0.8f;
        fast = Mathf.Max(0f, foot + into);
        climb = 0f;
        steep = Eased;
        at.y = floor + Head;
        if (boards) return;
        stage = WingStage.Aloft;
    }

    public void Flies(float dt, float pull, float lean, float look, int hands, Vector3 air, float tilts, float sees, float over, float overSea)
    {
        float firm = hands >= 2 ? 1f : OneHand;
        steep += (SteepFor(pull * (hands >= 2 ? 1f : 0.6f)) - steep) * (1f - Mathf.Exp(-dt / Answers));
        float q = 0.5f * AirAt(overSea) * fast * fast * Area / (load + Weighs), lift = q * LiftOf(steep), drag = q * DragOf(steep, over + Head + WingOverHead), quick = Mathf.Clamp(0.45f + 0.055f * fast, 0.45f, 1.3f);
        float wants = Mathf.Clamp(lean + LookLeans * look, -1f, 1f) * firm;
        if (hands == 1) wants -= OneHandPulls;
        float rolls = Rolls * wants * quick * (1f - 0.6f * Stalled(steep)), room = Mathf.Clamp01((MostBank - Mathf.Abs(bank)) / 0.3f);
        if (rolls * bank > 0f) rolls *= room;
        float still = 1f - Mathf.Clamp01(Mathf.Abs(lean) / 0.25f), own = Mathf.Lerp(Winds * Mathf.Clamp01((WindsTo - Mathf.Abs(bank)) / 0.15f), -Levels * still, sees);
        bank = Mathf.Clamp(bank + (rolls + own * bank + tilts) * dt, -MostBank, MostBank);
        slip += (Slides * Mathf.Sin(bank) - slip) * (1f - Mathf.Exp(-dt / SlidesIn));
        float speed = Mathf.Max(fast, 3f);
        fast = Mathf.Clamp(fast - (drag + G * Mathf.Sin(climb)) * dt, 1f, 32f);
        climb = Mathf.Clamp(climb + (lift * Mathf.Cos(bank) - G * Mathf.Cos(climb)) / speed * dt, -1.35f, 0.9f);
        heading += lift * Mathf.Sin(bank) / (speed * Mathf.Max(0.3f, Mathf.Cos(climb))) * dt;
        var goes = Way * fast + air;
        sinks = -goes.y;
        at += goes * dt;
    }

    public void Meets(float dt, float surface, bool water, bool trees, Vector3 air)
    {
        if (stage == WingStage.Skims)
        {
            fast = Mathf.Max(0f, fast - SkimSlows * dt);
            bank *= Mathf.Exp(-dt * 3f);
            climb = 0f;
            var on = Way * fast + new Vector3(air.x, 0f, air.z);
            at += on * dt;
            at.y = surface + Head - 0.12f;
            steps += on.magnitude * dt / 0.9f;
            if (fast <= 1f || new Vector2(on.x, on.z).magnitude < SkimEnds) Ends(WingEnd.RanTheWaves);
            return;
        }
        if (stage != WingStage.Aloft || at.y - Head > surface) return;
        at.y = surface + Head;
        float over = OverGround(air);
        if (trees) Ends(WingEnd.InTheTrees);
        else if (sinks > SoftSink || Mathf.Abs(bank) > 0.5f || (water ? over > SoftFast + 4f : over > StandsFast)) Ends(water ? WingEnd.Plunged : WingEnd.InTheTrees);
        else if (water) stage = WingStage.Skims;
        else Ends(WingEnd.Stood);
    }

    public float OverGround(Vector3 air)
    {
        var goes = Way * fast + air;
        return Mathf.Sqrt(goes.x * goes.x + goes.z * goes.z);
    }

    void Ends(WingEnd how)
    {
        stage = WingStage.Down;
        end = how;
        fast = 0f;
        lent = how == WingEnd.Stood;
    }
}
