using UnityEngine;

// One of a place's people as a whole living body (#149), for those near enough to see their faces: what VillageLife says they do laid on their own bones, eased from the act before, the head and eyes to whoever they look at, breath, blinks and a mouth that moves while they speak. Give it the clock; it keeps only what eases (the eyes, the lids, the mouth), so two machines show the same acts and differ by no more than a blink.
public sealed class LiveBody
{
    public const float NearPlayer = 4.5f, Forgets = 9f, GreetsAgain = 90f, GreetSeconds = 2.4f, WatchesFor = 5f;

    public readonly LivePerson who;
    public readonly PersonPose pose;
    public readonly float[] face = new float[PersonFace.Count];
    readonly PersonActing acting;
    readonly PersonPose before;
    readonly PersonLife life;
    readonly WayBody way;
    readonly float[] felt = new float[PersonFace.InMoves];
    readonly int seed;
    public bool makesWay;
    float met = -1000f, greeted = -1000f;
    bool near;

    public LiveNow Now { get; private set; }

    public bool Greets { get; private set; }

    public bool Watches { get; private set; }

    public LiveBody(LivePerson who, PersonActing acting, int seed)
    {
        this.who = who;
        this.acting = acting;
        this.seed = unchecked(seed * 31 + who.index);
        pose = new PersonPose(who.frame);
        before = new PersonPose(who.frame);
        life = new PersonLife(this.seed);
        way = new WayBody(who.frame, acting);
    }

    public static float Loud(int seed, float t)
    {
        const float syllable = 0.19f;
        int k = Mathf.FloorToInt(t / syllable), phrase = k / 9;
        if (k % 9 >= 5 + (int)(Seeded.Unit(seed, phrase, 1) * 4f)) return 0f;
        float u = t / syllable - k;
        return (0.45f + 0.55f * Seeded.Unit(seed, k, 2)) * Mathf.Sin(Mathf.PI * u);
    }

    PersonAct Welcome(PersonAct a) => a.posture switch { Posture.Seat => PersonActs.Of("greeting, on a seat"), Posture.Floor => PersonActs.Of("greeting, on the ground"), Posture.Stand => PersonActs.Of("greeting, standing"), _ => null };

    static readonly int[] bending = { PersonBones.Spine, PersonBones.Chest };

    void Bend(Vector2 by)
    {
        foreach (int b in bending) pose.Turn(b, PersonTurns.About(Vector3.right, by.x * 0.5f) * PersonTurns.About(Vector3.forward, by.y * 0.5f));
        pose.Solve();
    }

    void Moods(LiveNow n)
    {
        if (n.feels <= 0f) return;
        felt[(int)FaceShape.Listening] = felt[(int)FaceShape.Stern] = 0f;
        felt[(int)n.mood] = Mathf.Max(felt[(int)n.mood], n.feels);
    }

    void Meets(Vector3 at, float t, Vector3? player)
    {
        float far = player is { } p ? new Vector2(p.x - at.x, p.z - at.z).magnitude : float.PositiveInfinity;
        if (!near && far < NearPlayer)
        {
            near = true;
            met = t;
            if (t - greeted > GreetsAgain) greeted = t;
        }
        else if (far > Forgets) near = false;
    }

    public bool Step(VillageLife village, float t, float dt, Vector3? player = null, WayAside aside = default, Vector3? child = null) => Step(WayBody.Now(village, who, t, aside), t, dt, player, null, aside, child);

    public bool Step(LiveNow n, float t, float dt, Vector3? player = null, float? voice = null, WayAside aside = default, Vector3? child = null)
    {
        Now = n;
        if (!n.seen) return false;
        if (makesWay || n.Abed) player = null;
        if (n.Abed) (n.looks, aside, child) = (null, default, null);
        Meets(n.at, t, player);
        acting.Lay(pose, n.act, n.actTime, n.seat);
        if (n.share < 1f && n.was != null)
        {
            acting.Lay(before, n.was, n.wasTime, n.wasSeat);
            acting.Between(pose, before, n.share);
        }
        if (n.bends != Vector2.zero) Bend(n.bends);
        float since = t - greeted;
        Greets = voice == null && !n.walks && !n.act.atWork && since >= 0f && since < GreetSeconds + PersonActing.Eases;
        var welcome = Greets ? Welcome(n.act) : null;
        if (welcome != null)
        {
            acting.Lay(before, n.act, n.actTime, n.seat);
            acting.Lay(pose, welcome, since, n.seat);
            acting.Between(pose, before, Mathf.Clamp01(Mathf.Min(since, GreetSeconds + PersonActing.Eases - since) / PersonActing.Eases));
        }
        way.Lay(pose, n, aside, who.frame, child);
        if (n.reached > 0f) PersonReach.Lay(pose, Quaternion.Inverse(n.Turned) * (n.reaches - n.at), n.reached);
        bool shows = aside.sign != WaySign.None && WayBody.Sign(aside) > 0f;
        Watches = voice == null && near && t - met < WatchesFor && !n.walks || shows;
        var looks = shows ? aside.looks : Watches && player is { } seen ? seen : n.looks;
        var turn = Vector2.zero;
        if (looks is { } to)
        {
            var d = Quaternion.Inverse(n.Turned) * (to - n.at) - pose.EyesAt;
            turn = new Vector2(Mathf.Atan2(-d.x, d.z), Mathf.Atan2(d.y, Mathf.Sqrt(d.x * d.x + d.z * d.z)));
        }
        life.Step(dt, turn, voice ?? (n.speaks || aside.sign == WaySign.Mind && aside.signSince < 0.9f ? Loud(seed, t) : 0f));
        life.Lay(pose, false);
        acting.Face(welcome ?? n.act, welcome != null ? since : n.actTime, felt, out var gaze);
        Moods(n);
        if (Watches) felt[(int)FaceShape.Smile] = Mathf.Max(felt[(int)FaceShape.Smile], 0.6f);
        PersonFace.Together(felt, gaze, life, face);
        return true;
    }
}
