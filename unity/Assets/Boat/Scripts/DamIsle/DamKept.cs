using System;
using System.Collections.Generic;
using System.Globalization;

// The dam's lake as the crew shares it (702): one level, one gate and one barge, stepped on the world's clock by the machine that keeps the world and by every other between two tellings, so all see the same water; whose hands are on the wheel and which way each draws it; and all of it as a line of text, which the host tells, a joiner hears and the save holds. Two who draw the same way turn it twice as fast, two against each other not at all.
public sealed class DamKept : IDamTold
{
    public const string Mark = "dam 1";
    public const double TellsTurning = 0.2, TellsMoving = 2.0, TellsRest = 5.0, HandsLast = 1.5, SaysEvery = 0.5, Longest = 4800.0;
    public const float StepsAtMost = 2400f;

    public readonly DamWater water;
    public readonly DamBelow below;
    readonly Dictionary<int, (int way, double till)> hands = new();
    double at = double.NaN, nextTell;
    float told = -1f, owed;

    public DamKept(float[] stored, float[] stream, float barge)
    {
        water = new DamWater(stored);
        below = new DamBelow(stream, barge);
        below.Step(0f, 0f);
    }

    public int Turning { get; private set; }

    public void Hand(int who, int way, double now)
    {
        if (way == 0) hands.Remove(who);
        else hands[who] = (Math.Sign(way), now + HandsLast);
    }

    public static int Drawn(IEnumerable<int> ways)
    {
        int sum = 0;
        foreach (int way in ways) sum += Math.Sign(way);
        return Math.Max(-2, Math.Min(2, sum));
    }

    int Drawn(double now)
    {
        var ways = new List<int>();
        var gone = new List<int>();
        foreach (var (who, hand) in hands)
            if (hand.till >= now) ways.Add(hand.way);
            else gone.Add(who);
        foreach (int who in gone) hands.Remove(who);
        return Drawn(ways);
    }

    public void Decides(double now) => Turning = Drawn(now);

    public void Step(double world, float seconds)
    {
        water.Turn(Math.Abs(Turning), Math.Sign(Turning), seconds);
        if (Turning > 0 && water.opened >= 1f || Turning < 0 && water.opened <= 0f) Turning = 0;
        double passed = double.IsNaN(at) ? 0.0 : world - at;
        at = world;
        if (passed <= 0.0) return;
        owed += (float)Math.Min(passed, Longest);
        float now = Math.Min(owed, StepsAtMost);
        owed -= now;
        water.Step(now);
        for (float left = now; left > 0f; left -= 0.5f) below.Step(water.flood, Math.Min(0.5f, left));
    }

    public bool Water(float x, float y, float z, out float level, out float east, out float north)
    {
        (level, east, north) = (0f, 0f, 0f);
        if (DamBody.InLake(x, z))
        {
            level = water.level;
            return true;
        }
        if (z < -262f || z > -124f || x < -30f || x > 30f) return false;
        float along = below.Nearest(x, z), barge = below.barge;
        level = below.High(along, water.flood);
        float dx = x - below.x, dz = z - below.z;
        bool wet = dx * dx + dz * dz < (below.half + 9f) * (below.half + 9f);
        float feet = Math.Min(y, level), bears = below.Carries(x, z, feet, water.flood);
        (east, north) = (below.wayX * bears, below.wayZ * bears);
        below.barge = barge;
        return wet;
    }

    public bool Stirs => Turning != 0 || Math.Abs(water.comes - water.over - water.through) > 1f || water.flood > 0.02f;

    public bool ToTell(double now)
    {
        bool begun = Math.Abs(told - Turning) > 0.5f;
        if (!begun && now < nextTell) return false;
        told = Turning;
        nextTell = now + (Turning != 0 ? TellsTurning : Stirs ? TellsMoving : TellsRest);
        return true;
    }

    public bool AsFound => Math.Abs(water.level - DamWater.Full()) < 0.02f && water.opened <= 0f && water.flood < 0.02f && below.barge <= DamIsle.BargeLies;

    public string Text(bool turning = true)
    {
        if (AsFound && !(turning && Turning != 0)) return "";
        string N(float v) => v.ToString("0.#####", CultureInfo.InvariantCulture);
        return string.Join(" ", Mark, N(water.level), N(water.opened), N(water.flood), N(below.barge), turning ? Turning.ToString(CultureInfo.InvariantCulture) : "0");
    }

    public bool Hears(string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            Lies(DamWater.Full(), 0f, 0f, DamIsle.BargeLies, 0);
            return true;
        }
        var words = text.Split(' ');
        if (words.Length < 7 || words[0] + " " + words[1] != Mark) return false;
        var read = new float[5];
        for (int k = 0; k < read.Length; k++)
            if (!float.TryParse(words[k + 2], NumberStyles.Float, CultureInfo.InvariantCulture, out read[k]) || float.IsNaN(read[k]) || float.IsInfinity(read[k])) return false;
        Lies(read[0], read[1], read[2], read[3], (int)read[4]);
        return true;
    }

    void Lies(float level, float opened, float flood, float barge, int turning)
    {
        water.Lies(level, opened, flood);
        below.barge = Math.Max(0f, Math.Min(DamBelow.BargeEnds, barge));
        below.Step(water.flood, 0f);
        Turning = Math.Max(-2, Math.Min(2, turning));
        owed = 0f;
    }
}
