using System;
using System.Collections.Generic;
using UnityEngine;

// A great city's squares lived in (#1790, -squares-lived-in, off): each square's site read from the plan (CitySquareSites), laid by the one rule (SquareLaying) and made of the city's own pieces (KitCity.squares); each square's things one mesh for its whole form and one for its plain, its houses another two with a block for far off, its water one mesh of still and one of falling water, the boxes a body meets, and what others are told (SquaresKnown). Its houses count among the city's buildings for whatever is laid after them. Plain sums, on the laying's worker.
public sealed class SquaresLaid
{
    public const string Flag = "-squares-lived-in";
    public const float WholeTo = 60f, ThingsTo = 240f, Over = 0.015f, HeadHigh = 1.6f, SteppedOver = 0.3f, NearAHouse = 0.3f;

    public readonly struct Placed
    {
        public readonly SquareThing thing;
        public readonly SquarePiece piece;
        public readonly Vector3 corner;
        public readonly Quaternion turn;

        public Placed(SquareThing thing, SquarePiece piece, Vector3 corner, Quaternion turn)
        {
            this.thing = thing;
            this.piece = piece;
            this.corner = corner;
            this.turn = turn;
        }

        public Vector3 On(Vector3 p) => corner + turn * p;

        public Vector2 Flat(Vector3 p)
        {
            var q = On(p);
            return new Vector2(q.x, q.z);
        }
    }

    public sealed class Square
    {
        public SquareLaid laid;
        public float y;
        public readonly List<Placed> placed = new();
        public KitMesh things, thingsPlain, houses, housesPlain, housesBlock;
        public SquareWater water = new();

        public Vector3 Middle => new(laid.site.at.x, y, laid.site.at.y);
        public float Whole => Mathf.Max(WholeTo, laid.site.radius + 35f);
    }

    public readonly List<Square> squares = new();
    public readonly SquaresKnown known = new();
    public readonly List<(Vector3 centre, Vector3 size, Quaternion turn)> solid = new();

    public static bool Made(CityPlan plan) => KitBuildings.City(CityThemes.KitOf(plan.theme)?.id)?.squares != null;

    public static SquaresLaid Lay(CityPlan plan, CityBlocks blocks, Func<Vector2, float> ground)
    {
        string city = CityThemes.KitOf(plan.theme)?.id;
        var l = new SquaresLaid { dressed = city != null && CommandLine.Has(KitBuildings.FlagOf(city)) ? city : null };
        var kit = KitBuildings.City(city)?.squares;
        if (kit == null) return l;
        var stands = new List<(Vector2 mid, Vector2 front, float wide, float deep)>(blocks.made);
        stands.AddRange(blocks.kept);
        foreach (var site in CitySquareSites.Of(plan, ground, stands, blocks.Doors(), kit)) l.squares.Add(l.Laid(site, kit.make, ground));
        foreach (var q in l.squares)
            foreach (var p in q.placed)
                if (House(p.thing.kind)) blocks.made.Add((p.thing.on.mid, p.thing.on.front, p.thing.on.wide, p.thing.on.deep));
        return l;
    }

    const float PaintedLeast = 0.002f;
    const int PaintedMost = 20;
    string dressed;

    Square Laid(SquareSite site, SquareMaker make, Func<Vector2, float> ground)
    {
        var q = new Square { laid = SquareLaying.Lay(site), y = ground(site.at) };
        site.level = null;
        known.squares.Add(q.laid);
        foreach (var t in q.laid.things) Stand(q, t, make, ground);
        if (q.laid.pipe is { } pipe) Pipe(q, pipe.from, pipe.to, make, ground);
        q.things = Painted(Gathered(q, false, KitMesh.Made()));
        q.houses = Painted(Gathered(q, true, KitMesh.Made()));
        q.thingsPlain = Gathered(q, false, Plain());
        q.housesPlain = Gathered(q, true, Plain());
        q.housesBlock = new KitMesh();
        foreach (var p in q.placed)
        {
            if (House(p.thing.kind)) q.housesBlock.AddBlock(p.piece.recipe, p.corner, p.turn);
            foreach (var pool in p.piece.pools) q.water.Still(pool, p.corner, p.turn);
            foreach (var fall in p.piece.falls) q.water.Falls(fall, p.corner, p.turn);
            foreach (var (lo, hi) in p.piece.solid)
            {
                solid.Add((p.On((lo + hi) * 0.5f), hi - lo, p.turn));
                if (lo.y > HeadHigh || hi.y < SteppedOver || p.thing.kind == SquareKind.WallBench || p.thing.kind == SquareKind.TreeBench || p.thing.kind == SquareKind.Table && hi.y < 0.6f) continue;
                known.inTheWay.Add((p.thing.kind, new SquareOblong(p.Flat((lo + hi) * 0.5f), p.thing.on.front, hi.x - lo.x, hi.z - lo.z)));
            }
        }
        return q;
    }

