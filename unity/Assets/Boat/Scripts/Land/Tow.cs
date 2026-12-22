using UnityEngine;

// A timber log towed astern of a boat on a line (B152): the line pulls the log's tied end on the keeper of the loose things and the boat's stern on the machine that runs her (#1378), toward each other, when it is longer than Haul.TowLine (slowing her and tugging at her stern in a sea), and lays the log astern again when the boat has been jumped far; on every machine it draws the line.
public class Tow : MonoBehaviour
{
    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    public ILandBoat Boat { get; private set; }
    public int End { get; private set; }
    public float Pull { get; private set; }

    Rigidbody body;
    LineRenderer line;
    Vector3 lastTied;
    bool hadTied;

    public void Tie(ILandBoat boat, int end)
    {
        Boat = boat;
        End = end;
        body = GetComponent<Rigidbody>();
        if (line != null) return;
        var go = new GameObject("Tow line");
        go.transform.SetParent(transform, false);
        line = go.AddComponent<LineRenderer>();
        line.sharedMaterial = !LandFaces.Gone(boat) ? boat.RopeLook : null;
        line.widthMultiplier = 0.035f;
        line.positionCount = 6;
        line.useWorldSpace = true;
        line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
    }

    public Vector3 Stern => Boat.transform.TransformPoint(new Vector3(0f, Boat.Floor, -Boat.design.length * 0.5f));

    public Vector3 Tied => transform.TransformPoint(new Vector3(0f, 0f, (End == 1 ? 0.5f : -0.5f) * Haul.TimberLength));

    void OnDestroy()
    {
        if (line != null) Destroy(line.gameObject);
    }

    void FixedUpdate()
    {
        using var cost = Cost.Of("Tow.FixedUpdate");
        Pull = 0f;
        if (LandFaces.Gone(Boat) || body == null || Boat.Body == null) return;
        var (pullsLog, pullsBoat) = Haul.TowPulls(LooseThings.Keeper && !body.isKinematic, !Boat.remote && !Boat.Body.isKinematic);
        var stern = Stern;
        var tied = Tied;
        var logGoes = body.isKinematic ? (tied - lastTied) / GameClock.PhysicsStep : body.GetPointVelocity(tied);
        bool seen = hadTied;
        lastTied = tied;
        hadTied = true;
        if (!pullsLog && !pullsBoat) return;
        var to = stern - tied;
        float apart = to.magnitude;
        if (apart > Haul.LineFar)
        {
            if (pullsLog) LayAstern();
            return;
        }
        if (apart < 1e-3f || !pullsLog && !seen) return;
        var dir = to / apart;
        float opening = Vector3.Dot(Boat.Body.GetPointVelocity(stern) - logGoes, dir);
        Pull = Haul.LinePull(apart, opening);
        if (Pull <= 0f) return;
        if (pullsLog) body.AddForceAtPosition(dir * Pull, tied);
        if (pullsBoat) Boat.Body.AddForceAtPosition(-dir * Pull, stern);
    }

    public void LayAstern()
    {
        var back = Vector3.ProjectOnPlane(-Boat.transform.forward, Vector3.up).normalized;
        if (back.sqrMagnitude < 1e-4f) back = Vector3.back;
        var at = Stern + back * (Haul.TowLine + Haul.TimberLength * 0.5f);
        var sea = theSea;
        at.y = sea.Here ? sea.HeightAt(at) : at.y;
        var turn = Quaternion.LookRotation(End == 1 ? -back : back, Vector3.up);
        transform.SetPositionAndRotation(at, turn);
        body.position = at;
        body.rotation = turn;
        body.linearVelocity = Boat.Body.linearVelocity;
        body.angularVelocity = Vector3.zero;
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("Tow.LateUpdate");
        if (line == null) return;
        line.enabled = !LandFaces.Gone(Boat);
        if (LandFaces.Gone(Boat)) return;
        var from = Stern;
        var to = Tied;
        float slack = Mathf.Max(0f, Haul.TowLine - (to - from).magnitude);
        for (int i = 0; i < line.positionCount; i++)
        {
            float f = i / (line.positionCount - 1f);
            line.SetPosition(i, Vector3.Lerp(from, to, f) + Vector3.down * (Mathf.Sin(f * Mathf.PI) * Mathf.Min(slack * 0.45f, 1.5f)));
        }
    }
}
