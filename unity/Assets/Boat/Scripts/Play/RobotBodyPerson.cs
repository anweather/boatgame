using System.Collections.Generic;
using UnityEngine;

// A player's body as one of the people (#149, -people; People, FingerSums): the sailor's own model on the robot's bones and motions, coloured by its palette with the crew's dye on what is dyed, its hands closed on what they hold, its eyes shut in sleep, and its far shape from afar.
public partial class RobotBody
{
    readonly Transform[][,] fingerBones = { new Transform[FingerSums.Fingers, FingerSums.Joints], new Transform[FingerSums.Fingers, FingerSums.Joints] };
    readonly Quaternion[][,] fingersOpen = { new Quaternion[FingerSums.Fingers, FingerSums.Joints], new Quaternion[FingerSums.Fingers, FingerSums.Joints] };
    readonly FingerSums.Hand[] handShape = new FingerSums.Hand[2];
    readonly Dictionary<int, FingerSums.Shut>[] shut = { new(), new() };
    readonly FingerSums.Shut[] shutNow = new FingerSums.Shut[2];
    readonly float[] closed = new float[2];
    readonly Grasp[] asked = new Grasp[2], grasped = new Grasp[2];
    readonly List<Material> looks = new();
    Material dyeLook;
    SkinnedMeshRenderer face, clothes, hatWorn, hairWorn;
    Renderer shade;
    Transform ownNeck;
    MeshRenderer shadeNeck;
    int blink = -1, smile = -1, seated = -1, underHat = -1;
    const float AtEase = 20f;

    public bool AsPerson { get; private set; }
    public PersonRow Figure { get; private set; }
    Texture2D colours;

    static readonly string[] FingerNames = { "Thumb", "Index", "Middle", "Ring", "Little" }, JointNames = { "Proximal", "Intermediate", "Distal" };

    float Tall => AsPerson ? PlayerFigures.Eyes(Figure.model) : EyeHeight;

    float SoleUnder => laying != null ? build.ankle : FootOverSole;

    float SeatLowest => AsPerson ? PlayerFigures.Seat(Figure.model) : SeatedHipsLowest;

    public void GraspsHandle(int hand, Handle h, Vector3 across)
    {
        steppedToAGrip |= BodyPose.StandsBackTo(h.grip, h.carried, AsPerson);
        if (!AsPerson) return;
        asked[hand] = Grasp.Bar(h.carried ? across : h.Along, Grasp.Thick(h.grip));
        askedOf[hand] = h;
    }

    public void GraspsLoose(int hand, int who, Vector3 from, Vector3 on)
    {
        var things = LooseThings.Instance;
        if (AsPerson && things != null && things.HandHolds(who, hand, from, out var along, out float round, out var middle)) asked[hand] = Grasp.Bar(along, round, middle - on);
    }

    public void GraspsRung(int hand, Vector3 across)
    {
        if (AsPerson) asked[hand] = Grasp.Bar(across, RungRound);
    }

    const float RungRound = 0.018f, RunsAhead = 0.14f;

    float Behind(float runs) => ownNeck != null ? back + RunsAhead * runs : back;

    public Vector3 GripAt(int i) => AsPerson && grasped[i].Holds && shutNow[i] != null && hand[i] != null ? hand[i].position + hand[i].rotation * (shutNow[i].centre - handShape[i].palm * grasped[i].round) : HandAt(i);

    void Become(RobotKit kit, bool own, int which, PersonRow row)
    {
        AsPerson = true;
        FingersFound();
        Figure = row;
        colours = kit.ColoursOf(row);
        var made = new Dictionary<string, Material>();
        SkinnedMeshRenderer far = null;
        var near = new List<Renderer>();
        foreach (var r in GetComponentsInChildren<SkinnedMeshRenderer>(true))
        {
            r.quality = SkinQuality.Bone4;
            var mats = r.sharedMaterials;
            for (int i = 0; i < mats.Length; i++) mats[i] = Look(mats[i], colours, which, made);
            r.sharedMaterials = mats;
            switch (r.name)
            {
                case "Far": far = r; break;
                case "Shade": shade = r; break;
                default: near.Add(r); break;
            }
            if (r.name == "Body") face = r;
            else if (r.name == "Clothes") clothes = r;
            else if (r.name == "Hat") hatWorn = r;
            else if (r.name == "Hair") hairWorn = r;
        }
        blink = ShapeOf(face, "Blink");
        smile = ShapeOf(face, "Smile");
        seated = ShapeOf(clothes, "Seated");
        underHat = ShapeOf(hairWorn, "UnderHat");
        if (shade != null)
        {
            shade.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly;
        }
        if (far != null)
        {
            if (own) far.gameObject.SetActive(false);
            else
            {
                Plain = null;
                SmallStandIns.Fade(gameObject, near.ToArray(), SmallLevels.FigureSize, PlayerFigures.NearTo, new Renderer[] { far }, SmallLevels.BodyPlainTo);
            }
        }
        if (own && neck != null)
        {
            ownNeck = neck;
            ownNeck.localScale = Vector3.one * 0.001f;
            if (head != null) shadeNeck = NeckOfTheShadow();
        }
        HatOn(true);
        Enliven(kit, which);
    }

