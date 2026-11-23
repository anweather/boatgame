// A two-player test's helper (-net-test-still; R03 moved it out of NetSession): this machine's player stands still, whatever input there is (a pad left plugged in drifts).
using UnityEngine;

public class NetStillTest : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Register() => NetTests.Add<NetStillTest>("-net-test-still");

    void Update()
    {
        using var cost = Cost.Of("NetStillTest.Update");
        if (Sailor.Mine == null) return;
        Sailor.Mine.TestLook(() => null);
        enabled = false;
    }
}
