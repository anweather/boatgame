using UnityEngine;

// A sheet that chafes where it rubs (D23, B291): loaded over ChafesFrom of its strength it wears, the harder the faster up to its full strength and no faster beyond it (the user, 2026-11-24), so worn through FraysAfter at the least it shows frayed (the sign); frayed and loaded over half its strength it waits as a chance moment (ChanceBook, about 1 in 4 a minute at three quarters), eased it never parts; parted, its sail flogs (Sail.SheetParted) until a hand on both ends knots it, a little shorter and no longer frayed; a new line at the village is whole. Its strength is the wind's push on its sail's whole area in a fresh breeze (StrengthOf, FreshBreeze), so a frayed line hauled hard in a fresh breeze is loaded about three quarters (the user, 2026-11-24: a danger "from a fresh breeze up"); a sound line never parts. Plain C#, built in the core.
public sealed class LineChafe
{
    public const float ChafesFrom = 0.3f;
    public const float FraysAfter = 600f;
    public const float KnotTakes = 0.25f;

    public readonly long place;
    public float strength;
    public float Chafe { get; private set; }
    public bool Parted { get; private set; }
    public int Knots { get; private set; }
    public float Shortened => Knots * KnotTakes;

    public LineChafe(long place, float strength)
    {
        this.place = place;
        this.strength = strength;
    }

    public const float FreshBreeze = 9f, AirDensity = 1.225f;

    public static float StrengthOf(float sailArea) => 0.5f * AirDensity * FreshBreeze * FreshBreeze * sailArea;

    public static float StrengthOf(BoatDesign d) => StrengthOf(d.sailArea);

    public bool Frayed => Chafe >= 1f;

    public static float WearRate(float load) => load > ChafesFrom ? (Mathf.Min(load, 1f) - ChafesFrom) / (1f - ChafesFrom) / FraysAfter : 0f;

    public static float FraysIn(float load) => load > ChafesFrom ? 1f / WearRate(load) : float.PositiveInfinity;

    public float Load(float pull) => strength > 0f ? Mathf.Max(0f, pull) / strength : 0f;

    public bool Waiting(ChanceBook book) => book.IsWaiting && book.Waiting.Kind == ChanceKind.ChafedLine && book.Waiting.place == place;

    public ChanceEnd Step(ChanceBook book, double now, float dt, float pull)
    {
        if (Parted) return ChanceEnd.None;
        float load = Load(pull);
        if (load > ChafesFrom) Chafe = Mathf.Min(1f, Chafe + WearRate(load) * dt);
        if (!Waiting(book) && !(Frayed && book.Begin(ChanceKind.ChafedLine, place, now, load))) return ChanceEnd.None;
        var end = book.Step(now, load);
        if (end == ChanceEnd.Happened) Parted = true;
        return end;
    }

    public bool Knot()
    {
        if (!Parted) return false;
        Parted = false;
        Chafe = 0f;
        Knots++;
        return true;
    }

    public void Restore(float chafe, bool parted, int knots)
    {
        Chafe = Mathf.Clamp01(chafe);
        Parted = parted;
        Knots = Mathf.Max(0, knots);
    }

    public bool Worn => Chafe > 0f || Parted || Knots > 0;

    public void Renew()
    {
        Parted = false;
        Chafe = 0f;
        Knots = 0;
    }
}
