using System.Collections.Generic;
using UnityEngine;

// What the broken cliffs ask of the valley isle worn by the ages (#1770, -worn-valley): the older rock in great walls with columns pushed up through it over the spring (RockKnot), or either way before that (ValleyRockSwitch), the river and its lakes, the tarn, the five places and whatever grows spared. Without that switch the isle is not answered for and keeps the file's smooth rock.
public static class WornValleyCliffs
{
    public const float MainLeft = 17f, OtherLeft = 15f, Spared = 8f, WaterClear = 20f, SteepNear = 0.7f, StillShore = 1f, Fades = 2.2f;

    public static readonly Color Ledges = new(0.40f, 0.50f, 0.27f);

    public static bool Is(IMadeGround made) => IsleFileGround.WornUnder(made) != null;

    public static readonly Vector2 Crag = new(127f, 259f), CragHalf = new(66f, 34f);
    public const float CragFront = -24f, CragSpring = 3.5f;

    public static readonly Vector4 OverTheSpring = new(127f, 262f, 58f, 36f);

    static readonly (Vector2 at, Vector2 way, float length, float high)[] Outcrops =
    {
        (new(94f, 209f), new(-1f, -0.4f), 8f, 1.7f), (new(80f, 196f), new(-0.3f, -1f), 7f, 1.5f), (new(112f, 187f), new(1f, 0.2f), 9f, 1.9f), (new(128f, 203f), new(1f, -0.3f), 7f, 1.4f), (new(86f, 178f), new(-0.6f, -1f), 8f, 1.6f),
    };

    public static void ByTheRiver(RiverLand land, Color cliff, ValleyRock rock)
    {
        if (rock == ValleyRock.Plain) return;
        if (rock == ValleyRock.Mixed) land.walls.RemoveAll(w => !w.crag && w.gateHalf <= 0f && w.line.Exists(BehindTheCrag));
        if (rock == ValleyRock.Mixed)
            for (int k = 0; k < Outcrops.Length; k++) RiverCrags.Ledge(land, Outcrops[k].at, Outcrops[k].way, -Vector2.up, Outcrops[k].length, Outcrops[k].high, ValleyRiver.Seed + 90 + 7 * k);
        Vector3 old = CliffLook.Of(null, cliff, Ledges).old, grey = Vector3.one * ((old.x + old.y + old.z) / 3f), stone = Vector3.Max(grey + (old - grey) * Warmer, Vector3.zero) * Darker;
        foreach (var wall in land.walls)
        {
            wall.columned = true;
            if (rock == ValleyRock.Mixed) wall.stone = stone;
        }
    }

    public static bool OnColumns(Vector2 p, ValleyRock rock)
    {
        float u = (p.x - OverTheSpring.x) / OverTheSpring.z, v = (p.y - OverTheSpring.y) / OverTheSpring.w;
        return rock == ValleyRock.Mixed && u * u + v * v < 1f;
    }

    public const float Darker = 0.7f, Warmer = 1.35f;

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
        foreach (var at in trees) Round(at, plan.made.Shape(at, out _, out _, out _), CliffsKept.TreeRound, CliffsKept.TreeFades, false);
        foreach (var at in palms) Round(at, plan.made.Shape(at, out _, out _, out _), CliffsKept.TreeRound, CliffsKept.TreeFades, true);
        var under = IsleFileGround.WornUnder(plan.made);
        var rock = under.rock;
        var told = rock == ValleyRock.Flows ? ValleyChokesOfFlows.All : ValleyChokes.All;
        var choked = new Vector4[told.Length / 4];
        for (int k = 0; k < choked.Length; k++) choked[k] = new Vector4(told[4 * k], told[4 * k + 1], told[4 * k + 2], told[4 * k + 3]);
        if (IslandWorld.Current.FallRock) return new CliffsAsked { rock = RockKind.Sandstone.name, page = LayerPage.FallenMountain, lee = StillShore, closes = at => !Left(at), seed = WornValley.Seed, kept = kept, cliff = plan.made.Look(MadeLook.Cliff), turf = Ledges, leaves = at => Left(at) || Turfed(at) };
        return new CliffsAsked { choked = choked, workedFile = under.rockFile, rock = RockKind.Basalt.name, page = rock == ValleyRock.Flows ? LayerPage.UnlikeFlows : null, knot = rock == ValleyRock.Mixed ? new RockKnot(WornValley.Seed, OverTheSpring) : null, wet = false, lee = StillShore, closes = at => !Left(at), seed = WornValley.Seed, kept = kept, cliff = plan.made.Look(MadeLook.Cliff), turf = Ledges, leaves = at => Left(at) || Turfed(at) };
    }
}
