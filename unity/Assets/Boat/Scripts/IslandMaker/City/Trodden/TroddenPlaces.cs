using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What is done on a settlement's ground, read from its plan (SettlementPlan) and nothing else, with the lanes feet took from each door to the fire and the well (Carried): its pieces by their names, its buildings by what they are used for, its ways as they are laid, its walls and fences as they stand.
public static class TroddenPlaces
{
    static readonly (string word, TroddenWork work)[] Pieces =
    {
        ("a yard thing", TroddenWork.Stall), ("the washing stones", TroddenWork.Wash), ("drip basin", TroddenWork.Well), ("the well", TroddenWork.Well), ("a well", TroddenWork.Well), ("the spring", TroddenWork.Well), ("fire", TroddenWork.Fire), ("tar pot", TroddenWork.Tar), ("wood pile", TroddenWork.Chop), ("a boat being made", TroddenWork.Chop),
        ("haycock", TroddenWork.Straw), ("straw stack", TroddenWork.Straw), ("a cart", TroddenWork.Straw), ("peat stack", TroddenWork.Peat), ("fish rack", TroddenWork.Fish), ("kelp rack", TroddenWork.Kelp), ("nets", TroddenWork.Net), ("drying line", TroddenWork.Wash), ("landing's lamp", TroddenWork.Landing),
        ("a boat", TroddenWork.Boat), ("a cap boat", TroddenWork.Boat), ("the fold", TroddenWork.Pen), ("a sheep", TroddenWork.Fowl), ("a goose", TroddenWork.Fowl), ("stall", TroddenWork.Stall), ("a bench", TroddenWork.Bench), ("an inn table", TroddenWork.Bench), ("swing", TroddenWork.Swing), ("baskets", TroddenWork.Stall), ("pots", TroddenWork.Wash), ("barrels", TroddenWork.Wash),
    };

    static readonly (string word, TroddenWork work)[] Uses =
    {
        ("wash house", TroddenWork.Wash), ("dye", TroddenWork.Wash), ("tar house", TroddenWork.Tar), ("caulker", TroddenWork.Tar), ("forge", TroddenWork.Peat), ("net", TroddenWork.Net), ("rope", TroddenWork.Net), ("thread", TroddenWork.Loom), ("spinner", TroddenWork.Loom), ("shearer", TroddenWork.Loom),
        ("trenail", TroddenWork.Chop), ("sawyer", TroddenWork.Chop), ("shepherd", TroddenWork.Straw), ("goose house", TroddenWork.Fowl), ("smokehouse", TroddenWork.Fish), ("boat house", TroddenWork.Boat),
    };

    static readonly string[] Bounds = { "fence", "low wall", "dry wall" }, Wheels = { "a barrow", "a cart", "a sledge" }, Cold = { "the pot the fire came in" }, Moorings = { "the jetty", "a boat" };

    public const float Afoot = 0.9f, BarrowNear = 7f, WellMost = 1.6f, FireMost = 1.1f;

    public static TroddenColours Dressed(TroddenColours c)
    {
        c.wood = KitMesh.ColourOf(CityLooks.FreshPlank);
        c.bark = KitMesh.ColourOf(CityLooks.Log);
        c.oldWood = KitMesh.ColourOf(CityLooks.WornPlank);
        c.straw = KitMesh.ColourOf(CityLooks.Thatch);
        c.shell = KitMesh.ColourOf(CityLooks.OldLimewash);
        c.rope = KitMesh.ColourOf(CityLooks.Rope);
        return c;
    }

    public static TroddenWork? Of(string piece) => Array.IndexOf(Cold, piece) >= 0 ? null : Matched(Pieces, piece);

    static TroddenWork? Matched((string word, TroddenWork work)[] words, string said)
    {
        foreach (var (word, work) in words)
            if (said != null && (word.StartsWith("a ") ? said == word : said.Contains(word))) return work;
        return null;
    }

    public static (Vector2 at, Vector2 half) Footprint(KitRecipe r)
    {
        Vector2 lo = Vector2.one * float.MaxValue, hi = Vector2.one * float.MinValue;
        foreach (var s in r.near)
        {
            var p = new Vector2(s.at.x, s.at.z);
            lo = Vector2.Min(lo, p);
            hi = Vector2.Max(hi, p);
        }
        return r.near.Count == 0 ? (Vector2.zero, Vector2.one * 0.3f) : ((lo + hi) * 0.5f, Vector2.Max((hi - lo) * 0.5f, Vector2.one * 0.15f));
    }

