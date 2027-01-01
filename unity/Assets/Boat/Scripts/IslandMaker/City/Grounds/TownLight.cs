using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// A settlement laid light, level by level (docs/building-kit.md, "Thinned"): the whole of it made from its own recipes by the kit's general step (KitThin) at five levels, each first seen from the distance at which what it leaves out is a few dots on a screen of 1440 lines (near, plain, middle, skyline, sea), and one far block of the whole town past that. The ground is cut in cells, coarser for the two far levels, and each thing broader than a cell is a group of its own. A home's rooms are drawn by KitHome's rule only. InSight counts what a player at an eye looking one way is drawn; DrawnIn brings the lines nearer round a place where that would pass the budget; where even the nearest lines would (DrawnInLast), a cell past the plain level's line is drawn at the skyline's level by itself, before the whole wide cell round it is far.
public sealed class TownLight
{
    public const int WiderFrom = 3;
    public const float Cell = 10f, Wider = 40f, NearTo = 8f, PlainTo = 24f, MiddleTo = 55f, SkylineTo = 130f, SeaTo = 500f;
    public const int SightMost = 150000, SeaLevelMost = 20000, FarMost = 5000;

    public static readonly KitThinning Near = new(NearTo * 0.7f, 3f, false, true, 2f, 0.4f);
    public static readonly KitThinning Plain = new(NearTo, 3.5f, false, false, 6f, 0.6f);
    public static readonly KitThinning Middle = new(PlainTo, 3.5f, false, false, 12f, 0.8f);
    public static readonly KitThinning Skyline = new(MiddleTo, 5f, true, false, 16f, 0.9f);
    public static readonly KitThinning Sea = new(SkylineTo, 3f, true, false, 10f, 0.8f);
    public static readonly KitThinning Far = new(SeaTo, 2f, true, false, 5f, 0.8f);
    public static readonly KitThinning[] Drawn = { Near, Plain, Middle, Skyline, Sea };
    public static readonly float[] To = { NearTo, PlainTo, MiddleTo, SkylineTo, SeaTo };

    public sealed class Group
    {
        public Vector3 middle, low, high;
        public float round, edge, foot;
        public Group over;
        public readonly List<KitMesh.Skin>[] levels = { new(), new(), new(), new(), new() };

        public readonly List<KitMesh.Skin> alone = new();

        public List<KitMesh.Skin> Laid(int level) => over != null && level == WiderFrom ? alone : levels[level];

        public bool Whole(Vector3 eye, float drawnIn, float about = 0f) => over != null && over.Far(eye, drawnIn, about) >= 0;

        public int Triangles(int level)
        {
            int n = 0;
            foreach (var k in levels[level]) n += k.Triangles;
            return n;
        }

        public int LevelFrom(Vector3 eye, float drawnIn = 1f, float about = 0f)
        {
            if (over == null) return Closer(eye, drawnIn, about);
            int whole = over.Far(eye, drawnIn, about);
            if (whole >= 0) return whole;
            return Mathf.Min(Closer(eye, drawnIn, about), drawnIn < DrawnInLeast && Off(eye) - about > PlainTo ? WiderFrom : WiderFrom - 1);
        }

        float Off(Vector3 eye)
        {
            float off = Mathf.Max(0f, new Vector2(eye.x - middle.x, eye.z - middle.z).magnitude - edge), up = Mathf.Max(0f, foot - eye.y);
            return Mathf.Sqrt(off * off + up * up);
        }

        int Closer(Vector3 eye, float drawnIn, float about)
        {
            float far = Off(eye) - about;
            for (int i = 0; i + 1 < To.Length; i++)
                if (far <= To[i] * drawnIn) return i;
            return To.Length - 1;
        }

        public int Far(Vector3 eye, float drawnIn, float about = 0f) => Closer(eye, drawnIn, about) is var l && l >= WiderFrom ? l : -1;
    }

