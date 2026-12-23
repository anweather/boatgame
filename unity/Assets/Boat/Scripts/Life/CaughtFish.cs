// A fish landed (G03, D25's study; the owner's ruling of 2026-11-25: spoiling in minutes of play): counted in seconds of the world's clock from when it came aboard, fresh for half its keeping (GameDay.FreshFishMinutes, 90 minutes of play), then going off (it smells, the flies find it), spoiled after the whole; salted with a quarter of its weight in salt before it spoils, it keeps, and is salted fish to a stall; the time it lies on ice (Chill, W24) counts for a quarter (IceKeeps). Plain C#, built in the core.
public enum Freshness { Fresh, GoingOff, Spoiled, Salted }

public sealed class CaughtFish
{
    public const double SpoilsAfterMinutes = GameDay.FreshFishMinutes, GoesOffAfterMinutes = SpoilsAfterMinutes * 0.5;
    public const float SaltPerKg = 0.25f;
    public const string SaltedGood = "salted fish";

    public readonly LineFishKind kind;
    public readonly float kg;
    public readonly double caughtAt;
    public bool Salted { get; private set; }
    double spared, chilledTo;

    public CaughtFish(LineFishKind kind, float kg, double caughtAt)
    {
        this.kind = kind;
        this.kg = kg;
        this.caughtAt = caughtAt;
    }

    public CaughtFish(HookedFish fish, double caughtAt) : this(fish.kind, fish.kg, caughtAt) { }

    public Freshness At(double world)
    {
        if (Salted) return Freshness.Salted;
        double minutes = (world - caughtAt - spared) / 60.0;
        return minutes >= SpoilsAfterMinutes ? Freshness.Spoiled : minutes >= GoesOffAfterMinutes ? Freshness.GoingOff : Freshness.Fresh;
    }

    public void Chill(double from, double to)
    {
        double since = System.Math.Max(from, System.Math.Max(caughtAt, chilledTo));
        if (to <= since || Salted || At(since) == Freshness.Spoiled) return;
        spared += IceKeeps.Spared(to - since);
        chilledTo = to;
    }

    public float SaltNeeded => kg * SaltPerKg;

    public bool Salt(ref float saltKg, double world)
    {
        if (Salted || At(world) == Freshness.Spoiled || saltKg < SaltNeeded) return false;
        saltKg -= SaltNeeded;
        Salted = true;
        return true;
    }

    public string Good(double world) => Salted ? SaltedGood : At(world) == Freshness.Spoiled ? null : kind.name;
}
