using System;
using System.Collections.Generic;
using UnityEngine;

// The body under a lashed city shown (#1794, #1807; only on an island that is such a body and had its life first, with -life-first): the rock stacks at its far point; great girths over the whole of it from water to water, with pearl lamps along them, so that by night the lights lie in long bands over the back; and between the houses what its people hang, tie and mend: weed and fish on lines, washing, scales curing, hammocks, coils, nets over bundles, goats, and on wider ground a swing, a net to bounce in and beds of weed. Nothing stands on a street, in a doorway or against a wall.
public static class SleeperShown
{
    public const float OffAWay = 0.5f, OffAWall = 0.45f, OffADoor = 2.2f, LampEvery = 19f, Paced = 1.5f, LeastGirth = 7f, OverAStreet = 1.1f, OverAPlot = 0.9f, GapLeast = 1.9f, GapMost = 11f, LineMost = 2.6f, GreenRoom = 4.2f, KnobsOff = 2f, GateHalf = 5.2f, UnderTheShell = 0.33f, RimOff = 1.3f, RimRoom = 1.5f, GarlandLong = 14.5f, GarlandIn = 4.4f, WellEaves = 3.6f, LeastOver = 3.4f, ThicketStem = 0.85f;

    const int SolidEvery = 3;

    static readonly (float along, float lean)[] Girths = { (184f, 6f), (247f, -7f), (300f, 6f), (356f, -5f), (408f, 6f) };

    public sealed class Laid
    {
        public int parts, things, lamps;
        public float girths;
        public readonly List<Vector3> flames = new();

        public string Said() => string.Format(System.Globalization.CultureInfo.InvariantCulture, "the ground's own parts: {0}; great girths {1:0} m; {2} lamps along them; {3} things hung, tied and mended", parts, girths, lamps, things);
    }

    sealed class Room
    {
        readonly CityPlan plan;
        readonly List<(SquareOblong box, Vector2 door)> walls = new();
        readonly List<(Vector2 at, float reach)> taken = new();

        public Room(CityPlan plan)
        {
            this.plan = plan;
            foreach (var p in plan.plots) walls.Add((new SquareOblong(p.at, p.front, p.width, p.depth), p.Door + p.front * 0.6f));
            foreach (var t in plan.oldTrees) taken.Add((new Vector2(t.x, t.y), Mathf.Max(1.5f, t.z)));
            foreach (var f in plan.furniture) taken.Add((f.at, 0.8f));
        }

        public float Walls(Vector2 p)
        {
            float best = float.MaxValue;
            foreach (var (box, _) in walls)
                if ((box.mid - p).sqrMagnitude < 1600f) best = Mathf.Min(best, box.Off(p));
            return best;
        }

        public bool OnAStreet(Vector2 p, float past)
        {
            foreach (var s in plan.streets)
                if (s.way.Near(p) && s.way.Nearest(p, out _) < s.way.halfWidth + past) return true;
            foreach (var a in plan.areas)
                if (a.Off(p) < past) return true;
            return plan.OffTheMarket(p) < past;
        }

        public bool Free(Vector2 p, float reach, float offWalls = OffAWall)
        {
            if (Walls(p) < reach + offWalls || OnAStreet(p, reach + OffAWay)) return false;
            foreach (var (_, door) in walls)
                if ((door - p).sqrMagnitude < (reach + OffADoor) * (reach + OffADoor)) return false;
            foreach (var (at, r) in taken)
                if ((at - p).sqrMagnitude < (r + reach) * (r + reach)) return false;
            return true;
        }

        public bool Free(Vector2 mid, Vector2 way, float half, float thick)
        {
            int many = Mathf.Max(1, Mathf.CeilToInt(half / 0.8f));
            for (int k = -many; k <= many; k++)
                if (!Free(mid + way * (half * k / many), thick, 0.05f)) return false;
            return true;
        }

        public bool Clear(Vector2 p, float reach)
        {
            foreach (var s in plan.streets)
                if (s.way.Near(p) && s.way.Nearest(p, out _) < s.way.halfWidth + reach) return false;
            foreach (var (at, r) in taken)
                if ((at - p).sqrMagnitude < (r + reach) * (r + reach)) return false;
            return Walls(p) > reach;
        }

        public void Take(Vector2 p, float reach) => taken.Add((p, reach));

        public void Take(Vector2 mid, Vector2 way, float half)
        {
            for (float t = -half; t <= half; t += 0.8f) taken.Add((mid + way * t, 0.7f));
        }
    }

    static float U(int k, int n) => Seeded.Unit(7411, k, n);

    static float Turned(Vector2 x) => Mathf.Atan2(-x.y, x.x) * Mathf.Rad2Deg;

