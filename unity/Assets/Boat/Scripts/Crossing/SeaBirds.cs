using System.Collections.Generic;
using UnityEngine;

// The birds a crossing meets, as plain sums of the shore or the place, the seed and the clock, the same on every machine: Home, those flying to a shore, in small loose lines that come in from every side, so that wherever a boat lies there is a line passing it within sight now and then and all of them go the same way; Keeps, the few that keep company with whatever floats or stands in the open sea and are seen long before it; and Working, gulls wheeling over a shoal, one after another dropping to the water. Standing, a bird on its own place on a rock, which flies up as a boat comes and joins those that keep company until it has gone; Leans, how a bird that turns leans into its turn.
public static class SeaBirds
{
    public const float Out = 14000f, Speed = 13f, Line = 6f, LineEvery = 70f, Cell = 420f, SeenTo = 1500f, KeepsTo = 1500f, WorkingRound = 24f, FallsEvery = 9f, FallsFor = 2.6f;
    public const float Span = 1.7f;
    public const int InALine = 17, Workers = 38, Company = 6, TrulyInALine = 44, TrulyWorkers = 96, TrulyCompany = 16;
    public const float TrulyLine = 3.2f, CellASpan = 186f, CellLeast = 105f, CellMost = 260f, UpFirst = 46f, UpLast = 24f, UpFor = 9f;
    public const int OnAShelf = 9, OnARock = 2;

    public static int WorkersNow => TrueSize.On ? TrulyWorkers : Workers;

    public static int CompanyNow => TrueSize.On ? TrulyCompany : Company;

    public static float SpanOf(ShoreSign sign) => !TrueSize.On ? Span : sign == null ? TrueSize.HomingBird : sign.sign.StartsWith("noddies") ? TrueSize.Noddy : sign.sign.StartsWith("puffins") ? TrueSize.Puffin : TrueSize.HomingBird;

    public readonly struct One
    {
        public readonly Vector3 at, going;
        public readonly float beats, stands;

        public One(Vector3 at, Vector3 going, float beats, float stands = 0f)
        {
            this.stands = stands;
            this.at = at;
            this.going = going;
            this.beats = beats;
        }
    }

    public static void Home(long shore, Vector2 eye, float half, double world, List<One> into) => Home(shore, eye, half, world, into, TrueSize.On ? TrueSize.HomingBird : 0f);

    public static void Home(long shore, Vector2 eye, float half, double world, List<One> into, float trueSpan)
    {
        bool truly = trueSpan > 0f;
        int most = truly ? TrulyInALine : InALine, fewest = truly ? 14 : 5, beside = truly ? 4 : 2;
        float cell = truly ? Mathf.Clamp(trueSpan * CellASpan, CellLeast, CellMost) : Cell, line = truly ? TrulyLine : Line, low = truly ? 12f : 8f, top = truly ? 62f : 46f;
        float far = eye.magnitude;
        if (far > Out || far < half) return;
        int seed = (int)(shore ^ shore >> 32), ways = Mathf.Max(24, Mathf.RoundToInt(2f * Mathf.PI * far / cell));
        int rings = 1;
        while (rings * 2 * 24 <= ways) rings *= 2;
        ways = rings * 24;
        float bearing = Mathf.Atan2(eye.x, eye.y), wide = 2f * Mathf.PI / ways;
        int middle = Mathf.FloorToInt(bearing / wide);
        for (int w = middle - beside; w <= middle + beside; w++)
        {
            int way = ((w % ways) + ways) % ways;
            float every = LineEvery * (0.8f + 0.5f * Seeded.Unit(seed, way, ways, 1));
            double on = (world + Seeded.Unit(seed, way, ways, 2) * every) / every;
            long last = (long)System.Math.Floor(on - (Out - far - SeenTo) / Speed / every), first = (long)System.Math.Floor(on - (Out - far + SeenTo) / Speed / every);
            for (long n = first; n <= last; n++)
            {
                int number = (int)(((n % 100003) + 100003) % 100003);
                float gone = (float)((on - n) * every) * Speed, r = Out - gone;
                if (r < half * 0.8f || r > Out) continue;
                float a = (w + 0.5f + 0.7f * (Seeded.Unit(seed, way, number, 3) - 0.5f)) * wide;
                Vector2 out_ = new(Mathf.Sin(a), Mathf.Cos(a)), side = new(out_.y, -out_.x);
                int birds = fewest + (int)(Seeded.Unit(seed, way, number, 4) * (most - fewest + 1));
                float high = Mathf.Lerp(low, top, Seeded.Unit(seed, way, number, 5));
                for (int b = 0; b < birds; b++)
                {
                    float sways = Seeded.Unit(seed, number, b, 6), t = (float)((world * 0.11 + sways * 9.0) % 1.0) * Mathf.PI * 2f;
                    var at = out_ * (r + b * line * (0.7f + 0.6f * sways)) + side * (b * 1.6f * (number % 2 == 0 ? 1f : -1f) + 1.4f * Mathf.Sin(t));
                    into.Add(new One(new Vector3(at.x, high + 0.7f * Mathf.Sin(t * 2f) + sways, at.y), new Vector3(-out_.x * Speed, 0.5f * Mathf.Cos(t * 2f), -out_.y * Speed), sways));
                }
            }
        }
    }

