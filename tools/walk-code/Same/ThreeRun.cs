using System.Collections.Generic;
using UnityEngine;

// Where the three cities nobody has seen stand in three made-up worlds at both settings, and what is seen of them (ThreeSites, ThreeSeen), every number of it told: held against .NET's on the page (Rules.All).
public static class ThreeRun
{
    static readonly SphereWorld Ball = new SphereWorld(2000000f);

    static ThreeWorld Made(int seed)
    {
        var w = new ThreeWorld { seed = seed, yard = new Vector2(4000f, 18000f), buildsShips = true };
        w.cities.Add(w.yard);
        for (int c = 1; c < 5; c++) w.cities.Add(new Vector2(World.West + (c + Seeded.Unit(seed, c, 1)) * 48000f, (Seeded.Unit(seed, c, 2) - 0.5f) * 80000f));
        w.called.Add(1 + seed);
        w.called.Add(2);
        w.kept.Add(new Vector3(0f, 300f, 1600f));
        for (int i = 0; i < 120; i++)
            w.isles.Add(new ThreeIsle { key = i, at = new Vector2(World.West + Seeded.Unit(seed, i, 3) * World.Around, World.South + Seeded.Unit(seed, i, 4) * World.NorthSouth), reach = 200f + 2000f * Seeded.Unit(seed, i, 5), big = i % 3 == 0, ordinary = i % 7 != 0 });
        for (int l = 0; l < 60; l++) w.lanes.Add(new Vector2(4000f + l * 900f, 18000f - l * 300f));
        return w;
    }

    static void Tells(List<float> all, ThreeSite s)
    {
        all.Add(s.at.x);
        all.Add(s.at.y);
        all.Add(s.faces);
        all.Add(s.way);
        all.Add(s.insteadOf);
        all.Add(s.by);
        all.Add((int)s.eased);
    }

    public static void Go(List<float> all)
    {
        for (int seed = 1; seed <= 3; seed++)
            for (int far = 0; far < 2; far++)
            {
                var t = new ThreeSites(Made(seed), far == 1);
                Tells(all, t.peak);
                Tells(all, t.hollow);
                Tells(all, t.deep);
                var curve = new ThreeCurve { horizon = h => Ball.Horizon(h), drop = d => Ball.Drop(d, 0f) };
                for (int k = 0; k < 40; k++)
                {
                    var eye = new Vector2(k * 3000f - 60000f, seed * 2000f);
                    var sky = new ThreeSky { hour = k * 0.6f, sunHigh = 40f - k * 2f, air = 20000f + k * 1000f, cloudsHere = k % 5 * 0.1f, wind = k % 4 * 0.4f };
                    all.Add((int)ThreeSeen.Peak(t.peak, eye, 1.7f, curve, sky));
                    all.Add(curve.Degrees(ThreeNumbers.PeakTop, World.Distance(eye, t.peak.at), 1.7f));
                    all.Add(ThreeSeen.Smoke(t.hollow, World.Wrap(t.hollow.at + eye * 0.2f), 1.7f, curve, sky) ? 1f : 0f);
                    all.Add((int)ThreeSeen.Lamps(t.deep, World.Wrap(t.deep.at + eye * 0.05f), k % 3, sky));
                }
            }
    }
}
