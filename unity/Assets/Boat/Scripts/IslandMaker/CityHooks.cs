using System.Collections.Generic;
using UnityEngine;

// The ends of streets that double back on themselves by a gate or another street (C98, C107): the corner taken out where no front is left without a street, the street ended at it where one would be, and a loop by a gate that serves nothing taken off.
public static class CityHooks
{
    public const float HookBack = 120f, HookReach = 20f, GateHookBack = 90f, GateWithin = 40f, HookSteepest = 2f;

    public static bool Hooked(List<Vector2> l, int corner, float most = HookBack) => corner >= 1 && corner + 1 < l.Count && Vector2.Angle(l[corner] - l[corner - 1], l[corner + 1] - l[corner]) > most;

    public static int HookNearAnEnd(List<Vector2> l, List<Vector2> gates = null)
    {
        float Most(Vector2 at)
        {
            if (gates == null) return HookBack;
            foreach (var g in gates)
                if ((g - at).magnitude <= GateWithin) return GateHookBack;
            return 180f;
        }
        float walked = 0f;
        for (int k = 1; k + 1 < l.Count && (k == 1 || walked <= HookReach); k++)
        {
            walked += (l[k] - l[k - 1]).magnitude;
            if (Hooked(l, k, Most(l[k]))) return k;
        }
        walked = 0f;
        for (int k = l.Count - 2; k >= 1 && (k == l.Count - 2 || walked <= HookReach); k--)
        {
            walked += (l[k + 1] - l[k]).magnitude;
            if (Hooked(l, k, Most(l[k]))) return k;
        }
        return -1;
    }

    public static void Unhook(CityWork w)
    {
        var said = w.plan.joins ?? new CityJoins.Said();
        var gates = new List<Vector2>();
        if (w.plan.wall != null) foreach (var g in w.plan.wall.gates) gates.Add(g.at);
        foreach (var a in new List<CityStreet>(w.plan.streets))
        {
            if (!CityStreetLines.Editable(a) || a.rank == RoadRank.Major) continue;
            if (LoopsByAGate(a, gates) && ServesNothing(w.plan, a)) TakeOff(w, a, said);
            else Unhook(w, a, said, gates);
        }
    }

    static bool LoopsByAGate(CityStreet s, List<Vector2> gates)
    {
        var line = CityStreetLines.Flat(s);
        return line.Count > 2 && (line[0] - line[^1]).magnitude <= s.way.halfWidth && gates.Exists(g => line.Exists(p => (g - p).magnitude <= GateWithin));
    }

    static bool ServesNothing(CityPlan plan, CityStreet s)
    {
        if (plan.plots.Exists(p => p.street == s || CityKnits.FrontsOnly(plan, p, s)) || plan.open.Exists(p => p.street == s)) return false;
        var mouth = CityStreetLines.Flat(s)[0];
        return !plan.streets.Exists(o => o != s && o.kind != CityStreetKind.Bridge && CityStreetLines.Flat(o) is var l && (EndsUpIt(l[0]) || EndsUpIt(l[^1])));

        bool EndsUpIt(Vector2 end) => (end - mouth).magnitude > CityRoads.JoinWithin && s.way.Nearest(end, out _) <= s.way.halfWidth + CitySquareEnds.StubPast;
    }

    static void TakeOff(CityWork w, CityStreet s, CityJoins.Said said)
    {
        var line = CityStreetLines.Flat(s);
        w.Take(s);
        w.plan.signs.RemoveAll(sign => sign.on == "street corner" && sign.words == s.name && ((sign.at - line[0]).magnitude < 1f || (sign.at - line[^1]).magnitude < 1f));
        said.unhooked++;
    }

    internal static void Unhook(CityWork w, CityStreet s, CityJoins.Said said, List<Vector2> gates = null)
    {
        var line = CityStreetLines.Flat(s);
        bool changed = false;
        float most = CityLayouts.GradeOf(s.rank) * HookSteepest;
        for (int k; line.Count > 2 && (k = HookNearAnEnd(line, gates)) >= 0; changed = true)
        {
            var a = line[k - 1];
            var b = line[k + 1];
            float run = (b - a).magnitude;
            if (run > 1e-3f && Mathf.Abs(w.H(b, out _) - w.H(a, out _)) / run > most) break;
            var taken = new List<Vector2>(line);
            taken.RemoveAt(k);
            if (!LeavesAFrontless(w.plan, s, line, taken))
            {
                line = taken;
                continue;
            }
            var cut = EndsAtTheCorner(line, k);
            if (cut.Count < 2 || LeavesAFrontless(w.plan, s, line, cut)) break;
            line = cut;
        }
        if (!changed) return;
        said.unhooked++;
        CityStreetLines.Relay(w, s, line, said);
    }

    static List<Vector2> EndsAtTheCorner(List<Vector2> line, int corner)
    {
        bool nearerTheEnd = CityStreetLines.Length(line.GetRange(corner, line.Count - corner)) <= CityStreetLines.Length(line.GetRange(0, corner + 1));
        return nearerTheEnd ? line.GetRange(0, corner + 1) : line.GetRange(corner, line.Count - corner);
    }

    static bool LeavesAFrontless(CityPlan plan, CityStreet s, List<Vector2> was, List<Vector2> now)
    {
        float reach = s.way.halfWidth + CityRoads.FrontWithin;
        foreach (var p in plan.plots)
        {
            if (p.type.floating || p.type.role == BuildingRole.House || p.type.role == BuildingRole.PoorHouse) continue;
            var front = p.at + p.front * (p.depth * 0.5f);
            if (CityStreetCrossings.Nearest(was, front, out _, out _) > reach || CityStreetCrossings.Nearest(now, front, out _, out _) <= reach) continue;
            if (!plan.streets.Exists(o => o != s && o.way.Nearest(front, out _) <= o.way.halfWidth + CityRoads.FrontWithin)) return true;
        }
        return false;
    }
}
