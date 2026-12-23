// Seeded walks through a town's people (#149, PeopleMakeWay) for the tests and the island tool's from-above drawing: players of one to four sent along a place's ways as bodies that look where they like (walking, running at people, stopping in the middle, standing in the narrow, four abreast), and a judge of every frame: who came too near by their own steps, who went into a wall or through somebody, who jerked or slid, and who was not back on their way two seconds after.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public sealed class WayPlace
{
    public string name;
    public IWayPeople folk;
    public VillageLife life;
    public WayGround ground;
    public List<(Vector2[] line, float half)> ways;
    public float from, until;

    public static WayGround Kept(string key)
    {
        var d = new DirectoryInfo(AppContext.BaseDirectory);
        while (d != null && !Directory.Exists(Path.Combine(d.FullName, "unity", "Assets", "Boat", "People"))) d = d.Parent;
        return WayGround.Read(File.ReadAllBytes(Path.Combine(d.FullName, "unity", "Assets", "Resources", "Ways", key + ".bytes")));
    }

    public static WayPlace Caps(PeopleRows rows, IReadOnlyDictionary<string, PersonFrame> frames, CapHour hour = CapHour.Dusk)
    {
        var ground = Kept(CapLanding.Key);
        var life = CapTownAlive.Of(hour, rows.All, frames, 900f, ground);
        return new WayPlace { name = "the caps", life = life, folk = new LiveWay(life), ground = ground, ways = CapLanding.Plan.ways.Where(w => w.kind != CapWay.Door).Select(w => (w.line, w.half)).ToList(), until = 700f };
    }

    public static WayPlace Home(PeopleRows rows, IReadOnlyDictionary<string, PersonFrame> frames)
    {
        HomeIslandGround.Fill();
        var plan = HomeVillageMade.Plan;
        var alive = HomeVillageAlive.Of(plan, HomeVillageAlive.Crowd(TalkTowns.Home(plan, null), plan), rows, frames, 3);
        return new WayPlace { name = "the home village", life = alive.life, folk = new LiveWay(alive.life), ground = TownWayGround.OfHome(plan, 0f), ways = plan.ways.Select(w => (w.line, 1f)).ToList(), from = 7f * alive.secondsAnHour, until = 20f * alive.secondsAnHour };
    }

    public static WayPlace Stilts(PeopleRows rows, IReadOnlyDictionary<string, PersonFrame> frames, int people = 170)
    {
        var plan = TestGroundVillages.Plan(StiltQuarter.Key);
        var ground = Kept(StiltQuarter.Key);
        var figures = new List<TownFigure>();
        float all = plan.ways.Sum(w => LengthOf(w.line));
        for (int i = 0; i < people; i++)
        {
            float U(int k) => Seeded.Unit(5, i, k);
            float along = U(1) * all;
            var way = plan.ways.First(w => (along -= LengthOf(w.line)) <= 0f);
            float length = LengthOf(way.line), pace = 0.85f + 0.4f * U(2), side = (way.half - 0.35f) * (0.3f + 0.5f * U(3)), start = U(4) * length;
            bool goes = U(5) < 0.55f && length > 8f, child = U(6) < 0.2f;
            Vector3 At(float gone)
            {
                float round = Mathf.Repeat(gone, 2f * length), at = round <= length ? round : 2f * length - round, sign = round <= length ? 1f : -1f;
                var p = PointAt(way.line, at, out var heads);
                var on = p + new Vector2(heads.y, -heads.x) * (side * sign * Mathf.Clamp01(Mathf.Min(at, length - at) / 1.5f));
                return new Vector3(on.x, plan.DeckAt(on), on.y);
            }
            var f = new TownFigure { at = At(start), turn = 360f * U(7), child = child, seat = 0.4f, doing = goes ? U(8) < 0.3f ? TownDoing.Carry : TownDoing.Go : U(8) < 0.6f ? TownDoing.Stand : U(8) < 0.8f ? TownDoing.Work : TownDoing.Sit, pace = pace };
            if (float.IsInfinity(f.at.y) || ground.Clear(new Vector2(f.at.x, f.at.z)) < 0.15f || !goes && figures.Any(o => (o.at - f.at).magnitude < 0.7f)) continue;
            if (goes && Enumerable.Range(0, (int)(length / 0.2f)).Any(k => At(k * 0.2f) is var a && At(2f * length - k * 0.2f) is var b && (ground.Clear(new Vector2(a.x, a.z)) < 0.2f || ground.Clear(new Vector2(b.x, b.z)) < 0.2f))) continue;
            if (goes) f.way = Enumerable.Range(0, 900).Select(k => At(start + k * 0.7f * pace)).ToArray();
            if (f.doing == TownDoing.Sit) f.at += Vector3.up * f.seat;
            figures.Add(f);
        }
        var life = TownAlive.Of(2, figures, rows.All, frames);
        return new WayPlace { name = "the stilts", life = life, folk = new LiveWay(life), ground = ground, ways = plan.ways.ToList(), until = 420f };
    }

    public static float LengthOf(Vector2[] line)
    {
        float l = 0f;
        for (int i = 1; i < line.Length; i++) l += Vector2.Distance(line[i - 1], line[i]);
        return l;
    }

    public static Vector2 PointAt(Vector2[] line, float along, out Vector2 way)
    {
        way = Vector2.up;
        for (int i = 1; i < line.Length; i++)
        {
            float l = Vector2.Distance(line[i - 1], line[i]);
            if (l < 1e-5f) continue;
            way = (line[i] - line[i - 1]) / l;
            if (along <= l || i == line.Length - 1) return line[i - 1] + way * Mathf.Min(along, l);
            along -= l;
        }
        return line[^1];
    }
}

