// Cliffs that break like rock (#1661): `e1661 first <out.png>` draws the first grey face.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public static class E1661Program
{
    public static int Main(string[] args)
    {
        var clock = Stopwatch.StartNew();
        void Say(string what) => Console.WriteLine($"{clock.Elapsed.TotalSeconds:0.00} s  {what}");
        float Lip(float x) => 38f + 5f * Shaping.Noise(x / 30f, 0.3f, 3);
        float Curtain(Vector3 p)
        {
            float back = 6f + 0.25f * p.y + 3.2f * Shaping.Noise(p.x / 13f, p.y / 90f, 1) + 1.3f * Shaping.Noise(p.x / 5f, p.y / 60f, 2);
            float wall = (back - p.z) * 0.95f, top = p.y - Lip(p.x) - 0.12f * (p.z - 14f), floor = p.y - 1.5f + 0.06f * (20f - p.z);
            return Shaping.Least(Shaping.Most(wall, top, 2.5f), floor, 1f);
        }
        Vector3 lo = new(-32f, -4f, -8f), hi = new(32f, 52f, 44f);
        var tree = new RockTree(RockKind.Of(args.Length > 2 ? args[2] : "basalt"), 1, lo, hi, 90f, Curtain);
        Say($"{tree.leaves.Count} blocks, {tree.nodes.Count} branches");
        var falls = new RockFalls(tree, Curtain, p => p.y < 2.5f || Mathf.Abs(p.x) > 27f, p => Lip(p.x), 1f);
        Say("what leans on what");
        float whole = 0f;
        for (int l = 0; l < falls.rock.Length; l++) whole += falls.rock[l];
        falls.Winters(1, 12, w => 0.07f * w, 0.09f, whole);
        float took = 0f;
        foreach (var f in falls.falls) took += f.volume;
        Say($"{falls.falls.Count} falls, {took:0} of {whole:0} m3");
        foreach (bool worn in new[] { false, true })
        {
            var skin = new RockSkin(tree, worn ? falls.gone : null, Curtain).Made(lo, hi, 0.25f);
            Say($"{skin.tris.Count / 3} triangles");
            var marks = new List<int>(new int[skin.tris.Count / 3]);
            var rays = new Rays(skin.at, skin.tris, marks);
            Say("boxed");
            new Picture { eye = new Vector3(-26f, 1.7f, -46f), look = new Vector3(2f, 19f, 12f), lens = 62f, wide = 1200, high = 675, each = 2, skies = 3, sunHigh = 42f, sunFrom = 235f, paint = (_, _, _, _) => new Glow(0.3f, 0.3f, 0.3f) }.Draw(rays, args[1].Replace(".png", worn ? "-after.png" : "-before.png"));
            Say("drawn");
        }
        return 0;
    }
}
