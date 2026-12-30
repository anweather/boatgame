using System;
using System.Collections.Generic;
using UnityEngine;

// What stands on the square at a lashed city's landing, as building kit recipes (#1794, brief 570; where: LandingUse): the great beam a landed bundle is weighed on against stones, the trestle fish are opened on, heaps of bundles under a net, mats with goods laid out, coils of rope; the stalls, lines, baskets, boat and scales are the hand-made landing's. And the body of each (Bodies), as boxes in the thing's own frame, for whoever walks there to go round: what lies flat on the ground has none.
public static class LandingKit
{
    const float Coarse = SleeperKit.Coarse, Sunk = 0.15f, BeamFeet = 1.5f, BeamHigh = 4.1f, BeamArm = 1.75f, LineHalf = 2.3f;

    static KitRecipe Begun(string what, int seed, out Grown g)
    {
        var r = new KitRecipe(GiantLandingKit.Id, what, BuildingRole.Street, true, 0f, 0f, seed) { coarse = Coarse };
        g = new Grown(r) { thrifty = true };
        return r;
    }

    public static KitRecipe Of(LandingUse.Stand s, Func<Vector2, float> height)
    {
        var low = GiantLandingYards.Ground(height, s.at, s.turn);
        return s.kind switch
        {
            LandingUse.Kind.Beam => Beam(s.number, low),
            LandingUse.Kind.Stall => GiantLandingWorks.Stall(s.number, height, s.at, s.turn, Coarse),
            LandingUse.Kind.FishLine => GiantLandingYards.Drying(s.number, LineHalf, low, true, Coarse),
            LandingUse.Kind.Trestle => Trestle(s.number, low),
            LandingUse.Kind.Heap => Heap(s.number, low),
            LandingUse.Kind.Baskets => GiantLandingYards.Small(5, s.number, low, Coarse),
            LandingUse.Kind.Boat => GiantLandingWorks.Boat(s.number / 2 * 2, true, false, height, s.at),
            LandingUse.Kind.Scales => GiantLandingYards.Small(3, s.number, low, Coarse),
            LandingUse.Kind.Mat => Mat(s.number, low),
            _ => GiantLandingYards.Small(2, s.number, low, Coarse),
        };
    }

    public static List<(Vector3 centre, Vector3 size, Quaternion turn)> Bodies(LandingUse.Stand s, Func<Vector2, float> height)
    {
        var low = GiantLandingYards.Ground(height, s.at, s.turn);
        var all = new List<(Vector3 centre, Vector3 size, Quaternion turn)>();
        void Box(float x, float z, float wide, float high, float deep, float from = 0f)
        {
            float foot = low(x, z) - Sunk;
            all.Add((new Vector3(x, foot + from + (high - from + Sunk) * 0.5f, z), new Vector3(wide, high - from + Sunk, deep), Quaternion.identity));
        }
        switch (s.kind)
        {
            case LandingUse.Kind.Beam:
                for (int k = 0; k < 3; k++)
                {
                    float a = 2f * Mathf.PI * (k + 0.75f) / 3f;
                    var foot = new Vector3(Mathf.Cos(a) * BeamFeet, 0f, Mathf.Sin(a) * BeamFeet);
                    foot.y = low(foot.x, foot.z) - Sunk;
                    var way = new Vector3(-foot.x * 0.14f, BeamHigh + 0.45f, -foot.z * 0.14f) - foot;
                    all.Add((foot + way * 0.5f, new Vector3(0.22f, 0.22f, way.magnitude), Quaternion.LookRotation(way)));
                }
                foreach (float x in new[] { -BeamArm, BeamArm }) Box(x, 0f, 1.2f, 1.2f, 0.9f);
                Box(2.8f, 0.87f, 0.9f, 0.32f, 0.6f);
                break;
            case LandingUse.Kind.Stall:
                Box(0f, 0f, 2.24f, 1f, 0.9f);
                foreach (float side in new[] { -1f, 1f }) Box(side * 1.35f, 0f, 0.45f, 2.1f, 1.05f);
                break;
            case LandingUse.Kind.FishLine:
                foreach (float x in new[] { -LineHalf, LineHalf }) Box(x, 0f, 0.2f, 2.3f, 0.2f);
                break;
            case LandingUse.Kind.Trestle:
                Box(0f, 0f, 2.5f, 1f, 0.85f);
                foreach (var (x, z) in new[] { (-1.7f, 0.1f), (1.7f, -0.2f) }) Box(x, z, 0.5f, 0.35f, 0.5f);
                break;
            case LandingUse.Kind.Heap:
                Box(0f, 0f, 1.5f, 0.95f, 1.1f);
                break;
            case LandingUse.Kind.Boat:
                Box(0f, 0f, 1.6f, 1f, 4.2f);
                break;
            case LandingUse.Kind.Scales:
                Box(0f, 0f, 0.7f, 0.5f, 0.8f);
                break;
            case LandingUse.Kind.Baskets:
                Box(0f, 0f, 0.6f, 0.4f, 0.6f);
                break;
        }
        return all;
    }

