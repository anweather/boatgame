using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What stands in the hulk landing's homes (docs/design/studies/city-from-ground/quarters/hulks/inside/README.md), each a box on the floor and the way it is drawn: bunks built into a ship's side with a board to keep a sleeper in, hammocks, a table hung on four ropes so it stays level when the hull does not, a galley stove on a bed of sand, shelves with a rail to them, a chest lashed to a ring, oilskins on pegs. Nothing stands loose, for the city rides the waves.
public static class HulkThings
{
    const string Plank = RigShapes.Plank, OldPlank = RigShapes.OldPlank, Fresh = RigShapes.Fresh, Tar = RigShapes.Tar, OldTar = RigShapes.OldTar, Brown = RigShapes.Brown, Weed = RigShapes.Weed, Iron = RigShapes.Iron, Red = RigShapes.Red, Bleached = RigShapes.Bleached, Gilt = RigShapes.Gilt;
    const string Linen = CityLooks.Linen, Cob = CityLooks.Cob, Smoked = CityLooks.Smoked, Rope = CityLooks.Rope;

    static Vector3 V(float x, float y, float z) => new(x, y, z);

    static Quaternion Yaw(float d) => Quaternion.Euler(0f, d, 0f);

    static void Posts(HulkCraft c, float wide, float deep, float high)
    {
        foreach (float x in new[] { -wide * 0.5f + 0.05f, wide * 0.5f - 0.05f }) c.Box(OldTar, V(x, high * 0.5f, deep - 0.05f), V(0.1f, high, 0.1f));
    }

    public static HulkThing Bunk(string cover, string pillow, bool two) => new(two ? "a bunk for two" : "a bunk", 2f, two ? 1.24f : 0.86f, 2f, c =>
    {
        float d = two ? 1.24f : 0.86f;
        Posts(c, 2f, d, 2f);
        c.Box(OldPlank, V(0f, 0.24f, d - 0.03f), V(1.9f, 0.44f, 0.05f));
        foreach (float x in new[] { -0.45f, 0.45f })
        {
            c.Box(Plank, V(x, 0.23f, d + 0.005f), V(0.78f, 0.3f, 0.03f));
            c.Rope(V(x - 0.07f, 0.26f, d + 0.03f), V(x + 0.07f, 0.26f, d + 0.03f), 0.035f, 0.02f);
        }
        c.Box(OldPlank, V(0f, 0.46f, d * 0.5f), V(1.96f, 0.05f, d));
        c.Bedding(cover, pillow, -0.94f, 0.94f, 0.04f, d - 0.08f, 0.55f, two ? 2 : 1);
        c.Box(Plank, V(0.18f, 0.6f, d - 0.03f), V(1.5f, 0.22f, 0.045f));
        c.Box(OldTar, V(0f, 1.97f, d - 0.05f), V(2f, 0.08f, 0.1f));
        c.Spar(Fresh, V(-0.95f, 1.86f, d - 0.04f), V(0.95f, 1.86f, d - 0.04f), 0.03f);
        c.Hung(cover, V(-0.9f, 1.86f, d - 0.03f), V(-0.55f, 1.86f, d - 0.03f), 1.15f, 2);
        c.Box(OldPlank, V(0f, 1.28f, 0.1f), V(1.7f, 0.03f, 0.18f));
        c.Box(Plank, V(0f, 1.34f, 0.19f), V(1.7f, 0.05f, 0.02f));
        c.Bowl(V(0.5f, 1.3f, 0.1f), 0.07f, Cob);
        c.Box(Brown, V(0.2f, 1.37f, 0.1f), V(0.05f, 0.15f, 0.13f));
        c.Box(CityLooks.Madder, V(0.13f, 1.36f, 0.1f), V(0.045f, 0.13f, 0.12f));
        c.Seat(V(0f, 0.62f, d * 0.5f), 90f, true, two ? 2 : 1);
    });

    public static HulkThing Stacked(string cover, string second, int high) => new(high > 2 ? "three bunks one over another" : "two bunks one over another", 1.72f, 0.74f, 2.1f, c =>
    {
        Posts(c, 1.72f, 0.74f, 2.1f);
        for (int k = 0; k < high; k++)
        {
            float y = high > 2 ? 0.2f + 0.64f * k : 0.34f + 0.92f * k;
            c.Box(OldPlank, V(0f, y, 0.37f), V(1.66f, 0.05f, 0.72f));
            c.Bedding(k % 2 == 0 ? cover : second, Linen, -0.8f, 0.8f, 0.04f, 0.66f, y + 0.09f, 1);
            c.Box(k % 2 == 0 ? Plank : Fresh, V(0.12f, y + 0.1f, 0.7f), V(1.4f, 0.2f, 0.04f));
            c.Seat(V(0f, y + 0.16f, 0.36f), 90f, true);
        }
        foreach (float x in new[] { 0.5f, 0.78f }) c.Spar(OldPlank, V(x, 0f, 0.77f), V(x, 1.9f, 0.77f), 0.045f, 5);
        for (int k = 0; k < 5; k++) c.Spar(Fresh, V(0.5f, 0.3f + 0.34f * k, 0.77f), V(0.78f, 0.3f + 0.34f * k, 0.77f), 0.035f, 5);
        c.Box(Red, V(-0.55f, high > 2 ? 0.36f : 0.5f, 0.62f), V(0.13f, 0.1f, 0.05f));
    });

    public static HulkThing CaskBed(string cover) => new("a bed in half a cask", 1.95f, 1.2f, 0.9f, c =>
    {
        for (int k = 0; k < 9; k++)
        {
            float a = Mathf.PI * (0.06f + 0.11f * k), y = 0.62f - 0.6f * Mathf.Sin(a), z = 0.6f - 0.62f * Mathf.Cos(a);
            c.Box(k % 3 == 0 ? OldPlank : Plank, V(0f, y, z), V(1.9f, 0.04f, 0.22f), Quaternion.Euler(-a * Mathf.Rad2Deg + 90f, 0f, 0f) * Quaternion.Euler(-90f, 0f, 0f) * Quaternion.Euler(90f, 0f, 0f));
        }
        foreach (float x in new[] { -0.8f, 0f, 0.8f }) c.g.Tube(Enumerable.Range(0, 11).Select(k => V(x, 0.62f - 0.635f * Mathf.Sin(Mathf.PI * k / 10f), 0.6f - 0.64f * Mathf.Cos(Mathf.PI * k / 10f))).ToArray(), _ => 0.022f, 5, (_, _) => Iron, null, false);
        c.Bedding(cover, Linen, -0.9f, 0.9f, 0.1f, 1.1f, 0.46f, 2);
        c.Seat(V(0f, 0.56f, 0.6f), 90f, true, 2);
    });

    public static HulkThing Pallet(string cover, int sleepers) => new(sleepers > 1 ? "a pallet bed shared" : "a pallet bed", 1.84f, sleepers > 2 ? 1.3f : sleepers > 1 ? 1.1f : 0.74f, 0.42f, c =>
    {
        float d = sleepers > 2 ? 1.3f : sleepers > 1 ? 1.1f : 0.74f;
        for (int k = 0; k < 5; k++) c.Box(k % 2 == 0 ? OldPlank : Plank, V(-0.72f + 0.36f * k, 0.12f, d * 0.5f), V(0.3f, 0.05f, d));
        foreach (float z in new[] { 0.08f, d - 0.08f }) c.Box(OldTar, V(0f, 0.05f, z), V(1.8f, 0.1f, 0.1f));
        c.Bedding(cover, CityLooks.OldSail, -0.88f, 0.88f, 0.03f, d - 0.05f, 0.21f, Mathf.Min(3, sleepers));
        c.Box(OldPlank, V(0f, 0.24f, d - 0.015f), V(1.8f, 0.2f, 0.03f));
        c.Seat(V(0f, 0.3f, d * 0.5f), 90f, true, sleepers);
    });

    public static HulkThing LowTable(int people) => new("a hatch cover to eat at", 0.96f, 0.72f, 0.5f, c =>
    {
        c.Box(OldTar, V(0f, 0.3f, 0.34f), V(0.72f, 0.08f, 0.48f));
        for (int k = 0; k < 3; k++) c.Box(k == 1 ? Plank : OldPlank, V(0f, 0.36f, 0.18f + 0.16f * k), V(0.76f, 0.04f, 0.15f));
        foreach (float x in new[] { -0.26f, 0.26f }) RigShapes.Cask(c.g, V(x, 0f, 0.34f), 0.27f, 0.13f, false, 0f, Brown);
        for (int k = 0; k < Mathf.Min(3, people); k++) c.Bowl(V(-0.24f + 0.24f * k, 0.38f, 0.28f + 0.12f * (k % 2)), 0.08f, k % 2 == 0 ? Cob : OldPlank, CityLooks.Stockfish);
    });

    public static HulkThing WindowSeat(string cover) => new("a seat under the windows", 2.2f, 0.52f, 0.5f, c =>
    {
        c.Box(OldPlank, V(0f, 0.2f, 0.26f), V(2.16f, 0.4f, 0.48f));
        c.Box(cover, V(0f, 0.44f, 0.26f), V(2.1f, 0.09f, 0.46f));
        foreach (float x in new[] { -0.8f, 0.75f }) c.Box(x < 0f ? CityLooks.Madder : Linen, V(x, 0.56f, 0.12f), V(0.36f, 0.3f, 0.12f), Quaternion.Euler(-16f, 8f * x, 0f));
        for (int k = 0; k < 4; k++) c.Box(Plank, V(-0.78f + 0.52f * k, 0.2f, 0.505f), V(0.46f, 0.3f, 0.02f));
        foreach (float x in new[] { -0.5f, 0.4f }) c.Seat(V(x, 0.5f, 0.28f));
    });

