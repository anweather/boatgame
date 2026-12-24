using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static HulkThings;
using static HulkWorkbench;

// The hulk landing's work that keeps the city going: cooking, ale, the pots for eels and crabs, rags, the ledger, the ferry, the captain's table, the pump, oakum, the fire watch.
public static class HulkDailyWork
{
    public static void CookingWork(HulkCraft c, Grown g)
    {
        Bench(c, 1.74f);
        for (int k = 0; k < 4; k++) c.Bowl(V(-0.68f + 0.27f * k, 0.84f, 0.42f), 0.11f, k % 2 == 0 ? Cob : Smoked, k == 1 ? Weed : k == 2 ? CityLooks.Leafage : CityLooks.Stockfish);
        c.Box(Fresh, V(0.52f, 0.86f, 0.36f), V(0.5f, 0.03f, 0.36f));
        for (int k = 0; k < 3; k++) g.Tube(new[] { V(0.34f, 0.9f, 0.26f + 0.1f * k), V(0.5f, 0.91f, 0.27f + 0.1f * k), V(0.7f, 0.9f, 0.26f + 0.1f * k) }, t => 0.045f * Mathf.Sin(Mathf.PI * (0.1f + 0.75f * t)) + 0.008f, 6, (_, _) => CityLooks.Stockfish);
        c.Spar(OldTar, V(-0.84f, 1.78f, 0.12f), V(0.84f, 1.78f, 0.12f), 0.04f);
        for (int k = 0; k < 9; k++)
        {
            var hook = V(-0.76f + 0.19f * k, 1.76f, 0.12f);
            if (k % 3 == 0) for (int j = 0; j < 4; j++) c.Box(CityLooks.Cob, hook - Vector3.up * (0.08f + 0.075f * j) + V(0.03f * (j % 2 * 2 - 1), 0f, 0f), V(0.06f, 0.06f, 0.06f), Yaw(40f * j));
            else if (k % 3 == 1) g.Tube(new[] { hook - Vector3.up * 0.04f, hook - Vector3.up * 0.2f, hook - Vector3.up * 0.42f }, t => 0.012f + 0.045f * Mathf.Sin(Mathf.PI * t), 6, (_, _) => CityLooks.Stockfish);
            else g.Tube(new[] { hook - Vector3.up * 0.05f, hook - Vector3.up * 0.3f }, t => 0.02f + 0.05f * t, 6, (_, _) => CityLooks.Leafage);
        }
        RigShapes.Cask(g, V(-0.5f, 0.225f, 0.32f), 0.42f, 0.17f, false, 0f, Brown, CityLooks.Stockfish);
        c.Pot(V(0f, 0.225f, 0.32f), 0.38f, Cob);
    }

    public static void LedgerWork(HulkCraft c, Grown g)
    {
        Bench(c, 1.5f, Brown);
        c.Box(Linen, V(-0.13f, 0.87f, 0.4f), V(0.24f, 0.03f, 0.32f), Quaternion.Euler(0f, 0f, 4f));
        c.Box(Linen, V(0.12f, 0.87f, 0.4f), V(0.24f, 0.03f, 0.32f), Quaternion.Euler(0f, 0f, -4f));
        for (int k = 0; k < 5; k++) foreach (float x in new[] { -0.13f, 0.12f }) c.Box(OldTar, V(x, 0.895f, 0.3f + 0.05f * k), V(0.16f, 0.002f, 0.008f));
        c.Spar(Bleached, V(0.4f, 0.86f, 0.36f), V(0.48f, 1.08f, 0.32f), 0.014f, 4);
        g.Tube(new[] { V(0.4f, 0.84f, 0.36f), V(0.4f, 0.92f, 0.36f) }, _ => 0.04f, 7, (_, _) => OldTar);
        for (int row = 0; row < 2; row++)
        {
            c.Box(OldPlank, V(0f, 1.24f + 0.34f * row, 0.12f), V(1.4f, 0.03f, 0.22f));
            c.Spar(Fresh, V(-0.7f, 1.32f + 0.34f * row, 0.22f), V(0.7f, 1.32f + 0.34f * row, 0.22f), 0.018f, 4);
            for (int k = 0; k < 13; k++) if (c.U(k + 20 * row, 9458) > 0.12f) c.Box(new[] { Brown, CityLooks.Madder, OldTar, CityLooks.Woad, OldPlank }[(int)(4.99f * c.U(k + 20 * row, 9459))], V(-0.62f + 0.1f * k, 1.37f + 0.34f * row, 0.12f), V(0.07f, 0.2f + 0.05f * c.U(k, 9460), 0.17f));
        }
        c.Lamp(V(-0.5f, 1.2f, 0.3f), 0.05f, 0.09f);
    }

