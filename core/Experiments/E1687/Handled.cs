using UnityEngine;

// One of the game's boats handled by one person on the core's sea (#1687): under sail from her helm, at her oars, or let lie with the sail down, steered for a heading off the wind; the wind blows toward +z.
public enum By { Sail, Oars, Lying }

public sealed class Handled
{
    public const float Dt = CoreBody.PhysicsStep;

    public readonly CoreBoat boat;
    readonly QuickRun.WheelHand wheel;
    readonly QuickRun.OarHand oars;
    readonly bool ship;
    readonly float wind;
    By by;

    public Handled(bool ship, float wind, By by, float off)
    {
        this.ship = ship;
        this.wind = wind;
        var d = ship ? BoatDesign.Ship : BoatDesign.Raft;
        QuickRun.SwellSaid(out var w);
        w.windStrength = wind;
        w.gusts = 0f;
        w.windToward = new Vector2(0f, 1f);
        var waves = new SeaWaves();
        waves.Build(QuickRun.Seed, w);
        var way = Toward(off);
        boat = new CoreBoat(d, new OpenSea(waves) { strength = wind }, Vector3.zero, Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg);
        wheel = new QuickRun.WheelHand { Place = ship ? ShipPlan.Helm : new Vector3(0f, 0f, -d.length * 0.4f) };
        oars = new QuickRun.OarHand { Place = ship ? QuickRun.OarPlace(d) : Vector3.zero };
        boat.crew.Add(wheel);
        boat.LayOnSea();
        boat.time = QuickRun.TourClock;
        boat.wind = w.Wind;
        boat.step.SetAll(0f);
        this.by = By.Lying;
        Now(by);
    }

    public static Vector2 Toward(float off) => new(Mathf.Sin(off * Mathf.Deg2Rad), -Mathf.Cos(off * Mathf.Deg2Rad));

    public static float Off(Vector2 way) => Mathf.Atan2(way.x, -way.y) * Mathf.Rad2Deg;

    public Vector2 At => new(boat.body.position.x, boat.body.position.z);
    public Vector2 Going => new(boat.body.velocity.x, boat.body.velocity.z);

    public float Heading
    {
        get
        {
            var f = boat.body.Forward;
            return Off(new Vector2(f.x, f.z));
        }
    }

    public static SailOrder Carried(bool ship, float wind) => wind < (ship ? 3.5f : 2.5f) ? SailOrder.Full : SailOrder.Half;

    public void Now(By next)
    {
        by = next;
        boat.crew.Clear();
        boat.crew.Add(by == By.Oars ? oars : wheel);
        boat.step.Orders.Want(WheelOrders.SetOf(by == By.Sail ? Carried(ship, wind) : SailOrder.Furled));
        oars.Stroke = oars.Turn = 0f;
        boat.steer = 0f;
    }

    public void Tick(float want)
    {
        float error = Mathf.DeltaAngle(Heading, want);
        float c = Mathf.Clamp(-error / 25f - boat.body.angularVelocity.y * Mathf.Rad2Deg / 40f, -1f, 1f);
        boat.steer = 0f;
        if (by == By.Sail || by == By.Oars && ship) boat.steer = c;
        if (by == By.Oars)
        {
            bool round = !ship && Mathf.Abs(error) > QuickRun.TurnsOnTheSpotPast;
            oars.Stroke = round ? 0f : 1f;
            oars.Turn = ship ? 0f : round ? Mathf.Sign(c) : c;
        }
        boat.bailing = boat.step.Bilge.Fill > 0.01f ? 1 : 0;
        boat.Tick(Dt);
    }

    public void Run(float seconds, float want)
    {
        for (int i = Mathf.RoundToInt(seconds / Dt); i > 0; i--) Tick(want);
    }
}
