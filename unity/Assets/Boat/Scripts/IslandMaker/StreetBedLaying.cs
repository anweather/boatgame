using System.Collections.Generic;
using UnityEngine;

// A city's street beds laid (C124): each street's line smoothed, held where it must be and met by those that join it, its bed cut or banked into the ground under it, dry over the high-water line, with the squares levelled on their shelves (SquareShelf) and the streets to them graded (StreetGrades); and all of it taken back again.
public sealed class StreetBedLaying
{
    public const float MeetWithin = 2f, MeetMost = 3f, EndMeetMost = 16f, MeetLeast = 0.01f, RampLeast = 6f;
    public const int SmoothPasses = 8;
    public const float StairSteepest = 0.55f, PastTheFoot = 16f, LandingOn = 0.5f, QuayClear = 6f, BankStairOn = 8f;

    public static bool Beds(CityPlan plan, CityStreet s) => !plan.theme.afloat && s.kind != CityStreetKind.Bridge && s.kind != CityStreetKind.Walkway && s.way.points.Count > 1;

    public static void Lay(IslandShape shape, CityPlan plan)
    {
        shape.beds.Clear();
        shape.beds.HoldSlip(plan.slip);
        shape.beds.byTheMetre = CityFloors.On;
        foreach (var s in plan.streets) s.level = false;
        if (plan.theme.afloat) return;
        var bedded = plan.streets.FindAll(s => Beds(plan, s));
        var before = bedded.ConvertAll(s => new List<Vector3>(s.way.points));
        plan.stairs.Clear();
        plan.cutBack.Clear();
        foreach (var s in bedded)
            if (!s.island) AtTheTerraceEdge(plan, s, shape.beds);
        foreach (var t in plan.bankStairs)
        {
            var s = bedded.Find(b => !b.island && !plan.stairs.Exists(x => x.street == b) && BankStairAt(b, t.top));
            if (s != null) plan.stairs.Add(new CityStair { street = s, top = s.way.points[s.way.points.Count - 1], foot = t.foot });
        }
        foreach (var s in bedded)
            if (!s.island) Smooth(s.way.points, SmoothPasses, Kept(plan, s));
        plan.levelled = 0;
        SquareStairs.TakeUp(plan);
        var refused = plan.squareStairs?.refused;
        plan.squareStairs = plan.Rules.squareRise > 0f ? new SquareStairs.Said() : null;
        if (refused != null) plan.squareStairs?.refused.AddRange(refused);
        float shore = Levelled(shape, plan, bedded);
        float line = shore;
        shape.beds.line = line;
        Meet(plan, bedded, shape.beds, shape.Hill);
        var steps = bedded.ConvertAll(s => s.way.steps);
        for (int i = 0; i < bedded.Count; i++)
        {
            if (!bedded[i].island) Dry(shape, bedded[i], before[i], line);
            Stepped(bedded[i]);
        }
        for (int i = 0; i < bedded.Count; i++)
        {
            var s = bedded[i];
            var b = new StreetBed { half = s.way.halfWidth, street = s, steps = steps[i] };
            if (shape.beds.byTheMetre && CityFloors.Flagged(plan, s)) b.under = StreetBeds.UnderFlags;
            b.path.AddRange(s.way.points);
            b.before.AddRange(before[i]);
            b.stands = b.path.ConvertAll(q => q.y - shape.Hill(new Vector2(q.x, q.z))).ToArray();
            shape.beds.Add(b);
            s.level = true;
        }
        Kept(shape, plan);
        EarthRuns.Round(shape, plan);
    }

