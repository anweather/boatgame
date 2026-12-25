using UnityEngine;

// A sailor's own body, as its own eyes see it (after crew-build's Arms): two arms, a trunk, two legs
// and feet, of plain round limbs. Each arm and each leg is solved with two-bone IK from the shoulder
// or the hip to wherever its hand or foot is: Sailor puts the hands on what they hold, or through a
// stroke, and the feet on the deck, the ground, or out behind in a kick. Out past a limb's length it
// stays straight and stretches, goofily, rather than let go of the oar. There is no head (the eyes are
// in it), only its shadow.
public class Arms : MonoBehaviour
{
    public const float UpperArm = ArmsAndLegs.UpperArm, Forearm = ArmsAndLegs.Forearm, Thigh = ArmsAndLegs.Thigh, Shin = ArmsAndLegs.Shin;

    public Material sleeve, skin;
    [Tooltip("With a head to see (another player's body), not only its shadow (your own).")]
    public bool wholeHead;

    readonly Transform[] upper = new Transform[2], lower = new Transform[2], hands = new Transform[2];
    readonly Transform[] thigh = new Transform[2], shin = new Transform[2], feet = new Transform[2];
    Transform trunk, head;

    public Transform Hand(int i) => hands[i];

    void Awake()
    {
        for (int i = 0; i < 2; i++)
        {
            string side = i == 0 ? "Left" : "Right";
            upper[i] = Limb($"{side} upper arm", PrimitiveType.Cylinder, sleeve, 0.085f, false);
            lower[i] = Limb($"{side} forearm", PrimitiveType.Cylinder, sleeve, 0.07f, false);
            hands[i] = Limb($"{side} hand", PrimitiveType.Sphere, skin, 1f, false);
            hands[i].localScale = new Vector3(0.08f, 0.05f, 0.11f);
            thigh[i] = Limb($"{side} thigh", PrimitiveType.Capsule, sleeve, 0.15f, true);
            shin[i] = Limb($"{side} shin", PrimitiveType.Capsule, sleeve, 0.11f, true);
            feet[i] = Limb($"{side} foot", PrimitiveType.Sphere, skin, 1f, true);
            feet[i].localScale = new Vector3(0.09f, 0.07f, 0.24f);
        }
        trunk = Limb("Trunk", PrimitiveType.Capsule, sleeve, 0.24f, true);
        head = Limb("Head", PrimitiveType.Sphere, skin, 0.22f, true);
        if (!wholeHead) head.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly;
        if (wholeHead) foreach (var r in GetComponentsInChildren<MeshRenderer>()) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
    }

    Transform Limb(string name, PrimitiveType type, Material m, float width, bool shadow)
    {
        var go = GameObject.CreatePrimitive(type);
        go.name = name;
        Destroy(go.GetComponent<Collider>());
        go.transform.SetParent(transform, false);
        go.transform.localScale = Vector3.one * width;
        var r = go.GetComponent<MeshRenderer>();
        if (m != null) r.sharedMaterial = m;
        r.shadowCastingMode = shadow ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off;
        return go.transform;
    }

    public void Show(bool on)
    {
        foreach (Transform part in transform) part.gameObject.SetActive(on);
    }

    public void Pose(Vector3 eyes, Quaternion body, Vector3 left, Vector3 right, Quaternion look)
    {
        for (int i = 0; i < 2; i++)
        {
            float s = ArmsAndLegs.Side(i);
            var shoulder = ArmsAndLegs.Shoulder(eyes, body, s);
            var hand = i == 0 ? left : right;
            var pole = ArmsAndLegs.ArmPole(body, s);
            var elbow = Joint(shoulder, hand, pole, UpperArm, Forearm);
            Bone(upper[i], shoulder, elbow);
            Bone(lower[i], elbow, hand);
            hands[i].SetPositionAndRotation(hand, Quaternion.LookRotation(hand - elbow, look * Vector3.up));
        }
    }

    public void Stand(Vector3 eyes, Quaternion body, Vector3 hips, Vector3 leftFoot, Vector3 rightFoot, Vector3 knees)
    {
        var neck = ArmsAndLegs.Neck(eyes, body);
        Bone(trunk, neck, hips);
        head.position = ArmsAndLegs.Head(eyes, body);
        var across = body * Vector3.right;
        for (int i = 0; i < 2; i++)
        {
            float s = ArmsAndLegs.Side(i);
            var hip = ArmsAndLegs.Hip(hips, across, s);
            var foot = i == 0 ? leftFoot : rightFoot;
            var knee = Joint(hip, foot, ArmsAndLegs.KneePole(knees, across, s), Thigh, Shin);
            Bone(thigh[i], hip, knee);
            Bone(shin[i], knee, foot);
            var toes = Vector3.ProjectOnPlane(foot - knee, body * Vector3.up);
            feet[i].SetPositionAndRotation(foot, Quaternion.LookRotation(toes.sqrMagnitude > 1e-4f ? Vector3.Slerp(toes.normalized, body * Vector3.forward, 0.6f) : body * Vector3.forward, body * Vector3.up));
        }
    }

    public static Vector3 Elbow(Vector3 shoulder, Vector3 hand, Vector3 pole) => ArmsAndLegs.Elbow(shoulder, hand, pole);

    public static Vector3 Joint(Vector3 from, Vector3 end, Vector3 pole, float a, float b) => ArmsAndLegs.Joint(from, end, pole, a, b);

    static void Bone(Transform t, Vector3 from, Vector3 to)
    {
        float length = ArmsAndLegs.BoneLength(from, to);
        t.position = ArmsAndLegs.BoneMiddle(from, to);
        t.rotation = ArmsAndLegs.BoneTurn(from, to, length);
        var s = t.localScale;
        t.localScale = new Vector3(s.x, length * 0.5f, s.z);
    }
}
