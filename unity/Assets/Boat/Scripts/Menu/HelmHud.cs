using UnityEngine;

// What is on the screen while the game is played. The game itself puts no words there (the user, 2026-11-15:
// "minimal with no text"): what a crew needs to know they see and hear (the wind's lines, the pennant, the sea, the
// boat). All there is is a soft ring on a thing a hand can take hold of (AimRing), the dark as one washes up or comes to after a knock, and,
// before a new game, the screen while its islands are made (IslandsBeingMade). The debug panel in a corner (F2 shows
// it, H its keys: DebugPanel) and a playtest note (F10: PlaytestNote) are a tester's.
public class HelmHud : MonoBehaviour
{
    public Helm helm;
    [Tooltip("The debug panel: shut until F2 opens it (the game itself shows nothing but the ring).")]
    public bool show = false, showKeys = true;

    readonly AimRing ring = new();
    readonly PlaytestNote note = new();
    readonly IslandsBeingMade making = new();
    DebugPanel panel;

    void Awake() => useGUILayout = false;

    Sailor Aboard => helm != null && helm.aboard ? helm.sailor : null;

    void Update()
    {
        using var cost = Cost.Of("HelmHud.Update");
        ring.Learn(Aboard);
        var kb = UnityEngine.InputSystem.Keyboard.current;
        if (kb == null) return;
        if (kb.hKey.wasPressedThisFrame) showKeys = !showKeys;
        if (kb.f2Key.wasPressedThisFrame) show = !show;
        if (kb.f10Key.wasPressedThisFrame) note.Take();
    }

    void OnGUI()
    {
        using var cost = Cost.Of("HelmHud.OnGUI");
        if (Castaway.Instance != null && Castaway.Instance.Waiting)
        {
            making.Draw(Castaway.Instance.Hold);
            return;
        }
        var boat = helm != null ? helm.Boat : null;
        var sea = SeaInScene.Handed.InScene;
        if (boat == null || sea == null || boat.Sail == null) return;
        panel ??= new DebugPanel();
        note.Draw();
        if (Aboard != null) ring.Draw(Aboard);
        if (WashUp.Instance != null) WashUp.Instance.Draw(Aboard != null ? Aboard.Knocked.EyesShut : 0f);
        if (show) panel.Draw(DebugReadout.Text(helm, boat, sea, showKeys));
    }
}