    public static HulkThing Hammock(string look) => new("a hammock", 2.3f, 0.7f, 1.5f, c =>
    {
        Vector3 a = V(-1.12f, 1.75f, 0.35f), b = V(1.12f, 1.75f, 0.35f);
        c.g.Leaf(12, 5, (i, j) =>
        {
            float u = i / 12f, v = j / 5f - 0.5f, open = Mathf.Sin(Mathf.PI * u);
            return Vector3.Lerp(a, b, u) + c.Down * (0.85f * open + 0.22f * open * (1f - 4f * v * v)) + V(0f, 0f, 0.62f * v * (0.12f + 0.88f * open));
        }, look, CityLooks.OldSail);
        foreach (var (e, s) in new[] { (a, -1f), (b, 1f) })
        {
            c.Rope(e, e + V(0.1f * s, 0.35f, 0f), 0f, 0.03f);
            c.Box(Iron, e + V(0.1f * s, 0.37f, 0f), V(0.05f, 0.08f, 0.05f));
        }
        c.Seat(V(0f, 0.75f, 0.35f), 90f, true);
    });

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

    static void Laid(HulkCraft c, float y, float wide, int people)
    {
        for (int k = 0; k < people; k++)
        {
            float x = (people < 2 ? 0f : -wide * 0.36f + wide * 0.72f * k / (people - 1)), z = k % 2 == 0 ? -0.13f : 0.13f;
            c.Bowl(V(x, y, z), 0.085f, k % 2 == 0 ? Cob : OldPlank, CityLooks.Stockfish);
            c.g.Tube(new[] { V(x + 0.15f, y, z), V(x + 0.15f, y + 0.1f, z) }, _ => 0.034f, 6, (_, _) => k % 3 == 0 ? Iron : OldPlank);
        }
        c.Pot(V(0.05f, y, 0f), 0.2f, Smoked);
        c.g.Tube(new[] { V(-0.2f, y + 0.035f, 0.02f), V(-0.02f, y + 0.045f, 0.05f) }, t => 0.05f + 0.02f * Mathf.Sin(Mathf.PI * t), 7, (_, _) => CityLooks.Stockfish);
    }

    public static HulkThing HungTable(int people, float wide = 1.5f) => new("a table hung on ropes", wide, 1.36f, 0.78f, c =>
    {
        var at = c.g.at;
        c.g.at = c.Out(V(0f, 0f, 0.68f));
        float up = c.Ceiling - 0.1f;
        for (int k = 0; k < 3; k++) c.Box(k == 1 ? OldPlank : Plank, V(0f, 0.72f, -0.2f + 0.2f * k), V(wide, 0.045f, 0.19f));
        foreach (float z in new[] { -0.3f, 0.3f }) c.Box(Brown, V(0f, 0.75f, z), V(wide, 0.07f, 0.03f));
        foreach (float x in new[] { -wide * 0.42f, wide * 0.42f })
            foreach (float z in new[] { -0.26f, 0.26f }) c.Rope(V(x, 0.72f, z), V(x * 0.86f, up, z * 0.5f), 0f, 0.028f);
        Laid(c, 0.75f, wide, people);
        foreach (float z in new[] { -0.55f, 0.55f })
        {
            c.Box(Plank, V(0f, 0.42f, z), V(wide * 0.92f, 0.05f, 0.24f));
            foreach (float x in new[] { -wide * 0.34f, wide * 0.34f }) c.Box(OldTar, V(x, 0.2f, z), V(0.07f, 0.4f, 0.2f));
            for (int k = 0; k < Mathf.Max(1, people / 2); k++) c.Seat(V((k - (people / 2 - 1) * 0.5f) * 0.5f, 0.45f, z), z < 0f ? 0f : 180f);
        }
        c.g.at = at;
    });

    public static HulkThing Stool(string look) => new("a keg to sit on", 0.44f, 0.44f, 0.45f, c =>
    {
        RigShapes.Cask(c.g, V(0f, 0f, 0.22f), 0.42f, 0.19f, false, 0f, look);
        c.Box(CityLooks.Cloth, V(0f, 0.44f, 0.22f), V(0.28f, 0.05f, 0.28f), Yaw(20f));
        c.Seat(V(0f, 0.46f, 0.22f));
    });

    public static HulkThing Stove() => new("a galley stove on a bed of sand", 1.16f, 0.86f, 1.9f, c =>
    {
        c.Box(OldTar, V(0f, 0.06f, 0.42f), V(1.14f, 0.12f, 0.84f));
        c.Box(CityLooks.EarthFloor, V(0f, 0.125f, 0.42f), V(1.04f, 0.03f, 0.74f));
        c.Box(Iron, V(0f, 0.55f, 0.4f), V(0.78f, 0.62f, 0.56f));
        foreach (float x in new[] { -0.32f, 0.32f }) c.Box(Iron, V(x, 0.18f, 0.6f), V(0.07f, 0.16f, 0.07f));
        c.Box(CityLooks.Ember, V(-0.1f, 0.5f, 0.685f), V(0.34f, 0.2f, 0.012f));
        for (int k = 0; k < 4; k++) c.Box(Iron, V(-0.235f + 0.09f * k, 0.5f, 0.697f), V(0.02f, 0.22f, 0.02f));
        c.Box(Iron, V(0f, 0.88f, 0.4f), V(0.92f, 0.05f, 0.68f));
        foreach (float z in new[] { 0.08f, 0.73f }) c.Spar(Gilt, V(-0.46f, 0.98f, z), V(0.46f, 0.98f, z), 0.022f, 5);
        foreach (float x in new[] { -0.46f, 0.46f }) c.Spar(Gilt, V(x, 0.98f, 0.08f), V(x, 0.98f, 0.73f), 0.022f, 5);
        c.g.Tube(new[] { V(-0.18f, 0.91f, 0.44f), V(-0.18f, 0.97f, 0.44f), V(-0.18f, 1.13f, 0.44f), V(-0.18f, 1.16f, 0.44f) }, t => 0.13f + 0.05f * Mathf.Sin(Mathf.PI * 0.8f * t), 10, (_, j) => j == 2 ? OldTar : Smoked);
        c.g.Tube(new[] { V(0.2f, 0.91f, 0.36f), V(0.2f, 1.03f, 0.36f) }, _ => 0.11f, 9, (_, _) => CityLooks.Gilding);
        float up = Mathf.Max(1.95f, c.Ceiling);
        c.g.Tube(new[] { V(0.1f, 0.9f, 0.2f), V(0.1f, up, 0.16f) }, _ => 0.085f, 8, (_, _) => Iron, null, false);
        for (int k = 0; k < 4; k++)
        {
            c.Rope(V(-0.46f + 0.17f * k, 1.62f, 0.05f), V(-0.46f + 0.17f * k, 1.5f, 0.06f), 0f, 0.012f);
            c.g.Tube(new[] { V(-0.46f + 0.17f * k, 1.4f, 0.07f), V(-0.46f + 0.17f * k, 1.41f, 0.1f) }, _ => 0.065f + 0.012f * (k % 2), 9, (_, _) => k % 2 == 0 ? Iron : Gilt);
        }
        for (int k = 0; k < 4; k++) c.Spar(k % 2 == 0 ? Bleached : OldPlank, V(0.47f, 0.17f + 0.07f * (k / 2), 0.2f + 0.09f * (k % 2)), V(0.47f, 0.17f + 0.07f * (k / 2), 0.66f), 0.075f, 5);
        c.Fire(V(0f, 0.55f, 0.95f));
        c.lit.small.Add((c.Out(V(-0.1f, 0.6f, 0.95f)), 1.1f, CityLooks.Ember));
    });

    public static HulkThing EmberTray() => new("a tray of embers on sand", 0.78f, 0.6f, 0.9f, c =>
    {
        foreach (float x in new[] { -0.3f, 0.3f }) c.Box(CityLooks.Smoked, V(x, 0.14f, 0.3f), V(0.14f, 0.28f, 0.5f));
        c.Box(OldTar, V(0f, 0.3f, 0.3f), V(0.76f, 0.06f, 0.56f));
        c.Box(CityLooks.EarthFloor, V(0f, 0.335f, 0.3f), V(0.68f, 0.03f, 0.48f));
        for (int k = 0; k < 6; k++) c.Box(k % 2 == 0 ? CityLooks.Ember : CityLooks.Soot, V(-0.12f + 0.08f * (k % 4), 0.365f, 0.24f + 0.07f * (k % 3)), V(0.08f, 0.05f, 0.06f), Yaw(37f * k));
        for (int k = 0; k < 3; k++) c.Spar(Iron, V(0.26f * Mathf.Cos(2.09f * k), 0.34f, 0.3f + 0.22f * Mathf.Sin(2.09f * k)), V(0f, 0.9f, 0.3f), 0.022f, 4);
        c.Rope(V(0f, 0.88f, 0.3f), V(0f, 0.72f, 0.3f), 0f, 0.014f);
        c.Bowl(V(0f, 0.52f, 0.3f), 0.15f, Iron, CityLooks.Stockfish);
        c.lit.small.Add((c.Out(V(0f, 0.6f, 0.75f)), 0.8f, CityLooks.Ember));
    });

