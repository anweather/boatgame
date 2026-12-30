// The animals ashore before the bench's eyes (#246): the island's own life stepped by the clock with the eye for its crew, or a parade of one kind's poses, written as the one mesh the game draws. An eye named see<metres>-<Kind> stands so far from that kind's company and looks at it; --crew walk, run or creep walks it in, frame by frame.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

public sealed class Animals
{
    public const float HourSeconds = 50f, Frames = 10f;
    public string said = "";

    public readonly AshoreLife life;
    readonly View view;
    readonly Eyes eyes;
    readonly AshoreBody body = new();
    AshoreTrack crew = new();
    AshoreNow now;
    Vector3 from, target;
    int which = -1;
    readonly bool parade;
    readonly SeaLionLaid lion;
    int paraded;

    public static AshoreLife Life(IslandPlan plan, RaisedIsland island, int seed, bool seaLions = false)
    {
        var g = island.Of<IslandPlantsStep.Made>();
        var ground = new AshoreGround(plan.planted, plan.made, island.heights, island.n, island.step, plan.half, plan.radius, g.tall, g.solid);
        var others = IslandLayout.All(seed, IslandWorld.Current.HandMade(seed)).Select(p => p.centre).Where(c => (c - plan.centre).magnitude > 1f).OrderBy(c => (c - plan.centre).magnitude);
        var fish = Shoal.Of(plan).Where(s => s.kind == FishKind.Bait).Select(s => new Vector2(s.home.x, s.home.z) - plan.centre).OrderBy(p => (p - ground.landing).magnitude).Select(p => (Vector2?)p).FirstOrDefault();
        return new AshoreLife(ground, HourSeconds, Tall, others.First() - plan.centre, fish, seaLions);
    }

    static readonly Dictionary<int, float> talls = new();

    public static float Tall(PlantedPiece p)
    {
        int key = (int)p.kind * 16 + p.shape;
        if (!talls.TryGetValue(key, out float high)) talls[key] = high = IslandPlantShapes.Make(p.kind, p.shape, IslandPlantShapes.Level.Far).verts.Max(v => v.y);
        return high * p.high;
    }

    public Animals(IslandPlan plan, RaisedIsland island, int seed, View view, Eyes eyes)
    {
        this.view = view;
        this.eyes = eyes;
        parade = view.animals.StartsWith("parade", StringComparison.Ordinal);
        life = Life(plan, island, seed, view.animals.Contains("lion"));
        if (view.animals.StartsWith("lion", StringComparison.Ordinal)) lion = new SeaLionLaid(life, eyes);
        Console.WriteLine("ashore: " + string.Join(", ", life.herds.Select(h => $"{h.count} {h.kind} at {h.home.x:0},{h.home.y:0}")) + $"; landing {life.ground.landing}, fresh water {life.ground.fresh.Count} cells, radius {life.ground.radius}");
    }

    AshoreNow At(double clock) => new() { clock = clock, hour = Mathf.Repeat(view.hour + (float)(clock - view.clock) / HourSeconds, 24f), hourSeconds = HourSeconds, wind = -GroundLayersWind(), food = view.animals.Contains("fish") ? food : null, coming = view.animals.Contains("coming") ? Mathf.Clamp01((float)(clock - view.clock) / 6f) : 0f, hushes = view.animals.Contains("hush") ? new[] { new AshoreHush { from = view.clock + 2.5, till = view.clock + 60, at = life.herds[which < 0 ? 0 : which].home, reach = 200f } } : null };

    Vector2 GroundLayersWind() => life.ground.planted.weatherFrom.normalized * view.wind;

    AshoreFood[] food;

    public (Vector3, Vector3) Eye(string name, int frame)
    {
        if (lion != null) return lion.Eye(name);
        double clock = view.clock + frame / Frames;
        if (frame == 0) Begin(name, clock);
        now = At(clock);
        if (parade)
        {
            var one = view.animals.Substring(7).Split('+');
            float off = float.Parse(one[paraded % one.Length].Split(':')[1], CultureInfo.InvariantCulture);
            var ahead = new Vector3(target.x - from.x, 0f, target.z - from.z).normalized;
            var p = from + ahead * (off * 1.15f);
            return (from, new Vector3(p.x, eyes.Ground(new Vector2(p.x, p.z)) + 0.12f * off, p.z));
        }
        if (which >= 0 && (view.animals.Contains("egg") || view.animals.Contains("lead") || view.animals.Contains("crabheld"))) return Handled(clock, frame);
        if (which >= 0 && view.crew != null)
        {
            float pace = view.crew switch { "run" => 4.5f, "creep" => 0.55f, "walk" => 1.4f, _ => 0f };
            var way = target - from;
            way.y = 0f;
            float d = Mathf.Min(way.magnitude - 1.2f, Mathf.Max(0f, frame / Frames - 1.5f) * pace);
            var p = new Vector2(from.x, from.z) + new Vector2(way.x, way.z).normalized * d;
            var eye = new Vector3(p.x, eyes.Ground(p) + Eyes.Up, p.y);
            Feel(eye, clock);
            return (eye, Look(eye, frame));
        }
        Feel(from, clock);
        return (from, Look(from, frame));
    }

