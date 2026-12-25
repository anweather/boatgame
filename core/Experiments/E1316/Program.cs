// Experiment #1316 (T162): should an island's springs rise where its rock says water comes out, where now the forest island's stream rises at a fixed share of its valley and a made island's spring sits on any inland spot? dotnet run --project core/Experiments/E1316 -c Release -- <folder>
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class Program
{
    const float Tight = 0.1f, Porous = 0.35f, LeastArea = 5000f, HeadShare = 0.01f, Cell = 8f;

    static List<float> Contacts(CliffBeds beds)
    {
        var levels = new List<float>();
        for (int k = 0; k + 1 < beds.beds.Count; k++)
            if (beds.beds[k].Permeability <= Tight && beds.beds[k + 1].Permeability >= Porous) levels.Add(beds.beds[k].top);
        return levels;
    }

    static void Forest(int seeds, List<string> said, List<Picture> pics)
    {
        said.Add("| seed | today's spring: ground m, its water m | contacts the valley floor crosses (m) | the rock's spring: m up, along the valley from today's m, catchment m2 | the falls' top m | the contact nearest today's spring above the falls: m up, m from today's, along the valley m, catchment m2 | seep bands on the sea cliff (m, at its wettest seep) | spring's bed on the cliff, m |");
        said.Add("|---|---|---|---|---|---|---|---|");
        for (int seed = 1; seed <= seeds; seed++)
        {
            var plan = IslandPlan.MakeForest(seed, IslandPlan.MakeKeptHome(seed));
            var t = plan.tall;
            var cliffs = ForestCliffs.Of(plan);
            var beds = cliffs.beds;
            var contacts = Contacts(beds);
            var c = plan.centre;
            var spring = t.stream[0];
            var mouth = t.streamMouth;
            var up = (t.top - mouth).normalized;
            float todayHigh = plan.Height(spring);
            var crossed = new List<(float h, float along, Vector2 at, float area)>();
            float lastG = plan.Height(mouth);
            float run = (t.top - mouth).magnitude;
            for (float d = 2f; d < run; d += 2f)
            {
                var at = mouth + up * d;
                float g = plan.Height(at);
                var local = at - c;
                float datum = beds.Datum(local);
                foreach (float lv in contacts)
                {
                    float z = lv + datum;
                    if (lastG < z && g >= z) crossed.Add((z, d, at, cliffs.flow.AreaNear(local, 10f)));
                }
                lastG = g;
            }
            var fed = crossed.Where(x => x.area >= LeastArea).ToList();
            var rock = fed.Count > 0 ? fed.OrderByDescending(x => x.h).First() : default;
            float todayAlong = Vector2.Dot(spring - mouth, up);
            var sea = cliffs.sea;
            int wettest = 0;
            for (int i = 0; i < sea.ns; i++)
                if (sea.seep[i] > sea.seep[wettest]) wettest = i;
            var cliffAt = sea.frame.Point(wettest * CliffFace.Ds);
            float cliffDatum = beds.Datum(cliffAt);
            var bands = contacts.Select(lv => lv + cliffDatum).Where(z => z > CliffFace.WaveHigh * 0.5f && z < sea.topZ[wettest]).ToList();
            var above = crossed.Where(x => x.h > t.fallsHigh).OrderBy(x => Mathf.Abs(x.h - todayHigh)).ToList();
            string nearest = above.Count > 0 ? $"{above[0].h:0.0}, {above[0].h - todayHigh:+0.0;-0.0}, {above[0].along - todayAlong:+0;-0}, {above[0].area:0}" : "none";
            string onCliff = fed.Count > 0 ? $"{rock.h - beds.Datum(rock.at - c) + cliffDatum:0.0}" : "-";
            said.Add($"| {seed} | {todayHigh:0.0}, {t.streamLevel[0]:0.0} | {string.Join(", ", crossed.Select(x => x.h.ToString("0")))} | {(fed.Count > 0 ? $"{rock.h:0.0}, {rock.along - todayAlong:+0;-0}, {rock.area:0}" : "none fed")} | {t.fallsHigh:0.0} | {nearest} | {string.Join(", ", bands.Select(z => z.ToString("0.0")))} | {onCliff} |");
            if (pics.Count < 4)
            {
                var xs = new List<float>();
                var gs = new List<float>();
                for (float d = 0f; d < run; d += 2f)
                {
                    xs.Add(d - run * 0.5f);
                    gs.Add(plan.Height(mouth + up * d));
                }
                float half = run * 0.5f;
                var pic = Land2.Sections(new[] { (xs.ToArray(), gs.ToArray(), new Color(0.35f, 0.3f, 0.25f)) }, half, -5f, TallLand.Peak + 10f, 520, 200);
                float X(float d) => (d - run * 0.5f + half) / (2f * half) * 519f;
                float Y(float v) => 199f - (v + 5f) / (TallLand.Peak + 15f) * 199f;
                foreach (float lv in contacts)
                    for (float d = 0f; d < run; d += 4f)
                    {
                        float z = lv + beds.Datum(mouth + up * d - c);
                        if (z > -5f && z < TallLand.Peak + 10f) pic.Set((int)X(d), (int)Y(z), 0.3f, 0.55f, 0.9f);
                    }
                pic.Dot((int)X(todayAlong), (int)Y(todayHigh), 4, 0.9f, 0.2f, 0.1f);
                if (fed.Count > 0) pic.Dot((int)X(rock.along), (int)Y(rock.h), 4, 0.1f, 0.6f, 0.9f);
                pics.Add(pic);
            }
        }
    }

    static float Curvature(Func<Vector2, float> h, Vector2 p, float r)
    {
        float around = 0f;
        for (int k = 0; k < 8; k++)
        {
            float a = k * Mathf.PI / 4f;
            around += h(p + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r);
        }
        return around / 8f - h(p);
    }

    public static void Main(string[] args)
    {
        string folder = args.Length > 0 ? args[0] : "e1316";
        Directory.CreateDirectory(folder);
        var said = new List<string>();
        var sections = new List<Picture>();
        Forest(20, said, sections);
        foreach (var s in said) Console.WriteLine(s);
        Relief.Column(sections).Save(Path.Combine(folder, "forest-valleys.png"));

        Console.WriteLine();
        Console.WriteLine("| island | today's spring: height m, catchment m2, ground round it 16 m out (+ hollow, - crest) | the flood's spring: height m, catchment m2, ground round it | apart m |");
        Console.WriteLine("|---|---|---|---|");
        var plans = new List<Picture>();
        int found = 0, crestToday = 0, crestNew = 0;
        var biomes = Biomes.All.ToArray();
        for (int seed = 1; found < 10 && seed < 4000; seed++)
        {
            var r = IslandRecipe.Of(biomes[seed % biomes.Length], 17000 + seed * 7919);
            if (r.peak < 20f) continue;
            var shape = IslandMaker.Fitted(r, out int tries);
            if (tries > 1) continue;
            var sites = SitePlanner.Plan(shape);
            var spring = sites.sites.FirstOrDefault(x => x.type.id == "spring");
            if (spring == null) continue;
            found++;
            float reach = r.Reach;
            int n = Mathf.Clamp(Mathf.CeilToInt(2f * reach / Cell), 32, 360);
            float step = 2f * reach / (n - 1);
            var origin = new Vector2(-reach, -reach);
            var hs = new float[n * n];
            for (int j = 0; j < n; j++)
                for (int i = 0; i < n; i++) hs[j * n + i] = shape.Natural(origin + new Vector2(i * step, j * step));
            var f = new Flood(hs, n, n, step);
            float land = hs.Count(v => v > 0f) * step * step;
            float least = Mathf.Max(land * HeadShare, 3 * step * step);
            int best = -1;
            for (int c = 0; c < n * n; c++)
            {
                if (hs[c] <= 2f || f.area[c] < least) continue;
                bool head = true;
                int x = c % n, y = c / n;
                for (int dy = -1; dy <= 1 && head; dy++)
                    for (int dx = -1; dx <= 1; dx++)
                    {
                        int ox = x + dx, oy = y + dy;
                        if (ox < 0 || oy < 0 || ox >= n || oy >= n) continue;
                        int o = oy * n + ox;
                        if (f.flow[o] == c && f.area[o] >= least) head = false;
                    }
                if (!head) continue;
                var p = f.At(c, origin);
                if (shape.Inland(p, out _) < 25f) continue;
                if (best < 0 || hs[c] > hs[best]) best = c;
            }
            Func<Vector2, float> nat = shape.Natural;
            float AreaAt(Vector2 p)
            {
                int i = Mathf.RoundToInt((p.x - origin.x) / step), j = Mathf.RoundToInt((p.y - origin.y) / step);
                float most = 0f;
                for (int dj = -1; dj <= 1; dj++)
                    for (int di = -1; di <= 1; di++)
                    {
                        int ii = Mathf.Clamp(i + di, 0, n - 1), jj = Mathf.Clamp(j + dj, 0, n - 1);
                        most = Mathf.Max(most, f.area[jj * n + ii]);
                    }
                return most;
            }
            float ct = Curvature(nat, spring.at, 16f);
            if (ct < 0f) crestToday++;
            string fresh = "none";
            Vector2 at = spring.at;
            if (best >= 0)
            {
                at = f.At(best, origin);
                float cn = Curvature(nat, at, 16f);
                if (cn < 0f) crestNew++;
                fresh = $"{nat(at):0.0}, {AreaAt(at):0}, {cn:+0.00;-0.00} | {(at - spring.at).magnitude:0}";
            }
            Console.WriteLine($"| {r.biome.id} {r.form} r {r.radius:0} m peak {r.peak:0} m (seed {r.seed}) | {nat(spring.at):0.0}, {AreaAt(spring.at):0}, {ct:+0.00;-0.00} | {fresh} |");
            if (plans.Count < 8)
            {
                var rel = Relief.Of(nat, r.OwnLandReach + 20f, 2f);
                var pic = rel.Hillshade(300, 1.3f);
                for (int c = 0; c < n * n; c++)
                {
                    if (hs[c] <= 0.5f || f.area[c] < least) continue;
                    var (x, y) = Land2.OnPlan(rel, f.At(c, origin), 300);
                    if (x >= 0 && y >= 0 && x < 300 && y < 300) pic.Set(x, y, 0.3f, 0.5f, 0.9f);
                }
                var (sx, sy) = Land2.OnPlan(rel, spring.at, 300);
                pic.Dot(sx, sy, 5, 0.9f, 0.15f, 0.1f);
                if (best >= 0)
                {
                    var (nx, ny) = Land2.OnPlan(rel, at, 300);
                    pic.Dot(nx, ny, 5, 0.1f, 0.7f, 0.95f);
                }
                plans.Add(pic);
            }
        }
        Console.WriteLine($"on a crest (the ground round it lower): today {crestToday} of {found}, the flood's {crestNew} of {found}");
        Relief.Column(new[] { Relief.Row(plans.Take(4).ToList()), Relief.Row(plans.Skip(4).Take(4).ToList()) }).Save(Path.Combine(folder, "made-springs.png"));
    }
}
