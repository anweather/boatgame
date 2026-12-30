// The fifteen by number, as the page and the counting ask for them.
public static class AllFifteen
{
    public const int Many = 15;

    public static Challenge Begins(int which, int seed)
    {
        Challenge c = which switch
        {
            0 => new BrokenDeck(),
            1 => new LongMast(),
            2 => new Blowholes(),
            3 => new BigBundle(),
            4 => new CounterRope(),
            5 => new CrabDrive(),
            6 => new LooseBarrel(),
            7 => new TwoOars(),
            8 => new HeaveTogether(),
            9 => new SeaLion(),
            10 => new InLine(),
            11 => new HotCoal(),
            12 => new RollingLog(),
            13 => new HandInHand(),
            _ => new SunPlate(),
        };
        c.Friends(seed);
        return c;
    }
}