    public readonly struct Sight
    {
        public readonly int triangles, around, draws;

        public Sight(int triangles, int around, int draws)
        {
            this.triangles = triangles;
            this.around = around;
            this.draws = draws;
        }
    }

    public readonly List<Group> groups = new(), wider = new();
    public readonly List<KitHome> homes = new();
    public readonly List<KitShapes>[] shapes;
    const int Together = 48;

    public readonly int sightMost;

    public TownLight(SettlementPlan plan, Func<float, float, float> height, int sightMost = SightMost)
    {
        this.sightMost = sightMost;
        var things = KitMesh.Gathered(() => QuarterPieces.Village(plan, height)).gathered;
        var order = new List<int>();
        for (int i = 0; i < things.Count; i++) order.Add(i);
        order.Sort((a, b) => string.CompareOrdinal(things[a].recipe.type, things[b].recipe.type) is var c && c != 0 ? c : a.CompareTo(b));
        var lots = new List<(int from, int to)>();
        for (int i = 0; i < order.Count;)
        {
            int to = i;
            while (to < order.Count && to - i < Together && things[order[to]].recipe.type == things[order[i]].recipe.type) to++;
            lots.Add((i, to));
            i = to;
        }
        int count = Drawn.Length;
        shapes = new List<KitShapes>[count];
        for (int l = 0; l < count; l++) shapes[l] = new List<KitShapes>(new KitShapes[lots.Count]);
        var made = new KitThinned[things.Count, count];
        var thinner = new KitThin[things.Count];
        foreach (var t in things) _ = t.recipe.Leaves;
        if (things.Count > 0) _ = height(things[0].corner.x, things[0].corner.z);
        LowWork.For(0, lots.Count, n =>
        {
            for (int l = 0; l < count; l++) shapes[l][n] = new KitShapes();
            for (int i = lots[n].from; i < lots[n].to; i++)
            {
                var (r, corner, turn, mirrored, _) = things[order[i]];
                float Under(Vector3 p)
                {
                    var w = corner + turn * (mirrored ? new Vector3(r.frontage - p.x, p.y, p.z) : p);
                    return height(w.x, w.z) - corner.y;
                }
                KitThin thin = null;
                for (int l = 0; l + 1 < count; l++)
                {
                    if (thin == null || Drawn[l].plain && !Drawn[l - 1].plain && KitThin.PlainIsAlike(r)) thin = new KitThin(r, Drawn[l].plain, Under);
                    made[order[i], l] = thin.At(Drawn[l], shapes[l][n]);
                }
                thinner[order[i]] = r.afar != null ? new KitThin(r.afar, true) { Afar = true } : thin.Crowned ? new KitThin(r, true, Under) : thin;
            }
        });
        var sea = Fitted(thinner, Drawn[count - 1], SeaLevelMost * sightMost / SightMost, lots, order, shapes[count - 1]);
        for (int i = 0; i < things.Count; i++) made[i, count - 1] = sea[i];
        var far = Fitted(thinner, Far, FarMost * sightMost / SightMost, lots, order, new List<KitShapes>(new KitShapes[lots.Count]));
        for (int i = 0; i < things.Count; i++)
        {
            var (r, corner, turn, mirrored, _) = things[i];
            foreach (var (_, _, _, skins) in far[i].outside)
                foreach (var k in skins.all) Put(In(block, k.look), k, corner, turn, mirrored ? r.frontage : float.NaN);
        }
        var known = new Dictionary<(int, Vector2Int), Group>();
        var over = new Dictionary<Vector2Int, Group>();
        for (int i = 0; i < things.Count; i++)
        {
            var (r, corner, turn, mirrored, part) = things[i];
            float across = mirrored ? r.frontage : float.NaN;
            for (int l = 0; l < count; l++)
            {
                if (l > 1 && (part == QuarterPieces.Furniture || part == QuarterPieces.Yards) || l > 0 && r.nearOnly) continue;
                foreach (var (middle, great, high, skins) in made[i, l].outside)
                {
                    var key = great ? (high ? 2 * i + 2 : 2 * i + 1, default(Vector2Int)) : (0, KitMesh.CellAt(corner + turn * (mirrored ? new Vector3(across - middle.x, middle.y, middle.z) : middle), Cell));
                    var at = corner + turn * (mirrored ? new Vector3(across - middle.x, middle.y, middle.z) : middle);
                    var wide = KitMesh.CellAt(at, Wider);
                    Group parent = null;
                    if (!great && !over.TryGetValue(wide, out parent)) wider.Add(over[wide] = parent = new Group());
                    if (!known.TryGetValue(key, out var g)) groups.Add(known[key] = g = new Group { over = parent });
                    foreach (var k in skins.all)
                    {
                        Put(In((l >= WiderFrom && !great ? parent : g).levels[l], k.look), k, corner, turn, across);
                        if (l == WiderFrom && !great) Put(In(g.alone, k.look), k, corner, turn, across);
                    }
                }
                if (l == 0 || l == count - 1) continue;
                if (made[i, l].shut.Triangles == 0) continue;
                var middleOf = corner + turn * new Vector3(r.frontage * 0.5f, 0f, r.depth * 0.5f);
                if (!over.TryGetValue(KitMesh.CellAt(middleOf, Wider), out var wideOf)) wider.Add(over[KitMesh.CellAt(middleOf, Wider)] = wideOf = new Group());
                var cellOf = (0, KitMesh.CellAt(middleOf, Cell));
                if (!known.TryGetValue(cellOf, out var into)) groups.Add(known[cellOf] = into = new Group { over = wideOf });
                foreach (var k in made[i, l].shut.all)
                {
                    Put(In((l >= WiderFrom ? wideOf : into).levels[l], k.look), k, corner, turn, across);
                    if (l == WiderFrom) Put(In(into.alone, k.look), k, corner, turn, across);
                }
            }
            if (made[i, 0].rooms.Triangles + made[i, 0].shut.Triangles == 0) continue;
            var h = new KitHome(r, corner, turn, mirrored);
            foreach (var k in made[i, 0].rooms.all) Put(In(h.rooms, k.look), k, corner, turn, across);
            foreach (var k in made[i, 0].shut.all) Put(In(h.shut, k.look), k, corner, turn, across);
            homes.Add(h);
        }
        void Sheeted(List<KitMesh.Skin> skins, bool near)
        {
            for (int k = 0; k < skins.Count; k++)
            {
                skins[k] = skins[k].Painted ? KitSheet.Cut(skins[k]) : near ? KitGrain.Laid(skins[k]) : KitGrain.AsPlain(skins[k]);
                string look = KitMesh.Outdoors(skins[k].look);
                looks[look] = looks.GetValueOrDefault(look) + skins[k].Triangles;
            }
        }
        foreach (var g in groups.Concat(wider))
        {
            for (int l = 0; l < count; l++) Sheeted(g.levels[l], l < WiderFrom);
            Sheeted(g.alone, false);
        }
        foreach (var h in homes)
        {
            Sheeted(h.rooms, true);
            Sheeted(h.shut, true);
        }
        Sheeted(block, false);
        foreach (var g in wider) Bound(g, Wider);
        foreach (var g in groups)
        {
            Bound(g, Cell);
            lo = Vector3.Min(lo, g.low);
            hi = Vector3.Max(hi, g.high);
        }
    }

