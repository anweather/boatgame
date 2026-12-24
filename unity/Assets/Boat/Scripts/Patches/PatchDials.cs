// The dials on a thing and on each of its skins (X19): how readily it catches, how fast it spreads fire, how fast it dries, each a times on the rules' own number; a curse, a tarred hull, a blessing.
[System.Serializable]
public struct PatchDials : System.IEquatable<PatchDials>
{
    public float catches, spreads, dries;

    public PatchDials(float catches, float spreads, float dries)
    {
        this.catches = catches;
        this.spreads = spreads;
        this.dries = dries;
    }

    public static readonly PatchDials One = new(1f, 1f, 1f);

    public static PatchDials Flammable(float times) => new(times, times, 1f);

    public PatchDials Times(PatchDials o) => new(catches * o.catches, spreads * o.spreads, dries * o.dries);

    public bool Equals(PatchDials o) => catches == o.catches && spreads == o.spreads && dries == o.dries;

    public override bool Equals(object o) => o is PatchDials d && Equals(d);

    public override int GetHashCode() => System.HashCode.Combine(catches, spreads, dries);

    public override string ToString() => $"catches x{catches:0.##}, spreads x{spreads:0.##}, dries x{dries:0.##}";
}
