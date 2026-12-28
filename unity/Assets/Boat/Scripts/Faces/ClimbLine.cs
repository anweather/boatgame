using UnityEngine;

// A ladder as a body climbs it, wherever it stands (a town's house, a pier, a ship's mast): its foot and its head on the rungs, which way the climber looks (level, one long), how wide it is, and where one stands before its foot and past its head. Where nobody can stand past its head (a sleeping shelf under a roof) past is the head itself, and one stays on its rungs. Its feet go up the climber's side of the rungs; LadderWalk holds the rules. Or a rope over an open gap (Over): one hangs under it by both hands and goes along it hand over hand, from either end; it sags by a share of its length.
public readonly struct ClimbLine
{
    public const float FeetOut = 0.2f, Rung = 0.28f, HangsUnder = 2.05f, HandOver = 0.34f;

    public readonly Vector3 foot, head, faces, before, past;
    public readonly float wide, sags;
    public readonly bool over;

    public ClimbLine(Vector3 foot, Vector3 head, Vector3 faces, float wide, Vector3 before, Vector3 past)
    {
        this.foot = foot;
        this.head = head;
        this.faces = new Vector3(faces.x, 0f, faces.z).normalized;
        this.wide = wide;
        this.before = before;
        this.past = past;
        sags = 0f;
        over = false;
    }

    ClimbLine(Vector3 from, Vector3 to, float sags, Vector3 before, Vector3 past) : this(from, to, to - from, 0.5f, before, past)
    {
        this.sags = sags;
        over = true;
    }

    public static ClimbLine Over(Vector3 from, Vector3 to, float sags, Vector3 before, Vector3 past) => new(from, to, sags, before, past);
    public bool EndsOnItsRungs => past == head;

    public float Length => (head - foot).magnitude;
    public Vector3 Along => (head - foot).normalized;
    public Vector3 Side => Vector3.Cross(Vector3.up, faces);

    public Vector3 On(float t)
    {
        float s = Mathf.Clamp(t, 0f, Length);
        return foot + Along * s + Vector3.down * (over ? 4f * sags * s * (Length - s) / Mathf.Max(Length, 0.05f) : 0f);
    }

    public Vector3 FeetAt(float t) => over ? On(t) + Vector3.down * HangsUnder : On(t) - faces * FeetOut;

    public float LevelWith(Vector3 at) => Mathf.Clamp((at.y - foot.y) / Mathf.Max(0.05f, Along.y), 0f, Length);

    public Vector3 HandAt(float t, int hand)
    {
        if (over) return On((2 * Mathf.FloorToInt((t / HandOver - hand) * 0.5f) + hand + 0.5f) * HandOver);
        float up = Mathf.Min(Length + 0.6f, t + 1.35f);
        int rung = 2 * Mathf.FloorToInt((up / Rung - hand) * 0.5f) + hand;
        return foot + Along * (rung * Rung) + Side * ((hand == 0 ? -0.36f : 0.36f) * wide);
    }

    public ClimbLine Moved(Quaternion by, Vector3 to) => over ? Over(to + by * foot, to + by * head, sags, to + by * before, to + by * past) : new(to + by * foot, to + by * head, by * faces, wide, to + by * before, to + by * past);
}