    public static HulkThing Chest(string look, int n) => new("a chest lashed to its ring", 0.96f, 0.5f, 0.5f, c =>
    {
        c.Box(look, V(0f, 0.21f, 0.25f), V(0.92f, 0.4f, 0.46f));
        c.g.Tube(Enumerable.Range(0, 5).Select(k => V(-0.47f + 0.235f * k, 0.42f, 0.25f)).ToArray(), _ => 0.12f, 8, (_, _) => look == Red ? Red : OldPlank);
        foreach (float x in new[] { -0.3f, 0.3f }) c.Box(Iron, V(x, 0.26f, 0.25f), V(0.05f, 0.5f, 0.49f));
        c.Box(Gilt, V(0f, 0.36f, 0.49f), V(0.09f, 0.11f, 0.02f));
        foreach (float x in new[] { -0.44f, 0.44f }) c.Rope(V(x, 0.3f, 0.45f), V(x * 1.02f, 0.62f, 0.01f), 0f, 0.022f);
        if (n % 2 == 0) c.Box(n % 4 == 0 ? CityLooks.Woad : CityLooks.TanSail, V(0.12f, 0.54f, 0.25f), V(0.36f, 0.05f, 0.3f), Yaw(8f));
        c.Seat(V(-0.15f, 0.54f, 0.25f));
    });

    public static HulkThing Galley(int people) => new("shelves with a rail to them", 1.24f, 0.44f, 1.75f, c =>
    {
        c.Box(OldPlank, V(0f, 0.42f, 0.22f), V(1.2f, 0.8f, 0.42f));
        c.Box(Plank, V(0f, 0.84f, 0.22f), V(1.24f, 0.05f, 0.45f));
        foreach (float x in new[] { -0.3f, 0.3f }) c.Box(Plank, V(x, 0.42f, 0.435f), V(0.52f, 0.68f, 0.02f));
        c.Bowl(V(-0.38f, 0.865f, 0.24f), 0.13f, Cob);
        c.Box(Fresh, V(0.12f, 0.88f, 0.24f), V(0.34f, 0.025f, 0.22f), Yaw(12f));
        c.g.Tube(new[] { V(0.02f, 0.92f, 0.22f), V(0.24f, 0.92f, 0.27f) }, t => 0.035f * Mathf.Sin(Mathf.PI * (0.15f + 0.7f * t)) + 0.01f, 6, (_, _) => CityLooks.Stockfish);
        for (int row = 0; row < 2; row++)
        {
            float y = 1.2f + 0.34f * row;
            c.Box(Plank, V(0f, y, 0.11f), V(1.2f, 0.03f, 0.2f));
            c.Spar(Fresh, V(-0.6f, y + 0.1f, 0.2f), V(0.6f, y + 0.1f, 0.2f), 0.022f, 5);
            for (int k = 0; k < 6; k++)
            {
                if (c.U(k + 10 * row, 9431) < 0.14f) continue;
                float x = -0.5f + 0.2f * k;
                if ((k + row) % 3 == 1) c.g.Tube(new[] { V(x, y + 0.02f, 0.1f), V(x, y + 0.16f, 0.1f), V(x, y + 0.2f, 0.1f), V(x, y + 0.25f, 0.1f) }, t => t < 0.5f ? 0.05f : 0.022f, 7, (_, _) => k % 2 == 0 ? Weed : Brown);
                else c.Pot(V(x, y + 0.015f, 0.1f), 0.17f + 0.05f * c.U(k, 9432), k % 2 == 0 ? Cob : Smoked);
            }
        }
        for (int k = 0; k < Mathf.Min(6, people + 1); k++) c.g.Tube(new[] { V(-0.5f + 0.17f * k, 1.08f, 0.09f), V(-0.5f + 0.17f * k, 1f, 0.09f) }, _ => 0.035f, 6, (_, _) => k % 2 == 0 ? OldPlank : Iron);
    });

    public static HulkThing Water() => new("a water cask and its dipper", 0.6f, 0.56f, 1f, c =>
    {
        foreach (float x in new[] { -0.18f, 0.18f }) c.Box(OldTar, V(x, 0.07f, 0.28f), V(0.1f, 0.14f, 0.5f));
        RigShapes.Cask(c.g, V(0f, 0.14f, 0.28f), 0.66f, 0.25f, false, 0f, Brown, CityLooks.Slate);
        c.Rope(V(-0.27f, 0.62f, 0.02f), V(0.27f, 0.62f, 0.02f), 0f, 0.025f);
        c.g.Tube(new[] { V(0.12f, 0.82f, 0.3f), V(0.12f, 0.9f, 0.3f) }, _ => 0.05f, 7, (_, _) => Gilt);
        c.Spar(OldPlank, V(0.12f, 0.88f, 0.3f), V(0.3f, 1.02f, 0.2f), 0.018f, 4);
    });

    public static HulkThing Pegs(string cover, int people) => new("oilskins on pegs", 0.5f + 0.26f * Mathf.Min(people, 4), 0.24f, 1.8f, c =>
    {
        int n = Mathf.Min(people, 4) + 1;
        float wide = 0.5f + 0.26f * Mathf.Min(people, 4);
        c.Box(OldTar, V(0f, 1.66f, 0.03f), V(wide, 0.1f, 0.04f));
        string[] looks = { CityLooks.TanSail, OldTar, cover, CityLooks.OldSail, CityLooks.Stockfish };
        for (int k = 0; k < n; k++)
        {
            float x = -wide * 0.5f + wide * (k + 0.5f) / n, drop = k == n - 1 && people > 2 ? 0.55f : 0.95f + 0.15f * c.U(k, 9441);
            c.Spar(Fresh, V(x, 1.68f, 0.04f), V(x, 1.72f, 0.14f), 0.025f, 4);
            c.g.Tube(new[] { V(x, 1.7f, 0.11f), V(x, 1.6f, 0.11f), V(x, 1.7f - drop * 0.6f, 0.12f), V(x, 1.7f - drop, 0.12f) }, t => t < 0.1f ? 0.03f : 0.07f + 0.05f * t, 7, (_, _) => looks[(k + c.seed) % 5], (a, t) => 1f + 0.18f * Mathf.Sin(3f * a + k));
        }
        if (people > 1) c.g.Tube(new[] { V(-wide * 0.3f, 1.78f, 0.13f), V(-wide * 0.3f, 1.82f, 0.13f), V(-wide * 0.3f, 1.9f, 0.13f) }, t => t < 0.5f ? 0.15f : 0.07f, 9, (_, _) => OldTar);
        for (int k = 0; k < Mathf.Min(3, people); k++)
            foreach (float d in new[] { -0.05f, 0.05f }) c.g.Tube(new[] { V(-wide * 0.3f + 0.27f * k + d, 0f, 0.14f), V(-wide * 0.3f + 0.27f * k + d, 0.24f, 0.13f) }, _ => 0.045f, 6, (_, _) => k == 2 ? Brown : OldTar);
    });

    public static HulkThing Wash() => new("a wash bowl in its ring", 0.56f, 0.46f, 1.6f, c =>
    {
        foreach (float x in new[] { -0.22f, 0.22f }) foreach (float z in new[] { 0.06f, 0.4f }) c.Spar(OldPlank, V(x, 0f, z), V(x, 0.78f, z), 0.04f, 5);
        c.Box(Plank, V(0f, 0.76f, 0.23f), V(0.54f, 0.04f, 0.44f));
        c.Bowl(V(0f, 0.72f, 0.23f), 0.18f, Cob, CityLooks.Slate);
        c.Pot(V(0.02f, 0.02f, 0.23f), 0.4f, Smoked);
        c.Hung(Linen, V(-0.24f, 1.4f, 0.03f), V(0.05f, 1.4f, 0.03f), 0.45f);
        c.Box(Iron, V(0.16f, 1.42f, 0.02f), V(0.2f, 0.28f, 0.02f));
        c.Box(CityLooks.Slate, V(0.16f, 1.42f, 0.034f), V(0.15f, 0.23f, 0.01f));
    });

    public static HulkThing Stores(int n) => new("casks and a sack, roped in", 1.24f, 0.62f, 1f, c =>
    {
        for (int k = 0; k < 2; k++) RigShapes.Cask(c.g, V(-0.32f + 0.6f * k, 0f, 0.31f), 0.72f + 0.08f * k, 0.27f, false, 0f, (k + n) % 2 == 0 ? Plank : Brown, k == 0 ? CityLooks.Stockfish : null);
        c.g.Tube(new[] { V(-0.02f, 0.74f, 0.2f), V(-0.02f, 0.82f, 0.2f), V(0f, 1.02f, 0.22f), V(0.01f, 1.1f, 0.22f) }, t => 0.05f + 0.13f * Mathf.Sin(Mathf.PI * Mathf.Min(1f, 0.2f + t * 0.85f)), 8, (_, _) => CityLooks.Cloth);
        c.Rope(V(-0.62f, 0.46f, 0.02f), V(-0.3f, 0.46f, 0.61f), 0f, 0.028f);
        c.Rope(V(-0.3f, 0.46f, 0.61f), V(0.3f, 0.46f, 0.61f), 0f, 0.028f);
        c.Rope(V(0.3f, 0.46f, 0.61f), V(0.62f, 0.46f, 0.02f), 0f, 0.028f);
    });

    public static HulkThing Sailcloth(string look) => new("a sail let down for a wall", 1.5f, 0.12f, 1.95f, c =>
    {
        float up = c.Ceiling - 0.12f;
        c.Spar(OldPlank, V(-0.75f, up, 0.06f), V(0.75f, up, 0.06f), 0.05f);
        c.Hung(look, V(-0.72f, up - 0.03f, 0.06f), V(0.72f, up - 0.03f, 0.06f), up - 0.12f, 3);
    });

    static void Bench(HulkCraft c, float wide = 1.7f, string look = Plank)
    {
        c.Box(look, V(0f, 0.8f, 0.34f), V(wide, 0.08f, 0.62f));
        foreach (float x in new[] { -wide * 0.42f, wide * 0.42f }) c.Box(OldTar, V(x, 0.38f, 0.34f), V(0.1f, 0.76f, 0.5f));
        c.Box(OldPlank, V(0f, 0.2f, 0.34f), V(wide * 0.84f, 0.05f, 0.44f));
    }

