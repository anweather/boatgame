using UnityEngine;
using static IslandPlantPalette;

// What is low on home's hill and in its gardens (#202, -home-planted): bushes combed by the wind, sword grass with silver plumes, wood ferns, white ginger, the flowers of the path somebody waters; the stone at the top worn smooth by sitting, Kas's picking pole and its basket, fallen breadfruit, and the water that stands between the rows of taro.
public static partial class IslandPlantShapes
{
    static ForestShapes.Shape HillBush(int shape, Level level)
    {
        if (CutLeaves.On) return CutHillBush(shape, level);
        var b = new PlantBrush(35100 + shape * 37);
        for (int k = 0; k < By(level, 5, 2, 0); k++) b.Stem(V(b.U(-0.1f, 0.1f), -0.05f, -0.35f), V(b.U(-0.45f, 0.45f), 0.55f, b.U(-0.1f, 0.7f)), 0.03f, BentTwig);
        for (int k = 0; k < 4; k++)
        {
            float t = k / 3f;
            var at = V((k % 2 == 0 ? 0.24f : -0.26f) * (1f + 0.2f * shape), Mathf.Lerp(0.26f, 0.72f, t), Mathf.Lerp(-0.45f, 0.62f, t));
            var size = V(0.52f, 0.3f, 0.6f) * Mathf.Lerp(0.85f, 1.1f, t);
            b.Lump(at, size * By(level, 52, 66, 108) * 0.01f, By(level, 6, 5, 5), 2, BentDeep * (level == Level.Far ? 1f : 0.8f), Color.Lerp(BentDeep, BentLit, level == Level.Far ? 0.6f : 0.25f), 0.35f, 0.15f, 0.4f);
            if (level == Level.Far) continue;
            b.Leaves(at, size, By(level, 46, 12, 0), By(level, 24, 36, 0) * 0.01f, By(level, 13, 23, 0) * 0.01f, BentDeep, BentLit, 0.2f, 0.1f);
        }
        return b.Done(0.12f);
    }

    static ForestShapes.Shape SwordGrass(int shape, Level level)
    {
        var b = new PlantBrush(35500 + shape * 41);
        int blades = By(level, 20, 9, 5);
        for (int k = 0; k < blades; k++)
        {
            var w = PlantBrush.Way(k * 2.39996f, b.U(0.95f, 1.4f));
            b.Blade(V(b.U(-0.14f, 0.14f), 0f, b.U(-0.14f, 0.14f)), (w + V(0f, 0f, 0.35f)).normalized, b.U(0.95f, 1.45f), By(level, 26, 50, 95) * 0.001f, 1.1f, SwordLow, SwordTip, By(level, 4, 2, 1));
        }
        int plumes = shape == 2 ? 0 : By(level, 4 + shape, 3, 2);
        for (int k = 0; k < plumes; k++)
        {
            float a = k * 2.1f + shape;
            var foot = V(Mathf.Sin(a) * 0.1f, 0f, Mathf.Cos(a) * 0.1f);
            var neck = foot + V(Mathf.Sin(a) * 0.16f, b.U(1.25f, 1.6f), 0.28f);
            if (CutLeaves.On)
            {
                Silver(b, foot, neck - foot, (neck - foot).magnitude * 1.12f, By(level, 3, 1, 1));
                continue;
            }
            b.Stem(foot, neck, By(level, 7, 12, 20) * 0.001f, SwordTip, 0.8f, 0.8f);
            var silk = Color.Lerp(SwordPlume, SwordPlumeRose, b.U());
            for (int i = 0; i < By(level, 15, 4, 1); i++) b.Kite(neck - V(0f, 0.022f * i, 0.008f * i), V(b.U(-0.5f, 0.5f), b.U(0.3f, 1f), 0.8f), Vector3.up, By(level, 20, 30, 44) * 0.01f, By(level, 15, 50, 110) * 0.001f, silk * 0.9f, silk, 0.9f, 0.4f);
        }
        return b.Done(0.55f);
    }

    static ForestShapes.Shape WoodFern(int shape, Level level)
    {
        if (CutLeaves.On) return CutWoodFern(shape, level);
        var b = new PlantBrush(35900 + shape * 43);
        int fronds = By(level, 9, 6, 4), parts = By(level, 6, 1, 1);
        for (int f = 0; f < fronds; f++)
        {
            float a = f * 2.39996f + shape, length = b.U(0.7f, 1.05f);
            var way = PlantBrush.Way(a, b.U(0.85f, 1.3f));
            if (level != Level.Whole)
            {
                b.Blade(V(0f, 0f, 0f), way, length, By(level, 0, 17, 26) * 0.01f, 1.5f, FrondDeep, FrondLit, By(level, 0, 2, 1));
                continue;
            }
            var at = V(0f, 0f, 0f);
            float beat = b.U() * 6.28f;
            for (int k = 0; k < parts; k++)
            {
                var next = at + way * (length / parts);
                float t = (k + 1f) / parts, wide = 0.3f * Mathf.Sin(Mathf.PI * Mathf.Min(1f, 0.25f + t * 0.72f));
                way = (way + V(0f, -1.3f / parts, 0f)).normalized;
                var side = Vector3.Cross(way, Vector3.up).normalized;
                foreach (float s in new[] { -1f, 1f }) b.Kite(next, side * s + way * 0.5f, V(way.x * 0.2f, 1f, way.z * 0.2f), wide, 0.19f, FrondDeep, FrondLit, 0.35f, 0.15f);
                b.Stem(at, next, 0.009f, FrondDeep, t, beat * 0.02f);
                at = next;
            }
            b.Kite(at, way, Vector3.up, 0.2f, 0.09f, FrondDeep, FrondLit, 0.35f);
        }
        return b.Done(0.25f);
    }

