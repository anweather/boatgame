// What a boat holds only on the machine that runs her (#1407): the lashed tiller's course, her leaks, her sails' burns and parted sheets, the harpoon gun's state and what its line holds (B519), and her motion; written by her runner, restored by the machine that takes her over, so a handover forgets nothing.
using UnityEngine;

public struct BoatKeepings : System.IEquatable<BoatKeepings>
{
    public const int MostSails = 4;

    public float pegHeading;
    public bool pegByWheel;
    public float holed, fought, burnt;
    public float sailBurnt0, sailBurnt1, sailBurnt2, sailBurnt3;
    public byte sheetsParted;
    public Vector3 going, spin;
    public byte gun, gunHeld;
    public ulong gunHeldBoat;
    public Vector3 gunAt, gunGoing, gunHeldLocal;
    public float gunWound;

    public const byte HeldNothing = 0, HeldFast = 1, HeldBoat = 2;

    public static BoatKeepings Of(BoatStep step, float pegHeading, bool pegByWheel, Vector3 going, Vector3 spin)
    {
        var k = new BoatKeepings { pegHeading = pegHeading, pegByWheel = pegByWheel, going = going, spin = spin };
        if (step == null) return k;
        k.holed = step.Bilge.holed;
        k.fought = step.Bilge.fought;
        k.burnt = step.Bilge.burnt;
        for (int m = 0; m < step.Sails.Length && m < MostSails; m++)
        {
            k.SetSailBurnt(m, step.Sails[m].Burnt);
            if (step.Sails[m].SheetParted) k.sheetsParted |= (byte)(1 << m);
        }
        return k;
    }

    public void Into(BoatStep step)
    {
        if (step == null) return;
        step.Bilge.holed = holed;
        step.Bilge.fought = fought;
        step.Bilge.burnt = burnt;
        for (int m = 0; m < step.Sails.Length && m < MostSails; m++)
        {
            step.Sails[m].Burn(SailBurnt(m));
            step.Sails[m].SheetParted = (sheetsParted & (1 << m)) != 0;
        }
    }

    public float SailBurnt(int m) => m switch { 0 => sailBurnt0, 1 => sailBurnt1, 2 => sailBurnt2, 3 => sailBurnt3, _ => 0f };

    public void SetSailBurnt(int m, float share)
    {
        if (m == 0) sailBurnt0 = share;
        else if (m == 1) sailBurnt1 = share;
        else if (m == 2) sailBurnt2 = share;
        else if (m == 3) sailBurnt3 = share;
    }

    public bool SameButMotion(BoatKeepings o) => pegHeading == o.pegHeading && pegByWheel == o.pegByWheel && holed == o.holed && fought == o.fought && burnt == o.burnt
        && sailBurnt0 == o.sailBurnt0 && sailBurnt1 == o.sailBurnt1 && sailBurnt2 == o.sailBurnt2 && sailBurnt3 == o.sailBurnt3 && sheetsParted == o.sheetsParted
        && gun == o.gun && gunHeld == o.gunHeld && gunHeldBoat == o.gunHeldBoat && gunHeldLocal == o.gunHeldLocal;

    public bool Equals(BoatKeepings o) => SameButMotion(o) && going == o.going && spin == o.spin && gunAt == o.gunAt && gunGoing == o.gunGoing && gunWound == o.gunWound;

    public override bool Equals(object o) => o is BoatKeepings k && Equals(k);

    public override int GetHashCode() => System.HashCode.Combine(pegHeading, holed, fought, burnt, sailBurnt0, sheetsParted, going, System.HashCode.Combine(spin, gun, gunHeldBoat, gunAt));
}