    Material Look(Material was, Texture2D colours, int which, Dictionary<string, Material> made)
    {
        if (was == null) return null;
        if (made.TryGetValue(was.name, out var m)) return m;
        m = PeopleLooks.Of(was, colours, which);
        if (PersonPart.Dyed(was.name)) dyeLook = m;
        made[was.name] = m;
        looks.Add(m);
        return m;
    }

    static int ShapeOf(SkinnedMeshRenderer r, string shape) => r != null && r.sharedMesh != null ? r.sharedMesh.GetBlendShapeIndex(shape) : -1;

    static void Shape(SkinnedMeshRenderer r, int shape, float by)
    {
        if (r != null && shape >= 0 && Mathf.Abs(r.GetBlendShapeWeight(shape) - by) > 0.1f) r.SetBlendShapeWeight(shape, by);
    }

    void HatOn(bool on)
    {
        bool seen = ownHead == null || HeadShown;
        if (hatWorn != null) hatWorn.enabled = on && seen;
        if (hairWorn != null) hairWorn.enabled = seen;
        if (shade != null) shade.enabled = !seen;
        if (shadeNeck != null) shadeNeck.enabled = !seen;
        Shape(hairWorn, underHat, on ? 100f : 0f);
    }

    void FingersFound()
    {
        for (int i = 0; i < 2; i++)
        {
            if (hand[i] == null) continue;
            var back = Quaternion.Inverse(hand[i].rotation);
            var at = new Vector3[FingerSums.Fingers, FingerSums.Joints + 1];
            bool whole = true;
            for (int f = 0; f < FingerSums.Fingers; f++)
            {
                for (int j = 0; j < FingerSums.Joints; j++)
                {
                    var bone = Bone((i == 0 ? "Left" : "Right") + FingerNames[f] + JointNames[j]);
                    fingerBones[i][f, j] = bone;
                    if (bone == null) { whole = false; continue; }
                    fingersOpen[i][f, j] = back * bone.rotation;
                    at[f, j] = back * (bone.position - hand[i].position);
                }
                at[f, FingerSums.Joints] = FingerSums.Tip(at[f, 1], at[f, 2]);
            }
            handShape[i] = whole ? new FingerSums.Hand(at, i) : null;
        }
    }

    Transform Bone(string name) => animator.GetBoneTransform((HumanBodyBones)System.Enum.Parse(typeof(HumanBodyBones), name));

    FingerSums.Shut ShutOn(int i) => ShutOn(i, grasped[i].round, grasped[i].kind == Grasp.Kind.Round);

    FingerSums.Shut ShutOn(int i, float round, bool ball)
    {
        int key = Mathf.RoundToInt(round * 1000f) * 2 + (ball ? 1 : 0);
        if (!shut[i].TryGetValue(key, out var s)) shut[i][key] = s = FingerSums.Close(handShape[i], round, ball);
        return s;
    }

    bool HoldsBar(int i, Vector3 at, Vector3 bend, float side)
    {
        if (!AsPerson || handShape[i] == null || grasped[i].kind != Grasp.Kind.Bar || upperArm[i] == null || lowerArm[i] == null) return false;
        shutNow[i] = ShutOn(i);
        var into = grasped[i].into;
        at += into;
        var toward = into.sqrMagnitude > 1e-6f ? into.normalized : (-transform.up * 0.6f + transform.forward * 0.45f - transform.right * (side * 0.3f)).normalized;
        var forearm = at - Vector3.Lerp(upperArm[i].position, at + bend * 0.3f, 0.5f);
        var turn = Quaternion.identity;
        for (int k = 0; k < 3; k++)
        {
            turn = FingerSums.OnBar(handShape[i], forearm.normalized, grasped[i].along, toward);
            Reach(upperArm[i], lowerArm[i], hand[i], at - turn * shutNow[i].centre, bend);
            forearm = hand[i].position - lowerArm[i].position;
        }
        var along = forearm.normalized;
        var over = turn * Quaternion.Inverse(hand[i].rotation);
        float twist = 2f * Mathf.Atan2(over.x * along.x + over.y * along.y + over.z * along.z, over.w) * Mathf.Rad2Deg;
        lowerArm[i].rotation = Quaternion.AngleAxis(Mathf.DeltaAngle(0f, twist) * TwistShared, along) * lowerArm[i].rotation;
        hand[i].rotation = turn;
        return true;
    }

