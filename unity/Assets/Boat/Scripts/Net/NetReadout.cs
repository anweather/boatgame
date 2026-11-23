// The debug panel's rows of playing together (R03, PanelRows): how the session stands, and the voices.
using UnityEngine;

public static class NetReadout
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Register()
    {
        PanelRows.Line(700, _ => NetSession.Instance != null ? "\n<b>Together:</b> " + NetSession.Instance.Status : "");
        PanelRows.Line(710, _ => NetSession.Instance != null && NetVoice.Instance != null ? "   <b>Voice:</b> " + NetVoice.Instance.Status : "");
    }
}