    static ForestShapes.Shape Ginger(int shape, Level level)
    {
        if (CutLeaves.On) return CutGinger(shape, level);
        var b = new PlantBrush(36300 + shape * 47);
        int stalks = By(level, 6, 4, 3);
        for (int s = 0; s < stalks; s++)
        {
            float a = s * 2.39996f + shape, high = b.U(1f, 1.45f);
            var foot = V(Mathf.Sin(a) * 0.2f, 0f, Mathf.Cos(a) * 0.2f);
            var top = foot + V(Mathf.Sin(a) * 0.3f, high, Mathf.Cos(a) * 0.3f);
            b.Stem(foot, top, By(level, 13, 20, 28) * 0.001f, GingerDeep, 0.8f, 0.3f);
            int leaves = By(level, 8, 4, 2);
            for (int k = 0; k < leaves; k++)
            {
                float t = Mathf.Lerp(0.25f, 0.98f, k / (float)Mathf.Max(1, leaves - 1));
                var side = V(Mathf.Cos(a), 0.45f, -Mathf.Sin(a)) * (k % 2 == 0 ? 1f : -1f);
                side.y = 0.45f;
                b.Kite(Vector3.Lerp(foot, top, t), side, Vector3.up, By(level, 46, 58, 72) * 0.01f, By(level, 11, 18, 34) * 0.01f, GingerDeep, GingerLit, 0.4f, 0.3f);
            }
            if (s % 2 == shape || level == Level.Far && s > 0) continue;
            for (int k = 0; k < By(level, 7, 4, 2); k++) b.Kite(top + V(0f, 0.02f * k, 0f), PlantBrush.Way(k * 2.4f, b.U(0.4f, 1.2f)), Vector3.up, By(level, 13, 16, 22) * 0.01f, By(level, 7, 11, 18) * 0.01f, GingerThroat, GingerWhite, 0.2f, 0.1f);
        }
        return b.Done(0.3f);
    }

    static ForestShapes.Shape VergeFlower(int shape, Level level)
    {
        var b = new PlantBrush(36700 + shape * 53);
        for (int k = 0; k < By(level, 9, 5, 3); k++) b.Kite(V(b.U(-0.16f, 0.16f), 0f, b.U(-0.16f, 0.16f)), PlantBrush.Way(k * 2.4f, b.U(0.3f, 0.9f)), Vector3.up, 0.15f, By(level, 55, 80, 120) * 0.001f, VergeLeaf * 0.8f, VergeLeaf, 0.15f, 0.2f);
        if (shape == 2) return b.Done(0.2f);
        for (int k = 0; k < By(level, 7, 4, 2); k++)
        {
            float a = k * 2.39996f;
            var top = V(Mathf.Sin(a) * 0.05f * (k + 1), b.U(0.11f, 0.2f), Mathf.Cos(a) * 0.05f * (k + 1));
            if (level == Level.Whole) b.Stem(top - V(0f, 0.11f, 0f), top, 0.004f, VergeLeaf);
            b.Fan(top, V(Mathf.Sin(a) * 0.3f, 1f, Mathf.Cos(a) * 0.3f), By(level, 21, 27, 40) * 0.001f, 5, VergeYellow * 0.8f, shape == 0 ? VergeYellow : VergeWhite, 0.2f, 0.1f);
        }
        return b.Done(0.2f);
    }

    static ForestShapes.Shape SeatStone(int shape, Level level)
    {
        var b = new PlantBrush(37100);
        int round = By(level, 18, 10, 6);
        b.Stone(V(0f, 0.16f, 0f), V(0.98f, 0.34f, 0.5f), round, By(level, 6, 4, 2), SeatLow, SeatHigh, 0.1f);
        b.Stone(V(-0.95f, 0.1f, -0.25f), V(0.36f, 0.3f, 0.34f), By(level, 9, 6, 5), By(level, 4, 3, 2), SeatLow, SeatHigh, 0.24f);
        int first = b.shape.verts.Count;
        b.Corner(V(0.02f, 0.505f, 0.03f), Vector3.up, SeatWorn);
        for (int k = 0; k < round; k++)
        {
            float a = k * 2f * Mathf.PI / round;
            b.Corner(V(Mathf.Sin(a) * 0.62f, 0.5f - 0.02f * Mathf.Cos(2f * a), Mathf.Cos(a) * 0.32f), V(Mathf.Sin(a) * -0.12f, 1f, Mathf.Cos(a) * -0.12f).normalized, SeatWorn * 0.94f);
        }
        for (int k = 0; k < round; k++)
        {
            float a = k * 2f * Mathf.PI / round;
            b.Corner(V(Mathf.Sin(a) * 0.86f, 0.33f, Mathf.Cos(a) * 0.46f), V(Mathf.Sin(a), 1f, Mathf.Cos(a)).normalized, SeatHigh);
        }
        for (int k = 0; k < round; k++)
        {
            int next = (k + 1) % round;
            b.Tri(first, first + 1 + k, first + 1 + next);
            b.Tri(first + 1 + k, first + 1 + round + k, first + 1 + round + next);
            b.Tri(first + 1 + k, first + 1 + round + next, first + 1 + next);
        }
        return b.Done(0f);
    }

