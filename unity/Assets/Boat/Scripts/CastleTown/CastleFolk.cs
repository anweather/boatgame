using System.Collections.Generic;
using UnityEngine;

// Who is out in the castle town (#1824): each person's place, which way they face, what they are and what they do, and for those who go somewhere the line they go along. The game's own people (Boat.People) are laid on this by whoever draws it; nothing is drawn here.
public enum CastleRole : byte { Woman, Man, Old, Child, Guard, Archer, Groom, Smith }

public sealed class CastlePerson
{
    public Vector2 at;
    public float high, turn, phase, pace;
    public CastleRole role;
    public string act;
    public Vector2[] route;
}

public sealed class CastleFolk
{
    public const string Standing = "listening, standing", Walking = "walking", Guarding = "on guard", Loosing = "loosing an arrow";

    static readonly string[] Idle = { "talking, standing", "listening, standing", "hands on the hips, standing", "talking, standing", "pointing the way, standing", "nodding, standing", "hailing, standing" };
    static readonly string[] Busy = { "carrying a basket", "sweeping", "a jar on the head, standing", "talking, standing" };

    readonly CastlePlan plan;
    int count;

    public CastleFolk(CastlePlan plan) => this.plan = plan;

    float Dice(int k) => Seeded.Unit(77, count, k);

    CastlePerson Put(Vector2 at, float turn, CastleRole role, string act, float? high = null)
    {
        count++;
        var one = new CastlePerson { at = at, high = high ?? plan.ground.High(at), turn = turn, role = role, act = act, phase = Dice(1) };
        plan.folk.Add(one);
        return one;
    }

    CastleRole Somebody()
    {
        float d = Dice(2);
        return d < 0.45f ? CastleRole.Woman : d < 0.82f ? CastleRole.Man : d < 0.92f ? CastleRole.Old : CastleRole.Child;
    }

    public void One(Vector2 at, float turn, bool guard = false, float? high = null)
    {
        if (guard) Put(at, turn, CastleRole.Guard, Guarding, high);
        else Put(at, turn, Somebody(), Idle[(int)(Dice(3) * Idle.Length) % Idle.Length], high);
    }

    public void Doing(Vector2 at, float turn, CastleRole role, string act, float? high = null) => Put(at, turn, role, act, high);

    public void Works(Vector2 at, float turn) => Put(at, turn, Dice(4) < 0.7f ? CastleRole.Woman : CastleRole.Man, Busy[(int)(Dice(5) * Busy.Length) % Busy.Length]);

    public void Goes(CastlePlan.Way way, float beside, float share)
    {
        var line = new List<Vector2>();
        for (float t = 2f; t < way.line.Length - 2f; t += 3f) line.Add(way.line.At(t) + CastleLine.Left(way.line.WayAbout(t, 3f)) * beside);
        if (line.Count < 6) return;
        var one = Put(line[0], 0f, Somebody(), Dice(6) < 0.2f ? "carrying a basket" : Dice(7) < 0.15f ? "a jar on the head, going" : Walking);
        one.route = line.ToArray();
        one.phase = share;
        one.pace = one.role == CastleRole.Old ? 0.8f : 1.05f + 0.3f * Dice(8);
    }
}
