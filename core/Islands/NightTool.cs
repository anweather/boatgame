// The island tool's night <folder> [world:island ...]: what lamps of other islands' homes are seen after dark from a seat with a view and from a deck off that island's landing, by the game's own sums (LitHomes, FarLampsLaid, Outlook, Air) and drawn as the far lights' shader spreads them (FarLights.shader: its half size in pixels, its brightness, the air), the land and the sea only as dark shapes; near for the near isle's bench (near:<world>).
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

[PlaceTool("night")]
public static class NightTool
{
    const int Wide = 1600, High = 900;
    const float Fov = 60f, Size = 2.5f, SizeTo = 2500f;

    public static int Run(string[] args)
    {
        string folder = args[1];
        Directory.CreateDirectory(folder);
        foreach (string key in args.Skip(2)) Seat(folder, key);
        return 0;
    }

    static void Seat(string folder, string key)
    {
        var said = key.Split(':');
        bool near = said[0] == "near";
        int seed = int.Parse(near ? said[1] : said[0]);
        var placed = IslandLayout.All(seed, IslandWorld.Current.HandMade(seed));
        var sites = WorldSites.Make(seed, placed);
        LitHomes Homes(PlacedIsland o)
        {
            if (sites.GrantOf(o) == SiteGrant.City) return null;
            var (shape, on) = IslandsKeptInTheCore.Settled(seed, o, sites);
            return LitHomes.Of(seed, o, sites, shape, on);
        }
        Vector2 centre, seat, landing;
        float eye, faces, reach;
        Func<Vector2, float> height;
        PlacedIsland own = null;
        if (near)
        {
            var laid = new NearIsleLaid();
            centre = IslandPlan.NearIsleCentre;
            seat = laid.Plan.site.At(NearIsleTrail.Seat.x, NearIsleTrail.Seat.y);
            var raft = laid.Plan.site.At(NearIsleTrail.RaftAt.x, NearIsleTrail.RaftAt.y) - seat;
            faces = Mathf.Atan2(raft.x, raft.y) * Mathf.Rad2Deg;
            height = p => laid.ground.Shape(p, out _, out _, out _);
            landing = laid.Plan.site.At(0f, 60f);
            reach = IslandPlan.NearIsleHalf;
        }
        else
        {
            own = placed.Find(p => p.key == int.Parse(said[1]));
            var (shape, on) = IslandsKeptInTheCore.Settled(seed, own, sites);
            var growth = IslandGrowth.For(shape, on, seed, WorldSites.WeatherFrom(seed));
            var trail = ViewTrails.Of(seed, own, sites, placed, shape, growth, Homes, null) ?? throw new InvalidOperationException($"{key} has no seat");
            centre = own.centre;
            (seat, faces, height, landing, reach) = (trail.seat, trail.faces, growth.Height, growth.trail.landing, shape.recipe.Reach);
            Console.WriteLine($"{key}: {trail.Line()}");
        }
        eye = height(seat) + ViewTrails.SitsAt;
        var all = placed.Where(p => p != own && World.Distance(p.centre, centre) < FarLampsLaid.Farthest).AsParallel().WithDegreeOfParallelism(4).Select(p => (p, homes: Homes(p))).Where(x => x.homes != null).ToList();
        Look(folder, key.Replace(':', '-') + "-seat", $"the seat, {eye:0.0} m up, facing {faces:0}", centre, seat, eye, faces, height, reach, all);
        var out_ = landing + landing.normalized * 300f;
        Look(folder, key.Replace(':', '-') + "-deck", "a deck 300 m off the landing, 2.5 m up", centre, out_, Outlook.BoatEye, faces, height, reach, all);
    }

    static bool Open(Func<Vector2, float> height, Vector2 from, float eye, Vector2 to, float top, float reach)
    {
        var way = (to - from).normalized;
        float away = (to - from).magnitude;
        for (float t = 3f; t < Mathf.Min(away, 2.5f * reach); t += 3f)
        {
            var p = from + way * t;
            if (Mathf.Abs(p.x) < reach && Mathf.Abs(p.y) < reach && height(p) is var h && h > 0f && h > Mathf.Lerp(eye, top, t / away)) return false;
        }
        return true;
    }

