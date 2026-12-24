using UnityEngine;

// The goods themselves as they hang or lie in what BroughtThings sets up (D67): the fish on the peak's hooks and the nuts in the hollow's box, the same shapes a hand carries (CarriedParts), so what one laid down is what one sees there.
public static class BroughtGoods
{
    public static void Fish(KitRecipe r, int many)
    {
        for (int k = 0; k < many && k < BroughtThings.Hooks; k++) TradeThings.Lay(r, CarriedParts.Fish(TradeThings.FishLong, TradeThings.FishThick), BroughtThings.Hook(k) + new Vector3(0f, -0.05f - TradeThings.FishLong * 0.5f, 0.02f), Quaternion.Euler(90f, 18f * Mathf.Sin(k * 2.3f), 0f));
    }

    public static void Nuts(KitRecipe r, int many)
    {
        for (int k = 0; k < many; k++) TradeThings.Lay(r, CarriedParts.Coconut(TradeThings.NutSize), BroughtThings.PalmFoot(k) + Vector3.up * 0.04f, Quaternion.Euler(70f, 40f * k, 0f));
    }
}
