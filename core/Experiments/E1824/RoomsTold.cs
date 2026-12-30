using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

// The rooms of the castle town for its page (#1824): from where each is looked into, and the light laid into it (CastleRoomLight) as the game would keep it, by day and by candle, and the way it comes.
static class RoomsTold
{
    static float[] V(Vector3 p) => new[] { MathF.Round(p.x, 3), MathF.Round(p.y, 3), MathF.Round(p.z, 3) };

    public static IEnumerable<(string, byte[], object)> Parts(CastleTown town)
    {
        var rooms = town.plan.rooms;
        var all = new MemoryStream();
        var told = new List<object>();
        foreach (var r in rooms)
        {
            if (!r.laid)
            {
                told.Add(new { r.name, seenLow = V(r.seenLow), seenHigh = V(r.seenHigh), low = V(r.low), high = V(r.high) });
                continue;
            }
            var box = CastleRoomLight.Lay(r, town.Faces);
            int from = (int)all.Position;
            var night = box.light.ToArray();
            box.Sum(new[] { 1f, 1f, 0.05f });
            foreach (var part in new[] { box.light, night, box.way })
                foreach (var c in part) all.Write(new[] { c.r, c.g, c.b, c.a });
            told.Add(new { r.name, seenLow = V(r.seenLow), seenHigh = V(r.seenHigh), low = V(r.low), high = V(r.high), box = new { low = V(box.low), size = V(box.size), box.across, box.up, box.deep, from } });
        }
        Console.WriteLine($"{rooms.Count} rooms, {rooms.Count(r => r.laid)} lit, {all.Position / 1e6:F1} MB");
        yield return ("rooms", all.ToArray(), told);
    }
}
