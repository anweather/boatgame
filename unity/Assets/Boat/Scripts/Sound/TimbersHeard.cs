using UnityEngine;

// A boat's wood and rope working, heard (-ears): each part holds by its grip while its load grows and slips when the load has moved farther than the grip, so it groans by what strains it, at the roll's own pace and never in step with its neighbour; what is close to breaking is louder (StrainSign's warning).
public struct Stick
{
    public float grip, again, held, rate, before, since;
    public bool known;

    public Stick(float grip, float again) : this()
    {
        this.grip = grip;
        this.again = since = again;
    }

    public float Slip(float load, float dt, float eased = 1f)
    {
        if (!known)
        {
            known = true;
            held = before = load;
            return 0f;
        }
        rate = Mathf.Lerp(rate, Mathf.Abs(load - before) / dt, 1f - Mathf.Exp(-dt / 0.08f));
        before = load;
        since += dt;
        float moved = Mathf.Abs(load - held);
        if (moved < grip * eased) return 0f;
        held = load;
        if (since < again) return 0f;
        since = 0f;
        return eased * Mathf.Clamp01(0.3f + 0.7f * rate / (grip * QuickSlips));
    }

    public const float QuickSlips = 3.5f;
}

public struct TimberLoads
{
    public float roll, pitch, twistRate, mast, mastSign, boom, sheet, rudder, sternFlow;
    public float working;
    public float[] corners;
}

public sealed class TimbersHeard
{
    public const int Lashings = 4, Frames = 9;
    public const float FrameLag = 0.17f, LashingGrip = 0.12f, FrameGrip = 3.2f, MastGrip = 0.09f, YardGrip = 7f, SheetGrip = 0.22f, OarGrip = 7f;
    public const float LashingAgain = 2.6f, FrameAgain = 4.4f, MastAgain = 3.4f, YardAgain = 4.3f, SheetAgain = 2.9f, OarAgain = 3.7f;
    public const float KnockFrom = 0.55f, KnockAgain = 2.1f, Kept = 3f, CreepsBy = 0.12f, Easiest = 0.3f, WorksAt = 0.3f;
    static readonly float[] uneven = { 1f, 1.31f, 0.83f, 1.57f, 1.13f, 0.91f, 1.43f, 1.07f, 1.23f };

    readonly Stick[] lashings = new Stick[Lashings], frames = new Stick[Frames];
    Stick mast = new(MastGrip, MastAgain), yard = new(YardGrip, YardAgain), sheet = new(SheetGrip, SheetAgain), oar = new(OarGrip, OarAgain);
    readonly float[] past = new float[(int)(Kept * PastRate)];
    const float PastRate = 40f;
    int pastAt = -1;
    double pastFrom;
    float racking;
    double knocked = -10;
    float most, creeping;

    public TimbersHeard()
    {
        for (int i = 0; i < Lashings; i++) lashings[i] = new Stick(LashingGrip * uneven[i], LashingAgain * uneven[i]);
        for (int i = 0; i < Frames; i++) frames[i] = new Stick(FrameGrip * uneven[i], FrameAgain * uneven[i]);
    }