    public static bool Is(IslandShape shape) => shape != null && shape.lived != null && SleepingBody.Is(shape.recipe);

    public static Laid Lay(CityPlan plan, CityBlocks blocks, IslandShape shape, Func<Vector2, float> ground)
    {
        var laid = new Laid();
        if (!plan.lashed || !Is(shape)) return laid;
        void Put(KitRecipe r, Vector3 foot, float turn = 0f)
        {
            var by = Quaternion.Euler(0f, turn, 0f);
            blocks.kits.Add(new CityBlocks.Laid(r, foot, by, false));
            foreach (var g in r.glows) laid.flames.Add(foot + by * (g.at - Vector3.up * (g.size.y * UnderTheShell)));
        }
        var kit = new SleeperKit(CityThemes.KitOf(plan.theme).id, shape.recipe, ground);
        var room = new Room(plan);
        void Part((KitRecipe recipe, Vector3 foot) p)
        {
            Put(p.recipe, p.foot);
            laid.parts++;
        }
        foreach (var s in kit.FarStacks()) Part(s);
        foreach (var (recipe, foot, reach) in kit.Knobs())
            if (room.Free(new Vector2(foot.x, foot.z), reach, KnobsOff)) Part((recipe, foot));
        for (int k = 0; k < Girths.Length; k++) Girth(laid, kit, blocks, room, Put, ground, kit.Girth(Girths[k].along, Girths[k].lean), k);
        foreach (var t in plan.oldTrees)
        {
            var at = new Vector2(t.x, t.y);
            Put(kit.Tied(Mathf.Clamp(t.z / ThicketStem, 0.7f, 2.2f), laid.parts), new Vector3(at.x, ground(at), at.y));
            laid.parts++;
        }
        Garlands(plan, kit, room, ground, Put);
        float across = Turned(new Vector2(plan.seaward.y, -plan.seaward.x));
        Put(kit.Gate(GateHalf, SleeperKit.Under(ground, plan.quay, across)), new Vector3(plan.quay.x, ground(plan.quay), plan.quay.y), across);
        var posts = new List<(Vector3 centre, Vector3 size, Quaternion turn)>();
        foreach (float s in new[] { -1f, 1f }) posts.Add((new Vector3(s * (GateHalf - 0.2f), 1.3f, 0f), new Vector3(0.45f, 3f, 0.45f), Quaternion.identity));
        blocks.held[blocks.kits.Count - 1] = posts;
        room.Take(plan.quay, GateHalf + 1.5f);
        Seat(kit, room, Put);
        Landing(laid, plan, blocks, shape, room, ground, Put);
        Rims(laid, plan, room, ground, Put);
        new Between(plan, room, ground, Put, laid).Lay();
        return laid;
    }

    static void Seat(SleeperKit kit, Room room, Action<KitRecipe, Vector3, float> put)
    {
        var at = kit.On(SleepingFolds.Palm);
        if (!room.Clear(at, 1.4f)) return;
        var way = (kit.On(SleepingFolds.SeenFromThePalm) - at).normalized;
        float turn = Turned(new Vector2(way.y, -way.x));
        put(kit.Seat(at, turn), kit.Stood(SleepingFolds.Palm), turn);
        room.Take(at, 1.4f);
    }

    static void Landing(Laid laid, CityPlan plan, CityBlocks blocks, IslandShape shape, Room room, Func<Vector2, float> ground, Action<KitRecipe, Vector3, float> put)
    {
        foreach (var s in LandingUse.Of(plan, shape).stands)
        {
            put(LandingKit.Of(s, ground), new Vector3(s.at.x, ground(s.at), s.at.y), s.turn);
            if (LandingKit.Bodies(s, ground) is { Count: > 0 } bodies) blocks.held[blocks.kits.Count - 1] = bodies;
            room.Take(s.at, RimRoom);
            laid.things++;
        }
    }

    static void Rims(Laid laid, CityPlan plan, Room room, Func<Vector2, float> ground, Action<KitRecipe, Vector3, float> put)
    {
        int number = 0;
        foreach (var a in plan.areas)
        {
            if (a.radius <= 0f || a.kind == "market" || LandingUse.IsThe(plan, a)) continue;
            const int many = 5;
            int stood = 0;
            for (int k = 0; k < many; k++)
            {
                float round = 2f * Mathf.PI * (k + 0.3f * U(number + k, 7)) / many;
                var way = new Vector2(Mathf.Cos(round), Mathf.Sin(round));
                float off = 0f;
                while (off < 40f && a.Off(a.at + way * off) < RimOff) off += 0.25f;
                var at = a.at + way * off;
                if (ground(at) < 1.2f || !room.Clear(at, RimRoom)) continue;
                float turn = Turned(new Vector2(way.y, -way.x));
                put(SleeperKit.AtTheRim(stood + number, number * 20 + k, ground, at, turn), new Vector3(at.x, ground(at), at.y), turn);
                room.Take(at, RimRoom);
                laid.things++;
                stood++;
            }
            number++;
        }
    }