    (Vector3, Vector3) Handled(double clock, int frame)
    {
        var herd = life.herds[which];
        float t = frame / Frames;
        if (view.animals.Contains("egg"))
        {
            var nest = ((WalkingHerd)herd).nest;
            var way = (new Vector2(from.x, from.z) - nest).normalized;
            var p = nest + way * (1.3f + Mathf.Max(0f, t - 1.2f) * 1.25f);
            if (life.held.Count == 0 && t > 0.6f)
            {
                life.held.Add(new AshoreHeld { herd = which, k = 0, who = 0, deed = AshoreDeed.Egg, since = clock });
                ((WalkingHerd)herd).eggs--;
            }
            var eye = new Vector3(p.x, eyes.Ground(p) + Eyes.Up, p.y);
            Feel(eye, clock);
            var goose = life.Pose(which, 0, now, crew).at;
            return (eye, Vector3.Lerp(goose, new Vector3(nest.x, eyes.Ground(nest), nest.y), 0.25f) + Vector3.up * 0.3f);
        }
        var goats = herd as WalkingHerd;
        float along = 1.1f * t + 8f;
        var on = goats != null ? goats.trail.At(along) : new Vector2(from.x, from.z) + new Vector2(0.7f, 0.7f) * t;
        if (life.held.Count == 0)
        {
            life.held.Add(new AshoreHeld { herd = which, k = goats?.roped ?? 0, who = 0, deed = goats != null ? AshoreDeed.Led : AshoreDeed.Lifted, since = clock });
            for (int back = 24; back > 0; back--)
            {
                long tick = AshoreTrack.TickOf(clock) - back;
                crew.Begin(tick);
                crew.Put(tick, 0, goats != null ? goats.trail.At(along - back * 1.1f * AshoreTrack.Tick) : on);
            }
        }
        var at = new Vector3(on.x, eyes.Ground(on) + Eyes.Up, on.y);
        Feel(at, clock);
        var toward = life.Pose(which, life.held[0].k, now, crew).at;
        if (goats != null)
        {
            var back = new Vector3(toward.x - at.x, 0f, toward.z - at.z).normalized;
            life.hands[0] = at + back * 0.45f + Vector3.down * 0.55f + new Vector3(back.z, 0f, -back.x) * 0.2f;
            return (at, toward + Vector3.up * 0.75f);
        }
        life.hands[0] = at + new Vector3(0.38f, -0.32f, 0.38f);
        return (at, life.hands[0].Value);
    }

    Vector3 looked;

    Vector3 Look(Vector3 eye, int frame)
    {
        if (which < 0) return target;
        var h = life.herds[which];
        var seen = Enumerable.Range(0, h.count).Select(k => life.Pose(which, k, now, crew)).Where(p => !p.gone).Select(p => p.at).ToList();
        if (seen.Count == 0) return frame == 0 ? looked = target : looked;
        var nearest = seen.OrderBy(p => (p - target).magnitude).Take(Mathf.Max(1, seen.Count / 2)).ToList();
        var mean = nearest.Aggregate(Vector3.zero, (a, b) => a + b) / nearest.Count + Vector3.up * 0.2f;
        looked = frame == 0 ? mean : Vector3.Lerp(looked, mean, 0.06f);
        return looked;
    }

    void Feel(Vector3 eye, double clock)
    {
        long tick = AshoreTrack.TickOf(clock);
        for (long t = crew.Newest == long.MinValue ? tick - 240 : crew.Newest + 1; t <= tick; t++)
        {
            crew.Begin(t);
            crew.Put(t, 0, new Vector2(eye.x, eye.z));
            life.Step(At(t * (double)AshoreTrack.Tick), crew);
        }
    }

