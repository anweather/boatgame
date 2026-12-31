using System.Collections.Generic;
using UnityEngine;

// The bridges of a city made land first (#1794): where the plan carries a street over a stream (CityStreetKind.Bridge) long slabs of the city's own stone lie from pier to pier, a hand's breadth broader than the way. Where the street is paved they lie close under its flags as those were laid (PavedStreets), cut shorter where the flags bend; any other's walkers tread the slabs, straight from bank to bank where the way itself goes down through the stream, and a slab leans from each end down to the ground.
public static class StreetBridges
{
    public const string Name = "slab bridge";
    public const float Thick = 0.32f, Ledge = 0.28f, Under = 0.03f, PierFrom = 0.45f, PierLong = 0.7f, PierIn = 0.25f, Sunk = 0.35f, Joint = 0.03f, Bears = 0.15f;
    public const float Every = 0.3f, Bends = 0.05f, ShortestSlab = 1.2f, SillFrom = 0.1f, SillSlope = 0.3f, SillLongest = 3.6f, SillFoot = 0.02f, CapLeast = 0.1f, CapUnder = 0.012f;

    public static bool Is(CityPlan plan, CityStreet s) => plan.wornEdges && s.kind == CityStreetKind.Bridge && s.way.points.Count > 1;

    public static int Lay(CityPlan plan, CityBlocks blocks, CityUnderfoot underfoot, System.Func<Vector2, float> ground, PavedStreets paved = null)
    {
        int laid = 0;
        foreach (var s in plan.streets)
        {
            if (!Is(plan, s)) continue;
            new Bridge(plan, s, underfoot, ground, paved).Built(blocks);
            laid++;
        }
        return laid;
    }

    sealed class Bridge
    {
        readonly Way way;
        readonly CityUnderfoot underfoot;
        readonly System.Func<Vector2, float> ground;
        readonly PavedStreets paved;
        readonly KitRecipe made;
        readonly string slab, pier;
        readonly float broad;
        readonly bool flagged;
        readonly List<(Vector3, Vector3, Quaternion)> solid = new();
        static readonly Quaternion Turned = Quaternion.Euler(0f, 180f, 0f), Back = Quaternion.Inverse(Turned);

        readonly Vector3 from;
        readonly List<Vector3> pts;

        public Bridge(CityPlan plan, CityStreet street, CityUnderfoot underfoot, System.Func<Vector2, float> ground, PavedStreets paved)
        {
            (way, this.underfoot, this.ground, this.paved) = (street.way, underfoot, ground, paved);
            flagged = paved != null && (!CityFloors.Earthen(plan) || CityFloors.Flagged(plan, street));
            var kit = CityThemes.KitOf(plan.theme);
            var looks = kit?.earthwork ?? EarthworkLooks.Plain;
            (slab, pier) = (looks.step ?? looks.coping, looks.face ?? looks.stone);
            broad = (way.halfWidth + Ledge) * 2f;
            pts = Level(plan, street, flagged ? way.points : Straight(way.points));
            Vector3 first = pts[0], last = pts[^1];
            float lowest = first.y;
            foreach (var p in pts) lowest = Mathf.Min(lowest, Mathf.Min(p.y, ground(Flat(p))));
            from = new Vector3(first.x, lowest - Sunk - Thick - KitRecipe.Settles * 2f, first.z);
            made = new KitRecipe(kit?.id, Name, BuildingRole.Street, true, broad, (last - first).magnitude, Mathf.RoundToInt(first.x * 7f + first.z)) { Bones = BoneForm.Plain, dressed = true };
            made.Begin(KitPart.Footing, slab);
        }

        public void Built(CityBlocks blocks)
        {
            var over = new bool[pts.Count + 1];
            for (int k = 1; k < pts.Count; k++) over[k] = Flat(pts[k] - pts[k - 1]).magnitude >= 0.2f && !OnLand(pts[k - 1], pts[k]);
            for (int k = 1; k < pts.Count; k++)
            {
                if (!over[k]) continue;
                var (first, last) = Slabs(pts[k - 1], pts[k]);
                if (!over[k - 1]) Sill(first, -Flat(pts[k] - pts[k - 1]).normalized);
                if (!over[k + 1]) Sill(last, Flat(pts[k] - pts[k - 1]).normalized);
                if (k == pts.Count - 1) continue;
                Pier(last, Flat(pts[k] - pts[k - 1]));
                if (over[k + 1]) Cap(last, Flat(pts[k] - pts[k - 1]).normalized, Flat(pts[k + 1] - pts[k]).normalized);
            }
            made.Shut("a bridge of slabs: walked over");
            blocks.kits.Add(new CityBlocks.Laid(made, from, Turned, false));
            if (solid.Count > 0) blocks.held[blocks.kits.Count - 1] = solid;
        }

        static List<Vector3> Level(CityPlan plan, CityStreet street, List<Vector3> way)
        {
            var others = plan.streets.FindAll(o => o != street && Is(plan, o));
            return way.ConvertAll(p =>
            {
                float y = p.y;
                foreach (var o in others)
                    if (o.way.Nearest(Flat(p), out float deck) < o.way.halfWidth + street.way.halfWidth + Ledge * 2f) y = Mathf.Max(y, deck);
                return new Vector3(p.x, y, p.z);
            });
        }

