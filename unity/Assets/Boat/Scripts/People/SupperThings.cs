using UnityEngine;
using static PersonThings;

// What stands in the middle of a supper out of doors (#595), one shape a place, laid by whoever draws it: over the fire (SupperLaid.Fire) a ring of stones, crossed logs and a pot hung from three poles, with a cloth on the ground beside it for the bread, the jug and the people's own dish; a household's cloth alone with its pot on it (Cloth); or a long table on trestles with a bench on either side (Table). Ahead of it, +z, is the gap in the ring where the cloth lies. The bread and the dish are the people's own, a row a wardrobe in Resources/CityFolk/suppers.txt (SupperFood). In the colours of what people hold, so that one material draws all of it. The flames are not in it.
public enum SupperLaid { Fire, Cloth, Table }

public enum SupperBread { Loaves, Flatbreads, Biscuits, Parcels }

public enum SupperDish { Platter, Fishes, Cheese, Dumplings, Crabs, Stew, Eggs, FishAndFruit }

public readonly struct SupperFood
{
    public const string File = "CityFolk/suppers";

    public readonly SupperBread bread;
    public readonly SupperDish dish;

    public SupperFood(SupperBread bread, SupperDish dish) => (this.bread, this.dish) = (bread, dish);

    public static SupperFood Of(string told, string city)
    {
        foreach (string line in told.Split('\n'))
        {
            var row = line.TrimEnd('\r').Split('\t');
            if (row.Length == 3 && row[0] == city) return new SupperFood((SupperBread)System.Enum.Parse(typeof(SupperBread), row[1]), (SupperDish)System.Enum.Parse(typeof(SupperDish), row[2]));
        }
        return default;
    }
}

public static class SupperThings
{
    public const int Most = 1000;
    public const float PotHigh = 0.46f, BoardHigh = 0.72f, BenchHigh = 0.43f, BenchOff = 0.66f, BoardHalf = 1.35f, ClothOff = 1.02f, CookAt = -35f, LogsHigh = 0.13f;

    public static HeldShape Of(SupperLaid kind, SupperFood own, int seed, bool served)
    {
        var s = new HeldShape();
        switch (kind)
        {
            case SupperLaid.Fire:
                Hearth(s, seed);
                Cloth(s, new Vector3(0f, 0f, ClothOff), 0.42f, 0.3f, own, seed, served);
                break;
            case SupperLaid.Cloth:
                Cloth(s, Vector3.zero, 0.36f, 0.36f, own, seed, served);
                Pot(s, new Vector3(-0.14f, 0.02f, 0.12f), 0.8f);
                break;
            default:
                Table(s, own, seed, served);
                break;
        }
        return s;
    }

    static float U(int seed, int k) => Seeded.Unit(seed, k, 5951);

    static void Pot(HeldShape s, Vector3 at, float size) => s.Bowl(at, 0.105f * size, 0.165f * size, 0.2f * size, 10, iron, dark, food, 0.78f);

