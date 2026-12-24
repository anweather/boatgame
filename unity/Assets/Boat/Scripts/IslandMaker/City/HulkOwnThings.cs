using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static HulkThings;
using static HulkWorkbench;

// The one thing each home of the hulk landing is known by and keeps: a shark's jaw, a slate of every berth, a red oar, a quilt of every ship's sail; a method each.
public static class HulkOwnThings
{
    public static HulkThing Cradle(string cover) => new("a cradle made of a boat", 1.1f, 0.62f, 0.7f, c =>
    {
        for (int hand = -1; hand <= 1; hand += 2)
            c.g.Leaf(8, 3, (i, j) =>
            {
                float u = i / 8f, w = 0.27f * Mathf.Pow(Mathf.Sin(Mathf.PI * Mathf.Clamp(u, 0.02f, 0.98f)), 0.6f), t = j / 3f;
                return V(-0.52f + 1.04f * u, 0.24f + 0.3f * t + 0.1f * Mathf.Abs(2f * u - 1f), 0.31f + hand * w * Mathf.Sqrt(t));
            }, hand < 0 ? Red : Bleached, OldPlank);
        c.g.Tube(new[] { V(-0.4f, 0.4f, 0.31f), V(0f, 0.46f, 0.31f), V(0.4f, 0.4f, 0.31f) }, _ => 0.15f, 7, (_, _) => cover);
        foreach (float x in new[] { -0.36f, 0.36f }) c.g.Tube(Enumerable.Range(0, 7).Select(k => V(x, 0.03f + 0.2f * Mathf.Pow((k - 3) / 3f, 2f), 0.31f + 0.1f * (k - 3))).ToArray(), _ => 0.025f, 5, (_, _) => OldPlank);
    });

    static void Shelf(HulkCraft c, float y = 0.9f)
    {
        c.Box(Brown, V(0f, y, 0.2f), V(0.84f, 0.05f, 0.4f));
        foreach (float x in new[] { -0.34f, 0.34f }) c.Box(OldTar, V(x, y * 0.5f, 0.2f), V(0.06f, y, 0.3f));
        c.Spar(Fresh, V(-0.42f, y + 0.07f, 0.39f), V(0.42f, y + 0.07f, 0.39f), 0.02f, 4);
    }

    static void Board(HulkCraft c, string look) => c.Box(look, V(0f, 1.25f, 0.03f), V(0.8f, 0.6f, 0.04f));