public enum WayManner { Walks, Runs, StopsInTheMiddle, StandsInTheNarrow, Abreast }

public sealed class WayWalk
{
    public WayManner manner;
    public int players;
    public float start, seconds;
    public Func<float, WayPlayer[], int> at;

    public static WayWalk Of(WayPlace place, int seed, int players)
    {
        float U(int k) => Seeded.Unit(seed, k, 77);
        var w = new WayWalk { players = players, manner = (WayManner)(seed % 5), seconds = 14f + 6f * U(1), start = Mathf.Lerp(place.from, place.until - 30f, U(2)) };
        if (players < 2 && w.manner == WayManner.Abreast) w.manner = WayManner.Walks;
        var folk = new List<Vector3>();
        for (int i = 0; i < place.folk.Count; i++) folk.Add(place.folk.At(i, w.start).at);
        float best = -1f;
        (Vector2[] line, float half) way = place.ways[0];
        float from = 0f;
        for (int k = 0; k < 24; k++)
        {
            var c = place.ways[(int)(U(100 + k) * place.ways.Count) % place.ways.Count];
            float l = WayPlace.LengthOf(c.line), s = U(200 + k) * Mathf.Max(0f, l - 20f);
            if (l < 5f) continue;
            float met = 0f;
            for (float d = s; d < Mathf.Min(l, s + 20f); d += 2f)
            {
                var p = WayPlace.PointAt(c.line, d, out _);
                met += folk.Count(f => (new Vector2(f.x, f.z) - p).magnitude < 3f);
            }
            if (w.manner is WayManner.StandsInTheNarrow or WayManner.Abreast) met *= 1.2f / (c.half + 0.4f);
            if (met + U(300 + k) <= best) continue;
            (best, way, from) = (met + U(300 + k), c, s);
        }
        float length = WayPlace.LengthOf(way.line), pace = w.manner == WayManner.Runs ? 3.4f : 1.2f + 0.4f * U(4);
        bool back = U(5) < 0.5f;
        float Gone(float t) => w.manner switch
        {
            WayManner.StopsInTheMiddle => pace * (t < 5f ? t : t < 9f ? 5f : t - 4f),
            WayManner.StandsInTheNarrow => pace * Mathf.Min(t, 3f),
            _ => pace * t,
        };
        Vector2 Spot(int p, float t)
        {
            float gone = from + Gone(Mathf.Max(0f, t)) - (w.manner == WayManner.Abreast ? 0f : 1.1f * p) + 3.3f, round = Mathf.Repeat(gone, 2f * length), s = round <= length ? round : 2f * length - round;
            if (back) s = length - s;
            var at = WayPlace.PointAt(way.line, s, out var heads);
            float room = Mathf.Max(0f, way.half - 0.3f), side = w.manner == WayManner.Abreast ? (p - (players - 1) * 0.5f) * Mathf.Min(0.8f, 2f * room / Mathf.Max(1, players - 1)) : room * 0.7f * Mathf.Sin(t * 0.35f + 6f * U(10 + p));
            return at + new Vector2(heads.y, -heads.x) * side;
        }
        w.at = (t, into) =>
        {
            for (int p = 0; p < players; p++)
            {
                Vector2 now = Spot(p, t), was = Spot(p, t - 1f / 30f);
                var going = (now - was) * 30f;
                if (going.magnitude > 5f) going = Vector2.zero;
                into[p] = new WayPlayer { at = new Vector3(now.x, place.ground.Floor(now, 0f), now.y), going = going };
            }
            return players;
        };
        return w;
    }
}