    public static TroddenSite Of(SettlementPlan plan, Vector2 windFrom, int seed)
    {
        var s = new TroddenSite { windFrom = windFrom, seed = seed };
        var middle = plan.buildings.Count == 0 ? Vector2.zero : plan.buildings.Aggregate(Vector2.zero, (sum, b) => sum + b.at) / plan.buildings.Count;
        var wheels = new List<Vector2>();
        foreach (var (recipe, corner, turn) in plan.pieces)
        {
            bool bound = Bounds.Any(recipe.type.Contains), wheeled = Wheels.Contains(recipe.type);
            var work = Of(recipe.type);
            if (work == null && !bound && !wheeled) continue;
            var (on, half) = Footprint(recipe);
            var way = Quaternion.Euler(0f, turn, 0f);
            Vector3 at3 = corner + way * new Vector3(on.x, 0f, on.y), ahead = way * Vector3.forward, across = way * Vector3.right;
            Vector2 at = new(at3.x, at3.z), along = new(ahead.x, ahead.z), side = new(across.x, across.z);
            if (wheeled) wheels.Add(at);
            if (bound)
            {
                bool longWays = half.y > half.x;
                Vector2 run = longWays ? along * half.y : side * half.x, out_ = longWays ? side : along;
                s.walls.Add(new TroddenWall(at - run, at + run, out_, false));
                s.walls.Add(new TroddenWall(at + run, at - run, -out_, false));
                continue;
            }
            if (work is not { } w) continue;
            if (w is TroddenWork.Well) half = Vector2.Min(half, Vector2.one * WellMost);
            if (w is TroddenWork.Fire) half = Vector2.Min(half, Vector2.one * FireMost);
            if (w is TroddenWork.Landing) half = new Vector2(1.3f, 4f);
            if (w is TroddenWork.Well or TroddenWork.Fire) along = (at - middle).sqrMagnitude > 1f ? (at - middle).normalized : along;
            if (w is TroddenWork.Landing && Nearest(plan, at) is { } shore) along = shore;
            s.Mark(w, at, along, half.x, half.y);
        }
        if (!s.marks.Any(m => m.work == TroddenWork.Landing)) Moored(s, plan, middle);
        foreach (var b in plan.buildings)
        {
            if (b.wide < 0.5f) continue;
            var door = b.at + b.front * (b.deep * 0.5f + b.porch) + b.Across * b.doorOff;
            s.House(b.at, b.front, b.wide, b.deep);
            Doorway(s, door, b.front, b.seed);
            if (Matched(Uses, b.household.use) is { } done) s.Mark(done, door + b.front * 1.2f + b.Across * (b.seed % 2 == 0 ? 1.9f : -1.9f), b.front, 0.35f, 0.35f);
        }
        Carried(s);
        foreach (var (line, half) in plan.ways)
        {
            float past = float.MaxValue;
            foreach (var p in wheels)
                for (int k = 1; k < line.Length; k++) past = Mathf.Min(past, Off(p, line[k - 1], line[k]));
            s.ways.Add(new TroddenWay(line, half, 1f, past < BarrowNear && Long(line) > 5f));
        }
        foreach (var (line, _) in plan.bounds)
            for (int k = 1; k < line.Length; k++)
            {
                var out_ = new Vector2(line[k].y - line[k - 1].y, line[k - 1].x - line[k].x);
                s.walls.Add(new TroddenWall(line[k - 1], line[k], out_, false));
                s.walls.Add(new TroddenWall(line[k], line[k - 1], -out_, false));
            }
        return s;
    }

    static void Moored(TroddenSite s, SettlementPlan plan, Vector2 middle)
    {
        foreach (var kind in Moorings)
            foreach (var (recipe, corner, turn) in plan.pieces)
            {
                if (recipe.type != kind) continue;
                var (on, half) = Footprint(recipe);
                Vector3 On(float x, float z) => corner + Quaternion.Euler(0f, turn, 0f) * new Vector3(on.x + x, 0f, on.y + z);
                var ends = half.y > half.x ? new[] { On(0f, -half.y), On(0f, half.y) } : new[] { On(-half.x, 0f), On(half.x, 0f) };
                var (near, far) = (new Vector2(ends[0].x, ends[0].z), new Vector2(ends[1].x, ends[1].z));
                if (Vector2.Distance(far, middle) < Vector2.Distance(near, middle)) (near, far) = (far, near);
                s.Mark(TroddenWork.Landing, near, (far - near).normalized, 1.3f, 4f);
                return;
            }
    }

