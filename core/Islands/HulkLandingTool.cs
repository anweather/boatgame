using System;
using System.Linq;
using UnityEngine;

// The hulk landing's plan drawn from above with no Unity and checked in words: `hulk-landing <plan png>` lays the water by its depth, the island, every street, row and lane by its kind, every hull to her own outline with her door, the High Planks and the boats, and prints the hulls, the ways and what lies where it should not; `hulk-landing rooms` prints what each hull's rooms could not hold and every kind's triangles out of doors, within and plain.
[PlaceTool("hulk-landing")]
public static class HulkLandingTool
{
    const float FromX = 232f, FromZ = 168f, Wide = 150f, Deep = 214f, Step = 0.125f;

    static Color WayColour(HulkWayKind k) => k switch
    {
        HulkWayKind.Quay => new Color(0.86f, 0.74f, 0.5f),
        HulkWayKind.Street => new Color(0.99f, 0.95f, 0.84f),
        HulkWayKind.Ring => new Color(0.95f, 0.8f, 0.72f),
        HulkWayKind.Row => new Color(0.87f, 0.84f, 0.76f),
        HulkWayKind.Squeeze => new Color(0.95f, 0.55f, 0.3f),
        HulkWayKind.Low => new Color(0.62f, 0.72f, 0.6f),
        HulkWayKind.Fire => new Color(0.9f, 0.4f, 0.3f),
        HulkWayKind.Bridge or HulkWayKind.Deck => new Color(0.95f, 0.85f, 0.2f),
        HulkWayKind.Gangway => new Color(1f, 0.6f, 0.1f),
        _ => new Color(0.75f, 0.72f, 0.66f),
    };

    static Color KindColour(string kit) => kit switch
    {
        HulkLandingKit.HighStern => new Color(0.38f, 0.26f, 0.34f),
        HulkLandingKit.HalfSunk => new Color(0.36f, 0.42f, 0.36f),
        HulkLandingKit.Loft => new Color(0.34f, 0.36f, 0.5f),
        HulkLandingKit.CutHull => new Color(0.55f, 0.28f, 0.16f),
        HulkLandingKit.Flagship => new Color(0.6f, 0.12f, 0.1f),
        _ => new Color(0.33f, 0.25f, 0.19f),
    };

    public static int Run(string[] args)
    {
        var p = HulkLanding.Plan;
        if (args.Length > 1 && args[1] == "rooms") return Rooms(p);
        foreach (var b in p.buildings) Console.WriteLine($"{b.household.name}: {b.kit}, {b.wide:0.0} by {b.deep:0.0} m at {b.at.x:0.0},{b.at.y:0.0}, floor {b.floor:0.00}, water {-HulkLandingGround.HeightAt(b.at.x, b.at.y):0.0} m deep");
        foreach (var w in p.ways.Where(w => w.kind != HulkWayKind.Door)) Console.WriteLine($"{w.name}: {w.kind}, {w.half * 2f:0.0} m wide, {HulkLanding.LengthOf(w.line):0} m, {w.up[0]:0.0} to {w.up[^1]:0.0} m up");
        Console.WriteLine($"{p.buildings.Count} buildings, {p.spans.Count} deck planks, {p.boats.Count} boats");
        foreach (var f in HulkLanding.Faults(p)) Console.WriteLine("FAULT " + f);
        if (args.Length > 1) Draw(p, args[1]);
        return 0;
    }

