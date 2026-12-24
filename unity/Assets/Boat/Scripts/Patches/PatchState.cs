// How one patch is (D38): its heat, how wet, burning, burnt through, scorched, broken, pitched, and how far through its burning and its drying; what is saved and sent of it.
public enum Wetness : byte { Dry, Damp, Soaked }

public readonly struct PatchState : System.IEquatable<PatchState>
{
    public readonly int heat, burnStep, dryMs;
    public readonly Wetness wet;
    public readonly bool burning, burnt, scorched, broken;
    public readonly byte pitch;

    public PatchState(int heat, Wetness wet, bool burning, bool burnt, bool scorched, byte pitch, int burnStep, int dryMs, bool broken = false)
    {
        this.broken = broken;
        this.heat = heat;
        this.wet = wet;
        this.burning = burning;
        this.burnt = burnt;
        this.scorched = scorched;
        this.pitch = pitch;
        this.burnStep = burnStep;
        this.dryMs = dryMs;
    }

    public PatchState DriedBy(int ms) => new(heat, wet, burning, burnt, scorched, pitch, burnStep, dryMs + ms, broken);

    public bool Untouched => heat == 0 && wet == Wetness.Dry && !burning && !burnt && !scorched && !broken && pitch == 0 && burnStep == 0 && dryMs == 0;

    public bool Equals(PatchState o) => heat == o.heat && wet == o.wet && burning == o.burning && burnt == o.burnt && scorched == o.scorched && broken == o.broken && pitch == o.pitch && burnStep == o.burnStep && dryMs == o.dryMs;

    public override bool Equals(object o) => o is PatchState s && Equals(s);

    public override int GetHashCode() => System.HashCode.Combine(heat, wet, burning, burnt, scorched, broken, pitch, System.HashCode.Combine(burnStep, dryMs));
}
