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
            var asDrawn = Matrix4x4.TRS(body.position, body.rotation, Vector3.one) * Matrix4x4.TRS(drawn.position, drawn.rotation, Vector3.one).inverse;
            var held = asDrawn * hull.transform.localToWorldMatrix;
            eye = OutOf(hull, held, eye, asDrawn);
            eye = OutOf(hull, held, eye, Matrix4x4.identity);
            eye = OutOf(hull, held, eye, Matrix4x4.Translate(ViewClear.Coming(body.GetPointVelocity(eye), GameClock.Step)));
        }
        return eye;
    }

    static Vector3 OutOf(Collider hull, Matrix4x4 held, Vector3 eye, Matrix4x4 into)
    {
        var at = into.MultiplyPoint3x4(eye);
        var nearest = hull.ClosestPoint(at);
        var outward = Vector3.up;
        float depth = 0f;
        if ((at - nearest).sqrMagnitude < 1e-8f)
        {
            if (hull is MeshCollider mesh && mesh.sharedMesh != null)
            {
                var box = mesh.sharedMesh.bounds;
                outward = held.MultiplyVector(ViewClear.OutOfBox(held.inverse.MultiplyPoint3x4(at), box.min, box.max, out depth));
            }
            else outward = ViewClear.OutOfBox(at, hull.bounds.min, hull.bounds.max, out depth);
        }
        var moved = ViewClear.Out(at, nearest, outward, depth, ViewClear.Clear);
        return eye + into.inverse.MultiplyVector(moved - at);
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
    const float ViewRound = 0.12f;

    void PlaceDrawnView()
    {
        bool third = ThirdPersonNow;
        if (robot != null) robot.ShowsHead(third);
        var eye = view.transform;
        var eyes = eye.position;
        if (!third)
        {
            DrawnFrom = eyes;
            drawnBack = 0f;
            return;
        }
        float over = ThirdPerson.Allowed(ThirdPerson.Over, OpenTo(eyes, Vector3.up, ThirdPerson.Over + ThirdPerson.Room));
        var pivot = eyes + Vector3.up * over;
        var behind = ThirdPerson.Behind(eye.rotation);
        float open = OpenTo(pivot, behind, ThirdPerson.Back + ThirdPerson.Room);
        var village = Village.Instance;
        if (village != null)
            foreach (var h in village.Huts)
                if (HutPlan.Inside(h, eyes)) open = Mathf.Min(open, ThirdPerson.InRoom(pivot, behind, open, h.middle, h.r - ThirdPerson.Room, h.middle.y + h.wall) + ThirdPerson.Room);
        drawnBack = ThirdPerson.Eased(drawnBack, ThirdPerson.Allowed(ThirdPerson.Back, open), GameClock.FrameTookSeconds);
        var at = pivot + behind * drawnBack;
        var sea = Sea.Instance;
        DrawnFrom = sea != null ? ThirdPerson.OverTheSea(at, sea.HeightAt(at)) : at;
    }

    float OpenTo(Vector3 from, Vector3 way, float most)
    {
        float open = most;
        int n = Physics.SphereCastNonAlloc(from, ViewRound, way, hits, most, ~0, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < n; i++)
            if (hits[i].distance > 0f) open = Mathf.Min(open, hits[i].distance);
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

    System.Collections.Generic.IReadOnlyList<Boat> boatsNear = System.Array.Empty<Boat>();
    float boatsFound = -100f;
}
