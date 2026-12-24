using UnityEngine;
using static RaftMade;

// The raft's lamp on its pole and the line of fish drying from it (RaftMade).
public static class RaftMadeLamp
{
    public static void Lamp(RaftSkins s, RaftDressed d)
    {
        Pole(s);
        if (!d.lampApart) s.Take(Hung(d).Turned(d.lampTurn, LampHook - d.lampTurn * LampHook));
    }

    public static void Pole(RaftSkins s)
    {
        float x = RaftSteps.LampX, z = RaftSteps.LampZ;
        s.Along(CityLooks.Pole, new[] { new Vector3(x, DeckAt(x) - 0.06f, z), new Vector3(x + 0.008f, 1f, z), new Vector3(x, RaftSteps.LampPole, z) }, i => 0.028f - 0.005f * i, 7);
        s.Rod(CityLooks.Pole, new Vector3(x + 0.05f, RaftSteps.LampPole - 0.1f, z), new Vector3(x - 0.27f, RaftSteps.LampPole - 0.04f, z), 0.03f, 5);
        s.Rod(CityLooks.Pole, new Vector3(x, RaftSteps.LampPole - 0.32f, z), new Vector3(x - 0.17f, RaftSteps.LampPole - 0.07f, z), 0.022f, 5);
        s.Lashed(CityLooks.Rope, new Vector3(x, RaftSteps.LampPole - 0.09f, z), new Vector3(0.6f, 0.8f, 0f), 0.06f, 3);
        foreach (float y in new[] { 0.02f, 0.06f }) s.Lashed(CityLooks.Rope, new Vector3(x, DeckAt(x) + y, z), Vector3.up, 0.06f, 2, 0.022f);
    }

    public static RaftSkins Hung(RaftDressed d)
    {
        var s = new RaftSkins();
        float z = RaftSteps.LampZ;
        var at = LampAt;
        s.Rope(CityLooks.Rope, 0.012f, 3, new Vector3(at.x, RaftSteps.LampPole - 0.055f, z), at + Vector3.up * 0.15f);
        s.Round(CityLooks.LampGlass, at + Vector3.down * 0.085f, Quaternion.identity, new[] { (0f, 0.055f), (0.05f, 0.075f), (0.12f, 0.072f), (0.165f, 0.05f) }, 8);
        s.Round(CityLooks.Bronze, at + Vector3.down * 0.115f, Quaternion.identity, new[] { (0f, 0.045f), (0.02f, 0.068f), (0.035f, 0.062f) }, 8);
        if (!d.Has(RaftGift.GlowCap)) s.Round(CityLooks.Bronze, at + Vector3.up * 0.075f, Quaternion.identity, new[] { (0f, 0.09f), (0.035f, 0.045f), (0.075f, 0.012f) }, 8);
        for (int k = 0; k < 4; k++)
        {
            float a = Mathf.PI * (0.25f + 0.5f * k);
            var way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            s.Rod(CityLooks.Bronze, at + way * 0.078f + Vector3.down * 0.09f, at + way * 0.07f + Vector3.up * 0.085f, 0.009f, 3, false);
        }
        if (d.Has(RaftGift.GlowCap)) s.Round(CityLooks.CapRim, at + Vector3.up * 0.055f, Quaternion.identity, new[] { (0f, 0.15f), (0.02f, 0.155f), (0.06f, 0.12f), (0.095f, 0.06f), (0.105f, 0.012f) }, 10, false);
        return s;
    }

    public static void FishLine(RaftSkins s, RaftDressed d)
    {
        float z = RaftSteps.LampZ, y = RaftSteps.LineHigh;
        var a = new Vector3(RaftSteps.LineX, y, z);
        var b = new Vector3(RaftSteps.LampX, y, z);
        s.Rod(CityLooks.Pole, new Vector3(a.x, DeckAt(a.x) - 0.06f, z), new Vector3(a.x, y + 0.06f, z), 0.046f);
        s.Lashed(CityLooks.Rope, new Vector3(a.x, DeckAt(a.x) + 0.03f, z), Vector3.up, 0.05f, 3, 0.022f);
        s.Lashed(CityLooks.Rope, a, Vector3.up, 0.046f, 2);
        s.Lashed(CityLooks.Rope, b, Vector3.up, 0.05f, 2);
        const float sag = 0.05f;
        s.Hung(CityLooks.Rope, a, b, sag, 0.014f);
        for (int i = 0; i < d.fish; i++)
        {
            float t = (i + 0.7f + 0.2f * Off(i, 50)) / (d.fish + 1f), size = 0.23f + 0.12f * U(i, 51);
            Fish(s, RaftSkins.HungAt(a, b, sag, t), size, i);
        }
    }

