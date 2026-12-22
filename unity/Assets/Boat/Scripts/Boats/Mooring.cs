using UnityEngine;

// A boat held on the boat workbench's mooring (C179, BoatWorkbenchPlan.Held and TurnHeld): pulled softly back to its place and its heading on the water each physics step, free to rise, roll and pitch with the sea, with no line drawn; a kinematic body is left alone.
public class Mooring : MonoBehaviour
{
    public Vector3 place;
    public float heading;
    public bool holding = true;

    Rigidbody body;

    void Awake()
    {
        body = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        using var cost = Cost.Of("Mooring.FixedUpdate");
        if (!holding || body == null || body.isKinematic) return;
        var off = body.position - place;
        off.y = 0f;
        body.AddForce(BoatWorkbenchPlan.Held(off, body.linearVelocity), ForceMode.Acceleration);
        float headingOff = Mathf.DeltaAngle(heading, body.rotation.eulerAngles.y) * Mathf.Deg2Rad;
        body.AddTorque(Vector3.up * BoatWorkbenchPlan.TurnHeld(headingOff, body.angularVelocity.y), ForceMode.Acceleration);
    }
}
