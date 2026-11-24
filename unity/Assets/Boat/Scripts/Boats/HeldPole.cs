using UnityEngine;

// A pole held in the hand to fend off and to strike (D24, B294): a boat hook or an oar, gripped at its end, its tip Length beyond the hand along the way it points. Fending, the arm presses the tip against what it meets like a stiff spring, never more than MostPush (a sailor's arm, about 300 N), the push on that body at the tip and the same back on the holder at the hand, so a drifting boat is slowed and pushed off by its own physics, never moved by hand. Striking, the blow is the tip's energy as it meets the body (half the pole's mass at the tip, a third of it for a pole swung from its end, times the tip's closing speed squared): a slow touch harms nothing, a blow of KnocksFrom or more knocks a sailor down (KnockedDown, B296); the struck body takes the blow's impulse. Plain C#, built in the core.
public sealed class HeldPole
{
    public const float MostPush = 300f;
    public const float ArmStiff = 3000f;
    public const float ArmDamp = 400f;
    public const float KnocksFrom = 40f;
    public const float Rebound = 0.3f;

    public readonly string name;
    public readonly float length, mass;

    public HeldPole(string name, float length, float mass)
    {
        this.name = name;
        this.length = length;
        this.mass = mass;
    }

    public static readonly HeldPole BoatHook = new("boat hook", 2.4f, 2f);
    public static readonly HeldPole Oar = new("oar", 2.6f, 3.5f);

    public float AtTheTip => mass / 3f;

    public Vector3 Tip(Vector3 hand, Vector3 along) => hand + along.normalized * length;

    public Vector3 TipVelocity(Vector3 handVelocity, Vector3 along, Vector3 swing) => handVelocity + Vector3.Cross(swing, along.normalized * length);

    public float Push(float pressedIn, float closing) => pressedIn <= 0f ? 0f : Mathf.Clamp(ArmStiff * pressedIn + ArmDamp * closing, 0f, MostPush);

    public Vector3 Fend(IBody holder, Vector3 hand, IBody other, Vector3 along, float pressedIn)
    {
        var way = along.normalized;
        var tip = hand + way * length;
        float closing = Vector3.Dot((holder != null ? holder.GetPointVelocity(hand) : Vector3.zero) - other.GetPointVelocity(tip), way);
        var force = way * Push(pressedIn, closing);
        if (force.sqrMagnitude <= 0f) return Vector3.zero;
        other.AddForceAtPosition(force, tip);
        holder?.AddForceAtPosition(-force, hand);
        return force;
    }

    public float Blow(float closing) => closing <= 0f ? 0f : 0.5f * AtTheTip * closing * closing;

    public bool Knocks(float closing) => Blow(closing) >= KnocksFrom;

    public float SlowestKnock => Mathf.Sqrt(2f * KnocksFrom / AtTheTip);

    public float Strike(IBody other, Vector3 at, Vector3 tipVelocity, Vector3 into, float dt)
    {
        into = into.normalized;
        float closing = Vector3.Dot(tipVelocity - other.GetPointVelocity(at), into);
        if (closing <= 0f) return 0f;
        float impulse = (1f + Rebound) * closing * AtTheTip * other.Mass / (AtTheTip + other.Mass);
        other.AddForceAtPosition(into * (impulse / dt), at);
        return Blow(closing);
    }
}
