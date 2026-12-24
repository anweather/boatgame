using UnityEngine;

// A loose thing that floats (a log, a spar): held up by the water it lies in and slowed against the water's own motion, at three points along it when it is long (FlotsamFloat, X51).
[RequireComponent(typeof(Rigidbody))]
public class Flotsam : MonoBehaviour
{
    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    [Tooltip("How thick it is (m), about: it floats half out of the water.")]
    public float radius = 0.2f;

    Rigidbody body;
    Body asBody;
    FlotsamFloat afloat;

    void Awake()
    {
        body = GetComponent<Rigidbody>();
        asBody = new Body(body, transform);
    }

    public FlotsamFloat Float => afloat ??= Shaped();

    FlotsamFloat Shaped()
    {
        var turn = Quaternion.Inverse(transform.rotation);
        var solid = GetComponent<Collider>();
        Vector3 centre = Vector3.zero, half = Vector3.zero;
        if (solid is CapsuleCollider capsule)
        {
            var axis = capsule.direction == 0 ? Vector3.right : capsule.direction == 1 ? Vector3.up : Vector3.forward;
            centre = capsule.center;
            half = transform.TransformVector(axis * (capsule.height * 0.5f));
        }
        else if (solid is BoxCollider box)
        {
            centre = box.center;
            var x = transform.TransformVector(new Vector3(box.size.x * 0.5f, 0f, 0f));
            var y = transform.TransformVector(new Vector3(0f, box.size.y * 0.5f, 0f));
            var z = transform.TransformVector(new Vector3(0f, 0f, box.size.z * 0.5f));
            half = x.sqrMagnitude >= y.sqrMagnitude && x.sqrMagnitude >= z.sqrMagnitude ? x : y.sqrMagnitude >= z.sqrMagnitude ? y : z;
        }
        var middle = turn * (transform.TransformPoint(centre) - body.worldCenterOfMass);
        return new FlotsamFloat(radius, middle, turn * half);
    }

    void FixedUpdate()
    {
        using var cost = Cost.Of("Flotsam.FixedUpdate");
        var sea = theSea;
        if (body.isKinematic || !sea.Here) return;
        Float.bodyDamping = body.linearDamping;
        float wet = Float.Step(asBody, sea, !SeaWaves.DriftsByDefault, GameClock.PhysicsStep);
        if (wet > 0f) body.AddTorque(FlotsamFloat.SpinSlowing(wet, body.mass, body.angularVelocity));
    }

    sealed class Body : IBody
    {
        readonly Rigidbody body;
        readonly Transform transform;

        public Body(Rigidbody body, Transform transform)
        {
            this.body = body;
            this.transform = transform;
        }

        public float Mass => body.mass;
        public Vector3 Forward => transform.forward;
        public Vector3 Up => transform.up;
        public Vector3 Position => transform.position;
        public Matrix4x4 LocalToWorld => transform.localToWorldMatrix;
        public Vector3 WorldCenterOfMass => body.worldCenterOfMass;
        public Vector3 Velocity => body.linearVelocity;
        public Vector3 Gravity => Physics.gravity;
        public Vector3 GetPointVelocity(Vector3 at) => body.GetPointVelocity(at);
        public Vector3 TransformPoint(Vector3 local) => transform.TransformPoint(local);
        public Vector3 TransformDirection(Vector3 local) => transform.TransformDirection(local);
        public Vector3 InverseTransformDirection(Vector3 world) => transform.InverseTransformDirection(world);
        public void AddForceAtPosition(Vector3 force, Vector3 at) => body.AddForceAtPosition(force, at);
        public void AddForce(Vector3 force) => body.AddForce(force);
    }
}
