using UnityEngine;

// The three pitches of the lift from the harbour in the rain to the town above the clouds, on the game's own mountain (PeakMountain), in the town's own metres (up is measured from the town's zero, 2,225 m over the sea): where each basket stands at its foot and at its head, which way its open side faces, and the line its barrel runs beside it. A basket hangs on fixed ropes that go straight from foot to head, so where it is follows from how far it has climbed (CloudPeakLift); and from where somebody's feet are told to be, where in the basket they stand (Rides).
public sealed class PeakPitch
{
    public const float Beside = 5f, HangsUnder = 3.5f, BarrelUnder = 2.6f, High = 2.6f, Low = -0.6f;

    public readonly string name;
    public readonly Vector3 foot, head, barrelFoot, barrelHead;
    public readonly Vector2 open;

    public PeakPitch(string name, Vector3 foot, Vector3 head, Vector2 open, Vector3 barrelAtFoot, Vector3 barrelAtHead)
    {
        this.name = name;
        this.foot = foot;
        this.head = head;
        this.open = open.normalized;
        barrelFoot = foot + barrelAtFoot;
        barrelHead = head + barrelAtHead;
    }

    public float Length => (head - foot).magnitude;

    public float Lean => Mathf.Asin((head.y - foot.y) / Length) * Mathf.Rad2Deg;

    public float Turn => Mathf.Atan2(open.x, open.y) * Mathf.Rad2Deg;

    public Vector3 BasketAt(float climbed) => Vector3.Lerp(foot, head, climbed / Length);

    public Vector3 BarrelAt(float climbed) => Vector3.Lerp(barrelHead, barrelFoot, climbed / Length);

    public Vector3 Local(Vector3 from) => new(from.x * open.y - from.z * open.x, from.y, from.x * open.x + from.z * open.y);

    public bool Holds(float climbed, Vector3 feet)
    {
        var at = Local(feet - BasketAt(climbed));
        const float half = PeakHangingWorks.BasketHalf + 0.2f;
        return Mathf.Abs(at.x) < half && Mathf.Abs(at.z) < half && at.y > Low && at.y < High;
    }

    public CloudPeakLift Machine() => new() { length = Length, lean = Lean };

    public const float Trails = 30f;

    public Vector3? Rides(Vector3 feet, float climbed)
    {
        float to = Mathf.Clamp01((feet.y - foot.y) / (head.y - foot.y)) * Length;
        if (Mathf.Abs(to - climbed) > Trails) return null;
        var from = feet - BasketAt(to);
        var at = Local(from);
        const float half = PeakHangingWorks.BasketHalf + 0.2f;
        return Mathf.Abs(at.x) < half && Mathf.Abs(at.z) < half && at.y > Low && at.y < High ? from : null;
    }

    const float Sea = PeakMountain.Sea;

    static Vector3 On(Vector2 middle, float high, Vector2 way, float out_) => new(middle.x + way.normalized.x * out_, Sea + high, middle.y + way.normalized.y * out_);

    static PeakPitch Straight(string name, Vector3 foot, Vector3 head, float hand)
    {
        var up = new Vector2(head.x - foot.x, head.z - foot.z).normalized;
        var side = new Vector3(up.y, 0f, -up.x) * (hand * Beside);
        return new PeakPitch(name, foot, head, up, side, side);
    }

    public const float OutBy = PeakSeats.Landing + 1.6f, StandsBack = PeakSeats.Landing - 3.2f;

    static readonly Vector2 quay = PeakSeats.HarbourCorner + new Vector2(119f, 50f), toHigh = PeakSeats.High - PeakSeats.Low, toTown = new Vector2(PeakHanging.BasketAt.x, PeakHanging.BasketAt.z) - PeakSeats.High;

    public static readonly PeakPitch[] All =
    {
        Straight("from the harbour", new Vector3(quay.x, Sea + 2f, quay.y), On(PeakSeats.Low, PeakSeats.LowHigh, quay - PeakSeats.Low, OutBy), 1f),
        Straight("through the wood's cloud", On(PeakSeats.Low, PeakSeats.LowHigh, -toHigh, StandsBack), On(PeakSeats.High, PeakSeats.HighHigh, -toHigh, OutBy), 1f),
        new("up to the town", On(PeakSeats.High, PeakSeats.HighHigh, -toTown, StandsBack), PeakHanging.BasketAt, Vector2.up, new Vector3(5.5f, 0f, 1.5f), PeakHanging.BarrelAt - PeakHanging.BasketAt),
    };
}