    public const float CarriedMost = 24f, CarriedLeast = 3.5f, LaneHalf = 0.32f;

    public static void Carried(TroddenSite s)
    {
        var laid = s.marks.ToArray();
        void Take(TroddenWork from, TroddenWork to, TroddenWork leaves, int most)
        {
            foreach (var a in laid.Where(m => m.work == from))
                foreach (var b in laid.Where(m => m.work == to && Vector2.Distance(m.at, a.at) is > CarriedLeast and < CarriedMost && Clear(s, a.at, m.at)).OrderBy(m => Vector2.Distance(m.at, a.at)).Take(most)) s.Trail(leaves, a.at, b.at);
        }
        Take(TroddenWork.Well, TroddenWork.Door, TroddenWork.Drips, 4);
        foreach (var door in laid.Where(m => m.work == TroddenWork.Door))
            foreach (var to in laid.Where(m => m.work is TroddenWork.Fire or TroddenWork.Well && Vector2.Distance(m.at, door.at) is > CarriedLeast and < CarriedMost && Clear(s, door.at, m.at)).OrderBy(m => Vector2.Distance(m.at, door.at)).Take(2))
            {
                var ahead = to.at - door.at;
                float aside = 0.09f * (door.seed % 2 == 0 ? 1f : -1f);
                s.ways.Add(new TroddenWay(new[] { door.at, door.at + ahead * 0.5f + new Vector2(-ahead.y, ahead.x) * aside, to.at }, LaneHalf));
            }
        Take(TroddenWork.Straw, TroddenWork.Pen, TroddenWork.Strewn, 1);
        Take(TroddenWork.Straw, TroddenWork.Fowl, TroddenWork.Strewn, 1);
        Take(TroddenWork.Chop, TroddenWork.Door, TroddenWork.Strewn, 1);
    }

    static bool Clear(TroddenSite s, Vector2 a, Vector2 b)
    {
        foreach (var w in s.walls)
            if (Side(a, b, w.from) * Side(a, b, w.to) < 0f && Side(w.from, w.to, a) * Side(w.from, w.to, b) < 0f) return false;
        return true;
    }

    static float Side(Vector2 a, Vector2 b, Vector2 p) => (b.x - a.x) * (p.y - a.y) - (b.y - a.y) * (p.x - a.x);

    public static void Doorway(TroddenSite s, Vector2 door, Vector2 front, int seed, bool step = true)
    {
        front = front.normalized;
        var across = new Vector2(front.y, -front.x) * (seed % 2 == 0 ? 1f : -1f);
        s.Mark(TroddenWork.Door, door + front * Afoot, front, 0.35f, 0.35f);
        if (step) s.Mark(TroddenWork.Step, door + front * 0.38f, front, 0.4f, 0.2f);
        if (seed % 3 != 0) s.Mark(TroddenWork.Spill, door + front * 0.35f + across * 0.55f, (front + across * 0.9f).normalized, 0.3f, 0.3f);
    }

    static float Long(Vector2[] line)
    {
        float sum = 0f;
        for (int k = 1; k < line.Length; k++) sum += Vector2.Distance(line[k - 1], line[k]);
        return sum;
    }

    static float Off(Vector2 p, Vector2 a, Vector2 b)
    {
        var ab = b - a;
        return Vector2.Distance(p, a + ab * Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f)));
    }

    static Vector2? Nearest(SettlementPlan plan, Vector2 at)
    {
        float best = 14f;
        Vector2? along = null;
        foreach (var (recipe, corner, turn) in plan.pieces)
        {
            if (recipe.type != "a boat") continue;
            float d = Vector2.Distance(at, new Vector2(corner.x, corner.z));
            if (d >= best) continue;
            best = d;
            var way = Quaternion.Euler(0f, turn, 0f) * Vector3.forward;
            along = new Vector2(way.x, way.z);
        }
        return along;
    }

    public static Func<Vector2, bool> Closed(SettlementPlan plan, Func<Vector2, float> groundAt, float water) => p =>
    {
        if (groundAt(p) < water + 0.06f || plan.DeckAt(p) > groundAt(p) - 0.1f) return true;
        foreach (var b in plan.buildings)
        {
            var d = p - b.at;
            if (Mathf.Abs(Vector2.Dot(d, b.Across)) < b.wide * 0.5f - 0.02f && Mathf.Abs(Vector2.Dot(d, b.front)) < b.deep * 0.5f - 0.02f) return true;
        }
        return false;
    };
}