    void Begin(string name, double clock)
    {
        crew = new AshoreTrack();
        foreach (var h in life.herds) h.Forget();
        which = -1;
        life.held.Clear();
        if (!name.StartsWith("see", StringComparison.Ordinal))
        {
            (from, target) = eyes.Of(name);
            return;
        }
        var parts = name.Substring(3).Split('-');
        float off = float.Parse(parts[0], CultureInfo.InvariantCulture);
        var kind = Enum.Parse<AshoreKind>(parts[1], true);
        int nth = parts.Length > 2 ? int.Parse(parts[2]) : 0;
        var all = Enumerable.Range(0, life.herds.Count).Where(i => life.herds[i].kind == kind).ToList();
        if (all.Count == 0) throw new ArgumentException($"no {kind} here, only {string.Join(", ", life.herds.Select(h => h.kind).Distinct())}");
        which = all[Mathf.Min(nth, all.Count - 1)];
        now = At(clock);
        var herd = life.herds[which];
        var seen = Enumerable.Range(0, herd.count).Select(k => herd.Pose(k, now)).Where(p => !p.gone).Select(p => p.at).ToList();
        var middle = seen.Count > 0 ? seen.OrderBy(p => seen.Sum(q => (q - p).magnitude)).First() : new Vector3(herd.home.x, eyes.Ground(herd.home), herd.home.y);
        target = middle;
        food = new[] { new AshoreFood { at = new Vector2(middle.x, middle.z) + new Vector2(1.5f, 1f), since = clock + 0.5 } };
        var foot = new Vector2(middle.x, middle.z);
        float best = float.MinValue;
        for (int k = 0; k < 48; k++)
        {
            float a = k * Mathf.PI / 24f;
            var p = foot + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * off;
            float g = eyes.Ground(p);
            if (g < 0.1f || !eyes.Free(p, 0.9f)) continue;
            var eye = new Vector3(p.x, g + Eyes.Up, p.y);
            float score = 0f;
            for (float d = 1f; d < off; d += 0.7f)
            {
                var q = Vector3.Lerp(eye, middle + Vector3.up * 0.25f, d / off);
                float over = q.y - eyes.Ground(new Vector2(q.x, q.z));
                if (over < 0.02f) score -= 5f;
                if (!eyes.Free(new Vector2(q.x, q.z), 0.35f)) score -= 1f;
            }
            score += (p - life.ground.landing).magnitude * -0.004f + 0.3f * Vector2.Dot((p - foot).normalized, new Vector2(0.4f, -0.9f));
            if (score <= best) continue;
            best = score;
            from = eye;
        }
        if (best == float.MinValue) from = middle + new Vector3(off, Eyes.Up, 0f);
    }

    public int Write(string folder, string id, Vector3 eye, Vector3 at)
    {
        body.Clear();
        if (parade) Parade(eye, at);
        else if (lion != null)
        {
            lion.Put(body, eye);
            said = lion.Said;
        }
        else
        {
            var seen = life.Draw(body, eye, (at - eye).normalized, 0.5f, now, crew);
            said = $"{seen.bodies} bodies, {seen.triangles} triangles, hour {now.hour:0.00}";
        }
        var v = new List<float>(body.corners * 10);
        for (int i = 0; i < body.corners; i++)
        {
            Vector3 p = body.verts[i], n = body.normals[i];
            Color c = body.colours[i];
            v.AddRange(new[] { p.x, p.y, p.z, n.x, n.y, n.z, c.r, c.g, c.b, c.a });
        }
        Bytes.Write(Path.Combine(folder, id + "-ashore.bin"), v);
        Bytes.Write(Path.Combine(folder, id + "-ashore-tris.bin"), body.tris.Take(body.indices).ToArray());
        return body.indices;
    }

    void Parade(Vector3 eye, Vector3 at)
    {
        var all = view.animals.Substring(7).Split('+');
        var words = ("parade:" + all[paraded++ % all.Length]).Split(':');
        var kind = Enum.Parse<AshoreKind>(words[1], true);
        float off = float.Parse(words[2], CultureInfo.InvariantCulture), apart = float.Parse(words[3], CultureInfo.InvariantCulture);
        var ahead = new Vector3(at.x - eye.x, 0f, at.z - eye.z).normalized;
        var side = new Vector3(ahead.z, 0f, -ahead.x);
        float look = Mathf.Atan2(ahead.x, ahead.z);
        var poses = Poses(kind);
        for (int i = 0; i < poses.Count; i++)
        {
            int row = i / 5, col = i % 5;
            var p = eye + ahead * (off + row * apart * 1.15f) + side * ((col - 2f) * apart);
            var pose = poses[i];
            float g = Mathf.Max(eyes.Ground(new Vector2(p.x, p.z)), 0f);
            pose.at = new Vector3(p.x, g + pose.at.y, p.z);
            pose.kind = kind;
            pose.up = Vector3.up;
            pose.size = pose.size > 0f ? pose.size : 1f;
            pose.facing += look + Mathf.PI * 0.5f;
            pose.tint = pose.tint > 0f ? pose.tint : i * 0.23f % 1f;
            AshoreShapes.Put(body, pose, eye);
        }
        said = $"{poses.Count} poses, {body.Tris} triangles, {body.Tris / Mathf.Max(poses.Count, 1)} each";
    }