    static void Look(string folder, string name, string what, Vector2 centre, Vector2 from, float eye, float faces, Func<Vector2, float> height, float reach, List<(PlacedIsland p, LitHomes homes)> all)
    {
        Air clear = Air.Of(Air.Clear, 0f, 0f, 0.3f, 0f, 0f, 0f, 0f, Color.black), damp = Air.Of(Air.Clear, 0f, 0f, 0.8f, 0f, 0f, 0f, 0f, Color.black);
        var picture = new float[Wide * High * 3];
        float focal = High * 0.5f / Mathf.Tan(Fov * 0.5f * Mathf.Deg2Rad), dip = Mathf.Sqrt(2f * eye / Outlook.WorldRadius);
        for (int x = 0; x < Wide; x++)
        {
            float bearing = faces + Mathf.Atan((x - Wide * 0.5f) / focal) * Mathf.Rad2Deg, land = -10f;
            var way = IslandShape.Compass(bearing);
            for (float t = 3f; t < 2f * reach; t += 4f)
            {
                var p = from + way * t;
                if (Mathf.Abs(p.x) < reach && Mathf.Abs(p.y) < reach && height(p) is var h && h > 0f) land = Mathf.Max(land, (h - eye) / t);
            }
            float along = Mathf.Cos((bearing - faces) * Mathf.Deg2Rad);
            for (int y = 0; y < High; y++)
            {
                float slope = (High * 0.55f - y) / focal * along;
                var c = slope < land ? new Vector3(0.0035f, 0.004f, 0.005f) : slope < -dip ? new Vector3(0.006f, 0.009f, 0.014f) : Vector3.Lerp(new Vector3(0.017f, 0.023f, 0.036f), new Vector3(0.006f, 0.009f, 0.018f), Mathf.Clamp01(slope * 2.2f));
                int k = (y * Wide + x) * 3;
                (picture[k], picture[k + 1], picture[k + 2]) = (c.x, c.y, c.z);
            }
        }
        int seen = 0;
        var warm = CityNights.WarmFlame;
        foreach (var (p, homes) in all.OrderBy(x => World.Distance(x.p.centre, centre)))
            for (int i = 0; i < homes.lamps.Length; i++)
            {
                var off = World.Offset(centre, p.centre);
                var lamp = homes.lamps[i];
                var at = off + new Vector2(lamp.x, lamp.z);
                float away = (at - from).magnitude, up = lamp.y - Outlook.Sunk(eye, away);
                if (up <= 0f || !homes.ShowsTo(i, from - off, eye) || !Open(height, from, eye, at, up, reach)) continue;
                seen++;
                float half = Mathf.Clamp(Size * SizeTo / away, FarLampsLaid.LeastHalfDot, Size), bearing = Mathf.Repeat(Mathf.Atan2((at - from).x, (at - from).y) * Mathf.Rad2Deg, 360f), side = Mathf.DeltaAngle(faces, bearing);
                Console.WriteLine($"  from {what}: {away / 1000f:0.0} km at {bearing:0} degrees ({side:+0;-0} of the way it faces), {2f * half:0.0} dots across, {clear.Seen(away) * 100f:0}% through clear air, {damp.Seen(away) * 100f:0}% through damp");
                if (Mathf.Abs(side) > 45f) continue;
                float cx = Wide * 0.5f + focal * Mathf.Tan(side * Mathf.Deg2Rad), cy = High * 0.55f - focal * ((up - eye) / away) / Mathf.Cos(side * Mathf.Deg2Rad);
                const int fine = 8;
                for (int y = Mathf.FloorToInt(cy - half - 1f); y <= cy + half + 1f; y++)
                    for (int x = Mathf.FloorToInt(cx - half - 1f); x <= cx + half + 1f; x++)
                    {
                        if (x < 0 || y < 0 || x >= Wide || y >= High) continue;
                        float sum = 0f;
                        for (int s = 0; s < fine * fine; s++)
                        {
                            float u = (x + (s % fine + 0.5f) / fine - cx) / half, v = (y + (s / fine + 0.5f) / fine - cy) / half, soft = Mathf.Clamp01(1f - u * u - v * v);
                            sum += soft * soft;
                        }
                        float light = sum / (fine * fine) * FarLampsLaid.Bright * clear.Seen(away);
                        int k = (y * Wide + x) * 3;
                        picture[k] += warm.linear.r * light;
                        picture[k + 1] += warm.linear.g * light;
                        picture[k + 2] += warm.linear.b * light;
                    }
            }
        Console.WriteLine($"  from {what}: {seen} lamps seen of {all.Sum(x => x.homes.lamps.Length)} within {FarLampsLaid.Farthest / 1000f:0} km");
        using var f = new BinaryWriter(File.Create(Path.Combine(folder, name + ".ppm")));
        f.Write(System.Text.Encoding.ASCII.GetBytes($"P6 {Wide} {High} 255\n"));
        foreach (float c in picture) f.Write((byte)Mathf.RoundToInt(255f * Mathf.Pow(Mathf.Clamp01(c), 1f / 2.2f)));
    }
}