    public static HulkThing Own(HulkHousehold who) => new(who.own, 0.92f, 0.52f, 1.6f, c =>
    {
        var g = c.g;
        string own = who.own;
        switch (own)
        {
            case "a shark's jaw":
                Board(c, Brown);
                foreach (float s in new[] { -1f, 1f }) g.Tube(Enumerable.Range(0, 11).Select(k => V(0.34f * Mathf.Cos(Mathf.PI * k / 10f), 1.25f + s * 0.24f * Mathf.Sin(Mathf.PI * k / 10f), 0.1f)).ToArray(), _ => 0.03f, 6, (_, _) => Bleached);
                for (int k = 1; k < 10; k++) foreach (float s in new[] { -1f, 1f }) c.Box(Linen, V(0.3f * Mathf.Cos(Mathf.PI * k / 10f), 1.25f + s * 0.18f * Mathf.Sin(Mathf.PI * k / 10f), 0.12f), V(0.035f, 0.07f, 0.02f), Quaternion.Euler(0f, 0f, 45f));
                break;
            case "a slate of every berth":
                Board(c, CityLooks.Slate);
                for (int k = 0; k < 18; k++) c.Box(k % 7 == 3 ? Red : Bleached, V(-0.3f + 0.12f * (k % 6), 1.42f - 0.16f * (k / 6), 0.055f), V(0.05f, 0.11f, 0.01f));
                break;
            case "a lamp kept for a drowned ship":
                LampForADrownedShip(c);
                break;
            case "a steering oar with notches for his children":
            case "a red oar":
            case "five little oars":
                OarsKept(c, own);
                break;
            case "a quilt of every ship's sail":
                g.Leaf(6, 6, (i, j) => V(-0.42f + 0.14f * i, 1.8f - 0.2f * j, 0.06f + 0.02f * Mathf.Sin(2f * i + j)), CityLooks.OldSail);
                for (int k = 0; k < 24; k++) c.Box(new[] { CityLooks.TanSail, Linen, CityLooks.Woad, RigShapes.Sail, CityLooks.Madder, CityLooks.OldSail }[(k * 5 + k / 4) % 6], V(-0.32f + 0.21f * (k % 4), 1.7f - 0.19f * (k / 4), 0.09f), V(0.19f, 0.17f, 0.012f));
                break;
            case "a chart of wrecks":
                HulkWorkbench.Chart(c, V(0f, 1.3f, 0.03f), V(0.86f, 0.7f, 0.02f), Quaternion.identity);
                for (int k = 0; k < 11; k++) foreach (float a in new[] { 45f, -45f }) c.Box(k == 6 ? Red : OldTar, V(-0.34f + 0.68f * c.U(k, 9471), 1.04f + 0.5f * c.U(k, 9472), 0.05f), V(0.07f, 0.014f, 0.008f), Quaternion.Euler(0f, 0f, a));
                break;
            case "a row of brass sounding leads":
                SoundingLeads(c, g);
                break;
            case "a figurehead with no face yet":
                HulkLandingKit.Figurehead(g, V(0f, 1.28f, 0.12f), Vector3.forward, 0.62f, 23, Bleached, Fresh);
                c.Box(OldTar, V(0f, 0.14f, 0.24f), V(0.6f, 0.28f, 0.4f));
                break;
            case "a board of forty knots":
            case "a rope with every knot of a year":
                FortyKnots(c, g);
                break;
            case "a cradle made of a boat":
                Cradle(who.cover).draw(c);
                break;
            case "a cask bed":
                RigShapes.Cask(g, V(0f, 0.3f, 0.26f), 0.7f, 0.26f, true, 0f, Fresh);
                foreach (float x in new[] { -0.2f, 0.2f }) c.Box(OldTar, V(x, 0.14f, 0.26f), V(0.08f, 0.28f, 0.4f));
                break;
            case "a cracked ship's bell":
                CrackedShipsBell(c, g);
                break;
            case "a compass in a box":
                CompassBox(c, g);
                break;
            case "a mermaid off a prow":
                HulkLandingKit.Figurehead(g, V(0f, 1.35f, 0.14f), Vector3.forward, 0.66f, 2, CityLooks.Woad, Bleached);
                c.Rope(V(-0.4f, 1.5f, 0.01f), V(0.4f, 1.5f, 0.01f), 0.02f, 0.03f);
                break;
            case "a tackle that lifts the bed":
                TackleOverTheBed(c, g);
                break;
            case "a rope he made at ten years old":
                g.Tube(Enumerable.Range(0, 60).Select(k => V((0.1f + 0.0045f * k) * Mathf.Cos(0.42f * k), 1.3f + (0.1f + 0.0045f * k) * Mathf.Sin(0.42f * k), 0.06f)).ToArray(), _ => 0.018f, 5, (_, j) => j % 4 == 0 ? CityLooks.OldRope : Rope);
                c.Box(Bleached, V(0f, 0.84f, 0.04f), V(0.3f, 0.09f, 0.02f));
                break;
            case "a parrot's perch":
                ParrotsPerch(c, g);
                break;
            case "scales for silver":
                SilverScales(c);
                break;
            case "a wheel off his last ship":
                HulkLandingTown.HelmWheel(g, V(0f, 1.22f, 0.16f), Vector3.back, 0.36f);
                break;
            case "a pot you could bathe in":
                g.Tube(new[] { V(0f, 0.12f, 0.27f), V(0f, 0.2f, 0.27f), V(0f, 0.5f, 0.27f), V(0f, 0.7f, 0.27f), V(0f, 0.74f, 0.27f) }, t => 0.18f + 0.09f * Mathf.Sin(Mathf.PI * 0.55f * t * 1.4f), 14, (_, _) => Iron);
                for (int k = 0; k < 3; k++) c.Spar(Iron, V(0.2f * Mathf.Cos(2.1f * k), 0f, 0.27f + 0.2f * Mathf.Sin(2.1f * k)), V(0.14f * Mathf.Cos(2.1f * k), 0.2f, 0.27f + 0.14f * Mathf.Sin(2.1f * k)), 0.05f, 5);
                c.Spar(Fresh, V(0.05f, 0.5f, 0.27f), V(0.3f, 1.3f, 0.1f), 0.04f);
                break;
            case "a lantern shaped like a fish":
                FishLantern(c, g);
                break;
            case "his father's mallet":
                Shelf(c, 0.9f);
                g.Tube(new[] { V(-0.24f, 1.03f, 0.2f), V(0.24f, 1.03f, 0.2f) }, _ => 0.09f, 10, (i, _) => i % 5 == 0 ? Iron : Brown);
                c.Spar(Fresh, V(0f, 1.03f, 0.2f), V(0f, 1.5f, 0.08f), 0.04f);
                break;
            case "a race pennant":
                g.Leaf(6, 2, (i, j) => V(-0.42f + 0.14f * i, 1.6f - 0.2f * j * (1f - 0.12f * i) - 0.02f * i, 0.06f + 0.02f * Mathf.Sin(2f * i)), Red);
                c.Box(Gilt, V(-0.2f, 1.44f, 0.09f), V(0.1f, 0.1f, 0.01f), Quaternion.Euler(0f, 0f, 45f));
                break;
            case "a ship's log, kept every day":
                ShipsLog(c);
                break;
            case "a jar with an old eel":
                EelInAJar(c, g);
                break;
            case "two of everything":
                TwoEverything(c, g);
                break;
            case "a doll from a wreck":
                Shelf(c, 0.66f);
                g.Tube(new[] { V(0f, 0.69f, 0.2f), V(0f, 0.86f, 0.2f), V(0f, 1f, 0.18f) }, t => 0.13f - 0.08f * t, 8, (_, _) => CityLooks.Madder);
                g.Tube(new[] { V(0f, 0.98f, 0.18f), V(0f, 1.05f, 0.18f), V(0f, 1.13f, 0.18f) }, t => 0.035f + 0.03f * Mathf.Sin(Mathf.PI * t), 8, (_, _) => Bleached);
                break;
            case "a chair by the pump":
            case "a chair of white driftwood":
                ChairFromAPump(who, c, own);
                break;
            case "a mountain of oakum":
                RigShapes.NetHeap(g, V(0f, 0f, 0.26f), 0.42f, 0.25f, 1f, 5, CityLooks.Stockfish);
                break;
            case "a crab's claw as long as an arm":
                Board(c, OldTar);
                g.Tube(new[] { V(-0.32f, 1.12f, 0.1f), V(-0.1f, 1.18f, 0.12f), V(0.12f, 1.36f, 0.12f), V(0.3f, 1.4f, 0.1f), V(0.38f, 1.32f, 0.1f) }, t => 0.05f + 0.07f * Mathf.Sin(Mathf.PI * Mathf.Min(1f, t * 1.15f)), 8, (_, _) => CityLooks.Madder);
                g.Tube(new[] { V(0.1f, 1.24f, 0.12f), V(0.26f, 1.22f, 0.12f), V(0.36f, 1.27f, 0.1f) }, t => 0.045f - 0.035f * t, 7, (_, _) => Bleached);
                break;
            case "a brass pump that has never leaked":
                BrassPump(c, g);
                break;
            case "a curtain of shells":
                ShellCurtain(c, g);
                break;
            case "an axe for the lashings":
                Board(c, Red);
                c.Spar(Fresh, V(-0.26f, 1.1f, 0.09f), V(0.2f, 1.36f, 0.09f), 0.045f);
                c.Box(Iron, V(0.24f, 1.34f, 0.09f), V(0.18f, 0.26f, 0.03f), Quaternion.Euler(0f, 0f, 30f));
                break;
            case "a chess set of bolts":
                Shelf(c, 0.62f);
                for (int k = 0; k < 16; k++) c.Box(k % 2 == k / 4 % 2 ? Bleached : OldTar, V(-0.15f + 0.1f * (k % 4), 0.65f, 0.05f + 0.1f * (k / 4)), V(0.1f, 0.02f, 0.1f));
                for (int k = 0; k < 7; k++) c.Spar(k % 2 == 0 ? Iron : Gilt, V(-0.15f + 0.1f * (k % 4), 0.66f, 0.05f + 0.1f * (k * 3 % 4)), V(-0.15f + 0.1f * (k % 4), 0.76f, 0.05f + 0.1f * (k * 3 % 4)), 0.04f, 6);
                break;
            default:
                throw new ArgumentException($"{who.home} has {own}, which nobody has drawn");
        }
    });

