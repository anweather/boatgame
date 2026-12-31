using UnityEngine;

// What the dark screen says while a saved game is put back, and how it lifts, as plain rules (PauseMenuArriving draws it): the city's name where it is one, else that one's island is being made, or, aboard, the islands; never dark without a word.
public static class ArrivingSaid
{
    public const float Lifts = 1.5f, Quiet = 0.3f;
    public const string IslandMade = "Your island is being made", IslandsMade = "The islands are being made.";

    public static string At(bool? aboard, string city = null) => !string.IsNullOrEmpty(city) ? city : aboard is not { } afloat ? "" : afloat ? IslandsMade : IslandMade;

    public static float Dark(float lifting) => 1f - Mathf.Clamp01(lifting / Lifts);

    public static float Loud(float dark) => Mathf.Lerp(1f, Quiet, dark);

    public static bool FootSays(string line) => line != null && line != IslandsMade;
}