    public static void FerryWork(HulkCraft c, Grown g)
    {
        for (int k = 0; k < 3; k++) Oar(c, V(-0.76f + 0.16f * k, 0.03f, 0.5f), V(-0.72f + 0.16f * k, 1.95f, 0.06f), Plank, k == 1 ? Red : Bleached);
        RigShapes.Coil(g, V(0f, 0f, 0.36f), 0.27f, 5, 0.05f);
        for (int k = 0; k < 3; k++) c.Box(k == 1 ? CityLooks.Madder : CityLooks.Stockfish, V(0.55f, 0.08f + 0.15f * k, 0.34f), V(0.5f, 0.14f, 0.42f), Yaw(5f * (k - 1)));
        c.Box(OldTar, V(0.5f, 1.55f, 0.03f), V(0.7f, 0.42f, 0.04f));
        for (int k = 0; k < 6; k++) c.Box(Bleached, V(0.26f + 0.1f * k, 1.6f - 0.1f * (k % 3), 0.055f), V(0.05f, 0.05f, 0.01f));
        for (int k = 0; k < 2; k++) c.Rope(V(0.3f + 0.36f * k, 1.2f, 0.05f), V(0.44f + 0.36f * k, 1.2f, 0.05f), 0.2f, 0.03f);
    }

    public static void CaptainWork(HulkCraft c)
    {
        Bench(c, 1.6f, Brown);
        Ship(c, V(-0.1f, 0.96f, 0.32f), 0.9f);
        foreach (float x in new[] { -0.36f, 0.16f }) c.Box(OldTar, V(x, 0.88f, 0.32f), V(0.04f, 0.1f, 0.16f));
        c.Spar(Gilt, V(0.5f, 0.88f, 0.26f), V(0.78f, 0.88f, 0.44f), 0.06f, 8);
        HulkWorkbench.Chart(c, V(0f, 1.62f, 0.03f), V(1f, 0.44f, 0.015f), Quaternion.identity);
    }

    public static void AleWork(HulkCraft c, Grown g)
    {
        for (int k = 0; k < 3; k++) RigShapes.Cask(g, V(-0.58f + 0.58f * k, 0.32f, 0.36f), 0.56f, 0.27f, true, 90f, k == 1 ? Plank : Brown);
        foreach (float z in new[] { 0.14f, 0.56f }) c.Box(OldTar, V(0f, 0.16f, z), V(1.72f, 0.3f, 0.1f));
        for (int k = 0; k < 2; k++) RigShapes.Cask(g, V(-0.29f + 0.58f * k, 0.8f, 0.36f), 0.52f, 0.25f, true, 90f, k == 1 ? Brown : OldPlank);
        for (int k = 0; k < 3; k++)
        {
            c.Spar(Gilt, V(-0.58f + 0.58f * k, 0.46f, 0.64f), V(-0.58f + 0.58f * k, 0.44f, 0.74f), 0.03f, 5);
            c.Pot(V(-0.58f + 0.58f * k, 0f, 0.7f), 0.2f, Smoked);
        }
        c.Box(OldPlank, V(0f, 1.52f, 0.1f), V(1.6f, 0.03f, 0.18f));
        for (int k = 0; k < 9; k++) g.Tube(new[] { V(-0.7f + 0.175f * k, 1.54f, 0.1f), V(-0.7f + 0.175f * k, 1.67f, 0.1f) }, _ => 0.05f, 7, (_, _) => k % 3 == 0 ? Iron : k % 3 == 1 ? OldPlank : Cob);
    }

