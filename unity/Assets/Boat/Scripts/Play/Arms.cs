using UnityEngine;

// A sailor's own body, as its own eyes see it (after crew-build's Arms): two arms, a trunk, two legs
// and feet, of plain round limbs. Each arm and each leg is solved with two-bone IK from the shoulder
// or the hip to wherever its hand or foot is: Sailor puts the hands on what they hold, or through a
// stroke, and the feet on the deck, the ground, or out behind in a kick. Out past a limb's length it
// stays straight and stretches, goofily, rather than let go of the oar. There is no head (the eyes are
// in it), only its shadow.
public class Arms : MonoBehaviour
{
    public const float UpperArm = 0.3f, Forearm = 0.29f, Thigh = 0.44f, Shin = 0.44f;

    public Material sleeve, skin;
    [Tooltip("With a head to see (another player's body), not only its shadow (your own).")]
    public bool wholeHead;

    readonly Transform[] upper = new Transform[2], lower = new Transform[2], hands = new Transform[2];
    readonly Transform[] thigh = new Transform[2], shin = new Transform[2], feet = new Transform[2];
    Transform trunk, head;

    /// <summary>The hands, for Sailor to put where they go.</summary>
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
        // (The head is only its shadow: the eyes are inside it.)
        head = Limb("Head", PrimitiveType.Sphere, skin, 0.22f, true);
        if (!wholeHead) head.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly;
        // (Another player's arms cast shadows too.)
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

    /// <summary>Lays both arms from the shoulders (under the eyes, turned with the body, not the head) to the hands.</summary>
    public void Pose(Vector3 eyes, Quaternion body, Vector3 left, Vector3 right, Quaternion look)
    {
        for (int i = 0; i < 2; i++)
        {
            float s = i == 0 ? -1f : 1f;
            var shoulder = eyes + body * new Vector3(s * 0.2f, -0.24f, -0.04f);
            var hand = i == 0 ? left : right;
            // The elbow bends down and out, as arms do.
            var pole = body * new Vector3(s * 0.6f, -1f, -0.3f);
            var elbow = Joint(shoulder, hand, pole, UpperArm, Forearm);
            Bone(upper[i], shoulder, elbow);
            Bone(lower[i], elbow, hand);
            hands[i].SetPositionAndRotation(hand, Quaternion.LookRotation(hand - elbow, look * Vector3.up));
        }
    }

    /// <summary>Lays the trunk from under the eyes to the hips, and both legs from the hips to the feet, the
    /// knees bending the way given (in the world).</summary>
    public void Stand(Vector3 eyes, Quaternion body, Vector3 hips, Vector3 leftFoot, Vector3 rightFoot, Vector3 knees)
    {
        // (The chest is behind the eyes, as it is: looking down you see past it to your legs.)
        var neck = eyes + body * new Vector3(0f, -0.22f, -0.17f);
        Bone(trunk, neck, hips);
        head.position = eyes + body * new Vector3(0f, -0.04f, -0.09f);
        var across = body * Vector3.right;
        for (int i = 0; i < 2; i++)
        {
            float s = i == 0 ? -1f : 1f;
            var hip = hips + across * (s * 0.1f);
            var foot = i == 0 ? leftFoot : rightFoot;
            var knee = Joint(hip, foot, knees + across * (s * 0.15f), Thigh, Shin);
            Bone(thigh[i], hip, knee);
            Bone(shin[i], knee, foot);
            var toes = Vector3.ProjectOnPlane(foot - knee, body * Vector3.up);
            feet[i].SetPositionAndRotation(foot, Quaternion.LookRotation(toes.sqrMagnitude > 1e-4f ? Vector3.Slerp(toes.normalized, body * Vector3.forward, 0.6f) : body * Vector3.forward, body * Vector3.up));
        }
    }

    /// <summary>Where the elbow goes for a hand at the end (the arm's lengths).</summary>
    public static Vector3 Elbow(Vector3 shoulder, Vector3 hand, Vector3 pole) => Joint(shoulder, hand, pole, UpperArm, Forearm);

    // Where the middle joint of a limb of two bones goes for its end at a place: on the side the pole
    // points to, or straight along a stretched limb.
    public static Vector3 Joint(Vector3 from, Vector3 end, Vector3 pole, float a, float b)
    {
        var to = end - from;
        float d = to.magnitude;
        if (d < 1e-4f) return from + pole.normalized * a;
        var dir = to / d;
        if (d >= a + b) return from + dir * d * (a / (a + b));
        float x = (a * a - b * b + d * d) / (2f * d);
        float h = Mathf.Sqrt(Mathf.Max(a * a - x * x, 0f));
        var bend = Vector3.ProjectOnPlane(pole, dir);
        if (bend.sqrMagnitude < 1e-6f) bend = Vector3.ProjectOnPlane(Vector3.down, dir);
        return from + dir * x + bend.normalized * h;
    }

    static void Bone(Transform t, Vector3 from, Vector3 to)
    {
        var d = to - from;
        float length = Mathf.Max(d.magnitude, 1e-3f);
        t.position = (from + to) * 0.5f;
        t.rotation = Quaternion.FromToRotation(Vector3.up, d / length);
        var s = t.localScale;
        t.localScale = new Vector3(s.x, length * 0.5f, s.z);
    }
}