    public void Step(TimberLoads l, Matrix4x4 world, float length, float beam, float mastForward, bool logs, double now, float dt, EarShots shots)
    {
        if (logs)
        {
            Lash(l, world, length, beam, now, dt, shots);
            KnockTogether(l, world, now, dt, shots);
        }
        else Frame(l, world, length, beam, now, dt, shots);
        float sign = 1f + 2.2f * l.mastSign;
        mast.again = MastAgain * (1f - 0.75f * l.mastSign);
        creeping += CreepsBy * l.mastSign * dt;
        float slip = mast.Slip(l.mast + 0.012f * l.roll + creeping, dt);
        if (slip > 0f) shots.Add(EarSound.Mast, world.MultiplyPoint3x4(new Vector3(0f, 0.7f, mastForward)), 0.3f * slip * sign, 1.05f - 0.2f * l.mastSign, now);
        slip = yard.Slip(l.boom + 0.8f * l.pitch, dt);
        if (slip > 0f) shots.Add(EarSound.Yard, world.MultiplyPoint3x4(new Vector3(0f, 3.4f, mastForward)), 0.26f * slip, 1.1f, now, 0.06f);
        slip = sheet.Slip(l.sheet, dt);
        if (slip > 0f) shots.Add(EarSound.Block, world.MultiplyPoint3x4(new Vector3(0.35f * beam, 0.4f, -0.25f * length)), 0.22f * slip * (0.5f + Mathf.Min(l.sheet, 1.5f)), 0.95f + 0.12f * l.sheet, now);
        slip = oar.Slip(l.rudder + 9f * l.sternFlow, dt);
        if (slip > 0f) shots.Add(EarSound.Oar, world.MultiplyPoint3x4(new Vector3(0f, 0.35f, -0.48f * length)), 0.3f * slip, 1f, now);
    }

    void Lash(TimberLoads l, Matrix4x4 world, float length, float beam, double now, float dt, EarShots shots)
    {
        float mean = 0.25f * (l.corners[0] + l.corners[1] + l.corners[2] + l.corners[3]);
        float eased = Mathf.Lerp(Easiest, 1f, l.working / WorksAt);
        for (int i = 0; i < Lashings; i++)
        {
            float slip = lashings[i].Slip(l.corners[i] - mean + 0.012f * l.roll * (i % 2 == 0 ? -1f : 1f), dt, eased);
            if (slip <= 0f) continue;
            var at = world.MultiplyPoint3x4(new Vector3((i % 2 == 0 ? -0.36f : 0.36f) * beam, 0f, (i < 2 ? 0.33f : -0.33f) * length));
            shots.Add(EarSound.Groan, at, 0.42f * slip, 0.88f + 0.08f * i, now, 0.03f * i);
        }
    }

    void KnockTogether(TimberLoads l, Matrix4x4 world, double now, float dt, EarShots shots)
    {
        float was = racking;
        racking = Mathf.Lerp(racking, l.twistRate, 1f - Mathf.Exp(-dt / 0.05f));
        most = Mathf.Max(most, Mathf.Abs(racking));
        if (was * racking > 0f) return;
        float hard = most;
        most = 0f;
        if (hard < KnockFrom || now - knocked < KnockAgain) return;
        knocked = now;
        float side = racking > 0f ? 0.22f : -0.22f;
        shots.Add(EarSound.Knock, world.MultiplyPoint3x4(new Vector3(side, 0f, 0.8f * side)), 0.5f * Mathf.Clamp01(hard / 2.6f), 1.05f - 0.15f * Mathf.Clamp01(hard / 2.6f), now);
    }

    void Frame(TimberLoads l, Matrix4x4 world, float length, float beam, double now, float dt, EarShots shots)
    {
        if (pastAt < 0)
        {
            pastAt = 0;
            pastFrom = now;
            for (int i = 0; i < past.Length; i++) past[i] = l.roll;
        }
        for (; pastFrom <= now; pastFrom += 1.0 / PastRate)
        {
            pastAt = (pastAt + 1) % past.Length;
            past[pastAt] = l.roll;
        }
        for (int i = 0; i < Frames; i++)
        {
            float along = i / (Frames - 1f) * 2f - 1f;
            float load = Mathf.Abs(Before((Frames - 1 - i) * FrameLag)) + 0.7f * l.pitch * along;
            float slip = frames[i].Slip(load, dt);
            if (slip <= 0f) continue;
            float side = (i % 2 == 0 ? -1f : 1f) * 0.42f * beam;
            shots.Add(EarSound.Frame, world.MultiplyPoint3x4(new Vector3(side, -1.2f, along * 0.42f * length)), 0.55f * slip, 0.8f + 0.05f * ((i * 4) % 9), now);
        }
    }

    float Before(float seconds) => past[(pastAt - Mathf.Min((int)(seconds * PastRate), past.Length - 1) + past.Length) % past.Length];
}