public sealed class WayJudged
{
    public int frames, met, tooNear, walls, through, throughClock, slid, jerked, left, crowded, aside, waits, runInto, turnedHard;
    public float nearest = float.MaxValue, farthestOff, longestBehind, leftBehind, worstSpeed;
    public readonly List<string> said = new();

    public void Add(WayJudged o)
    {
        frames += o.frames;
        met += o.met;
        tooNear += o.tooNear;
        walls += o.walls;
        through += o.through;
        throughClock += o.throughClock;
        slid += o.slid;
        jerked += o.jerked;
        left += o.left;
        crowded += o.crowded;
        aside += o.aside;
        waits += o.waits;
        runInto += o.runInto;
        turnedHard += o.turnedHard;
        nearest = Mathf.Min(nearest, o.nearest);
        farthestOff = Mathf.Max(farthestOff, o.farthestOff);
        longestBehind = Mathf.Max(longestBehind, o.longestBehind);
        leftBehind = Mathf.Max(leftBehind, o.leftBehind);
        worstSpeed = Mathf.Max(worstSpeed, o.worstSpeed);
        said.AddRange(o.said);
    }

    public override string ToString() => $"{frames} frames, {met} people met, {aside} stepped aside, {waits} waited; too near by their own steps {tooNear}, players walked into {runInto}, into a wall {walls}, through somebody {through} (the clock alone has {throughClock}), slid {slid}, jerked {jerked}, turned hard {turnedHard}, not back after two seconds {left} (and {crowded} beside somebody who stands on their way); farthest aside {farthestOff:0.00} m, longest behind {longestBehind:0.0} s, still behind two seconds after {leftBehind:0.0} s, fastest {worstSpeed:0.0} m/s";

    public static Vector2 Flat(Vector3 v) => new(v.x, v.z);