    static void LampForADrownedShip(HulkCraft c)
    {
        Shelf(c);
        c.Lamp(V(0f, 1.42f, 0.2f), 0f, 0.18f);
        c.Box(Tar, V(0f, 0.96f, 0.2f), V(0.5f, 0.08f, 0.26f));
        c.Box(Bleached, V(0f, 0.97f, 0.335f), V(0.36f, 0.03f, 0.01f));
    }

    static void OarsKept(HulkCraft c, string own)
    {
        int many = own.StartsWith("five") ? 5 : 1;
        for (int k = 0; k < many; k++)
        {
            float x = many == 1 ? 0f : -0.36f + 0.18f * k, high = many == 1 ? 1.95f : 0.85f + 0.2f * k;
            Oar(c, V(x, 0.02f, 0.3f), V(x, high, 0.05f), many == 1 ? Fresh : Plank, own.StartsWith("a red") || k % 2 == 1 ? Red : Bleached);
            if (own.Contains("notches")) for (int j = 0; j < 7; j++) c.Box(OldTar, V(x, 0.75f + 0.11f * j, 0.215f - 0.014f * j), V(0.06f, 0.012f, 0.02f));
        }
    }

    static void SoundingLeads(HulkCraft c, Grown g)
    {
        c.Box(OldTar, V(0f, 1.6f, 0.03f), V(0.86f, 0.09f, 0.05f));
        for (int k = 0; k < 6; k++)
        {
            var hook = V(-0.36f + 0.145f * k, 1.58f, 0.08f);
            float drop = 0.2f + 0.08f * k;
            c.Rope(hook, hook - Vector3.up * drop, 0f, 0.014f);
            g.Tube(new[] { hook - Vector3.up * drop, hook - Vector3.up * (drop + 0.05f), hook - Vector3.up * (drop + 0.24f) }, t => 0.018f + 0.022f * t, 8, (_, _) => Gilt);
        }
    }