    public static void EelsWork(HulkCraft c, HulkTrade trade, Grown g)
    {
        for (int k = 0; k < 3; k++) HulkLandingWorks.Pot(g, V(-0.55f + 0.55f * k, 0f, 0.4f), 0.85f, 20f * k);
        for (int k = 0; k < 2; k++) HulkLandingWorks.Pot(g, V(-0.28f + 0.55f * k, 0.36f, 0.38f), 0.85f, 35f * k);
        c.Spar(OldTar, V(-0.84f, 1.66f, 0.12f), V(0.84f, 1.66f, 0.12f), 0.04f);
        for (int k = 0; k < 10; k++)
        {
            var hook = V(-0.76f + 0.168f * k, 1.64f, 0.12f);
            if (trade == HulkTrade.Eels) g.Tube(new[] { hook, hook - V(0.02f, 0.2f, 0f), hook - V(-0.02f, 0.42f, 0f), hook - V(0.01f, 0.62f, 0f) }, t => 0.028f - 0.018f * t, 6, (_, _) => k % 2 == 0 ? Weed : OldTar);
            else if (trade == HulkTrade.Mussels) for (int j = 0; j < 5; j++) c.Box(j % 2 == 0 ? CityLooks.Woad : OldTar, hook - Vector3.up * (0.08f + 0.1f * j), V(0.05f, 0.08f, 0.03f), Yaw(40f * j + 20f * k));
            else c.Box(k % 2 == 0 ? CityLooks.Madder : Brown, hook - Vector3.up * 0.14f, V(0.12f, 0.09f, 0.06f), Quaternion.Euler(0f, 0f, 14f * (k % 3 - 1)));
        }
        RigShapes.Cask(g, V(0.66f, 0.36f, 0.3f), 0.36f, 0.17f, false, 0f, OldPlank, Weed);
    }

    public static void RagsWork(HulkCraft c, Grown g)
    {
        for (int k = 0; k < 4; k++)
        {
            string look = new[] { CityLooks.Madder, CityLooks.Woad, Linen, CityLooks.TanSail }[k];
            var at = V(-0.6f + 0.4f * k, 0f, 0.38f);
            RigShapes.Cask(g, at, 0.42f, 0.18f, false, 0f, k % 2 == 0 ? OldPlank : Brown);
            g.Tube(new[] { at + Vector3.up * 0.38f, at + Vector3.up * 0.48f, at + Vector3.up * 0.6f }, t => 0.19f - 0.13f * t, 7, (_, _) => look, (a, t) => 1f + 0.25f * Mathf.Sin(3f * a + 5f * t + k));
        }
        c.Rope(V(-0.84f, 1.62f, 0.1f), V(0.84f, 1.66f, 0.1f), 0.06f, 0.02f);
        for (int k = 0; k < 6; k++) c.Hung(new[] { Linen, CityLooks.Madder, CityLooks.Cloth, CityLooks.Woad, CityLooks.TanSail, CityLooks.OldSail }[k], V(-0.76f + 0.26f * k, 1.6f, 0.1f), V(-0.58f + 0.26f * k, 1.6f, 0.1f), 0.4f + 0.3f * c.U(k, 9463), k);
    }

    public static void PumpWork(HulkCraft c, Grown g)
    {
        HulkLandingKit.Pump(g, V(-0.5f, 0f, 0.36f), 90f);
        c.Box(Plank, V(0.42f, 0.6f, 0.28f), V(0.86f, 0.06f, 0.5f));
        foreach (float x in new[] { 0.08f, 0.76f }) c.Box(OldTar, V(x, 0.29f, 0.28f), V(0.07f, 0.58f, 0.44f));
        g.Tube(new[] { V(0.14f, 0.7f, 0.26f), V(0.62f, 0.7f, 0.3f) }, _ => 0.065f, 9, (_, _) => Gilt);
        for (int k = 0; k < 4; k++) g.Tube(new[] { V(0.2f + 0.14f * k, 0.63f, 0.44f), V(0.2f + 0.14f * k, 0.66f, 0.44f) }, _ => 0.05f, 9, (_, _) => k % 2 == 0 ? Brown : OldTar);
        Tools(c, 1.4f, 0.7f, 4);
        RigShapes.Cask(g, V(0.42f, 0f, 0.28f), 0.4f, 0.18f, false, 0f, OldTar, Weed);
    }

