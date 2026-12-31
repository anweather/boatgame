using System.Collections.Generic;
using UnityEngine;

// The light laid once into a room of the castle town (#1824) by the sums the game's dark places have (LaidLight, DarkBox): how much of the sky each spot sees through the room's windows, and its fires and candles with the shadows of what stands there, after two bounces, so its corners are as dark as they are. The fires burn all day (group 1), a fire as the few flames it is wide, so that what its hood hides from it goes dark over metres and not at an edge; so does a fifth of the light of a wheel of candles, which is seen to burn by day; the other candles from dusk (group 2). What the game shows was laid beforehand (CastleLightKept). The game keeps it with -dark-places; the page and the pictures are lit by the very same box.
public static class CastleRoomLight
{
    public const int AllDay = 1, FromDusk = 2;
    public const float Cell = 0.42f, Fine = 1.3f, Clear = 0.3f, CandleBright = 1.15f;
    public const int Most = 44000, Rays = 72;
    static readonly Vector3 Warm = new(1f, 0.56f, 0.23f);

    public static List<CastleFace> LitBy(CastleRoom room, IReadOnlyList<CastleFace> faces)
    {
        var its = new List<CastleFace>();
        foreach (var f in faces)
            if (room.Lights(f)) its.Add(f);
        return its;
    }

    public static (Vector3 low, Vector3 high) Bounds(CastleRoom room)
    {
        Vector3 grown = new(1.1f, 0.25f, 1.1f), low = room.low, high = room.high;
        if (room.beside is { } more) (low, high) = (Vector3.Min(low, more.low), Vector3.Max(high, more.high));
        return (low - grown, high + grown);
    }

    public static DarkBox Lay(CastleRoom room, IReadOnlyList<CastleFace> faces)
    {
        var solids = new Solids();
        foreach (var f in faces)
            if (room.Lights(f)) solids.Add(f);
        var place = solids.Place();
        (place.rays, place.evened, place.reach) = (Rays, 2, 60f);
        place.holes = room.panes.ConvertAll(p => new LaidHole { at = p.at, across = p.across, along = p.along }).ToArray();
        var flames = new List<CastleFlame>(room.flames);
        if (room.beside != null) flames.AddRange(room.beside.flames);
        place.lamps = flames.ConvertAll(l => new LaidLamp { at = l.at, colour = Warm * (l.strong * CandleBright), clear = Clear, group = l.allDay ? AllDay : FromDusk }).ToArray();
        var (low, high) = Bounds(room);
        return new DarkBox(low, high, Cell, Most, new LaidLight(place), null, p => Within(room, p));
    }

    static bool Within(CastleRoom room, Vector3 p)
    {
        if (room.beside != null && room.beside.Holds(p, 0.25f)) return true;
        Vector3 q = room.Own(p);
        return q.y > -0.3f && q.y < room.size.y + 0.3f && q.x > -0.25f && q.z > -0.25f && q.z < room.size.z + 0.25f && q.x < room.size.x + 1f;
    }

    sealed class Solids
    {
        readonly List<Vector3> at = new(), way = new(), white = new();
        readonly List<int> tris = new();

        public void Add(in CastleFace f)
        {
            Vector3 b = f.b, d = f.triangle ? f.c : f.d;
            int across = Cuts(f.a, b, d, f.c), up = Cuts(f.a, d, b, f.c), first = at.Count;
            Color c = ((Color)f.tint).linear;
            for (int j = 0; j <= up; j++)
                for (int i = 0; i <= across; i++)
                {
                    at.Add(Vector3.Lerp(Vector3.Lerp(f.a, b, i / (float)across), Vector3.Lerp(d, f.c, i / (float)across), j / (float)up));
                    way.Add(f.normal);
                    white.Add(new Vector3(c.r, c.g, c.b) * 0.9f);
                }
            for (int j = 0; j < up; j++)
                for (int i = 0; i < across; i++)
                {
                    int k = first + j * (across + 1) + i;
                    tris.AddRange(new[] { k, k + 1, k + across + 1, k + 1, k + across + 2, k + across + 1 });
                }
        }

        static int Cuts(Vector3 a, Vector3 b, Vector3 d, Vector3 c) => Mathf.Clamp(Mathf.CeilToInt(Mathf.Max((b - a).magnitude, (c - d).magnitude) / Fine), 1, 40);

        public LaidPlace Place() => new() { at = at.ToArray(), way = way.ToArray(), white = white.ToArray(), tris = tris.ToArray() };
    }
}
