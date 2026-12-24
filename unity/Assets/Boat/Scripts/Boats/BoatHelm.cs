// The crew's orders (R28, out of Boat; B359, B369, B371): the sail wanted from the helm and the oar place's stroke heard each physics step (WheelOrders), a cast-off ordered, the course held when the helm is let go, a hand's trim kept, and the autopilot peg lashed, held and let go.
using UnityEngine;

public sealed class BoatHelm
{
    readonly Boat boat;

    public BoatHelm(Boat boat) { this.boat = boat; }

    public bool Pegged { get; private set; }
    bool pegByWheel, wheelWasHeld;
    readonly float[] trimmedByHandAt = { -100f, -100f, -100f };
    public const float HandTrimHolds = 1f;

    public int SailOrdered => boat.Step != null && boat.Step.Orders.Given ? Mathf.RoundToInt(boat.Step.Orders.Wanted * 100f) : -1;
    public float SailWanted => boat.Step != null && boat.Step.Orders.Given ? boat.Step.Orders.Wanted : -1f;
    public bool CrewRowing => boat.Step != null && boat.Step.CrewRowing;
    int orderShown = -1;

    public void TrimmedByHand(int mast) => trimmedByHandAt[Mathf.Clamp(mast, 0, trimmedByHandAt.Length - 1)] = GameClock.Time;

    internal void ShowOrder(int order)
    {
        if (order == orderShown) return;
        var was = orderShown >= 0 ? WheelOrders.BandOf(orderShown / 100f) : (SailOrder)(-1);
        if (order >= 0 && boat.Step != null) boat.Step.Orders.Set(order / 100f);
        if (order >= 0 && WheelOrders.BandOf(order / 100f) != was) boat.Tell(WheelOrders.Said(WheelOrders.BandOf(order / 100f)));
        orderShown = order;
    }

    internal void WorkTheWheel(float dt)
    {
        var step = boat.Step;
        bool held = false;
        foreach (var c in boat.Crew) held |= c.HasTiller;
        step.tied = boat.Afloat.TiedTo != null;
        if (step.HearTheWheel(boat.design, dt)) boat.Tell(step.Orders.Said());
        orderShown = SailOrdered;
        var afloat = boat.Afloat;
        if (step.Orders.CastOffAsked)
        {
            step.Orders.CastOff();
            if (afloat.TiedTo != null)
            {
                afloat.MakeFast(null, 0f);
                Debug.Log("WHEEL " + boat.name + " cast off: " + WheelOrders.Said(step.Orders.Order));
            }
        }
        if (wheelWasHeld && !held && step.Orders.Given && afloat.TiedTo == null) HoldCourse();
        wheelWasHeld = held;
        for (int m = 0; m < step.SailHeld.Length; m++)
        {
            bool hands = GameClock.Time - trimmedByHandAt[Mathf.Min(m, trimmedByHandAt.Length - 1)] < HandTrimHolds;
            foreach (var h in boat.Handles) hands |= h.side == m && h.HeldBy != null && (h.grip == Grip.Sheet || h.grip == Grip.Halyard);
            step.SailHeld[m] = hands;
        }
    }

    public void HoldCourse()
    {
        Peg(true);
        pegByWheel = true;
        boat.Tell("Her crew hold her course.");
    }

    public float PegHeading { get; private set; }

    public bool PegByWheel => pegByWheel;

    public void KeepPeg(float heading, bool byWheel)
    {
        PegHeading = heading;
        pegByWheel = byWheel;
    }
    public string PegLetGo { get; private set; }
    internal Transform pegLashing;
    float pegLookAt = -1f;

    internal void AskPeg()
    {
        var shared = boat.Sharing.Shared;
        if (boat.remote && shared != null) shared.AskPeg(!Pegged);
        else Peg(!Pegged, Pegged ? "worked again" : null);
    }

    public void Peg(bool on, string why = null)
    {
        if (on == Pegged) return;
        Pegged = on;
        pegByWheel = false;
        var forward = boat.transform.forward;
        PegHeading = PegPlan.Heading(forward);
        PegLetGo = on ? null : why;
        if (!on) boat.steer = 0f;
        ShowPeg(on);
        if (pegLashing != null) Sounds.Once("Peg: knock", pegLashing.position, 0.6f, 1f, 2f, 40f);
        if (on) boat.Tell("The tiller lashed: the boat holds this heading.");
        else if (why == PegPlan.Land) boat.Tell("The peg let go: land near.");
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, on ? "PEG {0} lashed at {1:0} deg" : "PEG {0} let go at {1:0} deg: {2}", boat.name, PegPlan.Heading(boat.transform.forward), why));
    }

    internal void ShowPeg(bool on)
    {
        if (pegLashing != null && pegLashing.gameObject.activeSelf != on) pegLashing.gameObject.SetActive(on);
        if (boat.remote) Pegged = on;
    }

    internal void HoldPeg(ISea sea)
    {
        foreach (var c in boat.Crew)
            if (c.HasTiller)
            {
                Peg(false, "the tiller taken");
                return;
            }
        if (PegPlan.OarsTakeIt)
            foreach (var c in boat.Crew)
                if (PegPlan.SteeredFromTheOars(c.OarPort, c.OarStarboard))
                {
                    Peg(false, "steered from the oars");
                    return;
                }
        var here = boat.transform;
        if (!pegByWheel && GameClock.Time >= pegLookAt)
        {
            pegLookAt = GameClock.Time + PegPlan.CheckEvery;
            var at = here.position;
            if (PegPlan.LandNear(new Vector2(at.x, at.z), boat.bedAt, sea.Level))
            {
                Peg(false, PegPlan.Land);
                return;
            }
        }
        float now = PegPlan.Heading(here.forward);
        boat.steer = PegPlan.Steer(PegHeading, now, boat.Body.angularVelocity.y * Mathf.Rad2Deg);
        foreach (var b in boat.Root.Craft)
            for (int m = 0; m < b.MastCount; m++) if (b.SailOf(m) != null) b.SailOf(m).sheet = Mathf.MoveTowards(b.SailOf(m).sheet, b.SailOf(m).BestSheet(), 40f * GameClock.PhysicsStep);
    }
}
