using System;
using UnityEngine;
using static IslandPlantPalette;

// The third sheet of the cut leaves' pictures (#1709): bamboo's narrow hanging leaves, ironwood's needles, croton in all its colours, the silver rosettes of the beach's heliotrope, the broad-tipped leaves of naupaka, almond and frangipani; and what stands alone: two stalks of ginger, the long blades of the pandanus with silver plumes, and curtains of moss.
public sealed partial class SprayPaint
{
    void Shore(LeafSpray spray)
    {
        switch (spray)
        {
            case LeafSpray.CaneLeaf: Shoots(new TwigLook { deep = CaneLeafDeep * 0.45f, lit = CaneLeafLit * 0.85f, fresh = CaneLeafLit, bark = CaneDeep, shoots = 6, joints = 5, least = 90f, most = 150f, half = 0.095f, freshShare = 0.1f, spread = 1.05f }); break;
            case LeafSpray.Needles: Needles(); break;
            case LeafSpray.CrotonLeaf:
                Color gold = Look(CityLooks.FlameGold), red = Look(CityLooks.FlameDeep), green = Look(CityLooks.Leaf);
                Shoots(new TwigLook { deep = green * 0.8f, lit = gold * 0.8f, fresh = gold, bark = HillBark, shoots = 7, joints = 6, least = 60f, most = 96f, half = 0.2f, freshShare = 0.2f, spread = 1.05f, mixed = new[] { green, green * 1.4f, new Color(0.55f, 0.48f, 0.06f), new Color(0.6f, 0.4f, 0.05f), Color.Lerp(gold, red, 0.4f), red * 0.8f } });
                break;
            case LeafSpray.SilverLeaf: Shoots(new TwigLook { deep = new Color(0.12f, 0.2f, 0.11f), lit = new Color(0.4f, 0.52f, 0.34f), fresh = new Color(0.52f, 0.62f, 0.42f), bark = BreadBark, shoots = 6, joints = 5, least = 52f, most = 82f, half = 0.26f, lobes = 0.9f, freshShare = 0.2f, spread = 1.05f }); break;
            case LeafSpray.Rosettes: Shoots(new TwigLook { deep = HillDeep * 1.2f, lit = GingerLit, fresh = HillNew, bark = BreadBark, shoots = 6, joints = 4, least = 70f, most = 108f, half = 0.3f, lobes = 0.9f, freshShare = 0.1f, spread = 1.05f }); break;
            case LeafSpray.GingerStalks: Stalk(0.25f, GingerWhite, GingerThroat); Stalk(0.75f, null, default); break;
            case LeafSpray.LongBlades:
                Blade(0.075f, 0.058f, 0.32f, BladeDeep, BladeLit, BladeLit * 1.2f, 0);
                Blade(0.215f, 0.058f, 0.32f, BladeDead * 0.7f, BladeDead * 1.1f, BladeDead * 1.3f, 5);
                Plume(0.46f, SwordPlume, SwordTip);
                Plume(0.81f, SwordPlumeRose, SwordTip);
                break;
            default: Moss(0.25f); Moss(0.75f); break;
        }
    }

    void Needles()
    {
        for (int layer = 0; layer < 2; layer++)
            for (int k = 0; k < 9; k++)
            {
                float fan = ((k * 2 % 9 + 0.5f * layer) / 8f - 0.5f) * 1.9f, way = Mathf.PI * 0.5f - fan * 0.85f, bend = -fan * 0.35f + U(-0.3f, 0.3f), length = T * (0.88f - 0.18f * fan * fan) * U(0.7f, 1f);
                var at = new Vector2(T * (0.5f + 0.02f * fan), T * 0.02f);
                const int Joints = 11;
                for (int j = 0; j < Joints; j++)
                {
                    float t = (j + 1f) / Joints, a = way + bend * t;
                    var next = at + Toward(a) * (length / Joints);
                    Stroke(at, next, 2.8f - 2f * t, 2.6f - 2f * t, IronBark * 0.6f);
                    at = next;
                    if (j == 0) continue;
                    for (int n = 0; n < 5; n++)
                    {
                        float s = n % 2 == 0 ? 1f : -1f, own = a + s * U(0.2f, 0.75f);
                        var tip = at + Toward(own) * U(38f, 70f) + Vector2.down * U(0f, 10f);
                        Stroke(at, tip, 2f, 1.2f, Color.Lerp(IronDeep, IronLit, U(0f, 0.75f) + 0.2f * layer) * U(0.8f, 1.15f));
                    }
                }
            }
    }

    void Stalk(float middle, Color? petal, Color eye)
    {
        var foot = new Vector2(T * middle, T * 0.01f);
        var top = new Vector2(T * (middle + 0.01f), T * 0.82f);
        Stroke(foot, top, 4f, 2.4f, GingerDeep);
        for (int k = 0; k < 11; k++)
        {
            float t = Mathf.Lerp(0.12f, 1f, k / 10f), s = k % 2 == 0 ? 1f : -1f, length = T * Mathf.Lerp(0.27f, 0.17f, t * t);
            Leaf(Vector2.Lerp(foot, top, t), Mathf.PI * 0.5f - s * Mathf.Lerp(1.05f, 0.5f, t), length, length * 0.13f, Color.Lerp(GingerDeep, GingerLit, U(0.15f, 0.85f)), GingerLit * 1.15f, 0.12f);
        }
        if (petal is not { } white) return;
        for (int k = 0; k < 7; k++) Flower(top + new Vector2(U(-24f, 24f), U(-6f, 52f)), U(15f, 22f), white * U(0.82f, 1f), eye, true);
    }

    void Plume(float middle, Color silk, Color stalk)
    {
        var foot = new Vector2(T * middle, T * 0.01f);
        var neck = new Vector2(T * (middle + 0.02f), T * 0.97f);
        Stroke(foot, neck, 2.6f, 1.4f, stalk);
        for (int k = 0; k < 150; k++)
        {
            float t = Mathf.Lerp(0.3f, 0.98f, (k + 0.5f) / 150f), s = k % 2 == 0 ? 1f : -1f, wide = Mathf.Sin(Mathf.PI * Mathf.Pow(Mathf.InverseLerp(0.26f, 1.04f, t), 0.7f));
            var at = Vector2.Lerp(foot, neck, t);
            var tip = at + new Vector2(s * U(0.3f, 1f) * wide * T * 0.115f, U(18f, 44f));
            Stroke(at, tip, 1.7f, 2.2f, silk * U(0.72f, 1.06f));
        }
    }

    void Moss(float middle)
    {
        for (int k = 0; k < 46; k++)
        {
            float x = T * (middle + 0.21f * U(-1f, 1f)), long_ = T * U(0.3f, 0.96f) * (1f - 1.6f * Mathf.Abs(x / T - middle)), sway = U(0f, 6f);
            var at = new Vector2(x, T * 0.005f);
            var c = Color.Lerp(CloudMoss * 0.45f, CloudMoss, U()) * U(0.8f, 1.1f);
            int parts = Mathf.Max(3, Mathf.RoundToInt(long_ / 34f));
            for (int j = 0; j < parts; j++)
            {
                var next = new Vector2(x + 7f * Mathf.Sin(sway + j * 0.8f), at.y + long_ / parts);
                Stroke(at, next, 3.6f * (1f - 0.6f * j / parts), 3.6f * (1f - 0.6f * (j + 1f) / parts), c);
                Leaflet(next, Mathf.PI * 0.5f + U(-1.1f, 1.1f), U(9f, 17f), 2.6f, c * 1.12f);
                at = next;
            }
        }
    }
}
