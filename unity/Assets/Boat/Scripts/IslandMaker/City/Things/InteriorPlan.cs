using UnityEngine;
using static InteriorFit;
using static InteriorFurniture;
using static InteriorLivedIn;

// The interior plan (C147, furniture-brief.md part 2): a village cottage's one or two rooms laid out as its household uses them. Given the cottage's footprint, walls, door, windows and chimney end (InteriorCottage), it parts the rooms, sets the furniture (InteriorFurniture), then what shows that people live there (InteriorLivedIn), each thing only where it fits and the ways between door, hearth, bed and table stay open (InteriorFit), and hands back the layout in the cottage's own frame.
public static class InteriorPlan
{
    public const float OuterRoomFrom = 7.5f, HearthRoomLeast = 3.4f, ChamberLeast = 2.1f, TwoRoomsFrom = 5f;
    public const float DoorHigh = 1.8f;

    public static InteriorLayout Lay(InteriorCottage c)
    {
        InteriorWork best = null;
        foreach (bool split in new[] { true, false })
            for (int beds = MostBeds(c); beds >= 1; beds--)
            {
                var w = new InteriorWork { c = c, lay = new InteriorLayout { cottage = c } };
                w.L = c.InsideWide;
                w.D = c.InsideDeep;
                Frame(w);
                if (split) Parted(w);
                else { w.two = false; w.P = w.L; }
                w.lay.household = CottageHousehold.Of(c.trade, c.standing, w.L * w.D, beds, c.seed);
                Furnish(w);
                if (best == null || w.lay.missing.Count < best.lay.missing.Count) best = w;
                if (best.lay.missing.Count == 0) goto laid;
            }
        laid:
        Handed(best);
        return best.lay;
    }

    static int MostBeds(InteriorCottage c)
    {
        float floor = c.InsideWide * c.InsideDeep;
        return floor > 34f ? 3 : floor > 15f ? 2 : 1;
    }

    static float ToU(InteriorWork w, float x) => w.c.hearthLeft ? x - w.c.thick : w.c.wide - w.c.thick - x;

    static void Frame(InteriorWork w)
    {
        var c = w.c;
        foreach (var (side, o) in c.openings)
        {
            if (o.IsDoor)
            {
                float a = ToU(w, o.at), b = ToU(w, o.at + o.wide);
                w.d0 = Mathf.Min(a, b);
                w.d1 = Mathf.Max(a, b);
                continue;
            }
            float top = o.sill + o.high;
            if (side < 2)
            {
                float a = ToU(w, o.at), b = ToU(w, o.at + o.wide);
                w.windows.Add((side, Mathf.Min(a, b), Mathf.Max(a, b), o.sill, top));
            }
            else
            {
                bool hearthGable = (side == 2) == c.hearthLeft;
                w.windows.Add((hearthGable ? 2 : 3, o.at, o.at + o.wide, o.sill, top));
            }
        }
    }

    static void Parted(InteriorWork w)
    {
        w.two = false;
        w.P = w.L;
        if (w.L < TwoRoomsFrom) return;
        float p = Mathf.Max(w.d1 + 0.35f, w.L * 0.56f, 2.9f);
        if (w.L - p - PartitionThick >= ChamberLeast)
        {
            foreach (var win in w.windows)
                if (win.wall < 2 && win.from < p + PartitionThick + 0.05f && win.to > p - 0.05f) p = win.to + 0.06f;
            if (w.L - p - PartitionThick >= ChamberLeast)
            {
                w.two = true;
                w.P = p;
                return;
            }
        }
        if (w.L < OuterRoomFrom) return;
        p = Mathf.Min(w.d0 - 0.35f - PartitionThick, Mathf.Max(HearthRoomLeast, w.L * 0.5f));
        foreach (var win in w.windows)
            if (win.wall < 2 && win.from < p + PartitionThick + 0.05f && win.to > p - 0.05f) p = win.from - PartitionThick - 0.06f;
        if (p < HearthRoomLeast || p + PartitionThick > w.d0 - 0.3f) return;
        w.two = true;
        w.P = p;
        w.doorRoom = 1;
    }

