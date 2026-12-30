using UnityEngine;

// The bucket, the basket and the eggs (-between-two, off): three loose things there were none of, their sizes and weights, how many lie at home and where, beside where one stands to throw. A bucket is filled by holding it in the sea; an egg is there again each morning.
public static class Pails
{
    public const int FirstId = 80, Buckets = 2, Baskets = 1, Eggs = 4, Places = Buckets + Baskets + Eggs;
    public const float Wide = 0.3f, High = 0.28f, Kilos = 1.6f, BasketWide = 0.42f, BasketHigh = 0.24f, BasketKilos = 0.8f, EggLong = 0.075f, EggWide = 0.056f, EggKilos = 0.07f, Morning = 6f, Aside = 1.5f, Apart = 0.75f;

    public static LooseKind KindAt(int i) => i < Buckets ? LooseKind.Bucket : i < Buckets + Baskets ? LooseKind.Basket : LooseKind.Egg;

    public static bool Is(LooseKind kind) => kind is LooseKind.Bucket or LooseKind.Basket or LooseKind.Egg;

    public static float Lies(LooseKind kind) => kind == LooseKind.Bucket ? High * 0.5f : kind == LooseKind.Basket ? BasketHigh * 0.5f : EggWide * 0.5f;

    public static float Length(LooseKind kind) => kind == LooseKind.Bucket ? Wide : kind == LooseKind.Basket ? BasketWide : EggLong;

    public static Vector2 PlaceAt(int i, Vector2 stand, Vector2 way)
    {
        var across = new Vector2(-way.y, way.x);
        if (i < Buckets + Baskets) return stand + across * Aside + way * ((i - 1) * Apart);
        int egg = i - Buckets - Baskets;
        return stand + across * (Aside + 0.75f + 0.1f * (egg % 2)) + way * (Apart + 0.14f * egg - 0.21f);
    }

    public static bool NewEggs(float hourBefore, float hourNow) => hourBefore < Morning && hourNow >= Morning;
}