    static void Tools(HulkCraft c, float y, float wide, int n)
    {
        c.Box(OldTar, V(0f, y, 0.025f), V(wide, 0.07f, 0.035f));
        for (int k = 0; k < n; k++)
        {
            float x = -wide * 0.45f + wide * 0.9f * k / Mathf.Max(1, n - 1), l = 0.2f + 0.14f * c.U(k, 9451);
            c.Spar(Fresh, V(x, y + 0.03f, 0.06f), V(x, y - l * 0.55f, 0.06f), 0.026f, 5);
            c.Box(Iron, V(x, y - l * 0.75f, 0.06f), k % 3 == 0 ? V(0.09f, l * 0.35f, 0.015f) : k % 3 == 1 ? V(0.03f, l * 0.5f, 0.015f) : V(0.13f, 0.05f, 0.04f));
        }
    }

    static void Block(HulkCraft c, Vector3 at, float size, string look = Brown)
    {
        c.g.Tube(new[] { at - Vector3.up * size * 0.6f, at - Vector3.up * size * 0.45f, at, at + Vector3.up * size * 0.45f, at + Vector3.up * size * 0.6f }, t => size * (0.1f + 0.34f * Mathf.Sin(Mathf.PI * t)), 8, (_, _) => look);
        c.Box(OldTar, at, V(size * 0.12f, size * 0.7f, size * 0.74f));
        c.g.Tube(new[] { at + Vector3.up * size * 0.62f, at + Vector3.up * size * 0.86f }, _ => size * 0.1f, 6, (_, _) => Iron);
    }

    static void Oar(HulkCraft c, Vector3 foot, Vector3 head, string look, string blade)
    {
        var way = (head - foot).normalized;
        c.Spar(look, foot + way * 0.4f, head, 0.045f, 6);
        c.Box(blade, foot + way * 0.24f, V(0.14f, 0.5f, 0.025f), Quaternion.FromToRotation(Vector3.up, way));
    }

    static void Chart(HulkCraft c, Vector3 at, Vector3 size, Quaternion turn)
    {
        c.Box(Linen, at, size, turn);
        for (int k = 0; k < 4; k++) c.Box(k == 2 ? Red : CityLooks.Woad, at + turn * V(size.x * (c.U(k, 9461) - 0.5f) * 0.7f, size.y * (size.y < 0.05f ? 0.6f : (c.U(k, 9462) - 0.5f) * 0.6f), size.z * (size.y < 0.05f ? (c.U(k, 9462) - 0.5f) * 0.6f : 0.6f)), size.y < 0.05f ? V(0.18f, 0.004f, 0.02f) : V(0.18f, 0.02f, 0.006f), turn);
    }

    public static HulkThing Work(HulkTrade trade) => new($"the work: {trade.ToString().ToLowerInvariant()}", 1.76f, 0.7f, 1.7f, c => Working(c, trade));

