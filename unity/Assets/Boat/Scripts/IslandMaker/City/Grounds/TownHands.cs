using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What hands and feet can do in a town, as plain data in the place's own metres (TownHandsMade gathers it from the recipes, the core's town-keep tries it and keeps it in the town's file): every ladder with the floor it is left on at each end, every door leaf with its hinge, its swing and who bars it, every seat and bed, everything that sounds when struck and what it means there, and the small things a hand can take, each with whose it is.
public enum TownDoorKind { Home, Shop, Works, Inn, Public, Store }

public enum TownMeans { Keepsake, Door, Ferry, Watch, Storm, Raft, Edge }

public sealed class TownLadder
{
    public string who;
    public Vector3 foot, head, faces, before, past;
    public float wide;
    public bool water;
    public Vector3? shelf;
    public string stopped;

    public bool Climbed => stopped == null;
    public float Rise => head.y - foot.y;
    public float Lean => Mathf.Atan2(new Vector2(head.x - foot.x, head.z - foot.z).magnitude, Mathf.Max(0.01f, Rise)) * Mathf.Rad2Deg;
    public ClimbLine Line => new(foot, head, faces, wide, before, past);
}

public sealed class TownDoor
{
    public const float LeastOpens = 60f;

    public string who, by;
    public TownDoorKind kind;
    public Vector3 hinge;
    public float wide, high, near, far, shut, turns;
    public int doorway;
    public string stopped;

    public bool Opens => stopped == null;
    public float Yaw(float share) => shut + turns * share;
    public Vector3 Along(float share) => Quaternion.Euler(0f, Yaw(share), 0f) * Vector3.forward;
    public Vector3 Middle(float share) => hinge + Along(share) * (wide * 0.5f);
    public Vector3 Inward => Quaternion.Euler(0f, shut + (turns > 0f ? 90f : -90f), 0f) * Vector3.forward;
    public bool OpenByDay => kind is TownDoorKind.Shop or TownDoorKind.Works or TownDoorKind.Inn or TownDoorKind.Public;
    public bool BarredAtNight => kind is not (TownDoorKind.Inn or TownDoorKind.Public);
    public bool FallsTo => kind is TownDoorKind.Home or TownDoorKind.Inn;
}

public sealed class TownSeat
{
    public const float Knees = 0.42f, Beside = 1.3f, LooksWithin = 100f, Apart = 0.6f;

    public string who, piece;
    public Vector3 at;
    public float facing;
    public RestPose pose;
    public int takes;
    public string stopped;

    public bool Free => stopped == null;
    public bool Lying => pose == RestPose.Lying;
    public Vector3 Way => Quaternion.Euler(0f, facing, 0f) * Vector3.forward;
    public Vector3 Spot(int k) => at + Quaternion.Euler(0f, facing + 90f, 0f) * Vector3.forward * ((k - (takes - 1) * 0.5f) * Apart);

    public static bool LooksAt(Vector3 sitter, float sitterFaces, Vector3 other, out float turn)
    {
        var to = other - sitter;
        turn = Mathf.DeltaAngle(sitterFaces, Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg);
        bool near = new Vector2(to.x, to.z).magnitude <= Beside && Mathf.Abs(to.y) < 0.6f && Mathf.Abs(turn) <= LooksWithin;
        turn = Mathf.Clamp(turn, -75f, 75f);
        return near;
    }
}

public sealed class TownSounder
{
    public string who, what;
    public TownMeans means;
    public Vector3 at, size;
    public string stopped;

    public bool Reached => stopped == null;
}

public sealed class TownGood
{
    public string who, good;
    public Vector3 at, size;
    public float turn;
    public bool lit, sold;
    public string stopped;

    public bool Taken => stopped == null && !lit;
}

public sealed class TownHands
{
    public readonly List<TownLadder> ladders = new();
    public readonly List<TownDoor> doors = new();
    public readonly List<TownSeat> seats = new();
    public readonly List<TownSounder> sounds = new();
    public readonly List<TownGood> goods = new();
    public int doorways;

    public IEnumerable<string> Stopped =>
        ladders.Where(l => !l.Climbed).Select(l => Say("ladder", l.who, l.stopped, l.foot))
            .Concat(doors.Where(d => !d.Opens).Select(d => Say("door", d.who, d.stopped, d.hinge)))
            .Concat(seats.Where(s => !s.Free).Select(s => Say("seat", s.piece + ", " + s.who, s.stopped, s.at)))
            .Concat(sounds.Where(s => !s.Reached).Select(s => Say("sound", s.what + ", " + s.who, s.stopped, s.at)))
            .Concat(goods.Where(g => g.stopped != null).Select(g => Say("good", g.good + ", " + g.who, g.stopped, g.at)));

    static string Say(string kind, string who, string why, Vector3 at) => System.FormattableString.Invariant($"{kind} | {who} | {why} | {at.x:0.0}, {at.y:0.0}, {at.z:0.0}");
}
