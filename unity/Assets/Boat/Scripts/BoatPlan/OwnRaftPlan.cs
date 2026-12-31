// A raft of one's own (B182), the plan without the engine: where to lay it for a player (beside them on water deep enough, or at the nearest such water off the shore they stand on, clear of the dock and of every other boat, B246), where the berth at the village dock's end lies, beside its head, for a raft the dock's bell brings (B215's moorings, B255), where a ship is moored off the dock's head, to a pile she swings round on her rope, on water deep enough under her keel at the lowest sea wherever she swings (B247, B282), and which of the spare rafts is whose (OwnRaftBook). OwnRafts lays them; OwnRaftTests (core) proves it.
using System;
using UnityEngine;

public static class OwnRaftPlan
{
    public const float Beside = 5f, Deep = 1.2f, Room = 3f, RoomDeep = 0.5f, Step = 2f, Farthest = 400f;
    public const int Bearings = 32;
    public const float WalkPost = 0.72f, PostOut = 0.15f, MooredClear = 0.35f, MooredApart = 1.5f, MooredDeep = 0.5f, MooredOutMost = 1.5f, HeadHalfWidth = 3.5f, HeadPostOut = 3.4f, HeadPostAlong = 2.5f;
    public const int Berth = 1;
    public const float BerthTaken = 3f;

    public struct Mooring
    {
        public Vector2 at, facing, post;
    }

    public static Mooring[] Moorings(Vector2 dockFrom, Vector2 toSea, float dockLength, float dockWidth, float raftLength, float raftBeam, Func<Vector2, float> groundAt, float level)
    {
        var way = toSea.normalized;
        var side = new Vector2(way.y, -way.x);
        var post = dockFrom + way * (dockLength * WalkPost) - side * (dockWidth * 0.5f + PostOut);
        float ahead = dockLength - raftLength * 0.5f - MooredClear, beyond = ahead + raftLength + MooredApart;
        var headPost = dockFrom + way * (dockLength + HeadPostAlong) - side * HeadPostOut;
        Vector2 a = default, b = default;
        for (float wider = 0f; wider <= MooredOutMost; wider += Step * 0.25f)
        {
            a = dockFrom + way * ahead - side * (dockWidth * 0.5f + raftBeam * 0.5f + MooredClear + wider);
            b = dockFrom + way * beyond - side * (HeadHalfWidth + raftBeam * 0.5f + MooredClear + wider);
            if (DeepUnder(a, way, side, raftLength, raftBeam, groundAt, level) && DeepUnder(b, way, side, raftLength, raftBeam, groundAt, level)) break;
        }
        return new[]
        {
            new Mooring { at = a, facing = -way, post = post },
            new Mooring { at = b, facing = -way, post = headPost },
        };
    }

    static bool DeepUnder(Vector2 at, Vector2 way, Vector2 side, float length, float beam, Func<Vector2, float> groundAt, float level)
    {
        for (int end = -1; end <= 1; end += 2)
            for (int edge = -1; edge <= 1; edge += 2)
                if (groundAt(at + way * (end * length * 0.5f) + side * (edge * beam * 0.5f)) > level - MooredDeep) return false;
        return true;
    }

    public const float ClearOfOthers = 0.8f, DockEndOut = 3f;

    public const float ShipClear = 4f, ShipUnderKeel = 0.5f, LowestSea = 0.5f, ShipRope = 4f;
    public const int SwingRings = 6, SwingBearings = 32;

    public static float ShipDeep(float draft) => draft + ShipUnderKeel + LowestSea;

    public static float SwingReach(float length, float beam) => ShipRope + length + beam * 0.5f;

    public static Mooring ShipMooring(Vector2 dockFrom, Vector2 toSea, float dockLength, float length, float beam, float draft, Func<Vector2, float> groundAt, float level)
    {
        var way = toSea.normalized;
        var side = new Vector2(way.y, -way.x);
        float reach = SwingReach(length, beam), below = level - ShipDeep(draft);
        var head = dockFrom + way * (dockLength + DockEndOut);
        var pile = head + way * (reach + ShipClear);
        for (float out_ = 0f; out_ <= Farthest; out_ += Step)
        {
            bool found = false;
            foreach (float across in new[] { 0f, 1f, -1f })
            {
                pile = head + way * (reach + ShipClear + out_) + side * (across * (HeadHalfWidth + reach + ShipClear));
                if (DeepAround(pile, reach, groundAt, below)) { found = true; break; }
            }
            if (found) break;
        }
        return new Mooring { at = pile + way * (ShipRope + length * 0.5f), facing = -way, post = pile };
    }

    public const float BerthMovedPast = 3f;

    public static bool LaidAgainAtBerth(Vector2 saved, Vector2 berth) => (saved - berth).magnitude > BerthMovedPast;

    public const float PierWidth = 2.4f, PierHigh = 2f, PierRamp = 8f, PierStep = 2f, PierLongest = 160f, Fender = 0.6f, BerthClearOfHead = 2f, GangwayInboard = 2.1f;

    public struct Pier
    {
        public Vector2 from, to, way, side;
        public float length, high;
        public Mooring berth;
        public Vector2 gangwayFoot;
        public bool deep;

        public float HighAt(float along, float deck) => Mathf.Lerp(deck, high, Mathf.Clamp01(along / PierRamp));
    }

