using System;
using UnityEngine;

// The pine island's plants with a drawn edge (#1709, IslandPlantShapesLeafed): the pine of the sea's edge, its trunk bent and bent back and bare below, dead boughs where the light went, and flat clouds of needles above with sky between them; the birch with its hanging twigs; bracken, a frond a card; and what creeps over a steep bank and hangs from its broken edge.
public static partial class IslandPlantShapes
{
    static ForestShapes.Shape ShorePine(int shape, Level level, LeafSheet sheet)
    {
        var l = new LeafBrush(14100 + shape * 37, sheet);
        var b = l.b;
        float high = shape == 0 ? 13.5f : shape == 1 ? 11.5f : 15f, side = shape == 1 ? -1f : 1f, bend = shape == 2 ? 0.75f : 1.25f;
        var line = new[] { V(0f, -0.8f, 0f), V(0.05f * side, high * 0.13f, 0.03f), V(0.75f * bend * side, high * 0.34f, 0.2f), V(1.05f * bend * side, high * 0.55f, -0.1f), V(0.45f * bend * side, high * 0.76f, -0.35f), V(0.1f * side, high * 0.93f, 0f) };
        l.Trunk(LeafPicture.PineBark, line, new[] { 0.44f, 0.3f, 0.25f, 0.2f, 0.13f, 0.05f }, By(level, 12, 6, 3), By(level, 9, 5, 3), 0f, 0.5f, 0.85f, 0.35f, 4, 0.2f);
        for (int k = 0; k < By(level, 5, 3, 0); k++) l.Fin(LeafPicture.PineBark, Round(k * 2.39996f + shape), b.U(0.55f, 0.85f), b.U(0.35f, 0.7f), 0.36f, 0.7f);
        int pads = By(level, 12, 10, 6);
        for (int k = 0; k < pads; k++)
        {
            float t = k / (pads - 1f), a = k * 2.39996f + shape * 1.7f, up = Mathf.Lerp(0.56f, 0.95f, Mathf.Pow(t, 0.85f));
            bool crown = k == pads - 1;
            float reach = crown ? 0.15f : Mathf.Lerp(3.1f, 1.1f, t) * (0.72f + 0.42f * Mathf.Abs(Mathf.Sin(k * 1.7f + shape))), r = Mathf.Lerp(1.75f, 1.35f, t) * b.U(0.85f, 1.15f) * By(level, 100, 108, 135) * 0.01f;
            var from = LeafBrush.On(line, up - 0.05f);
            var at = LeafBrush.On(line, up) + Round(a) * reach + V(0f, crown ? 0.15f : 0.5f, 0f);
            at.y = Mathf.Min(at.y, high - 0.55f);
            if (level != Level.Far && !crown) l.Bough(LeafPicture.PineBark, from, at - V(0f, 0.32f, 0f), By(level, 85, 85, 0) * 0.001f, 0.03f, By(level, 5, 3, 0), 0.22f, 0f, 0.3f, 0.5f, By(level, 2, 1, 1));
            l.Pad(LeafPicture.PineCloud, LeafPicture.PineBough, at, V(r, r * 0.5f, r), By(level, 3, 2, 2), By(level, 4, 2, 0), level == Level.Whole, a, 0.3f, 0.3f);
        }
        for (int k = 0; k < By(level, 7, 3, 0); k++)
        {
            float a = k * 2.2f + shape, up = b.U(0.26f, 0.55f), lng = b.U(0.5f, 1.7f);
            var from = LeafBrush.On(line, up);
            var elbow = from + Round(a) * (lng * 0.6f) + V(0f, lng * b.U(-0.25f, 0.2f), 0f);
            l.Bough(LeafPicture.PineBark, from, elbow, 0.045f, 0.026f, 3, 0f, 0.02f, 0.16f, 0.35f);
            if (level == Level.Whole) l.Bough(LeafPicture.PineBark, elbow, elbow + Round(a + b.U(-0.8f, 0.8f)) * (lng * 0.5f) - V(0f, lng * b.U(0f, 0.35f), 0f), 0.026f, 0.006f, 3, 0f, 0.02f, 0.16f, 0.35f);
        }
        return l.Done(0.32f);
    }

