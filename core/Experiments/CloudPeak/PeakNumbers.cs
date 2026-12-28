// The mountain's ground, way and lift printed as tables (brief 312).
using System;
using UnityEngine;

public static class PeakNumbers
{
    public static void Ground()
    {
        const float Cell = 20f;
        int n = (int)(2f * CloudPeakGround.Farthest / Cell);
        float top = 0f, far = 0f, land = 0f;
        var steep = new float[7];
        var over = new float[7];
        for (int j = 0; j <= n; j++)
            for (int i = 0; i <= n; i++)
            {
                var p = new Vector2(i - n * 0.5f, j - n * 0.5f) * Cell;
                float h = CloudPeakGround.Natural(p);
                top = Mathf.Max(top, h);
                if (h <= 0f) continue;
                land += Cell * Cell;
                far = Mathf.Max(far, Mathf.Max(Mathf.Abs(p.x), Mathf.Abs(p.y)));
                int band = Mathf.Min(6, (int)(h / 400f));
                over[band] += Cell * Cell;
                steep[band] += CloudPeakGround.Slope(p) * Cell * Cell;
            }
        Console.WriteLine($"ground: top {top:0} m, land {land / 1e6f:0.0} km2, farthest shore {far:0} m from the middle along an axis (the square's half less its margin is {IslandRecipe.MostLandReach:0})");
        for (int b = 0; b < 7; b++) Console.WriteLine($"  {b * 400,4} to {b * 400 + 400,4} m: {over[b] / 1e6f:0.00} km2, mean slope {steep[b] / Mathf.Max(over[b], 1f):0.00} ({Mathf.Atan(steep[b] / Mathf.Max(over[b], 1f)) * Mathf.Rad2Deg:0} degrees)");
    }

    public static void Way()
    {
        var way = CloudPeakWay.Made;
        float pace = new BodyNumbers().walkPace, flat = 0f, whole = 0f, steepest = 0f;
        for (int i = 1; i < way.line.Count; i++)
        {
            var d = way.line[i] - way.line[i - 1];
            float f = new Vector2(d.x, d.z).magnitude;
            flat += f;
            whole += d.magnitude;
            steepest = Mathf.Max(steepest, d.y / f);
        }
        Console.WriteLine($"way: {flat:0} m on the map, {whole:0} m along the ground, steepest step {steepest:0.00}, turns at {string.Join(", ", way.turnsAt.ConvertAll(t => $"{t:0}"))} m");
        float sum = 0f;
        foreach (var p in CloudPeakWay.Parts)
        {
            float s = way.Seconds(p.from, p.to, pace, Footing.Climb);
            sum += s;
            Console.WriteLine($"  {p.stage,-10} {p.from,4:0} to {p.to,4:0} m: {s / 60f:0.0} min   light: {p.light}; back: {p.back}");
        }
        Console.WriteLine($"  whole {sum / 60f:0.0} min at {pace} m/s; to the second landing {way.Seconds(0f, CloudPeakGround.SecondLedge, pace, Footing.Climb) / 60f:0.0}");
        float before = 0f, longest = 0f;
        foreach (var s in CloudPeakWay.Sights)
        {
            float at = way.Seconds(0f, s.height, pace, Footing.Climb);
            longest = Mathf.Max(longest, at - before);
            Console.WriteLine($"  {at / 60f,5:0.0} min {s.height,5:0} m  {s.what}");
            before = at;
        }
        Console.WriteLine($"  longest without a sight {longest:0} s");
    }

    public static void Lift()
    {
        var l = new CloudPeakLift();
        Console.WriteLine($"lift: three pitches of {l.length:0} m of rope at {l.lean:0} degrees; {l.MostUp} ride up at most; empty basket goes down against the empty barrel with {(l.basket - l.barrel) * CloudPeakLift.Gravity * l.Steep:0} N against {l.Rubs:0} N of rubbing");
        for (int n = 0; n <= l.seats; n++)
        {
            float w = l.WaterFor(n);
            var up = l.Ride(true, n, true);
            l.riders = n;
            l.water = w;
            float hung = l.RopeTension, safe = l.RopeSafety, free = l.FreePace;
            bool one = l.HeldBy(1), two = l.HeldBy(2);
            var loose = l.Ride(true, n, false);
            var down = l.Ride(false, n, true);
            var fall = l.Ride(false, n, false);
            l.riders = n;
            l.water = 0f;
            bool oneDown = l.HeldBy(1), twoDown = l.HeldBy(2);
            Console.WriteLine($"  {n} aboard: water {w:0} l; up {up.seconds / 60f:0.0} min a pitch ({up.end}), let go {loose.fastest:0.0} m/s after {loose.seconds:0} s ({loose.end}); down {down.seconds / 60f:0.0} min ({down.end}), let go {fall.fastest:0.0} m/s ({fall.end}); rope {hung / 1000f:0.0} kN, {safe:0.0} times safe; held up by one hand {one}, two {two}; down by one {oneDown}, two {twoDown}; free pace {free:0.0}");
        }
    }
}
