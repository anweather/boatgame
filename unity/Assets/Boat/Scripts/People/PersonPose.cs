using UnityEngine;

// A person's bones laid: how far each is turned from the arms-out stance (from its own parent, `turned`; from the world, `whole`), where each joint is, the two-bone reach that brings a hand or a foot to a point with its own turn kept, and a hand closed on a bar.
public sealed class PersonPose
{
    public const float MostStretched = 0.995f, UpperTwist = 0.12f, LowerTwist = 0.55f, Stooped = 0.8f;

    public readonly PersonFrame frame;
    public readonly Quaternion[] turned = new Quaternion[PersonBones.Count], whole = new Quaternion[PersonBones.Count];
    public readonly Vector3[] at = new Vector3[PersonBones.Count];
    public Vector3 hips, heldAt;
    public Quaternion heldTurn;

    public PersonPose(PersonFrame frame)
    {
        this.frame = frame;
        for (int b = 0; b < PersonBones.Count; b++) turned[b] = Quaternion.identity;
        Solve();
    }

    Quaternion[] kept;

    public Quaternion[] Kept()
    {
        kept ??= new Quaternion[turned.Length];
        System.Array.Copy(turned, kept, kept.Length);
        return kept;
    }

    static readonly int[][] below = Below();
    bool turnedSince;

    static int[][] Below()
    {
        var all = new int[PersonBones.Count][];
        for (int root = 0; root < all.Length; root++)
        {
            var under = new System.Collections.Generic.List<int> { root };
            for (int b = root + 1; b < all.Length; b++)
                if (under.Contains(PersonBones.Parents[b])) under.Add(b);
            all[root] = under.ToArray();
        }
        return all;
    }

    public PersonPose Solve()
    {
        for (int b = 0; b < PersonBones.Count; b++) SolveOne(b);
        turnedSince = false;
        return this;
    }

    public void SolveBelow(int root)
    {
        if (turnedSince) Solve();
        else
            foreach (int b in below[root]) SolveOne(b);
    }

    void SolveOne(int b)
    {
        int up = PersonBones.Parents[b];
        whole[b] = up < 0 ? turned[b] : PersonTurns.Whole(whole[up] * turned[b]);
        at[b] = up < 0 ? frame.joints[b] + hips : at[up] + whole[up] * (frame.joints[b] - frame.joints[up]);
    }

    public PersonPose FromWhole(Quaternion[] wholes, Vector3 hipsMoved)
    {
        hips = hipsMoved;
        for (int b = 0; b < PersonBones.Count; b++)
        {
            int up = PersonBones.Parents[b];
            turned[b] = up < 0 ? wholes[b] : PersonTurns.Undone(wholes[up]) * wholes[b];
        }
        return Solve();
    }

    static readonly (int bone, float share)[] bowed = { (PersonBones.Spine, 0.1f), (PersonBones.Chest, 0.14f), (PersonBones.UpperChest, 0.16f), (PersonBones.Neck, 0.06f), (PersonBones.Head, -0.34f) };

    public PersonPose Stoop()
    {
        if (frame.stoop <= 0f) return this;
        foreach (var (bone, share) in bowed) turned[bone] *= PersonTurns.About(Vector3.right, share * Stooped * frame.stoop);
        return Solve();
    }

    public void Turn(int bone, Quaternion by)
    {
        turned[bone] = by * turned[bone];
        turnedSince = true;
    }

    public Vector3 MarkAt(BodyMark mark, int side)
    {
        var off = frame.markAt[(int)mark];
        if (mark == BodyMark.Ear && side == 1) off.x = -off.x;
        int on = frame.markOn[(int)mark];
        return at[on] + whole[on] * off;
    }

    public Vector3 EyesAt
    {
        get
        {
            var off = frame.markAt[(int)BodyMark.Eye];
            return at[PersonBones.Head] + whole[PersonBones.Head] * new Vector3(0f, off.y, off.z);
        }
    }

