using System.Collections.Generic;
using UnityEngine;

// A town's door leaves as they stand (-town-hands), as plain rules over its hands (TownDoor): by the part of the day each has its own standing (a shop, a works and the inn open by day, a home shut and unbarred, all but the inn and what is everybody's barred at night by who lives there); a push by a hand or by walking into it swings a leaf the other way, but a barred one only from inside, whose hand lifts the bar; a home's and the inn's fall to by themselves when nobody is by, the others stay as they are put. A leaf turning to stops short of anybody in its way and waits, and one that opens passes nobody but the one who asked, so nobody is caught. Two players agree as a city's doors do (KeptDoors): the keeper alone decides, a swing is told with the part of the day it was made under, and one told late is not taken.
public sealed class TownDoorsHeld
{
    public const int Day = 0, Evening = 1, Night = 2;
    public const float DayFrom = 6.5f, EveningFrom = 19f, NightFrom = 22f, Turns = 170f, FallsAfter = 3f, NobodyBy = 1.5f, Body = 0.18f, Clear = 0.05f, Meets = 0.14f, High = 2f, HandReach = 1.7f, HandWithin = 32f;

    public readonly List<TownDoor> doors;
    readonly Dictionary<int, (bool open, int under)> swung = new();
    readonly List<int> fallen = new();
    readonly float[] share, alone;

    public int Part { get; private set; } = -1;

    public TownDoorsHeld(TownHands hands)
    {
        doors = hands.doors;
        share = new float[doors.Count];
        alone = new float[doors.Count];
    }

    public static int PartOf(float hour) => hour >= DayFrom && hour < EveningFrom ? Day : hour >= EveningFrom && hour < NightFrom ? Evening : Night;

    public static bool Stands(TownDoor d, int part) => d.Opens && (part == Day ? d.OpenByDay : part == Evening ? d.kind is TownDoorKind.Inn or TownDoorKind.Public : d.kind == TownDoorKind.Public);

    public static bool Barred(TownDoor d, int part) => d.kind == TownDoorKind.Store || part == Night && d.BarredAtNight;

    public bool Open(int i) => swung.TryGetValue(i, out var s) && s.under == Part ? s.open : Stands(doors[i], Part);

    public float Share(int i) => share[i];

    public bool Turning(int i) => Mathf.Abs(share[i] - (Open(i) ? 1f : 0f)) > 1e-3f;

    public void At(float hour)
    {
        int part = PartOf(hour);
        if (part == Part) return;
        bool first = Part < 0;
        Part = part;
        swung.Clear();
        if (!first) return;
        for (int i = 0; i < share.Length; i++) share[i] = Open(i) ? 1f : 0f;
    }

    public bool Outside(int i, Vector3 at) => Vector3.Dot(at - doors[i].hinge, doors[i].Inward) < 0f;

    public bool Push(int i, Vector3 from, out bool open)
    {
        open = Open(i);
        if (!doors[i].Opens || doors[i].kind == TownDoorKind.Store || !open && Barred(doors[i], Part) && Outside(i, from)) return false;
        open = !open;
        Told(i, open, Part);
        return true;
    }

    public bool Told(int i, bool open, int under)
    {
        if (i < 0 || i >= doors.Count || under != Part) return false;
        swung[i] = (open, under);
        alone[i] = 0f;
        return true;
    }

    float Off(int i, float at, Vector3 body)
    {
        var d = doors[i];
        if (body.y > d.hinge.y + d.high || body.y + High < d.hinge.y) return float.MaxValue;
        Vector3 along = d.Along(at), to = body - d.hinge;
        to.y = 0f;
        return (to - along * Mathf.Clamp(Vector3.Dot(to, along), 0f, d.wide)).magnitude;
    }

    public int WalkedInto(Vector3 feet, Vector3 step)
    {
        step.y = 0f;
        if (step.sqrMagnitude < 1e-8f) return -1;
        for (int i = 0; i < doors.Count; i++)
        {
            if (Open(i) || !doors[i].Opens || (feet - doors[i].hinge).sqrMagnitude > 9f) continue;
            var ahead = feet + step.normalized * 0.05f;
            float off = Off(i, share[i], ahead);
            if (off < Body + Meets && off < Off(i, share[i], feet)) return i;
        }
        return -1;
    }

    public int Pointed(Vector3 eye, Vector3 look)
    {
        int best = -1;
        float least = HandWithin;
        for (int i = 0; i < doors.Count; i++)
        {
            if (!doors[i].Opens) continue;
            var to = doors[i].Middle(share[i]) + Vector3.up * 1.05f - eye;
            float angle = Vector3.Angle(look, to);
            if (to.magnitude > HandReach || angle >= least) continue;
            (best, least) = (i, angle);
        }
        return best;
    }

    public void Step(float dt, IReadOnlyList<Vector3> bodies)
    {
        for (int i = 0; i < doors.Count; i++)
        {
            var d = doors[i];
            if (!d.Opens) continue;
            float to = Open(i) ? 1f : 0f;
            if (Mathf.Abs(share[i] - to) < 1e-4f) continue;
            float next = Mathf.MoveTowards(share[i], to, Turns / Mathf.Abs(d.turns) * dt);
            if (to < 0.5f && Caught(i, next, bodies)) continue;
            share[i] = next;
        }
    }

    bool Caught(int i, float next, IReadOnlyList<Vector3> bodies)
    {
        for (int k = 0; k < bodies.Count; k++)
            if (Off(i, next, bodies[k]) < Body + Clear) return true;
        return false;
    }

    public List<int> Fallen(float dt, IReadOnlyList<Vector3> bodies)
    {
        fallen.Clear();
        for (int i = 0; i < doors.Count; i++)
        {
            if (!swung.ContainsKey(i) || !Open(i) || !doors[i].FallsTo || Stands(doors[i], Part)) continue;
            bool by = false;
            for (int k = 0; k < bodies.Count; k++) by |= (bodies[k] - doors[i].Middle(0f)).magnitude < NobodyBy + doors[i].wide * 0.5f;
            alone[i] = by ? 0f : alone[i] + dt;
            if (alone[i] < FallsAfter) continue;
            Told(i, false, Part);
            fallen.Add(i);
        }
        return fallen;
    }

    public void Forgets() => swung.Clear();

    public IEnumerable<(int door, bool open, int under)> Swung()
    {
        foreach (var s in swung) yield return (s.Key, s.Value.open, s.Value.under);
    }
}