    static void Furnish(InteriorWork w)
    {
        Sync(w);
        var hh = w.lay.household;
        if (w.two) w.reach.Add((new Vector2(w.P + PartitionThick + 0.5f, w.lay.gap.x + GapWide * 0.5f), "the chamber"));
        Hearth(w);
        WarmBed(w);
        Chest(w, w.warmBed, 0);
        Table(w);
        Beds(w, hh);
        Cradle(w, hh);
        Trade(w, hh);
        Seats(w, hh);
        Shelf(w, hh);
        Daily(w, hh);
        Toys(w, hh);
        Spinning(w, hh);
        Stores(w, hh);
        Chamber(w, hh);
    }

    static Vector2 ToLocal(InteriorCottage c, Vector2 uv) => new(c.hearthLeft ? c.thick + uv.x : c.wide - c.thick - uv.x, c.thick + uv.y);

    static void Handed(InteriorWork w)
    {
        var c = w.c;
        var lay = w.lay;
        Sync(w);
        foreach (var win in w.windows) lay.windows.Add(win);
        var door = new Vector2((w.d0 + w.d1) * 0.5f, 0.25f);
        foreach (var (at, _) in w.reach) lay.trodden.Add(new[] { ToLocal(c, door), ToLocal(c, at) });
        for (int i = 0; i < lay.worn.Count; i++) lay.worn[i] = (ToLocal(c, lay.worn[i].at), lay.worn[i].reach);
        for (int r = 0; r < (w.two ? 2 : 1); r++)
        {
            var (u0, u1, v0, v1) = w.Room(r);
            var a = ToLocal(c, new Vector2(u0, v0));
            var b = ToLocal(c, new Vector2(u1, v1));
            lay.rooms.Add((Vector2.Min(a, b), Vector2.Max(a, b)));
        }
        foreach (var t in w.things)
        {
            var uv = t.at;
            t.at = ToLocal(c, uv);
            t.use = ToLocal(c, t.use);
            t.facing = Wrap(c.hearthLeft ? t.facing : -t.facing);
            t.world = c.World(t.at);
            t.worldFacing = Wrap(t.facing + c.turn);
            if (t.lift <= 0f && t.sunk == 0f && t.high > 0.2f) t.sunk = 0.01f;
            lay.things.Add(t);
        }
    }

    public static float Wrap(float a) => Mathf.Repeat(a, 360f);

    public static (Vector2 lo, Vector2 hi) Partition(InteriorLayout lay)
    {
        var c = lay.cottage;
        var a = ToLocal(c, new Vector2(lay.partitionFrom, 0f));
        var b = ToLocal(c, new Vector2(lay.partitionTo, c.InsideDeep));
        return (Vector2.Min(a, b), Vector2.Max(a, b));
    }

    public static (Vector2 lo, Vector2 hi) Gap(InteriorLayout lay)
    {
        var c = lay.cottage;
        var a = ToLocal(c, new Vector2(lay.partitionFrom, lay.gap.x));
        var b = ToLocal(c, new Vector2(lay.partitionTo, lay.gap.y));
        return (Vector2.Min(a, b), Vector2.Max(a, b));
    }

    public static InteriorThing InFrame(InteriorLayout lay, InteriorThing t)
    {
        var c = lay.cottage;
        var at = new Vector2(c.hearthLeft ? t.at.x - c.thick : c.wide - c.thick - t.at.x, t.at.y - c.thick);
        return new InteriorThing { kind = t.kind, room = t.room, at = at, size = t.size, facing = c.hearthLeft ? t.facing : -t.facing, lift = t.lift, high = t.high, on = t.on, blocks = t.blocks, tipped = t.tipped, use = new Vector2(c.hearthLeft ? t.use.x - c.thick : c.wide - c.thick - t.use.x, t.use.y - c.thick) };
    }
}
