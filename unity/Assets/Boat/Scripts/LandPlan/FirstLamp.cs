using UnityEngine;

// The lamp at the camp somebody left on the made starting cay (-first-lamp, off; needs -cay-made): where it hangs, cold, on its stick by the old fire, as a loose thing of its own number that a hand takes (LooseThings), and that it burns by night from the moment it has left that stick, in a hand, on the sand or aboard, on every machine the same with nothing sent. Read before the first island is made; every player in a crew must start with the same.
public static class FirstLamp
{
    public const string Flag = "-first-lamp";
    public const int Id = 70;
    public const float High = 0.29f, Wide = 0.18f, Mass = 1.1f, HangsUp = 1.62f, OffItsStick = 0.05f;

    public static readonly CayPlan.Spot Hangs = new(-16.8f, -2.6f);

    public static readonly bool On = CommandLine.Has(Flag);

    public static Vector3 PlaceOn(IslandPlan plan)
    {
        var at = plan.cay.World(Hangs);
        return new Vector3(at.x, plan.Height(at) + HangsUp, at.y);
    }

    public static bool HasLeft(Vector3 stick, Vector3 lamp) => (lamp - stick).sqrMagnitude > OffItsStick * OffItsStick;
}