    static List<AshorePose> Poses(AshoreKind kind)
    {
        AshorePose P(float go = 0f, float stride = 0f, float bow = 0f, float rest = 0f, float own = 0f, float wings = 0f, float beat = 1f, float up = 0f, float turn = 0f, float climb = 0f, float look = 0f) =>
            new() { go = go, stride = stride, bow = bow, rest = rest, own = own, wings = wings, beat = beat, at = Vector3.up * up, facing = turn, climb = climb, look = look };
        AshorePose L(float fore = 0f, float go = 0f, float stride = 0f, float own = 0f, float bow = 0f, float rest = 0f, float hind = 0f, float heard = 0f, float paw = 0f, float roll = 0f, float look = 0f, float turn = 0f, float tint = 0.05f, float climb = 0f, float up = 0f, float size = 1f) =>
            new() { fore = fore, go = go, stride = stride, own = own, bow = bow, rest = rest, hind = hind, heard = heard, paw = paw, roll = roll, look = look, facing = turn, tint = tint, climb = climb, beat = 1f, at = Vector3.up * up, size = size };
        return kind switch
        {
            AshoreKind.SeaLion => new() { L(rest: 1f), L(1f), L(1f, own: 1f, bow: -0.8f, turn: -0.9f), L(rest: 1f, roll: 0.45f, look: 0.5f, turn: 0.7f, tint: 0.7f, size: 0.8f), L(0.9f, tint: 0.8f, size: 0.8f, turn: -1.57f), L(0.4f, 1f, 0.1f), L(0.4f, 2f, 0.1f, own: 0.7f), L(0.5f, 2f, 0.45f, own: 0.7f), L(0.5f, 2f, 0.75f, own: 1f, turn: -1.1f), L(0.8f, 1f, 0.6f, own: 1f, heard: 1f), L(0.6f, paw: 1f, look: 0.7f), L(1f, own: 1f, bow: -0.4f, turn: -1.57f), L(0.7f, 1f, 0.3f, turn: 1.57f, climb: 1f), L(0.15f, turn: 0.3f), L(0.8f, hind: 1f, climb: 1f, bow: -0.3f, up: 0.4f) },
            AshoreKind.Goat => new() { P(), P(bow: 1f), P(1f, 0.15f), P(1f, 0.4f, turn: 0.7f), P(rest: 1f), P(bow: -1f, turn: -1.4f), P(2f, 0.1f), P(2f, 0.5f), P(2f, 0.8f, turn: 0.6f), P(look: 0.8f) },
            AshoreKind.Deer => new() { P(own: 1f), P(bow: 1f), P(1f, 0.15f), P(1f, 0.4f, turn: 0.7f), P(rest: 1f), P(bow: -1f, turn: -1.4f), P(2f, 0.1f), P(2f, 0.5f, own: 1f), P(2f, 0.8f, turn: 0.6f), P(bow: -1f, look: 0.8f) },
            AshoreKind.Rabbit => new() { P(), P(bow: 1f), P(bow: -1f), P(1f, 0.3f), P(rest: 1f), P(2f, 0.15f), P(2f, 0.5f), P(2f, 0.85f), P(bow: -1f, turn: -1.5f), P(turn: 1.6f) },
            AshoreKind.Crab => new() { P(turn: -1.57f), P(turn: -1.2f, own: 1f), P(1f, 0.2f, turn: -1.57f), P(turn: 1.57f), P(turn: 0f) },
            AshoreKind.Seal => new() { P(rest: 0.3f), P(rest: 1f, bow: -0.3f), P(1f, 0.3f), P(bow: -1f, turn: -0.9f), P(own: 1f, turn: -1.5f) },
            AshoreKind.Frog => new() { P(turn: -0.9f), P(own: 1f), P(1f, 0.5f), P(1f, 0.3f, turn: 0.5f), P(turn: -1.57f, own: 1f) },
            AshoreKind.FruitBat => new() { P(up: 0.9f), P(up: 0.9f, own: 1f, turn: 0.6f), P(1f, wings: 1f, beat: 1.4f, up: 0.9f), P(1f, wings: 1f, beat: 4.6f, up: 0.9f, turn: -1f), P(1f, wings: 1f, beat: 0f, up: 1.2f, turn: 1.5f) },
            _ => new() { P(), P(bow: 1f), P(1f, 0.2f, turn: 0.5f), P(bow: -1f, own: 1f, turn: -0.6f), P(rest: 1f), P(1f, wings: 1f, beat: 1.5f, up: 1.1f), P(1f, wings: 1f, beat: 4.7f, up: 1.1f, turn: 0.8f), P(0.2f, wings: 1f, up: 1.1f, turn: -1.2f), P(own: 1f), P(turn: -1.57f) },
        };
    }
}
