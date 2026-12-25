// E1134's rig: the canoe's fore-and-aft sail hung as BoatRig hangs it (its height, width, foot and luff from BoatDesign.Canoe), on a mast rolling 10 degrees each way over 4 s, its yard at the case's boom angle, its sheet's cleat on the quarter, and the apparent wind, steady or in seeded gusts.
using UnityEngine;

public sealed class Rig
{
    public const float RollDegrees = 10f, RollPeriod = 4f, RollCentre = -0.25f, Air = 1.225f, WindFrom = 45f;
    public const float GustFrom = 16f, End = 28f, WarmUp = 4f;
    public const int Seed = 1134, Gusts = 4;

    public static readonly BoatDesign Canoe = BoatDesign.Canoe;
    public static readonly float Tall = Mathf.Sqrt(Canoe.sailArea) * 1.25f;
    public static readonly float Wide = Canoe.sailArea / Tall;
    public static readonly float Foot = Mathf.Max(0.4f, Canoe.sailHeight - Tall * 0.5f);
    public static readonly float Luff = 0.08f * Mathf.Max(1f, Canoe.beam * 0.4f) * 0.5f + SailShape.ClothGap;
    public static readonly Vector3 CleatOnBoat = new(0.35f, 0.05f, -1.9f);

    public readonly string name;
    public readonly float boom, drawnBoom, speed;
    public readonly bool sheeted, gusty;
    public float rollDegrees = RollDegrees;

    public Rig(string name, float boom, bool sheeted, float speed, bool gusty = true, float drawnBoom = float.NaN)
    {
        this.name = name;
        this.boom = boom;
        this.drawnBoom = float.IsNaN(drawnBoom) ? boom : drawnBoom;
        this.sheeted = sheeted;
        this.speed = speed;
        this.gusty = gusty;
    }

    public static Rig Drawing(float speed = 6f) => new("drawing", 30f, true, speed);
    public static Rig Luffing(float speed = 6f) => new("luffing", 43f, true, speed);
    public static Rig LetGo(float speed = 6f) => new("let-go", 30f, false, speed, true, 43f);

    public Rig Drawn => new(name, drawnBoom, sheeted, speed, gusty) { rollDegrees = rollDegrees };

    public Rig Calm => new(name, boom, sheeted, speed, false, drawnBoom) { rollDegrees = 0f };

    public Rig At(float wind, float roll = RollDegrees) => new(name, boom, sheeted, wind, gusty, drawnBoom) { rollDegrees = roll };

    public Vector3 Chord => new(Mathf.Sin(boom * Mathf.Deg2Rad), 0f, -Mathf.Cos(boom * Mathf.Deg2Rad));
    public Vector3 Across => new(Mathf.Cos(boom * Mathf.Deg2Rad), 0f, Mathf.Sin(boom * Mathf.Deg2Rad));

    public float Roll(float t) => rollDegrees * Mathf.Sin(2f * Mathf.PI * t / RollPeriod);

    public Vector3 OnBoat(Vector3 local) => Across * local.x + Vector3.up * local.y + Chord * -local.z;

    public Vector3 RolledAt(Vector3 onBoat, float t) => Heeled(onBoat, Roll(t));

    public static Vector3 Heeled(Vector3 p, float degrees) => Turned(p - Vector3.up * RollCentre, degrees) + Vector3.up * RollCentre;

    public static Vector3 Turned(Vector3 v, float degrees)
    {
        float r = degrees * Mathf.Deg2Rad, c = Mathf.Cos(r), s = Mathf.Sin(r);
        return new Vector3(v.x * c + v.y * s, -v.x * s + v.y * c, v.z);
    }

    public float Unrolled(Vector3 world, float t) => Vector3.Dot(Heeled(world, -Roll(t)), Across);

    public Vector3 ToWorld(Vector3 local, float t) => RolledAt(OnBoat(local), t);

    public static Vector3 Flat(int i, int j) => new(0f, Foot + Tall * j / SailShape.Up, -Luff - Wide * i / SailShape.Across);

    public Vector3 Cleat(float t) => RolledAt(CleatOnBoat, t);

    public Vector3 ClewAtRest => OnBoat(Flat(SailShape.Across, 0));

    public float SheetLength => Vector3.Distance(CleatOnBoat, ClewAtRest);

    public float Gust(float t, out float veer)
    {
        veer = 0f;
        if (!gusty || t < GustFrom) return 1f;
        float more = 0f;
        for (int k = 0; k < Gusts; k++)
        {
            float start = GustFrom + 3f * k + Seeded.Unit(Seed, k, 0);
            float length = 1.2f + Seeded.Unit(Seed, k, 1);
            float age = (t - start) / length;
            if (age <= 0f || age >= 1f) continue;
            float shape = Mathf.Sin(Mathf.PI * age);
            shape *= shape;
            more += (0.25f + 0.35f * Seeded.Unit(Seed, k, 2)) * shape;
            veer += (Seeded.Unit(Seed, k, 3) - 0.5f) * 16f * shape;
        }
        return 1f + more;
    }

    public Vector3 Wind(float t)
    {
        float gust = Gust(t, out float veer);
        float from = (WindFrom + veer) * Mathf.Deg2Rad;
        return new Vector3(Mathf.Sin(from), 0f, -Mathf.Cos(from)) * (speed * gust);
    }

    public Vector3 RollVelocity(Vector3 world, float t)
    {
        float rate = rollDegrees * Mathf.Deg2Rad * (2f * Mathf.PI / RollPeriod) * Mathf.Cos(2f * Mathf.PI * t / RollPeriod);
        float y = world.y - RollCentre;
        return new Vector3(y * rate, -world.x * rate, 0f);
    }
}