    static void Working(HulkCraft c, HulkTrade trade)
    {
        var g = c.g;
        switch (trade)
        {
            case HulkTrade.Lamps:
            case HulkTrade.Lanterns:
                Bench(c);
                Tools(c, 1.5f, 0.8f, 5);
                for (int k = 0; k < 5; k++)
                {
                    var at = V(-0.68f + 0.33f * k, 0.98f, 0.34f + 0.1f * (k % 2));
                    if (k is 1 or 4) c.Lamp(at + Vector3.up * 0.14f, 0f, 0.13f);
                    else
                    {
                        g.Tube(new[] { at - Vector3.up * 0.14f, at + Vector3.up * 0.12f }, _ => 0.1f, 8, (_, _) => k == 2 ? RigShapes.Sail : CityLooks.OldSail);
                        g.Tube(new[] { at + Vector3.up * 0.12f, at + Vector3.up * 0.2f }, t => 0.11f - 0.08f * t, 8, (_, _) => Iron);
                    }
                }
                c.Roll(RigShapes.Sail, V(-0.7f, 0.31f, 0.3f), V(0.3f, 0.31f, 0.3f), 0.09f);
                for (int k = 0; k < 3; k++) c.Pot(V(0.45f + 0.17f * k, 0.225f, 0.34f), 0.2f, k == 1 ? CityLooks.Gilding : Smoked);
                break;
            case HulkTrade.Oars:
                Bench(c, 1.6f);
                for (int k = 0; k < 4; k++) Oar(c, V(-0.7f + 0.16f * k, 0.02f, 0.66f - 0.02f * k), V(-0.62f + 0.16f * k, 1.95f, 0.05f), k % 2 == 0 ? Fresh : Plank, k == 1 ? Red : Fresh);
                c.Spar(Fresh, V(-0.1f, 0.9f, 0.34f), V(0.86f, 0.9f, 0.36f), 0.055f);
                c.Box(Iron, V(0.3f, 0.94f, 0.35f), V(0.2f, 0.05f, 0.05f), Yaw(80f));
                Tools(c, 1.5f, 0.6f, 4);
                for (int k = 0; k < 14; k++) c.Box(k % 3 == 0 ? Fresh : Bleached, V(-0.1f + 0.9f * c.U(k, 9452), 0.012f + 0.01f * (k % 3), 0.2f + 0.5f * c.U(k, 9453)), V(0.09f, 0.008f, 0.03f), Yaw(50f * k));
                break;
            case HulkTrade.Sails:
                Bench(c, 1.7f);
                g.Leaf(8, 5, (i, j) => V(-0.8f + 1.5f * i / 8f, 0.87f - (j > 3 ? 0.42f * (j - 3) : 0f) + 0.03f * Mathf.Sin(2.1f * i + j), 0.08f + 0.16f * Mathf.Min(j, 4) + 0.015f * (j == 5 ? 1f : 0f)), RigShapes.Sail, CityLooks.OldSail);
                c.Box(CityLooks.TanSail, V(-0.2f, 0.885f, 0.3f), V(0.44f, 0.012f, 0.32f), Yaw(14f));
                for (int k = 0; k < 4; k++) c.Roll(new[] { CityLooks.OldSail, RigShapes.Sail, CityLooks.TanSail, Linen }[k], V(-0.72f, 1.3f + 0.17f * (k / 2), 0.1f + 0.15f * (k % 2)), V(0.62f, 1.3f + 0.17f * (k / 2), 0.1f + 0.15f * (k % 2)), 0.075f);
                foreach (float x in new[] { -0.6f, 0.5f }) c.Box(OldTar, V(x, 1.2f, 0.16f), V(0.05f, 0.06f, 0.32f));
                g.Tube(new[] { V(0.6f, 0.86f, 0.3f), V(0.6f, 0.96f, 0.3f) }, _ => 0.05f, 7, (_, _) => Rope);
                break;
            case HulkTrade.Chandlery:
                Bench(c, 1.74f, Fresh);
                for (int k = 0; k < 4; k++) RigShapes.Coil(g, V(-0.6f + 0.4f * k, 0.23f, 0.34f), 0.15f, 3, 0.035f);
                for (int k = 0; k < 3; k++) Block(c, V(-0.55f + 0.3f * k, 0.98f, 0.3f), 0.2f, k % 2 == 0 ? Brown : Plank);
                c.Spar(Gilt, V(0.42f, 0.84f, 0.3f), V(0.42f, 1.24f, 0.3f), 0.025f);
                c.Spar(Gilt, V(0.2f, 1.2f, 0.3f), V(0.64f, 1.2f, 0.3f), 0.02f, 5);
                foreach (float x in new[] { 0.22f, 0.62f })
                {
                    c.Rope(V(x, 1.2f, 0.3f), V(x, 0.98f, 0.3f), 0f, 0.008f);
                    c.Bowl(V(x, 0.93f, 0.3f), 0.09f, Gilt);
                }
                c.Box(OldPlank, V(0f, 1.42f, 0.12f), V(1.6f, 0.035f, 0.22f));
                for (int k = 0; k < 7; k++) if (k % 2 == 0) c.Pot(V(-0.68f + 0.22f * k, 1.44f, 0.12f), 0.2f, k % 4 == 0 ? Cob : Brown); else c.Box(k == 3 ? Red : OldPlank, V(-0.68f + 0.22f * k, 1.52f, 0.12f), V(0.14f, 0.16f, 0.14f));
                break;
            case HulkTrade.Charts:
            case HulkTrade.Berths:
                Bench(c, 1.7f, Brown);
                Chart(c, V(-0.15f, 0.852f, 0.34f), V(0.95f, 0.012f, 0.5f), Yaw(3f));
                g.Tube(new[] { V(0.62f, 0.84f, 0.42f), V(0.62f, 0.92f, 0.42f) }, _ => 0.1f, 12, (_, _) => Gilt);
                c.Box(Linen, V(0.62f, 0.925f, 0.42f), V(0.12f, 0.008f, 0.12f), Yaw(45f));
                c.Box(Red, V(0.62f, 0.932f, 0.42f), V(0.02f, 0.008f, 0.14f), Yaw(20f));
                for (int k = 0; k < 6; k++) c.Roll(k % 3 == 0 ? CityLooks.OldSail : Linen, V(-0.7f + 0.13f * (k % 3), 0.28f + 0.1f * (k / 3), 0.1f), V(-0.7f + 0.13f * (k % 3), 0.28f + 0.1f * (k / 3), 0.56f), 0.045f, 6);
                Chart(c, V(-0.3f, 1.42f, 0.03f), V(0.9f, 0.6f, 0.015f), Quaternion.identity);
                foreach (float y in new[] { 1.12f, 1.72f }) c.Spar(OldTar, V(-0.78f, y, 0.045f), V(0.18f, y, 0.045f), 0.03f, 5);
                foreach (float d in new[] { -12f, 12f }) c.Box(Gilt, V(0.12f, 0.87f, 0.4f), V(0.012f, 0.012f, 0.24f), Yaw(d));
                break;
            case HulkTrade.Carving:
                HulkLandingKit.Figurehead(g, V(-0.42f, 1.42f, 0.22f), Vector3.forward, 0.72f, 11, Fresh, Fresh);
                foreach (float x in new[] { -0.68f, -0.16f }) c.Box(OldTar, V(x, 0.2f, 0.34f), V(0.1f, 0.4f, 0.56f));
                c.Box(OldTar, V(-0.42f, 0.44f, 0.3f), V(0.66f, 0.1f, 0.34f));
                c.Box(Plank, V(0.45f, 0.72f, 0.34f), V(0.84f, 0.08f, 0.56f));
                foreach (float x in new[] { 0.12f, 0.78f }) c.Box(OldTar, V(x, 0.35f, 0.34f), V(0.09f, 0.7f, 0.46f));
                g.Tube(new[] { V(0.3f, 0.76f, 0.34f), V(0.3f, 0.9f, 0.36f), V(0.3f, 1.05f, 0.36f), V(0.3f, 1.12f, 0.34f) }, t => 0.05f + 0.06f * Mathf.Sin(Mathf.PI * t), 9, (_, j) => j > 1 ? Bleached : Fresh);
                g.Tube(new[] { V(0.62f, 0.76f, 0.3f), V(0.66f, 0.92f, 0.3f), V(0.78f, 0.98f, 0.3f), V(0.86f, 0.92f, 0.3f) }, t => 0.05f - 0.02f * t, 7, (_, _) => Bleached);
                Tools(c, 1.5f, 0.8f, 7);
                for (int k = 0; k < 22; k++) c.Box(k % 4 == 0 ? Bleached : Fresh, V(-0.8f + 1.6f * c.U(k, 9454), 0.01f + 0.012f * (k % 3), 0.15f + 0.6f * c.U(k, 9455)), V(0.1f, 0.01f, 0.035f), Yaw(61f * k));
                for (int k = 0; k < 3; k++) g.Tube(new[] { V(0.35f + 0.17f * k, 0f, 0.4f), V(0.35f + 0.17f * k, 0.13f, 0.4f) }, _ => 0.06f, 8, (_, j) => k == 0 ? Red : k == 1 ? Gilt : Bleached);
                break;
            case HulkTrade.Nets:
            case HulkTrade.Twine:
                c.Spar(OldPlank, V(-0.84f, 1.82f, 0.18f), V(0.84f, 1.82f, 0.18f), 0.06f);
                foreach (float x in new[] { -0.8f, 0.8f }) c.Rope(V(x, 1.82f, 0.18f), V(x, c.Ceiling, 0.18f), 0f, 0.03f);
                RigShapes.Net(g, V(-0.8f, 1.8f, 0.18f), V(0.8f, 1.8f, 0.18f), V(0.66f, 0.42f, 0.46f), V(-0.72f, 0.3f, 0.42f), 0.12f, 0.13f, CityLooks.Net);
                RigShapes.NetHeap(g, V(0.05f, 0f, 0.4f), 0.66f, 0.28f, 0.3f, c.seed, CityLooks.Net);
                for (int k = 0; k < 5; k++) c.Spar(k % 2 == 0 ? Fresh : Red, V(-0.7f + 0.1f * k, 0.3f, 0.62f), V(-0.7f + 0.1f * k, 0.46f, 0.6f), 0.05f, 6);
                for (int k = 0; k < 4; k++) g.Tube(new[] { V(0.5f + 0.13f * (k % 2), 0.02f + 0.12f * (k / 2), 0.56f), V(0.5f + 0.13f * (k % 2), 0.13f + 0.12f * (k / 2), 0.56f) }, _ => 0.055f, 7, (_, _) => k % 2 == 0 ? Rope : CityLooks.OldRope);
                break;
            case HulkTrade.Casks:
                RigShapes.Cask(g, V(-0.52f, 0f, 0.34f), 0.84f, 0.3f, false, 0f, Fresh);
                for (int k = 0; k < 12; k++)
                {
                    float a = RigShapes.Round * k / 12f, open = 0.05f;
                    g.Tube(new[] { V(0.18f + 0.22f * Mathf.Cos(a), 0f, 0.36f + 0.22f * Mathf.Sin(a)), V(0.18f + (0.24f + open) * Mathf.Cos(a), 0.4f, 0.36f + (0.24f + open) * Mathf.Sin(a)), V(0.18f + (0.24f + 2.2f * open) * Mathf.Cos(a), 0.8f, 0.36f + (0.22f + 1.6f * open) * Mathf.Sin(a)) }, _ => 0.045f, 5, (_, _) => k % 3 == 0 ? Plank : Fresh);
                }
                foreach (float y in new[] { 0.1f, 0.3f }) g.Tube(Enumerable.Range(0, 15).Select(k => V(0.18f + 0.29f * Mathf.Cos(RigShapes.Round * k / 14f), y, 0.36f + 0.29f * Mathf.Sin(RigShapes.Round * k / 14f))).ToArray(), _ => 0.018f, 5, (_, _) => Iron, null, false);
                for (int k = 0; k < 5; k++) g.Tube(Enumerable.Range(0, 13).Select(i => V(0.62f + 0.02f * k + 0.24f * Mathf.Cos(RigShapes.Round * i / 12f), 1.35f + 0.24f * Mathf.Sin(RigShapes.Round * i / 12f), 0.06f + 0.03f * k)).ToArray(), _ => 0.014f, 4, (_, _) => Iron, null, false);
                Tools(c, 1.55f, 0.8f, 5);
                for (int k = 0; k < 8; k++) c.Box(k % 2 == 0 ? Fresh : Plank, V(0.7f + 0.022f * k, 0.44f, 0.1f + 0.04f * (k % 4)), V(0.02f, 0.86f, 0.09f), Quaternion.Euler(6f, 0f, 0f));
                break;
            case HulkTrade.Bells:
                foreach (float x in new[] { -0.7f, 0.7f }) c.Box(OldTar, V(x, 0.8f, 0.34f), V(0.12f, 1.6f, 0.16f));
                c.Box(OldTar, V(0f, 1.62f, 0.34f), V(1.6f, 0.12f, 0.16f));
                for (int k = 0; k < 4; k++)
                {
                    float size = 0.24f - 0.045f * k;
                    var top = V(-0.42f + 0.32f * k, 1.5f, 0.34f);
                    c.Rope(top + Vector3.up * 0.08f, top, 0f, 0.03f);
                    g.Handled(HandWords.Bell, () =>
                    {
                        g.Tube(new[] { top - Vector3.up * size * 2f, top - Vector3.up * size * 1.8f, top - Vector3.up * size * 0.8f, top - Vector3.up * size * 0.1f, top }, t => size * (t < 0.15f ? 1f : 0.86f - 0.4f * t), 12, (_, _) => k == 1 ? Smoked : Gilt);
                    });
                    c.Rope(top - Vector3.up * size * 1.7f, top - Vector3.up * (size * 2f + 0.25f), 0f, 0.016f, k == 0 ? Red : Rope);
                }
                RigShapes.Coil(g, V(0f, 0f, 0.36f), 0.3f, 5, 0.05f);
                break;
            case HulkTrade.Salvage:
                c.Box(OldPlank, V(0f, 0.5f, 0.22f), V(1.7f, 0.05f, 0.42f));
                c.Box(OldPlank, V(0f, 1.02f, 0.18f), V(1.7f, 0.05f, 0.34f));
                foreach (float x in new[] { -0.82f, 0.82f }) c.Box(OldTar, V(x, 0.75f, 0.2f), V(0.07f, 1.5f, 0.38f));
                HulkLandingKit.Anchor(g, V(-0.45f, 0f, 0.52f), Yaw(6f), 0.95f);
                HulkLandingTown.HelmWheel(g, V(0.45f, 1.5f, 0.12f), Vector3.back, 0.32f);
                for (int k = 0; k < 4; k++) Block(c, V(-0.6f + 0.27f * k, 0.66f, 0.2f), 0.19f, k % 2 == 0 ? OldPlank : Brown);
                g.Tube(new[] { V(-0.5f, 1.06f, 0.18f), V(-0.5f, 1.1f, 0.18f), V(-0.5f, 1.28f, 0.18f), V(-0.5f, 1.34f, 0.18f) }, t => 0.13f - 0.06f * t, 10, (_, _) => Gilt);
                for (int k = 0; k < 5; k++) c.Box(k % 2 == 0 ? Iron : Gilt, V(-0.25f + 0.12f * k, 1.09f, 0.16f + 0.06f * (k % 2)), V(0.06f, 0.07f + 0.05f * (k % 3), 0.06f), Yaw(30f * k));
                c.Box(Red, V(0.45f, 0.56f, 0.2f), V(0.5f, 0.08f, 0.26f), Yaw(5f));
                break;
            case HulkTrade.Rope:
                foreach (float x in new[] { -0.7f, 0.7f }) c.Box(OldTar, V(x, 0.62f, 0.34f), V(0.14f, 1.24f, 0.14f));
                HulkLandingTown.HelmWheel(g, V(-0.7f, 1.2f, 0.42f), Vector3.back, 0.36f);
                for (int k = 0; k < 3; k++) c.Rope(V(-0.62f, 1.1f + 0.08f * k, 0.36f), V(0.68f, 1.08f, 0.36f), 0.05f, 0.026f);
                for (int k = 0; k < 4; k++) RigShapes.Coil(g, V(-0.55f + 0.38f * k, 0f, 0.36f), 0.19f, 4 + k % 2, 0.05f);
                for (int k = 0; k < 6; k++) g.Tube(new[] { V(-0.42f + 0.17f * k, 1.72f, 0.06f), V(-0.42f + 0.17f * k, 1.5f, 0.08f), V(-0.42f + 0.17f * k, 1.28f, 0.07f) }, t => 0.03f + 0.02f * Mathf.Sin(Mathf.PI * t), 6, (_, _) => k % 3 == 0 ? CityLooks.OldRope : CityLooks.Stockfish);
                break;
            case HulkTrade.Cooking:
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
                break;
            case HulkTrade.Caulking:
                RigShapes.Cask(g, V(-0.6f, 0f, 0.36f), 0.6f, 0.24f, false, 0f, OldTar, Tar);
                RigShapes.NetHeap(g, V(0.4f, 0f, 0.36f), 0.42f, 0.3f, 0.36f, c.seed, CityLooks.OldRope);
                Tools(c, 1.5f, 1.2f, 8);
                c.Box(Plank, V(0.35f, 0.62f, 0.16f), V(0.9f, 0.06f, 0.28f));
                g.Tube(new[] { V(0.1f, 0.72f, 0.16f), V(0.42f, 0.72f, 0.18f) }, _ => 0.055f, 9, (_, _) => Fresh);
                c.Spar(OldPlank, V(0.26f, 0.72f, 0.16f), V(0.26f, 0.72f, 0.5f), 0.03f, 5);
                for (int k = 0; k < 5; k++) c.Box(Iron, V(0.52f + 0.06f * k, 0.67f, 0.16f), V(0.035f, 0.02f, 0.16f), Yaw(6f * k));
                c.Spar(OldTar, V(-0.6f, 0.5f, 0.36f), V(-0.42f, 1.15f, 0.2f), 0.03f, 5);
                break;
            case HulkTrade.Blocks:
                Bench(c, 1.7f);
                for (int k = 0; k < 6; k++) Block(c, V(-0.7f + 0.28f * k, 0.98f, 0.22f + 0.2f * (k % 2)), 0.17f + 0.05f * (k % 3), k % 3 == 0 ? Fresh : k % 3 == 1 ? Brown : Plank);
                for (int k = 0; k < 5; k++)
                {
                    var hook = V(-0.66f + 0.33f * k, 1.72f, 0.12f);
                    c.Rope(hook, hook - Vector3.up * (0.14f + 0.12f * (k % 2)), 0f, 0.02f);
                    Block(c, hook - Vector3.up * (0.32f + 0.12f * (k % 2)), 0.2f, k % 2 == 0 ? Plank : OldPlank);
                }
                c.Box(OldTar, V(0f, 1.74f, 0.05f), V(1.6f, 0.08f, 0.06f));
                for (int k = 0; k < 12; k++) c.Box(Fresh, V(-0.7f + 1.4f * c.U(k, 9456), 0.012f, 0.2f + 0.5f * c.U(k, 9457)), V(0.08f, 0.01f, 0.03f), Yaw(47f * k));
                break;
            case HulkTrade.Knots:
            case HulkTrade.Lashing:
                c.Box(Brown, V(0f, 1.3f, 0.03f), V(1.6f, 0.9f, 0.05f));
                foreach (float y in new[] { 0.86f, 1.74f }) c.Box(Gilt, V(0f, y, 0.045f), V(1.66f, 0.04f, 0.06f));
                for (int row = 0; row < 3; row++)
                    for (int k = 0; k < 7; k++)
                    {
                        var at = V(-0.66f + 0.22f * k, 1.02f + 0.28f * row, 0.075f);
                        float a = 1f + (k + row) % 3, b = 2f + (k * 3 + row) % 2;
                        g.Tube(Enumerable.Range(0, 15).Select(i => at + V(0.075f * Mathf.Sin(a * RigShapes.Round * i / 14f + k), 0.085f * Mathf.Sin(b * RigShapes.Round * i / 14f), 0.012f * Mathf.Cos(3f * RigShapes.Round * i / 14f))).ToArray(), _ => 0.013f, 4, (_, _) => (k + row) % 4 == 0 ? Red : (k + row) % 2 == 0 ? Rope : CityLooks.OldRope, null, false);
                    }
                Bench(c, 1.5f, OldPlank);
                RigShapes.Coil(g, V(-0.4f, 0.84f, 0.38f), 0.2f, 4, 0.045f);
                c.Spar(Fresh, V(0.1f, 0.88f, 0.36f), V(0.42f, 0.88f, 0.42f), 0.045f);
                RigShapes.Coil(g, V(0.4f, 0.225f, 0.34f), 0.19f, 4, 0.045f);
                break;
            case HulkTrade.Ledger:
            case HulkTrade.Log:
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
                break;
            case HulkTrade.Ferry:
                for (int k = 0; k < 3; k++) Oar(c, V(-0.76f + 0.16f * k, 0.03f, 0.5f), V(-0.72f + 0.16f * k, 1.95f, 0.06f), Plank, k == 1 ? Red : Bleached);
                RigShapes.Coil(g, V(0f, 0f, 0.36f), 0.27f, 5, 0.05f);
                for (int k = 0; k < 3; k++) c.Box(k == 1 ? CityLooks.Madder : CityLooks.Stockfish, V(0.55f, 0.08f + 0.15f * k, 0.34f), V(0.5f, 0.14f, 0.42f), Yaw(5f * (k - 1)));
                c.Box(OldTar, V(0.5f, 1.55f, 0.03f), V(0.7f, 0.42f, 0.04f));
                for (int k = 0; k < 6; k++) c.Box(Bleached, V(0.26f + 0.1f * k, 1.6f - 0.1f * (k % 3), 0.055f), V(0.05f, 0.05f, 0.01f));
                for (int k = 0; k < 2; k++) c.Rope(V(0.3f + 0.36f * k, 1.2f, 0.05f), V(0.44f + 0.36f * k, 1.2f, 0.05f), 0.2f, 0.03f);
                break;
            case HulkTrade.Captain:
                Bench(c, 1.6f, Brown);
                Ship(c, V(-0.1f, 0.96f, 0.32f), 0.9f);
                foreach (float x in new[] { -0.36f, 0.16f }) c.Box(OldTar, V(x, 0.88f, 0.32f), V(0.04f, 0.1f, 0.16f));
                c.Spar(Gilt, V(0.5f, 0.88f, 0.26f), V(0.78f, 0.88f, 0.44f), 0.06f, 8);
                Chart(c, V(0f, 1.62f, 0.03f), V(1f, 0.44f, 0.015f), Quaternion.identity);
                break;
            case HulkTrade.Ale:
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
                break;
            case HulkTrade.Eels:
            case HulkTrade.Crab:
            case HulkTrade.Mussels:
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
                break;
            case HulkTrade.Rags:
                for (int k = 0; k < 4; k++)
                {
                    string look = new[] { CityLooks.Madder, CityLooks.Woad, Linen, CityLooks.TanSail }[k];
                    var at = V(-0.6f + 0.4f * k, 0f, 0.38f);
                    RigShapes.Cask(g, at, 0.42f, 0.18f, false, 0f, k % 2 == 0 ? OldPlank : Brown);
                    g.Tube(new[] { at + Vector3.up * 0.38f, at + Vector3.up * 0.48f, at + Vector3.up * 0.6f }, t => 0.19f - 0.13f * t, 7, (_, _) => look, (a, t) => 1f + 0.25f * Mathf.Sin(3f * a + 5f * t + k));
                }
                c.Rope(V(-0.84f, 1.62f, 0.1f), V(0.84f, 1.66f, 0.1f), 0.06f, 0.02f);
                for (int k = 0; k < 6; k++) c.Hung(new[] { Linen, CityLooks.Madder, CityLooks.Cloth, CityLooks.Woad, CityLooks.TanSail, CityLooks.OldSail }[k], V(-0.76f + 0.26f * k, 1.6f, 0.1f), V(-0.58f + 0.26f * k, 1.6f, 0.1f), 0.4f + 0.3f * c.U(k, 9463), k);
                break;
            case HulkTrade.Pump:
                HulkLandingKit.Pump(g, V(-0.5f, 0f, 0.36f), 90f);
                c.Box(Plank, V(0.42f, 0.6f, 0.28f), V(0.86f, 0.06f, 0.5f));
                foreach (float x in new[] { 0.08f, 0.76f }) c.Box(OldTar, V(x, 0.29f, 0.28f), V(0.07f, 0.58f, 0.44f));
                g.Tube(new[] { V(0.14f, 0.7f, 0.26f), V(0.62f, 0.7f, 0.3f) }, _ => 0.065f, 9, (_, _) => Gilt);
                for (int k = 0; k < 4; k++) g.Tube(new[] { V(0.2f + 0.14f * k, 0.63f, 0.44f), V(0.2f + 0.14f * k, 0.66f, 0.44f) }, _ => 0.05f, 9, (_, _) => k % 2 == 0 ? Brown : OldTar);
                Tools(c, 1.4f, 0.7f, 4);
                RigShapes.Cask(g, V(0.42f, 0f, 0.28f), 0.4f, 0.18f, false, 0f, OldTar, Weed);
                break;
            case HulkTrade.Oakum:
                RigShapes.NetHeap(g, V(-0.3f, 0f, 0.36f), 0.56f, 0.32f, 0.86f, c.seed, CityLooks.OldRope);
                RigShapes.NetHeap(g, V(0.55f, 0f, 0.4f), 0.3f, 0.26f, 0.36f, c.seed + 1, CityLooks.Stockfish);
                for (int k = 0; k < 7; k++) c.Rope(V(-0.76f + 0.23f * k, 1.6f, 0.06f), V(-0.72f + 0.23f * k, 1.05f, 0.1f), 0f, 0.05f, k % 2 == 0 ? CityLooks.OldRope : Rope);
                c.Box(OldTar, V(0f, 1.6f, 0.03f), V(1.6f, 0.08f, 0.05f));
                break;
            case HulkTrade.Fire:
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
                break;
            case HulkTrade.Driftwood:
                Bench(c, 1.4f, Bleached);
                for (int k = 0; k < 7; k++) g.Tube(new[] { V(-0.8f + 0.1f * k, 0.02f, 0.5f), V(-0.76f + 0.1f * k + 0.05f * Mathf.Sin(k), 0.8f, 0.24f), V(-0.74f + 0.1f * k, 1.5f + 0.2f * c.U(k, 9464), 0.06f) }, t => 0.04f - 0.02f * t, 5, (_, _) => k % 2 == 0 ? Bleached : CityLooks.Dulled);
                for (int k = 0; k < 3; k++) g.Tube(new[] { V(0.1f + 0.24f * k, 0.86f, 0.3f), V(0.16f + 0.24f * k, 1f, 0.3f), V(0.28f + 0.24f * k, 1.04f, 0.32f) }, t => 0.05f * Mathf.Sin(Mathf.PI * (0.15f + 0.8f * t)) + 0.006f, 6, (_, _) => Bleached);
                break;
        }
    }