    static void Hearth(HeldShape s, int seed)
    {
        const int stones = 9;
        for (int i = 0; i < stones; i++)
        {
            float a = 2f * Mathf.PI * (i + 0.3f * U(seed, i)) / stones, big = 0.075f + 0.03f * U(seed, i + 20);
            s.Tube(new Vector3(Mathf.Sin(a) * 0.36f, -0.03f, Mathf.Cos(a) * 0.36f), new Vector3(Mathf.Sin(a) * 0.35f, big * 1.25f, Mathf.Cos(a) * 0.35f), big * 1.15f, big * 0.6f, 5, i % 3 == 0 ? iron : clay, false);
        }
        for (int i = 0; i < 4; i++)
        {
            float a = Mathf.PI * (i + 0.25f * U(seed, i + 40)) / 4f;
            var way = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * 0.27f;
            s.Tube(way + Vector3.up * (0.03f + 0.03f * (i % 2)), -way + Vector3.up * (0.09f + 0.02f * i), 0.034f, 0.03f, 5, i % 2 == 0 ? dark : wood);
        }
        s.Tube(Vector3.up * 0.015f, Vector3.up * 0.035f, 0.24f, 0.2f, 9, ember, false);
        var top = new Vector3(0f, 1.18f, 0f);
        for (int i = 0; i < 3; i++)
        {
            float a = CookAt * Mathf.Deg2Rad + 2f * Mathf.PI * (i + 0.5f) / 3f;
            s.Tube(new Vector3(Mathf.Sin(a) * 0.52f, 0f, Mathf.Cos(a) * 0.52f), top + new Vector3(Mathf.Sin(a), 0.5f, Mathf.Cos(a)) * -0.05f + Vector3.up * 0.07f, 0.02f, 0.016f, 4, wood, false);
        }
        s.Tube(top, Vector3.up * (PotHigh + 0.2f), 0.007f, 0.007f, 3, iron, false, false);
        Pot(s, Vector3.up * PotHigh, 1f);
    }

    static void Cloth(HeldShape s, Vector3 at, float wide, float deep, SupperFood own, int seed, bool served)
    {
        const int across = 4;
        float turn = 0.25f * (U(seed, 61) - 0.5f), sin = Mathf.Sin(turn), cos = Mathf.Cos(turn);
        Vector3 On(float x, float z, float up) => at + new Vector3(x * cos + z * sin, up, z * cos - x * sin);
        Vector3 Lies(int i, int j)
        {
            bool edge = i is 0 or across || j is 0 or across;
            return On(wide * (2f * i / across - 1f + (edge ? 0.06f * (U(seed, 70 + i * 5 + j) - 0.5f) : 0f)), deep * (2f * j / across - 1f), 0.012f + (edge ? 0f : 0.012f * U(seed, 100 + i * 5 + j)));
        }
        for (int i = 0; i < across; i++)
            for (int j = 0; j < across; j++)
            {
                var colour = i == 0 || i == across - 1 ? straw : sail;
                s.Face(Lies(i, j), Lies(i + 1, j + 1), Lies(i + 1, j), colour);
                s.Face(Lies(i, j), Lies(i, j + 1), Lies(i + 1, j + 1), colour);
            }
        Jug(s, On(wide * 0.62f, deep * 0.5f, 0.02f));
        Bread(s, On(-wide * 0.5f, -deep * 0.35f, 0.02f), own, seed);
        Dish(s, On(wide * 0.12f, -deep * 0.2f, 0.02f), own, served);
        if (served) return;
        for (int i = 0; i < 3; i++) s.Tube(On(-wide * 0.6f, deep * 0.5f, 0.02f + 0.028f * i), On(-wide * 0.6f, deep * 0.5f, 0.06f + 0.028f * i), 0.045f, 0.075f, 8, wood, false, i == 2);
    }

    static void Jug(HeldShape s, Vector3 at)
    {
        var up = Vector3.up;
        s.Tube(at, at + up * 0.09f, 0.055f, 0.085f, 8, clay, false, false).Tube(at + up * 0.09f, at + up * 0.19f, 0.085f, 0.045f, 8, clay, false, false).Tube(at + up * 0.19f, at + up * 0.235f, 0.045f, 0.055f, 8, clay, false, false).Tube(at + up * 0.215f, at + up * 0.216f, 0.05f, 0.05f, 6, dark, false);
        s.Tube(at + new Vector3(0.08f, 0.1f, 0f), at + new Vector3(0.12f, 0.17f, 0f), 0.011f, 0.011f, 4, clay, false, false).Tube(at + new Vector3(0.12f, 0.17f, 0f), at + new Vector3(0.05f, 0.21f, 0f), 0.011f, 0.011f, 4, clay, false, false);
    }

    static void Loaf(HeldShape s, Vector3 at, float wide, float high) => s.Tube(at, at + Vector3.up * high * 0.6f, wide, wide * 0.93f, 9, wood, false, false).Tube(at + Vector3.up * high * 0.6f, at + Vector3.up * high, wide * 0.93f, wide * 0.5f, 9, straw, false);

