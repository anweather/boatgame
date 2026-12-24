using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Any place of the list (PlaceList) made whole as plain shapes ready to be kept in a file and laid in play: its recipes shared over the workers a level at a time and gathered into square cells, each cell's corners said from its own foot: near by look, the insides of its rooms, what glows, the straw fringed and bare, its plain and skyline shapes, a small bright stone at every lamp for the far ones, and what a body meets of it, made from the plain shapes with the rooms' floors, stairs and furniture kept (and, where the place says its plain shapes have no decks, its grown ones whole), every corner on a lattice a foot does not feel (Foothold) and said once. A cell's looks of one sheen are laid together for drawing (Lot, TownLot), each corner knowing its look's place in the town's palette.
public enum TownPart { Near, Rooms, Glows, FarGlows, Fringe, Bare, Plain, Skyline }

public sealed class TownCell
{
    public static readonly int Parts = Enum.GetValues(typeof(TownPart)).Length;

    public Vector2Int at;
    public Vector3 foot;
    public readonly List<KitMesh.Skin>[] parts = Enumerable.Range(0, Parts).Select(_ => new List<KitMesh.Skin>()).ToArray();
    public Vector3[] solid = Array.Empty<Vector3>();
    public int[] solidTriangles = Array.Empty<int>();

    public TownLot[] near = Array.Empty<TownLot>(), rooms = Array.Empty<TownLot>();
    public TownLot plain, skyline;

    public List<KitMesh.Skin> Of(TownPart part) => parts[(int)part];

    public static List<string> Looks(IEnumerable<string> all) => all.Select(KitMesh.Outdoors).Distinct().ToList();

    static IEnumerable<TownLot> Lots(List<KitMesh.Skin> skins, List<string> looks, bool apart) => TownLot.Merged(skins.Where(s => !s.Painted), looks, apart).Concat(skins.Where(s => s.Painted).Select(s => new TownLot(s)));

    public void Lot(List<string> looks)
    {
        near = Lots(Of(TownPart.Near), looks, true).ToArray();
        rooms = Lots(Of(TownPart.Rooms), looks, true).ToArray();
        plain = TownLot.Merged(Of(TownPart.Plain), looks, false).FirstOrDefault();
        skyline = TownLot.Merged(Of(TownPart.Skyline), looks, false).FirstOrDefault();
    }
}

public sealed class TownMade
{
    public const float SolidLeast = 0.2f, Foothold = 0.005f, SparkRound = 0.13f, SparkLift = 0.02f;
    public const string Straw = "straw";
    const int Shares = 24;

    public static readonly KitLevel Solid = new(QuarterPieces.Cell, QuarterPieces.FineCell, QuarterPieces.Furniture, QuarterPieces.Yards, true, SolidLeast, true), SolidGrown = new(QuarterPieces.Cell, QuarterPieces.FineCell, QuarterPieces.Furniture, QuarterPieces.Yards, true, SolidLeast, true, true);

    public readonly List<TownCell> cells = new();
    public readonly TownLamps lamps;
    public readonly string took;