    static readonly (float middle, float edge, float wide)[] FishRows = { (0.035f, -0.06f, 0.125f), (0.07f, 0.045f, 0.07f), (0.15f, 0.15f, 0.03f), (0.25f, 0.25f, 0.095f), (0.4f, 0.4f, 0.17f), (0.58f, 0.58f, 0.2f), (0.76f, 0.75f, 0.17f), (0.88f, 0.87f, 0.125f), (0.95f, 1f, 0.045f) };

    static void Fish(RaftSkins s, Vector3 hook, float size, int key)
    {
        var turn = Quaternion.Euler(5f * Off(key, 52), 90f + 26f * Off(key, 53), 4f * Off(key, 59));
        float wide = 0.78f + 0.42f * U(key, 54), wring = 0.05f * Off(key, 56), under = 0.055f + 0.02f * U(key, 60);
        Vector3 out_ = turn * Vector3.right, over = turn * Vector3.forward, tail = hook + Vector3.down * under;
        Vector3 On(int side, int k, float share)
        {
            var (middle, edge, half) = FishRows[k];
            float a = Mathf.Lerp(middle, edge, share * share), fold = k < 3 ? 0.1f : 0.34f + 0.3f * U(key * 2 + (side + 1) / 2, 55), ragged = 1f + 0.1f * Off(key * 16 + k + (side + 1) * 4, 57);
            float reach = side * share * half * wide * ragged;
            return tail + turn * new Vector3(size * (Mathf.Abs(reach) * fold - 0.09f * half * Mathf.Sin(Mathf.PI * share) + 0.012f * Mathf.Sin(a * 8f + key)), -(a - 0.15f) * size, size * (reach + wring * a));
        }
        foreach (int side in new[] { -1, 1 })
            s.Skin(CityLooks.SplitFish, (i, j) => On(side, j, i * 0.5f), 2, FishRows.Length - 1, (i, j) => new Vector2(0.5f + side * 0.245f * i, 1f - Mathf.Clamp(Mathf.Lerp(FishRows[j].middle, FishRows[j].edge, i * i * 0.25f) + (j < 3 ? 0f : 0.01f), 0.002f, 0.998f)), out_);
        foreach (int side in new[] { -1, 1 })
        {
            Vector3 gill = On(side, 6, 0.93f), below = On(side, 7, 0.95f);
            s.Laid(CityLooks.SplitFish, On(side, 5, 0.97f) * 0.4f + gill * 0.6f, Vector3.Lerp(gill, below, 0.35f), gill + turn * new Vector3(0.012f, 0.04f + 0.025f * U(key + 40 * side + 40, 61), side * (0.016f + 0.014f * U(key + 40 * side + 40, 62))) * (size * 3.4f), new Vector2(0.45f, 0.93f), new Vector2(0.55f, 0.93f), new Vector2(0.5f, 0.998f), out_, out_, out_);
        }
        s.Bound(CityLooks.Rope, hook, Vector3.up, out_, 0.014f, 0.014f, 0.009f, 6);
        s.Rope(CityLooks.Rope, 0.009f, 3, hook + out_ * 0.01f, tail + out_ * 0.012f, tail - out_ * 0.01f + Vector3.down * 0.004f, hook - out_ * 0.01f);
        for (int k = 0; k < 2; k++) s.Bound(CityLooks.Rope, tail + Vector3.up * (0.009f * (k - 0.5f)), over, out_, 0.06f * size * wide, 0.02f, 0.009f, 6);
    }
}
