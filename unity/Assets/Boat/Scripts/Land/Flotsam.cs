using UnityEngine;

// A loose thing that floats (a log, a spar): held up by the water it lies in, and slowed by it.
[RequireComponent(typeof(Rigidbody))]
public class Flotsam : MonoBehaviour
{
    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    [Tooltip("How thick it is (m), about: it floats half out of the water.")]
    public float radius = 0.2f;

    Rigidbody body;

    void Awake() => body = GetComponent<Rigidbody>();

    void FixedUpdate()
    {
        using var cost = Cost.Of("Flotsam.FixedUpdate");
        var sea = theSea;
        if (body.isKinematic || !sea.Here) return;
        var p = body.worldCenterOfMass;
        float under = sea.HeightAt(p) - (p.y - radius);
        if (under <= 0f) return;
        float share = Mathf.Clamp01(under / (2f * radius));
        body.AddForce(Vector3.up * (body.mass * 9.81f * 1.7f * share));
        body.AddForce(-body.linearVelocity * (body.mass * 2.2f * share));
        body.AddTorque(-body.angularVelocity * (body.mass * 0.4f * share));
    }
}
