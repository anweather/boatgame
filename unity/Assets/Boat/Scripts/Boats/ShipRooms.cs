using System.Collections.Generic;
using UnityEngine;

// The rooms of the ship made as a home as an eye sees them (ShipMade): which room a point of her lies in (the stern room, the cabin, the lower deck with the hold under it), the ways one looks into each from outside (its door, the hatch, the portholes, the oar ports), and whether a room is to be drawn at all for an eye at a place in her frame: from inside it, or from before one of its ways and near enough to see in. A room not drawn has the dark in its ways instead, and under the seams of the deck over it (Shut).
public static class ShipRooms
{
    public const int None = -1, Stern = 0, Cabin = 1, Lower = 2, Count = 3;
    public const float DoorSeen = 12f, HatchSeen = 9f, PortholeSeen = 5f, OarPortSeen = 3.5f, Behind = 0.3f, Deep = 0.14f, Lap = 0.03f;
    public static readonly string[] Names = { "stern room", "cabin", "lower deck" };

    public readonly struct Way
    {
        public readonly int room;
        public readonly Vector3 at, outward;
        public readonly float wide, high, seen;

        public Way(int room, Vector3 at, Vector3 outward, float wide, float high, float seen)
        {
            this.room = room;
            this.at = at;
            this.outward = outward;
            this.wide = wide;
            this.high = high;
            this.seen = seen;
        }
    }

    public static readonly Way[] Ways = MakeWays();

    static Way[] MakeWays()
    {
        var ways = new List<Way>();
        foreach (var d in ShipPlan.Doors)
        {
            bool aft = d.z < 0f;
            ways.Add(new Way(aft ? Stern : Cabin, new Vector3(d.x, ShipPlan.MainDeck + d.high * 0.5f, d.z), aft ? Vector3.forward : Vector3.back, d.width, d.high, DoorSeen));
        }
        ways.Add(new Way(Lower, new Vector3(0f, ShipPlan.MainDeck, (ShipPlan.HatchAft + ShipPlan.HatchFore) * 0.5f), Vector3.up, ShipPlan.HatchHalf * 2f, ShipPlan.HatchFore - ShipPlan.HatchAft, HatchSeen));
        foreach (var o in ShipPlan.Portholes) ways.Add(new Way(RoomOf(o.middle), o.middle, Vector3.right * Mathf.Sign(o.middle.x), o.wide, o.high, PortholeSeen));
        foreach (var p in ShipPlan.OarPorts()) ways.Add(new Way(Lower, p, Vector3.right * Mathf.Sign(p.x), ShipPlan.PortWide, ShipPlan.PortHigh, OarPortSeen));
        return ways.ToArray();
    }

    public static int RoomOf(Vector3 p)
    {
        if (p.y < ShipPlan.MainDeck - ShipPlan.DeckThick) return Lower;
        return p.z < ShipPlan.Break + 0.05f ? Stern : p.z > ShipPlan.Forecastle - 0.05f ? Cabin : Lower;
    }

    public static bool Within(int room, Vector3 eye)
    {
        var r = room == Stern ? ShipPlan.SternRoom : room == Cabin ? ShipPlan.Cabin : ShipPlan.LowerDeckRoom;
        if (eye.z < r.aft - Behind || eye.z > r.fore + Behind || eye.y > r.ceiling + ShipPlan.DeckThick) return false;
        float low = room == Lower ? HullPlan.BottomAt(ShipPlan.Lines, Mathf.Clamp(eye.z, -13f, 13f)) : r.floor;
        return eye.y > low && Mathf.Abs(eye.x) < HullPlan.HalfWidthAt(ShipPlan.Lines, eye.z, Mathf.Min(eye.y, 0f));
    }

    public static bool Drawn(int room, Vector3 eye)
    {
        if (Within(room, eye)) return true;
        foreach (var w in Ways)
        {
            if (w.room != room) continue;
            var to = eye - w.at;
            if (Vector3.Dot(to, w.outward) > -Behind && to.sqrMagnitude < w.seen * w.seen) return true;
        }
        return false;
    }

    public static float Off(Vector3 eye)
    {
        float half = ShipPlan.Length * 0.5f, beam = ShipPlan.Breadth * 0.5f;
        return new Vector3(Mathf.Max(0f, Mathf.Abs(eye.x) - beam), Mathf.Max(0f, Mathf.Max(eye.y - ShipPlan.MainMast.truck, ShipPlan.Waterline - eye.y)), Mathf.Max(0f, Mathf.Abs(eye.z) - half)).magnitude;
    }

    public static bool Light(Vector3 eye, bool was) => Off(eye) > (was ? ShipLight.From - ShipLight.Back : ShipLight.From);

    static void UnderTheBoards(ShipWright w, string deck, float aft, float fore)
    {
        var f = ShipParts.Floors.Find(o => o.name == deck);
        const int parts = 24;
        float y = f.y - ShipParts.BoardThick;
        for (int i = 0; i < parts; i++)
        {
            float a = Mathf.Lerp(aft, fore, i / (float)parts), b = Mathf.Lerp(aft, fore, (i + 1f) / parts);
            void Strip(float from, float to, float a0, float a1, float b0, float b1) => w.Flat(CityLooks.Opening, new Vector3(a0, y, from), new Vector3(a1, y, from), new Vector3(b1, y, to), new Vector3(b0, y, to), Vector3.up);
            float ha = f.HalfAt(a), hb = f.HalfAt(b);
            var hole = f.holes.Find(h => h.zMin < b && h.zMax > a);
            if (hole.zMax <= hole.zMin)
            {
                Strip(a, b, -ha, ha, -hb, hb);
                continue;
            }
            Strip(a, b, -ha, hole.xMin, -hb, hole.xMin);
            Strip(a, b, hole.xMax, ha, hole.xMax, hb);
        }
    }

    public static KitRecipe Shut(int room)
    {
        var w = new ShipWright($"the dark in the ways of the {Names[room]}");
        if (room == Stern) UnderTheBoards(w, "wheel deck", ShipPlan.Stern + ShipPlan.Wall, ShipPlan.Break);
        else if (room == Cabin) UnderTheBoards(w, "fore deck", ShipPlan.Forecastle, ShipPlan.CabinEnd);
        else UnderTheBoards(w, "main deck", ShipPlan.Stern + ShipPlan.Wall, ShipPlan.CabinEnd);
        foreach (var o in Ways)
        {
            if (o.room != room) continue;
            var up = o.outward.y > 0.5f ? Vector3.forward : Vector3.up;
            var side = Vector3.Cross(up, o.outward) * (o.wide * 0.5f + Lap);
            var tall = up * (o.high * 0.5f + Lap);
            var at = o.at - o.outward * Deep;
            w.Flat(CityLooks.Opening, at - side - tall, at + side - tall, at + side + tall, at - side + tall, o.outward);
        }
        return w.r;
    }
}