    static void FortyKnots(HulkCraft c, Grown g)
    {
        for (int row = 0; row < 4; row++)
        {
            c.Rope(V(-0.42f, 1.72f - 0.24f * row, 0.05f), V(0.42f, 1.72f - 0.24f * row, 0.05f), 0.04f, 0.024f);
            for (int k = 0; k < 8; k++) RigShapes.Fender(g, V(-0.35f + 0.1f * k, 1.7f - 0.24f * row, 0.055f), Vector3.right, 0.02f, 0.018f + 0.004f * (k % 3), k);
        }
    }

    static void CrackedShipsBell(HulkCraft c, Grown g)
    {
        Shelf(c, 0.7f);
        g.Handled(HandWords.Bell, () =>
        {
            g.Tube(new[] { V(0f, 0.73f, 0.2f), V(0f, 0.78f, 0.2f), V(0f, 1.02f, 0.2f), V(0f, 1.18f, 0.2f), V(0f, 1.2f, 0.2f) }, t => 0.2f - 0.1f * t, 14, (_, _) => Gilt);
            g.Tube(new[] { V(0.02f, 0.74f, 0.405f), V(-0.02f, 0.84f, 0.385f), V(0.02f, 0.96f, 0.345f) }, _ => 0.008f, 4, (_, _) => OldTar);
        });
    }

    static void CompassBox(HulkCraft c, Grown g)
    {
        Shelf(c, 0.8f);
        c.Box(Brown, V(0f, 0.9f, 0.2f), V(0.36f, 0.16f, 0.32f));
        g.Tube(new[] { V(0f, 0.98f, 0.2f), V(0f, 1.01f, 0.2f) }, _ => 0.13f, 14, (_, j) => Gilt);
        c.Box(Linen, V(0f, 1.013f, 0.2f), V(0.15f, 0.006f, 0.15f), Yaw(45f));
        c.Box(Red, V(0f, 1.02f, 0.2f), V(0.02f, 0.006f, 0.2f), Yaw(30f));
        c.Box(Brown, V(0f, 1.12f, 0.06f), V(0.36f, 0.3f, 0.03f), Quaternion.Euler(-14f, 0f, 0f));
    }

