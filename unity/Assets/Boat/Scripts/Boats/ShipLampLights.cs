using System;
using System.Collections.Generic;
using UnityEngine;

// Which of the ship's lamps have a light of their own, and what each gives, as plain sums (ShipLampsShown draws them): the Most nearest the eye among those it can see, each at its full light but the farthest, which fade out as the next lamp comes as near; a lamp's light the lanterns' own warm one drawn halfway to the colour of its glass, so the red fire-glass, the salt lamp and the lamp that grows each light what is round them in their own way; a bigger lamp brighter.
public sealed class ShipLampLights
{
    public const int Most = 6;
    public const float Seen = 45f, Drop = 0.2f, OfTheGlass = 0.5f, Least = 1.7f, ByItsSize = 2.2f, Brightest = 3f, Wide = 2.6f, GlowAlpha = 0.8f;
    static readonly Color Lantern = new(1f, 0.72f, 0.42f);

    readonly int[] lamp = new int[Most + 1];
    readonly float[] away = new float[Most + 1];
    int found;

    public int Lamp(int i) => lamp[i];

    public float Share(int i)
    {
        if (i >= found || i >= Most) return 0f;
        float end = found > Most ? Mathf.Min(Seen, away[Most]) : Seen;
        return Mathf.Clamp01((1f - away[i] / Mathf.Max(end, 1e-3f)) * 4f);
    }

    public void Find(IReadOnlyList<ShipLaid.Lamp> all, Vector3 eye, Func<ShipLaid.Lamp, bool> seen)
    {
        found = 0;
        for (int k = 0; k < all.Count; k++)
        {
            float d = (all[k].at - eye).magnitude;
            if (d > Seen || found == lamp.Length && d >= away[found - 1] || !seen(all[k])) continue;
            int slot = found < lamp.Length ? found++ : found - 1;
            for (; slot > 0 && away[slot - 1] > d; slot--)
            {
                away[slot] = away[slot - 1];
                lamp[slot] = lamp[slot - 1];
            }
            away[slot] = d;
            lamp[slot] = k;
        }
    }

    public static Color Colour(ShipLaid.Lamp l)
    {
        var c = KitMesh.ColourOf(l.look);
        float most = Mathf.Max(c.r, Mathf.Max(c.g, Mathf.Max(c.b, 1e-3f)));
        return Color.Lerp(Lantern, new Color(c.r / most, c.g / most, c.b / most), OfTheGlass);
    }

    public static Color Glow(ShipLaid.Lamp l)
    {
        var c = Colour(l);
        c.a = GlowAlpha;
        return c;
    }

    public static float Bright(ShipLaid.Lamp l) => Mathf.Min(Brightest, Least + ByItsSize * l.size);

    public static float GlowWide(ShipLaid.Lamp l) => l.size * Wide;

    public static Vector3 Shines(ShipLaid.Lamp l) => l.at + Vector3.down * Drop;
}
