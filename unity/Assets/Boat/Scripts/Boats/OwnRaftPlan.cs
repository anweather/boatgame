// A raft of one's own (B182), the plan without the engine: where to lay it for a player (beside them on water deep enough, or at the nearest such water off the shore they stand on), and which of the spare rafts is whose (OwnRaftBook). OwnRafts lays them; OwnRaftTests (core) proves it.
using System;
using UnityEngine;

public static class OwnRaftPlan
{
    public const float Beside = 5f, Deep = 1.2f, Room = 3f, RoomDeep = 0.5f, Step = 2f, Farthest = 400f;
    public const int Bearings = 32;

    public static bool Where(Vector2 feet, Vector2 facing, Func<Vector2, float> groundAt, float level, out Vector2 at)
    {
        var ahead = facing.sqrMagnitude > 1e-6f ? facing.normalized : new Vector2(0f, 1f);
        var right = new Vector2(ahead.y, -ahead.x);
        foreach (var way in new[] { right, -right, ahead, -ahead })
        {
            at = feet + way * Beside;
            if (Afloat(at, groundAt, level)) return true;
        }
        for (float r = Step; r <= Farthest; r += Step)
            for (int k = 0; k < Bearings; k++)
            {
                float a = Mathf.Atan2(ahead.x, ahead.y) + 90f * Mathf.Deg2Rad + k * 2f * Mathf.PI / Bearings;
                at = feet + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * r;
                if (Afloat(at, groundAt, level)) return true;
            }
        at = feet;
        return false;
    }

    public static bool Afloat(Vector2 at, Func<Vector2, float> groundAt, float level)
    {
        if (groundAt(at) > level - Deep) return false;
        foreach (var d in new[] { new Vector2(Room, 0f), new Vector2(-Room, 0f), new Vector2(0f, Room), new Vector2(0f, -Room) })
            if (groundAt(at + d) > level - RoomDeep) return false;
        return true;
    }

    public static Vector2 Facing(Vector2 feet, Vector2 at)
    {
        var away = at - feet;
        return away.sqrMagnitude > 1e-6f ? away.normalized : new Vector2(0f, 1f);
    }
}

public sealed class OwnRaftBook
{
    readonly string[] owners;

    public OwnRaftBook(int count) => owners = new string[count];

    public int Count => owners.Length;

    public string OwnerOf(int raft) => owners[raft];

    public int Of(string owner)
    {
        if (string.IsNullOrEmpty(owner)) return -1;
        for (int i = 0; i < owners.Length; i++) if (owners[i] == owner) return i;
        return -1;
    }

    public int Take(string owner)
    {
        if (string.IsNullOrEmpty(owner)) return -1;
        int had = Of(owner);
        if (had >= 0) return had;
        for (int i = 0; i < owners.Length; i++)
            if (owners[i] == null)
            {
                owners[i] = owner;
                return i;
            }
        return -1;
    }

    public void Set(int raft, string owner) => owners[raft] = string.IsNullOrEmpty(owner) ? null : owner;

    public void Clear()
    {
        for (int i = 0; i < owners.Length; i++) owners[i] = null;
    }
}