    static void Garlands(CityPlan plan, SleeperKit kit, Room room, Func<Vector2, float> ground, Action<KitRecipe, Vector3, float> put)
    {
        var well = plan.plots.Find(p => p.type.name == "blowhole well-house");
        if (well == null) return;
        const int lines = 9;
        for (int k = 0; k < lines; k++)
            for (int turned = 0; turned < 9; turned++)
            {
                float a = 2f * Mathf.PI * (k + 0.5f) / lines + 0.06f * (turned / 2 + turned % 2) * (turned % 2 == 0 ? 1f : -1f);
                var way = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                Vector2 post = well.at + way * GarlandLong, end = well.at + way * GarlandIn;
                if (!room.Clear(post, 0.9f)) continue;
                var foot = new Vector3(post.x, ground(post), post.y);
                put(kit.Garland(new Vector3(end.x, Mathf.Max(well.floor + WellEaves, foot.y + LeastOver), end.y) - foot, k), foot, 0f);
                room.Take(post, 0.5f);
                break;
            }
    }

    static void Girth(Laid laid, SleeperKit kit, CityBlocks blocks, Room room, Action<KitRecipe, Vector3, float> put, Func<Vector2, float> ground, List<Vector2> line, int number)
    {
        line = FreshSpaced(line, Paced);
        var run = new List<Vector3>();
        float from = 0f;
        for (int k = 0; k <= line.Count; k++)
        {
            bool last = k == line.Count;
            if (!last && !room.OnAStreet(line[k], OverAStreet) && room.Walls(line[k]) > OverAPlot)
            {
                run.Add(new Vector3(line[k].x, ground(line[k]) + SleeperKit.GirthRound * 0.8f, line[k].y));
                continue;
            }
            if (run.Count * Paced >= LeastGirth)
            {
                from = Held(laid, kit, put, run, from, number, !last);
                Solid(blocks, run);
                Lamps(laid, room, put, ground, run);
            }
            run.Clear();
        }
    }

    static void Solid(CityBlocks blocks, List<Vector3> run)
    {
        var foot = blocks.kits[blocks.kits.Count - 1].corner;
        var boxes = new List<(Vector3 centre, Vector3 size, Quaternion turn)>();
        for (int a = 0, b; a < run.Count - 1; a = b)
        {
            b = Mathf.Min(run.Count - 1, a + SolidEvery);
            var way = run[b] - run[a];
            boxes.Add(((run[a] + run[b]) * 0.5f - foot, new Vector3(SleeperKit.GirthRound * 1.7f, SleeperKit.GirthRound * 1.7f, way.magnitude), Quaternion.LookRotation(way)));
        }
        blocks.held[blocks.kits.Count - 1] = boxes;
    }

    static float Held(Laid laid, SleeperKit kit, Action<KitRecipe, Vector3, float> put, List<Vector3> run, float from, int number, bool knotted)
    {
        int each = Mathf.RoundToInt(SleeperKit.GirthPart / Paced);
        for (int a = 0, b; a < run.Count - 1; a = b)
        {
            b = run.Count - 1 - (a + each) < 2 ? run.Count - 1 : a + each;
            var foot = run[a];
            put(kit.Held(run.GetRange(a, b - a + 1).ConvertAll(p => p - foot), from, number * 100 + a, knotted && b == run.Count - 1), foot, 0f);
            for (int i = a; i < b; i++) from += (run[i + 1] - run[i]).magnitude;
        }
        return from;
    }

    static void Lamps(Laid laid, Room room, Action<KitRecipe, Vector3, float> put, Func<Vector2, float> ground, List<Vector3> run)
    {
        float wait = LampEvery * 0.4f;
        for (int i = 0; i < run.Count - 1; i++)
        {
            var on = new Vector2(run[i].x, run[i].z);
            room.Take(on, 0.9f);
            float step = (run[i + 1] - run[i]).magnitude;
            laid.girths += step;
            if ((wait -= step) > 0f) continue;
            wait = LampEvery;
            var way = new Vector2(run[i + 1].x - run[i].x, run[i + 1].z - run[i].z).normalized;
            var at = on + new Vector2(way.y, -way.x) * 1.4f;
            if (room.OnAStreet(at, 0.3f) || room.Walls(at) < 0.5f) continue;
            put(SleeperKit.Lamp(laid.lamps), new Vector3(at.x, ground(at), at.y), Turned(new Vector2(-way.y, way.x)));
            room.Take(at, 0.4f);
            laid.lamps++;
        }
    }

