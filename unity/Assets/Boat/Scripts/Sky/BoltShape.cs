using UnityEngine;

// A forked bolt's shape (experiment #1533, off by default; -bolt-forked turns it on): from a strike's seed numbers, the same on every machine (D2), its main channel from head to foot bent in long legs and kinked short, and three to six dimmer, thinner side branches leaving it in its upper two thirds and ending in the air, shorter lower down; Lightning draws them.
public static class BoltShape
{
    public const string Flag = "-bolt-forked";
    public static readonly bool On = CommandLine.Has(Flag);

    public const int MainPoints = 40, BranchPoints = 10, FewestBranches = 3, MostBranches = 6, Legs = 6;
    public const float Bend = 0.08f, Kink = 0.018f, BranchKink = 0.07f;
    public const float FirstFrom = 0.06f, LastFrom = 0.62f;
    public const float ShortestReach = 0.25f, LongestReach = 0.5f, ShorterLower = 0.5f;
    public const float LeastDroop = 0.45f, MostDroop = 0.8f;
    public const float DimmestBranch = 0.6f, BrightestBranch = 0.9f;
    public const float BranchTipLit = 0.45f, BranchTipWide = 0.5f, FirstStrokeLasts = 0.04f;

    const int BendAt = 100, KinkAt = 200, CountAt = 300, BranchAt = 400;

    public static Vector3[][] NewBranches()
    {
        var branches = new Vector3[MostBranches][];
        for (int b = 0; b < MostBranches; b++) branches[b] = new Vector3[BranchPoints];
        return branches;
    }

    public static float FirstStroke(float since) => Mathf.Exp(-since / FirstStrokeLasts);

    public static Vector3[] Wandered(int seed, int key, long spell, Vector3 head, Vector3 foot, float height, float share, Vector3[] path)
    {
        for (int i = 0; i < path.Length; i++)
        {
            float t = i / (path.Length - 1f), wander = Mathf.Sin(t * Mathf.PI) * height * share;
            path[i] = Vector3.Lerp(head, foot, t) + new Vector3(Unit(seed, key, spell, 10 + i) - 0.5f, 0f, Unit(seed, key, spell, 40 + i) - 0.5f) * wander;
        }
        return path;
    }

    public static float Unit(int seed, int key, long spell, int i) => Seeded.Unit(seed, unchecked(key + 1), (int)spell, i);

    public static int Make(int seed, int key, long spell, Vector3 head, Vector3 foot, Vector3[] main, Vector3[][] branches, float[] brightness)
    {
        float height = Mathf.Abs(head.y - foot.y);
        int last = main.Length - 1;
        for (int i = 0; i <= last; i++)
        {
            float t = i / (float)last;
            float leg = t * Legs;
            int from = Mathf.Min((int)leg, Legs - 1);
            float along = leg - from;
            float bendX = Mathf.LerpUnclamped(Knot(seed, key, spell, from, 0), Knot(seed, key, spell, from + 1, 0), along);
            float bendZ = Mathf.LerpUnclamped(Knot(seed, key, spell, from, 1), Knot(seed, key, spell, from + 1, 1), along);
            bool end = i == 0 || i == last;
            float kinkX = end ? 0f : Unit(seed, key, spell, KinkAt + 2 * i) - 0.5f;
            float kinkZ = end ? 0f : Unit(seed, key, spell, KinkAt + 2 * i + 1) - 0.5f;
            main[i] = Vector3.LerpUnclamped(head, foot, t) + new Vector3(bendX * Bend * 2f + kinkX * Kink * 2f, 0f, bendZ * Bend * 2f + kinkZ * Kink * 2f) * height;
        }

        int count = Mathf.Min(Mathf.Min(FewestBranches + (int)(Unit(seed, key, spell, CountAt) * (MostBranches - FewestBranches + 1)), MostBranches), Mathf.Min(branches.Length, brightness.Length));
        int highestStart = Mathf.Max(1, (int)(last * FirstFrom));
        int lowestStart = (int)(last * LastFrom);
        for (int b = 0; b < count; b++)
        {
            int at = BranchAt + 10 * b;
            float share = (b + Unit(seed, key, spell, at)) / count;
            int start = Mathf.Clamp(Mathf.RoundToInt(Mathf.Lerp(highestStart, lowestStart, share)), highestStart, lowestStart);
            float startT = start / (float)last;
            float reach = height * Mathf.Lerp(ShortestReach, LongestReach, Unit(seed, key, spell, at + 1)) * (1f - ShorterLower * startT);
            float droop = Mathf.Lerp(LeastDroop, MostDroop, Unit(seed, key, spell, at + 2));
            float turn = Unit(seed, key, spell, at + 3) * Mathf.PI * 2f;
            float aside = Mathf.Sqrt(1f - droop * droop);
            var origin = main[start];
            var tip = origin + new Vector3(Mathf.Cos(turn) * aside * reach, -droop * reach * Mathf.Sign(head.y - foot.y), Mathf.Sin(turn) * aside * reach);
            var line = branches[b];
            int tipAt = line.Length - 1;
            for (int i = 0; i <= tipAt; i++)
            {
                float t = i / (float)tipAt;
                float kinkX = i == 0 ? 0f : Unit(seed, key, spell, at + 4 + 1000 * i) - 0.5f;
                float kinkZ = i == 0 ? 0f : Unit(seed, key, spell, at + 5 + 1000 * i) - 0.5f;
                line[i] = Vector3.LerpUnclamped(origin, tip, t) + new Vector3(kinkX, 0f, kinkZ) * (BranchKink * 2f * reach);
            }
            brightness[b] = Mathf.Lerp(DimmestBranch, BrightestBranch, Unit(seed, key, spell, at + 6));
        }
        return count;
    }

    static float Knot(int seed, int key, long spell, int knot, int axis) =>
        knot == 0 || knot == Legs ? 0f : Unit(seed, key, spell, BendAt + 2 * knot + axis) - 0.5f;
}