    static KitRecipe Beam(int seed, Func<float, float, float> low)
    {
        var r = Begun("the weighing beam", seed, out var g);
        const float high = BeamHigh, arm = BeamArm, hung = 3.05f, tip = 0.14f;
        for (int k = 0; k < 3; k++)
        {
            float a = 2f * Mathf.PI * (k + 0.75f) / 3f;
            var foot = new Vector3(Mathf.Cos(a) * BeamFeet, 0f, Mathf.Sin(a) * BeamFeet);
            foot.y = low(foot.x, foot.z);
            GiantGrowth.Pole(g, foot - Vector3.up * 0.2f, new Vector3(-foot.x * 0.14f, high + 0.45f, -foot.z * 0.14f), 0.095f, seed + k);
            GiantGrowth.Pad(g, foot, 0.34f, seed + k);
        }
        GiantGrowth.Turns(g, Vector3.up * high, Vector3.up, 0.17f, 6, 0.035f, CityLooks.Dulse);
        CapGrowth.Rope(g, Vector3.up * high, Vector3.up * (hung + 0.05f), 0f, 0.045f, 1, CityLooks.GreatRope);
        GiantGrowth.Pole(g, new Vector3(-arm - 0.12f, hung - tip, 0f), new Vector3(arm + 0.12f, hung + tip, 0f), 0.075f, seed + 5);
        GiantGrowth.Turns(g, Vector3.up * hung, Vector3.right, 0.1f, 5, 0.03f);
        foreach (float s in new[] { -1f, 1f })
        {
            float top = hung + s * tip, pan = Mathf.Max(low(s * arm, 0f) + 0.5f, 0.75f + s * tip);
            foreach (var (x, z) in new[] { (-0.5f, -0.4f), (0.5f, -0.4f), (-0.5f, 0.4f), (0.5f, 0.4f) }) CapGrowth.Rope(g, new Vector3(s * arm, top, 0f), new Vector3(s * arm + x, pan, z), 0f, 0.022f, 1);
            for (int k = 0; k < 5; k++) GiantGrowth.Pole(g, new Vector3(s * arm - 0.58f, pan, -0.4f + 0.2f * k), new Vector3(s * arm + 0.58f, pan, -0.4f + 0.2f * k), 0.045f, seed + k);
            if (s < 0f)
            {
                CapGrowth.Boulder(g, new Vector3(s * arm, pan + 0.32f, 0f), new Vector3(0.5f, 0.34f, 0.38f), 12f, seed, CityLooks.DriedWeed);
                foreach (float x in new[] { -0.22f, 0.2f }) GiantGrowth.Turns(g, new Vector3(s * arm + x, pan + 0.33f, 0f), Vector3.right, 0.4f, 2, 0.026f, CityLooks.GreatRope);
            }
            else for (int k = 0; k < 4; k++) CapGrowth.Boulder(g, new Vector3(s * arm - 0.24f + 0.46f * (k % 2), pan + 0.12f + 0.2f * (k / 3), -0.16f + 0.3f * (k / 2 % 2)), new Vector3(0.2f, 0.17f, 0.18f), 50f * k, seed + k, CityLooks.Stone);
        }
        for (int k = 0; k < 5; k++)
        {
            float x = 2.5f + 0.3f * (k % 3), z = 0.7f + 0.34f * (k / 3), size = 0.12f + 0.035f * k;
            CapGrowth.Boulder(g, new Vector3(x, low(x, z) + size * 0.5f, z), new Vector3(size * 1.2f, size, size * 1.1f), 30f * k, seed + 20 + k, CityLooks.Stone);
        }
        return r;
    }

