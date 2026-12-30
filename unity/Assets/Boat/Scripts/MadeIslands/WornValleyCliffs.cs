using System.Collections.Generic;
using UnityEngine;

// What the broken cliffs ask of the valley isle worn by the ages (#1770, -worn-valley): dark flows of basalt as the crag over the river's spring is, the river and its lakes, the tarn, the five places and whatever grows spared. Without that switch the isle is not answered for and keeps the file's smooth rock.
public static class WornValleyCliffs
{
    public const float MainLeft = 17f, OtherLeft = 15f, Spared = 8f, WaterClear = 20f, SteepNear = 0.7f, StillShore = 0.9f, Fades = 2.2f;

    public static readonly Color Ledges = new(0.40f, 0.50f, 0.27f);

    public static bool Is(IMadeGround made) => IsleFileGround.WornUnder(made) != null;

    public static readonly Vector2 Crag = new(127f, 259f), CragHalf = new(66f, 34f);
    public const float CragFront = -24f, CragSpring = 3.5f;

    public static readonly (Vector2 at, float round)[] Clefts = { (new(151f, 263f), 2.5f), (new(68f, 163f), 3f), (new(72f, 163f), 3f), (new(76f, 160f), 4f), (new(79f, 157f), 3f), (new(42f, 346f), 3.5f), (new(-218f, 250f), 2.5f), (new(247f, 229f), 3f), (new(269f, 211f), 2f), (new(188f, -158f), 5f), (new(174f, -169f), 4f), (new(-67f, 174f), 2f), (new(350f, 215f), 2f), (new(301f, 122f), 3f), (new(386f, 301f), 2.5f), (new(-219f, 127f), 2.5f), (new(-18f, 133f), 2f), (new(82f, 172f), 2f) };
    public const float CleftFades = 1.5f;

    static bool BehindTheCrag(Vector2 at) => Mathf.Abs(at.x - Crag.x) < CragHalf.x && at.y > Crag.y + CragFront && at.y < Crag.y + CragHalf.y && AwayFromTheSpring(at) > CragSpring;

    static float AwayFromTheSpring(Vector2 at)
    {
        var off = at - ValleyRiver.Spring;
        return off.magnitude - 9f;
    }

    static bool Left(Vector2 at) => !BehindTheCrag(at) && (ValleyRiver.Away(at, true) < MainLeft || ValleyRiver.Away(at) < OtherLeft);

    public static CliffsAsked For(IslandPlan plan, List<Vector2> trees, List<Vector2> palms, float[] heights, int n, float step)
    {
        var kept = new List<KeptRound>();
        float half = plan.half;
        void Round(Vector2 at, float high, float whole, float fades, bool stays) => kept.Add(new KeptRound(new Vector3(at.x, high, at.y), whole, fades, stays));
        for (int j = 2; j < n - 2; j++)
            for (int i = 2; i < n - 2; i++)
            {
                int k = j * n + i;
                var at = new Vector2(i * step - half, j * step - half);
                if (BehindTheCrag(at)) continue;
                float away = ValleyRiver.Away(at);
                if (away < WaterClear)
                {
                    Round(at, heights[k], step * 0.75f, Fades, false);
                    continue;
                }
                float steepest = Mathf.Max(Mathf.Abs(heights[k + 2] - heights[k - 2]), Mathf.Abs(heights[k + 2 * n] - heights[k - 2 * n])) / (4f * step);
                if (steepest < SteepNear) continue;
                if (away < OtherLeft + Spared || ValleyRiver.Away(at, true) < MainLeft + Spared || MadeLooks.Water(plan.made.GroundAt(at))) Round(at, heights[k], step * 0.75f, Fades, false);
            }
        bool Turfed(Vector2 at)
        {
            int k = Mathf.FloorToInt((at.y + half) / step) * n + Mathf.FloorToInt((at.x + half) / step);
            float x = (heights[k + 1] - heights[k] + heights[k + n + 1] - heights[k + n]) * 0.5f, y = (heights[k + n] - heights[k] + heights[k + n + 1] - heights[k + 1]) * 0.5f;
            return x * x + y * y < WornValley.CliffFrom * WornValley.CliffFrom * step * step;
        }
        foreach (var (at, round) in Clefts) Round(at, plan.made.Shape(at, out _, out _, out _), round, CleftFades, true);
        foreach (var at in trees) Round(at, plan.made.Shape(at, out _, out _, out _), CliffsKept.TreeRound, CliffsKept.TreeFades, false);
        foreach (var at in palms) Round(at, plan.made.Shape(at, out _, out _, out _), CliffsKept.TreeRound, CliffsKept.TreeFades, true);
        return new CliffsAsked { workedFile = IsleFileGround.WornUnder(plan.made).rockFile, rock = RockKind.Basalt.name, page = LayerPage.BasaltFlows, wet = false, lee = StillShore, closes = at => !Left(at), seed = WornValley.Seed, kept = kept, cliff = plan.made.Look(MadeLook.Cliff), turf = Ledges, leaves = at => Left(at) || Turfed(at) };
    }
}
