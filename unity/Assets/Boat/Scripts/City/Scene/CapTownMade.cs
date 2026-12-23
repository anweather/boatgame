using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The town in the caps made whole for play off the main thread, as plain shapes ready to be laid (CapTownLaid): its recipes shared out over the workers a level at a time and gathered into square cells, each cell's corners said from its own foot; what glows kept apart in every level, with a small bright stone at every lamp in the far ones, so the town shines from the sea; what a body meets of each cell, all of it but moss and the small growth round the great caps' stems, no higher than one can come; its light, its ground in pieces and its people by the hour.
public sealed class CapTownMade
{
    public const float SolidTo = 14.5f, SparkRound = 0.13f, SparkLift = 0.02f;
    const int Shares = 24;

    public sealed class CapTownCell
    {
        public Vector2Int at;
        public Vector3 foot;
        public readonly List<CapTownLot> near = new(), rooms = new();
        public readonly List<KitMesh.Skin> glows = new(), farGlows = new();
        public CapTownLot plain, skyline;
        public Vector3[] solid = Array.Empty<Vector3>();
        public int[] solidTriangles = Array.Empty<int>();
    }

    public readonly List<CapTownCell> cells = new();
    public readonly List<string> looks;
    public readonly List<CapTownGround.CapTownPiece> ground;
    public readonly CapTownLight light;
    public readonly IReadOnlyDictionary<CapHour, CapFolkMade> folk;
    public readonly string took;

    public CapTownMade(Func<double> clock)
    {
        double began = clock();
        var said = new List<string>();
        void Took(string what) { lock (said) said.Add(FormattableString.Invariant($"{what} {clock() - began:0.0}")); }
        var plan = TestGroundVillages.Plan(CapLanding.Key);
        Took("plan");
        var ground = CapTownGround.The.ground;
        var pieces = LowWork.Run(() => { var p = CapTownGround.The.Pieces(); Took("ground"); return p; });
        var lit = LowWork.Run(() => { var l = new CapTownLight(plan, ground.Height); Took("light"); return l; });
        var people = LowWork.Run(() => { var f = Folk(plan); Took("people"); return f; });
        var shares = Shared(plan);
        var levels = new[] { QuarterPieces.Near, QuarterPieces.Middle, QuarterPieces.Skyline };
        var made = new KitMesh[levels.Length * shares.Count];
        LowWork.For(0, made.Length, k => made[k] = KitMesh.LaidAs(levels[k / shares.Count], () => QuarterPieces.Village(shares[k % shares.Count], ground.Height)));
        Took("shapes");
        var byCell = new Dictionary<Vector2Int, CapTownCell>();
        CapTownCell Of(Vector2Int at)
        {
            if (byCell.TryGetValue(at, out var c)) return c;
            byCell[at] = c = new CapTownCell { at = at, foot = new Vector3((at.x + 0.5f) * QuarterPieces.Cell, 0f, (at.y + 0.5f) * QuarterPieces.Cell) };
            c.foot.y = Mathf.Round(CapTownGround.The.HeightAt(c.foot.x, c.foot.z));
            cells.Add(c);
            return c;
        }
        var skins = new Dictionary<(CapTownCell cell, int level, string look), List<KitMesh.Skin>>();
        for (int k = 0; k < made.Length; k++)
            foreach (var s in made[k].skins)
            {
                var key = (Of(s.cell), k / shares.Count, s.look);
                if (!skins.TryGetValue(key, out var list)) skins[key] = list = new List<KitMesh.Skin>();
                list.Add(s);
            }
        var gathered = skins.OrderBy(p => p.Key.look, StringComparer.Ordinal).ToArray();
        var whole = new KitMesh.Skin[gathered.Length];
        LowWork.For(0, gathered.Length, i => whole[i] = Gathered(gathered[i].Key.look, gathered[i].Key.cell, gathered[i].Value));
        looks = new List<string>();
        foreach (var of in Enumerable.Range(0, whole.Length).GroupBy(i => gathered[i].Key.cell))
        {
            List<KitMesh.Skin> At(int level, bool glows, bool within = false) => of.Where(i => gathered[i].Key.level == level && glows == (CapTownLight.GlowOf(whole[i].look) != Vector2.zero) && (glows || level > 0 || within == whole[i].look.EndsWith(KitMesh.Indoors))).Select(i => whole[i]).ToList();
            var cell = of.Key;
            cell.near.AddRange(CapTownLot.Merged(At(0, false), looks));
            cell.rooms.AddRange(CapTownLot.Merged(At(0, false, true), looks));
            cell.glows.AddRange(At(0, true));
            cell.farGlows.AddRange(At(1, true));
            cell.plain = CapTownLot.Merged(At(1, false), looks, false).FirstOrDefault();
            cell.skyline = CapTownLot.Merged(At(2, false), looks, false).FirstOrDefault();
        }
        Took("cells");
        LowWork.For(0, cells.Count, i => Solid(cells[i]));
        Took("solids");
        light = lit.Result;
        Sparks(light, Of);
        folk = people.Result;
        this.ground = pieces.Result;
        Took("all");
        took = string.Join(", ", said);
    }