    static KitRecipe Trestle(int seed, Func<float, float, float> low)
    {
        var r = Begun("the gutting board", seed, out var g);
        const float half = 1.25f;
        float board = Mathf.Max(low(-half, 0f), low(half, 0f)) + 0.84f;
        foreach (float x in new[] { -half + 0.2f, half - 0.2f })
            foreach (float z in new[] { -0.42f, 0.42f }) GiantGrowth.Pole(g, new Vector3(x, low(x, z) - 0.1f, z), new Vector3(x, board, -z * 0.5f), 0.045f, seed + (int)(x * 3f + z * 5f));
        for (int k = 0; k < 6; k++) GiantGrowth.Pole(g, new Vector3(-half, board + 0.03f, -0.32f + 0.128f * k), new Vector3(half, board + 0.03f, -0.32f + 0.128f * k), 0.064f, seed + k);
        for (int k = 0; k < 7; k++)
        {
            float x = -1.02f + 0.33f * k, z = 0.1f * ((k * 3) % 4 - 1.5f);
            CapGrowth.Boulder(g, new Vector3(x, board + 0.12f, z), new Vector3(0.07f, 0.04f, 0.24f), 25f * ((k * 5) % 7 - 3f), seed + k, k % 3 == 0 ? CityLooks.Slate : CityLooks.Stockfish);
        }
        GiantLandingYards.Basket(g, new Vector3(-half - 0.45f, low(-half - 0.45f, 0.1f), 0.1f), 0.3f, seed, CityLooks.Stockfish);
        GiantLandingYards.Basket(g, new Vector3(half + 0.45f, low(half + 0.45f, -0.2f), -0.2f), 0.27f, seed + 1, CityLooks.Slate);
        return r;
    }

    static KitRecipe Heap(int seed, Func<float, float, float> low)
    {
        var r = Begun("what the ships brought", seed, out var g);
        foreach (var (x, z, up) in new[] { (-0.55f, -0.35f, 0), (0.35f, -0.4f, 0), (-0.3f, 0.45f, 0), (0.6f, 0.4f, 0), (0f, 0f, 1), (0.35f, 0.15f, 1) })
        {
            var at = new Vector3(x, low(x, z) + 0.26f + 0.46f * up, z);
            CapGrowth.Boulder(g, at, new Vector3(0.48f, 0.3f, 0.34f), 60f * x + 20f, seed + (int)(x * 9f), (seed + up + (x > 0f ? 1 : 0)) % 2 == 0 ? CityLooks.DriedWeed : CityLooks.Bleached);
            GiantGrowth.Turns(g, at, Quaternion.Euler(0f, 60f * x + 20f, 0f) * Vector3.right, 0.34f, 2, 0.022f, z > 0f ? CityLooks.Dulse : CityLooks.GreatRope);
        }
        return r;
    }

    static KitRecipe Mat(int seed, Func<float, float, float> low)
    {
        var r = Begun("goods on a mat", seed, out var g);
        GiantGrowth.Woven(g, (u, v) => new Vector3(-1.05f + 2.1f * u, low(-1.05f + 2.1f * u, -0.7f + 1.4f * v) + 0.045f, -0.7f + 1.4f * v), 12, 8, 0.012f, CityLooks.DriedWeed, seed % 2 == 0 ? CityLooks.DulseWeave : CityLooks.OldWeed);
        for (int k = 0; k < 3; k++)
        {
            float x = -0.68f + 0.68f * k;
            if ((seed + k) % 3 == 0) GiantLandingYards.Stack(g, new Vector3(x, low(x, 0.1f) + 0.05f, 0.1f), 4, seed + k, 0.44f);
            else if ((seed + k) % 3 == 1) GiantLandingYards.Basket(g, new Vector3(x, low(x, 0f) + 0.05f, 0f), 0.24f, seed + k, GiantGrowth.Pearl);
            else GiantLandingYards.Coil(g, new Vector3(x, low(x, 0f) + 0.05f, 0f), 0.24f, CityLooks.Dulse);
        }
        return r;
    }
}
