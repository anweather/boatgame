using System;
using System.Collections.Generic;
using UnityEngine;

// The crew's ship going down her slip, once (-ship-on-the-slip, #1655), the same on every machine from the moment the wright called: the props under her sides are knocked out in pairs from her stern to her bow, she stands a breath on her cradle alone, the last wedge is struck, and she goes by herself. Her way down is worked out once as a stiff body on the slope (her weight, the rollers' little friction, the ground under her cradle, the water's lift on each length of her hull, the water's drag, and past a run the hands on the check ropes), so her stern dips and lifts, her bow comes down off the slip's end last, she rocks, a line from her bow brings her up, and she lies still. At is where her frame is that many seconds after the call; Knocked how far a prop has fallen; Rollers where the rollers under her are; Ring how far out the wave has opened and how high. What nobody stands on is nobody's to steer: there are no odds in it.
public sealed class SlipLaunch
{
    public const int Props = 16;
    public const float FirstProp = 2.5f, PropEvery = 1.05f, PropFalls = 0.85f, Struck = 13f, Lasts = 75f, Step = 0.01f, Kept = 0.05f;
    public const float RollersHold = 0.021f, Gravity = 9.81f, WaterDensity = 1025f, WayTo = 17f, RollPeriod = 4.4f;
    const int Lengths = 29, Heights = 60;

    public readonly struct Pose
    {
        public readonly Vector3 at;
        public readonly float pitch, roll, along, speed;

        public Pose(Vector3 at, float pitch, float roll, float along, float speed)
        {
            this.at = at;
            this.pitch = pitch;
            this.roll = roll;
            this.along = along;
            this.speed = speed;
        }

        public Quaternion Turn => Quaternion.Euler(pitch, 0f, roll);
    }

    readonly List<Pose> poses = new();
    public readonly SlipLie lie;
    public float WetAt { get; private set; } = float.PositiveInfinity;
    public float AfloatAt { get; private set; } = float.PositiveInfinity;
    public float Fastest { get; private set; }

    static readonly float[,] area = new float[Lengths, Heights + 1];
    const float low = -5.2f;
    static float Of(int i) => -14f + i;
    static float mass, middle;

    static SlipLaunch()
    {
        const float high = 6.2f / Heights;
        for (int i = 0; i < Lengths; i++)
        {
            float z = Mathf.Clamp(Of(i), -13.95f, 13.9f), sum = 0f;
            for (int k = 0; k < Heights; k++)
            {
                float y = low + (k + 0.5f) * high;
                float half = y < HullPlan.BottomAt(ShipPlan.Lines, z) ? Mathf.Abs(z) < 11.2f && y > SlipYard.KeelUnder(z) ? 0.15f : 0f : HullPlan.HalfWidthAt(ShipPlan.Lines, z, Mathf.Min(y, HullPlan.TopAt(ShipPlan.Lines, z) - 0.01f));
                sum += 2f * half * high;
                area[i, k + 1] = sum;
            }
        }
        float moment = 0f;
        for (int i = 0; i < Lengths; i++)
        {
            float a = Wet(i, ShipPlan.Waterline) * (i is 0 or Lengths - 1 ? 0.5f : 1f);
            mass += a * WaterDensity;
            moment += a * WaterDensity * Of(i);
        }
        middle = moment / mass;
    }

    public static float Tonnes => mass / 1000f;

    static float Wet(int i, float y)
    {
        float f = Mathf.Clamp((y - low) / 6.2f * Heights, 0f, Heights);
        int k = Mathf.Min(Heights - 1, (int)f);
        return Mathf.Lerp(area[i, k], area[i, k + 1], f - k);
    }

    const float WeightHigh = -2.2f, Swing = 7.6f, Under = SlipYard.WayHigh + SlipYard.RollerThick, Runs = 10.4f;

