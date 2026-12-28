// A city as its visitors have it (brief 436), put together as the game does: the solid shapes a body meets, where one begins, every spot one can come to on foot, the ladders one may climb, the places that draw one, and what becomes of who goes over an edge (TownInWorld.Edge, TownUpon.Edge, HollowInWorld.Footing).
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public sealed class VisitorsCity
{
    public const string Clouds = "above-the-clouds", Cave = "in-the-cave";
    public const float Apart = 0.5f, CrownFrom = 60f, Wades = 1f, Wide = 10f;

    public string key;
    public Vector3 start;
    public float under;
    public List<Vector3> corners = new(), spots = new(), lures = new();
    public List<ClimbLine> ladders = new();
    public VisitorSkin skin;
    readonly Dictionary<(int, int, int), List<int>> known = new();

    public static VisitorsCity Of(string key, string kept = null)
    {
        string file = kept == null ? null : Path.Combine(kept, key + ".solid");
        var city = file != null && File.Exists(file) ? Read(key, file) : key == Clouds ? AboveTheClouds() : key == Cave ? InTheCave() : Village(key);
        if (file != null && !File.Exists(file)) city.Write(file);
        city.Settled();
        return city;
    }

    void Settled()
    {
        skin = new VisitorSkin(corners, under - 6f);
        corners = null;
        for (int i = 0; i < spots.Count; i++)
        {
            var k = Cell(spots[i]);
            if (!known.TryGetValue(k, out var l)) known[k] = l = new List<int>();
            l.Add(i);
        }
    }

    static (int, int, int) Cell(Vector3 p) => (Mathf.FloorToInt(p.x), Mathf.FloorToInt(p.y), Mathf.FloorToInt(p.z));

    public int SpotNear(Vector3 p, float within, float up)
    {
        var (x, y, z) = Cell(p);
        int best = -1;
        float least = within * within;
        for (int i = -1; i <= 1; i++)
            for (int j = -1; j <= 1; j++)
                for (int k = -1; k <= 1; k++)
                    if (known.TryGetValue((x + i, y + j, z + k), out var l))
                        foreach (int s in l)
                        {
                            var d = spots[s] - p;
                            float off = d.x * d.x + d.z * d.z;
                            if (Mathf.Abs(d.y) <= up && off < least) (best, least) = (s, off);
                        }
        return best;
    }

    public void Beside(Vector3 p, float within, float up, HashSet<int> into)
    {
        var (x, y, z) = Cell(p);
        for (int i = -1; i <= 1; i++)
            for (int j = -1; j <= 1; j++)
                for (int k = -1; k <= 1; k++)
                    if (known.TryGetValue((x + i, y + j, z + k), out var l))
                        foreach (int s in l)
                            if (Mathf.Abs(spots[s].y - p.y) <= up && new Vector2(spots[s].x - p.x, spots[s].z - p.z).sqrMagnitude < within * within) into.Add(s);
    }

    public bool Lost(Vector3 at, out Vector3 back)
    {
        back = start;
        if (key == Cave) return HollowFooting.Sunk(at);
        if (key != Clouds) return at.y < under;
        var up = at - PeakWays.CrownAt;
        if (up.y > -CrownFrom && crown != null && crown.Lost(up))
        {
            back = crownStart;
            return true;
        }
        return at.y < PeakHangingGround.LostUnder;
    }

    MadePlace crown;
    Vector3 crownStart;

    static void Solid(VisitorsCity c, TownKept town, Vector3 off)
    {
        foreach (var cell in town.cells) foreach (int t in cell.solidTriangles) c.corners.Add(cell.solid[t] + cell.foot + off);
    }

    void Spots(TownFeet feet, Vector3 off, Func<TownFeet.Spot, bool> comes)
    {
        foreach (var s in feet.Stood(Apart, under, 400f)) if (s.reached && comes(s)) spots.Add(s.at + off);
    }

    static VisitorsCity AboveTheClouds()
    {
        var c = new VisitorsCity { key = Clouds, under = PeakHangingGround.LostUnder };
        var town = TownKeepTool.Make(PlaceList.Find(PeakHanging.Key).InPlay, () => 0.0, out var walked);
        c.start = town.start.stand;
        Solid(c, town, Vector3.zero);
        c.Spots(walked.feet, Vector3.zero, walked.Mine);
        foreach (var w in PeakWays.All) c.lures.AddRange(w.line);
        foreach (var u in TownSpots.Upon.Where(u => u.on == PeakHanging.Key))
        {
            c.crown = PlaceList.Find(u.key).InPlay;
            var up = TownKeepTool.Make(c.crown, () => 0.0, out var over);
            c.crownStart = up.start.stand + u.off;
            Solid(c, up, u.off);
            c.Spots(over.feet, u.off, over.Mine);
            foreach (var w in CrownSolid.Ways()) c.lures.AddRange(w.line.Select(p => p + PeakWays.CrownAt));
        }
        c.Rock();
        return c;
    }

    static VisitorsCity Village(string key)
    {
        HomeIslandGround.Fill();
        var town = TownKeepTool.Make(PlaceList.Find(key).InPlay, () => 0.0, out var walked);
        var c = new VisitorsCity { key = key, under = town.land.sea - Wades, start = town.start.stand };
        Solid(c, town, Vector3.zero);
        c.Spots(walked.feet, Vector3.zero, walked.Mine);
        c.lures.AddRange(c.spots.Where((_, i) => i % 40 == 0));
        c.Ground(town.land);
        return c;
    }

    void Ground(TownLand land)
    {
        const float step = 0.5f;
        var spot = spots.Append(start).ToArray();
        float x0 = spot.Min(p => p.x) - Wide, z0 = spot.Min(p => p.z) - Wide;
        int across = Mathf.CeilToInt((spot.Max(p => p.x) + Wide - x0) / step), along = Mathf.CeilToInt((spot.Max(p => p.z) + Wide - z0) / step);
        Vector3 At(int i, int j) => new(x0 + i * step, land.Height(x0 + i * step, z0 + j * step), z0 + j * step);
        for (int j = 0; j < along; j++)
            for (int i = 0; i < across; i++)
                corners.AddRange(new[] { At(i, j), At(i, j + 1), At(i + 1, j + 1), At(i, j), At(i + 1, j + 1), At(i + 1, j) });
    }

    void Rock()
    {
        const float step = 4f;
        var spot = TownSpots.Of(PeakHanging.Key).Value;
        var mountain = new PeakMountain();
        int n = Mathf.RoundToInt(spot.Half * 2f / step) + 1;
        var high = new float[n * n];
        LowWork.For(0, n, j =>
        {
            for (int i = 0; i < n; i++) high[j * n + i] = mountain.Height(i * step - spot.rim, j * step - spot.rim) - spot.sea;
        });
        var of = new PeakCliffs(spot, high, n, step, spot.Half);
        var fine = new HashSet<CliffKey>(of.Chunks.At(CliffKey.Feet));
        var keys = of.Chunks.At(CliffKey.Near).Concat(fine).Where(k => k.Lo.y + of.Off.y + k.Size > under - 6f && k.Lo.y + of.Off.y < 160f).ToArray();
        var made = new List<Vector3>[keys.Length];
        LowWork.For(0, keys.Length, k =>
        {
            of.Piece(keys[k], out var met);
            var into = made[k] = new List<Vector3>();
            if (met == null) return;
            var finer = keys[k].level == CliffKey.Near ? Enumerable.Range(0, 8).Select(i => keys[k].Finer(i)).Where(fine.Contains).ToArray() : Array.Empty<CliffKey>();
            for (int t = 0; t < met.tris.Length; t += 3)
            {
                Vector3 a = met.at[met.tris[t]], b = met.at[met.tris[t + 1]], d = met.at[met.tris[t + 2]], m = (a + b + d) / 3f;
                if (finer.Any(f => m.x >= f.Lo.x && m.y >= f.Lo.y && m.z >= f.Lo.z && m.x < f.Lo.x + f.Size && m.y < f.Lo.y + f.Size && m.z < f.Lo.z + f.Size)) continue;
                into.Add(a + of.Off);
                into.Add(b + of.Off);
                into.Add(d + of.Off);
            }
        });
        foreach (var m in made) corners.AddRange(m);
    }

    static VisitorsCity InTheCave()
    {
        var c = new VisitorsCity { key = Cave, under = HollowPlan.Lake - HollowLaying.WadesTo, start = HollowLaying.OnTheLedge };
        var ways = new HollowWays();
        var kept = new HollowMade(() => 0.0).Kept();
        CityOpened.Open(ways, kept.rock);
        var rock = WaysKeepTool.Made(ways).rock;
        foreach (var p in kept.rock)
        {
            var (at, tris) = p.Stood();
            foreach (int t in tris) c.corners.Add(at[t] + p.foot);
        }
        foreach (var p in rock)
        {
            var (at, tris) = p.Stood();
            foreach (int t in tris) c.corners.Add(at[t] + p.foot);
        }
        foreach (var cell in kept.cells) foreach (int t in cell.town.solidTriangles) c.corners.Add(cell.town.solid[t] + cell.town.foot);
        c.ladders = kept.ladders;
        c.Spots(new HollowWalked(kept, rock).feet, Vector3.zero, _ => true);
        foreach (var l in kept.ladders)
        {
            c.lures.Add(l.before);
            c.lures.Add(l.past);
        }
        foreach (var w in HollowPlan.Ways) c.lures.AddRange(w.at);
        foreach (var s in HollowSites.All) c.lures.Add(s.at + s.Into * 1.15f);
        return c;
    }

    void Write(string file)
    {
        using var w = new BinaryWriter(File.Create(file));
        void V(Vector3 v)
        {
            w.Write(v.x);
            w.Write(v.y);
            w.Write(v.z);
        }
        void All(List<Vector3> l)
        {
            w.Write(l.Count);
            foreach (var v in l) V(v);
        }
        V(start);
        V(crownStart);
        w.Write(under);
        All(corners);
        All(spots);
        All(lures);
        w.Write(ladders.Count);
        foreach (var l in ladders)
        {
            foreach (var v in new[] { l.foot, l.head, l.faces, l.before, l.past }) V(v);
            w.Write(l.wide);
        }
    }

    static VisitorsCity Read(string key, string file)
    {
        using var r = new BinaryReader(File.OpenRead(file));
        Vector3 V() => new(r.ReadSingle(), r.ReadSingle(), r.ReadSingle());
        List<Vector3> All() => Enumerable.Range(0, r.ReadInt32()).Select(_ => V()).ToList();
        var c = new VisitorsCity { key = key, start = V(), crownStart = V(), under = r.ReadSingle(), corners = All(), spots = All(), lures = All() };
        for (int n = r.ReadInt32(); n > 0; n--)
        {
            Vector3 foot = V(), head = V(), faces = V(), before = V(), past = V();
            c.ladders.Add(new ClimbLine(foot, head, faces, r.ReadSingle(), before, past));
        }
        if (key == Clouds) c.crown = PlaceList.Find(TownSpots.Upon.First(u => u.on == PeakHanging.Key).key).InPlay;
        return c;
    }
}
