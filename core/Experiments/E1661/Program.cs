// Cliffs that break like rock (#1661): `e1661 first <out.png>` draws the first grey face; `e1661 face <door|home> <basalt|chalk|granite> <states, as ABCD> <folder> [--eyes 0123] [--light noon,low] [--look grey|stone] [--step metres] [--wide pixels] [--seed 1]` draws a wall in its states.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public static class E1661Program
{
    public static int Main(string[] args)
    {
        if (args[0] == "face") return Face(args);
        if (args[0] == "probe")
        {
            var pl = RockPlace.Of(args[1]);
            var e = pl.eyes[0];
            var ah = (e.look - e.at).normalized;
            var ri = Vector3.Cross(Vector3.up, ah).normalized;
            var to = Vector3.Cross(ah, ri);
            float ha = Mathf.Tan(e.lens * 0.5f * Mathf.Deg2Rad), px = float.Parse(args[2]) / 500f - 1f, py = (1f - float.Parse(args[3]) / 281f) * 0.5625f;
            var d = (ah + ri * (px * ha) + to * (py * ha)).normalized;
            for (float t = 240f; t < 460f; t += 5f)
            {
                var p = e.at + d * t;
                Console.WriteLine($"{t:0} ({p.x:0},{p.y:0},{p.z:0}) h {pl.Height(p.x, p.z):0} old {pl.Old(p):0.0} in {pl.Within(p, 0f)} spared {pl.Spared(p)}");
            }
            return 0;
        }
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

    static int Face(string[] args)
    {
        var place = RockPlace.Of(args[1]);
        var kind = RockKind.Of(args[2]);
        string Given(string name, string or) => Array.IndexOf(args, name) is var i && i > 0 ? args[i + 1] : or;
        string eyes = Given("--eyes", "0123"), lights = Given("--light", "noon"), look = Given("--look", "grey");
        int wide = int.Parse(Given("--wide", "1200"));
        foreach (char state in args[3])
        {
            var made = new CliffState(place, kind, state, int.Parse(Given("--seed", "1")), float.Parse(Given("--step", "0.5"), System.Globalization.CultureInfo.InvariantCulture), Given("--drops", "1") == "1");
            Console.WriteLine($"{place.name} {kind.name} {state}: {made.tree.leaves.Count} blocks, {made.falls?.falls.Count ?? 0} falls, {made.took:0} of {made.whole:0} m3, {made.settled?.lying.Count ?? 0} pieces ({made.settled?.restless ?? 0} restless), fine {made.fine:0} m3, {made.skin.tris.Count / 3} triangles; " + string.Join(", ", made.clock.ConvertAll(c => $"{c.what} {c.seconds:0.0}")));
            if (Given("--measure", "0") == "1") Console.WriteLine("  " + Measured.Say(made));
            foreach (string light in lights.Split(','))
                foreach (char e in eyes)
                {
                    var eye = place.eyes[e - '0'];
                    var at = eye.at;
                    if (e >= '2')
                    {
                        var out3 = new Vector3(place.outward.x, 0f, place.outward.y);
                        for (int step = 0; step < 14; step++)
                        {
                            at = eye.at + out3 * (3f * step);
                            float down = 400f, clear = 16f;
                            int hit = made.rays.Hit(at + Vector3.up * 60f, Vector3.down, ref down);
                            at.y = Mathf.Max(hit >= 0 ? at.y + 60f - down : 0f, 0f) + 1.65f;
                            if (made.rays.Hit(at, (eye.look - at).normalized, ref clear) < 0) break;
                        }
                    }
                    var clock = Stopwatch.StartNew();
                    string path = System.IO.Path.Combine(args[4], $"{place.name}-{kind.name}-{state}-{e}-{light}-{look}.png");
                    new Picture { eye = at, look = eye.look, lens = eye.lens, wide = wide, high = wide * 9 / 16, each = int.Parse(Given("--each", "2")), skies = 3, sea = 0f, sunHigh = light == "low" ? place.lowHigh : place.noonHigh, sunFrom = light == "low" ? place.lowFrom : place.noonFrom, paint = look == "stone" ? made.Stone : made.Grey }.Draw(made.rays, path);
                    Console.WriteLine($"  {path} {clock.Elapsed.TotalSeconds:0.0} s");
                }
        }
        return 0;
    }
}
