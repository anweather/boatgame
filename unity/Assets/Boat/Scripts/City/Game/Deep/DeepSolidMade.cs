using System.Linq;
using UnityEngine;

// What a body meets in the city under the sea (DeepSolid) taken from the place as it is made, and written and read again in the kept file (DeepKept, brief 361).
public static class DeepSolidMade
{
    static sbyte Said(float d, float by) => (sbyte)Mathf.Clamp(Mathf.RoundToInt(d * by), -127, 127);

    public static DeepSolid Of(DeepMade made)
    {
        if (made.toAir == null) made.Water();
        var f = made.field;
        var s = new DeepSolid
        {
            lo = DeepRock.Lo, nx = f.nx, ny = f.ny, nz = f.nz, cell = DeepField.Cell, fine = DeepField.Fine, rock = new sbyte[f.rock.Length], airLo = DeepRock.Lo, airCell = DeepMade.Big, ax = made.airs.x, ay = made.airs.y, az = made.airs.z,
            far = made.toAir, pace = DeepCurrents.Pace, wide = DeepCurrents.Wide, lines = f.town.currents.lines.Select(l => l.at).ToArray(),
            edge = Enumerable.Range(0, Mathf.RoundToInt(DeepRock.Hi.x - DeepRock.Lo.x) + 1).Select(i => DeepRock.Edge(DeepRock.Lo.x + i)).ToArray(),
            bells = new[] { true, false }.Select(u => new DeepAir { at = DeepRock.BellAt(u), wide = DeepRock.BellWide(u), high = 3.4f, sits = DeepSolid.OnTheBench }).Concat(f.town.hung.Select(b => new DeepAir { at = b.at, wide = b.wide, high = 1.6f, sits = DeepSolid.OnTheBench })).ToArray(),
        };
        for (int i = 0; i < s.rock.Length; i++) s.rock[i] = Said(f.rock[i], DeepSolid.RockSaid);
        s.homes = f.homes.Select(House).ToArray();
        return s;
    }

    static DeepSolid.House House(DeepField.Kept k)
    {
        var o = k.home;
        var holes = o.away ? new DeepHome.Hole[0] : o.holes.Where(h => h.wide > 0.5f).ToArray();
        var h = new DeepSolid.House
        {
            kind = o.kind, away = o.away, at = o.at, yaw = o.yaw, lo = k.lo, low = o.lo, high = o.hi, nx = k.nx, ny = k.ny, nz = k.nz, d = k.d.Select(d => Said(d, DeepSolid.HomeSaid)).ToArray(),
            rooms = o.rooms.Select(o.World).ToArray(), doors = holes.Select(d => o.World(d.at)).ToArray(), ways = holes.Select(d => o.Turned(d.way)).ToArray(),
        };
        h.Settled();
        return h;
    }

    public static void WriteHead(TownPacked w, DeepSolid s)
    {
        TownWords.V(w, s.lo);
        TownWords.V(w, s.airLo);
        foreach (int n in new[] { s.nx, s.ny, s.nz, s.ax, s.ay, s.az }) w.Say(n);
        foreach (float v in new[] { s.cell, s.fine, s.airCell, s.pace, s.wide }) w.Say(v);
        w.Say(s.edge.Length);
        foreach (float e in s.edge) w.Say(e);
        w.Say(s.bells.Length);
        foreach (var b in s.bells)
        {
            TownWords.V(w, b.at);
            foreach (float v in new[] { b.wide, b.high, b.sits }) w.Say(v);
        }
        w.Say(s.lines.Length);
        foreach (var l in s.lines) Places(w, l);
    }

    static void Places(TownPacked w, Vector3[] all)
    {
        w.Say(all.Length);
        foreach (var p in all) TownWords.V(w, p);
    }

    static Vector3[] Places(TownPacked.Read r)
    {
        var all = new Vector3[r.Int()];
        for (int i = 0; i < all.Length; i++) all[i] = r.V();
        return all;
    }

    public static DeepSolid ReadHead(TownPacked.Read r)
    {
        var s = new DeepSolid { lo = r.V(), airLo = r.V(), nx = r.Int(), ny = r.Int(), nz = r.Int(), ax = r.Int(), ay = r.Int(), az = r.Int(), cell = r.Float(), fine = r.Float(), airCell = r.Float(), pace = r.Float(), wide = r.Float() };
        s.rock = new sbyte[s.nx * s.ny * s.nz];
        s.edge = new float[r.Int()];
        for (int i = 0; i < s.edge.Length; i++) s.edge[i] = r.Float();
        s.bells = new DeepAir[r.Int()];
        for (int i = 0; i < s.bells.Length; i++) s.bells[i] = new DeepAir { at = r.V(), wide = r.Float(), high = r.Float(), sits = r.Float() };
        s.lines = new Vector3[r.Int()][];
        for (int i = 0; i < s.lines.Length; i++) s.lines[i] = Places(r);
        return s;
    }

    public static void WriteHomes(TownPacked w, DeepSolid s)
    {
        w.Say(s.homes.Length);
        foreach (var h in s.homes)
        {
            foreach (int v in new[] { (int)h.kind, h.away ? 1 : 0, h.nx, h.ny, h.nz }) w.Say(v);
            w.Say(h.yaw);
            Places(w, new[] { h.at, h.lo, h.low, h.high });
            Places(w, h.rooms);
            Places(w, h.doors);
            Places(w, h.ways);
            w.Grid(h.d.Select(d => (int)d).ToArray(), h.nx);
        }
    }

    public static void ReadHomes(TownPacked.Read r, DeepSolid s)
    {
        var homes = new DeepSolid.House[r.Int()];
        for (int i = 0; i < homes.Length; i++)
        {
            var h = homes[i] = new DeepSolid.House { kind = (DeepKind)r.Int(), away = r.Int() == 1, nx = r.Int(), ny = r.Int(), nz = r.Int(), yaw = r.Float() };
            var at = Places(r);
            (h.at, h.lo, h.low, h.high) = (at[0], at[1], at[2], at[3]);
            h.rooms = Places(r);
            h.doors = Places(r);
            h.ways = Places(r);
            h.d = r.Grid(h.nx, h.ny * h.nz).Select(d => (sbyte)d).ToArray();
            h.Settled();
        }
        s.homes = homes;
    }
}
