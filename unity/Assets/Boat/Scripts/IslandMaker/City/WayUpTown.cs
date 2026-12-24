using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static WayUpLooks;

// The town above as one sees it from the way up: houses on struts and the galleries between them, five rows on the great wall, made to be looked at from two hundred metres and more; the town one can walk in is the hanging side's own place (PeakHanging).
public static class WayUpTown
{
    public static void Hung(WayUpPut put)
    {
        float Face(float x, float y)
        {
            float z = 668f;
            while (z < 930f && WayUpRock.Rock(new Vector3(x, y, z)) <= 0f) z += 1f;
            return z;
        }
        for (int row = 0; row < 5; row++)
        {
            float y = WayUp.Town.y - 32f + 16f * row, x = 1094f + 9f * row + 9f * U(row, 1, 661), end = 1214f + 6f * row - 16f * U(row, 2, 661);
            Vector3? was = null;
            for (int k = 0; x < end; k++)
            {
                int own = row * 31 + k;
                float wide = 6.5f + 4.5f * U(own, 3, 653), z = Face(x, y), high = 4.2f + 2.4f * U(own, 4, 654), lift = 5f * (U(own, 7, 657) - 0.5f);
                var at = new Vector3(x, y + lift, z);
                x += wide + (U(own, 8, 658) < 0.24f ? 9f : 1.2f);
                if (z > 900f) continue;
                if (was is { } w && (at - w).magnitude < 34f)
                {
                    var from = w;
                    put("the galleries above", (from + at) * 0.5f, (r, g, _) =>
                    {
                        Vector3 a = from - Vector3.forward * 5.8f, b = at - Vector3.forward * 5.8f;
                        PeakParts.Beam(r, a, b, 2.4f, 0.4f, PeakParts.Dark);
                        PeakParts.Beam(r, a + new Vector3(0f, 1.05f, -0.8f), b + new Vector3(0f, 1.05f, -0.8f), 0.16f, 0.16f, PeakParts.Dark);
                        foreach (float t in new[] { 0.2f, 0.5f, 0.8f }) PeakParts.Beam(r, Vector3.Lerp(a, b, t), Vector3.Lerp(from, at, t) + new Vector3(0f, -5.5f, 1.5f), 0.5f, 0.5f, PeakParts.Dark);
                    });
                }
                was = at;
                if (row < 4 && k % 3 == 1) put("the ladders above", at, (r, _, _) =>
                {
                    Vector3 foot = at + new Vector3(wide * 0.62f, 0f, -5.6f), head = foot + new Vector3(4f, 16f, 1.6f);
                    foreach (float side in new[] { -0.6f, 0.6f }) PeakParts.Beam(r, foot + Vector3.right * side, head + Vector3.right * side, 0.3f, 0.3f, PeakParts.Dark);
                    for (int n = 1; n < 16; n++) PeakParts.Beam(r, Vector3.Lerp(foot, head, n / 16f) - Vector3.right * 0.6f, Vector3.Lerp(foot, head, n / 16f) + Vector3.right * 0.6f, 0.2f, 0.2f, PeakParts.Pale);
                });
                put("the town above", at, (r, g, _) => Hangs(r, g, at, wide, high, own));
            }
        }
    }

    static void Hangs(KitRecipe r, Grown g, Vector3 at, float wide, float high, int own)
    {
        const float deep = 6f;
        var mid = at + new Vector3(0f, high * 0.5f, -2.2f);
        Block(r, (own * 7 % 5) switch { 0 => PeakParts.Cloth, 1 or 3 => PeakParts.Pale, 2 => PeakParts.Stone, _ => PeakParts.Board }, mid, new Vector3(wide, high, deep), Quaternion.identity);
        foreach (float s in new[] { -1f, 1f }) Block(r, own % 2 == 0 ? PeakParts.Slated : PeakParts.Slate, mid + new Vector3(0f, high * 0.5f + 0.95f, s * 1.75f), new Vector3(wide + 1.5f, 0.34f, 4.3f), Quaternion.Euler(s * 29f, 0f, 0f));
        for (int k = 0; k < 2; k++) Block(r, U(own, 9 + k, 659) < 0.55f ? CityLooks.OiledLamp : PeakParts.Dark, mid + new Vector3(wide * (k - 0.5f) * 0.5f, 0.2f, -deep * 0.5f - 0.06f), new Vector3(1.1f, 1.3f, 0.12f), Quaternion.identity);
        foreach (float s in new[] { -0.46f, 0f, 0.46f }) PeakParts.Beam(r, mid + new Vector3(s * wide, -high * 0.5f, -deep * 0.48f), at + new Vector3(s * wide, -8.5f, 2.5f), 0.4f, 0.4f, PeakParts.Dark);
        Block(r, PeakParts.Board, mid + new Vector3(0f, -high * 0.5f - 0.12f, -0.8f), new Vector3(wide + 1.6f, 0.3f, deep + 2f), Quaternion.identity);
        if (own % 4 == 1) PeakParts.Hanging(g, mid + new Vector3(-wide * 0.5f, high * 0.1f, -deep * 0.5f - 0.7f), mid + new Vector3(wide * 0.1f, high * 0.1f, -deep * 0.5f - 0.7f), 3.6f, own % 8 == 1 ? PeakParts.Blue : PeakParts.Cloth, own, 0.3f);
    }
}