    public TownMade(MadePlace place, Func<double> clock, IEnumerable<(Vector3[] at, int[] tris)> rock = null)
    {
        double began = clock();
        var said = new List<string>();
        void Took(string what) { lock (said) said.Add(FormattableString.Invariant($"{what} {clock() - began:0.0}")); }
        var plan = place.Plan;
        var ground = place.Ground;
        _ = ground.Height(0f, 0f);
        Took("plan");
        var shares = Shared(place);
        var levels = new[] { QuarterPieces.Near, QuarterPieces.Middle, QuarterPieces.Skyline, place.wholeUnderfoot ? SolidGrown : Solid };
        var made = new KitMesh[levels.Length * shares.Count];
        LowWork.For(0, made.Length, k => made[k] = KitMesh.LaidAs(levels[k / shares.Count], () => shares[k % shares.Count](levels[k / shares.Count])));
        Took("shapes");
        lamps = new TownLamps(place, made.Take(shares.Count).SelectMany(m => m.hearths));
        Took("light");
        var byCell = new Dictionary<Vector2Int, TownCell>();
        TownCell Of(Vector2Int at)
        {
            if (byCell.TryGetValue(at, out var c)) return c;
            byCell[at] = c = new TownCell { at = at, foot = new Vector3((at.x + 0.5f) * QuarterPieces.Cell, 0f, (at.y + 0.5f) * QuarterPieces.Cell) };
            float size = ground.Size;
            c.foot.y = Mathf.Round(Mathf.Max(ground.Height(Mathf.Clamp(c.foot.x, 0f, size), Mathf.Clamp(c.foot.z, 0f, size)), Mathf.Max(ground.Water, -100f)));
            cells.Add(c);
            return c;
        }
        var skins = new Dictionary<(TownCell cell, int part, string look), List<KitMesh.Skin>>();
        void Take(Vector2Int cell, int part, KitMesh.Skin s)
        {
            if (s.triangles.Count == 0) return;
            var key = (Of(cell), part, part == TownCell.Parts ? "" : s.look);
            if (!skins.TryGetValue(key, out var list)) skins[key] = list = new List<KitMesh.Skin>();
            list.Add(s);
        }
        for (int k = 0; k < made.Length; k++)
        {
            int level = k / shares.Count;
            foreach (var s in made[k].skins)
            {
                bool fine = s.part != null && s.part == made[k].finePart;
                var cell = fine ? Coarser(s.cell) : s.cell;
                if (level == 3)
                {
                    if (place.meets(KitMesh.Outdoors(s.look))) Take(cell, TownCell.Parts, s);
                    continue;
                }
                bool glows = lamps.GlowOf(s.look) != Vector2.zero;
                if (level == 0) Take(cell, (int)(glows ? TownPart.Glows : fine || s.look.EndsWith(KitMesh.Indoors) ? TownPart.Rooms : TownPart.Near), s);
                else if (!glows) Take(cell, (int)(level == 1 ? TownPart.Plain : TownPart.Skyline), s);
                else if (level == 1) Take(cell, (int)TownPart.FarGlows, s);
            }
            if (level != 0) continue;
            foreach (var (cell, (fringed, bare)) in made[k].thatchByCell)
            {
                Take(cell, (int)TownPart.Fringe, Strawed(fringed, cell));
                Take(cell, (int)TownPart.Bare, Strawed(bare, cell));
            }
        }
        foreach (var s in Rocky(rock)) Take(s.cell, TownCell.Parts, s);
        var gathered = skins.OrderBy(p => p.Key.part).ThenBy(p => p.Key.look, StringComparer.Ordinal).ToArray();
        var whole = new KitMesh.Skin[gathered.Length];
        LowWork.For(0, gathered.Length, i =>
        {
            var (cell, part, look) = gathered[i].Key;
            whole[i] = Gathered(look, cell, gathered[i].Value);
            if (part == (int)TownPart.Glows) whole[i] = KitGrain.Laid(whole[i]);
            if (part == TownCell.Parts) Welded(cell, whole[i], ground, place.tall);
        });
        for (int i = 0; i < whole.Length; i++)
            if (gathered[i].Key.part < TownCell.Parts) gathered[i].Key.cell.parts[gathered[i].Key.part].Add(whole[i]);
        LowWork.For(0, cells.Count, i =>
        {
            Grained(cells[i].Of(TownPart.Near));
            Grained(cells[i].Of(TownPart.Rooms));
        });
        Sparks(lamps, Of);
        cells.Sort((a, b) => a.at.y != b.at.y ? a.at.y.CompareTo(b.at.y) : a.at.x.CompareTo(b.at.x));
        Took("cells");
        took = string.Join(", ", said);
    }