    static void Bread(HeldShape s, Vector3 at, SupperFood own, int seed)
    {
        switch (own.bread)
        {
            case SupperBread.Flatbreads:
                for (int i = 0; i < 4; i++) s.Tube(at + new Vector3(0.012f * (U(seed, 130 + i) - 0.5f), 0.016f * i, 0.012f * (U(seed, 140 + i) - 0.5f)), at + Vector3.up * (0.013f + 0.016f * i), 0.115f, 0.11f, 10, i % 2 == 0 ? straw : pale, false);
                break;
            case SupperBread.Parcels:
                for (int i = 0; i < 5; i++) s.Ball(at + new Vector3(0.075f * Mathf.Sin(i * 1.26f), 0.032f, 0.075f * Mathf.Cos(i * 1.26f)), new Vector3(0.05f, 0.032f, 0.034f), leaf, 5);
                break;
            case SupperBread.Biscuits:
                for (int i = 0; i < 6; i++) Box(s, at + new Vector3(0.05f * (i % 2) + 0.01f * i, 0.014f + 0.024f * (i / 2), 0.02f * (U(seed, 150 + i) - 0.5f)), new Vector3(0.05f, 0.01f, 0.05f), pale);
                break;
            default:
                Loaf(s, at, 0.11f, 0.09f);
                Loaf(s, at + new Vector3(0.05f, 0f, 0.17f), 0.085f, 0.075f);
                break;
        }
    }

    static HeldShape Box(HeldShape s, Vector3 at, Vector3 half, Color32 colour) => ThingsInTown.Box(s, at, half, colour);

    static void Dish(HeldShape s, Vector3 at, SupperFood own, bool served)
    {
        var up = Vector3.up;
        void Board() => Box(s, at + up * 0.012f, new Vector3(0.17f, 0.012f, 0.1f), pale);
        void Platter(Color32 of) => s.Tube(at, at + up * 0.03f, 0.1f, 0.15f, 9, of, false, false).Tube(at + up * 0.02f, at + up * 0.022f, 0.13f, 0.13f, 8, dark, false);
        int left = served ? 1 : 3;
        switch (own.dish)
        {
            case SupperDish.Fishes:
                Board();
                for (int i = 0; i < left; i++) s.Tube(at + new Vector3(-0.14f, 0.045f, 0.055f * (i - 1)), at + new Vector3(0.02f, 0.05f, 0.055f * (i - 1)), 0.012f, 0.03f, 5, fish, false, false).Tube(at + new Vector3(0.02f, 0.05f, 0.055f * (i - 1)), at + new Vector3(0.13f, 0.045f, 0.055f * (i - 1)), 0.03f, 0.01f, 5, fish, false);
                break;
            case SupperDish.Cheese:
                Board();
                s.Tube(at + new Vector3(-0.05f, 0.024f, 0f), at + new Vector3(-0.05f, 0.09f, 0f), 0.085f, 0.085f, 11, food, false);
                for (int i = 0; i < left; i++) s.Ball(at + new Vector3(0.09f + 0.02f * (i % 2), 0.052f, 0.05f * (i - 1)), Vector3.one * 0.032f, fruit, 6);
                break;
            case SupperDish.Dumplings:
                s.Tube(at, at + up * 0.06f, 0.15f, 0.155f, 10, straw, false, false).Tube(at + up * 0.045f, at + up * 0.046f, 0.15f, 0.15f, 9, hemp, false);
                for (int i = 0; i < left * 2; i++) s.Ball(at + new Vector3(0.082f * Mathf.Sin(i * 1.05f), 0.065f, 0.082f * Mathf.Cos(i * 1.05f)), new Vector3(0.04f, 0.03f, 0.04f), sail, 6);
                break;
            case SupperDish.Crabs:
                Platter(leaf);
                for (int i = 0; i < left; i++)
                {
                    var on = at + new Vector3(0.07f * Mathf.Sin(i * 2.1f), 0.045f, 0.07f * Mathf.Cos(i * 2.1f));
                    s.Ball(on, new Vector3(0.045f, 0.022f, 0.034f), ember, 6);
                    foreach (float x in new[] { -1f, 1f }) s.Tube(on + new Vector3(x * 0.04f, 0f, 0.01f), on + new Vector3(x * 0.062f, 0.004f, 0.05f), 0.011f, 0.007f, 3, ember);
                }
                break;
            case SupperDish.Stew:
                Pot(s, at, 0.85f);
                break;
            case SupperDish.Eggs:
                s.Tube(at, at + up * 0.07f, 0.1f, 0.15f, 9, straw, false, false).Tube(at + up * 0.045f, at + up * 0.046f, 0.125f, 0.125f, 8, hemp, false);
                for (int i = 0; i < left * 2 - 1; i++) s.Ball(at + new Vector3(0.07f * Mathf.Sin(i * 1.26f), 0.068f, 0.07f * Mathf.Cos(i * 1.26f)), new Vector3(0.03f, 0.027f, 0.038f), shell, 5);
                break;
            case SupperDish.FishAndFruit:
                Platter(wood);
                s.Tube(at + new Vector3(-0.09f, 0.045f, 0.02f), at + new Vector3(0.08f, 0.05f, -0.02f), 0.014f, 0.034f, 5, fish, false);
                for (int i = 0; i < left; i++) s.Ball(at + new Vector3(-0.05f + 0.05f * i, 0.05f, 0.075f), new Vector3(0.028f, 0.028f, 0.028f), fruit, 6);
                break;
            default:
                Platter(clay);
                for (int i = 0; i < left * 2; i++) s.Ball(at + new Vector3(0.07f * Mathf.Sin(i * 1.05f), 0.045f, 0.07f * Mathf.Cos(i * 1.05f)), new Vector3(0.036f, 0.026f, 0.036f), i % 2 == 0 ? food : fruit, 5);
                break;
        }
    }