    static float Levelled(IslandShape shape, CityPlan plan, List<CityStreet> bedded)
    {
        LevelPlaces.Forget(plan);
        shape.beds.OpenToTheQuay(plan.quay, QuayClear);
        float shore = CityShore.Line(shape, plan);
        var shelves = new List<SquareShelf>();
        foreach (var a in LevelPlaces.All(plan))
        {
            if (LevelPlaces.Small(a)) continue;
            a.top = LevelPlaces.Found(shape.Height, plan, a, bedded, shore);
            a.whole = true;
            var shelf = SquareShelf.Found(shape.Height, plan, a, bedded, shelves);
            shelves.Add(shelf);
            a.shelf = shelf;
            shelf.behind = CityFloors.Earthen(plan) ? SquareShelf.BehindTheFace : 0f;
            shape.beds.Level(LevelPlaces.Middle(a), LevelPlaces.Round(a), a.top, !CityShore.Boards(plan), false, shelf);
            plan.levelled++;
        }
        return shore;
    }

    static void Kept(IslandShape shape, CityPlan plan)
    {
        foreach (var p in plan.plots) shape.beds.Keep(p.Building, p.front, p.BuildingWidth, p.BuildingDepth);
        if (plan.wall == null) return;
        foreach (var t in plan.wall.towers)
        {
            shape.beds.Keep(t.at, t.facing, t.wide, t.wide);
            shape.beds.KeepOff(t.at, t.wide * 0.5f + CityWallCliffTops.CliffBack + StreetBeds.Shoulder);
        }
        foreach (var t in plan.wall.turrets)
        {
            shape.beds.Keep(t.at, t.facing, t.wide, t.wide);
            shape.beds.KeepOff(t.at, t.wide * 0.5f + CityWallCliffTops.CliffBack + StreetBeds.Shoulder);
        }
    }

    static bool BankStairAt(CityStreet s, Vector3 top)
    {
        var end = s.way.points[s.way.points.Count - 1];
        return new Vector2(end.x - top.x, end.z - top.z).magnitude <= BankStairOn && Mathf.Abs(end.y - top.y) <= MeetMost;
    }