    static void Ship(HulkCraft c, Vector3 at, float long_)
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

    public static HulkThing Own(HulkHousehold who) => new(who.own, 0.92f, 0.52f, 1.6f, c =>
    {
        var g = c.g;
        string own = who.own;
        void Shelf(float y = 0.9f)
        {
            c.Box(Brown, V(0f, y, 0.2f), V(0.84f, 0.05f, 0.4f));
            foreach (float x in new[] { -0.34f, 0.34f }) c.Box(OldTar, V(x, y * 0.5f, 0.2f), V(0.06f, y, 0.3f));
            c.Spar(Fresh, V(-0.42f, y + 0.07f, 0.39f), V(0.42f, y + 0.07f, 0.39f), 0.02f, 4);
        }
        void Board(string look) => c.Box(look, V(0f, 1.25f, 0.03f), V(0.8f, 0.6f, 0.04f));
        switch (own)
        {
            case "a shark's jaw":
                Board(Brown);
                foreach (float s in new[] { -1f, 1f }) g.Tube(Enumerable.Range(0, 11).Select(k => V(0.34f * Mathf.Cos(Mathf.PI * k / 10f), 1.25f + s * 0.24f * Mathf.Sin(Mathf.PI * k / 10f), 0.1f)).ToArray(), _ => 0.03f, 6, (_, _) => Bleached);
                for (int k = 1; k < 10; k++) foreach (float s in new[] { -1f, 1f }) c.Box(Linen, V(0.3f * Mathf.Cos(Mathf.PI * k / 10f), 1.25f + s * 0.18f * Mathf.Sin(Mathf.PI * k / 10f), 0.12f), V(0.035f, 0.07f, 0.02f), Quaternion.Euler(0f, 0f, 45f));
                break;
            case "a slate of every berth":
                Board(CityLooks.Slate);
                for (int k = 0; k < 18; k++) c.Box(k % 7 == 3 ? Red : Bleached, V(-0.3f + 0.12f * (k % 6), 1.42f - 0.16f * (k / 6), 0.055f), V(0.05f, 0.11f, 0.01f));
                break;
            case "a lamp kept for a drowned ship":
                Shelf();
                c.Lamp(V(0f, 1.42f, 0.2f), 0f, 0.18f);
                c.Box(Tar, V(0f, 0.96f, 0.2f), V(0.5f, 0.08f, 0.26f));
                c.Box(Bleached, V(0f, 0.97f, 0.335f), V(0.36f, 0.03f, 0.01f));
                break;
            case "a steering oar with notches for his children":
            case "a red oar":
            case "five little oars":
                int many = own.StartsWith("five") ? 5 : 1;
                for (int k = 0; k < many; k++)
                {
                    float x = many == 1 ? 0f : -0.36f + 0.18f * k, high = many == 1 ? 1.95f : 0.85f + 0.2f * k;
                    Oar(c, V(x, 0.02f, 0.3f), V(x, high, 0.05f), many == 1 ? Fresh : Plank, own.StartsWith("a red") || k % 2 == 1 ? Red : Bleached);
                    if (own.Contains("notches")) for (int j = 0; j < 7; j++) c.Box(OldTar, V(x, 0.75f + 0.11f * j, 0.215f - 0.014f * j), V(0.06f, 0.012f, 0.02f));
                }
                break;
            case "a quilt of every ship's sail":
                g.Leaf(6, 6, (i, j) => V(-0.42f + 0.14f * i, 1.8f - 0.2f * j, 0.06f + 0.02f * Mathf.Sin(2f * i + j)), CityLooks.OldSail);
                for (int k = 0; k < 24; k++) c.Box(new[] { CityLooks.TanSail, Linen, CityLooks.Woad, RigShapes.Sail, CityLooks.Madder, CityLooks.OldSail }[(k * 5 + k / 4) % 6], V(-0.32f + 0.21f * (k % 4), 1.7f - 0.19f * (k / 4), 0.09f), V(0.19f, 0.17f, 0.012f));
                break;
            case "a chart of wrecks":
                Chart(c, V(0f, 1.3f, 0.03f), V(0.86f, 0.7f, 0.02f), Quaternion.identity);
                for (int k = 0; k < 11; k++) foreach (float a in new[] { 45f, -45f }) c.Box(k == 6 ? Red : OldTar, V(-0.34f + 0.68f * c.U(k, 9471), 1.04f + 0.5f * c.U(k, 9472), 0.05f), V(0.07f, 0.014f, 0.008f), Quaternion.Euler(0f, 0f, a));
                break;
            case "a row of brass sounding leads":
                c.Box(OldTar, V(0f, 1.6f, 0.03f), V(0.86f, 0.09f, 0.05f));
                for (int k = 0; k < 6; k++)
                {
                    var hook = V(-0.36f + 0.145f * k, 1.58f, 0.08f);
                    float drop = 0.2f + 0.08f * k;
                    c.Rope(hook, hook - Vector3.up * drop, 0f, 0.014f);
                    g.Tube(new[] { hook - Vector3.up * drop, hook - Vector3.up * (drop + 0.05f), hook - Vector3.up * (drop + 0.24f) }, t => 0.018f + 0.022f * t, 8, (_, _) => Gilt);
                }
                break;
            case "a figurehead with no face yet":
                HulkLandingKit.Figurehead(g, V(0f, 1.28f, 0.12f), Vector3.forward, 0.62f, 23, Bleached, Fresh);
                c.Box(OldTar, V(0f, 0.14f, 0.24f), V(0.6f, 0.28f, 0.4f));
                break;
            case "a board of forty knots":
            case "a rope with every knot of a year":
                for (int row = 0; row < 4; row++)
                {
                    c.Rope(V(-0.42f, 1.72f - 0.24f * row, 0.05f), V(0.42f, 1.72f - 0.24f * row, 0.05f), 0.04f, 0.024f);
                    for (int k = 0; k < 8; k++) RigShapes.Fender(g, V(-0.35f + 0.1f * k, 1.7f - 0.24f * row, 0.055f), Vector3.right, 0.02f, 0.018f + 0.004f * (k % 3), k);
                }
                break;
            case "a cradle made of a boat":
                Cradle(who.cover).draw(c);
                break;
            case "a cask bed":
                RigShapes.Cask(g, V(0f, 0.3f, 0.26f), 0.7f, 0.26f, true, 0f, Fresh);
                foreach (float x in new[] { -0.2f, 0.2f }) c.Box(OldTar, V(x, 0.14f, 0.26f), V(0.08f, 0.28f, 0.4f));
                break;
            case "a cracked ship's bell":
                Shelf(0.7f);
                g.Handled(HandWords.Bell, () =>
                {
                    g.Tube(new[] { V(0f, 0.73f, 0.2f), V(0f, 0.78f, 0.2f), V(0f, 1.02f, 0.2f), V(0f, 1.18f, 0.2f), V(0f, 1.2f, 0.2f) }, t => 0.2f - 0.1f * t, 14, (_, _) => Gilt);
                    g.Tube(new[] { V(0.02f, 0.74f, 0.405f), V(-0.02f, 0.84f, 0.385f), V(0.02f, 0.96f, 0.345f) }, _ => 0.008f, 4, (_, _) => OldTar);
                });
                break;
            case "a compass in a box":
                Shelf(0.8f);
                c.Box(Brown, V(0f, 0.9f, 0.2f), V(0.36f, 0.16f, 0.32f));
                g.Tube(new[] { V(0f, 0.98f, 0.2f), V(0f, 1.01f, 0.2f) }, _ => 0.13f, 14, (_, j) => Gilt);
                c.Box(Linen, V(0f, 1.013f, 0.2f), V(0.15f, 0.006f, 0.15f), Yaw(45f));
                c.Box(Red, V(0f, 1.02f, 0.2f), V(0.02f, 0.006f, 0.2f), Yaw(30f));
                c.Box(Brown, V(0f, 1.12f, 0.06f), V(0.36f, 0.3f, 0.03f), Quaternion.Euler(-14f, 0f, 0f));
                break;
            case "a mermaid off a prow":
                HulkLandingKit.Figurehead(g, V(0f, 1.35f, 0.14f), Vector3.forward, 0.66f, 2, CityLooks.Woad, Bleached);
                c.Rope(V(-0.4f, 1.5f, 0.01f), V(0.4f, 1.5f, 0.01f), 0.02f, 0.03f);
                break;
            case "a tackle that lifts the bed":
                foreach (float x in new[] { -0.2f, 0.2f })
                {
                    Block(c, V(x, 1.75f, 0.2f), 0.24f);
                    Block(c, V(x, 0.95f, 0.2f), 0.24f, Plank);
                    foreach (float d in new[] { -0.05f, 0f, 0.05f }) c.Rope(V(x + d, 1.68f, 0.2f), V(x + d, 1.02f, 0.2f), 0f, 0.018f);
                }
                c.Spar(OldPlank, V(-0.4f, 0.8f, 0.2f), V(0.4f, 0.8f, 0.2f), 0.06f);
                RigShapes.Coil(g, V(0f, 0f, 0.26f), 0.2f, 3, 0.035f);
                break;
            case "a rope he made at ten years old":
                g.Tube(Enumerable.Range(0, 60).Select(k => V((0.1f + 0.0045f * k) * Mathf.Cos(0.42f * k), 1.3f + (0.1f + 0.0045f * k) * Mathf.Sin(0.42f * k), 0.06f)).ToArray(), _ => 0.018f, 5, (_, j) => j % 4 == 0 ? CityLooks.OldRope : Rope);
                c.Box(Bleached, V(0f, 0.84f, 0.04f), V(0.3f, 0.09f, 0.02f));
                break;
            case "a parrot's perch":
                c.Spar(OldPlank, V(0f, 0f, 0.26f), V(0f, 1.4f, 0.26f), 0.06f);
                c.Spar(Fresh, V(-0.3f, 1.36f, 0.26f), V(0.3f, 1.36f, 0.26f), 0.04f);
                g.Tube(new[] { V(0.1f, 1.18f, 0.24f), V(0.1f, 1.36f, 0.26f), V(0.1f, 1.5f, 0.27f), V(0.1f, 1.6f, 0.3f), V(0.1f, 1.64f, 0.34f) }, t => t < 0.2f ? 0.02f : 0.075f - 0.05f * Mathf.Abs(t - 0.5f), 8, (_, j) => j > 2 ? CityLooks.Gilding : Red);
                c.Bowl(V(-0.24f, 1.38f, 0.26f), 0.05f, Iron);
                c.Box(CityLooks.Smoked, V(0f, 0.02f, 0.26f), V(0.5f, 0.04f, 0.4f));
                break;
            case "scales for silver":
                Shelf(0.86f);
                c.Spar(Gilt, V(0f, 0.88f, 0.2f), V(0f, 1.36f, 0.2f), 0.03f);
                c.Spar(Gilt, V(-0.28f, 1.3f, 0.2f), V(0.28f, 1.36f, 0.2f), 0.022f, 5);
                foreach (var (x, y) in new[] { (-0.28f, 1.3f), (0.28f, 1.36f) })
                {
                    c.Rope(V(x, y, 0.2f), V(x, y - 0.26f, 0.2f), 0f, 0.008f);
                    c.Bowl(V(x, y - 0.32f, 0.2f), 0.1f, Gilt, CityLooks.Dulled);
                }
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
                g.Tube(new[] { V(-0.36f, 1.5f, 0.22f), V(-0.2f, 1.5f, 0.22f), V(0.05f, 1.5f, 0.22f), V(0.24f, 1.5f, 0.22f), V(0.34f, 1.5f, 0.22f) }, t => 0.03f + 0.12f * Mathf.Sin(Mathf.PI * Mathf.Min(1f, t * 1.05f)), 9, (_, _) => RigShapes.Lamp, (a, _) => 1f + 0.35f * Mathf.Abs(Mathf.Sin(a)));
                g.Leaf(1, 2, (i, j) => V(-0.34f - 0.16f * i, 1.4f + 0.1f * j, 0.22f), Red);
                foreach (float x in new[] { -0.15f, 0.2f }) c.Rope(V(x, 1.6f, 0.22f), V(x * 0.5f, c.Ceiling, 0.1f), 0f, 0.014f);
                c.lit.small.Add((c.Out(V(0f, 1.5f, 0.34f)), 0.3f, RigShapes.Lamp));
                break;
            case "his father's mallet":
                Shelf(0.9f);
                g.Tube(new[] { V(-0.24f, 1.03f, 0.2f), V(0.24f, 1.03f, 0.2f) }, _ => 0.09f, 10, (i, _) => i % 5 == 0 ? Iron : Brown);
                c.Spar(Fresh, V(0f, 1.03f, 0.2f), V(0f, 1.5f, 0.08f), 0.04f);
                break;
            case "a race pennant":
                g.Leaf(6, 2, (i, j) => V(-0.42f + 0.14f * i, 1.6f - 0.2f * j * (1f - 0.12f * i) - 0.02f * i, 0.06f + 0.02f * Mathf.Sin(2f * i)), Red);
                c.Box(Gilt, V(-0.2f, 1.44f, 0.09f), V(0.1f, 0.1f, 0.01f), Quaternion.Euler(0f, 0f, 45f));
                break;
            case "a ship's log, kept every day":
                Shelf(0.94f);
                for (int k = 0; k < 9; k++) c.Box(k % 3 == 0 ? CityLooks.Madder : k % 3 == 1 ? Brown : OldTar, V(-0.34f + 0.085f * k, 1.08f, 0.16f), V(0.07f, 0.25f, 0.2f));
                c.Box(Brown, V(0f, 1.5f, 0.03f), V(0.44f, 0.34f, 0.03f));
                Ship(c, V(0f, 1.42f, 0.05f), 0.3f);
                break;
            case "a jar with an old eel":
                Shelf(0.8f);
                g.Tube(new[] { V(0f, 0.83f, 0.2f), V(0f, 1.28f, 0.2f) }, _ => 0.15f, 12, (_, _) => CityLooks.Slate);
                g.Tube(Enumerable.Range(0, 16).Select(k => V(0.157f * Mathf.Cos(0.8f * k), 0.87f + 0.024f * k, 0.2f + 0.157f * Mathf.Sin(0.8f * k))).ToArray(), t => 0.026f - 0.016f * t, 6, (_, _) => Weed);
                c.Box(Brown, V(0f, 1.3f, 0.2f), V(0.26f, 0.05f, 0.26f), Yaw(20f));
                break;
            case "two of everything":
                Shelf(0.8f);
                foreach (float x in new[] { -0.2f, 0.2f })
                {
                    c.Pot(V(x - 0.08f, 0.83f, 0.16f), 0.2f, Cob);
                    c.Bowl(V(x + 0.1f, 0.83f, 0.26f), 0.07f, OldPlank);
                    g.Tube(new[] { V(x, 1.42f, 0.1f), V(x, 1.52f, 0.1f), V(x, 1.6f, 0.1f) }, t => 0.14f - 0.09f * t, 9, (_, _) => CityLooks.TanSail);
                }
                break;
            case "a doll from a wreck":
                Shelf(0.66f);
                g.Tube(new[] { V(0f, 0.69f, 0.2f), V(0f, 0.86f, 0.2f), V(0f, 1f, 0.18f) }, t => 0.13f - 0.08f * t, 8, (_, _) => CityLooks.Madder);
                g.Tube(new[] { V(0f, 0.98f, 0.18f), V(0f, 1.05f, 0.18f), V(0f, 1.13f, 0.18f) }, t => 0.035f + 0.03f * Mathf.Sin(Mathf.PI * t), 8, (_, _) => Bleached);
                break;
            case "a chair by the pump":
            case "a chair of white driftwood":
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
                break;
            case "a mountain of oakum":
                RigShapes.NetHeap(g, V(0f, 0f, 0.26f), 0.42f, 0.25f, 1f, 5, CityLooks.Stockfish);
                break;
            case "a crab's claw as long as an arm":
                Board(OldTar);
                g.Tube(new[] { V(-0.32f, 1.12f, 0.1f), V(-0.1f, 1.18f, 0.12f), V(0.12f, 1.36f, 0.12f), V(0.3f, 1.4f, 0.1f), V(0.38f, 1.32f, 0.1f) }, t => 0.05f + 0.07f * Mathf.Sin(Mathf.PI * Mathf.Min(1f, t * 1.15f)), 8, (_, _) => CityLooks.Madder);
                g.Tube(new[] { V(0.1f, 1.24f, 0.12f), V(0.26f, 1.22f, 0.12f), V(0.36f, 1.27f, 0.1f) }, t => 0.045f - 0.035f * t, 7, (_, _) => Bleached);
                break;
            case "a brass pump that has never leaked":
                Shelf(0.5f);
                g.Tube(new[] { V(0f, 0.53f, 0.2f), V(0f, 1.1f, 0.2f) }, _ => 0.1f, 11, (_, _) => Gilt);
                g.Tube(new[] { V(0f, 0.9f, 0.28f), V(0f, 0.92f, 0.42f), V(0f, 0.82f, 0.48f) }, _ => 0.035f, 7, (_, _) => Gilt);
                c.Spar(Fresh, V(0f, 1.16f, 0.2f), V(0.36f, 1.42f, 0.2f), 0.04f);
                break;
            case "a curtain of shells":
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
                break;
            case "an axe for the lashings":
                Board(Red);
                c.Spar(Fresh, V(-0.26f, 1.1f, 0.09f), V(0.2f, 1.36f, 0.09f), 0.045f);
                c.Box(Iron, V(0.24f, 1.34f, 0.09f), V(0.18f, 0.26f, 0.03f), Quaternion.Euler(0f, 0f, 30f));
                break;
            case "a chess set of bolts":
                Shelf(0.62f);
                for (int k = 0; k < 16; k++) c.Box(k % 2 == k / 4 % 2 ? Bleached : OldTar, V(-0.15f + 0.1f * (k % 4), 0.65f, 0.05f + 0.1f * (k / 4)), V(0.1f, 0.02f, 0.1f));
                for (int k = 0; k < 7; k++) c.Spar(k % 2 == 0 ? Iron : Gilt, V(-0.15f + 0.1f * (k % 4), 0.66f, 0.05f + 0.1f * (k * 3 % 4)), V(-0.15f + 0.1f * (k % 4), 0.76f, 0.05f + 0.1f * (k * 3 % 4)), 0.04f, 6);
                break;
            default:
                throw new ArgumentException($"{who.home} has {own}, which nobody has drawn");
        }
    });
}
