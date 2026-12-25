using System.Collections.Generic;
using UnityEngine;

// A sum as coins to draw (#1561), the same in an open palm, a dish, a chest and a pile: gold, silver and bronze side by side from the left, up to nine of each, every metal its own short stack climbing away from the eye a coin a step so each one's edge is seen, with a wider step after the fifth; past 999 more stacks of gold stand to the left. It lies on the origin with +y up, +z away from the one who looks and +x to their right, and is drawn as a token's discs are (AskToken.ColourOf).
public sealed class CoinsLaid
{
    public const int AStack = 9, AHand = 5;
    public const float Thick = 0.003f, Step = 0.0062f, HandStep = 0.0066f, StackPitch = 0.029f;

    static readonly float[] Wide = { 0.026f, 0.023f, 0.02f };

    public static float WideOf(CoinMetal metal) => Wide[(int)metal];

    public readonly int sum, gold, silver, bronze;
    public readonly List<CoinDisc> discs = new();

    public CoinsLaid(int sum)
    {
        this.sum = sum;
        gold = sum / Coins.Gold;
        silver = sum % Coins.Gold / Coins.Silver;
        bronze = sum % Coins.Silver;
        var stacks = new List<(CoinMetal metal, int count)>();
        for (int left = gold; left > 0; left -= AStack) stacks.Insert(0, (CoinMetal.Gold, Mathf.Min(left, AStack)));
        if (silver > 0) stacks.Add((CoinMetal.Silver, silver));
        if (bronze > 0) stacks.Add((CoinMetal.Bronze, bronze));
        for (int k = 0; k < stacks.Count; k++) Stack(stacks[k].metal, stacks[k].count, (k - (stacks.Count - 1) * 0.5f) * StackPitch);
    }

    static float Along(int coin) => coin * Step + coin / AHand * HandStep;

    void Stack(CoinMetal metal, int count, float right)
    {
        float wide = Wide[(int)metal], nearest = -Along(AStack - 1) * 0.5f;
        for (int k = 0; k < count; k++)
        {
            var at = new Vector3(right, (k + 0.5f) * Thick, nearest + Along(k));
            discs.Add(new CoinDisc(metal, new BuiltParts.Part(BuiltParts.Kind.Collar, KitLook.Stone, BuiltParts.Shape.Cask, at, new Vector3(wide, wide, Thick), Quaternion.Euler(-90f, 0f, 0f), "coins laid")));
        }
    }
}