    static void TackleOverTheBed(HulkCraft c, Grown g)
    {
        foreach (float x in new[] { -0.2f, 0.2f })
        {
            Block(c, V(x, 1.75f, 0.2f), 0.24f);
            Block(c, V(x, 0.95f, 0.2f), 0.24f, Plank);
            foreach (float d in new[] { -0.05f, 0f, 0.05f }) c.Rope(V(x + d, 1.68f, 0.2f), V(x + d, 1.02f, 0.2f), 0f, 0.018f);
        }
        c.Spar(OldPlank, V(-0.4f, 0.8f, 0.2f), V(0.4f, 0.8f, 0.2f), 0.06f);
        RigShapes.Coil(g, V(0f, 0f, 0.26f), 0.2f, 3, 0.035f);
    }

    static void ParrotsPerch(HulkCraft c, Grown g)
    {
        c.Spar(OldPlank, V(0f, 0f, 0.26f), V(0f, 1.4f, 0.26f), 0.06f);
        c.Spar(Fresh, V(-0.3f, 1.36f, 0.26f), V(0.3f, 1.36f, 0.26f), 0.04f);
        g.Tube(new[] { V(0.1f, 1.18f, 0.24f), V(0.1f, 1.36f, 0.26f), V(0.1f, 1.5f, 0.27f), V(0.1f, 1.6f, 0.3f), V(0.1f, 1.64f, 0.34f) }, t => t < 0.2f ? 0.02f : 0.075f - 0.05f * Mathf.Abs(t - 0.5f), 8, (_, j) => j > 2 ? CityLooks.Gilding : Red);
        c.Bowl(V(-0.24f, 1.38f, 0.26f), 0.05f, Iron);
        c.Box(CityLooks.Smoked, V(0f, 0.02f, 0.26f), V(0.5f, 0.04f, 0.4f));
    }

    static void SilverScales(HulkCraft c)
    {
        Shelf(c, 0.86f);
        c.Spar(Gilt, V(0f, 0.88f, 0.2f), V(0f, 1.36f, 0.2f), 0.03f);
        c.Spar(Gilt, V(-0.28f, 1.3f, 0.2f), V(0.28f, 1.36f, 0.2f), 0.022f, 5);
        foreach (var (x, y) in new[] { (-0.28f, 1.3f), (0.28f, 1.36f) })
        {
            c.Rope(V(x, y, 0.2f), V(x, y - 0.26f, 0.2f), 0f, 0.008f);
            c.Bowl(V(x, y - 0.32f, 0.2f), 0.1f, Gilt, CityLooks.Dulled);
        }
    }

    static void FishLantern(HulkCraft c, Grown g)
    {
        g.Tube(new[] { V(-0.36f, 1.5f, 0.22f), V(-0.2f, 1.5f, 0.22f), V(0.05f, 1.5f, 0.22f), V(0.24f, 1.5f, 0.22f), V(0.34f, 1.5f, 0.22f) }, t => 0.03f + 0.12f * Mathf.Sin(Mathf.PI * Mathf.Min(1f, t * 1.05f)), 9, (_, _) => RigShapes.Lamp, (a, _) => 1f + 0.35f * Mathf.Abs(Mathf.Sin(a)));
        g.Leaf(1, 2, (i, j) => V(-0.34f - 0.16f * i, 1.4f + 0.1f * j, 0.22f), Red);
        foreach (float x in new[] { -0.15f, 0.2f }) c.Rope(V(x, 1.6f, 0.22f), V(x * 0.5f, c.Ceiling, 0.1f), 0f, 0.014f);
        c.lit.small.Add((c.Out(V(0f, 1.5f, 0.34f)), 0.3f, RigShapes.Lamp));
    }

    static void ShipsLog(HulkCraft c)
    {
        Shelf(c, 0.94f);
        for (int k = 0; k < 9; k++) c.Box(k % 3 == 0 ? CityLooks.Madder : k % 3 == 1 ? Brown : OldTar, V(-0.34f + 0.085f * k, 1.08f, 0.16f), V(0.07f, 0.25f, 0.2f));
        c.Box(Brown, V(0f, 1.5f, 0.03f), V(0.44f, 0.34f, 0.03f));
        HulkDailyWork.Ship(c, V(0f, 1.42f, 0.05f), 0.3f);
    }

