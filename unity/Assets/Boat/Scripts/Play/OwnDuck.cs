using UnityEngine;

// One's own body ducks by itself under what hangs low (the houses at home are built as such houses were, their eaves, awnings and lamps between a stoop and a head's height): the eyes go down until the top of the head is clear of it, a little before one is under it, and come up again behind it.
public static class OwnDuck
{
    public const float Crown = 0.12f, Clear = 0.08f, EyesLeast = 1.05f, Ahead = 0.3f, AheadMost = 1.6f, Every = 0.2f, Swift = 5f;

    public static float By(float eyesUp, Vector3 feet, Vector3 going, System.Func<Vector3, float> over)
    {
        going.y = 0f;
        var ahead = Vector3.ClampMagnitude(going * Ahead, AheadMost);
        int looks = Mathf.CeilToInt(ahead.magnitude / Every);
        float low = over(feet);
        for (int k = 1; k <= looks; k++) low = Mathf.Min(low, over(feet + ahead * (k / (float)looks)));
        return Mathf.Clamp(feet.y + eyesUp + Crown + Clear - low, 0f, eyesUp - EyesLeast);
    }
}
