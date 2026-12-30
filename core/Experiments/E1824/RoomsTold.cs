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

    static readonly (string room, string named, string place, Vector2 from, Vector2 to, float pitch)[] Eyes =
    {
        ("inn", "the inn", "a", new(2.6f, 5.6f), new(11.6f, 1.6f), -2f),
        ("inn", "the inn", "b", new(12.9f, 5.2f), new(4.4f, 1.9f), -3f),
        ("smithy", "the smithy", "a", new(8.9f, 4.4f), new(2.4f, 0.8f), -3f),
        ("smithy", "the smithy", "b", new(1.4f, 4.4f), new(7.6f, 1.2f), -4f),
        ("bakery", "the bakery", "a", new(3.4f, 7.7f), new(2.6f, 1f), -4f),
        ("bakery", "the bakery", "b", new(1.1f, 2.6f), new(3.4f, 7.6f), -5f),
        ("noble", "a noble house", "a", new(15.2f, 7.4f), new(6f, 1.8f), -4f),
        ("noble", "a noble house", "b", new(1.4f, 5.4f), new(11f, 3.6f), -4f),
    };

    public static (Vector3 at, float yaw, float pitch) Seat(CastlePlan plan, string room, string place = "a")
    {
        var e = Eyes.First(e => e.room == room && e.place == place);
        var r = plan.rooms.First(r => r.name == e.named);
        Vector3 At(Vector2 p) => new(r.frame.origin.x + r.frame.across.x * p.x + r.frame.ahead.x * p.y, r.frame.origin.y, r.frame.origin.z + r.frame.across.y * p.x + r.frame.ahead.y * p.y);
        Vector3 a = At(e.from), way = At(e.to) - a;
        return (a, Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg, e.pitch);
    }

    public static IEnumerable<object> Town(CastlePlan plan)
    {
        foreach (var e in Eyes)
        {
            var (at, yaw, pitch) = Seat(plan, e.room, e.place);
            yield return new { e.room, e.place, at = V(at), yaw, pitch };
        }
    }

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
