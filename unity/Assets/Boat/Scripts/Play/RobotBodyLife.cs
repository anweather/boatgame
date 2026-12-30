using System.Collections.Generic;
using UnityEngine;

// What makes a player's person alive (#149; the sums are Boat.People's): each frame, once the body is laid and its hands closed, what the game knows of the sailor is told to PersonLaying, which gives back every bone's turn and the face, and those are put on the model; and the way down on a knee to a low grip (LowGrip). The same on every machine, from what each already sees; nothing is sent.
public partial class RobotBody
{
    static readonly List<RobotBody> people = new();
    static readonly float[] ways = { 0f, 45f, 90f, 135f, 180f, 225f, 270f, 315f };
    static readonly Quaternion[] wholes = new Quaternion[PersonBones.Count];

    readonly Transform[] bones = new Transform[PersonBones.Count];
    readonly Quaternion[] rests = new Quaternion[PersonBones.Count];
    readonly BodyKnown known = new();
    readonly VoiceEar ear = new();
    readonly Handle[] askedOf = new Handle[2], heldOf = new Handle[2];
    readonly Vector3[] handWas = new Vector3[2];
    readonly float[] pulls = new float[2];
    readonly float[] tellsFor = new float[BodySays.Tells];
    readonly Vector3?[] tellsAt = new Vector3?[BodySays.Tells];
    readonly int[] faceShapes = new int[PersonFace.Count], hairShapes = new int[PersonFace.Count];
    PersonLaying laying;
    LowGrip.Build build;
    float posedPitch, spent, wet, loudNow, down, sunFor, crestFor, crestWas, nextLook;
    Vector3 crestAt;
    float bends;
    bool headFirstNow;

    const float Alive = 60f, NearBy = 12f, InSight = 25f, Dries = 90f, CrestFar = 14f, CrestLeast = 1.8f, CrestGreat = 3.2f, PullLeast = 0.12f, PullFull = 0.5f, SunLow = 15f, SunWithin = 35f, SunAfter = 3f, PointFar = 12f, LooksEvery = 0.2f;

    public System.Func<float> Voice { get; set; }

    Vector3 EyesSeen => head != null && laying != null ? head.position + head.rotation * Quaternion.Inverse(rests[PersonBones.Head]) * laying.Pose.frame.markAt[(int)BodyMark.Eye] : transform.position + Vector3.up * Tall;

    public static float Leans(RobotBody body, float shoulderHigh, float handHigh, float reach) => body != null && body.AsPerson ? LowGrip.Lower(shoulderHigh, handHigh, reach) : Grips.Lean(shoulderHigh, handHigh, reach);

    public static float RoomFromABeam(RobotBody body, float stands, float faces) => body != null && body.AsPerson ? LowGrip.RoomFromABeam(body.build, body.posedEyes.y - body.transform.position.y, stands, body.down, faces) : stands;

    public void Tell(BodyTell what, float seconds, Vector3? where = null)
    {
        tellsFor[(int)what] = seconds;
        tellsAt[(int)what] = where;
    }

    void Enliven(RobotKit kit, int which)
    {
        var frame = kit.FrameOf(Figure.model);
        if (frame == null || kit.Moves["Stand"] == null) return;
        var back = Quaternion.Inverse(transform.rotation);
        var named = new Dictionary<string, Transform>();
        foreach (var t in GetComponentsInChildren<Transform>(true)) named[t.name] = t;
        for (int b = 0; b < bones.Length; b++)
        {
            if (!named.TryGetValue(PersonBones.Names[b], out bones[b])) return;
            rests[b] = back * bones[b].rotation;
        }
        build = new LowGrip.Build(frame.joints[PersonBones.Thigh(0)].y, frame.Apart(PersonBones.Thigh(0), PersonBones.Shin(0)), frame.Apart(PersonBones.Shin(0), PersonBones.Foot(0)), frame.Ankle(0), frame.EyeHeight, frame.EyeAt.z - frame.joints[PersonBones.Thigh(0)].z);
        for (int f = 0; f < PersonFace.Count; f++)
        {
            faceShapes[f] = ShapeOf(face, PersonFace.Names[f]);
            hairShapes[f] = ShapeOf(hairWorn, PersonFace.Names[f]);
        }
        foreach (var r in new[] { face, hairWorn, hatWorn })
            for (int n = 0; n < PeopleRows.FaceNumbers.Length; n++) Shape(r, ShapeOf(r, PeopleRows.FaceNumbers[n]), kit.Rows.FaceMoved(Figure, n) * 100f);
        laying = new PersonLaying(frame, kit.Moves, which * 7919 + 17);
        people.Add(this);
    }

    void Leave() => people.Remove(this);