    public static bool Falling(int seed, int bird, double world, out float into)
    {
        double turn = world / FallsEvery + Seeded.Unit(seed, bird, 41);
        into = (float)((turn - System.Math.Floor(turn)) * FallsEvery);
        return into < FallsFor && Seeded.Unit(seed, bird, (int)((long)System.Math.Floor(turn) % 100003), 42) < 0.45f;
    }

    public static One Working(int seed, int bird, double world)
    {
        float a = Seeded.Unit(seed, bird, 43), b = Seeded.Unit(seed, bird, 44), way = b < 0.72f ? 1f : -1f, wide = WorkingRound * (0.25f + 0.85f * a), round = 8f + 9f * b;
        float turn = (float)(world / round % 1.0) * Mathf.PI * 2f * way + a * 40f, high = 5f + 13f * b + 1.6f * Mathf.Sin(turn * 2f + a * 9f);
        var at = new Vector3(Mathf.Sin(turn) * wide, high, Mathf.Cos(turn) * wide * 0.8f);
        var going = new Vector3(Mathf.Cos(turn) * wide * way, 0f, -Mathf.Sin(turn) * wide * 0.8f * way) * (Mathf.PI * 2f / round);
        if (!Falling(seed, bird, world, out float t)) return new One(at, going, 0.35f + 0.5f * a);
        float u = t / FallsFor, down = Mathf.Sin(Mathf.PI * Mathf.Pow(u, 0.8f));
        return new One(new Vector3(at.x, Mathf.Lerp(high, 0.15f, down), at.z), going * (1f - 0.7f * down) + Vector3.up * (-high * Mathf.Cos(Mathf.PI * u) * 1.1f), u < 0.5f ? 0.1f : 1f);
    }

    public static float Larger(float away) => TrueSize.On ? 1f : 1f + Mathf.Clamp(away - 150f, 0f, 1400f) / 600f;

    public static One Keeps(int seed, int bird, double world, float over)
    {
        float a = Seeded.Unit(seed, bird, 45), b = Seeded.Unit(seed, bird, 46), way = bird % 2 == 0 ? 1f : -1f, wide = 5f + 13f * a, round = 9f + 6f * b;
        float turn = (float)(world / round % 1.0) * Mathf.PI * 2f * way + a * 40f, slow = (float)(world / (71.0 + 40.0 * b) % 1.0) * Mathf.PI * 2f;
        var at = new Vector3(Mathf.Sin(turn) * wide, over + 2.5f + 10f * b + 3f * Mathf.Sin(slow), Mathf.Cos(turn) * wide * 0.85f);
        return new One(at, new Vector3(Mathf.Cos(turn) * way, 0.12f * Mathf.Cos(slow), -Mathf.Sin(turn) * 0.85f * way) * (Mathf.PI * 2f * wide / round), 0.3f + 0.5f * a);
    }

    public static Vector3 Leans(One b)
    {
        var inward = new Vector3(-b.at.x, 0f, -b.at.z);
        float round = Mathf.Max(inward.magnitude, 1f), fast = new Vector2(b.going.x, b.going.z).sqrMagnitude;
        return Vector3.up + inward / round * (Mathf.Min(1.1f, fast / (round * 9.81f)) * (1f - b.stands));
    }

    public static float UpFrom(int seed, int bird) => Mathf.Lerp(UpLast, UpFirst, Seeded.Unit(seed, bird, 47));

    public static One Standing(int seed, int bird, double world, float over, Vector3 perch, float metres)
    {
        float from = UpFrom(seed, bird), up = Mathf.SmoothStep(0f, 1f, (from - metres) / UpFor);
        float turn = (Seeded.Unit(seed, bird, 48) - 0.5f) * 1.6f + 0.35f * Mathf.Sin((float)(world / (6.0 + bird) % 1.0) * Mathf.PI * 2f);
        if (up <= 0f) return new One(perch, new Vector3(Mathf.Sin(turn), 0f, Mathf.Cos(turn)), 0f, 1f);
        var flies = Keeps(seed, bird, world, over);
        return new One(Vector3.Lerp(perch, flies.at, up) + Vector3.up * (2f * Mathf.Sin(Mathf.PI * up)), flies.going, Mathf.Lerp(1f, flies.beats, up), 1f - Mathf.Clamp01(up * 5f));
    }

    public static (Vector3 at, Vector3 going, float seen) Fish(int seed, int fish, double world)
    {
        float a = Seeded.Unit(seed, fish, 51), b = Seeded.Unit(seed, fish, 52), round = 7f + 6f * a, wide = 3f + 13f * b;
        float turn = (float)(world / round % 1.0) * Mathf.PI * 2f + a * 30f, leap = Mathf.Max(0f, Mathf.Sin(turn * 3f + b * 20f) - 0.86f) * 5.5f;
        var at = new Vector3(Mathf.Sin(turn) * wide, -0.35f - 0.9f * a + leap * 1.4f, Mathf.Cos(turn) * wide);
        return (at, new Vector3(Mathf.Cos(turn), leap > 0f ? 0.7f * Mathf.Cos(turn * 3f + b * 20f) : 0f, -Mathf.Sin(turn)), leap);
    }
}
