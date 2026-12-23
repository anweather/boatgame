using UnityEngine;

// The five tallies on the wright's bench (-ship-on-the-slip, #1655), one for each piece of the ship in the order they are built: a split stick of chalk-rubbed ash with a notch cut for each gold and a nick for each silver she asks for it, and hung at its end what else it wants (a peg of oak a timber, a bead of resin, a knot of sailcloth), so a crew reads the price with its eyes and its hands and nobody says a number. Paid, a tally is cut through and its halves lie apart, the wood white where the knife went; Cutting is the one being cut now, from 0 to 1. Plain shapes in the slip's frame.
public static class SlipTallies
{
    public const float Long = 0.44f, Thick = 0.045f, Apart = 0.2f, CutAt = 0.6f;

    public static readonly (int gold, int silver, int timber, int resin, int sails)[] Default = Of(null);

    public static (int, int, int, int, int)[] Of((int coins, int timber, int resin, int sails)[] pieces)
    {
        pieces ??= new[] { (133, 3, 0, 0), (160, 3, 0, 0), (187, 2, 6, 0), (160, 2, 0, 0), (160, 0, 0, 3) };
        return System.Array.ConvertAll(pieces, p => (p.coins / 100, Mathf.CeilToInt(p.coins % 100 / 10f), p.timber, p.resin, p.sails));
    }

    public static Vector3 At(int k) => new(SlipYard.Bench.x + (2f - k) * Apart, SlipYard.G + SlipYard.BenchHigh + Thick * 0.5f, SlipYard.Bench.z + 0.02f);

    public static readonly Vector3 CoinsAt = new(SlipYard.Bench.x - 0.78f, SlipYard.G + SlipYard.BenchHigh, SlipYard.Bench.z + 0.14f);

    public static void Lay(ShipWright w, int paid, float cutting, (int gold, int silver, int timber, int resin, int sails)[] prices = null)
    {
        prices ??= Default;
        for (int k = 0; k < prices.Length; k++) Tally(w, At(k), k, prices[k], k < paid ? 1f : k == paid ? cutting : 0f);
        if (cutting is <= 0f or >= 1f || paid >= prices.Length) return;
        var at = At(paid) + new Vector3(0f, 0.02f, Long * (0.5f - CutAt)) + Vector3.up * (0.02f + 0.03f * Mathf.Abs(Mathf.Sin(cutting * 18f)));
        w.Timber(CityLooks.Slate, at + new Vector3(-0.1f, 0f, 0f), at + new Vector3(0.12f, 0.02f, 0f), 0.006f, 0.05f, Vector3.up);
        w.Spar(CityLooks.ShipOakDark, at + new Vector3(0.12f, 0.02f, 0f), at + new Vector3(0.26f, 0.035f, 0f), 0.03f, 0.034f, 6);
    }

    public static void Coins(ShipWright w, int gold, int silver, int bronze)
    {
        int stack = 0;
        void Stacks(string look, int count, float wide)
        {
            for (; count > 0; count -= 10, stack++)
            {
                var at = CoinsAt + new Vector3(0.045f * (stack % 4), 0f, -0.05f * (stack / 4));
                for (int k = 0; k < Mathf.Min(10, count); k++) w.Spar(look, at + new Vector3(0.002f * (k % 3 - 1), 0.0045f * k, 0f), at + new Vector3(0.002f * (k % 3 - 1), 0.0045f * k + 0.004f, 0f), wide, wide, 10);
            }
        }
        Stacks(CityLooks.Gilding, gold, 0.038f);
        Stacks(CityLooks.ScalePearl, silver, 0.034f);
        Stacks(CityLooks.Bronze, bronze, 0.03f);
    }

    static void Tally(ShipWright w, Vector3 at, int k, (int gold, int silver, int timber, int resin, int sails) price, float cut)
    {
        const string ash = CityLooks.ShipOakPale, white = CityLooks.ShipCream, dark = CityLooks.Soot;
        bool parted = cut >= 1f;
        var turn = Quaternion.Euler(0f, 5f * (ShipWright.U(k, 91) - 0.5f), 0f);
        var other = parted ? Quaternion.Euler(0f, 13f + 6f * k % 9f, 0f) : turn;
        float z0 = -Long * 0.5f, z1 = Long * 0.5f, zc = Long * (0.5f - CutAt), gap = parted ? 0.035f : 0f;
        Vector3 P(float z, float x = 0f, float y = 0f) => at + turn * new Vector3(x, y, z);
        Vector3 Q(float z, float x = 0f, float y = 0f) => at + turn * new Vector3(0f, 0f, zc - gap) + other * new Vector3(x, y, z - zc);
        w.Timber(ash, P(zc + gap * 0.3f), P(z1), Thick, Thick, turn * Vector3.up);
        w.Timber(ash, Q(z0), Q(zc), Thick, Thick, other * Vector3.up);
        if (parted)
        {
            w.Box(white, P(zc + gap * 0.3f + 0.002f), new Vector3(Thick * 1.02f, Thick * 1.02f, 0.012f), turn);
            w.Box(white, Q(zc - 0.002f), new Vector3(Thick * 1.02f, Thick * 1.02f, 0.012f), other);
        }
        else if (cut > 0f) w.Box(white, P(zc, 0f, Thick * (0.5f - 0.45f * cut)), new Vector3(Thick * 1.04f, Thick * 0.9f * cut, 0.014f), turn);
        for (int i = 0; i < price.gold; i++) w.Box(dark, P(z1 - 0.03f - 0.03f * i, 0f, Thick * 0.5f), new Vector3(Thick * 1.03f, 0.014f, 0.016f), turn);
        for (int i = 0; i < price.silver; i++) w.Box(dark, P(z1 - 0.045f - 0.03f * price.gold - 0.014f * i, Thick * 0.28f, Thick * 0.5f), new Vector3(Thick * 0.46f, 0.008f, 0.006f), turn);
        for (int i = 0; i < price.timber; i++) w.Spar(CityLooks.ShipOak, Q(z0 - 0.03f, -0.02f + 0.02f * i, -Thick * 0.3f), Q(z0 - 0.085f, -0.02f + 0.02f * i, -Thick * 0.3f), 0.014f, 0.012f, 5);
        for (int i = 0; i < price.resin; i++) ShipMadeThings.Lump(w, Q(z0 - 0.025f - 0.022f * (i / 2), -0.012f + 0.024f * (i % 2), -Thick * 0.28f), 0.01f, CityLooks.HoneyWax, 5);
        for (int i = 0; i < price.sails; i++) w.Box(CityLooks.ShipCanvas, Q(z0 - 0.02f - 0.022f * i, 0f, -Thick * 0.38f), new Vector3(0.05f, 0.012f, 0.018f), other);
    }
}