    public void LetMakingGo()
    {
        for (int l = 0; l < shapes.Length; l++) shapes[l] = new List<KitShapes>();
        var all = groups.Concat(wider).SelectMany(g => g.levels.Append(g.alone)).Concat(homes.SelectMany(h => new[] { h.rooms, h.shut })).Append(block);
        foreach (var k in all.SelectMany(skins => skins)) k.TrimExcess();
    }

    readonly Dictionary<string, float> looks = new();
    KitSheet sheet;

    public KitSheet Sheet => sheet ??= new KitSheet(looks.Keys, l => looks[l]);

    public readonly List<KitMesh.Skin> block = new();
    public Vector3 lo = new(float.MaxValue, float.MaxValue, float.MaxValue), hi = new(float.MinValue, float.MinValue, float.MinValue);

    public int BlockTriangles
    {
        get
        {
            int n = 0;
            foreach (var k in block) n += k.Triangles;
            return n;
        }
    }

    public bool AsBlock(Vector3 eye) => new Vector2(Mathf.Max(0f, Mathf.Max(lo.x - eye.x, eye.x - hi.x)), Mathf.Max(0f, Mathf.Max(lo.z - eye.z, eye.z - hi.z))).magnitude > SeaTo;

    const float Loosened = 1.15f;

    static KitThinned[] Fitted(KitThin[] thinner, KitThinning by, int most, List<(int from, int to)> lots, List<int> order, List<KitShapes> shapes)
    {
        var made = new KitThinned[thinner.Length];
        var asGiven = by.Looser(1f);
        for (int tries = 0; tries < 24; tries++, by = by.Looser(Loosened))
        {
            var now = by;
            LowWork.For(0, lots.Count, n =>
            {
                shapes[n] = new KitShapes();
                for (int i = lots[n].from; i < lots[n].to; i++) made[order[i]] = thinner[order[i]].At(thinner[order[i]].Afar ? asGiven : now, shapes[n]);
            });
            int count = 0;
            foreach (var m in made) count += m.Outside;
            if (count <= most) break;
        }
        return made;
    }

