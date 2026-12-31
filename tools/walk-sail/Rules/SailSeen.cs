using UnityEngine;

// What the eye has of the raft's sail, shaped by the game's own SailShape as BoatRig shapes it each frame: how full it is, whether it shakes, which way the yard has turned, its foot tucked up at the middle so that one sees where one sails (SailShape.TuckedUp), and the cloth's points in the turned yard's frame.
public sealed class SailSeen
{
    public const float Mast = 0.08f, Yard = 0.06f, Foot = 0.4f, Bolt = 0.6f;
    public readonly Vector3[] points = new Vector3[SailShape.Points];
    public float fill, shiver, turn;
    readonly SailShape.Hang hang = new SailShape.Hang();
    readonly float tall, wide;
    float ahead = 1f;

    public SailSeen(BoatDesign d)
    {
        tall = Mathf.Sqrt(d.sailArea);
        wide = d.sailArea / tall;
    }

    public void Shape(CoreBoat boat, float beats, float dt)
    {
        var sail = boat.step.Sail;
        float beat = (float)(boat.time % 1000.0);
        bool loose = sail.Luffing || sail.SheetParted || beats > 0.5f;
        float flutter = (loose ? Mathf.Sin(beat * 23f) * 2f + Mathf.Sin(beat * 37f) : 0f) + beats * 7f * Mathf.Sin(beat * 9f);
        turn = -(SailShape.Braced(sail.Boom, true) + flutter);
        float rad = turn * Mathf.Deg2Rad;
        var right = new Vector3(Mathf.Cos(rad), 0f, -Mathf.Sin(rad));
        float across = Vector3.Dot(sail.Force, boat.body.TransformDirection(right));
        fill = SailShape.Eased(fill, SailShape.Wanted(across, boat.design.sailArea, sail.set, false) * (1f - 0.75f * beats), dt, 0.22f);
        shiver = SailShape.Eased(shiver, loose ? 1f : 0f, dt, 0.3f);
        if (Mathf.Abs(right.z) > 0.2f) ahead = right.z > 0f ? 1f : -1f;
        float side = fill >= 0f ? 1f : -1f;
        hang.Even(wide, tall * Mathf.Max(sail.set, 0.02f), Foot, ahead * (Mast * 0.5f + Yard + SailShape.ClothGap), 0f, SailShape.ClothGap * 0.5f + Yard * 0.5f);
        hang.tuck = SailShape.TuckedUp * sail.set;
        SailShape.Shape(points, true, fill, shiver, Mathf.Clamp01(sail.ApparentWind.magnitude / 12f), beat, hang, side * ahead < 0f, Bolt);
    }

    public float Ahead => ahead;
}
