using UnityEngine;

// The wings of sailcloth a place lends (brief 412), as plain data in the place's own metres: the rack they lie folded on, one over the other, the boards they are flown off and where one stands by them, the room in which one carries them, from where there is room to open one, and the wall whose warmth draws the air up to it.
public sealed class PlaceWings
{
    public readonly Vector3 rack, stand, faces, low, high;
    public readonly float rackYaw, opensFrom;
    public readonly Vector2 wall, intoWall;
    public const float Shelf = 0.8f, FirstShelf = 0.75f, RackReach = 2.6f, Town = 30f;

    public PlaceWings(Vector3 rack, float rackYaw, Vector3 stand, Vector3 faces, Vector3 low, Vector3 high, float opensFrom, Vector2 wall, Vector2 intoWall)
    {
        (this.rack, this.rackYaw, this.stand, this.faces, this.low, this.high) = (rack, rackYaw, stand, faces, low, high);
        (this.opensFrom, this.wall, this.intoWall) = (opensFrom, wall, intoWall);
    }

    public Vector3 Peg(int wing) => rack + Vector3.up * (FirstShelf + Shelf * wing);

    public bool Allowed(Vector3 p) => p.x > low.x && p.y > low.y && p.z > low.z && p.x < high.x && p.y < high.y && p.z < high.z;

    public bool AtTheRack(Vector3 feet) => new Vector2(feet.x - rack.x, feet.z - rack.z).magnitude < RackReach && Mathf.Abs(feet.y - rack.y) < 1f;

    public bool Opens(Vector3 feet) => feet.x < opensFrom;

    public float Yaw => Mathf.Atan2(faces.x - stand.x, faces.z - stand.z) * Mathf.Rad2Deg;
}
