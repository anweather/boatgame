using System;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

// Experiment #1290: sun dogs and the upside-down rainbow under the high veil: where ice puts them at each height of the sun, how far they stand out beside today's ring, how often the seed's weather holds a veil where a dog would stand and whether rain or a grey veil follows; and the scenes the real shader is drawn at.
public static class Program
{
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    static float Hour(float up)
    {
        float lo = 12f, hi = 18.5f;
        for (int i = 0; i < 40; i++)
        {
            float m = (lo + hi) / 2f;
            if (Mathf.Asin(Sky.SunDirection(m, NightStars.HomeLatitude).y) * Mathf.Rad2Deg > up) lo = m;
            else hi = m;
        }
        return lo;
    }

    static float Steps(SkyLit s, SkySum.Veil veil, float up, out float share, out float red)
    {
        float bearing = Mathf.Atan2(s.sun.x, s.sun.z) * Mathf.Rad2Deg, away = HaloTrial.DogAway(up, HaloTrial.Ice.y);
        Vector3 At(float across, float high) => SkySum.Linear(s, SkySum.View(bearing + across, high), veil, false);
        float best = 0f, peak = away;
        for (float a = away - 1f; a < away + 2f; a += 0.05f)
        {
            float l = SkyLit.Lum(At(a, up));
            if (l <= best) continue;
            best = l;
            peak = a;
        }
        var round = (At(away - 5f, up) + At(away + 7f, up) + At(away, up + 6f)) / 3f;
        share = best / SkyLit.Lum(round) - 1f;
        var edge = SkySum.Shown(At(away - 0.5f, up));
        red = edge.x - edge.z - (SkySum.Shown(At(away - 4f, up)).x - SkySum.Shown(At(away - 4f, up)).z);
        return SkySum.Grey(SkySum.Shown(At(peak, up))) - SkySum.Grey(SkySum.Shown(round));
    }

    public static void Main(string[] args)
    {
        string doc = args.Length > 0 ? args[0] : "docs/research/experiments/1290-sun-dogs", scenes = args.Length > 1 ? args[1] : null;
        Directory.CreateDirectory(doc);
        var md = new StringBuilder("# #1290: the numbers\n\nMade by `dotnet run -c Release --project core/Experiments/E1290`.\n\n## Where ice puts them\n\nBearings off the sun for the dogs, heights for the arc, from ice's bending (1.307 red, 1.317 violet).\n\n| sun's height | dogs, red edge | dogs, violet edge | arc, red | arc, violet |\n|---|---|---|---|---|\n");
        foreach (float up in new[] { 0f, 5f, 10f, 15f, 20f, 25f, 30f, 32f, 40f, 50f })
            md.Append(string.Format(Inv, "| {0:0} | {1:0.0} | {2:0.0} | {3} | {4} |\n", up, HaloTrial.DogAway(up, HaloTrial.Ice.x), HaloTrial.DogAway(up, HaloTrial.Ice.z), Said(HaloTrial.ArcUp(up, HaloTrial.Ice.x)), Said(HaloTrial.ArcUp(up, HaloTrial.Ice.z))));
        md.Append("\n## How far a dog stands out\n\nThe brightest of the dog against the mean of the sky 5 degrees nearer the sun, 7 farther and 6 above it: a share of the light, steps of 255 on the screen, and how much redder its inner edge is (steps).\n\n| sun's height | veil | drawn | over the sky round it | steps | red |\n|---|---|---|---|---|---|\n");
        foreach (float up in new[] { 25f, 15f, 5f })
            foreach (float high in new[] { 0.4f, 0.7f, 1f })
            {
                var s = SkyLit.At(Hour(up), 1.0, high: high, moonAt: Vector3.down);
                foreach (var (name, veil) in new (string, SkySum.Veil)[] { ("today's ring", SkySum.VeilToday), ("trial's ring alone", HaloTrial.RingOnly), ("trial with dogs", HaloTrial.WithDogs) })
                {
                    float steps = Steps(s, veil, up, out float share, out float red);
                    md.Append(string.Format(Inv, "| {0:0} | {1:0.0} | {2} | {3:0}% | {4:0.0} | {5:0.0} |\n", up, high, name, share * 100f, steps, red));
                }
            }
        md.Append("\n## Dogs in the real weather\n\n").Append(VeilSeen.Dogs());
        var (days, with, seconds) = VeilSeen.DogDays();
        md.Append(string.Format(Inv, "\nOver {0} days at the nine places, {1} have a dog at some look: {2:0} s of dogs a day in all.\n", days, with, seconds / days));
        foreach (double within in new[] { 120.0, 300.0, 600.0 })
        {
            var (followed, of) = VeilSeen.Followed(within);
            var (over, overLooks) = VeilSeen.FollowedOverhead(within);
            var (any, looks) = VeilSeen.Usually(within);
            md.Append(string.Format(Inv, "- A grey veil, rain or a storm at that place within {0:0} s: after {1:0}% of the looks with a dog ({2}), after {5:0}% of those with the open veil overhead ({6}), after {3:0}% of all low-sun looks ({4}).\n", within, followed * 100f / Mathf.Max(of, 1), of, any * 100f / Mathf.Max(looks, 1), looks, over * 100f / Mathf.Max(overLooks, 1), overLooks));
        }
        File.WriteAllText(Path.Combine(doc, "numbers.md"), md.ToString());
        Console.Write(md.ToString());
        if (scenes == null) return;
        foreach (float up in new[] { 25f, 15f, 5f })
            foreach (var (trial, tag) in new[] { ("", "a-today"), ("halo-dogs", "b-dogs") })
            {
                var s = SkyLit.At(Hour(up), 1.0, high: 0.8f, moonAt: Vector3.down);
                s.Write(Path.Combine(scenes, string.Format(Inv, "1290-sun-{0:00}-{1}.json", up, tag)), Mathf.Atan2(s.sun.x, s.sun.z) * Mathf.Rad2Deg, 15f, 60f, trial);
            }
        var high20 = SkyLit.At(Hour(20f), 1.0, high: 0.8f, moonAt: Vector3.down);
        high20.Write(Path.Combine(scenes, "1290-arc.json"), Mathf.Atan2(high20.sun.x, high20.sun.z) * Mathf.Rad2Deg, 45f, 75f, "halo-dogs-arc");
    }

    static string Said(float v) => float.IsNaN(v) ? "none" : v.ToString("0.0", Inv);
}
