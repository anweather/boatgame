// What the hollow's rock gives back to an ear in seven of its places, by the game's own CaveEcho: when the far wall answers and how long a sound dies, written for the page to sound by; the houses are not asked.
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public static class Echo
{
    static readonly (string name, Vector3 ear)[] Places =
    {
        ("the ledge", new(-108f, 31.6f, -58f)), ("the lake", new(-40f, 1.4f, -12f)), ("the first street", new(-72f, 3.2f, 38f)), ("the market", new(8f, 4.6f, 22f)), ("the top", new(24f, 19.6f, 95f)), ("the shout", new(-119f, 8.6f, 97f)), ("the gate", new(130f, 2.4f, -108f)),
    };

    public static void Tell(string folder, HollowSolid solid, Action<string> said)
    {
        const float Step = 1.25f;
        const int X = 288, Y = 130, Z = 258;
        var from = new Vector3(-164f, -1.25f, -196f);
        var kept = new float[X * Y * Z];
        Parallel.For(0, Z, k =>
        {
            for (int i = 0; i < X; i++)
            {
                float x = from.x + i * Step, z = from.z + k * Step;
                var c = solid.At(x, z);
                for (int j = 0; j < Y; j++) kept[(k * Y + j) * X + i] = -0.6f * solid.Rock(c, x, from.y + j * Step, z);
            }
        });
        float Hollow(float x, float y, float z)
        {
            if (y < 0f) return y;
            float a = Mathf.Clamp((x - from.x) / Step, 0f, X - 1.01f), b = Mathf.Clamp((y - from.y) / Step, 0f, Y - 1.01f), c = Mathf.Clamp((z - from.z) / Step, 0f, Z - 1.01f);
            int i = (int)a, j = (int)b, k = (int)c, o = (k * Y + j) * X + i;
            float u = a - i, v = b - j, w = c - k;
            float low = (kept[o] * (1f - u) + kept[o + 1] * u) * (1f - v) + (kept[o + X] * (1f - u) + kept[o + X + 1] * u) * v;
            o += X * Y;
            float far = (kept[o] * (1f - u) + kept[o + 1] * u) * (1f - v) + (kept[o + X] * (1f - u) + kept[o + X + 1] * u) * v;
            return MathF.Min(low + (far - low) * w, y + 0.01f);
        }
        int Wall(float x, float y, float z, float up) => y < 0.1f ? CaveWalls.Water : z < -150f && y > 30f || y > 148f ? CaveWalls.Open : x > 98f && HollowSolid.White(x, z) > 0.5f && up < 0.6f ? CaveWalls.Flowstone : up > 0.6f ? CaveWalls.Broken : CaveWalls.Wet;
        var told = new string[Places.Length];
        var rows = new string[Places.Length];
        Parallel.For(0, Places.Length, i =>
        {
            var (name, e) = Places[i];
            float[] ear = { e.x, e.y, e.z };
            var h = CaveEcho.Heard(Hollow, Wall, ear, ear, new[] { HollowPlan.WhiteToward.x, 0f, HollowPlan.WhiteToward.z }, 5f, 420f, 2500);
            float all = h.Between(0, 0f, 9f) + h.Between(1, 0f, 9f), left = all;
            int bins = 8;
            for (int k = 0; k < h.Bins; k++)
            {
                left -= h.At(0, k) + h.At(1, k);
                if (left > all * 1e-5f) bins = Math.Max(bins, k + 2);
            }
            bins = Math.Min(bins, h.Bins);
            string Kept(float[] band) => string.Concat(band.Take(bins).Select(v => ((int)Math.Clamp(Math.Round((10 * Math.Log10(v + 1e-12) + 105) * 2), 0, 255)).ToString("x2")));
            string N(float v) => v.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture);
            float Over(float at) => h.Between(1, at - 0.03f, at + 0.03f) / (0.06f + 1e-9f) / (h.Between(1, at - 0.35f, at - 0.08f) / 0.27f + 1e-12f);
            float at = Enumerable.Range(30, 170).Select(k => k * 0.01f).OrderByDescending(Over).First();
            rows[i] = $"{name}: dies in {h.Dies(1):0.0} s; a step comes back after {at:0.00} s, {Over(at):0.0} times over what is before it" + (i == 0 ? $"; from the white wall, after {2f * HollowPlan.WhiteAway / CaveEcho.Speed:0.00} s, {Over(2f * HollowPlan.WhiteAway / CaveEcho.Speed + 0.01f):0.0} times" : "");
            told[i] = $"{{\"name\":\"{name}\",\"ear\":[{N(e.x)},{N(e.y)},{N(e.z)}],\"hollow\":{N(h.hollow)},\"wall\":{N(h.wall)},\"open\":{N(h.open)},\"lost\":{N(h.lost)},\"singsHz\":{N(h.singsHz)},\"singsSeconds\":{N(h.singsSeconds)},\"left\":[{string.Join(",", h.left.Select(b => $"\"{Kept(b)}\""))}],\"right\":[{string.Join(",", h.right.Select(b => $"\"{Kept(b)}\""))}]}}";
        });
        foreach (string r in rows) said(r);
        File.WriteAllText(Path.Combine(folder, "rooms.json"), "[" + string.Join(",", told) + "]");
    }
}
