// Steps out of a nook of a ship's deck one can drop into from a roof and not climb out of again (brief 619): each ship's own solid is walked with the player's measures (WalkedColumns), and where the deck between her houses would hold somebody, hatch covers on casks (HulkDecks) are stood in it as stairs, each no higher over the last than one jumps, where the walk says they let one out; a nook too narrow for a stair is covered.
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class HulkSteps
{
    const float Cell = 0.25f, Round = 2f, Sea = -30f, Rise = 0.85f, Within = 0.7f, CoverUnder = 0.3f;
    static readonly float[] Wides = { 0.75f, 0.55f };
    const int Tries = 16;

    readonly struct Step
    {
        public readonly Vector3 foot;
        public readonly float high, wide, deep;
        public readonly Quaternion turn;

        public Step(Vector3 foot, float high, float wide, float deep, Quaternion turn) => (this.foot, this.high, this.wide, this.deep, this.turn) = (foot, high, wide, deep, turn);

        public ShipPart Part(int seed) => new(HulkDecks.Make(1, wide, deep, high, seed), foot - turn * new Vector3(wide * 0.5f, 0f, deep * 0.5f), turn, false);
    }

    public static bool Lay(ShipBody body, Vector3[] corners, int[] triangles)
    {
        if (body.kind != ShipBodyKind.Ship || corners.Length == 0) return false;
        var laid = new List<Step>();
        foreach (var nook in Held(body, corners, triangles, laid).Where(OpenAbove))
        {
            var steps = Wides.SelectMany(w => Stairs(nook, w).Take(Tries)).Append(Cover(nook)).FirstOrDefault(s => !Held(body, corners, triangles, laid.Concat(s)).Exists(h => Meets(h, nook)));
            if (steps != null) laid.AddRange(steps);
        }
        foreach (var s in laid) body.parts.Add(s.Part(body.parts.Count));
        return laid.Count > 0;
    }

    static List<WalkedColumns.Held> Held(ShipBody body, Vector3[] corners, int[] triangles, IEnumerable<Step> steps)
    {
        var all = new List<WalkedColumns.Held>();
        foreach (float shifted in new[] { 0f, Cell * 0.5f })
            foreach (var h in Held(body, corners, triangles, steps, shifted))
                if (!all.Exists(o => Meets(o, h))) all.Add(h);
        return all;
    }

    static List<WalkedColumns.Held> Held(ShipBody body, Vector3[] corners, int[] triangles, IEnumerable<Step> steps, float shifted)
    {
        Vector3 lo = corners[0], hi = lo;
        foreach (var p in corners) (lo, hi) = (Vector3.Min(lo, p), Vector3.Max(hi, p));
        var a = new WalkedColumns.Asked { cell = Cell, lo = new Vector2(lo.x - Round - shifted, lo.z - Round - shifted), hi = new Vector2(hi.x + Round, hi.z + Round), ground = (_, _) => Sea, water = (_, _) => -body.at.y, town = (_, _) => true, comesAnywhere = true };
        var ship = new WalkedColumns.Solid("ship");
        ship.Mesh(corners, triangles);
        a.solids.Add(ship);
        foreach (var s in steps)
        {
            var box = new WalkedColumns.Solid("step");
            box.Box(s.foot + Vector3.up * (s.high * 0.5f), new Vector3(s.wide, s.high, s.deep), s.turn);
            a.solids.Add(box);
        }
        return new WalkedColumns(a).Places();
    }

    static bool OpenAbove(WalkedColumns.Held h) => h.openAbove && h.lip != null;

    static bool Meets(WalkedColumns.Held a, WalkedColumns.Held b) => a.lo.x <= b.hi.x && b.lo.x <= a.hi.x && a.lo.z <= b.hi.z && b.lo.z <= a.hi.z && a.lo.y <= b.hi.y + 1f && b.lo.y <= a.hi.y + 1f;

    static IEnumerable<List<Step>> Stairs(WalkedColumns.Held nook, float wide)
    {
        var (from, to) = nook.lip.Value;
        var along = new Vector3(to.x - from.x, 0f, to.z - from.z).normalized;
        int many = Mathf.Max(1, Mathf.CeilToInt((to.y - from.y) / Rise) - 1);
        float each = (to.y - from.y) / (many + 1);
        var ways = new[] { Vector3.Cross(Vector3.up, along), Vector3.Cross(along, Vector3.up), -along, along };
        return nook.cells.OrderBy(p => (p - from).sqrMagnitude).SelectMany(p => ways.Select(w => Stair(p, w, many, each, wide))).Where(s => s.TrueForAll(q => Inside(nook, q)));
    }

    static List<Step> Cover(WalkedColumns.Held nook)
    {
        var (from, to) = nook.lip.Value;
        var turn = Quaternion.LookRotation(new Vector3(to.x - from.x, 0f, to.z - from.z));
        var back = Quaternion.Inverse(turn);
        Vector3 lo = Vector3.one * float.MaxValue, hi = -lo;
        foreach (var c in nook.cells) (lo, hi) = (Vector3.Min(lo, back * c), Vector3.Max(hi, back * c));
        var middle = turn * new Vector3((lo.x + hi.x) * 0.5f, lo.y, (lo.z + hi.z) * 0.5f);
        return new List<Step> { new(middle, to.y - lo.y - CoverUnder, hi.x - lo.x + Cell, hi.z - lo.z + Cell, turn) };
    }

    static List<Step> Stair(Vector3 top, Vector3 down, int many, float each, float wide)
    {
        var all = new List<Step>();
        for (int k = 0; k < many; k++) all.Add(new Step(top + down * (wide * k), each * (many - k), wide, wide, Quaternion.LookRotation(down)));
        return all;
    }

    static bool Inside(WalkedColumns.Held nook, Step s)
    {
        int on = 0;
        for (int k = 0; k < 9; k++)
        {
            var p = s.foot + s.turn * new Vector3((k % 3 - 1) * s.wide * 0.4f, 0f, (k / 3 - 1) * s.deep * 0.4f);
            if (nook.cells.Exists(c => Mathf.Abs(c.x - p.x) <= Cell * 0.6f && Mathf.Abs(c.z - p.z) <= Cell * 0.6f)) on++;
        }
        return on >= 9 * Within;
    }
}