    static KitMesh.Skin In(List<KitMesh.Skin> all, string look)
    {
        foreach (var k in all)
            if (k.look == look) return k;
        all.Add(new KitMesh.Skin(look));
        return all[^1];
    }

    static void Put(KitMesh.Skin into, KitMesh.Skin k, Vector3 corner, Quaternion turn, float mirrorFrontage)
    {
        bool mirrored = !float.IsNaN(mirrorFrontage);
        into.Lay(k, v => corner + turn * (mirrored ? new Vector3(mirrorFrontage - v.x, v.y, v.z) : v), n => turn * (mirrored ? new Vector3(-n.x, n.y, n.z) : n), mirrored);
    }

    static void Bound(Group g, float cell)
    {
        var lo = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
        var hi = -lo;
        foreach (var level in g.levels)
            foreach (var k in level)
                foreach (var v in k.vertices)
                {
                    lo = Vector3.Min(lo, v);
                    hi = Vector3.Max(hi, v);
                }
        g.middle = (lo + hi) * 0.5f;
        g.round = (hi - lo).magnitude * 0.5f;
        g.foot = lo.y;
        (g.low, g.high) = (lo, hi);
        g.edge = Mathf.Max(0f, new Vector2(hi.x - lo.x, hi.z - lo.z).magnitude * 0.5f - cell * 0.7f);
    }

    public KitMesh Seen(Vector3 eye)
    {
        var all = new KitMesh();
        void Take(KitMesh.Skin k) => all.Of(k.look).Lay(k);
        if (AsBlock(eye))
        {
            foreach (var k in block) Take(k);
            return all;
        }
        float drawnIn = DrawnIn(eye);
        foreach (var g in groups)
        {
            if (g.Whole(eye, drawnIn)) continue;
            foreach (var k in g.Laid(g.LevelFrom(eye, drawnIn))) Take(k);
        }
        foreach (var g in wider)
            if (g.Far(eye, drawnIn) is var level && level >= 0)
                foreach (var k in g.levels[level]) Take(k);
        foreach (var h in homes)
            foreach (var k in h.Drawn(eye, drawnIn) ? h.rooms : h.shut) Take(k);
        return all;
    }

    public const float Wide = 16f / 9f;

    public const float Place = 4f, DrawnInLeast = 0.1f, DrawnInLast = 0.05f, DrawnInStep = 0.1f, EyeHigh = 1.7f;
    const int Ways = 16;
    readonly Dictionary<Vector3Place, float> drawnIn = new();