    static ForestShapes.Shape LeafedBirch(int shape, Level level, LeafSheet sheet)
    {
        var l = new LeafBrush(14500 + shape * 41, sheet);
        var b = l.b;
        float high = shape == 0 ? 8f : shape == 1 ? 6.6f : 9f, lean = 0.5f * (shape - 1) + 0.3f;
        var line = new[] { V(0f, -0.5f, 0f), V(lean * 0.2f, high * 0.3f, 0.05f), V(lean * 0.6f, high * 0.65f, 0f), V(lean, high * 0.95f, 0f) };
        l.Trunk(LeafPicture.PineBark, line, new[] { 0.17f, 0.12f, 0.075f, 0.02f }, By(level, 7, 4, 2), By(level, 7, 4, 3), 0.52f, 0.76f, 0.95f);
        int sprays = By(level, 22, 12, 5);
        var lit = LeafBrush.Under(V(lean * 0.7f, high * 0.7f, 0f), V(1.9f, high * 0.36f, 1.9f), 0.45f, 0.35f);
        for (int k = 0; k < sprays; k++)
        {
            float t = Mathf.Lerp(0.36f, 0.97f, k / (sprays - 1f)), a = k * 2.39996f + shape, reach = Mathf.Lerp(1.15f, 0.1f, (t - 0.36f) / 0.61f) * b.U(0.7f, 1.1f);
            var trunk = LeafBrush.On(line, t);
            var at = trunk + Round(a) * reach * 0.6f + V(0f, reach * 0.5f, 0f);
            if (level != Level.Far && k % 2 == 0 && reach > 0.3f) l.Bough(LeafPicture.PineBark, trunk, at, 0.026f, 0.012f, 3, 0f, 0.52f, 0.76f, 0.7f);
            float size = By(level, 170, 215, 330) * 0.01f * b.U(0.85f, 1.12f) * Mathf.Lerp(1.05f, 0.75f, (t - 0.36f) / 0.61f);
            var way = level == Level.Far ? V(0f, 1f, 0f) : Round(a) + V(0f, b.U(-0.5f, 0.65f) + (t > 0.85f ? 1f : 0f), 0f);
            l.Card(LeafPicture.Birch, at - way.normalized * (size * (level == Level.Far ? 0.5f : 0.12f)), way, level == Level.Far ? Round(a + 1.57f) : V(b.U(-1f, 1f), 0.5f, b.U(-1f, 1f)), size, size * 0.95f, lit, 0.09f, 0.7f, level == Level.Whole);
        }
        return l.Done(0.45f);
    }

    static ForestShapes.Shape LeafedBracken(int shape, Level level, LeafSheet sheet)
    {
        var l = new LeafBrush(2100 + shape * 47, sheet);
        var b = l.b;
        var lit = LeafBrush.Under(V(0f, 0.2f, 0f), V(0.9f, 0.7f, 0.9f), 0.4f, 1.1f);
        int fronds = By(level, 9, 7, 4);
        for (int f = 0; f < fronds; f++)
        {
            float a = f * 2.39996f + shape, lng = b.U(0.95f, 1.3f) * By(level, 100, 108, 125) * 0.01f, rise = b.U(1.1f, 2.1f);
            var w = Round(a);
l.tint = new Color(1f, 1f, 1f, 1f) * b.U(0.8f, 1.1f);
            Frond(l, LeafPicture.Bracken, w * 0.05f - V(0f, 0.06f, 0f), (w + V(0f, rise, 0f)).normalized, w, lng, lng * By(level, 74, 78, 100) * 0.01f, By(level, 4, 2, 1), By(level, 150, 150, 60) * 0.01f, lit, 0.5f);
        }
        return l.Done(0.4f);
    }

    static ForestShapes.Shape BankCreeper(int shape, Level level, LeafSheet sheet)
    {
        var l = new LeafBrush(61500 + shape * 367, sheet);
        var b = l.b;
        LeafBrush.Lit lit = p => (V(p.x * 0.18f, 1f, 0.1f).normalized, Mathf.Clamp01(0.6f + 1.6f * p.y));
        var picture = sheet == LeafSheet.Dry ? LeafPicture.DryCreeper : LeafPicture.Creeper;
        int cards = By(level, 12, 6, 2);
        for (int k = 0; k < cards; k++)
        {
            float t = (k + 0.5f) / cards, z = Mathf.Lerp(1.2f, -1.1f, t), lng = b.U(0.85f, 1.25f) * By(level, 100, 118, 190) * 0.01f;
            float x = level == Level.Far ? 0f : b.U(-0.95f, 0.95f) * (1.1f - 0.3f * Mathf.Abs(t - 0.4f));
            l.Card(picture, V(x, 0.03f + 0.03f * (k % 3), z - lng * 0.35f), V(b.U(-0.5f, 0.5f), b.U(-0.06f, 0.1f), 1f), V(b.U(-0.5f, 0.5f), 1f, b.U(-0.2f, 0.2f)), lng, lng * By(level, 95, 105, 135) * 0.01f, lit, 0.09f, 0.18f, level == Level.Whole);
        }
        return l.Done(0.05f);
    }

