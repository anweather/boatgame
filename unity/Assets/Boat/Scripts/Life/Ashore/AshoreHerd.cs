using UnityEngine;

// One company of animals on an island (#246): where each of them is at any moment is a sum of the island's seed, the hour and the clock (Place), and what is left over for the crew is two numbers an animal keeps, how far it has fled along its own way to safety and how wary it is, stepped four times a second from where the crew was (Step), so two machines that saw the same crew have the same animals. A flight has one line and one end, so the machines can differ only in how far along it. Dress turns places into a pose.
public abstract class AshoreHerd
{
    public readonly AshoreGround ground;
    public readonly AshoreKind kind;
    public readonly int seed, count;
    public Vector2 home;
    public float round = 20f;
    public bool warnsAll;

    public float near = 4f, far = 9f, flees = 5f, runs = 3f, comesBack = 0.4f, walks = 1f, seenTo = 200f;

    public readonly float[] fled, was, wary, waryWas;
    public readonly float[] back;
    public long stepped = long.MinValue;

    protected AshoreHerd(AshoreGround ground, AshoreKind kind, int salt, int count)
    {
        this.ground = ground;
        this.kind = kind;
        this.count = count;
        seed = unchecked(ground.seed * 31 + (int)kind * 977 + salt * 104729);
        fled = new float[count];
        was = new float[count];
        wary = new float[count];
        waryWas = new float[count];
        back = new float[count];
    }

    protected float U(int k, int salt) => Seeded.Unit(seed, k + 1, salt);

    protected float U(int k, long turn, int salt) => Seeded.Unit(seed, k + 1, unchecked((int)turn), salt);

    protected static float S(float from, float to, float x) => PlantFields.Step(from, to, x);

    protected static Vector2 Flat(Vector3 v) => new(v.x, v.z);

    protected Vector3 On(Vector2 p, float up = 0f) => new(p.x, ground.Height(p) + up, p.y);

    public abstract Vector3 Place(int k, double clock, in AshoreNow now, float gone);

    protected abstract void Dress(int k, in AshoreNow now, float gone, float alert, ref AshorePose pose, Vector3 going, float metresASecond);

    public virtual float Voice(int k, in AshoreNow now, float alert) => 0f;

    protected virtual float Reach(int k) => flees;

    protected virtual bool Cut(int k, Vector2 at, Vector2 who) => false;

    protected float Quiet(int k, in AshoreNow now) => now.hushes == null ? 0f : AshoreHush.Over(now.hushes, home, U(k, 90), now.clock);

    public float Gone(int k, double clock) => Mathf.Lerp(was[k], fled[k], Part(clock));

    public float Alert(int k, double clock) => Mathf.Lerp(waryWas[k], wary[k], Part(clock));

    float Part(double clock) => Mathf.Clamp01((float)(clock * AshoreTrack.PerSecond - stepped));

    public void Forget()
    {
        System.Array.Clear(fled, 0, count);
        System.Array.Clear(was, 0, count);
        System.Array.Clear(wary, 0, count);
        System.Array.Clear(waryWas, 0, count);
        stepped = long.MinValue;
    }

    public void Step(long tick, in AshoreNow at, AshoreTrack crew)
    {
        if (tick <= stepped) return;
        if (stepped < tick - AshoreTrack.Kept) stepped = tick - 1;
        for (long t = stepped + 1; t <= tick; t++)
        {
            var now = at;
            double clock = t * (double)AshoreTrack.Tick;
            now.hour = at.HourAt(clock);
            now.clock = clock;
            Once(t, now, crew);
        }
    }

    readonly float[] close = new float[64];

    void Once(long tick, in AshoreNow now, AshoreTrack crew)
    {
        stepped = tick;
        bool anybody = false;
        for (int who = 0; who < AshoreTrack.MostCrew; who++)
            if (crew.At(tick, who, out var p) && (p - home).magnitude < round + far * 3f + 60f) anybody = true;
        bool idle = !anybody;
        for (int k = 0; k < count; k++)
        {
            was[k] = fled[k];
            waryWas[k] = wary[k];
            if (fled[k] > 0f || wary[k] > 0f) idle = false;
        }
        if (idle) return;
        float least = float.MaxValue;
        for (int k = 0; k < count; k++)
        {
            close[k] = 1e6f;
            back[k] = 0f;
            if (!anybody) continue;
            Vector2 calm = Flat(Place(k, now.clock, now, 0f)), here = fled[k] > 0.05f ? Flat(Place(k, now.clock, now, fled[k])) : calm;
            for (int who = 0; who < AshoreTrack.MostCrew; who++)
            {
                if (!crew.At(tick, who, out var p)) continue;
                float loud = crew.Loudness(tick, who), d = Between(p, calm, here) / Mathf.Max(loud, 0.1f);
                close[k] = Mathf.Min(close[k], d);
                if (Cut(k, here, p)) back[k] = 1f;
            }
            least = Mathf.Min(least, close[k]);
        }
        for (int k = 0; k < count; k++)
        {
            float d = warnsAll ? Mathf.Min(close[k], least + 3f + 4f * U(k, 91)) : close[k];
            float fear = 1f - S(near, far, d), wants = fear * Reach(k), watch = 1f - S(far, far * 1.9f, d);
            if (back[k] > 0f) wants = Mathf.Min(wants, fled[k]);
            fled[k] = wants > fled[k] ? Mathf.Min(wants, fled[k] + runs * AshoreTrack.Tick) : Mathf.Max(wants, fled[k] - comesBack * AshoreTrack.Tick);
            wary[k] = watch > wary[k] ? Mathf.Min(watch, wary[k] + 3f * AshoreTrack.Tick) : Mathf.Max(watch, wary[k] - 0.35f * AshoreTrack.Tick);
        }
    }

