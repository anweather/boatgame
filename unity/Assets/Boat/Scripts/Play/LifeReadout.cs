// The debug panel's rows of life (R03, PanelRows): the birds in sight, a sign of land and of which way it lies (D14), and the fish.
using UnityEngine;

public static class LifeReadout
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Register()
    {
        PanelRows.Line(200, _ => Birds.Instance != null ? $"\nBirds: {Birds.Instance.Seen()}" : "");
        PanelRows.Line(210, _ => Fish.Instance != null ? $"\nFish: {Fish.Instance.Seen()}" : "");
    }
}