    void LayPerson()
    {
        if (laying == null) return;
        float dt = GameClock.Step;
        var cam = Camera.main;
        if (cam != null && ownHead == null && (cam.transform.position - transform.position).sqrMagnitude > Alive * Alive) return;
        Know(dt);
        var back = Quaternion.Inverse(transform.rotation);
        for (int b = 0; b < bones.Length; b++) wholes[b] = back * bones[b].rotation * Quaternion.Inverse(rests[b]);
        var frame = laying.Pose.frame;
        var hipsMoved = back * (hips.position - transform.position) - frame.joints[PersonBones.Hips];
        bool free = !swims && !headFirstNow && resting == Rest.Pose.Up && stride <= 0.01f && pace < 0.15f && DeckUnder == null && known.leftFree && known.rightFree;
        loudNow = ear.Step(Voice?.Invoke() ?? 0f, dt);
        laying.Lay(wholes, hipsMoved, known, free, new Vector2(0f, resting == Rest.Pose.Lying ? 0f : -posedPitch * Mathf.Deg2Rad), loudNow, dt);
        hips.position = transform.position + transform.rotation * (laying.Pose.hips + frame.joints[PersonBones.Hips]);
        for (int b = 0; b < bones.Length; b++) bones[b].rotation = transform.rotation * laying.Pose.whole[b] * rests[b];
        if (resting == Rest.Pose.Lying) laying.Face[(int)FaceShape.Blink] = 1f;
        for (int f = 0; f < PersonFace.Count; f++)
        {
            Shape(face, faceShapes[f], laying.Face[f] * 100f);
            Shape(hairWorn, hairShapes[f], laying.Face[f] * 100f);
        }
    }

    Vector3 InBody(Vector3 world) => Quaternion.Inverse(transform.rotation) * (world - transform.position);

    void Know(float dt)
    {
        known.Clear();
        bool still = swims || headFirstNow || resting == Rest.Pose.Lying;
        known.leftFree = !hands[0].HasValue && !still;
        known.rightFree = !hands[1].HasValue && !still;
        known.seated = resting == Rest.Pose.Sitting;
        for (int t = 0; t < tellsFor.Length; t++)
            if ((tellsFor[t] -= dt) > 0f) known.Is((BodyTell)t, 1f, tellsAt[t].HasValue ? InBody(tellsAt[t].Value) : null);
        Pulled(dt);
        spent = BodyKnown.Spent(spent, pace, swims && moving > 0.3f, dt);
        known.Is(BodyTell.OutOfBreath, BodyKnown.Winded(spent, pace));
        wet = swims ? 1f : Mathf.MoveTowards(wet, 0f, dt / Dries);
        var here = transform.position;
        known.Is(BodyTell.Cold, BodyKnown.Chill(Warmth.Air(new Vector2(here.x, here.z), Warmth.HomeHour), wet));
        if (DeckUnder != null)
        {
            known.Is(BodyTell.Gust, BodyKnown.Tilted(Vector3.Angle(DeckUnder.up, Vector3.up)));
            Crest(dt);
        }
        if (resting == Rest.Pose.Sitting && GameClock.Speed > 1f) known.Is(BodyTell.Asleep, 1f);
        if (hands[0].HasValue && hands[1].HasValue && !grasped[0].Holds && !grasped[1].Holds && hands[0].Value.y > posedEyes.y && hands[1].Value.y > posedEyes.y) known.Is(BodyTell.Cheering, 1f);
        Sun(dt);
        Others();
    }

    void Pulled(float dt)
    {
        float most = 0f;
        for (int i = 0; i < 2; i++)
        {
            var at = hands[i].HasValue ? InBody(hands[i].Value) : Vector3.zero;
            float speed = dt > 1e-5f && handWas[i] != Vector3.zero && at != Vector3.zero ? (handWas[i].z - at.z) / dt : 0f;
            handWas[i] = at;
            pulls[i] = Mathf.Lerp(pulls[i], speed < 4f ? speed : 0f, 1f - Mathf.Exp(-dt / 0.1f));
            if (heldOf[i] != null && !heldOf[i].carried && heldOf[i].grip is Grip.Oar or Grip.Sheet or Grip.Halyard or Grip.Anchor or Grip.Rowing) most = Mathf.Max(most, pulls[i]);
        }
        known.Is(BodyTell.Hauling, Mathf.InverseLerp(PullLeast, PullFull, most));
    }