        static List<Vector3> Straight(List<Vector3> way)
        {
            Vector3 a = way[0], b = way[^1];
            float whole = Flat(b - a).magnitude;
            return way.ConvertAll(p => new Vector3(p.x, Mathf.Max(p.y, Mathf.Lerp(a.y, b.y, Flat(p - a).magnitude / Mathf.Max(whole, 0.01f))), p.z));
        }

        static Vector2 Flat(Vector3 p) => new(p.x, p.z);

        bool OnLand(Vector3 a, Vector3 b)
        {
            for (float t = 0f; t <= 1f; t += 0.25f)
                if (Vector3.Lerp(a, b, t) is var p && ground(Flat(p)) < p.y - Bears) return false;
            return true;
        }

        float? Head(Vector3 p, Vector2 side)
        {
            float? least = flagged ? null : p.y + CityPaving.Above - Under;
            for (int x = -3; x <= 3 && paved != null; x++)
                if (paved.Top(Flat(p) + side * (x / 3f * way.halfWidth * 0.95f), out float flags) && !(flags >= least + Under)) least = flags - Under;
            return least;
        }

        (Vector3 first, Vector3 last) Slabs(Vector3 a, Vector3 b)
        {
            var along = Flat(b - a);
            var side = new Vector2(along.y, -along.x).normalized;
            int n = Mathf.Max(2, Mathf.CeilToInt(along.magnitude / Every));
            var heads = new List<Vector3>();
            for (int k = 0; k <= n; k++)
            {
                var p = Vector3.Lerp(a, b, k / (float)n);
                if (Head(p, side) is { } y) heads.Add(new Vector3(p.x, y, p.z));
            }
            float own = CityPaving.Above - Under;
            if (heads.Count < 2) heads = new List<Vector3>();
            if (heads.Count == 0) heads.AddRange(new[] { a + Vector3.up * own, b + Vector3.up * own });
            if (Flat(heads[0] - a).magnitude > 1e-3f) heads.Insert(0, new Vector3(a.x, heads[0].y, a.z));
            if (Flat(heads[^1] - b).magnitude > 1e-3f) heads.Add(new Vector3(b.x, heads[^1].y, b.z));
            return Slabs(heads, 0, heads.Count - 1);
        }

        (Vector3 first, Vector3 last) Slabs(List<Vector3> heads, int from, int to)
        {
            float through = 0f, hollow = 0f;
            for (int k = from + 1; k < to; k++)
            {
                float t = Flat(heads[k] - heads[from]).magnitude / Flat(heads[to] - heads[from]).magnitude, off = Mathf.Lerp(heads[from].y, heads[to].y, t) - heads[k].y;
                (through, hollow) = (Mathf.Max(through, off), Mathf.Max(hollow, -off));
            }
            if (through + hollow > Bends && to - from > 1 && Flat(heads[to] - heads[from]).magnitude > ShortestSlab)
            {
                int mid = (from + to) / 2;
                return (Slabs(heads, from, mid).first, Slabs(heads, mid, to).last);
            }
            Vector3 a = heads[from] + Vector3.down * through, b = heads[to] + Vector3.down * through;
            Slab(a, b);
            return (a, b);
        }

        void Slab(Vector3 a, Vector3 b)
        {
            var along = b - a;
            var turn = Back * Quaternion.LookRotation(along, Vector3.up);
            Vector3 mid = Own((a + b) * 0.5f) + Vector3.down * (Thick * 0.5f), size = new(broad, Thick, along.magnitude);
            made.Add(SolidShape.Box, slab, mid, size - Vector3.forward * Joint, turn);
            solid.Add((mid, size, turn));
            underfoot.Add(Flat(a), Flat(b), way.halfWidth, a.y, b.y);
        }

        void Cap(Vector3 at, Vector2 came, Vector2 goes)
        {
            float far = Mathf.Tan(Mathf.Acos(Mathf.Clamp(Vector2.Dot(came, goes), 0f, 1f)) * 0.5f) * broad * 0.5f;
            if (far < CapLeast) return;
            var along = (came + goes).normalized * far;
            var on = at + Vector3.down * CapUnder;
            Slab(on - new Vector3(along.x, 0f, along.y), on + new Vector3(along.x, 0f, along.y));
        }

        void Pier(Vector3 at, Vector2 along)
        {
            float foot = ground(Flat(at)), head = at.y - Thick;
            if (head - foot < PierFrom) return;
            Vector3 mid = Own(new Vector3(at.x, (head + foot - Sunk) * 0.5f, at.z)), size = new(broad - PierIn * 2f, head - foot + Sunk, PierLong);
            var turn = Back * Quaternion.LookRotation(new Vector3(along.x, 0f, along.y), Vector3.up);
            made.Add(SolidShape.Box, pier, mid, size, turn);
            solid.Add((mid, size, turn));
        }

        void Sill(Vector3 end, Vector2 ahead)
        {
            if (paved != null && paved.Top(Flat(end) + ahead * (Every * 2f), out _)) return;
            float far = Every * 2f;
            if (end.y - ground(Flat(end) + ahead * Every) < SillFrom) return;
            while (far < SillLongest && end.y - ground(Flat(end) + ahead * far) > far * SillSlope) far += Every;
            var foot = Flat(end) + ahead * far;
            Slab(new Vector3(foot.x, ground(foot) + SillFoot, foot.y), end);
        }

        Vector3 Own(Vector3 p) => Back * (p - from);
    }
}
