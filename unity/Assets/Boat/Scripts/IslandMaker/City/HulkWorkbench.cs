using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static HulkThings;

// What several trades of the hulk landing have before them: a bench, tools on their rail, a pulley block, an oar and a chart.
public static class HulkWorkbench
{
    public static void Bench(HulkCraft c, float wide = 1.7f, string look = Plank)
    {
        c.Box(look, V(0f, 0.8f, 0.34f), V(wide, 0.08f, 0.62f));
        foreach (float x in new[] { -wide * 0.42f, wide * 0.42f }) c.Box(OldTar, V(x, 0.38f, 0.34f), V(0.1f, 0.76f, 0.5f));
        c.Box(OldPlank, V(0f, 0.2f, 0.34f), V(wide * 0.84f, 0.05f, 0.44f));
    }

    public static void Tools(HulkCraft c, float y, float wide, int n)
    {
        c.Box(OldTar, V(0f, y, 0.025f), V(wide, 0.07f, 0.035f));
        for (int k = 0; k < n; k++)
        {
            float x = -wide * 0.45f + wide * 0.9f * k / Mathf.Max(1, n - 1), l = 0.2f + 0.14f * c.U(k, 9451);
            c.Spar(Fresh, V(x, y + 0.03f, 0.06f), V(x, y - l * 0.55f, 0.06f), 0.026f, 5);
            c.Box(Iron, V(x, y - l * 0.75f, 0.06f), k % 3 == 0 ? V(0.09f, l * 0.35f, 0.015f) : k % 3 == 1 ? V(0.03f, l * 0.5f, 0.015f) : V(0.13f, 0.05f, 0.04f));
        }
    }

    public static void Block(HulkCraft c, Vector3 at, float size, string look = Brown)
    {
        c.g.Tube(new[] { at - Vector3.up * size * 0.6f, at - Vector3.up * size * 0.45f, at, at + Vector3.up * size * 0.45f, at + Vector3.up * size * 0.6f }, t => size * (0.1f + 0.34f * Mathf.Sin(Mathf.PI * t)), 8, (_, _) => look);
        c.Box(OldTar, at, V(size * 0.12f, size * 0.7f, size * 0.74f));
        c.g.Tube(new[] { at + Vector3.up * size * 0.62f, at + Vector3.up * size * 0.86f }, _ => size * 0.1f, 6, (_, _) => Iron);
    }

    public static void Oar(HulkCraft c, Vector3 foot, Vector3 head, string look, string blade)
    {
        var way = (head - foot).normalized;
        c.Spar(look, foot + way * 0.4f, head, 0.045f, 6);
        c.Box(blade, foot + way * 0.24f, V(0.14f, 0.5f, 0.025f), Quaternion.FromToRotation(Vector3.up, way));
    }

    public static void Chart(HulkCraft c, Vector3 at, Vector3 size, Quaternion turn)
    {
        c.Box(Linen, at, size, turn);
        for (int k = 0; k < 4; k++) c.Box(k == 2 ? Red : CityLooks.Woad, at + turn * V(size.x * (c.U(k, 9461) - 0.5f) * 0.7f, size.y * (size.y < 0.05f ? 0.6f : (c.U(k, 9462) - 0.5f) * 0.6f), size.z * (size.y < 0.05f ? (c.U(k, 9462) - 0.5f) * 0.6f : 0.6f)), size.y < 0.05f ? V(0.18f, 0.004f, 0.02f) : V(0.18f, 0.02f, 0.006f), turn);
    }
}