    public const int GrainedMost = 3;
    public const float GrainedLeast = 0.05f;

    public static void Grained(List<KitMesh.Skin> skins)
    {
        var wide = skins.Select(Area).ToArray();
        float all = wide.Sum();
        foreach (int i in Enumerable.Range(0, skins.Count).Where(i => wide[i] >= GrainedLeast * all && KitGrain.StuffOf(skins[i].look) != null).OrderByDescending(i => wide[i]).Take(GrainedMost).ToList()) skins[i] = KitGrain.Laid(skins[i]);
    }

    static float Area(KitMesh.Skin k)
    {
        float sum = 0f;
        for (int t = 0; t + 2 < k.triangles.Count; t += 3)
        {
            var a = k.vertices[k.triangles[t]];
            sum += 0.5f * Vector3.Cross(k.vertices[k.triangles[t + 1]] - a, k.vertices[k.triangles[t + 2]] - a).magnitude;
        }
        return sum;
    }

    static IEnumerable<KitMesh.Skin> Rocky(IEnumerable<(Vector3[] at, int[] tris)> rock)
    {
        var by = new Dictionary<Vector2Int, KitMesh.Skin>();
        foreach (var (at, tris) in rock ?? Array.Empty<(Vector3[], int[])>())
            for (int t = 0; t < tris.Length; t += 3)
            {
                var cell = KitMesh.CellAt((at[tris[t]] + at[tris[t + 1]] + at[tris[t + 2]]) / 3f, QuarterPieces.Cell);
                if (!by.TryGetValue(cell, out var s)) by[cell] = s = new KitMesh.Skin("rock", null, cell);
                for (int c = 0; c < 3; c++)
                {
                    s.triangles.Add(s.vertices.Count);
                    s.vertices.Add(at[tris[t + c]]);
                    s.normals.Add(Vector3.up);
                }
            }
        return by.Values;
    }

    static Vector2Int Coarser(Vector2Int fine) => KitMesh.CellAt(new Vector3((fine.x + 0.5f) * QuarterPieces.FineCell, 0f, (fine.y + 0.5f) * QuarterPieces.FineCell), QuarterPieces.Cell);

    static KitMesh.Skin Strawed(GabledThatch t, Vector2Int cell)
    {
        var s = new KitMesh.Skin(Straw, null, cell);
        s.vertices.AddRange(t.vertices);
        s.normals.AddRange(t.normals);
        s.uvs.AddRange(t.uvs);
        s.triangles.AddRange(t.triangles);
        return s;
    }

    static List<Func<KitLevel, KitMesh>> Shared(MadePlace place)
    {
        var plan = place.Plan;
        var ground = place.Ground;
        if (place.kit == null) return new List<Func<KitLevel, KitMesh>> { level => ground.Built(level) ?? new KitMesh() };
        var shares = Enumerable.Range(0, Shares).Select(_ => new SettlementPlan(plan.key)).ToList();
        var rest = new SettlementPlan(plan.key);
        int n = 0;
        foreach (var b in plan.buildings) (b.kit != null ? shares[n++ % Shares] : rest).buildings.Add(b);
        foreach (var p in plan.pieces.Where(p => place.lift == null || !place.lift.Moves(p.recipe.type))) shares[n++ % Shares].pieces.Add(p);
        rest.bounds.AddRange(plan.bounds);
        rest.gates.AddRange(plan.gates);
        rest.boats.AddRange(plan.boats);
        rest.racks.AddRange(plan.racks);
        rest.things.AddRange(plan.things);
        return shares.Select(s => (Func<KitLevel, KitMesh>)(_ => QuarterPieces.Village(s, ground.Height))).Append(_ => QuarterPieces.Village(rest, ground.Height, plan.key)).ToList();
    }

    static bool Whole(Vector3 v) => !float.IsNaN(v.x + v.y + v.z) && !float.IsInfinity(v.x + v.y + v.z);