    static ForestShapes.Shape PickingPole(int shape, Level level)
    {
        var b = new PlantBrush(37500);
        Vector3 foot = V(0f, 0f, -0.9f), top = V(0.35f, 6.6f, 0.75f);
        b.Tube(new[] { foot, Vector3.Lerp(foot, top, 0.5f) + V(0f, 0f, -0.1f), top }, new[] { 0.045f, 0.035f, 0.02f }, By(level, 6, 4, 3), PoleCane * 0.8f, PoleCane);
        for (int k = 0; k < By(level, 9, 5, 3); k++) b.Kite(top, V(Mathf.Sin(k * 0.7f), -1.1f, Mathf.Cos(k * 0.7f)), V(0f, 0.6f, 1f).normalized, 0.42f, 0.12f, PoleNet, PoleNet * 0.8f, 0.4f, 0f);
        int sides = By(level, 11, 7, 5);
        b.Tube(new[] { V(0.9f, -0.02f, -0.5f), V(0.9f, 0.2f, -0.5f), V(0.9f, 0.4f, -0.5f) }, new[] { 0.2f, 0.28f, 0.3f }, sides, PoleCane * 0.6f, PoleCane * 0.9f, 0.08f);
        for (int k = 0; k < By(level, 5, 3, 2); k++) b.Lump(V(0.9f + 0.13f * Mathf.Sin(k * 2.4f), 0.4f, -0.5f + 0.13f * Mathf.Cos(k * 2.4f)), V(0.12f, 0.13f, 0.12f), By(level, 6, 5, 4), 2, BreadFruit * 0.75f, BreadFruit, 0.05f);
        return b.Done(0f);
    }

    static ForestShapes.Shape FallenFruit(int shape, Level level)
    {
        var b = new PlantBrush(37900 + shape * 59);
        for (int k = 0; k < By(level, 3, 2, 1); k++)
        {
            float a = k * 2.39996f + shape, r = 0.3f * k;
            b.Lump(V(Mathf.Sin(a) * r, 0.09f, Mathf.Cos(a) * r), V(0.13f, 0.12f, 0.13f), By(level, 7, 5, 4), By(level, 4, 2, 2), BreadFruitOld * 0.6f, k == shape ? BreadFruitOld : BreadFruit, 0.12f);
        }
        for (int k = 0; k < By(level, 5, 2, 1); k++)
        {
            float a = k * 1.9f + 0.8f + shape;
            b.Kite(V(Mathf.Sin(a) * 0.4f, 0.03f, Mathf.Cos(a) * 0.4f), V(Mathf.Cos(a * 2f), 0.08f, Mathf.Sin(a * 2f)), Vector3.up, b.U(0.5f, 0.75f), 0.3f, BladeDead * 0.8f, BreadFruitOld, 0f, 0.05f);
        }
        return b.Done(0f);
    }

    static ForestShapes.Shape RowWater(int shape, Level level)
    {
        var b = new PlantBrush(38300 + shape * 61);
        const float half = 0.99f;
        int parts = By(level, 6, 2, 1), over = level == Level.Whole ? 3 : 1;
        var bank = Color.Lerp(RowPool, new Color(0.05f, 0.03f, 0.012f, 0f), 0.75f);
        var was = new int[over + 1];
        for (int k = 0; k <= parts; k++)
        {
            float t = k / (float)parts, z = Mathf.Lerp(-half, half, t), wide = 0.23f + (k == 0 || k == parts ? 0f : b.U(-0.08f, 0.07f)), aside = k == 0 || k == parts ? 0f : b.U(-0.05f, 0.05f);
            var c = Color.Lerp(RowPool * 0.7f, RowSky, k == 0 || k == parts ? 0.25f : b.U(0f, 0.6f));
            for (int i = 0; i <= over; i++)
            {
                float x = 2f * i / over - 1f;
                int at = b.Corner(V(aside + wide * (over == 1 ? x : x * (i is 1 or 2 ? 1.6f : 1f)), 0f, z), Vector3.up, over > 1 && i is 0 or 3 ? bank : c);
                if (k > 0 && i > 0)
                {
                    b.Tri(was[i - 1], at - 1, was[i]);
                    b.Tri(was[i], at - 1, at);
                }
                if (i > 0) was[i - 1] = at - 1;
                if (i == over) was[i] = at;
            }
        }
        return b.Done(0f);
    }
}
