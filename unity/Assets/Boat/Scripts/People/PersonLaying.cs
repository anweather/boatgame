using UnityEngine;

// A person's body each frame, laid over the pose the game already gives it (walking, rowing, sitting, holding): the move over the bones it is a move of and may have, the breath, the sway, the head and the eyes; then what holds stays held and what stands stays standing. A move never has an arm whose hand holds something, nor the legs and hips of a body that walks, sits, kneels or swims; there its back and head bend by as much as the move bends them from standing at ease.
public sealed class PersonLaying
{
    public const float Eases = 0.35f, LetsGo = 0.12f;

    readonly PersonMoves moves;
    readonly MoveNow still = new();
    readonly MovePlayer player = new();
    readonly float[] has = new float[6];
    readonly float pace;
    float share;
    string playing;

    public PersonPose Pose { get; }
    public PersonLife Life { get; }
    public PersonFeelings Feelings { get; } = new();
    public BodySays Says { get; }
    public float[] Face { get; } = new float[PersonFace.Count];
    readonly float[] felt = new float[PersonFace.InMoves];

    public string Playing => share > 0f ? playing : null;

    public PersonLaying(PersonFrame frame, PersonMoves moves, int seed)
    {
        this.moves = moves;
        Pose = new PersonPose(frame);
        Life = new PersonLife(seed);
        Says = new BodySays(seed);
        pace = 0.92f + 0.15f * Seeded.Unit(seed, 77);
        moves["Stand"].At(0f, still);
    }

    public float Has(LimbGroup g) => has[(int)g];

    public Vector2 WayTo(Vector3 inBody)
    {
        var d = inBody - Pose.EyesAt;
        return new Vector2(Mathf.Atan2(-d.x, d.z), Mathf.Atan2(d.y, Mathf.Sqrt(d.x * d.x + d.z * d.z)));
    }

    public void Lay(Quaternion[] wholes, Vector3 hips, BodyKnown known, bool standsFree, Vector2 looks, float loud, float dt)
    {
        Pose.FromWhole(wholes, hips);
        Says.Step(known, dt, Feelings);
        Feelings.Step(dt);
        Choose(standsFree, known, dt);
        Vector3 leftWrist = Pose.at[PersonBones.Hand(0)], rightWrist = Pose.at[PersonBones.Hand(1)], leftElbow = Elbow(0), rightElbow = Elbow(1);
        Quaternion leftHand = Pose.whole[PersonBones.Hand(0)], rightHand = Pose.whole[PersonBones.Hand(1)];
        if (share > 0f) Over();
        Life.Step(dt, Says.Gaze is { } at ? WayTo(at) : looks, loud);
        Life.Lay(Pose, standsFree && Has(LimbGroup.Legs) <= 0f);
        if (Says.Tremble != 0f)
        {
            Pose.Turn(PersonBones.Head, PersonTurns.About(Vector3.down, Says.Tremble));
            Pose.Turn(PersonBones.UpperChest, PersonTurns.About(Vector3.down, -Says.Tremble * 0.5f));
            Pose.Solve();
        }
        if (share > 0f && Has(LimbGroup.LeftArm) > 0.99f && share > 0.99f) player.Reach(Pose, true, false);
        if (share > 0f && Has(LimbGroup.RightArm) > 0.99f && share > 0.99f) player.Reach(Pose, false, true);
        if (!known.leftFree) Pose.Limb(PersonBones.UpperArm(0), PersonBones.LowerArm(0), PersonBones.Hand(0), leftWrist, leftElbow, leftHand);
        if (!known.rightFree) Pose.Limb(PersonBones.UpperArm(1), PersonBones.LowerArm(1), PersonBones.Hand(1), rightWrist, rightElbow, rightHand);
        for (int i = 0; i < felt.Length; i++) felt[i] = Feelings.Felt[i] + (share > 0f ? player.Now.face[i] * share : 0f);
        PersonFace.Together(felt, share > 0f ? player.Now.gaze * share : Vector2.zero, Life, Face);
    }

    Vector3 Elbow(int side) => Pose.Bend(PersonBones.UpperArm(side), PersonBones.LowerArm(side), PersonBones.Hand(side));

    void Choose(bool standsFree, BodyKnown known, float dt)
    {
        var want = Says.Move != null ? moves[Says.Move] : null;
        if (want != null && (want.name != playing || share <= 0f))
        {
            player.Play(want, share > 0f ? Eases * 1.4f : 0f, 0f, pace);
            playing = want.name;
        }
        share = Mathf.MoveTowards(share, want != null ? Says.MoveShare : 0f, dt / Eases);
        if (share > 0f) player.Step(dt);
        for (int g = 0; g < has.Length; g++)
        {
            var group = (LimbGroup)g;
            bool may = player.Move != null && player.Move.Owns(group) && group switch
            {
                LimbGroup.LeftArm => known.leftFree,
                LimbGroup.RightArm => known.rightFree,
                LimbGroup.Hips or LimbGroup.Legs => standsFree && share > 0f && Says.MoveShare >= 0.99f,
                _ => true,
            };
            has[g] = Mathf.MoveTowards(has[g], may ? 1f : 0f, dt / (may ? Eases : LetsGo));
        }
        bool feet = has[(int)LimbGroup.Hips] > 0f || has[(int)LimbGroup.Legs] > 0f;
        if (feet) has[(int)LimbGroup.Hips] = has[(int)LimbGroup.Legs] = Mathf.Max(has[(int)LimbGroup.Hips], has[(int)LimbGroup.Legs]);
        wholly = standsFree ? Mathf.MoveTowards(wholly, 1f, dt / Eases) : Mathf.MoveTowards(wholly, 0f, dt / LetsGo);
    }

    float wholly;

    void Over()
    {
        var now = player.Now;
        for (int b = 0; b < PersonBones.Count; b++)
        {
            var g = PersonBones.Groups[b];
            float w = has[(int)g] * share;
            if (w <= 0f) continue;
            if (g == LimbGroup.Trunk || g == LimbGroup.Head)
            {
                var more = PersonTurns.Mix(Quaternion.identity, PersonTurns.Undone(still.turned[b]) * now.turned[b], w);
                var bent = Pose.turned[b] * more;
                Pose.turned[b] = g == LimbGroup.Head || wholly <= 0f ? bent : PersonTurns.Mix(bent, PersonTurns.Mix(Pose.turned[b], now.turned[b], w), wholly);
            }
            else Pose.turned[b] = PersonTurns.Mix(Pose.turned[b], now.turned[b], w);
        }
        Pose.hips = Vector3.Lerp(Pose.hips, now.hips * Pose.frame.hip, has[(int)LimbGroup.Hips] * share);
        Pose.Solve();
    }
}