    readonly struct Vector3Place : IEquatable<Vector3Place>
    {
        readonly int x, y, z;

        public Vector3Place(Vector3 at)
        {
            x = Mathf.FloorToInt(at.x / Place);
            y = Mathf.FloorToInt(at.y / Place);
            z = Mathf.FloorToInt(at.z / Place);
        }

        public Vector3 Middle => new Vector3(x + 0.5f, y + 0.5f, z + 0.5f) * Place;

        public bool Equals(Vector3Place o) => x == o.x && y == o.y && z == o.z;

        public override int GetHashCode() => unchecked((x * 73856093) ^ (y * 19349663) ^ (z * 83492791));
    }

    public float DrawnIn(Vector3 eye)
    {
        var place = new Vector3Place(eye);
        if (drawnIn.TryGetValue(place, out float known)) return known;
        for (int step = 0; 1f - step * DrawnInStep > DrawnInLeast - 0.01f; step++)
        {
            float by = Mathf.Max(DrawnInLeast, 1f - step * DrawnInStep);
            int most = 0;
            for (int w = 0; w < Ways; w++) most = Mathf.Max(most, InSight(place.Middle, Quaternion.Euler(0f, 360f * w / Ways, 0f) * Vector3.forward, by, Place * 0.87f).triangles);
            if (most <= sightMost * Slack) return drawnIn[place] = by;
        }
        return drawnIn[place] = DrawnInLast;
    }

    const float Slack = 0.96f;

    static bool InView(Vector3 middle, float round, Vector3 eye, Vector3 way)
    {
        var side = Vector3.Cross(Vector3.up, way).normalized;
        var up = Vector3.Cross(way, side);
        float high = Mathf.Tan(KitThinning.Fov * 0.5f * Mathf.Deg2Rad), wide = high * Wide;
        var to = middle - eye;
        float z = Vector3.Dot(to, way), x = Mathf.Abs(Vector3.Dot(to, side)), y = Mathf.Abs(Vector3.Dot(to, up));
        if (z < -round) return false;
        return x - z * wide <= round * Mathf.Sqrt(1f + wide * wide) && y - z * high <= round * Mathf.Sqrt(1f + high * high);
    }

    public Sight InSight(Vector3 eye, Vector3 way) => InSight(eye, way, DrawnIn(eye));

    public Sight InSight(Vector3 eye, Vector3 way, float drawnIn, float about = 0f)
    {
        way = way.normalized;
        int seen = 0, around = 0, draws = 0;
        if (AsBlock(eye)) return InView((lo + hi) * 0.5f, (hi - lo).magnitude * 0.5f, eye, way) ? new Sight(BlockTriangles, BlockTriangles, 1) : new Sight(0, BlockTriangles, 0);
        void Count(Group g, int level)
        {
            int n = 0;
            foreach (var k in g.Laid(level)) n += k.Triangles;
            if (n == 0) return;
            around += n;
            if (!InView(g.middle, g.round + about, eye, way)) return;
            seen += n;
            draws += KitPaintings.Draws(g.Laid(level), level == 0);
        }
        foreach (var g in groups)
            if (!g.Whole(eye, drawnIn, about)) Count(g, g.LevelFrom(eye, drawnIn, about));
        foreach (var g in wider)
            if (g.Far(eye, drawnIn, about) is var level && level >= 0) Count(g, level);
        foreach (var h in homes)
        {
            bool open = h.Drawn(eye, drawnIn, about);
            int n = h.Triangles(open);
            if (!open && (h.Middle - eye).magnitude > NearTo + Cell) continue;
            around += n;
            if (!h.Within(eye) && !InView(h.Middle, h.Round + about, eye, way)) continue;
            seen += n;
            draws += KitPaintings.Draws(open ? h.rooms : h.shut, open);
        }
        return new Sight(seen, around, draws);
    }
}