    static int Rooms(HulkLandingPlan p)
    {
        (int whole, int within, int plain) Count(KitRecipe r)
        {
            var whole = new KitMesh();
            var plain = new KitMesh { plain = true, leavesWithin = true };
            whole.Add(r, Vector3.zero, Quaternion.identity);
            plain.Add(r, Vector3.zero, Quaternion.identity);
            var (out_, in_, _) = whole.Counted();
            return (out_, in_, plain.Triangles);
        }
        int outside = 0, inside = 0, far = 0;
        var made = p.buildings.AsParallel().AsOrdered().Select(b => (b, r: HulkLandingKit.Make(b))).Select(m => (m.b, m.r, n: Count(m.r))).ToList();
        foreach (var (b, r, n) in made)
        {
            Console.WriteLine($"{b.household.name}: {n.whole} outside, {n.within} within, {n.plain} plain; door {r.doors[0].at.x:0.0},{r.doors[0].at.z:0.0}, rooms {string.Join(" ", r.storeys.Select(l => $"[{l.lo.x:0.0}..{l.hi.x:0.0}, {l.lo.y:0.0}..{l.hi.y:0.0}, {l.lo.z:0.0}..{l.hi.z:0.0}]"))}; {string.Join("; ", r.storeys.Select(l => $"{l.stands.Count} places, {l.small.Count + (l.lamp == null ? 0 : 1)} lamps, {l.windows.Count} windows"))}");
            foreach (var w in r.storeys.SelectMany(l => l.wanting)) Console.WriteLine("  WANTING " + w);
            (outside, inside, far) = (outside + n.whole, inside + n.within, far + n.plain);
        }
        Console.WriteLine($"the hulls: {outside} outside, {inside} within, {far} plain");
        (int whole, int within, int plain) all = (outside, inside, far);
        foreach (var kind in TestGroundVillages.Plan(HulkLanding.Key).pieces.GroupBy(q => q.recipe.type.StartsWith("a raft") ? "a street's raft" : q.recipe.type))
        {
            var n = kind.AsParallel().Select(q => Count(q.recipe)).ToList();
            Console.WriteLine($"{kind.Key}: {n.Count}, {n.Sum(c => c.whole)} whole, {n.Sum(c => c.plain)} plain");
            all = (all.whole + n.Sum(c => c.whole), all.within + n.Sum(c => c.within), all.plain + n.Sum(c => c.plain));
        }
        Console.WriteLine($"the quarter: {all.whole} whole out of doors, {all.within} within, {all.plain} plain");
        return 0;
    }

    static void Draw(HulkLandingPlan p, string file)
    {
        int w = (int)(Wide / Step), h = (int)(Deep / Step);
        var pic = new Picture(w, h);
        var c = new Color[w * h];
        for (int j = 0; j < h; j++)
            for (int i = 0; i < w; i++)
            {
                float y = HulkLandingGround.HeightAt(FromX + i * Step, FromZ + j * Step);
                c[j * w + i] = y > 0f ? new Color(0.76f, 0.7f, 0.56f) : Color.Lerp(new Color(0.52f, 0.66f, 0.64f), new Color(0.2f, 0.34f, 0.42f), -y / 6.5f);
            }
        void Paint(Func<Vector2, bool> on, Color to, Vector2 at, float reach)
        {
            for (int j = Mathf.Max(0, (int)((at.y - reach - FromZ) / Step)); j <= Mathf.Min(h - 1, (int)((at.y + reach - FromZ) / Step)); j++)
                for (int i = Mathf.Max(0, (int)((at.x - reach - FromX) / Step)); i <= Mathf.Min(w - 1, (int)((at.x + reach - FromX) / Step)); i++)
                    if (on(new Vector2(FromX + i * Step, FromZ + j * Step))) c[j * w + i] = to;
        }
        void Line(Vector2[] line, float half, Color to)
        {
            for (int k = 1; k < line.Length; k++)
            {
                var piece = new[] { line[k - 1], line[k] };
                Paint(q => SettlementSums.Nearest(piece, q, out _) < half, to, (piece[0] + piece[1]) * 0.5f, Vector2.Distance(piece[0], piece[1]) * 0.5f + half);
            }
        }
        foreach (var o in p.ways.Where(o => !o.High && o.kind != HulkWayKind.Gangway)) Line(o.line, o.half, WayColour(o.kind));
        foreach (var b in p.buildings)
        {
            var form = HulkLandingKit.FormOf(b);
            Paint(q =>
            {
                var d = q - b.at;
                float x = Vector2.Dot(d, b.Across) * (b.mirrored ? -1f : 1f) + b.wide * 0.5f, z = b.deep * 0.5f - Vector2.Dot(d, b.front);
                var local = new Vector3(x, 0f, z) - new Vector3(form.stem.x, 0f, form.stem.z);
                float s = -Vector3.Dot(local, form.fore), across = Vector3.Dot(local, form.abeam);
                return s >= 0f && s <= form.length && Mathf.Abs(across) < form.Wide(s, form.side * 0.8f);
            }, KindColour(b.kit), b.at, 27f);
            var door = HulkLanding.DoorOf(b);
            Paint(q => Vector2.Distance(q, door) < 0.55f, Color.white, door, 1f);
        }
        foreach (var o in p.ways.Where(o => o.High || o.kind == HulkWayKind.Gangway)) Line(o.line, o.kind == HulkWayKind.Deck ? 0.25f : o.half, WayColour(o.kind));
        foreach (var (at, _, _) in p.boats) Paint(q => Vector2.Distance(q, at) < 0.9f, new Color(0.9f, 0.9f, 0.85f), at, 1f);
        for (int j = 0; j < h; j++)
            for (int i = 0; i < w; i++) pic.Set(i, h - 1 - j, c[j * w + i].r, c[j * w + i].g, c[j * w + i].b);
        pic.Save(file);
        Console.WriteLine(file);
    }
}