    public Vector3 HandOn(int i, Handle h, Vector3 shoulder, bool ropeToTheHand)
    {
        if (!AsPerson || handShape[i] == null) return h.HandAt(shoulder, ArmLength(i) * 0.95f, false, ropeToTheHand);
        return h.HandOf(shoulder, BodyPose.GripReach(ArmLength(i), FingerSums.Adds(handShape[i], ShutOn(i, Grasp.Thick(h.grip), false))), BodyPose.ShoulderGives);
    }

    void ShoulderGives(int i, Vector3 at, Vector3 bend, float side)
    {
        if (heldOf[i] == null || heldOf[i].carried || broughtForward[i]) return;
        var given = Vector3.zero;
        for (int k = 0; k < 4; k++)
        {
            var off = at - GripAt(i);
            if (off.magnitude < OnTheGrip) return;
            if (!broughtForward[i]) (shoulderLay[i], broughtForward[i]) = (upperArm[i].localPosition, true);
            var more = BodyPose.ShoulderGiven(given, off);
            upperArm[i].position += more - given;
            given = more;
            HoldsBar(i, at, bend, side);
        }
    }

    const float OnTheGrip = 0.002f;

    const float TwistShared = 0.55f, KneeRound = 0.062f, UnderTheKnee = 0.05f;

    Vector3? OnTheKnee(int i)
    {
        if (!AsPerson || resting != Rest.Pose.Sitting || lowerLeg[i] == null || foot[i] == null) return null;
        var shin = (foot[i].position - lowerLeg[i].position).normalized;
        grasped[i] = Grasp.Bar(shin, KneeRound);
        return lowerLeg[i].position + shin * UnderTheKnee;
    }

    void LieCloth()
    {
        if (seated < 0 || upperLeg[0] == null || upperLeg[1] == null) return;
        float raised = 0f;
        for (int i = 0; i < 2; i++) raised += 0.5f * Vector3.Angle(-hips.up, lowerLeg[i].position - upperLeg[i].position);
        Shape(clothes, seated, Mathf.Clamp01((raised - ClothLiesFrom) / (90f - ClothLiesFrom)) * 100f);
    }

    const float ClothLiesFrom = 30f;

    void CloseFingers()
    {
        LieCloth();
        for (int i = 0; i < 2; i++)
        {
            if (handShape[i] == null) continue;
            bool gesturing = gestures[i].on;
            closed[i] = PlayerFigures.Closing(closed[i], grasped[i].Holds || gesturing, GameClock.Step);
            if (gesturing)
            {
                FingersOfGesture(i, closed[i]);
                continue;
            }
            if (grasped[i].Holds) shutNow[i] = ShutOn(i);
            if (closed[i] <= 0f || shutNow[i] == null) continue;
            for (int f = 0; f < FingerSums.Fingers; f++)
                for (int j = 0; j < FingerSums.Joints; j++)
                {
                    var bone = fingerBones[i][f, j];
                    var to = hand[i].rotation * shutNow[i].turns[f, j] * fingersOpen[i][f, j];
                    bone.rotation = closed[i] >= 1f ? to : Quaternion.Slerp(bone.rotation, to, closed[i]);
                }
        }
    }

    void Settled()
    {
        bool lies = resting == Rest.Pose.Lying;
        HatOn(!lies);
        for (int i = 0; i < 2; i++) (heldOf[i], askedOf[i]) = (hands[i].HasValue ? askedOf[i] : null, null);
        if (laying != null) return;
        Shape(face, blink, lies ? 100f : 0f);
        Shape(face, smile, AtEase);
    }

    void OnePersonLess()
    {
        foreach (var m in looks) if (m != null) Destroy(m);
        looks.Clear();
        if (colours != null) Destroy(colours);
        Leave();
    }
}
