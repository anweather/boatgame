using System.Collections.Generic;
using UnityEngine;

// The measurer's helmsman (Probe): steers a raft to a mark, or by a line of marks, by the way she goes over the ground, trims her sail, and knows when she came within reach of the last mark and how near she got.
public sealed class ProbeHelm
{
    public const float ArriveWithinUsually = 30f;
    const float TurnWithin = 80f, FullOverAt = 40f, TrackOver = 3f, SheetSpeed = 40f;

    public float ArriveWithin = ArriveWithinUsually;

    List<Vector3> marks;
    int markAt;
    Vector3 track;

    public Vector3? Mark { get; private set; }
    public float Arrived { get; private set; } = -1f;
    public float Nearest { get; private set; } = float.MaxValue;

    public void Begins()
    {
        Arrived = -1f;
        Nearest = float.MaxValue;
        track = Vector3.zero;
    }

    public void SteerTo(Vector3? at, Boat raft)
    {
        if (at == null) LetGo(raft);
        Mark = at;
        marks = null;
    }

    public void SteerBy(IList<Vector3> way, Boat raft)
    {
        SteerTo(way.Count > 0 ? way[0] : null, raft);
        marks = way.Count > 1 ? new List<Vector3>(way) : null;
        markAt = 0;
    }

    public void LetGo(Boat raft)
    {
        if (Mark != null && raft != null) raft.steer = 0f;
        Mark = null;
    }

    public void ForgetMark(Boat raft)
    {
        SteerTo(null, raft);
        ArriveWithin = ArriveWithinUsually;
        Nearest = float.MaxValue;
    }

    public static float Flat(Vector3 a, Vector3 b) => new Vector2(a.x - b.x, a.z - b.z).magnitude;

    public void Look(Vector3 raftAt, float time)
    {
        if (marks != null && markAt < marks.Count - 1 && Flat(marks[markAt], raftAt) <= TurnWithin) Mark = marks[++markAt];
        bool atLast = marks == null || markAt == marks.Count - 1;
        if (!(Mark is Vector3 m) || !atLast) return;
        var to = new Vector3(m.x - raftAt.x, 0f, m.z - raftAt.z);
        Nearest = Mathf.Min(Nearest, to.magnitude);
        if (Arrived < 0f && to.magnitude <= ArriveWithin) Arrived = time;
    }

    public void Steer(Boat raft)
    {
        if (!(Mark is Vector3 m)) return;
        var p = raft.transform.position;
        var to = new Vector3(m.x - p.x, 0f, m.z - p.z);
        var fwd = Vector3.ProjectOnPlane(raft.transform.forward, Vector3.up);
        var going = raft.Body.linearVelocity;
        going.y = 0f;
        track = Vector3.Lerp(track, going, 1f - Mathf.Exp(-GameClock.PhysicsStep / TrackOver));
        if (track.magnitude > 0.4f && Vector3.Angle(track, fwd) < 70f) fwd = track;
        if (to.sqrMagnitude < 0.01f || fwd.sqrMagnitude < 1e-4f) return;
        if (raft.Sail != null) raft.Sail.sheet = Mathf.MoveTowards(raft.Sail.sheet, Helm.BestSheet(raft.Sail), SheetSpeed * GameClock.PhysicsStep);
        float yawRate = raft.Body.angularVelocity.y * Mathf.Rad2Deg;
        raft.steer = Mathf.Clamp(Vector3.SignedAngle(fwd, to, Vector3.up) / FullOverAt - yawRate / 60f, -1f, 1f);
    }
}