    static List<Vector2> FreshSpaced(List<Vector2> line, float every)
    {
        var even = new List<Vector2>();
        float wait = 0f;
        for (int k = 1; k < line.Count; k++)
        {
            var way = line[k] - line[k - 1];
            float far = way.magnitude;
            for (; wait < far; wait += every) even.Add(line[k - 1] + way * (wait / far));
            wait -= far;
        }
        return even;
    }

    sealed class Between
    {
        readonly CityPlan plan;
        readonly Room room;
        readonly Func<Vector2, float> ground;
        readonly Action<KitRecipe, Vector3, float> put;
        readonly Laid laid;

        public Between(CityPlan plan, Room room, Func<Vector2, float> ground, Action<KitRecipe, Vector3, float> put, Laid laid) => (this.plan, this.room, this.ground, this.put, this.laid) = (plan, room, ground, put, laid);

        public void Lay()
        {
            for (int k = 0; k < plan.plots.Count; k++)
                if (plan.plots[k].type.role is BuildingRole.House or BuildingRole.PoorHouse) Beside(plan.plots[k], k);
            for (int k = 0; k < plan.plots.Count; k++)
                if (plan.plots[k].type.role is BuildingRole.House or BuildingRole.PoorHouse) Behind(plan.plots[k], k);
        }

        void Stand(Func<Func<float, float, float>, KitRecipe> make, Vector2 at, float turn)
        {
            put(make(SleeperKit.Under(ground, at, turn)), new Vector3(at.x, ground(at), at.y), turn);
            laid.things++;
        }

        void Beside(CityPlot p, int number)
        {
            foreach (float hand in new[] { 1f, -1f })
                foreach (float forward in new[] { 0.1f, -0.22f, 0.3f })
                    if (Strung(p, p.Side * hand, forward, number + (hand > 0f ? 0 : 1000))) break;
        }

        float Gap(Vector2 from, Vector2 way)
        {
            float gap = 0f;
            while (gap < GapMost && room.Walls(from + way * (gap + 0.5f)) > 0.1f && !room.OnAStreet(from + way * (gap + 0.5f), 0.4f)) gap += 0.25f;
            return gap;
        }

        bool Strung(CityPlot p, Vector2 way, float forward, int number)
        {
            var from = p.at + way * (p.width * 0.5f + 0.1f) + p.front * (p.depth * forward);
            float gap = Gap(from, way), half = Mathf.Min(LineMost, gap * 0.5f - 0.2f);
            if (gap < GapLeast || half < 0.8f) return false;
            var mid = from + way * (gap > GapMost - 0.3f ? half + 0.5f : gap * 0.5f + 0.1f);
            if (!room.Free(mid, way, half, 0.35f)) return false;
            Line(p, mid, way, half, number);
            room.Take(mid, way, half);
            return true;
        }

        void Line(CityPlot p, Vector2 mid, Vector2 way, float half, int number)
        {
            bool poor = p.type.role == BuildingRole.PoorHouse, high = p.standing == Standing.High;
            Stand(low => SleeperKit.Hung(U(number, 1), poor, high, half, number, low), mid, Turned(way));
        }

        void Behind(CityPlot p, int number)
        {
            for (int k = 0; k < 9; k++)
            {
                float far = k < 5 ? 1.7f : 5.5f + 2f * (k - 5), u = U(number, 20 + k);
                var at = p.at - p.front * (p.depth * 0.5f + far + 1.2f * U(number, 40 + k)) + p.Side * ((U(number, 60 + k) - 0.5f) * (p.width + 5f));
                float turn = 360f * U(number, 80 + k);
                if (k >= 5 && room.Free(at, GreenRoom))
                {
                    Wide(number * 10 + k, at, turn, u);
                    room.Take(at, GreenRoom);
                    return;
                }
                if (u > 0.34f || !room.Free(at, 1f)) continue;
                int what = (int)(U(number, 100 + k) * 9.99f);
                int seed = number + k;
                Stand(low => SleeperKit.Small(what, seed, low), at, turn);
                room.Take(at, 1.1f);
            }
        }

        void Wide(int number, Vector2 at, float turn, float u)
        {
            if (u < 0.36f)
            {
                Stand(low => SleeperKit.Wide(u, number, low), at, turn);
                return;
            }
            for (int k = 0; k < 3; k++)
            {
                float a = 2.1f * k + number;
                int which = k;
                Stand(low => SleeperKit.Herd(u, which, number, low), at + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 2.4f, turn + 70f * k);
            }
        }
    }
}