    void Crest(float dt)
    {
        crestFor -= dt;
        if (GameClock.Reached(nextLook))
        {
            nextLook = GameClock.Time + LooksEvery;
            var sea = SeaInScene.Handed;
            float over = 0f, level = sea.Here ? sea.HeightAt(transform.position) : 0f;
            for (int i = 0; sea.Here && i < ways.Length; i++)
            {
                var at = transform.position + Quaternion.Euler(0f, ways[i], 0f) * Vector3.forward * CrestFar;
                float h = sea.HeightAt(at) - level;
                if (h <= over) continue;
                over = h;
                at.y = level + h;
                crestAt = at;
            }
            if (over > CrestLeast && over >= crestWas) crestFor = 1f;
            crestWas = over;
        }
        if (crestFor > 0f) known.Is(BodyTell.GreatWave, Mathf.InverseLerp(CrestLeast, CrestGreat, crestWas), InBody(crestAt));
    }

    void Sun(float dt)
    {
        var sun = RenderSettings.sun;
        bool low = false;
        if (sun != null && sun.enabled && sun.intensity > 0.2f)
        {
            var to = -sun.transform.forward;
            low = to.y > 0f && Mathf.Asin(to.y) * Mathf.Rad2Deg < SunLow && Vector3.Angle(to, posedFacing * Vector3.forward) < SunWithin;
        }
        sunFor = low ? sunFor + dt : 0f;
        if (sunFor > SunAfter) known.Is(BodyTell.SunInEyes, 1f);
    }

    void Others()
    {
        float nearest = NearBy;
        foreach (var o in people)
        {
            if (o == this || o == null) continue;
            var eyes = o.EyesSeen;
            float far = (eyes - posedEyes).magnitude;
            if (far > InSight) continue;
            if (o.swims && DeckUnder != null) known.Is(BodyTell.MateInWater, 1f, InBody(eyes));
            if (far > NearBy) continue;
            if (o.loudNow > 0.05f && far < nearest)
            {
                nearest = far;
                known.Is(BodyTell.SomeoneSpeaks, BodyKnown.Heard(far, o.loudNow), InBody(eyes));
            }
            for (int i = 0; i < 2; i++)
            {
                if (!o.hands[i].HasValue || o.grasped[i].Holds) continue;
                var arm = o.hands[i].Value - o.UpperArmAt(i);
                if (Mathf.Abs(arm.normalized.y) < 0.7f) known.Is(BodyTell.PointedAt, 1f, InBody(o.UpperArmAt(i) + arm.normalized * PointFar));
            }
        }
    }

    public void BendsTo(float share) => bends = share;

    void GetDown()
    {
        if (laying == null) return;
        float gripHigh = float.PositiveInfinity, floor = transform.position.y;
        int side = 1;
        var sway = Vector3.zero;
        int oars = 0;
        for (int i = 0; i < 2; i++)
        {
            var h = heldOf[i];
            if (h == null || h.carried || !hands[i].HasValue) continue;
            if (hands[i].Value.y - floor < gripHigh) (gripHigh, side) = (hands[i].Value.y - floor, i);
            if (h.grip != Grip.Oar) continue;
            sway += h.Sway();
            oars++;
        }
        if (bends > 0f && oars == 0) gripHigh = Mathf.Min(gripHigh, Mathf.Lerp(LowGrip.NoneAbove, LowGrip.AllBelow, bends));
        down = LowGrip.Eased(down, float.IsInfinity(gripHigh) ? 0f : LowGrip.Share(gripHigh), GameClock.Step);
        if (down <= 0f) return;
        if (oars > 0) sway /= oars;
        var ahead = posedFacing * Vector3.forward;
        float swung = Vector3.Dot(sway, ahead), eyesHigh = posedEyes.y - floor;
        var from = posedEyes - ahead * swung;
        from.y = floor;
        var s = oars > 0 ? LowGrip.Rower(build, eyesHigh, swung) : LowGrip.OnDeck(build, eyesHigh, side, DeckAhead(from, side));
        var was = (upperLeg[0].position + upperLeg[1].position) * 0.5f;
        Vector3 left = foot[0].position, right = foot[1].position;
        hips.position += (from + posedFacing * s.hips - was) * down;
        spine.rotation = Quaternion.Slerp(spine.rotation, transform.rotation * Quaternion.AngleAxis(s.lean, Vector3.right) * rests[PersonBones.Spine], down);
        for (int i = 0; i < 2; i++)
        {
            var to = Vector3.Lerp(i == 0 ? left : right, OverBeams(from + posedFacing * s.Ankle(i)), down);
            Reach(upperLeg[i], lowerLeg[i], foot[i], to, Vector3.Slerp(ahead, posedFacing * s.Knee(i).normalized, down));
            foot[i].rotation = Quaternion.Slerp(foot[i].rotation, posedFacing * Quaternion.AngleAxis(s.Foot(i), Vector3.right) * rests[PersonBones.Foot(i)], down);
        }
        var up = Quaternion.AngleAxis(-s.headUp * 0.5f * down, transform.right);
        if (neck != null) neck.rotation = up * neck.rotation;
        if (head != null) head.rotation = up * head.rotation;
        HeadLeanedBy *= 1f - down;
    }
}