    public Vector3 PalmAt(int side) => at[PersonBones.Hand(side)] + whole[PersonBones.Hand(side)] * frame.palm[side];

    public Vector3 BarAt(int side, float round) => at[PersonBones.Hand(side)] + whole[PersonBones.Hand(side)] * (frame.bar[side] + frame.faces[side] * round);

    public Vector3 PalmFacing(int side) => whole[PersonBones.Hand(side)] * frame.faces[side];

    public Vector3 Bend(int upper, int lower, int end) => at[lower] - (at[upper] + at[end]) * 0.5f;

    public static Vector3 Middle(Vector3 from, Vector3 to, float a, float b, Vector3 pole, out Vector3 end)
    {
        var way = to - from;
        float far = Mathf.Max(way.magnitude, 1e-5f), d = Mathf.Min(far, (a + b) * MostStretched);
        var u = way / far;
        float along = (a * a - b * b + d * d) / (2f * d), out_ = Mathf.Sqrt(Mathf.Max(a * a - along * along, 0f));
        var p = Vector3.ProjectOnPlane(pole, u);
        if (p.sqrMagnitude < 1e-10f) p = Vector3.ProjectOnPlane(Vector3.down + Vector3.back * 0.01f, u);
        end = from + u * d;
        return from + u * along + p.normalized * out_;
    }

    public void Limb(int upper, int lower, int end, Vector3 to, Vector3 pole, Quaternion? endWhole = null)
    {
        Reached(upper, lower, end, to, pole, endWhole);
        SolveBelow(upper);
    }

    void Reached(int upper, int lower, int end, Vector3 to, Vector3 pole, Quaternion? endWhole)
    {
        var keeps = endWhole ?? whole[end];
        var mid = Middle(at[upper], to, frame.Apart(upper, lower), frame.Apart(lower, end), pole, out var reached);
        var a = Quaternion.FromToRotation(at[lower] - at[upper], mid - at[upper]) * whole[upper];
        var fore = a * turned[lower];
        fore = Quaternion.FromToRotation(fore * (frame.joints[end] - frame.joints[lower]), reached - mid) * fore;
        Put(upper, a);
        whole[upper] = a;
        turned[lower] = PersonTurns.Undone(a) * fore;
        turned[end] = PersonTurns.Undone(fore) * keeps;
    }

    void Put(int bone, Quaternion wholly) => turned[bone] = PersonTurns.Undone(whole[PersonBones.Parents[bone]]) * wholly;

    public void Leg(int side, Vector3 ankle, Vector3 knee, Quaternion? foot = null) => Limb(PersonBones.Thigh(side), PersonBones.Shin(side), PersonBones.Foot(side), ankle, knee, foot);

    public void Arm(int side, Vector3 wrist, Vector3 elbow, Quaternion? hand = null)
    {
        int upper = PersonBones.UpperArm(side), lower = PersonBones.LowerArm(side), end = PersonBones.Hand(side);
        if (!hand.HasValue)
        {
            Limb(upper, lower, end, wrist, elbow);
            return;
        }
        Reached(upper, lower, end, wrist, elbow, hand);
        if (turnedSince) Solve();
        else
        {
            SolveOne(upper);
            SolveOne(lower);
            SolveOne(end);
        }
        var along = (at[end] - at[lower]).normalized;
        float twist = PersonTurns.TwistAbout(PersonTurns.Whole(whole[end] * PersonTurns.Undone(whole[lower])), along);
        var fore = PersonTurns.About(along, twist * LowerTwist) * whole[lower];
        var above = PersonTurns.About((at[lower] - at[upper]).normalized, twist * UpperTwist) * whole[upper];
        Put(upper, above);
        turned[lower] = PersonTurns.Undone(above) * fore;
        turned[end] = PersonTurns.Undone(fore) * hand.Value;
        SolveBelow(upper);
    }

    public float Short(int side, Vector3 wrist) => (wrist - at[PersonBones.UpperArm(side)]).magnitude - frame.ArmLength(side) * MostStretched;
}
