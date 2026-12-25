using System.Collections;
using UnityEngine;

// The scripted crew's one player sitting down for a passage to hurry, and standing up again (CityPassage, CitySailIn).
public static class PassageCrew
{
    public static IEnumerator Sit()
    {
        var s = Sailor.Mine;
        s.TestTake(null, Vector2.zero);
        s.TestMove(Vector2.zero);
        s.TestRun(false);
        yield return MeasurerWait.Real(0.8f);
        s.TestRest();
        yield return MeasurerWait.Real(0.6f);
    }

    public static IEnumerator Stand()
    {
        Sailor.Mine.TestJump();
        yield return MeasurerWait.Real(0.6f);
    }
}
