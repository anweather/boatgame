using System;

// What the people of a town show a player who comes by (#149, PeopleMakeWay), as a table: who may show it (WayWho), how the player must be coming (WayComes), how near, how long it lasts, how often one person and how often the whole place may show it, and how readily. WayNotice keeps it sparing: a few at a time in the whole place, a breath between one and the next, and nobody the same thing twice running.
public enum WaySign { None, Glance, Nod, Greet, LookBack, ChildHand, LookUp, Lamp, Mind, Rounds }

[Flags]
public enum WayWho { Walker = 1, Loaded = 2, Stander = 4, Worker = 8, Sitter = 16, Child = 32, WithChild = 64, Fixed = 128 }

[Flags]
public enum WayComes { Ahead = 1, Behind = 2, Passed = 4, Running = 8, Still = 16, Dark = 32 }

public readonly struct WaySignRow
{
    public readonly WaySign sign;
    public readonly WayWho who;
    public readonly WayComes comes;
    public readonly float near, seconds, again, place, share;

    public WaySignRow(WaySign sign, WayWho who, WayComes comes, float near, float seconds, float again, float place, float share)
    {
        this.sign = sign;
        this.who = who;
        this.comes = comes;
        this.near = near;
        this.seconds = seconds;
        this.again = again;
        this.place = place;
        this.share = share;
    }
}

public static class WaySigns
{
    const WayWho Upright = WayWho.Walker | WayWho.Stander, Any = Upright | WayWho.Loaded | WayWho.Child | WayWho.Sitter;

    public static readonly WaySignRow[] All =
    {
        new(WaySign.Glance, Any, WayComes.Ahead | WayComes.Still | WayComes.Running, 5f, 1.1f, 25f, 1.6f, 1f),
        new(WaySign.Nod, Upright | WayWho.Sitter, WayComes.Ahead | WayComes.Still, 3.6f, 1.3f, 60f, 5f, 0.7f),
        new(WaySign.Greet, Upright, WayComes.Ahead | WayComes.Still, 4.4f, 2.4f, 90f, 14f, 0.3f),
        new(WaySign.LookBack, Upright | WayWho.Child, WayComes.Passed | WayComes.Running, 3.4f, 1.5f, 40f, 4f, 0.8f),
        new(WaySign.ChildHand, WayWho.WithChild, WayComes.Ahead | WayComes.Still | WayComes.Running | WayComes.Behind, 3.2f, 2.6f, 40f, 9f, 2.5f),
        new(WaySign.LookUp, WayWho.Worker, WayComes.Ahead | WayComes.Still | WayComes.Running | WayComes.Behind, 3.4f, 1.6f, 35f, 3f, 1.4f),
        new(WaySign.Lamp, WayWho.Stander | WayWho.Walker, WayComes.Ahead | WayComes.Still | WayComes.Dark, 3.4f, 2.4f, 60f, 10f, 0.8f),
        new(WaySign.Rounds, WayWho.Child, WayComes.Ahead | WayComes.Still, 3.2f, 3.6f, 90f, 25f, 1.2f),
    };
}

public sealed class WayNotice
{
    public const int MostAtOnce = 3;
    public const float Breath = 0.7f, Known = 1.45f, Dark = 0.5f;
    public const int Salt = 14911;

    readonly int seed;
    readonly WaySign[] last;
    readonly float[] ended, asked;
    readonly float[] place = new float[Enum.GetValues(typeof(WaySign)).Length];
    float latest = -1000f;

    public WayNotice(int seed, int people)
    {
        this.seed = seed;
        last = new WaySign[people];
        ended = new float[people];
        asked = new float[people];
        Forget();
    }

    public void Forget()
    {
        Array.Fill(ended, -1000f);
        Array.Fill(asked, -1000f);
        Array.Fill(place, -1000f);
        Array.Clear(last, 0, last.Length);
        latest = -1000f;
    }

    public WaySign Last(int i) => last[i];

    public (WaySign sign, float seconds) Pick(int i, WayWho who, WayComes comes, float far, int met, bool dark, int showing, float t)
    {
        if (showing >= MostAtOnce || t - latest < Breath || t - asked[i] < 0.5f) return default;
        asked[i] = t;
        float reach = met >= 2 ? Known : 1f, sum = 0f;
        for (int round = 0; round < 2; round++)
        {
            float pick = round == 0 ? 0f : Seeded.Unit(seed, i, (int)(t * 4f), Salt) * Math.Max(1f, sum);
            for (int k = 0; k < WaySigns.All.Length; k++)
            {
                ref readonly var row = ref WaySigns.All[k];
                if ((row.who & who) == 0 || (row.comes & comes) == 0 || far > row.near * reach || last[i] == row.sign) continue;
                if ((row.comes & WayComes.Dark) != 0 && !dark) continue;
                if (t - ended[i] < row.again * (met >= 2 ? 0.5f : 1f) || t - place[(int)row.sign] < row.place) continue;
                float share = row.share * (met >= 2 && row.sign is WaySign.Nod or WaySign.Greet ? 2f : 1f);
                if (round == 0) sum += share;
                else if ((pick -= share) <= 0f)
                {
                    Shows(i, row.sign, row.seconds, t);
                    return (row.sign, row.seconds);
                }
            }
            if (sum <= 0f) return default;
        }
        return default;
    }

    public void Shows(int i, WaySign sign, float seconds, float t)
    {
        last[i] = sign;
        ended[i] = t + seconds;
        place[(int)sign] = t;
        if (sign != WaySign.Mind) latest = t;
    }

    public bool May(int i, WaySign sign, float again, float apart, float t) => t - ended[i] >= again && t - place[(int)sign] >= apart;
}
