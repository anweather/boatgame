using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The rooms of a kept town (TownLamps) nearest an eye, said as the shaders read them (IndoorLight's and CanopyLight's, the town stood at a place in the world): each room's middle and half its size, the way it is turned, its two doors, its fire no stronger than its hearth bears and its great lamp as they burn now, and its number.
public sealed class TownNear
{
    public readonly Vector4[] at, size, door, doorTwo, fires, lamps;
    public readonly List<Vector4> boxes = new(), halves = new();

    public int Count => boxes.Count;

    public TownNear(IEnumerable<TownRoom> rooms, Vector3 place, Vector3 eye, int most, float fire, float lamp)
    {
        (at, size, door) = (new Vector4[most], new Vector4[most], new Vector4[most]);
        (doorTwo, fires, lamps) = (new Vector4[most], new Vector4[most], new Vector4[most]);
        Vector4 Stood(Vector3 p, float w) => new(place.x + p.x, place.y + p.y, place.z + p.z, w);
        foreach (var r in rooms.OrderBy(r => (place + r.middle - eye).sqrMagnitude).Take(most))
        {
            int i = Count;
            var across = Quaternion.Euler(0f, r.turn, 0f) * Vector3.right;
            at[i] = Stood(r.middle, across.x);
            size[i] = new Vector4(r.half.x, r.half.y, r.half.z, across.z);
            if (r.doors.Count > 0) door[i] = Stood(r.doors[0], 9f);
            if (r.doors.Count > 1) doorTwo[i] = Stood(r.doors[1], 1f);
            if (r.fire is { } f) fires[i] = Stood(f, Mathf.Min(fire, r.fireMost));
            if (r.lamp is { } l) lamps[i] = Stood(l, lamp);
            boxes.Add(Stood(r.middle, Mathf.Atan2(across.z, across.x)));
            halves.Add(new Vector4(r.half.x, r.half.y, r.half.z, r.number));
        }
    }
}
