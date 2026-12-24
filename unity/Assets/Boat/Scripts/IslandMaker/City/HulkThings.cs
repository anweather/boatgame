using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What stands in the hulk landing's homes (docs/design/studies/city-from-ground/quarters/hulks/inside/README.md), each a box on the floor and the way it is drawn: bunks built into a ship's side with a board to keep a sleeper in, hammocks, a table hung on four ropes so it stays level when the hull does not, a galley stove on a bed of sand, shelves with a rail to them, a chest lashed to a ring, oilskins on pegs. Nothing stands loose, for the city rides the waves.
public static class HulkThings
{
    public const string Plank = RigShapes.Plank, OldPlank = RigShapes.OldPlank, Fresh = RigShapes.Fresh, Tar = RigShapes.Tar, OldTar = RigShapes.OldTar, Brown = RigShapes.Brown, Weed = RigShapes.Weed, Iron = RigShapes.Iron, Red = RigShapes.Red, Bleached = RigShapes.Bleached, Gilt = RigShapes.Gilt;
    public const string Linen = CityLooks.Linen, Cob = CityLooks.Cob, Smoked = CityLooks.Smoked, Rope = CityLooks.Rope;

    public static Vector3 V(float x, float y, float z) => new(x, y, z);

    public static Quaternion Yaw(float d) => Quaternion.Euler(0f, d, 0f);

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

    public static HulkThing Work(HulkTrade trade) => HulkWorkThings.Work(trade);

    public static HulkThing Own(HulkHousehold who) => HulkOwnThings.Own(who);
}
