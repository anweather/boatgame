using UnityEngine;

// The grey that closes over the eyes while whoever was held fast is set back (People/SetFree): the same grey as over the edge of the city above the clouds; it is there only while it closes and lifts.
public sealed class HeldFastShown : MonoBehaviour
{
    const float Grey = 0.62f;

    SetFree of;

    public static HeldFastShown Make(SetFree of)
    {
        var shown = new GameObject("The grey over whoever is set free").AddComponent<HeldFastShown>();
        shown.of = of;
        return shown;
    }

    void OnGUI()
    {
        using var cost = Cost.Of("HeldFastShown.OnGUI");
        if (!of.Falls)
        {
            enabled = false;
            return;
        }
        if (Event.current.type != EventType.Repaint) return;
        GUI.color = new Color(Grey, Grey, Grey * 1.04f, of.Dark);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = Color.white;
    }
}
