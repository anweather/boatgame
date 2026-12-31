using System;
using System.Collections.Generic;
using UnityEngine;

// The people of a place kept for play, by the hour (TownKept): each stands, sits or works where they are put, or walks a line of places under the feet (TownStroll) to its end and back; what each does in their city's own clothes (does), where and when they come from and go to (TownVisit, from their door), where they run to when it rains (RainRun) or that they stand dry where they are, are kept with them, so that the game works none of it out (#595), and so are the suppers of the evening (Supper: its middle); and where a player begins there (TownStart): the stand and the way they look, the raft's berth beside it and the post she is made fast to, and the eight places it is judged from.
public sealed class TownVisit
{
    public readonly float comes, goes;
    public readonly Vector3[] way;

    public TownVisit(float comes, float goes, Vector3[] way) => (this.comes, this.goes, this.way) = (comes, goes, way);
}

public enum SupperKind { Fire, Cloth, Table }

public readonly struct Supper
{
    public readonly SupperKind kind;
    public readonly Vector3 at;
    public readonly float turn, round;
    public readonly int number;

    public Supper(SupperKind kind, Vector3 at, float turn, float round, int number) => (this.kind, this.at, this.turn, this.round, this.number) = (kind, at, turn, round, number);
}

public sealed class TownPerson
{
    public readonly PlacePerson who;
    public readonly Vector3[] path;
    public readonly float along;
    public string does;
    public TownVisit visit;
    public RainRun rain;
    public bool dry;

    public TownPerson(PlacePerson who, Vector3[] path = null, float along = 0f)
    {
        this.who = who;
        this.path = path;
        this.along = along;
    }

    public bool Walks => path != null;

    public TownPerson As(PlacePerson other) => new(other, path, along) { does = does, visit = visit, rain = rain, dry = dry };
}

public sealed class TownStart
{
    public const int Eyes = 8;

    public Vector3 stand, berth, post;
    public float yaw, berthYaw;
    public Vector3[] eyes = Array.Empty<Vector3>();
}

public sealed class TownStroll
{
    const float Steps = 1.05f, TurnsIn = 1.6f, Right = 0.2f;

    public readonly TownPerson person;
    public readonly float pace, length;
    public readonly float cycle;
    readonly float[] gone;

    public TownStroll(TownPerson person)
    {
        this.person = person;
        cycle = 4f * PersonBody.Stride(person.who.pose, person.who.tall);
        pace = cycle * Steps;
        gone = new float[person.path.Length];
        for (int i = 1; i < gone.Length; i++) gone[i] = gone[i - 1] + new Vector2(person.path[i].x - person.path[i - 1].x, person.path[i].z - person.path[i - 1].z).magnitude;
        length = gone[^1];
    }

    Vector3 On(float along)
    {
        along = Mathf.Clamp(along, 0f, length);
        int i = Array.BinarySearch(gone, along);
        if (i < 0) i = ~i;
        i = Mathf.Clamp(i, 1, gone.Length - 1);
        return Vector3.Lerp(person.path[i - 1], person.path[i], (along - gone[i - 1]) / Mathf.Max(1e-4f, gone[i] - gone[i - 1]));
    }

    public (Vector3 at, float turn, float step) At(float seconds)
    {
        float gone_ = person.along + seconds * pace, round = Mathf.Repeat(gone_, 2f * length);
        bool out_ = round <= length;
        float at = out_ ? round : 2f * length - round, sign = out_ ? 1f : -1f, edge = Mathf.Min(at, length - at) / Mathf.Max(0.1f, pace * TurnsIn);
        Vector3 p = On(at), way = (On(at + 0.5f) - On(at - 0.5f)) * sign;
        var heads = new Vector2(way.x, way.z).normalized;
        float side = Right * Mathf.Clamp01(edge), turn = Mathf.Atan2(heads.x, heads.y) * Mathf.Rad2Deg;
        if (edge < 0.5f) turn += 90f * (1f - 2f * edge) * (at < length * 0.5f == out_ ? -1f : 1f);
        return (new Vector3(p.x + heads.y * side, p.y, p.z - heads.x * side), turn, 2f * Mathf.PI * gone_ / Mathf.Max(0.1f, cycle));
    }
}
