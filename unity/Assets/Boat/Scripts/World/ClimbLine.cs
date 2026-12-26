using UnityEngine;

// A ladder as a body climbs it, wherever it stands (a town's house, a pier, a ship's mast): its foot and its head on the rungs, which way the climber looks (level, one long), how wide it is, and where one stands before its foot and past its head. Where nobody can stand past its head (a sleeping shelf under a roof) past is the head itself, and one stays on its rungs. Its feet go up the climber's side of the rungs; LadderWalk holds the rules.
public readonly struct ClimbLine
{
    public const float FeetOut = 0.2f, Rung = 0.28f;

    public readonly Vector3 foot, head, faces, before, past;
    public readonly float wide;

    public ClimbLine(Vector3 foot, Vector3 head, Vector3 faces, float wide, Vector3 before, Vector3 past)
    {
        this.foot = foot;
        this.head = head;
        this.faces = new Vector3(faces.x, 0f, faces.z).normalized;
        this.wide = wide;
        this.before = before;
        this.past = past;
    }

    public bool EndsOnItsRungs => past == head;

    public float Length => (head - foot).magnitude;
    public Vector3 Along => (head - foot).normalized;
    public Vector3 Side => Vector3.Cross(Vector3.up, faces);

    public Vector3 On(float t) => foot + Along * Mathf.Clamp(t, 0f, Length);

    public Vector3 FeetAt(float t) => On(t) - faces * FeetOut;

    public float LevelWith(Vector3 at) => Mathf.Clamp((at.y - foot.y) / Mathf.Max(0.05f, Along.y), 0f, Length);

    public Vector3 HandAt(float t, int hand)
    {
        float up = Mathf.Min(Length + 0.6f, t + 1.35f);
        int rung = 2 * Mathf.FloorToInt((up / Rung - hand) * 0.5f) + hand;
        return foot + Along * (rung * Rung) + Side * ((hand == 0 ? -0.36f : 0.36f) * wide);
    }

    public ClimbLine Moved(Quaternion by, Vector3 to) => new(to + by * foot, to + by * head, by * faces, wide, to + by * before, to + by * past);
}