    public static Pier ShipPier(Vector2 dockFrom, Vector2 toSea, float dockLength, float headDepth, float length, float beam, float draft, Func<Vector2, float> groundAt, float level)
    {
        var way = toSea.normalized;
        var side = new Vector2(way.y, -way.x);
        var start = dockFrom + way * (dockLength + headDepth);
        float off = PierWidth * 0.5f + Fender + beam * 0.5f, below = level - ShipDeep(draft);
        var pier = new Pier { from = start, way = way, side = side, high = PierHigh };
        for (float run = length + BerthClearOfHead + 1f; run <= PierLongest; run += PierStep)
        {
            var middle = start + way * (run - 1f - length * 0.5f) + side * off;
            pier.length = run;
            pier.to = start + way * run;
            pier.berth = new Mooring { at = middle, facing = way, post = start + way * (run - 0.5f) + side * (PierWidth * 0.5f) };
            pier.deep = DeepAlongside(middle, way, side, length, beam, groundAt, below);
            if (pier.deep) break;
        }
        pier.gangwayFoot = pier.berth.at + way * ShipPlan.GangwayPort - side * (off - PierWidth * 0.5f + GangwayInboard);
        return pier;
    }

    public static bool DeepAlongside(Vector2 middle, Vector2 way, Vector2 side, float length, float beam, Func<Vector2, float> groundAt, float below)
    {
        for (float along = -length * 0.5f; along <= length * 0.5f + 1e-3f; along += 1f)
            for (int across = -1; across <= 1; across++)
                if (groundAt(middle + way * along + side * (across * beam * 0.4f)) > below) return false;
        return true;
    }

    public static bool DeepAround(Vector2 pile, float reach, Func<Vector2, float> groundAt, float below)
    {
        if (groundAt(pile) > below) return false;
        for (int ring = 1; ring <= SwingRings; ring++)
            for (int k = 0; k < SwingBearings; k++)
            {
                float a = k * 2f * Mathf.PI / SwingBearings, r = reach * ring / SwingRings;
                if (groundAt(pile + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * r) > below) return false;
            }
        return true;
    }

    public static bool ClearOfDock(Vector2 at, Vector2 dockFrom, Vector2 toSea, float dockLength, float room)
    {
        var way = toSea.normalized;
        var side = new Vector2(way.y, -way.x);
        var rel = at - dockFrom;
        float along = Vector2.Dot(rel, way), across = Mathf.Abs(Vector2.Dot(rel, side));
        return along < -room || along > dockLength + DockEndOut + room || across > HeadHalfWidth + room;
    }

    public static bool ClearOfBoats(Vector2 at, float halfLength, System.Collections.Generic.IEnumerable<(Vector2 at, float halfLength)> others)
    {
        foreach (var o in others)
            if ((o.at - at).magnitude < halfLength + o.halfLength + ClearOfOthers) return false;
        return true;
    }

    public static bool Where(Vector2 feet, Vector2 facing, Func<Vector2, float> groundAt, float level, out Vector2 at) => Where(feet, facing, groundAt, level, null, out at);

    public static bool Where(Vector2 feet, Vector2 facing, Func<Vector2, float> groundAt, float level, Func<Vector2, bool> clear, out Vector2 at)
    {
        var ahead = facing.sqrMagnitude > 1e-6f ? facing.normalized : new Vector2(0f, 1f);
        var right = new Vector2(ahead.y, -ahead.x);
        foreach (var way in new[] { right, -right, ahead, -ahead })
        {
            at = feet + way * Beside;
            if (Afloat(at, groundAt, level) && (clear == null || clear(at))) return true;
        }
        for (float r = Step; r <= Farthest; r += Step)
            for (int k = 0; k < Bearings; k++)
            {
                float a = Mathf.Atan2(ahead.x, ahead.y) + 90f * Mathf.Deg2Rad + k * 2f * Mathf.PI / Bearings;
                at = feet + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * r;
                if (Afloat(at, groundAt, level) && (clear == null || clear(at))) return true;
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
    string said;

    public OwnRaftBook(int count) => owners = new string[count];

    public int Count => owners.Length;

    public string OwnerOf(int raft) => owners[raft];

    public int Of(string owner)
    {
        if (string.IsNullOrEmpty(owner)) return -1;
        for (int i = 0; i < owners.Length; i++) if (owners[i] == owner) return i;
        return -1;
    }

    public int Take(string owner, Func<int, bool> rather = null)
    {
        if (string.IsNullOrEmpty(owner)) return -1;
        int had = Of(owner);
        if (had >= 0) return had;
        for (int pass = rather != null ? 0 : 1; pass < 2; pass++)
            for (int i = 0; i < owners.Length; i++)
                if (owners[i] == null && (pass == 1 || rather(i)))
                {
                    Set(i, owner);
                    return i;
                }
        return -1;
    }

    public int BroughtTo(string who, Func<int, bool> stowed, Func<int, bool> left)
    {
        int theirs = Of(who);
        if (theirs >= 0) return stowed(theirs) || left(theirs) ? theirs : -1;
        for (int i = 0; i < owners.Length; i++)
            if (owners[i] == null && stowed(i)) return i;
        return -1;
    }

    public string Text => said ??= string.Join("\n", Array.ConvertAll(owners, o => o ?? ""));

    public void Hears(string text)
    {
        var told = text.Split('\n');
        for (int i = 0; i < owners.Length; i++) Set(i, i < told.Length ? told[i] : null);
    }

    public void Set(int raft, string owner)
    {
        owners[raft] = string.IsNullOrEmpty(owner) ? null : owner;
        said = null;
    }

    public void Clear()
    {
        for (int i = 0; i < owners.Length; i++) Set(i, null);
    }
}
