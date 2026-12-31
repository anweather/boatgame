using UnityEngine;

// What a thing between two players falls on and is stopped by in the game: the colliders of the ground and of whatever stands on it, never a player or a thing that moves by itself, but for a boat, on whose deck a thrown thing comes down; the island's plan where nothing is built yet or the island is raised on a friend's machine alone (LandBetween); and the sea as it stands there now.
public sealed class GroundBetween : IGroundBetween
{
    public const float Above = 0.6f, Down = 40f, Before = 0.06f, FloorFrom = 0.6f;

    static readonly RaycastHit[] hits = new RaycastHit[16];

    readonly ISea sea = SeaInScene.Handed;

    readonly LandBetween land = new(at => Islands.Instance is { } islands && Strewn.On(islands.seed, at) is { } plan ? plan.Height : null);

    static bool Moves(RaycastHit hit) => hit.collider is CharacterController || hit.rigidbody != null && !hit.rigidbody.isKinematic || hit.collider.GetComponentInParent<IHere>() != null || hit.collider.GetComponentInParent<IShared>() != null;

    static RaycastHit? First(int many)
    {
        RaycastHit? first = null;
        for (int i = 0; i < many; i++)
            if (hits[i].distance > 0f && !Moves(hits[i]) && (first is not { } f || hits[i].distance < f.distance)) first = hits[i];
        return first;
    }

    static bool Raised(Vector3 at) => Islands.Instance is { } islands && islands.SolidAt(new Vector2(at.x, at.z));

    static float? StoodOn(Vector3 at) => First(Physics.RaycastNonAlloc(at + Vector3.up * Above, Vector3.down, hits, Down, ~0, QueryTriggerInteraction.Ignore)) is { } hit ? hit.point.y : null;

    public float Ground(Vector3 at) => land.Ground(at, StoodOn(at), Raised(at), at.y - Down);

    public float Sea(Vector3 at) => sea.Here ? sea.HeightAt(at) : float.MinValue;

    static RaycastHit? Meets(int many)
    {
        RaycastHit? first = null;
        for (int i = 0; i < many; i++)
            if (hits[i].distance > 0f && (OfABoat(hits[i]) || !Moves(hits[i])) && (first is not { } f || hits[i].distance < f.distance)) first = hits[i];
        return first;
    }

    static bool OfABoat(RaycastHit hit) => hit.collider is not CharacterController && hit.collider.GetComponentInParent<IHere>() == null && hit.collider.GetComponentInParent<ILandBoat>() is { } boat && !LandFaces.Gone(boat) && !boat.Stowed;

    public Vector3? Stops(Vector3 from, Vector3 to)
    {
        var way = to - from;
        float far = way.magnitude;
        if (far < 1e-4f || Meets(Physics.RaycastNonAlloc(from, way / far, hits, far, ~0, QueryTriggerInteraction.Ignore)) is not { } hit || hit.normal.y > FloorFrom && !OfABoat(hit)) return null;
        return hit.point + hit.normal * Before;
    }
}
