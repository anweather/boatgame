using UnityEngine;
using static RaftMade;

// The raft's lamp on its pole and the line of fish drying from it (RaftMade).
public static class RaftMadeLamp
{
    public static void Lamp(RaftSkins s, RaftDressed d)
    {
        float x = RaftSteps.LampX, z = RaftSteps.LampZ;
        s.Along(CityLooks.Pole, new[] { new Vector3(x, DeckAt(x) - 0.06f, z), new Vector3(x + 0.008f, 1f, z), new Vector3(x, RaftSteps.LampPole, z) }, i => 0.028f - 0.005f * i, 7);
        s.Rod(CityLooks.Pole, new Vector3(x + 0.05f, RaftSteps.LampPole - 0.1f, z), new Vector3(x - 0.27f, RaftSteps.LampPole - 0.04f, z), 0.03f, 5);
        s.Rod(CityLooks.Pole, new Vector3(x, RaftSteps.LampPole - 0.32f, z), new Vector3(x - 0.17f, RaftSteps.LampPole - 0.07f, z), 0.022f, 5);
        s.Lashed(CityLooks.Rope, new Vector3(x, RaftSteps.LampPole - 0.09f, z), new Vector3(0.6f, 0.8f, 0f), 0.06f, 3);
        foreach (float y in new[] { 0.02f, 0.06f }) s.Lashed(CityLooks.Rope, new Vector3(x, DeckAt(x) + y, z), Vector3.up, 0.06f, 2, 0.022f);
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
            float t = (i + 0.7f + 0.2f * Off(i, 50)) / (d.fish + 1f), size = 0.27f + 0.07f * U(i, 51);
            Fish(s, RaftSkins.HungAt(a, b, sag, t), size, i);
        }
    }

    static void Fish(RaftSkins s, Vector3 hook, float size, int key)
    {
        var turn = Quaternion.Euler(6f * Off(key, 52), 90f + 24f * Off(key, 53), 0f);
        string look = U(key, 54) < 0.35f ? CityLooks.TanSail : CityLooks.Stockfish;
        foreach (int side in new[] { -1, 1 })
        {
            Vector3 P(float along, float wide) => hook + turn * new Vector3(0.02f * Mathf.Sin(along * 9f + key), -along * size, side * wide * size);
            var line = new (float along, float wide)[] { (0.0f, 0.03f), (0.1f, 0.045f), (0.3f, 0.14f), (0.62f, 0.17f), (0.86f, 0.11f), (1f, 0.02f) };
            for (int k = 0; k + 1 < line.Length; k++)
            {
                Vector3 m0 = P(line[k].along, 0f), m1 = P(line[k + 1].along, 0f), e0 = P(line[k].along, line[k].wide) + turn * Vector3.right * 0.025f, e1 = P(line[k + 1].along, line[k + 1].wide) + turn * Vector3.right * 0.025f;
                s.Triangle(look, m0, e0, e1, turn * Vector3.right);
                s.Triangle(look, m0, e1, m1, turn * Vector3.right);
            }
            s.Triangle(look, hook + Vector3.down * (0.03f * size), hook + turn * new Vector3(0f, 0.09f * size, side * 0.11f * size), hook + turn * new Vector3(0f, 0.02f * size, side * 0.03f * size), turn * Vector3.right);
        }
        s.Turn(CityLooks.Rope, hook + Vector3.up * 0.004f, turn * Vector3.right, Vector3.up, 0.02f, 0.03f, 0.008f, 5, 3);
    }
}
