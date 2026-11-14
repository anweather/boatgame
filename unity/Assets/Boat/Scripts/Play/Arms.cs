using UnityEngine;

// A sailor's own two arms, in view (after crew-build's Arms): each is solved with two-bone IK from the
// shoulder to wherever its hand is (Sailor puts the hands on what they hold, or resting in front). Out
// past an arm's length the arm stays straight and stretches, goofily, rather than let go of the oar.
public class Arms : MonoBehaviour
{
    public const float UpperArm = 0.3f, Forearm = 0.29f;

    public Material sleeve, skin;

    readonly Transform[] upper = new Transform[2], lower = new Transform[2], hands = new Transform[2];

    /// <summary>The hands, for Sailor to put where they go.</summary>
    public Transform Hand(int i) => hands[i];

    void Awake()
    {
        for (int i = 0; i < 2; i++)
        {
            string side = i == 0 ? "Left" : "Right";
            upper[i] = Limb($"{side} upper arm", PrimitiveType.Cylinder, sleeve, 0.085f);
            lower[i] = Limb($"{side} forearm", PrimitiveType.Cylinder, sleeve, 0.07f);
            hands[i] = Limb($"{side} hand", PrimitiveType.Sphere, skin, 1f);
            hands[i].localScale = new Vector3(0.08f, 0.05f, 0.11f);
        }
    }

    Transform Limb(string name, PrimitiveType type, Material m, float width)
    {
        var go = GameObject.CreatePrimitive(type);
        go.name = name;
        Destroy(go.GetComponent<Collider>());
        go.transform.SetParent(transform, false);
        go.transform.localScale = Vector3.one * width;
        var r = go.GetComponent<MeshRenderer>();
        if (m != null) r.sharedMaterial = m;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        return go.transform;
    }

    public void Show(bool on)
    {
        for (int i = 0; i < 2; i++)
        {
            if (upper[i] == null) continue;
            upper[i].gameObject.SetActive(on);
            lower[i].gameObject.SetActive(on);
            hands[i].gameObject.SetActive(on);
        }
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
            var elbow = Elbow(shoulder, hand, pole);
            Bone(upper[i], shoulder, elbow);
            Bone(lower[i], elbow, hand);
            hands[i].SetPositionAndRotation(hand, Quaternion.LookRotation(hand - elbow, look * Vector3.up));
        }
    }

    // Where the elbow goes for a hand at the end: on the side the pole points to, or straight along a stretched arm.
    public static Vector3 Elbow(Vector3 shoulder, Vector3 hand, Vector3 pole)
    {
        var to = hand - shoulder;
        float d = to.magnitude;
        if (d < 1e-4f) return shoulder + pole.normalized * UpperArm;
        var dir = to / d;
        float a = UpperArm, b = Forearm;
        if (d >= a + b) return shoulder + dir * d * (a / (a + b));
        float x = (a * a - b * b + d * d) / (2f * d);
        float h = Mathf.Sqrt(Mathf.Max(a * a - x * x, 0f));
        var bend = Vector3.ProjectOnPlane(pole, dir);
        if (bend.sqrMagnitude < 1e-6f) bend = Vector3.ProjectOnPlane(Vector3.down, dir);
        return shoulder + dir * x + bend.normalized * h;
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