    static void Table(HeldShape s, SupperFood own, int seed, bool served)
    {
        for (int i = 0; i < 3; i++) Box(s, new Vector3(0f, BoardHigh - 0.02f, 0.235f * (i - 1)), new Vector3(BoardHalf, 0.02f, 0.115f), i == 1 ? wood : pale);
        foreach (float x in new[] { -0.95f, 0.95f })
        {
            Box(s, new Vector3(x, BoardHigh - 0.075f, 0f), new Vector3(0.035f, 0.035f, 0.33f), wood);
            foreach (float z in new[] { -0.26f, 0.26f }) s.Tube(new Vector3(x, BoardHigh - 0.1f, z), new Vector3(x + 0.05f * Mathf.Sign(x), 0f, z * 1.2f), 0.026f, 0.026f, 4, wood, false, false);
        }
        foreach (float z in new[] { -BenchOff, BenchOff })
        {
            Box(s, new Vector3(0f, BenchHigh - 0.022f, z), new Vector3(BoardHalf - 0.05f, 0.022f, 0.13f), pale);
            foreach (float x in new[] { -1.05f, 1.05f }) Box(s, new Vector3(x, BenchHigh * 0.5f - 0.022f, z), new Vector3(0.03f, BenchHigh * 0.5f - 0.02f, 0.11f), wood);
        }
        var top = Vector3.up * BoardHigh;
        Jug(s, top + new Vector3(-0.3f, 0f, 0.08f));
        Jug(s, top + new Vector3(0.95f, 0f, -0.06f));
        Bread(s, top + new Vector3(-0.72f, 0f, -0.02f), own, seed);
        Dish(s, top + new Vector3(0.1f, 0f, -0.02f), own, served);
        Dish(s, top + new Vector3(0.62f, 0f, 0.06f), own, served);
    }
}
