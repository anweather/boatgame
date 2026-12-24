using System.Collections.Generic;
using UnityEngine;

// Where a city's streets meet, one surface (C84, the user: "the roads just all kind of overlap and clip"): run once the streets are named, before the signs. First a street of lower rank (or the shorter of one rank) is taken off where it runs inside another (Alongside: its edge within AlongBeside of the other's, at under AlongDegrees to it, where no house could stand between them, away from the other's ends), its pieces of LeastStreet or more kept; then a street that crosses another is cut in two at it, each half ending on the other's edge (Split, the lower rank cut, never a street cut into the ground or an island's own path); a street's end on another (or within GapReach short of it) is laid again to end on that street's edge, square to it: near square already, by a short stub square to it (Stub); at a slant, from where it stands clear of that street straight across to its edge (Across); two streets that meet end to end end on one mitred line (Mitre). A new line is kept only if it keeps StreetClear off every plot and stays over the sea; where none is, and over what CityStreetSurface still finds (a sliver, a crossing, a gap, a patch of street on street, in balls up to JointMost across), a small square is laid (a CityArea of kind Joint, or LaneJoint where two lanes meet), in up to SweepPasses passes. Said says what was done and why each square was laid.
public static class CityJoins
{
    public const string Joint = "joint", LaneJoint = "lane joint";
    public const int SweepPasses = 3;
    public const float JointPad = 1.5f, JointMost = 12f;

    public static bool IsJoint(CityArea a) => a.kind == Joint || a.kind == LaneJoint || CityPlaces.IsPlace(a);

    public sealed class Said
    {
        public int alongside, split, stubs, across, mitres, joints, kept, already, passes, relaid, unhooked, cornersIn, cornersLeft;
        public float alongsideMetres;
        public readonly List<string> left = new(), squares = new();
        public readonly List<int> perPass = new();

        public override string ToString() => $"{alongside} streets taken off where they ran inside another ({alongsideMetres:0} m), {split} crossings cut in two, {stubs} ends squared by a stub, {across} laid across square, {mitres} ends mitred, {joints} squares laid, {already} square already, {kept} left as they were, the ends in {passes} passes ({string.Join(", ", perPass)} laid again), {unhooked} ends that doubled back laid straight";
    }

    public static Said Mend(CityWork w) => new CityMending(w).Mend();

    public static void Sweep(CityPlan plan, Said said, List<(Vector2 at, float radius, string why)> stuck = null)
    {
        bool changed = true;
        if (stuck != null)
            foreach (var (at, radius, why) in stuck) Lay(plan, said, at, radius, Joint, why);
        for (int pass = 0; pass < SweepPasses && changed; pass++)
        {
            changed = false;
            var surface = new CityStreetSurface(plan);
            foreach (var m in surface.meetings)
            {
                bool sliver = m.degrees < CityStreetSurface.SquareLeast && !m.squared && !m.ends;
                bool crossing = !m.end && !m.squared;
                if (!sliver && !crossing) continue;
                changed |= Lay(plan, said, m.at, CityStreetCrossings.HalfOf(m.street) + CityStreetCrossings.HalfOf(m.other) + JointPad, m.street.rank == RoadRank.Lane && m.other.rank == RoadRank.Lane ? LaneJoint : Joint, $"{CityStreetLines.Named(m.street)} {(m.end ? "ends on" : "crosses")} {CityStreetLines.Named(m.other)} at {m.degrees:0} degrees");
            }
            foreach (var g in surface.gaps) changed |= Lay(plan, said, g.at, CityStreetCrossings.HalfOf(g.street) + g.metres + JointPad, g.street.rank == RoadRank.Lane ? LaneJoint : Joint, $"{CityStreetLines.Named(g.street)} ends {g.metres:0.0} m short");
            foreach (var patch in Patches(surface.OverlapCells()))
                foreach (var ball in Balls(patch, JointMost - JointPad)) changed |= Cover(plan, said, ball);
        }
    }

    static bool Lay(CityPlan plan, Said said, Vector2 at, float radius, string kind, string why)
    {
        var near = plan.areas.Find(a => IsJoint(a) && (a.at - at).magnitude < a.radius && (a.at - at).magnitude + radius <= JointMost);
        if (near != null)
        {
            float was = near.radius;
            near.radius = Mathf.Max(was, (at - near.at).magnitude + radius);
            return near.radius > was + 0.01f;
        }
        plan.areas.Add(new CityArea { kind = kind, at = at, radius = radius });
        said.joints++;
        said.squares.Add($"at {at.x - plan.market.x:0},{at.y - plan.market.y:0}, {radius:0.0} m: {why}");
        return true;
    }

    static bool Cover(CityPlan plan, Said said, List<Vector2> cells)
    {
        var mid = Vector2.zero;
        foreach (var c in cells) mid += c;
        mid /= cells.Count;
        float r = 0f;
        foreach (var c in cells) r = Mathf.Max(r, (c - mid).magnitude);
        return Lay(plan, said, mid, r + JointPad, Joint, $"{cells.Count * CityStreetSurface.Cell * CityStreetSurface.Cell:0.0} m2 of two streets on one another");
    }

    static List<List<Vector2>> Patches(List<Vector2> cells)
    {
        var patches = new List<List<Vector2>>();
        var used = new bool[cells.Count];
        for (int i = 0; i < cells.Count; i++)
        {
            if (used[i]) continue;
            var patch = new List<Vector2> { cells[i] };
            used[i] = true;
            for (int g = 0; g < patch.Count; g++)
                for (int j = 0; j < cells.Count; j++)
                    if (!used[j] && (cells[j] - patch[g]).sqrMagnitude <= CityStreetSurface.Cell * CityStreetSurface.Cell * 2.1f)
                    {
                        used[j] = true;
                        patch.Add(cells[j]);
                    }
            patches.Add(patch);
        }
        return patches;
    }

    static List<List<Vector2>> Balls(List<Vector2> cells, float most)
    {
        var balls = new List<List<Vector2>>();
        var left = new List<Vector2>(cells);
        while (left.Count > 0)
        {
            var seed = left[0];
            var ball = left.FindAll(c => (c - seed).magnitude <= most * 0.5f);
            left.RemoveAll(c => (c - seed).magnitude <= most * 0.5f);
            balls.Add(ball);
        }
        return balls;
    }
}