    static float Between(Vector2 p, Vector2 a, Vector2 b)
    {
        var ab = b - a;
        float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f));
        return (a + ab * t - p).magnitude;
    }

    const float Around = 0.35f;

    public AshorePose Pose(int k, in AshoreNow now)
    {
        float gone = Gone(k, now.clock), alert = Alert(k, now.clock), leaving = (fled[k] - was[k]) * AshoreTrack.PerSecond;
        float later = Mathf.Max(0f, gone + leaving * Around), sooner = Mathf.Max(0f, gone - leaving * Around);
        Vector3 at = Place(k, now.clock, now, gone), next = Place(k, now.clock + Around, now, later), last = Place(k, now.clock - Around, now, sooner);
        var going = (next - last) / (2f * Around);
        var pose = new AshorePose { kind = kind, at = at, up = Vector3.up, size = 0.92f + 0.16f * U(k, 92), tint = U(k, 93), beat = (float)((now.clock * (0.85 + 0.3 * U(k, 94)) + U(k, 95) * 60.0) % 6283.1853) };
        float flat = new Vector2(going.x, going.z).magnitude;
        Dress(k, now, gone, alert, ref pose, going, flat);
        if (pose.wings > 0.5f)
        {
            Vector3 a = next - at, b = at - last;
            float turn = Mathf.DeltaAngle(Mathf.Atan2(b.x, b.z) * Mathf.Rad2Deg, Mathf.Atan2(a.x, a.z) * Mathf.Rad2Deg) * Mathf.Deg2Rad / Around;
            pose.roll = Mathf.Clamp(-turn * Mathf.Max(flat, 2f) / 9.8f, -1f, 1f);
            pose.climb = Mathf.Clamp(Mathf.Atan2(going.y, Mathf.Max(flat, 1.5f)), -0.8f, 0.7f);
        }
        return pose;
    }

    protected static float Toward(Vector3 v) => Mathf.Atan2(v.x, v.z);

    protected static float Turned(float from, float to, float part) => from + Mathf.DeltaAngle(from * Mathf.Rad2Deg, to * Mathf.Rad2Deg) * Mathf.Deg2Rad * part;

    protected struct Roamed
    {
        public Vector2 off;
        public float facing, walked, into, left;
    }

    protected Roamed Roam(int k, double clock, float every, float reach, float speed)
    {
        double turned = clock / every + U(k, 80) * 7.0;
        long turn = (long)System.Math.Floor(turned);
        float into = (float)(turned - turn) * every;
        Vector2 Spot(long n)
        {
            float a = U(k, n, 81) * Mathf.PI * 2f, r = Mathf.Sqrt(U(k, n, 82)) * reach;
            return new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r;
        }
        Vector2 a = Spot(turn - 1), b = Spot(turn), way = b - a;
        float d = way.magnitude, takes = Mathf.Min(d / speed, every * 0.8f), part = takes > 1e-3f ? Mathf.Clamp01(into / takes) : 1f;
        return new Roamed { off = a + way * part, facing = Mathf.Atan2(way.x, way.y), walked = d * part, into = into - takes, left = every - into };
    }

    protected float Now_(int k, int salt, double clock, float every, float share)
    {
        double turned = clock / every + U(k, salt) * 11.0;
        long turn = (long)System.Math.Floor(turned);
        float into = (float)(turned - turn) * every;
        float On_(long n) => U(k, n, salt + 1) < share ? 1f : 0f;
        return Mathf.Lerp(On_(turn - 1), On_(turn), S(0f, 0.8f, into));
    }

    protected static float Hours(float hour, float from, float till, float soft)
    {
        if (from <= till) return S(from - soft, from, hour) * (1f - S(till, till + soft, hour));
        return Mathf.Max(S(from - soft, from, hour), 1f - S(till, till + soft, hour));
    }
}