    KitMesh Painted(KitMesh mesh)
    {
        if (dressed != null) GrainWidest.Laid(mesh.skins, PaintedLeast, PaintedMost);
        return mesh;
    }

    static KitMesh Plain() => new() { plain = true, plainBones = true, leavesWithin = true, leavesApart = true };

    public static bool House(string kind) => kind == SquareKind.Row || kind == SquareKind.Arch || kind == SquareKind.Hall;

    static KitMesh Gathered(Square q, bool houses, KitMesh into)
    {
        foreach (var p in q.placed)
            if (House(p.thing.kind) == houses) into.Add(p.piece.recipe, p.corner, p.turn);
        return into;
    }

    void Stand(Square q, in SquareThing t, SquareMaker make, Func<Vector2, float> ground)
    {
        var piece = make(t);
        if (piece == null) return;
        if (dressed != null) piece = piece.As((KitBuildings.City(dressed).squares.dress ?? KitBuildings.Dressed)(piece.recipe, q.laid.site.seed, t.seed));
        var front = t.on.front;
        var turn = Quaternion.LookRotation(new Vector3(-front.x, 0f, -front.y), Vector3.up);
        var foot = new Vector3(t.on.mid.x, ground(t.on.mid) + Over, t.on.mid.y);
        q.placed.Add(new Placed(t, piece, foot - turn * new Vector3(piece.recipe.frontage * 0.5f, 0f, piece.recipe.depth * 0.5f), turn));
    }

    void Pipe(Square q, Vector2 from, Vector2 to, SquareMaker make, Func<Vector2, float> ground)
    {
        var way = (to - from).normalized;
        float start = SquareSizes.Of(q.laid.things.Find(t => t.kind == SquareKind.Fountain || t.kind == SquareKind.WallFountain).kind).y * 0.5f;
        var taken = new List<SquareOblong>();
        foreach (var t in q.laid.things)
            if (t.kind != SquareKind.Fountain && t.kind != SquareKind.WallFountain) taken.Add(t.on);
        taken.AddRange(q.laid.site.stands);
        float length = (to - from).magnitude, each = 1.6f;
        for (float at = start; at + each <= length; at += each)
        {
            var on = new SquareOblong(from + way * (at + each * 0.5f), way, 0.42f, each);
            if (taken.Exists(o => o.Meets(on, 0f)) || q.laid.site.stones.Exists(s => on.Off(s.at) < s.round)) continue;
            Stand(q, new SquareThing(SquareKind.Pipe, on, q.laid.things.Count), make, ground);
        }
    }

    public bool InAHouse(Vector2 at) => squares.Exists(q => q.placed.Exists(p => House(p.thing.kind) && p.thing.kind != SquareKind.Hall && p.thing.on.Off(at) < NearAHouse));

    public int Uncovers(CityPaving paving)
    {
        if (!paving.skins.TryGetValue(CityPaving.Surface.Bare, out var bare)) return 0;
        var housed = squares.FindAll(q => q.laid.Count(SquareKind.Row) > 0);
        var kept = new List<int>();
        for (int t = 0; t < bare.triangles.Count; t += 3)
        {
            var mid = (bare.vertices[bare.triangles[t]] + bare.vertices[bare.triangles[t + 1]] + bare.vertices[bare.triangles[t + 2]]) / 3f;
            if (!housed.Exists(q => (new Vector2(mid.x, mid.z) - q.laid.site.at).magnitude is var off && off > q.laid.site.radius - 1f && off < q.laid.site.radius + CitySquareSites.Near)) kept.AddRange(bare.triangles.GetRange(t, 3));
        }
        int gone = (bare.triangles.Count - kept.Count) / 3;
        bare.triangles.Clear();
        bare.triangles.AddRange(kept);
        return gone;
    }

    public string Said()
    {
        var counts = new SortedDictionary<string, int>(StringComparer.Ordinal);
        int whole = 0, plain = 0;
        foreach (var q in squares)
        {
            foreach (var p in q.placed) counts[p.thing.kind] = counts.TryGetValue(p.thing.kind, out int n) ? n + 1 : 1;
            whole += q.things.Triangles + q.houses.Triangles;
            plain += q.thingsPlain.Triangles + q.housesPlain.Triangles;
        }
        var parts = new List<string>();
        foreach (var kv in counts) parts.Add(kv.Value + " " + kv.Key);
        return squares.Count + " squares lived in: " + string.Join(", ", parts) + "; " + whole + " triangles whole, " + plain + " plain, " + solid.Count + " boxes";
    }
}