    public CapTownMade(CapTownKept.CapTownOpened kept, Func<double> clock)
    {
        double began = clock();
        var said = new List<string>();
        void Took(string what) { lock (said) said.Add(FormattableString.Invariant($"{what} {clock() - began:0.00}")); }
        var pieces = LowWork.Run(() => { var p = CapTownGround.The.Pieces(); Took("ground"); return p; });
        var lit = LowWork.Run(() => { var l = kept.Light(); Took("light"); return l; });
        var made = new CapFolkMade[kept.hours.Length];
        var people = LowWork.Run(() => LowWork.For(0, made.Length, i => { made[i] = kept.Folk(i); Took("people"); }));
        var all = new CapTownCell[kept.cells];
        LowWork.For(0, all.Length, i => { all[i] = kept.Cell(i); Solid(all[i]); });
        Took("cells");
        cells.AddRange(all);
        looks = kept.looks;
        light = lit.Result;
        people.Wait();
        folk = Enumerable.Range(0, made.Length).ToDictionary(k => kept.hours[k], k => made[k]);
        ground = pieces.Result;
        took = "kept in its file, read: " + string.Join(", ", said);
    }

    static List<SettlementPlan> Shared(SettlementPlan plan)
    {
        var shares = new List<SettlementPlan>();
        for (int k = 0; k < Shares; k++) shares.Add(new SettlementPlan(plan.key));
        for (int i = 0; i < plan.buildings.Count; i++) shares[i % Shares].buildings.Add(plan.buildings[i]);
        for (int i = 0; i < plan.pieces.Count; i++) shares[i % Shares].pieces.Add(plan.pieces[i]);
        return shares;
    }

    static KitMesh.Skin Gathered(string look, CapTownCell cell, List<KitMesh.Skin> from)
    {
        var s = new KitMesh.Skin(look, null, cell.at);
        s.vertices.Capacity = s.normals.Capacity = from.Sum(f => f.vertices.Count);
        s.triangles.Capacity = from.Sum(f => f.triangles.Count);
        var soft = new List<int>();
        foreach (var f in from)
        {
            int first = s.vertices.Count;
            foreach (var v in f.vertices) s.vertices.Add(Whole(v) ? v - cell.foot : Vector3.zero);
            s.normals.AddRange(f.normals);
            for (int t = 0; t + 2 < f.triangles.Count; t += 3)
            {
                int a = f.triangles[t], b = f.triangles[t + 1], c = f.triangles[t + 2];
                if (!Whole(f.vertices[a]) || !Whole(f.vertices[b]) || !Whole(f.vertices[c])) continue;
                var into = f.soft.Exists(r => t >= r.from && t < r.to) ? soft : s.triangles;
                into.Add(first + a);
                into.Add(first + b);
                into.Add(first + c);
            }
        }
        if (soft.Count == 0) return s;
        s.soft.Add((s.triangles.Count, s.triangles.Count + soft.Count));
        s.triangles.AddRange(soft);
        return s;
    }

    static bool Whole(Vector3 v) => !float.IsNaN(v.x + v.y + v.z) && !float.IsInfinity(v.x + v.y + v.z);

    public static bool Meets(string look) => !KitMesh.Outdoors(look).StartsWith(CapGrowth.Moss);

    static void Solid(CapTownCell cell)
    {
        var ground = CapTownGround.The;
        var corners = new List<Vector3>();
        var triangles = new List<int>();
        foreach (var s in cell.near.Concat(cell.rooms).Select(l => l.shape).Concat(cell.glows).Where(s => Meets(s.look)))
        {
            var at = new int[s.vertices.Count];
            int till = s.soft.Count > 0 ? s.soft[0].from : s.triangles.Count;
            for (int t = 0; t + 2 < till; t += 3)
            {
                Vector3 a = s.vertices[s.triangles[t]], b = s.vertices[s.triangles[t + 1]], c = s.vertices[s.triangles[t + 2]];
                var middle = (a + b + c) / 3f + cell.foot;
                if (Mathf.Min(a.y, Mathf.Min(b.y, c.y)) + cell.foot.y > ground.HeightAt(middle.x, middle.z) + SolidTo) continue;
                for (int k = 0; k < 3; k++)
                {
                    int v = s.triangles[t + k];
                    if (at[v] == 0)
                    {
                        corners.Add(s.vertices[v]);
                        at[v] = corners.Count;
                    }
                    triangles.Add(at[v] - 1);
                }
            }
        }
        cell.solid = corners.ToArray();
        cell.solidTriangles = triangles.ToArray();
    }

    static readonly Vector3[] Stone = { Vector3.up, Vector3.right, Vector3.forward, Vector3.left, Vector3.back, Vector3.down };
    static readonly int[] StoneFaces = { 0, 2, 1, 0, 3, 2, 0, 4, 3, 0, 1, 4, 5, 1, 2, 5, 2, 3, 5, 3, 4, 5, 4, 1 };

    static void Sparks(CapTownLight light, Func<Vector2Int, CapTownCell> cellOf)
    {
        var by = new Dictionary<CapTownCell, KitMesh.Skin>();
        foreach (var l in light.lamps)
        {
            if (l.kind == CanopyLampKind.Small) continue;
            var cell = cellOf(KitMesh.CellAt(l.at, QuarterPieces.Cell));
            if (!by.TryGetValue(cell, out var s)) cell.farGlows.Add(by[cell] = s = new KitMesh.Skin(CapGrowth.Lantern, null, cell.at));
            int first = s.vertices.Count;
            foreach (var p in Stone)
            {
                s.vertices.Add(l.at + p * SparkRound + Vector3.up * SparkLift - cell.foot);
                s.normals.Add(p);
            }
            foreach (int f in StoneFaces) s.triangles.Add(first + f);
        }
    }

    static Dictionary<CapHour, CapFolkMade> Folk(SettlementPlan plan)
    {
        var hours = (CapHour[])Enum.GetValues(typeof(CapHour));
        var made = new CapFolkMade[hours.Length];
        LowWork.For(0, hours.Length, k => made[k] = new CapFolkMade(new CapTown(CapLanding.Plan, plan).Folk(hours[k], plan)));
        return Enumerable.Range(0, hours.Length).ToDictionary(k => hours[k], k => made[k]);
    }
}
