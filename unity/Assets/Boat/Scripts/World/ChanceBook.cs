using System;

// The world's chance moments (D23, B289): at most one waiting, none begun within Gap of the last one's start, each seen for Seen at the least, then settled by draws on the shared clock's ticks from the world's seed, the moment's place and the tick (Seeded.Chance), so every machine and every reload settles it the same; each kind's odds rise with its sign (ChanceRule). A crew member's book follows the host's (Join, Heard, Leave): it begins none of its own, takes each moment the host began once, never one it has already settled, and draws it itself; when the host's clock went back (a load of an older save) past the quiet it holds, it takes the host's book whole.
public readonly struct ChanceRule
{
    public readonly ChanceKind kind;
    public readonly float rate, from, full, most, lasts;

    public ChanceRule(ChanceKind kind, float rate, float from, float full, float most, float lasts = 0f)
    {
        this.kind = kind;
        this.rate = rate;
        this.from = from;
        this.full = full;
        this.most = most;
        this.lasts = lasts;
    }

    public bool Once => lasts > 0f;

    public float Odds(float sign) => sign <= 0f || sign < from ? 0f : rate * Math.Min(sign, most) / full;

    public float PerTick(float sign) => PerTick(sign, 1f);

    public float PerTick(float sign, float times) => Once ? Math.Min(1f, Odds(sign) * times) : 1f - (float)Math.Pow(1.0 - Math.Min(1f, Odds(sign) * times), ChanceBook.Tick / 60.0);

    public static readonly ChanceRule Lightning = new(ChanceKind.Lightning, 1f / 6f, 0f, 1f, 2f);
    public static readonly ChanceRule ChafedLine = new(ChanceKind.ChafedLine, 1f / 4f, 0.5f, 0.75f, 1f);
    public static readonly ChanceRule BigSea = new(ChanceKind.BigSea, 0.5f, 0.8f, 1f, 1.25f, 40f);
    public static readonly ChanceRule Bite = new(ChanceKind.Bite, 1f / 3f, 0f, 1f, 1.5f, 6f);
    public static readonly ChanceRule LightningHeld = new(ChanceKind.Lightning, 1f / 6f * HeldGlow.Rate, 0f, 1f, 2f);

    public static ChanceRule Of(ChanceKind kind) => kind switch
    {
        ChanceKind.Lightning => HeldGlow.On ? LightningHeld : Lightning,
        ChanceKind.ChafedLine => ChafedLine,
        ChanceKind.BigSea => BigSea,
        ChanceKind.Bite => Bite,
        _ => default,
    };
}

public sealed class ChanceBook
{
    public const double Gap = 600.0;
    public const double Seen = 5.0;
    public const double Tick = 5.0;

    readonly int seed;
    readonly int[] harmless = new int[5];
    ChanceShared shared;
    long drawnTo;

    public ChanceBook(int seed) => this.seed = seed;

    public int Seed => seed;

    public ChanceShared Shared => shared;

    public ChanceMoment Waiting => shared.waiting;

    public bool IsWaiting => shared.waiting.Waiting;

    public ChanceSettled Last { get; private set; }

    public int Begun { get; private set; }

    public bool Follows { get; private set; }

    public int Harmless(ChanceKind kind) => kind == ChanceKind.Bite ? shared.bitesHarmless : harmless[(int)kind];

    public System.Func<ChanceKind, ChanceBag> Bags;

    float Times(ChanceKind kind) => Bags != null ? Bags(kind).Times(Harmless(kind)) : ChanceBag.On ? ChanceBag.Of(kind).Times(Harmless(kind)) : 1f;

    public void Load(ChanceShared saved, double now)
    {
        shared = saved;
        if (IsWaiting) drawnTo = Math.Max(FirstTick(shared.waiting) - 1, TickOf(now));
    }

    public void Join(ChanceShared host, double now)
    {
        Follows = true;
        Load(host, now);
    }

    public void Heard(ChanceShared host, double now)
    {
        if (!Follows) return;
        if (ClockWentBack(host, now))
        {
            Load(host, now);
            return;
        }
        Took(host.waiting);
        shared.quietUntil = Math.Max(shared.quietUntil, host.quietUntil);
        if (!IsWaiting) shared.bitesHarmless = host.bitesHarmless;
    }

    public void Leave() => Follows = false;

    public bool ClockWentBack(ChanceShared host, double now) => host.quietUntil < shared.quietUntil && shared.quietUntil > now + Gap;

    public static bool Newer(ChanceMoment started, ChanceShared have) => started.Waiting && started.began + Gap > have.quietUntil;

    public bool CanBegin(double now) => !Follows && !IsWaiting && now >= shared.quietUntil;

    public bool Begin(ChanceKind kind, long place, double now, float sign, double settles = 0.0)
    {
        if (kind == ChanceKind.None || !CanBegin(now) || ChanceRule.Of(kind).Odds(sign) <= 0f) return false;
        Took(new ChanceMoment { kind = (int)kind, place = place, began = now, settles = settles });
        return true;
    }

    public void Took(ChanceMoment started)
    {
        if (!Newer(started, shared)) return;
        shared.waiting = started;
        shared.quietUntil = Math.Max(shared.quietUntil, started.began + Gap);
        drawnTo = FirstTick(started) - 1;
        Begun++;
    }

    public static long TickOf(double time) => (long)Math.Floor(time / Tick);

    public static long StillSeenFrom(double now) => (long)Math.Floor((now - Seen) / Tick) + 1;

    public static long FirstTick(ChanceMoment m) => (long)Math.Ceiling(Math.Max(m.began + Math.Max(Seen, ChanceRule.Of(m.Kind).lasts), m.settles) / Tick);

    public ChanceEnd Foretell(ChanceMoment m, float sign)
    {
        var rule = ChanceRule.Of(m.Kind);
        if (rule.Odds(sign) <= 0f) return ChanceEnd.Passed;
        return Draw(m, FirstTick(m)) < rule.PerTick(sign, Times(m.Kind)) ? ChanceEnd.Happened : ChanceEnd.Passed;
    }

    public float Draw(ChanceMoment m, long tick) => Seeded.Chance(seed, m.kind, m.place, tick, 0);

    public ChanceEnd Step(double now, float sign)
    {
        if (!IsWaiting) return ChanceEnd.None;
        var m = shared.waiting;
        var rule = ChanceRule.Of(m.Kind);
        if (rule.Odds(sign) <= 0f) return Settle(m, ChanceEnd.Passed, TickOf(now));
        for (long k = drawnTo + 1, last = TickOf(now); k <= last; k++)
        {
            drawnTo = k;
            if (Draw(m, k) < rule.PerTick(sign, Times(m.Kind))) return Settle(m, ChanceEnd.Happened, k);
            if (rule.Once) return Settle(m, ChanceEnd.Passed, k);
        }
        return ChanceEnd.Waiting;
    }

    ChanceEnd Settle(ChanceMoment m, ChanceEnd end, long tick)
    {
        Last = new ChanceSettled(m, end, tick, seed);
        int count = end == ChanceEnd.Happened ? 0 : Harmless(m.Kind) + 1;
        if (m.Kind == ChanceKind.Bite) shared.bitesHarmless = count;
        else harmless[m.kind] = count;
        shared.waiting = default;
        return end;
    }
}
