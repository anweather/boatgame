using UnityEngine;

// Who lives in a cottage (C147, furniture-brief.md "The household decides what is there"): its trade from the village plan's use of the building, its standing, and how many live there (one or two grown, an old one, children, a baby in the cradle), from a fixed hash of the house and bounded by its floor and by the box beds its rooms hold, so every sleeper has a bed; never a seed or a roll.
public enum CottageTrade { Fisher, Farmer, Labourer, Smith, Miller, Woodman, Collier, Forester, Quarrier, Alewife }

public readonly struct CottageHousehold
{
    public readonly CottageTrade trade;
    public readonly Standing standing;
    public readonly int grown, old, children, babies;
    public readonly bool spins;

    public CottageHousehold(CottageTrade trade, Standing standing, int grown, int old, int children, int babies, bool spins)
    {
        this.trade = trade;
        this.standing = standing;
        this.grown = grown;
        this.old = old;
        this.children = children;
        this.babies = babies;
        this.spins = spins;
    }

    public bool Alone => grown + old + children + babies == 1;

    public int Sitters => grown + old + children;

    public int Sleepers => grown + old + children;

    public bool HasChildren => children + babies > 0;

    public int BedsWanted => Alone ? 1 : 1 + Mathf.CeilToInt((old + children) / 2f);

    public const float FloorEach = 3.2f;

    static float U(int seed, int salt) => 0.5f + 0.5f * TestGround.Hash(seed, 31, salt);

    public static CottageHousehold Of(CottageTrade trade, Standing standing, float floor, int beds, int seed)
    {
        if (U(seed, 1101) < 0.14f && trade != CottageTrade.Alewife)
            return new CottageHousehold(trade, standing, 1, 0, 0, 0, U(seed, 1103) < 0.6f);
        int most = Mathf.Clamp(Mathf.FloorToInt(floor / FloorEach), 2, 7);
        int grown = 2;
        int old = beds > 1 && most > 3 && U(seed, 1105) < 0.3f ? 1 : 0;
        int room = Mathf.Min(most - grown - old, (beds - 1) * 2 - old);
        int children = Mathf.Clamp(Mathf.FloorToInt(U(seed, 1107) * (room + 1)), 0, Mathf.Max(0, room));
        int babies = U(seed, 1109) < 0.3f ? 1 : 0;
        return new CottageHousehold(trade, standing, grown, old, children, babies, U(seed, 1111) < 0.35f);
    }

    public override string ToString() => Alone ? $"{trade}, alone" : $"{trade}, {grown} grown{(old > 0 ? ", an old one" : "")}{(children > 0 ? $", {children} child{(children > 1 ? "ren" : "")}" : "")}{(babies > 0 ? ", a baby" : "")}{(spins ? ", spins" : "")}";
}