    public static void OakumWork(HulkCraft c, Grown g)
    {
        RigShapes.NetHeap(g, V(-0.3f, 0f, 0.36f), 0.56f, 0.32f, 0.86f, c.seed, CityLooks.OldRope);
        RigShapes.NetHeap(g, V(0.55f, 0f, 0.4f), 0.3f, 0.26f, 0.36f, c.seed + 1, CityLooks.Stockfish);
        for (int k = 0; k < 7; k++) c.Rope(V(-0.76f + 0.23f * k, 1.6f, 0.06f), V(-0.72f + 0.23f * k, 1.05f, 0.1f), 0f, 0.05f, k % 2 == 0 ? CityLooks.OldRope : Rope);
        c.Box(OldTar, V(0f, 1.6f, 0.03f), V(1.6f, 0.08f, 0.05f));
    }

    public static void FireWork(HulkCraft c, Grown g)
    {
        for (int k = 0; k < 5; k++)
        {
            float x = -0.7f + 0.2f * k;
            c.Rope(V(x, 1.6f, 0.08f), V(x, 1.36f, 0.1f), 0f, 0.018f);
            g.Tube(new[] { V(x, 1.1f, 0.12f), V(x, 1.34f, 0.12f) }, t => 0.07f + 0.025f * t, 8, (_, _) => k % 2 == 0 ? Red : OldTar);
        }
        c.Box(OldTar, V(-0.3f, 1.62f, 0.03f), V(1f, 0.08f, 0.05f));
        foreach (float x in new[] { 0.42f, 0.68f })
        {
            c.Spar(Fresh, V(x, 0.5f, 0.06f), V(x, 1.5f, 0.06f), 0.04f);
            c.Box(Iron, V(x + 0.07f, 1.42f, 0.06f), V(0.18f, 0.16f, 0.03f));
        }
        RigShapes.Cask(g, V(-0.45f, 0f, 0.36f), 0.7f, 0.27f, false, 0f, Brown, CityLooks.Slate);
        RigShapes.Cask(g, V(0.2f, 0f, 0.36f), 0.5f, 0.24f, false, 0f, OldPlank, CityLooks.EarthFloor);
    }

    public static void Ship(HulkCraft c, Vector3 at, float long_)
    {
        for (int hand = -1; hand <= 1; hand += 2)
            c.g.Leaf(8, 3, (i, j) =>
            {
                float u = i / 8f, w = long_ * 0.13f * Mathf.Pow(Mathf.Sin(Mathf.PI * Mathf.Clamp(u * 0.8f + 0.03f, 0.03f, 0.97f)), 0.7f), t = j / 3f;
                return at + V(long_ * (u - 0.5f), long_ * (0.16f * t + 0.07f * t * Mathf.Pow(2f * u - 1f, 2f)), hand * w * Mathf.Sqrt(t));
            }, OldTar, OldPlank);
        for (int k = 0; k < 3; k++)
        {
            var foot = at + V(long_ * (-0.28f + 0.27f * k), long_ * 0.12f, 0f);
            c.Spar(Fresh, foot, foot + Vector3.up * long_ * (0.5f + 0.1f * (k % 2)), 0.014f, 4);
            for (int j = 0; j < 2; j++) c.g.Leaf(2, 2, (a, b) => foot + V(0.03f * Mathf.Sin(Mathf.PI * b / 2f), long_ * (0.2f + 0.22f * j + 0.09f * b), long_ * (0.1f - 0.02f * j) * (a - 1f)), Linen);
        }
    }
}
