using System.Collections.Generic;
using UnityEngine;

// The groves' floor (B212), as numbers: low ferns under each palm's crown, more under the taller, none at a foot, on a fallen trunk or in the way; and fallen palms: now and then a grown palm's fellow lies as a whole trunk on the ground beside it, fallen away from the sea or along the slope, some with their dry fronds still on and some rotting into the sand, each fixed by the island's seed (D2); none in the water, on ground too steep to lie on, in the village or its way to the dock, on the hill path, nor across a standing palm's foot or another fallen one. Plain arithmetic for the island's worker thread; Islands draws them (PlantStand) and makes each solid to walk into.
public static class FallenPalms
{
    public const float Share = 0.22f, RottenShare = 0.35f, FromFoot = 2.5f, Across = 0.34f, Steepest = 0.35f, ClearOfFoot = 0.9f, Dry = 1.2f, Apart = 3f;
    public const float FernsUnder = 0.7f, FernClear = 0.7f, FernApart = 1.1f, FernDry = 1.4f;
    public const int FernsAPalm = 7;
    public const float FernCell = 2f;

    static long FernKey(int i, int j) => ((long)i << 32) ^ (uint)j;

    public struct Log
    {
        public Vector3 middle, way;
        public float length, across;
        public bool rotten;

        public Vector2 Middle => new Vector2(middle.x, middle.z);
        public Vector2 Way => new Vector2(way.x, way.z).normalized;
    }

    public static List<Log> Place(IslandPlan plan, List<PalmGroves.Palm> palms, float[] heights, int n, float step)
    {
        var logs = new List<Log>();
        if (palms == null) return logs;
        var laid = new Laying(plan, heights, n, step);
        float Ground(Vector2 local) => laid.Ground(local);
        palms = FromPlan(laid, palms);
        for (int i = 0; i < palms.Count; i++)
        {
            var palm = palms[i];
            if (palm.height < 6f || U(plan, palm.number, 1) >= Share) continue;
            float length = palm.height * Mathf.Lerp(0.7f, 0.95f, U(plan, palm.number, 2));
            float a = U(plan, palm.number, 3) * Mathf.PI * 2f;
            var way = new Vector2(Mathf.Sin(a), Mathf.Cos(a));
            var foot = palm.Foot + new Vector2(Mathf.Cos(a + 1.3f), Mathf.Sin(a + 1.3f)) * FromFoot;
            var mid = foot + way * (length * 0.5f);
            if (!Lies(laid, foot, foot + way * length, Ground, palms, logs)) continue;
            float hFoot = Ground(foot), hTip = Ground(foot + way * length);
            var dir = new Vector3(way.x * length, hTip - hFoot, way.y * length).normalized;
            logs.Add(new Log { middle = new Vector3(mid.x, (hFoot + hTip) * 0.5f + Across * 0.5f, mid.y), way = dir, length = length, across = Across, rotten = U(plan, palm.number, 4) < RottenShare });
        }
        if (laid.moved)
            for (int k = 0; k < logs.Count; k++)
            {
                var l = logs[k];
                l.middle = laid.ToPlan(l.middle);
                logs[k] = l;
            }
        return logs;
    }