    static ForestShapes.Shape LeafedRoots(int shape, Level level, LeafSheet sheet)
    {
        var l = new LeafBrush(60900 + shape * 359, sheet);
        var b = l.b;
        var bark = Array.Find(IslandLeaves.On(sheet), p => p is LeafPicture.PineBark or LeafPicture.JungleBark or LeafPicture.MangleBark or LeafPicture.OakBark or LeafPicture.DryBark);
        var picture = sheet == LeafSheet.Dry ? LeafPicture.DryCreeper : LeafPicture.Creeper;
        for (int k = 0; k < By(level, 10, 5, 0); k++)
        {
            float x = Mathf.Lerp(-1.25f, 1.25f, (k + 0.5f) / By(level, 10, 5, 1)) + b.U(-0.12f, 0.12f), lng = b.U(0.6f, 2.2f), thick = b.U(0.014f, 0.034f);
            l.Trunk(bark, new[] { V(x * 0.8f, 0.02f, -0.4f), V(x, b.U(0.12f, 0.24f), 0.15f), V(x + b.U(-0.2f, 0.2f), 0.09f, lng * 0.6f), V(x + b.U(-0.4f, 0.4f), 0.02f, lng) }, new[] { thick, thick, thick * 0.7f, thick * 0.2f }, By(level, 5, 3, 1), 3, 0.02f, 0.3f, 0.5f);
        }
        LeafBrush.Lit lit = p => (V(p.x * 0.2f, 1f, 0.35f).normalized, Mathf.Clamp01(0.55f + 1.4f * p.y));
        for (int k = 0; k < By(level, 6, 4, 2); k++)
        {
            float x = Mathf.Lerp(-1.15f, 1.15f, (k + 0.5f) / By(level, 6, 4, 2)), lng = b.U(0.8f, 1.25f) * By(level, 100, 110, 160) * 0.01f;
            l.Card(picture, V(x, 0.03f, -0.55f), V(b.U(-0.4f, 0.4f), b.U(0.3f, 0.9f), 0.9f), V(b.U(-0.4f, 0.4f), 1f, -0.4f), lng, lng, lit, 0.12f, 0.25f, level == Level.Whole);
        }
        return l.Done(0.05f);
    }

    static ForestShapes.Shape LeafedLedge(int shape, Level level, LeafSheet sheet)
    {
        var l = new LeafBrush(60300 + shape * 353, sheet);
        var b = l.b;
        LeafBrush.Lit lit = p => (V(p.x * 0.3f, 1f, 0.45f).normalized, Mathf.Clamp01(0.5f + 0.6f * p.y));
        var turf = sheet == LeafSheet.Dry ? LeafPicture.DryCreeper : LeafPicture.Creeper;
        for (int k = 0; k < By(level, 5, 3, 1); k++) l.Card(turf, V(level == Level.Far ? 0f : b.U(-0.8f, 0.8f), 0.04f + 0.04f * k, -0.75f), V(b.U(-0.4f, 0.4f), b.U(0.05f, 0.35f), 1f), V(b.U(-0.4f, 0.4f), 1f, 0f), b.U(1.2f, 1.6f) * By(level, 100, 115, 140) * 0.01f, b.U(1.2f, 1.6f) * By(level, 100, 115, 160) * 0.01f, lit, 0.16f, 0.2f, level == Level.Whole);
        for (int k = 0; k < By(level, 8, 4, 2); k++)
        {
            float a = k * 2.39996f, lng = b.U(0.7f, 1.15f) * By(level, 100, 115, 130) * 0.01f;
            l.Card(LeafPicture.Bracken, V(b.U(-0.7f, 0.7f), 0.02f, b.U(-0.4f, 0.2f)), Round(a) * 0.8f + V(0f, b.U(0.5f, 1.1f), 0.7f), V(-Mathf.Sin(a), 1.2f, -Mathf.Cos(a)), lng, lng * 1.1f, lit, 0.16f, 0.45f, level == Level.Whole);
        }
        return l.Done(0.05f);
    }

    static ForestShapes.Shape LeafedCotton(int shape, Level level, LeafSheet sheet)
    {
        var l = new LeafBrush(15700 + shape * 53, sheet);
        var b = l.b;
        int stems = By(level, 10, 6, 4);
        for (int k = 0; k < stems; k++)
        {
            float a = k * 2.39996f, r = 0.65f * Mathf.Sqrt((k + b.U()) / stems), high = b.U(0.42f, 0.66f), half = high * By(level, 130, 160, 210) * 0.001f;
            Vector3 foot = Round(a) * r - V(0f, 0.03f, 0f), side = Round(b.U() * 6.28f) * half, top = foot + V(b.U(-0.12f, 0.12f), high, b.U(-0.12f, 0.12f));
            l.Strip(LeafPicture.PineBark, foot, top, side, 0.785f, 0.995f, Vector3.up, 0.9f, 0.7f);
        }
        return l.Done(0.4f);
    }
}
