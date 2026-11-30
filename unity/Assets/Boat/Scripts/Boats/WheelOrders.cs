// A boat sailed from her helm (B359, D51; every boat with a sail since B369, D52): what the hand on the wheel or tiller orders with forward and back (furled, half sail, full sail), and her crew's work on it each step: each sail hauled up or down to the order and its sheet trimmed to the wind at a hand's pace, so it is seen to move, unless a player holds that sail's line; her oars rowed, and her sails taken in, while the wind is foul or calm; her painter cast off once sail is ordered. Plain C#, built in the core; BoatStep runs it.
using UnityEngine;

public enum SailOrder { Furled, Half, Full }

public sealed class WheelOrders
{
    public const float PressedPast = 0.5f, RepeatAfter = 0.8f, HaulRate = 0.35f, TrimRate = 40f;
    public const float Calm = 1.5f, FoulWithin = 50f, FairPast = 60f;

    public SailOrder Order { get; private set; }
    public bool Given { get; private set; }
    public bool Rowing { get; private set; }
    public bool CastOffAsked { get; private set; }
    public int Changes { get; private set; }

    float heldFor;
    int heldWay;

    public static bool SailsFrom(BoatDesign d) => d.sailArea > 0f && d.motorPush <= 0f;

    public static bool PlayersTake(BoatDesign d, Grip g) => g switch
    {
        Grip.Sheet or Grip.Halyard => !SailsFrom(d),
        Grip.Oar or Grip.Rowing => !d.crewedOars,
        _ => true,
    };

    public static float SetOf(SailOrder o) => o == SailOrder.Full ? 1f : o == SailOrder.Half ? 0.5f : 0f;

    public static float RowOf(SailOrder o) => o == SailOrder.Full ? 1f : o == SailOrder.Half ? 0.5f : 0f;

    public static string Said(SailOrder o) => o == SailOrder.Full ? "Full sail" : o == SailOrder.Half ? "Half sail" : "Furl the sails";

    public static SailOrder Nearest(Sail[] sails)
    {
        float most = 0f;
        foreach (var s in sails) most = Mathf.Max(most, s.set);
        return most > 0.75f ? SailOrder.Full : most > 0.25f ? SailOrder.Half : SailOrder.Furled;
    }

    public bool Hear(float lever, Sail[] sails, float dt)
    {
        int way = lever > PressedPast ? 1 : lever < -PressedPast ? -1 : 0;
        if (way == 0)
        {
            heldWay = 0;
            heldFor = 0f;
            return false;
        }
        bool fresh = way != heldWay;
        heldFor = fresh ? 0f : heldFor + dt;
        heldWay = way;
        if (!fresh && heldFor < RepeatAfter) return false;
        if (!fresh) heldFor = 0f;
        return Give(Given ? Order : Nearest(sails), way, sails);
    }

    public bool Give(SailOrder from, int way, Sail[] sails)
    {
        var to = (SailOrder)Mathf.Clamp((int)from + way, (int)SailOrder.Furled, (int)SailOrder.Full);
        bool changed = !Given || to != Order;
        Given = true;
        Order = to;
        if (to != SailOrder.Furled) CastOffAsked = true;
        if (changed) Changes++;
        return changed;
    }

    public void Set(SailOrder o)
    {
        Given = true;
        Order = o;
    }

    public void Forget()
    {
        Given = false;
        Rowing = false;
        CastOffAsked = false;
    }

    public void CastOff() => CastOffAsked = false;

    public static float OffTheBow(Vector3 windInBoat) => Mathf.Abs(Mathf.Atan2(-windInBoat.x, -windInBoat.z) * Mathf.Rad2Deg);

    public bool RowsIn(Vector3 windInBoat, bool crewRow = true)
    {
        if (!crewRow) return false;
        var flat = new Vector3(windInBoat.x, 0f, windInBoat.z);
        if (Order == SailOrder.Furled) return false;
        if (flat.magnitude < Calm) return true;
        float off = OffTheBow(flat);
        return Rowing ? off < FairPast : off < FoulWithin;
    }

    public float Work(Sail[] sails, bool[] handsOn, Vector3 windInBoat, float dt, bool crewRow = true)
    {
        if (!Given) return 0f;
        Rowing = RowsIn(windInBoat, crewRow);
        float set = Rowing ? 0f : SetOf(Order);
        for (int m = 0; m < sails.Length; m++)
        {
            if (handsOn != null && m < handsOn.Length && handsOn[m]) continue;
            var s = sails[m];
            s.set = Mathf.MoveTowards(s.set, set, HaulRate * dt);
            s.sheet = Mathf.MoveTowards(s.sheet, s.BestSheet(), TrimRate * dt);
        }
        return Rowing ? RowOf(Order) : 0f;
    }
}