    public static List<InlandPlants.Piece> Ferns(IslandPlan plan, List<PalmGroves.Palm> palms, List<Log> logs, float[] heights, int n, float step)
    {
        var ferns = new List<InlandPlants.Piece>();
        if (palms == null) return ferns;
        var laid = new Laying(plan, heights, n, step);
        float Ground(Vector2 local) => laid.Ground(local);
        palms = FromPlan(laid, palms);
        if (laid.moved && logs != null)
        {
            var shifted = new List<Log>(logs.Count);
            foreach (var l in logs)
            {
                var q = l;
                q.middle = new Vector3(l.middle.x - laid.shift.x, l.middle.y, l.middle.z - laid.shift.y);
                shifted.Add(q);
            }
            logs = shifted;
        }
        var feet = new Dictionary<long, List<Vector2>>();
        foreach (var p in palms)
        {
            var f = p.Foot;
            long fk = FernKey(Mathf.FloorToInt(f.x / FernCell), Mathf.FloorToInt(f.y / FernCell));
            if (!feet.TryGetValue(fk, out var fl)) feet[fk] = fl = new List<Vector2>();
            fl.Add(f);
        }
        bool ClearOfPalms(Vector2 at)
        {
            int ci = Mathf.FloorToInt(at.x / FernCell), cj = Mathf.FloorToInt(at.y / FernCell);
            for (int dj = -1; dj <= 1; dj++)
                for (int di = -1; di <= 1; di++)
                    if (feet.TryGetValue(FernKey(ci + di, cj + dj), out var fl))
                        foreach (var f in fl) if ((f - at).sqrMagnitude < FernClear * FernClear) return false;
            return true;
        }
        var fallen = new (Vector2 a, Vector2 b)[logs.Count];
        for (int i = 0; i < fallen.Length; i++)
        {
            var l = logs[i];
            fallen[i] = (l.Middle - l.Way * (l.length * 0.5f), l.Middle + l.Way * (l.length * 0.5f));
        }
        var tried = new List<InlandPlants.Piece>[palms.Count];
        var triedAt = new List<Vector2>[palms.Count];
        GridRows.Each(palms.Count, i =>
        {
            var palm = palms[i];
            float reach = Mathf.Max(1.5f, palm.crown * FernsUnder);
            int want = Mathf.RoundToInt(FernsAPalm * Mathf.Clamp01(palm.height / 8f));
            var these = tried[i] = new List<InlandPlants.Piece>();
            var where = triedAt[i] = new List<Vector2>();
            for (int k = 0; k < want; k++)
            {
                int salt = palm.number * 16 + k;
                float r = reach * Mathf.Sqrt(U(plan, salt, 11)), a = U(plan, salt, 12) * Mathf.PI * 2f;
                var at = palm.Crown + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r;
                float h = Ground(at);
                if (h < FernDry || PalmGroves.InTheWay(plan, laid.World(at))) continue;
                if (Mathf.Abs(Ground(at + new Vector2(0.8f, 0f)) - Ground(at - new Vector2(0.8f, 0f))) > 0.8f || Mathf.Abs(Ground(at + new Vector2(0f, 0.8f)) - Ground(at - new Vector2(0f, 0.8f))) > 0.8f) continue;
                if (!ClearOfPalms(at)) continue;
                bool clear = true;
                foreach (var (from, to) in fallen) if (ForestTrees.FromLine(at, from, to) < FernClear) { clear = false; break; }
                if (!clear) continue;
                float wide = Mathf.Lerp(0.8f, 1.6f, U(plan, salt, 13));
                these.Add(new InlandPlants.Piece { kind = InlandPlants.Kind.Fern, at = laid.ToPlan(new Vector3(at.x, h, at.y)), size = new Vector3(wide, Mathf.Lerp(0.5f, 1.1f, U(plan, salt, 14)), wide), turn = U(plan, salt, 15) * 360f, dense = InlandPlants.DenseOf(InlandPlants.Kind.Fern) });
                where.Add(at);
            }
        });
        var near = new Dictionary<long, List<Vector2>>();
        for (int i = 0; i < palms.Count; i++)
            for (int k = 0; k < tried[i].Count; k++)
            {
                var at = triedAt[i][k];
                bool clear = true;
                long key = ((long)Mathf.FloorToInt(at.x / 4f) << 32) ^ (uint)Mathf.FloorToInt(at.y / 4f);
                for (int dz = -1; dz <= 1 && clear; dz++)
                    for (int dx = -1; dx <= 1 && clear; dx++)
                        if (near.TryGetValue(((long)(Mathf.FloorToInt(at.x / 4f) + dx) << 32) ^ (uint)(Mathf.FloorToInt(at.y / 4f) + dz), out var list))
                            foreach (var o in list) if ((o - at).sqrMagnitude < FernApart * FernApart) { clear = false; break; }
                if (!clear) continue;
                if (!near.TryGetValue(key, out var mine)) near[key] = mine = new List<Vector2>();
                mine.Add(at);
                ferns.Add(tried[i][k]);
            }
        return ferns;
    }

    static List<PalmGroves.Palm> FromPlan(Laying laid, List<PalmGroves.Palm> palms)
    {
        if (!laid.moved) return palms;
        var into = new List<PalmGroves.Palm>(palms.Count);
        foreach (var p in palms)
        {
            var q = p;
            q.at = new Vector3(p.at.x - laid.shift.x, p.at.y, p.at.z - laid.shift.y);
            into.Add(q);
        }
        return into;
    }

    static bool Lies(Laying laid, Vector2 from, Vector2 to, System.Func<Vector2, float> ground, List<PalmGroves.Palm> palms, List<Log> logs)
    {
        for (int k = 0; k <= 6; k++)
        {
            var at = Vector2.Lerp(from, to, k / 6f);
            if (ground(at) < Dry) return false;
            if (PalmGroves.InTheWay(laid.plan, laid.World(at))) return false;
        }
        float rise = Mathf.Abs(ground(to) - ground(from)) / Mathf.Max((to - from).magnitude, 0.1f);
        if (rise > Steepest) return false;
        foreach (var p in palms)
            if (ForestTrees.FromLine(p.Foot, from, to) < ClearOfFoot) return false;
        foreach (var l in logs)
        {
            var b = l.Middle - l.Way * (l.length * 0.5f);
            var e = l.Middle + l.Way * (l.length * 0.5f);
            if (ForestTrees.FromLine(Vector2.Lerp(from, to, 0.5f), b, e) < Apart || ForestTrees.FromLine(from, b, e) < Apart || ForestTrees.FromLine(to, b, e) < Apart) return false;
        }
        return true;
    }

    static float U(IslandPlan plan, int index, int salt) => Seeded.Unit(plan.seed * 41 + salt * 2141, 1700000 + index);
}