    public SlipLaunch(SlipLie lie)
    {
        this.lie = lie;
        var heart = new Vector3(0f, WeightHigh, middle);
        var from = lie.World(heart);
        float z = from.z, y = from.y, tilt = Mathf.Atan(lie.grade), vz = 0f, vy = 0f, spin = 0f, roll = 0f, rolling = 0f, pushed = 0f, start = z;
        float rest = Mathf.Min(lie.FootAt - WayTo, z - 30f);
        bool afloat = false;
        int every = Mathf.RoundToInt(Kept / Step);
        float stiff = mass * Gravity / (21f * 0.012f), damp = 2f * Mathf.Sqrt(stiff * mass / 21f) * 0.55f;
        for (int n = 0; n * Step <= Lasts; n++)
        {
            float t = n * Step, c = Mathf.Cos(tilt), s = Mathf.Sin(tilt);
            if (n % every == 0)
            {
                var turn = Quaternion.Euler(-tilt * Mathf.Rad2Deg, 0f, roll);
                poses.Add(new Pose(new Vector3(0f, y, z) - turn * heart, -tilt * Mathf.Rad2Deg, roll, start - z, Mathf.Sqrt(vz * vz + vy * vy)));
            }
            if (t < Struck) continue;
            float fz = 0f, fy = -mass * Gravity, turnBy = 0f, on = 0f, wet = 0f;
            void Push(float rz, float ry, float pz, float py)
            {
                fz += pz;
                fy += py;
                turnBy += rz * py - ry * pz;
            }
            for (int i = 0; i <= 20; i++)
            {
                float a = -Runs + 1.04f * i - middle, h = SlipYard.G + Under - WeightHigh;
                float rz = a * c - h * s, ry = a * s + h * c, into = Floor(z + rz) - (y + ry);
                if (into <= 0f) continue;
                float slope = z + rz < lie.FootAt ? 0f : (lie.Ground(z + rz + 0.2f) - lie.Ground(z + rz - 0.2f)) / 0.4f, lean = 1f / Mathf.Sqrt(1f + slope * slope);
                float vpz = vz - spin * ry, vpy = vy + spin * rz, against = (vpy - slope * vpz) * lean, along = (vpz + slope * vpy) * lean;
                float push = Mathf.Max(0f, stiff * into * lean - damp * against), rub = -Mathf.Clamp(along * 60f, -1f, 1f) * RollersHold * push;
                Push(rz, ry, -push * slope * lean + rub * lean, push * lean + rub * slope * lean);
                on += push;
            }
            for (int i = 0; i < Lengths; i++)
            {
                float a = Of(i) - middle, deck = -(y + a * s) / c + WeightHigh, wide = i is 0 or Lengths - 1 ? 0.5f : 1f, sunk = Wet(i, deck) * wide;
                if (sunk <= 0f) continue;
                wet += sunk;
                float up = sunk * WaterDensity * Gravity, rises = vy + spin * a * c;
                Push(a * c, a * s, 0f, up - 5200f * wide * rises * Mathf.Min(1f, sunk * 0.3f) - 9000f * wide * rises * Mathf.Abs(rises) * Mathf.Min(1f, sunk * 0.3f));
            }
            float share = Mathf.Clamp01(wet * WaterDensity / mass);
            if (share > 0.01f && float.IsPositiveInfinity(WetAt)) WetAt = t;
            fz -= Mathf.Sign(vz) * vz * vz * 11500f * share + vz * 5200f * share + Mathf.Sign(vz) * mass * RopesHold * Mathf.Max(0f, Mathf.Abs(vz) - RopesFrom);
            if (!afloat && share > 0.5f && on < mass * Gravity * 0.02f)
            {
                afloat = true;
                AfloatAt = t;
                pushed = 1f;
            }
            if (share > 0.5f && z < rest + LineTakes) fz += mass * (0.03f * Mathf.Max(0f, rest - z) - 0.3f * vz * Mathf.Clamp01((rest + LineTakes - z) / LineTakes));
            float w = 2f * Mathf.PI / RollPeriod;
            rolling += ((afloat ? 0f : -40f * roll) - w * w * roll * share - 2f * 0.075f * w * rolling + 24f * pushed) * Step;
            pushed = Mathf.Max(0f, pushed - Step / 0.7f);
            roll += rolling * Step;
            vz += fz / mass * Step;
            vy += fy / mass * Step;
            spin += turnBy / (mass * Swing * Swing) * Step;
            z += vz * Step;
            y += vy * Step;
            tilt += spin * Step;
            Fastest = Mathf.Max(Fastest, Mathf.Abs(vz));
        }
    }

    const float RopesFrom = 4.8f, RopesHold = 1.1f, LineTakes = 12f, PastTheWays = 0.6f;

    float Floor(float z) => z < lie.FootAt ? -lie.footDepth - PastTheWays : lie.Ground(z) + Under;

    public Pose At(float t)
    {
        float f = Mathf.Clamp(t / Kept, 0f, poses.Count - 1.001f);
        int i = (int)f;
        Pose a = poses[i], b = poses[i + 1];
        float u = f - i;
        return new Pose(Vector3.Lerp(a.at, b.at, u), Mathf.Lerp(a.pitch, b.pitch, u), Mathf.Lerp(a.roll, b.roll, u), Mathf.Lerp(a.along, b.along, u), Mathf.Lerp(a.speed, b.speed, u));
    }

    public Pose Last => poses[^1];

    public static float KnockedAt(int prop) => FirstProp + PropEvery * (prop / 2) + (prop % 2 == 0 ? 0f : 0.22f);

    public static float Fallen(int prop, float t)
    {
        float u = Mathf.Clamp01((t - KnockedAt(prop)) / PropFalls);
        if (u <= 0f) return 0f;
        float fall = u < 0.8f ? u / 0.8f * (u / 0.8f) : 1f - 0.07f * Mathf.Sin(Mathf.PI * (u - 0.8f) / 0.2f);
        return fall;
    }

    public const int RollersUnder = 9;

    public IEnumerable<(Vector3 at, float turned)> Rollers(float t)
    {
        float along = At(Mathf.Min(t, AfloatAt)).along, half = along * 0.5f;
        for (int k = 0; k < RollersUnder; k++)
        {
            float z = 9.6f - 2.4f * k - half, y = lie.FrameGround(z) + SlipYard.WayHigh + SlipYard.RollerThick * 0.5f;
            var at = lie.World(new Vector3(0f, y, z));
            if (at.y < -0.05f) at.y = Mathf.Min(0.03f, at.y + Mathf.Max(0f, t - WetAt) * 0.4f);
            yield return (at, half / (SlipYard.RollerThick * 0.5f));
        }
    }

    public static (float out_, float high) Ring(float sinceWet, int number)
    {
        float t = sinceWet - 1.7f * number;
        if (t <= 0f) return (0f, 0f);
        float far = 2.4f * t * (1f - 0.006f * t);
        return (far, 0.42f * Mathf.Pow(0.75f, number) * Mathf.Clamp01(t / 1.5f) * Mathf.Exp(-far / 26f));
    }

    public Vector3 Shore => new(0f, 0f, ShoreAt());

    float ShoreAt()
    {
        float lo = lie.FootAt, hi = lo + 60f;
        for (int i = 0; i < 30; i++)
        {
            float m = (lo + hi) * 0.5f;
            if (lie.Ground(m) > 0f) hi = m;
            else lo = m;
        }
        return lo;
    }
}
