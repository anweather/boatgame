// A fish landed (G03, D25's study: fish spoil in a game day unless salted): counted in the world's days from when it came aboard (PaceSettings.Days), fresh for half a day, then going off (it smells, the flies find it), spoiled after a day; salted with a quarter of its weight in salt before it spoils, it keeps, and is salted fish to a stall. Plain C#, built in the core.
public enum Freshness { Fresh, GoingOff, Spoiled, Salted }

public sealed class CaughtFish
{
    public const double GoesOffAfterDays = 0.5, SpoilsAfterDays = 1.0;
    public const float SaltPerKg = 0.25f;
    public const string SaltedGood = "salted fish";

    public readonly LineFishKind kind;
    public readonly float kg;
    public readonly double caughtDays;
    public bool Salted { get; private set; }

    public CaughtFish(LineFishKind kind, float kg, double caughtDays)
    {
        this.kind = kind;
        this.kg = kg;
        this.caughtDays = caughtDays;
    }

    public CaughtFish(HookedFish fish, double caughtDays) : this(fish.kind, fish.kg, caughtDays) { }

    public Freshness At(double days)
    {
        if (Salted) return Freshness.Salted;
        double age = days - caughtDays;
        return age >= SpoilsAfterDays ? Freshness.Spoiled : age >= GoesOffAfterDays ? Freshness.GoingOff : Freshness.Fresh;
    }

    public float SaltNeeded => kg * SaltPerKg;

    public bool Salt(ref float saltKg, double days)
    {
        if (Salted || At(days) == Freshness.Spoiled || saltKg < SaltNeeded) return false;
        saltKg -= SaltNeeded;
        Salted = true;
        return true;
    }

    public string Good(double days) => Salted ? SaltedGood : At(days) == Freshness.Spoiled ? null : kind.name;
}
