// The masts lightning split (B511, #1363), as the host shares them: a bit a mast, shown on a copy only when the host's bits change, so a strike a copy hears before the host's bits arrive is not mended by the bits it had before.
public static class SplitMasts
{
    public const int Most = 8;

    public static byte Of(Sail[] sails)
    {
        int bits = 0;
        for (int m = 0; sails != null && m < sails.Length && m < Most; m++)
            if (sails[m] != null && sails[m].Split) bits |= 1 << m;
        return (byte)bits;
    }

    public static void Show(Sail[] sails, byte was, byte now)
    {
        for (int m = 0; sails != null && m < sails.Length && m < Most; m++)
        {
            bool before = (was & (1 << m)) != 0, after = (now & (1 << m)) != 0;
            if (before == after || sails[m] == null) continue;
            if (after) sails[m].SplitMast();
            else sails[m].MendMast();
        }
    }
}
