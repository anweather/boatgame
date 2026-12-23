using UnityEngine;

// What a hand has hold of, as its fingers need it (#149): a bar (an oar's loom, a rope, a rung, a log) by the way it lies, how thick it is and how far its middle is from where the hand is put, or a round thing in the palm.
public readonly struct Grasp
{
    public enum Kind { None, Bar, Round }

    public readonly Kind kind;
    public readonly Vector3 along, into;
    public readonly float round;

    Grasp(Kind kind, Vector3 along, float round, Vector3 into) => (this.kind, this.along, this.round, this.into) = (kind, along, round, into);

    public static Grasp Bar(Vector3 along, float round, Vector3 into = default) => along.sqrMagnitude < 1e-6f ? Ball(round) : new Grasp(Kind.Bar, along.normalized, round, into);

    public static Grasp Ball(float round) => new(Kind.Round, Vector3.zero, round, Vector3.zero);

    public bool Holds => kind != Kind.None;

    public static float Thick(Grip g) => g switch
    {
        Grip.Oar => 0.024f,
        Grip.Tiller => 0.022f,
        Grip.Rowing => 0.024f,
        Grip.HarpoonGun => 0.02f,
        Grip.Sheet => 0.012f,
        Grip.Halyard => 0.012f,
        Grip.Anchor => 0.014f,
        Grip.Painter => 0.012f,
        Grip.Bucket => 0.01f,
        _ => 0.02f,
    };
}