    static float HeightOn(List<Vector3> line, Vector2 p)
    {
        float best = float.MaxValue, y = line[0].y;
        for (int k = 1; k < line.Count; k++)
        {
            Vector2 a = new(line[k - 1].x, line[k - 1].z), ab = new Vector2(line[k].x, line[k].z) - a;
            float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f)), off = (a + ab * t - p).sqrMagnitude;
            if (off >= best) continue;
            best = off;
            y = Mathf.Lerp(line[k - 1].y, line[k].y, t);
        }
        return y;
    }

    static void Dry(IslandShape shape, CityStreet s, List<Vector3> before, float line)
    {
        var pts = s.way.points;
        for (int k = 0; k < pts.Count; k++)
        {
            var at = new Vector2(pts[k].x, pts[k].z);
            var dir = new Vector2(pts[Mathf.Min(k + 1, pts.Count - 1)].x - pts[Mathf.Max(k - 1, 0)].x, pts[Mathf.Min(k + 1, pts.Count - 1)].z - pts[Mathf.Max(k - 1, 0)].z);
            var side = dir.sqrMagnitude > 1e-6f ? new Vector2(dir.y, -dir.x).normalized * s.way.halfWidth : Vector2.zero;
            float stood = Mathf.Max(HeightOn(before, at), Mathf.Max(shape.Height(at), Mathf.Max(shape.Height(at + side), shape.Height(at - side))));
            pts[k] = new Vector3(pts[k].x, Mathf.Max(pts[k].y, Mathf.Min(stood, line)), pts[k].z);
        }
    }

    static void Stepped(CityStreet s)
    {
        var pts = s.way.points;
        int over = 0;
        for (int k = 1; k < pts.Count; k++)
        {
            float run = new Vector2(pts[k].x - pts[k - 1].x, pts[k].z - pts[k - 1].z).magnitude;
            if (run > 1e-3f && Mathf.Abs(pts[k].y - pts[k - 1].y) / run > s.way.grade + 1e-3f) over++;
        }
        s.way.steps = Mathf.Max(s.way.steps, (over + 1) / 2);
    }

    public static void Undo(IslandShape shape, CityPlan plan = null)
    {
        foreach (var (way, before) in shape.beds.held)
        {
            way.points.Clear();
            way.points.AddRange(before);
            way.Seal();
        }
        shape.beds.held.Clear();
        foreach (var b in shape.beds.All)
        {
            if (b.carried) continue;
            b.street.way.points.Clear();
            b.street.way.points.AddRange(b.before);
            b.street.way.steps = b.steps;
            b.street.level = false;
        }
        if (plan != null)
        {
            for (int k = 0; k < shape.beds.taken.Count; k++) plan.waterfront.Insert(Mathf.Min(shape.beds.takenAt[k], plan.waterfront.Count), shape.beds.taken[k]);
            for (int k = shape.beds.signs.Count - 1; k >= 0; k--) shape.beds.signs[k].at = shape.beds.signsAt[k];
            for (int k = shape.beds.landingsAt.Count - 1; k >= 0; k--) plan.quayLandings[shape.beds.landingsAt[k].index] = shape.beds.landingsAt[k].at;
            for (int k = shape.beds.thingsAt.Count - 1; k >= 0; k--) shape.beds.thingsAt[k].thing.at = shape.beds.thingsAt[k].at;
            plan.stairs.Clear();
            plan.cutBack.Clear();
            SquareStairs.TakeUp(plan);
            LevelPlaces.Forget(plan);
        }
        shape.beds.Clear();
    }

    static bool Steep(List<Vector3> pts, int k)
    {
        float run = new Vector2(pts[k].x - pts[k - 1].x, pts[k].z - pts[k - 1].z).magnitude;
        return Mathf.Abs(pts[k].y - pts[k - 1].y) > StairSteepest * Mathf.Max(run, 1e-3f);
    }

    static void AtTheTerraceEdge(CityPlan plan, CityStreet s, StreetBeds beds)
    {
        var pts = s.way.points;
        int n = pts.Count;
        var kept = Kept(plan, s);
        if (n < 3 || CitySquares.OnADisc(plan, new Vector2(pts[n - 1].x, pts[n - 1].z), LandingOn)) return;
        int foot = n - 1;
        while (foot >= 1 && !(Steep(pts, foot) && (kept[foot] || kept[foot - 1] || foot == n - 1))) foot--;
        if (foot < 1) return;
        float rest = 0f;
        for (int j = foot + 1; j < n; j++) rest += new Vector2(pts[j].x - pts[j - 1].x, pts[j].z - pts[j - 1].z).magnitude;
        if (rest > PastTheFoot) return;
        int cut = foot;
        while (cut >= 1 && Steep(pts, cut)) cut--;
        if (cut < 1 || pts[cut].y <= pts[foot].y) return;
        float length = 0f;
        for (int j = 1; j <= cut; j++) length += new Vector2(pts[j].x - pts[j - 1].x, pts[j].z - pts[j - 1].z).magnitude;
        if (plan.waterfront.Exists(e => e.street == s && e.from < length - 1e-3f && e.to > length + 1e-3f)) return;
        plan.stairs.Add(new CityStair { street = s, top = pts[cut], foot = pts[foot] });
        var end = new Vector2(pts[n - 1].x, pts[n - 1].z);
        foreach (var g in plan.signs)
            if (g.words == s.name && (g.at - end).magnitude < 0.01f)
            {
                beds.signs.Add(g);
                beds.signsAt.Add(g.at);
                g.at = new Vector2(pts[cut].x, pts[cut].z);
            }
        for (int k = 0; k < plan.quayLandings.Count; k++)
        {
            var l = plan.quayLandings[k];
            if (!OnThePart(pts, cut, l) || plan.streets.Exists(o => o != s && o.kind != CityStreetKind.Bridge && o.way.Nearest(l, out _) < LandingOn)) continue;
            beds.landingsAt.Add((k, l));
            plan.quayLandings[k] = new Vector2(pts[cut].x, pts[cut].z);
        }
        pts.RemoveRange(cut + 1, n - 1 - cut);
        for (int j = plan.waterfront.Count - 1; j >= 0; j--)
        {
            var e = plan.waterfront[j];
            if (e.street != s || e.to <= length + 1e-3f) continue;
            beds.taken.Insert(0, e);
            beds.takenAt.Insert(0, j);
            plan.waterfront.RemoveAt(j);
        }
    }

    static bool OnThePart(List<Vector3> pts, int from, Vector2 p)
    {
        if ((new Vector2(pts[from].x, pts[from].z) - p).magnitude < LandingOn) return false;
        for (int j = from + 1; j < pts.Count; j++)
        {
            var a = new Vector2(pts[j - 1].x, pts[j - 1].z);
            var ab = new Vector2(pts[j].x, pts[j].z) - a;
            float t = ab.sqrMagnitude > 1e-6f ? Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude) : 0f;
            if ((a + ab * t - p).magnitude < LandingOn) return true;
        }
        return false;
    }

    public static bool[] Kept(CityPlan plan, CityStreet s)
    {
        var pts = s.way.points;
        var kept = new bool[pts.Count];
        float along = 0f;
        for (int k = 0; k < pts.Count; k++)
        {
            if (k > 0) along += new Vector2(pts[k].x - pts[k - 1].x, pts[k].z - pts[k - 1].z).magnitude;
            foreach (var e in plan.waterfront)
                if (e.street == s && along >= e.from - 1e-3f && along <= e.to + 1e-3f) kept[k] = true;
        }
        return kept;
    }

    public static void Smooth(List<Vector3> pts, int passes, bool[] kept = null)
    {
        int n = pts.Count;
        if (n < 3) return;
        var y = new float[n];
        for (int k = 0; k < n; k++) y[k] = pts[k].y;
        for (int pass = 0; pass < passes; pass++)
        {
            var s = (float[])y.Clone();
            for (int k = 1; k < n - 1; k++)
                if (kept == null || !kept[k]) s[k] = (y[k - 1] + 2f * y[k] + y[k + 1]) * 0.25f;
            y = s;
        }
        for (int k = 0; k < n; k++) pts[k] = new Vector3(pts[k].x, y[k], pts[k].z);
    }

    public static bool Held(CityPlan plan, CityStreet s) => s.island || plan.waterfront.Exists(e => e.street == s);

    public static int Meet(CityPlan plan, List<CityStreet> streets, StreetBeds beds, System.Func<Vector2, float> hill = null)
    {
        var order = new List<CityStreet>(streets);
        var index = new Dictionary<CityStreet, int>();
        for (int k = 0; k < streets.Count; k++) index[streets[k]] = k;
        order.Sort((a, b) =>
        {
            int ha = Held(plan, a) ? 0 : 1, hb = Held(plan, b) ? 0 : 1;
            if (ha != hb) return ha.CompareTo(hb);
            if (a.rank != b.rank) return a.rank.CompareTo(b.rank);
            int c = b.Length.CompareTo(a.Length);
            return c != 0 ? c : index[a].CompareTo(index[b]);
        });
        var set = new List<CityStreet>();
        int moved = 0;
        foreach (var s in order)
        {
            bool stays = SquareStairs.Holds(plan, s), held = Held(plan, s);
            LevelPlaces.Pointed(plan, s);
            if (Ramp(s, set, plan, held, stays, hill, beds.line)) moved++;
            if (LevelPlaces.Joined(plan, s, beds)) Ramp(s, set, plan, held, stays, hill, beds.line);
            set.Add(s);
        }
        foreach (var s in order) StreetTurns.Ends(plan, s, order, LetGo);
        return moved;
    }

    static float Met(List<CityStreet> set, CityStreet s, Vector3 at, CityPlan plan, bool held, float most)
    {
        var e = new Vector2(at.x, at.z);
        if (LevelPlaces.Held(plan, s, e, out float top)) return top;
        float best = float.MaxValue, height = float.NaN;
        if (held) return height;
        foreach (var o in set)
        {
            if (o == s || !o.way.Near(e)) continue;
            float d = o.way.Nearest(e, out float y) - o.way.halfWidth;
            if (d > MeetWithin || d >= best || Mathf.Abs(y - at.y) > (most < EndMeetMost && EndsAt(plan, o, e, s.way.halfWidth + MeetWithin) ? EndMeetMost : most)) continue;
            best = d;
            height = y;
        }
        return height;
    }

    public static bool StairAt(CityPlan plan, CityStreet s, Vector3 p)
    {
        foreach (var t in plan.stairs)
            if (t.street == s)
            {
                var end = t.square != null ? t.foot : t.top;
                if ((new Vector2(end.x, end.z) - new Vector2(p.x, p.z)).magnitude <= LandingOn) return true;
            }
        return false;
    }

    static bool EndsAt(CityPlan plan, CityStreet o, Vector2 p, float within)
    {
        if (plan.stairs.Exists(t => t.street == o)) return false;
        Vector3 a = o.way.points[0], b = o.way.points[o.way.points.Count - 1];
        return Mathf.Min((new Vector2(a.x, a.z) - p).magnitude, (new Vector2(b.x, b.z) - p).magnitude) <= within;
    }

    public const float QuayHolds = 30f;

    static bool LetGo(CityPlan plan, Vector3 at)
    {
        var p = new Vector2(at.x, at.z);
        return (p - plan.quay).magnitude > QuayHolds && plan.areas.Exists(a => a.shelf != null && a.shelf.y > at.y && a.shelf.Off(p) < (a.shelf.y - at.y) / StreetGrades.MainSteepest);
    }

    static bool Ramp(CityStreet s, List<CityStreet> set, CityPlan plan, bool held, bool stays, System.Func<Vector2, float> hill, float line)
    {
        if (!s.island) StreetGrades.Pointed(s.way.points);
        if (!s.island && !held && !stays) StreetTurns.Turned(plan, s, at => Met(set, s, at, plan, false, EndMeetMost), p => Met(set, s, p, plan, false, MeetMost));
        var pts = s.way.points;
        int n = pts.Count;
        var kept = Kept(plan, s);
        var fast = new float[n];
        var run = new float[n];
        var y = new float[n];
        bool any = false;
        for (int k = 0; k < n; k++)
        {
            if (k > 0) run[k] = Mathf.Max(1e-3f, new Vector2(pts[k].x - pts[k - 1].x, pts[k].z - pts[k - 1].z).magnitude);
            y[k] = pts[k].y;
            fast[k] = stays && StairAt(plan, s, pts[k]) ? pts[k].y : Met(set, s, pts[k], plan, held || stays, (k == 0 || k == n - 1) && !plan.stairs.Exists(t => t.street == s) ? EndMeetMost : MeetMost);
            if (!float.IsNaN(fast[k]) && Mathf.Abs(fast[k] - y[k]) >= MeetLeast) any = true;
            else if (float.IsNaN(fast[k]) && (kept[k] && !LetGo(plan, pts[k]) || (k == 0 || k == n - 1) && plan.stairs.Exists(t => t.street == s))) fast[k] = y[k];
        }
        if (held && !any) return false;
        var under = new float[n];
        for (int k = 0; k < n; k++) under[k] = hill == null ? y[k] : hill(new Vector2(pts[k].x, pts[k].z));
        StreetGrades.Graded(y, under, fast, run, StreetGrades.SteepestOf(s), !s.island, StreetGrades.FillOf(s), StreetGrades.MostCut);
        for (int k = 0; k < n; k++) pts[k] = new Vector3(pts[k].x, Mathf.Max(y[k], Mathf.Min(pts[k].y, line)), pts[k].z);
        return true;
    }
}
