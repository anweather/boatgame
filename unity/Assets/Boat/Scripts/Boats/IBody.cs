using UnityEngine;

// A body the boat's force-makers push (T13): what the sail, the oars, the rudder, the motor and the anchor ask of it, so they run on Unity's Rigidbody in the game and on a plain body in the core.
public interface IBody
{
    float Mass { get; }
    Vector3 Forward { get; }
    Vector3 GetPointVelocity(Vector3 at);
    Vector3 TransformPoint(Vector3 local);
    Vector3 TransformDirection(Vector3 local);
    Vector3 InverseTransformDirection(Vector3 world);
    void AddForceAtPosition(Vector3 force, Vector3 at);
}
