// Twenty crews of two into ten strange bays (#1711), by sums: each crew comes straight in under half sail toward an island with a reef before it, sees the thin water only from as far as #1696's pictures were read from that place in that light and only past what the ship leaves in sight, and then turns her with the wheel or with the wheel and the oars, as the game's own ship did on its own sea; struck is any of her keel over water thinner than she draws.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public static class Bays
{
    public const int Count = 10, Crews = 20;
    public const float Knot = 0.514444f, CallTakes = 3f, HandTakes = 1f, Aside = 25f, SeesRun = 7.5f, ReefBefore = 40f, Follows = 75f, Every = 0.25f;
    static float Dt => CoreBody.PhysicsStep;

    public enum Light { High, LowBehind, LowAhead, Grey }

    public static readonly float[] Knots = { 5f, 8f, 11f };
    public static readonly (string said, float hour, bool grey)[] Hours = { ("7, clear", 7f, false), ("9, clear", 9f, false), ("12, clear", 12f, false), ("15, clear", 15f, false), ("17, clear", 17f, false), ("any hour, grey", 12f, true) };

    static float SeenFrom(bool aloft, Light light) => light switch
    {
        Light.High => aloft ? 100f : 60f,
        Light.LowBehind => aloft ? 60f : 40f,
        Light.Grey => aloft ? 60f : 40f,
        _ => aloft ? 40f : 20f,
    };

    static Light LightOn(float hour, bool grey, float yaw)
    {
        if (grey) return Light.Grey;
        var sun = Sky.SunDirection(hour, Warmth.Latitude(World.HomeCentre.y));
        if (Mathf.Asin(sun.y) * Mathf.Rad2Deg > 35f) return Light.High;
        return Mathf.Abs(Mathf.DeltaAngle(yaw, Mathf.Atan2(sun.x, sun.z) * Mathf.Rad2Deg)) < 60f ? Light.LowAhead : Light.LowBehind;
    }

    sealed class Track
    {
        public readonly List<(Vector2 at, float yaw)> steps = new();
    }

    static Track Turned(float knots, bool oars, float side)
    {
        QuickRun.SwellSaid(out var w);
        w.windStrength = 2f;
        w.gusts = 0f;
        w.windToward = new Vector2(0f, 1f);
        var waves = new SeaWaves();
        waves.Build(QuickRun.Seed, w);
        var ship = new CoreBoat(BoatDesign.Ship, new OpenSea(waves) { strength = 2f }, Vector3.zero, 30f);
        var hand = new QuickRun.WheelHand { Place = ShipPlan.Helm };
        ship.crew.Add(hand);
        ship.LayOnSea();
        ship.time = QuickRun.TourClock;
        ship.wind = w.Wind;
        ship.step.Orders.Want(0.5f);
        ship.step.SetAll(0.5f);
        for (float t = 0f; t < 8f; t += Dt)
        {
            var ahead = Vector3.ProjectOnPlane(ship.body.Forward, Vector3.up).normalized * (knots * Knot);
            ship.body.velocity = new Vector3(ahead.x, ship.body.velocity.y, ahead.z);
            ship.steer = Mathf.Clamp(Mathf.DeltaAngle(ship.Yaw, 30f) / 25f - ship.body.angularVelocity.y * Mathf.Rad2Deg / 40f, -1f, 1f);
            ship.Tick(Dt);
        }
        ship.steer = 0f;
        var track = new Track();
        var from = ship.body.position;
        float began = ship.Yaw, next = 0f, turned = 0f, last = began;
        hand.Steer = side;
        hand.Throttle = oars ? -1f : 0f;
        for (float t = 0f; t < Follows && Mathf.Abs(turned) < 100f; t += Dt)
        {
            if (t >= next)
            {
                var gone = Quaternion.Euler(0f, -began, 0f) * (ship.body.position - from);
                track.steps.Add((new Vector2(gone.x, gone.z), turned));
                next += Every;
            }
            ship.Tick(Dt);
            turned += Mathf.DeltaAngle(last, ship.Yaw);
            last = ship.Yaw;
        }
        return track;
    }

    static readonly Vector2[] Keel = { new(0f, 14f), new(0f, 10.5f), new(0f, 7f), new(0f, 0f), new(0f, -7f), new(0f, -13f), new(3f, 5f), new(-3f, 5f), new(3f, -5f), new(-3f, -5f) };

    static Vector2 Turn(Vector2 p, float yaw)
    {
        float s = Mathf.Sin(yaw * Mathf.Deg2Rad), c = Mathf.Cos(yaw * Mathf.Deg2Rad);
        return new Vector2(p.x * c + p.y * s, p.y * c - p.x * s);
    }

    static bool Strikes(IslandPlan bay, Vector2 at, float yaw)
    {
        foreach (var k in Keel) if (-bay.Height(at + Turn(k, yaw)) < ShipPlan.Draft) return true;
        return false;
    }

    sealed class View
    {
        readonly bool[,] seen = new bool[21, 31];

        public View(Vector3 eye, float set)
        {
            var ship = Seen.Made(set, 0f);
            for (int i = 0; i < 21; i++) for (int j = 0; j < 31; j++) seen[i, j] = Seen.Hides(ship, eye, new Vector2(i * 2.5f - Aside, ShipPlan.Bow + j * 5f)) == null;
        }

        public bool Sees(int i, float ahead) => ahead >= 0f && seen[i, Mathf.Min(30, Mathf.RoundToInt(ahead / 5f))];
    }

    static bool SeesReef(IslandPlan bay, View view, Vector2 at, float yaw, float from, out float side)
    {
        int port = 0, starboard = 0, run = 0, most = 0;
        for (float ahead = 5f; ahead <= from; ahead += 5f)
        {
            run = 0;
            for (int i = 0; i < 21; i++)
            {
                float x = i * 2.5f - Aside;
                bool thin = view.Sees(i, ahead) && -bay.Height(at + Turn(new Vector2(x, ShipPlan.Bow + ahead), yaw)) < ShipPlan.Draft + 0.4f;
                run = thin ? run + 1 : 0;
                most = Mathf.Max(most, run);
                if (!thin) continue;
                if (x < 0f) port++;
                if (x > 0f) starboard++;
            }
        }
        side = port > starboard ? 1f : -1f;
        return most * 2.5f >= SeesRun;
    }

    static bool FindsAReef(IslandPlan bay, float yaw, float aside, out Vector2 start)
    {
        var way = Turn(Vector2.up, yaw);
        start = bay.centre - way * bay.half * 1.4f + new Vector2(way.y, -way.x) * aside;
        for (float d = 0f; d < bay.half * 1.4f; d += 1f)
        {
            var at = start + way * d;
            if (-bay.Height(at) >= ShipPlan.Draft) continue;
            for (float on = 0f; on <= ReefBefore; on += 2f) if (bay.Height(at + way * on) > 0f) return false;
            start = at - way * 220f;
            for (float back = 0f; back < 219f; back += 4f) if (-bay.Height(start + way * back) < ShipPlan.Draft + 1f) return false;
            return true;
        }
        return false;
    }

    static List<(string said, IslandPlan plan)> Ten()
    {
        const int seed = 1;
        var home = IslandPlan.MakeHome(seed);
        MadeIslands.Use();
        var hand = new List<Vector3> { new(home.centre.x, home.centre.y, home.half) };
        foreach (var p in new[] { IslandPlan.Wreck(seed), IslandPlan.Forest(seed) }) hand.Add(new Vector3(p.centre.x, p.centre.y, p.half));
        var bays = new List<(string, IslandPlan)> { ("the near isle", IslandPlan.MakeNearIsle(seed, NearIsleHanded.Ground())) };
        var found = new List<IslandPlan>();
        foreach (var p in IslandLayout.All(seed, hand).Where(p => p.recipe.reef != ReefKind.None).OrderBy(p => (p.centre - home.centre).magnitude))
        {
            if (bays.Count >= Count) break;
            IslandPlan.Near(seed, p.centre, 10f, found);
            var plan = found.FirstOrDefault(f => (f.centre - p.centre).magnitude < 1f);
            if (plan != null) bays.Add(($"{p.recipe.biome.name} {p.recipe.scale}, {p.recipe.reef} reef", plan));
        }
        return bays;
    }

    public static string Table()
    {
        var inv = CultureInfo.InvariantCulture;
        var tracks = new Track[Knots.Length * 4];
        Parallel.For(0, tracks.Length, k => tracks[k] = Turned(Knots[k / 4], k % 4 >= 2, k % 2 == 0 ? -1f : 1f));
        var bays = Ten();
        var views = new[] { new View(ShipPlan.HelmEye, 0.5f), new View(ShipPlan.NestEye, 0.5f) };
        var ways = new (string said, bool aloft, bool oars)[] { ("nobody aloft, the wheel", false, false), ("nobody aloft, the wheel and the oars", false, true), ("one aloft who calls, the wheel", true, false), ("one aloft who calls, the wheel and the oars", true, true) };
        var struck = new int[bays.Count, Hours.Length, ways.Length];
        var lights = new int[Hours.Length, 4];
        Parallel.For(0, bays.Count * Crews, n =>
        {
            int b = n / Crews, c = n % Crews;
            var bay = bays[b].plan;
            float yaw = 0f, eyes = 0.8f + 0.4f * Seeded.Unit(1711, n, 1), knots = Knots[c % Knots.Length];
            Vector2 start = default;
            bool any = false;
            for (int go = 0; go < 72 && !any; go++)
            {
                yaw = c * 360f / Crews + Seeded.Unit(1711, n, 2) * 18f + go * 5f;
                any = FindsAReef(bay, yaw, (Seeded.Unit(1711, n, 3) - 0.5f) * 60f, out start);
            }
            if (!any) throw new InvalidOperationException($"no reef before {bays[b].said} on any way in for crew {c}");
            var way = Turn(Vector2.up, yaw);
            for (int h = 0; h < Hours.Length; h++)
            {
                var light = LightOn(Hours[h].hour, Hours[h].grey, yaw);
                lock (lights) lights[h, (int)light]++;
                for (int w = 0; w < ways.Length; w++)
                {
                    float acts = float.PositiveInfinity, side = 0f, dt = Every;
                    bool hit = false;
                    for (float t = 0f; t < 200f; t += dt)
                    {
                        var at = start + way * (knots * Knot * t);
                        if (t >= acts)
                        {
                            foreach (var (gone, turned) in tracks[Array.IndexOf(Knots, knots) * 4 + (ways[w].oars ? 2 : 0) + (side < 0f ? 0 : 1)].steps)
                                if (Strikes(bay, at + Turn(gone, yaw), yaw + turned))
                                {
                                    hit = true;
                                    break;
                                }
                            break;
                        }
                        if (Strikes(bay, at, yaw))
                        {
                            hit = true;
                            break;
                        }
                        if (!float.IsPositiveInfinity(acts)) continue;
                        if (SeesReef(bay, views[0], at, yaw, SeenFrom(false, light) * eyes, out side)) acts = t + HandTakes;
                        else if (ways[w].aloft && SeesReef(bay, views[1], at, yaw, SeenFrom(true, light) * eyes, out side)) acts = t + CallTakes + HandTakes;
                    }
                    if (hit) lock (struck) struck[b, h, w]++;
                }
            }
        });
        var text = new StringBuilder($"Of {Crews * bays.Count} ways in ({Crews} crews, {bays.Count} bays), how many strike, half sail, 5, 8 or 11 knots:\n");
        for (int w = 0; w < ways.Length; w++)
            text.AppendLine($"{ways[w].said}: " + string.Join(" | ", Enumerable.Range(0, Hours.Length).Select(h => $"{Hours[h].said}: {Enumerable.Range(0, bays.Count).Sum(b => struck[b, h, w])}")));
        text.AppendLine("\nThe light on their ways in (sun high, low behind or beside, low ahead, grey): " + string.Join(" | ", Enumerable.Range(0, Hours.Length).Select(h => $"{Hours[h].said}: " + string.Join(" ", Enumerable.Range(0, 4).Select(l => lights[h, l])))));
        text.AppendLine($"\nBy bay, all lights together, of {Crews * Hours.Length}:");
        for (int b = 0; b < bays.Count; b++) text.AppendLine($"{bays[b].said}: " + string.Join(" | ", Enumerable.Range(0, ways.Length).Select(w => Enumerable.Range(0, Hours.Length).Sum(h => struck[b, h, w]))));
        text.AppendLine("\nTurned 90 degrees, metres her stem has gone on (port, starboard): " + string.Join("; ", Enumerable.Range(0, tracks.Length / 2).Select(k => $"{Knots[k / 2]} knots{(k % 2 == 1 ? ", the oars too" : "")}: " + string.Join(", ", new[] { 0, 1 }.Select(s => tracks[k * 2 + s].steps.Max(p => p.at.y + ShipPlan.Bow * Mathf.Cos(p.yaw * Mathf.Deg2Rad) - ShipPlan.Bow).ToString("0", inv))))));
        return text.ToString();
    }

    public static string Story()
    {
        const float knots = 8f, wheelSees = 60f, nestSees = 100f;
        var bay = IslandPlan.MakeNearIsle(1, NearIsleHanded.Ground());
        View wheel = new(ShipPlan.HelmEye, 0.5f), nest = new(ShipPlan.NestEye, 0.5f);
        var tracks = new[] { (-1f, false), (1f, false), (-1f, true), (1f, true) }.AsParallel().AsOrdered().Select(w => Turned(knots, w.Item2, w.Item1)).ToArray();
        for (int c = 0; c < 72; c++)
        {
            float yaw = c * 5f;
            if (!FindsAReef(bay, yaw, 0f, out var start)) continue;
            var way = Turn(Vector2.up, yaw);
            (float before, float side) First(View view, float sees)
            {
                for (float d = 0f; d < 220f; d += 1f) if (SeesReef(bay, view, start + way * d, yaw, sees, out float side)) return (d, side);
                return (-1f, 0f);
            }
            float touches = 0f;
            while (touches < 230f && !Strikes(bay, start + way * touches, yaw)) touches += 0.5f;
            (bool struck, float thinnest) Ends((float before, float side) saw, float takes, bool oars)
            {
                var at = start + way * (saw.before + takes * knots * Knot);
                float least = float.MaxValue;
                foreach (var (gone, turned) in tracks[(oars ? 2 : 0) + (saw.side < 0f ? 0 : 1)].steps)
                    foreach (var k in Keel) least = Mathf.Min(least, -bay.Height(at + Turn(gone, yaw) + Turn(k, yaw + turned)) - ShipPlan.Draft);
                return (least < 0f, least);
            }
            var alone = First(wheel, wheelSees);
            var aloft = First(nest, nestSees);
            if (alone.before < 0f || aloft.before < 0f || !Ends(alone, HandTakes, false).struck || Ends(aloft, CallTakes + HandTakes, true).struck) continue;
            return string.Format(CultureInfo.InvariantCulture, "The near isle at noon, steering {0:0}, 8 knots under half sail: aloft it is seen {1:0} m before she would strike, at the wheel {2:0} m; alone, by the wheel, she strikes; called, turned to {3} with the oars, the least water under her keel is {4:0.0} m, by the wheel only {5:0.0} m", yaw, touches - aloft.before, touches - alone.before, aloft.side < 0f ? "port" : "starboard", Ends(aloft, CallTakes + HandTakes, true).thinnest, Ends(aloft, CallTakes + HandTakes, false).thinnest);
        }
        return "no such way in";
    }
}
