using UnityEngine;

// A flat stone to sit on (#638), as numbers: the middle of its flat top, how far it reaches across and along the way one faces on it, the way one faces, how deep its foot lies under its top, and whether it lies by the fire or on the beach.
public readonly struct SeatStone
{
    public readonly Vector3 top;
    public readonly float across, along, facing, foot;
    public readonly bool byTheFire;
    public readonly int number;

    public SeatStone(Vector3 top, float across, float along, float facing, float foot, bool byTheFire, int number)
    {
        this.top = top;
        this.across = across;
        this.along = along;
        this.facing = facing;
        this.foot = foot;
        this.byTheFire = byTheFire;
        this.number = number;
    }

    public float Reach => Mathf.Max(across, along);

    public Vector3 Way => Quaternion.Euler(0f, facing, 0f) * Vector3.forward;
}
