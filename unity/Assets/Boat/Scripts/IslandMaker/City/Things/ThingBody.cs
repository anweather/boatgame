// The one rule of sizes every household thing is made to (C146, the furniture brief's "sized by the body"): a grown body's seat, table, door, hip, shoulder, reach and grip, and a child's share of them.
public static class ThingBody
{
    public const float Seat = 0.45f;
    public const float Table = 0.75f;
    public const float Door = 1.8f;
    public const float Hip = 0.95f;
    public const float Shoulder = 1.45f;
    public const float Reach = 2f;
    public const float Lying = 1.8f;
    public const float Span = 0.45f;
    public const float SeatDeep = 0.32f;
    public const float Grip = 0.036f;
    public const float GripLeast = 0.026f, GripMost = 0.05f;
    public const float Rung = 0.3f;
    public const float Child = 0.6f;
    public const float Sink = 0.03f;
    public const float Within = 0.03f;

    public static float ChildSeat => Seat * Child;
}