    static void EelInAJar(HulkCraft c, Grown g)
    {
        Shelf(c, 0.8f);
        g.Tube(new[] { V(0f, 0.83f, 0.2f), V(0f, 1.28f, 0.2f) }, _ => 0.15f, 12, (_, _) => CityLooks.Slate);
        g.Tube(Enumerable.Range(0, 16).Select(k => V(0.157f * Mathf.Cos(0.8f * k), 0.87f + 0.024f * k, 0.2f + 0.157f * Mathf.Sin(0.8f * k))).ToArray(), t => 0.026f - 0.016f * t, 6, (_, _) => Weed);
        c.Box(Brown, V(0f, 1.3f, 0.2f), V(0.26f, 0.05f, 0.26f), Yaw(20f));
    }

    static void TwoEverything(HulkCraft c, Grown g)
    {
        Shelf(c, 0.8f);
        foreach (float x in new[] { -0.2f, 0.2f })
        {
            c.Pot(V(x - 0.08f, 0.83f, 0.16f), 0.2f, Cob);
            c.Bowl(V(x + 0.1f, 0.83f, 0.26f), 0.07f, OldPlank);
            g.Tube(new[] { V(x, 1.42f, 0.1f), V(x, 1.52f, 0.1f), V(x, 1.6f, 0.1f) }, t => 0.14f - 0.09f * t, 9, (_, _) => CityLooks.TanSail);
        }
    }

    static void ChairFromAPump(HulkHousehold who, HulkCraft c, string own)
    {
        string wood = own.Contains("white") ? Bleached : OldPlank;
        c.Box(wood, V(0f, 0.44f, 0.27f), V(0.5f, 0.05f, 0.46f));
        foreach (float x in new[] { -0.21f, 0.21f })
        {
            c.Spar(wood, V(x, 0f, 0.46f), V(x, 0.66f, 0.46f), 0.055f, 5);
            c.Spar(wood, V(x, 0f, 0.07f), V(x * 1.1f, 1.18f, 0.02f), 0.055f, 5);
            c.Spar(wood, V(x, 0.66f, 0.48f), V(x * 1.05f, 0.7f, 0.05f), 0.05f, 5);
        }
        for (int k = 0; k < 4; k++) c.Spar(wood, V(-0.13f + 0.087f * k, 0.5f, 0.06f), V(-0.13f + 0.087f * k, 1.1f, 0.04f), 0.035f, 5);
        c.Box(who.cover, V(0f, 0.49f, 0.28f), V(0.42f, 0.06f, 0.38f));
        c.Seat(V(0f, 0.52f, 0.28f));
    }

    static void BrassPump(HulkCraft c, Grown g)
    {
        Shelf(c, 0.5f);
        g.Tube(new[] { V(0f, 0.53f, 0.2f), V(0f, 1.1f, 0.2f) }, _ => 0.1f, 11, (_, _) => Gilt);
        g.Tube(new[] { V(0f, 0.9f, 0.28f), V(0f, 0.92f, 0.42f), V(0f, 0.82f, 0.48f) }, _ => 0.035f, 7, (_, _) => Gilt);
        c.Spar(Fresh, V(0f, 1.16f, 0.2f), V(0.36f, 1.42f, 0.2f), 0.04f);
    }

    static void ShellCurtain(HulkCraft c, Grown g)
    {
        c.Spar(OldPlank, V(-0.42f, 1.72f, 0.08f), V(0.42f, 1.72f, 0.08f), 0.04f);
        g.Handled(HandWords.ShellString, () =>
        {
            for (int k = 0; k < 9; k++)
            {
                float x = -0.38f + 0.095f * k, long_ = 0.7f + 0.3f * c.U(k, 9473);
                c.Rope(V(x, 1.72f, 0.08f), V(x, 1.72f - long_, 0.08f), 0f, 0.008f);
                for (int j = 0; j < 8; j++) c.Box((j + k) % 3 == 0 ? CityLooks.Woad : (j + k) % 3 == 1 ? Bleached : Linen, V(x, 1.66f - long_ * j / 8f, 0.085f), V(0.05f, 0.055f, 0.025f), Yaw(30f * j));
            }
        });
    }
}
