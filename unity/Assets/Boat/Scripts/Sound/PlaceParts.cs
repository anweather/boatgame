using System;

// The plans of the sounds of places made from real recordings (-ears): the woods in the wind (dry palm, leaf, reed, grass) and the rain on what is near, their banks in Resources/SoundParts/Places, credits beside them; each loop with its own slow gusts and showers evened out, so that the game's gust and the game's rain are the ones heard.
public static partial class RecordedParts
{
    public const string PlacesFolder = "Places/";

    public const float EvenedOver = 1.1f, EvenedShare = 0.85f, PlaceRms = 0.1f;

    public static PartsPlan GrovePalm => new("grove-palm", GrovePalmPieces, 37f, 1, 1.5f, 6f, 9f, 201, PlaceRms);
    public static PartsPlan GroveLeaf => new("grove-leaf", GroveLeafPieces, 37f, 1, 1.5f, 6f, 9f, 202, PlaceRms);
    public static PartsPlan GroveReed => new("grove-reed", GroveReedPieces, 31f, 1, 1.5f, 6f, 9f, 203, PlaceRms);
    public static PartsPlan GroveGrass => new("grove-grass", GroveGrassPieces, 31f, 1, 1.5f, 6f, 9f, 204, PlaceRms);
    public static PartsPlan RainThatch => new("rain-thatch", RainThatchPieces, 29f, 1, 1f, 6f, 9f, 205, PlaceRms);
    public static PartsPlan RainDeck => new("rain-deck", RainDeckPieces, 29f, 1, 1f, 6f, 9f, 206, PlaceRms);
    public static PartsPlan RainSail => new("rain-sail", RainSailPieces, 29f, 1, 1f, 6f, 9f, 207, PlaceRms);
    public static PartsPlan RainLeaves => new("rain-leaves", RainLeavesPieces, 29f, 1, 1f, 6f, 9f, 208, PlaceRms);
    public static PartsPlan RainStill => new("rain-still", RainStillPieces, 29f, 1, 1f, 6f, 9f, 209, PlaceRms);
    public static PartsPlan RainSand => new("rain-sand", RainSandPieces, 29f, 1, 1f, 6f, 9f, 210, PlaceRms);
    public static PartsPlan Drips => new("drips", DripsPieces, 37f, 1, 1f, 6f, 9f, 211, PlaceRms);

    public static PartsPlan[] Places => new[] { GrovePalm, GroveLeaf, GroveReed, GroveGrass, RainThatch, RainDeck, RainSail, RainLeaves, RainStill, RainSand, Drips };

    public static PartsPlan OfRain(RainOn.On on) => on switch
    {
        RainOn.On.Thatch => RainThatch,
        RainOn.On.Deck => RainDeck,
        RainOn.On.Sail or RainOn.On.Hat => RainSail,
        RainOn.On.Leaves => RainLeaves,
        RainOn.On.Sand => RainSand,
        RainOn.On.Water => RainStill,
        _ => Drips,
    };

    public static PartsPlan OfGrove(Groves.Kind kind) => kind switch
    {
        Groves.Kind.Palm => GrovePalm,
        Groves.Kind.Leaf => GroveLeaf,
        Groves.Kind.Reed => GroveReed,
        _ => GroveGrass,
    };

    public static float[] Evened(float[] loop, int rate, float rms)
    {
        int n = loop.Length, half = (int)(EvenedOver * rate * 0.5f);
        var sums = new double[n + 1];
        for (int i = 0; i < n; i++) sums[i + 1] = sums[i] + loop[i] * (double)loop[i];
        double mean = Math.Sqrt(sums[n] / n);
        var even = new float[n];
        for (int i = 0; i < n; i++)
        {
            int a = i - half, b = i + half;
            double sum = a < 0 ? sums[n] - sums[a + n] + sums[b] : b > n ? sums[n] - sums[a] + sums[b - n] : sums[b] - sums[a];
            double here = Math.Sqrt(sum / (2 * half));
            even[i] = (float)(loop[i] * Math.Min(Math.Pow(mean / Math.Max(here, mean * 0.02), EvenedShare), 8.0));
        }
        float k = rms / Math.Max(PartsMixer.Rms(even), 1e-9f);
        for (int i = 0; i < n; i++) even[i] = PartsMixer.Soft(even[i] * k);
        return even;
    }

    public static float[] PlaceLoop(PartsPlan plan, float[] bank, int rate) => Evened(PartsMixer.Loop(plan, bank, rate), rate, plan.rms);
}