    public static WayJudged Of(WayPlace place, WayWalk walk, float rate = 30f, Action<float, PeopleMakeWay, Vector3[], WayPlayer[], int> seen = null)
    {
        var j = new WayJudged();
        int n = place.folk.Count;
        var way = new PeopleMakeWay(9, n, place.ground);
        var clock = new Vector3[n];
        var players = new WayPlayer[4];
        Vector2[] was = new Vector2[n], speed = new Vector2[n], clockWas = new Vector2[n];
        float[] steps = new float[n], turns = new float[n], shutAt = Enumerable.Repeat(-1000f, n).ToArray();
        bool[] on = new bool[n], moved = new bool[n], waited = new bool[n], met = new bool[n];
        int[] into = new int[n], hits = new int[n];
        var close = new HashSet<(int, int)>();
        var parted = new HashSet<(int, int)>();
        var clockClose = new HashSet<(int, int)>();
        float dt = 1f / rate;
        int all = (int)(walk.seconds * rate), after = (int)(2f * rate);
        for (int f = 0; f < all + after + 1; f++)
        {
            float t = walk.start + f * dt;
            for (int i = 0; i < n; i++)
            {
                var s = place.folk.At(i, t);
                clock[i] = place.life != null && place.life.people[i].StayAt(t) == null ? new Vector3(0f, -1e5f, 0f) : s.at;
            }
            int many = f <= all ? walk.at(t - walk.start, players) : 0;
            way.Step(place.folk, clock, t, dt, players, many);
            seen?.Invoke(t, way, clock, players, many);
            j.frames++;
            for (int i = 0; i < n; i++)
            {
                var a = way.Of(i);
                if (!a.on)
                {
                    if (on[i]) parted.RemoveWhere(q => q.Item1 == i || q.Item2 == i);
                    on[i] = false;
                    continue;
                }
                var at = Flat(a.at);
                var own = Flat(place.folk.At(i, t - a.behind).at);
                float off = (at - own).magnitude;
                if (place.ground.Clear(own) < 0.13f) shutAt[i] = t;
                j.farthestOff = Mathf.Max(j.farthestOff, off);
                j.longestBehind = Mathf.Max(j.longestBehind, Mathf.Abs(a.behind));
                if (off > 3f && j.said.Count(q => q.StartsWith("FAR")) < 2) j.said.Insert(0, $"FAR {place.name} {walk.manner} {walk.start:0.0} at {t - walk.start:0.00}: {i} {off:0.00} off, behind {a.behind:0.0}, at {at} own {own}");
                if (off > 0.12f) moved[i] = true;
                if (a.waits) waited[i] = true;
                var step = on[i] ? at - was[i] : Vector2.zero;
                var v = step / dt;
                for (int p = 0; p < many; p++)
                {
                    if (Mathf.Abs(players[p].at.y - a.at.y) > 1.5f) continue;
                    var to = Flat(players[p].at) - at;
                    float d = to.magnitude;
                    if (d < 3f) met[i] = true;
                    j.nearest = Mathf.Min(j.nearest, d);
                    if (d >= PeopleMakeWay.PlayerApart - 0.005f || !on[i]) continue;
                    bool between = Enumerable.Range(0, many).Any(o => o != p && (Flat(players[o].at) - at).magnitude < 0.75f);
                    if (f > rate && !between && Vector2.Dot(step, to.normalized) > Mathf.Max(0.004f, -Vector2.Dot(players[p].going, to.normalized) * dt))
                    {
                        if (hits[i] == 0) j.said.Insert(0, $"{place.name} {walk.manner} from {walk.start:0.0} s, at {t - walk.start:0.00}: person {i} {place.folk.At(i, t).who} stepped to {d:0.00} m at {at.x:0.0},{at.y:0.0}");
                        hits[i]++;
                    }
                    else into[i]++;
                }
                if (on[i])
                {
                    float progress = (own - clockWas[i]).magnitude, own_ = a.steps - steps[i];
                    j.worstSpeed = Mathf.Max(j.worstSpeed, v.magnitude);
                    if (Mathf.Abs(Mathf.Abs(progress + own_) - step.magnitude) > 0.35f * dt + 0.004f && Mathf.Abs(Mathf.Abs(own_ - progress) - step.magnitude) > 0.35f * dt + 0.004f) j.slid++;
                    float jerk = (v - speed[i]).magnitude / dt;
                    var natural = (Flat(place.folk.At(i, t - a.behind + dt).at) - own) / dt;
                    if (f > rate && jerk > 16f && (v - natural).magnitude > 0.3f && (off > 0.02f || a.behind != 0f))
                    {
                        j.jerked++;
                        if (j.said.Count < 40) j.said.Add($"{place.name} {walk.manner} {walk.start:0.0} at {t - walk.start:0.00}: person {i} jerked {jerk:0}, {speed[i].x:0.0},{speed[i].y:0.0} to {v.x:0.0},{v.y:0.0}, the clock's {natural.x:0.0},{natural.y:0.0}, behind {a.behind:0.00} off {off:0.00} {place.folk.At(i, t).who}");
                    }
                    if (Mathf.Abs(Mathf.DeltaAngle(turns[i], a.turn)) > 420f * dt && Mathf.Abs(Mathf.DeltaAngle(place.folk.At(i, t - a.behind).turn, place.folk.At(i, t - a.behind - dt).turn)) < 200f * dt) j.turnedHard++;
                    if (place.ground.Clear(at) < 0.06f && place.ground.Clear(own) > 0.12f && off > 0.05f && t - shutAt[i] > 4f)
                    {
                        j.walls++;
                        if (j.said.Count < 40) j.said.Add($"{place.name} {walk.manner} {walk.start:0.0} at {t - walk.start:0.00}: person {i} in a wall at {at.x:0.00},{at.y:0.00}, {off:0.00} off");
                    }
                }
                speed[i] = on[i] ? v : (Flat(place.folk.At(i, t + dt).at) - own) / dt;
                was[i] = at;
                clockWas[i] = own;
                steps[i] = a.steps;
                turns[i] = a.turn;
                for (int k = 0; k < i; k++)
                {
                    var b = way.Of(k);
                    if (!b.on || !on[k] || !on[i] || Mathf.Abs(b.at.y - a.at.y) > 1f) continue;
                    if ((Flat(clock[i]) - Flat(clock[k])).magnitude < 0.3f) clockClose.Add((i, k));
                    if ((Flat(b.at) - at).magnitude >= 0.32f) parted.Add((i, k));
                    if (f <= rate || (Flat(b.at) - at).magnitude >= 0.25f) continue;
                    if (!parted.Contains((i, k))) continue;
                    if ((Flat(clock[i]) - Flat(clock[k])).magnitude < 0.3f && !Enumerable.Range(0, many).Any(p => (Flat(players[p].at) - at).magnitude < PeopleMakeWay.Cares - 1f)) continue;
                    if (close.Add((i, k)) && j.said.Count < 40) j.said.Add($"{place.name} {walk.manner} {walk.start:0.0} at {t - walk.start:0.00}: {i} {place.folk.At(i, t).who} and {k} {place.folk.At(k, t).who} {(Flat(b.at) - at).magnitude:0.00} m apart  the clock's {(Flat(clock[i]) - Flat(clock[k])).magnitude:0.00}");
                }
                on[i] = true;
                if (f != all + after) continue;
                j.leftBehind = Mathf.Max(j.leftBehind, a.behind);
                if (a.behind > 4f) j.said.Insert(0, $"STUCK {place.name} {walk.manner} {walk.start:0.0}: {i} {place.folk.At(i, t).who} {a.behind:0.0} behind, off {off:0.00} at {at.x:0.00},{at.y:0.00}, own {own.x:0.00},{own.y:0.00} clear {place.ground.Clear(own):0.00} heads {a.turn:0}; by it: {string.Join(" ", Enumerable.Range(0, n).Where(k => k != i && (Flat(way.Of(k).on ? way.Of(k).at : clock[k]) - at).magnitude < 1.1f).Select(k => $"{k} {place.folk.At(k, t).who} {Flat(way.Of(k).on ? way.Of(k).at : clock[k]) - at}"))}");
                if (off <= 0.08f) continue;
                bool crowded = Enumerable.Range(0, n).Any(k => k != i && ((Flat(way.Of(k).on ? way.Of(k).at : clock[k]) - own).magnitude < 1.2f || (Flat(way.Of(k).on ? way.Of(k).at : clock[k]) - at).magnitude < 1.2f));
                if (crowded)
                {
                    j.crowded++;
                    continue;
                }
                j.left++;
                if (j.said.Count < 40) j.said.Add($"ASIDE {a.behind:0.0} behind {way.Told(i)} own clear {place.ground.Clear(own):0.00} here {place.ground.Clear(at):0.00} {place.name} {walk.manner} {walk.start:0.0}: person {i} left {off:0.00} m aside");
            }
        }
        j.met = met.Count(m => m);
        j.aside = moved.Count(m => m);
        j.waits = waited.Count(m => m);
        j.tooNear = hits.Count(h => h > 0);
        j.runInto = into.Count(h => h > 0);
        j.through = close.Count;
        j.throughClock = clockClose.Count;
        return j;
    }
}
