using System;

// The lake as a store of water (701): what the spring under it brings in, the more the less water stands on it, what runs over the overflow and what the two mouths of the sluice let out, each second; so the water let out is the water that is gone. Nothing by chance, the same on every machine that takes the same steps. `opened` is the gate from shut (0) to up (1); `flood` how high the stream stands over its low water. The table is the lake's store by its level.
public sealed class DamWater
{
    public const float Lowest = 12f, Each = 0.25f, Inflow = 24f, SpringOver = 0.088f, Sill = 28.9f, SpillWide = 9f, MouthsWide = 4f * DamSite.MouthHalf * DamSite.MouthHigh, MouthMiddle = DamSite.MouthSill + DamSite.MouthHigh * 0.5f, Smooth = 0.88f, Slack = 0.14f, FloodMost = 1.75f, FloodAt = 240f, FloodLags = 24f, TurnsAlone = 60f, TurnsTogether = 30f, KeepsUp = 24.2f, Tick = 0.1f;
    readonly float[] stored;
    public float level, opened, flood, over, through, comes, held;
    public float gone, came;
    float left;

    public DamWater(float[] stored)
    {
        this.stored = stored;
        level = Full();
        held = Stored(level);
        over = comes = Inflow;
    }

    public void Lies(float level, float opened, float flood)
    {
        held = Stored(Math.Max(Lowest + Each, Math.Min(Full() + 1f, level)));
        this.level = LevelOf(held);
        this.opened = Math.Max(0f, Math.Min(1f, opened));
        this.flood = Math.Max(0f, Math.Min(FloodMost, flood));
        (over, through, comes) = (Over(this.level), Through(this.level, this.opened), Comes(this.level));
        left = 0f;
    }

    public static float Full() => Sill + (float)Math.Pow(Inflow / (1.7f * SpillWide), 2.0 / 3.0);

    public float Stored(float high)
    {
        float k = Math.Max(0f, Math.Min(stored.Length - 1.001f, (high - Lowest) / Each));
        int i = (int)k;
        return stored[i] + (stored[i + 1] - stored[i]) * (k - i);
    }

    float LevelOf(float volume)
    {
        int low = 0, high = stored.Length - 1;
        while (high - low > 1)
        {
            int mid = (low + high) / 2;
            if (stored[mid] <= volume) low = mid;
            else high = mid;
        }
        float wide = stored[high] - stored[low];
        return Lowest + (low + (wide > 0f ? (volume - stored[low]) / wide : 0f)) * Each;
    }

    public static float Over(float high) => high <= Sill ? 0f : 1.7f * SpillWide * (float)Math.Pow(high - Sill, 1.5);

    public static float Comes(float high) => Inflow * (float)Math.Sqrt(Math.Max(0f, (Full() + SpringOver - high) / SpringOver));

    public static float Through(float high, float opened)
    {
        float up = Math.Max(0f, (opened - Slack) / (1f - Slack)), head = high - MouthMiddle;
        if (up <= 0f || head <= 0f) return 0f;
        float free = MouthsWide * up * Smooth * (float)Math.Sqrt(2f * 9.81f * head), low = Math.Max(0f, Math.Min(1f, (high - KeepsUp) / 0.6f));
        float keeps = Comes(high);
        return Math.Min(free, keeps) + Math.Max(0f, free - keeps) * low;
    }

    public void Turn(float hands, float way, float seconds)
    {
        if (hands <= 0f || way == 0f) return;
        opened = Math.Max(0f, Math.Min(1f, opened + way * seconds / (hands > 1.5f ? TurnsTogether : TurnsAlone)));
    }

    public void Step(float seconds)
    {
        left += seconds;
        while (left >= Tick)
        {
            left -= Tick;
            One(Tick);
        }
    }

    void One(float t)
    {
        over = Over(level);
        through = Through(level, opened);
        comes = Comes(level);
        held += (comes - over - through) * t;
        came += comes * t;
        gone += (over + through) * t;
        level = LevelOf(held);
        float out1 = over + through, to = Math.Max(0f, Math.Min(1f, (out1 - Inflow) / FloodAt)) * FloodMost;
        flood += (to - flood) * Math.Min(1f, t / (to > flood ? FloodLags : FloodLags * 0.6f));
    }

    public bool Horn => opened > 0.02f && opened < 1f && through < 40f && level > KeepsUp + 0.5f;
}
