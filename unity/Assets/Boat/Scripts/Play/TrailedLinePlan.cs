using UnityEngine;

// A trailed fishing line's plain parts (out of TrailedLines, R47): each boat's line placed by its name's hash, its coil lying on what the boat has at her stern (a raft's logs, a canoe's aft thwart, a deck), how often the water under its float is looked at and the line told again, the float bobbing while a bite waits, pulled under by a fish on the hook or riding high, and the BITE lines for the log; TrailedLines keeps the coil, the float and the line drawn.
public static class TrailedLinePlan
{
    public const float Trails = 14f, Reach = 1.2f, CoilHalf = 0.04f, CoilRound = 0.11f, AftThwart = 0.24f, CoilAside = 0.35f, CoilIn = 0.35f, FloatSize = 0.25f, BobHz = 2.4f, BobDeep = 0.16f, LooksEvery = 5f, LineWide = 0.012f, ToldAgainEvery = 5f;

    public static long PlaceOf(string key)
    {
        ulong h = 14695981039346656037UL;
        foreach (char c in key)
        {
            h ^= c;
            h *= 1099511628211UL;
        }
        return (long)(h >> 1);
    }

    public static Vector3 CoilAt(BoatDesign design)
    {
        float stern = -design.length * 0.5f + CoilIn;
        if (design.carved)
        {
            float z = -design.length * AftThwart;
            return new Vector3(HullPlan.HalfWidth(design, z) * 0.5f, HullPlan.TopAt(design, z) - 0.01f + CoilHalf, z);
        }
        float on = design.awash ? new RaftParts.Raft(design.length, design.beam, design.depth).Top(CoilAside, CoilRound) : MastLightning.DeckOf(design);
        return new Vector3(CoilAside, on + CoilHalf, stern);
    }

    public static bool LooksAgain(double now, double lookedAt) => now - lookedAt >= LooksEvery || now < lookedAt;

    public static bool ToldAgain(double now, double toldAt) => now - toldAt >= ToldAgainEvery || now < toldAt;

    public static float FloatShown(float y, bool waiting, bool hooked, float t)
    {
        if (waiting) y -= BobDeep * (0.5f + 0.5f * Mathf.Sin(t * BobHz * 2f * Mathf.PI)) + (Mathf.Repeat(t, 1.7f) < 0.25f ? BobDeep : 0f);
        else if (hooked) y -= FloatSize * 0.8f;
        else y += FloatSize * 0.3f;
        return y;
    }

    public static string Bitten(string key, ChanceEnd end) => end == ChanceEnd.Happened ? $"BITE {key}: a fish on the hook" : $"BITE {key}: the bait taken";

    public static string Bobs(string key, float water) => $"BITE {key}: the float bobs ({water:0.0} fish under it)";

    public static string Thrown(string key, bool baited) => $"BITE {key}: the line thrown out{(baited ? ", baited" : ", its hook bare")}";
}
