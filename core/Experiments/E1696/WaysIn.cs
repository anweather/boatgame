// The ways in to the home island's reef that are drawn (#1696): one over whole reef and one beside its gap, each with the low sun ahead at one end of the day and behind at the other; and the reef's depths, to find it in the pictures.
using System;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

public static class WaysIn
{
    public const float Evening = 17.2f, Morning = 6.8f, GapAside = 32f;

    public static IslandPlan Home => IslandPlan.MakeHome(1);

    public static (string name, Approach way)[] All()
    {
        var home = Home;
        float ahead = Approach.SunYaw(Evening);
        return new[] { ("reef", new Approach(home, ahead)), ("gap", new Approach(home, GapYaw(home), GapAside)) };
    }

    static float GapYaw(IslandPlan p)
    {
        float b = p.gapBearing * Mathf.Deg2Rad;
        return Mathf.Atan2(-Mathf.Sin(b), Mathf.Cos(b)) * Mathf.Rad2Deg;
    }

    public static string Json()
    {
        string F(float v) => v.ToString("0.###", CultureInfo.InvariantCulture);
        var eyes = ShipSeen.Eyes.Select(e => $"\"{e.name}\": {{ \"up\": {F(ShipSeen.Over(e.at))}, \"back\": {F(ShipPlan.Bow - e.at.z)}, \"right\": {F(e.at.x)} }}");
        var ways = All().Select(w =>
        {
            var depths = Enumerable.Range(-20, 121).Select(k => F(-w.way.plan.Height(w.way.lip + w.way.way * k)));
            return $"\"{w.name}\": {{ \"lip\": [{F(w.way.lip.x)}, {F(w.way.lip.y)}], \"yaw\": {F(w.way.yaw)}, \"found\": {(w.way.found ? "true" : "false")}, \"depthsFrom20Before\": [{string.Join(", ", depths)}] }}";
        });
        return $"{{ \"eyes\": {{ {string.Join(", ", eyes)} }},\n  \"sun\": {{ \"evening\": {F(Approach.SunYaw(Evening))}, \"morning\": {F(Approach.SunYaw(Morning))} }},\n  \"ways\": {{ {string.Join(",\n ", ways)} }} }}";
    }

    public static void Depths(string file, float x, float z, float side, float step)
    {
        int n = Mathf.RoundToInt(side / step);
        var home = Home;
        var made = new float[n * n];
        System.Threading.Tasks.Parallel.For(0, n, j =>
        {
            for (int i = 0; i < n; i++) made[j * n + i] = home.Height(new Vector2(x - side * 0.5f + (i + 0.5f) * step, z - side * 0.5f + (j + 0.5f) * step));
        });
        var bytes = new byte[made.Length * 4];
        Buffer.BlockCopy(made, 0, bytes, 0, bytes.Length);
        File.WriteAllBytes(file, bytes);
    }
}
