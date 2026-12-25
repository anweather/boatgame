// A boat sailed from her helm, her sail place (B359, D51; every boat with a sail since B369, D52; B371): how much sail the hand on the wheel or tiller wants, moved by forward and back from furled to full and held where it is let go, and her crew's work on it each step: each sail hauled up or down to it and its sheet trimmed to the wind at a hand's pace, so it is seen to move, unless a player holds that sail's line; her painter cast off once sail is wanted. Her sail all in and the hand still held back, a rowing crew back her oars for as long as it is held (OarsBack), and with left or right held too they pull one side against the other (#1711); rowed ahead she is from her oar place alone (BoatStep). Plain C#, built in the core; BoatStep runs it.
using UnityEngine;

public enum SailOrder { Furled, Half, Full }

public sealed class WheelOrders
{
    public const float Dead = 0.15f, SetRate = 0.5f, HaulRate = 0.35f, TrimRate = 40f, HalfFrom = 0.25f, FullFrom = 0.75f, BackAfter = 0.6f;

    public SailOrder Order => BandOf(Wanted);
    public float Wanted { get; private set; }
    public bool Given { get; private set; }
    public bool CastOffAsked { get; private set; }
    public int Changes { get; private set; }
    public bool OarsBack { get; private set; }
    float heldBack;

    public static bool OrdersTheOars(BoatDesign d) => SailsFrom(d) && d.crewedOars;

    public string Said() => OarsBack ? "Back the oars" : Said(Order);

    public bool HearTheOars(float lever, float dt)
    {
        bool was = OarsBack;
        heldBack = lever <= -Dead && Given && Wanted <= 0f ? heldBack + dt : 0f;
        OarsBack = heldBack >= BackAfter;
        return OarsBack && !was;
    }

    public static (float port, float starboard) Backed(float steer)
    {
        float turn = Mathf.Abs(steer) < Dead ? 0f : Mathf.Clamp(steer, -1f, 1f);
        return (-1f + 2f * Mathf.Max(0f, turn), -1f + 2f * Mathf.Max(0f, -turn));
    }

    public static SailOrder BandOf(float wanted) => wanted >= FullFrom ? SailOrder.Full : wanted >= HalfFrom ? SailOrder.Half : SailOrder.Furled;

    public static bool SailsFrom(BoatDesign d) => d.sailArea > 0f && d.motorPush <= 0f;

    public static bool PlayersTake(BoatDesign d, Grip g) => g switch
    {
        Grip.Sheet or Grip.Halyard => !SailsFrom(d),
        Grip.Oar => !d.crewedOars,
        _ => true,
    };

    public static float SetOf(SailOrder o) => o == SailOrder.Full ? 1f : o == SailOrder.Half ? 0.5f : 0f;

    public static string Said(SailOrder o) => o == SailOrder.Full ? "Full sail" : o == SailOrder.Half ? "Half sail" : "Furl the sails";

    public static float MostSet(Sail[] sails)
    {
        float most = 0f;
        foreach (var s in sails) most = Mathf.Max(most, s.set);
        return most;
    }

    public static SailOrder Nearest(Sail[] sails) => BandOf(MostSet(sails));

    public bool Hear(float lever, Sail[] sails, float dt)
    {
        if (Mathf.Abs(lever) < Dead) return false;
        var was = Given ? Order : (SailOrder)(-1);
        if (!Given) Wanted = MostSet(sails);
        Want(Wanted + lever * SetRate * dt);
        return Order != was;
    }

    public void Want(float wanted)
    {
        var was = Given ? Order : (SailOrder)(-1);
        Given = true;
        Wanted = Mathf.Clamp01(wanted);
        if (Wanted > 0f) CastOffAsked = true;
        if (Order != was) Changes++;
    }

    public bool Give(SailOrder from, int way, Sail[] sails)
    {
        var to = (SailOrder)Mathf.Clamp((int)from + way, (int)SailOrder.Furled, (int)SailOrder.Full);
        bool changed = !Given || to != Order;
        Want(SetOf(to));
        return changed;
    }

    public void Set(SailOrder o) => Set(SetOf(o));

    public void Set(float wanted)
    {
        Given = true;
        Wanted = Mathf.Clamp01(wanted);
    }

    public void Forget()
    {
        Given = false;
        OarsBack = false;
        heldBack = 0f;
        CastOffAsked = false;
    }

    public void CastOff() => CastOffAsked = false;

    public static float OffTheBow(Vector3 windInBoat) => Mathf.Abs(Mathf.Atan2(-windInBoat.x, -windInBoat.z) * Mathf.Rad2Deg);

    public void Work(Sail[] sails, bool[] handsOn, float dt)
    {
        if (!Given) return;
        for (int m = 0; m < sails.Length; m++)
        {
            if (handsOn != null && m < handsOn.Length && handsOn[m]) continue;
            var s = sails[m];
            s.set = Mathf.MoveTowards(s.set, Wanted, HaulRate * dt);
            s.sheet = Mathf.MoveTowards(s.sheet, s.BestSheet(), TrimRate * dt);
        }
    }
}