    static KitMesh.Skin Gathered(string look, TownCell cell, List<KitMesh.Skin> from)
    {
        var s = new KitMesh.Skin(look, null, cell.at);
        s.vertices.Capacity = s.normals.Capacity = from.Sum(f => f.vertices.Count);
        s.triangles.Capacity = from.Sum(f => f.triangles.Count);
        bool painted = from.Exists(f => f.Painted);
        var soft = new List<int>();
        foreach (var f in from)
        {
            int first = s.vertices.Count;
            for (int i = 0; i < f.vertices.Count; i++)
            {
                s.vertices.Add(Whole(f.vertices[i]) ? f.vertices[i] - cell.foot : Vector3.zero);
                if (painted) s.uvs.Add(f.UvOf(i));
            }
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

    static void Welded(TownCell cell, KitMesh.Skin s, ITestGround ground, float tall)
    {
        var by = new Dictionary<(int, int, int), int>();
        var corners = new List<Vector3>();
        var at = new int[s.vertices.Count];
        for (int i = 0; i < at.Length; i++)
        {
            var p = s.vertices[i];
            var key = (TownPacked.Lattice(p.x, Foothold), TownPacked.Lattice(p.y, Foothold), TownPacked.Lattice(p.z, Foothold));
            if (!by.TryGetValue(key, out at[i]))
            {
                by[key] = at[i] = corners.Count;
                corners.Add(new Vector3(key.Item1 * Foothold, key.Item2 * Foothold, key.Item3 * Foothold));
            }
        }
        var seen = new HashSet<(int, int, int)>();
        var triangles = new List<int>();
        for (int t = 0; t + 2 < s.triangles.Count; t += 3)
        {
            int a = at[s.triangles[t]], b = at[s.triangles[t + 1]], c = at[s.triangles[t + 2]];
            if (a == b || b == c || c == a) continue;
            int least = Math.Min(a, Math.Min(b, c));
            if (!seen.Add(least == a ? (a, b, c) : least == b ? (b, c, a) : (c, a, b))) continue;
            if (!float.IsInfinity(tall))
            {
                var middle = (corners[a] + corners[b] + corners[c]) / 3f + cell.foot;
                if (Mathf.Min(corners[a].y, Mathf.Min(corners[b].y, corners[c].y)) + cell.foot.y > ground.Height(middle.x, middle.z) + tall) continue;
            }
            triangles.Add(a);
            triangles.Add(b);
            triangles.Add(c);
        }
        cell.solid = corners.ToArray();
        cell.solidTriangles = triangles.ToArray();
    }

    static readonly Vector3[] Stone = { Vector3.up, Vector3.right, Vector3.forward, Vector3.left, Vector3.back, Vector3.down };
    static readonly int[] StoneFaces = { 0, 2, 1, 0, 3, 2, 0, 4, 3, 0, 1, 4, 5, 1, 2, 5, 2, 3, 5, 3, 4, 5, 4, 1 };

    static void Sparks(TownLamps light, Func<Vector2Int, TownCell> cellOf)
    {
        if (light.brightest == null) return;
        var by = new Dictionary<TownCell, KitMesh.Skin>();
        foreach (var l in light.lamps)
        {
            if (l.kind != CanopyLampKind.Outdoors) continue;
            var cell = cellOf(KitMesh.CellAt(l.at, QuarterPieces.Cell));
            if (!by.TryGetValue(cell, out var s)) cell.Of(TownPart.FarGlows).Add(by[cell] = s = new KitMesh.Skin(light.brightest, null, cell.at));
            int first = s.vertices.Count;
            foreach (var p in Stone)
            {
                s.vertices.Add(l.at + p * SparkRound + Vector3.up * SparkLift - cell.foot);
                s.normals.Add(p);
            }
            foreach (int f in StoneFaces) s.triangles.Add(first + f);
        }
    }
}
