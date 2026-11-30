using UnityEngine;

public partial class Sailor
{
    static readonly System.Func<Vector3, Vector3> clearOnce = ClearOfHullsOnce;

    static Vector3 ClearOfHulls(Vector3 eye) => ViewClear.Settled(eye, clearOnce);

    static Vector3 ClearOfHullsOnce(Vector3 eye)
    {
        int n = Physics.OverlapSphereNonAlloc(eye, ViewClear.Search, overlaps, ~0, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < n; i++)
        {
            var hull = overlaps[i];
            var body = hull.attachedRigidbody;
            if (body == null || (hull is MeshCollider mesh && !mesh.convex) || hull.GetComponentInParent<Boat>() == null) continue;
            var drawn = body.transform;
            var drawnPose = hull.transform.localToWorldMatrix;
            var bodyPose = Matrix4x4.TRS(body.position, body.rotation, Vector3.one) * drawn.worldToLocalMatrix * drawnPose;
            var coming = Matrix4x4.Translate(-ViewClear.Coming(body.GetPointVelocity(eye), GameClock.Step)) * bodyPose;
            eye = OutOf(hull, drawnPose, eye);
            eye = OutOf(hull, bodyPose, eye);
            eye = OutOf(hull, coming, eye);
        }
        return eye;
    }

    static Vector3 OutOf(Collider hull, Matrix4x4 pose, Vector3 eye)
    {
        var nearest = Physics.ClosestPoint(eye, hull, pose.GetPosition(), pose.rotation);
        var outward = Vector3.up;
        float depth = 0f;
        if ((eye - nearest).sqrMagnitude < 1e-8f)
        {
            if (hull is MeshCollider mesh && mesh.sharedMesh != null)
            {
                var box = mesh.sharedMesh.bounds;
                outward = pose.MultiplyVector(ViewClear.OutOfBox(pose.inverse.MultiplyPoint3x4(eye), box.min, box.max, out depth));
            }
            else
            {
                var by = pose.GetPosition() - hull.transform.position;
                outward = ViewClear.OutOfBox(eye - by, hull.bounds.min, hull.bounds.max, out depth);
            }
        }
        return ViewClear.Out(eye, nearest, outward, depth, ViewClear.Clear);
    }

    Vector3 LeanedAhead()
    {
        if (robot == null) return Vector3.zero;
        var by = robot.HeadLeanedBy;
        by.y = 0f;
        return by;
    }

    public Vector3 DrawnFrom { get; private set; }
    public float DrawnBack => drawnBack;
    float drawnBack;
    bool drawnThird;
    const float ViewRound = 0.12f;

    void PlaceDrawnView()
    {
        PlaceDrawnFrom();
        if (robot != null) ShowOwnBody(ThirdPerson.BodyShown(Flying, ThirdPersonNow, DrawnFrom, view.transform.position, robot.transform.position));
    }

    Renderer[] ownBody;
    UnityEngine.Rendering.ShadowCastingMode[] ownBodyShadows;
    RobotBody ownBodyOf;
    bool ownBodyShown = true;

    void ShowOwnBody(bool on)
    {
        if (on == ownBodyShown && ownBodyOf == robot) return;
        if (ownBodyOf != robot)
        {
            ownBodyOf = robot;
            ownBody = robot.GetComponentsInChildren<Renderer>(true);
            ownBodyShadows = System.Array.ConvertAll(ownBody, r => r.shadowCastingMode);
        }
        ownBodyShown = on;
        for (int i = 0; i < ownBody.Length; i++)
        {
            var r = ownBody[i];
            if (r == null) continue;
            bool castsNone = ownBodyShadows[i] == UnityEngine.Rendering.ShadowCastingMode.Off;
            r.shadowCastingMode = on || castsNone ? ownBodyShadows[i] : UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly;
            r.forceRenderingOff = !on && castsNone;
        }
    }

    void PlaceDrawnFrom()
    {
        bool third = ThirdPersonNow;
        if (robot != null) robot.ShowsHead(third);
        var eye = view.transform;
        var eyes = eye.position;
        if (!third)
        {
            DrawnFrom = eyes;
            drawnBack = 0f;
            drawnThird = false;
            return;
        }
        bool atHelm = System.Array.Exists(Holding, h => h != null && h.grip == Grip.Tiller);
        float wantOver = ThirdPerson.OverFor(atHelm), wantBack = ThirdPerson.BackFor(atHelm, boat != null && ShipWalk.Walks(boat.design));
        float over = ThirdPerson.Allowed(wantOver, OpenTo(eyes, Vector3.up, wantOver + ThirdPerson.Room));
        var pivot = eyes + Vector3.up * over;
        var behind = ThirdPerson.Behind(eye.rotation);
        float open = OpenTo(pivot, behind, wantBack + ThirdPerson.Room);
        var village = Village.Instance;
        if (village != null)
            foreach (var h in village.Huts)
                if (HutPlan.Inside(h, eyes)) open = Mathf.Min(open, ThirdPerson.InRoom(pivot, behind, open, h.middle, h.r - ThirdPerson.Room, h.middle.y + h.wall) + ThirdPerson.Room);
        drawnBack = ThirdPerson.Begun(drawnBack, ThirdPerson.Allowed(wantBack, open), drawnThird, GameClock.FrameTookSeconds);
        drawnThird = true;
        var at = pivot + behind * drawnBack;
        var sea = Sea.Instance;
        DrawnFrom = sea != null ? ThirdPerson.OverTheSea(at, sea.HeightAt(at)) : at;
    }

    float OpenTo(Vector3 from, Vector3 way, float most)
    {
        float open = most;
        int n = Physics.SphereCastNonAlloc(from, ViewRound, way, hits, most, ~0, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < n; i++)
        {
            if (hits[i].distance > 0f) open = Mathf.Min(open, hits[i].distance);
            else if (!hits[i].collider.transform.IsChildOf(transform) && hits[i].collider.Raycast(new Ray(from, way), out var touching, most)) open = Mathf.Min(open, touching.distance);
        }
        if (GameClock.Time - boatsFound > 2f || GameClock.Time < boatsFound)
        {
            boatsFound = GameClock.Time;
            boatsNear = Every<Boat>.All;
        }
        foreach (var b in boatsNear)
            if (b != null && (b.transform.position - from).sqrMagnitude < (most + 30f) * (most + 30f))
                open = Mathf.Min(open, b.SailCut(from, from + way * most) * most);
        return open;
    }

    System.Collections.Generic.List<Boat> boatsNear = new();
    float boatsFound = -100f;
}
