using UnityEngine;

// The sailing test's readout (a debug panel, not the game's UI): the boat, its speed and heading, the
// wind and the point of sail, the sail's trim, heel and leeway, and the keys. The words are the
// glossary's (docs/GLOSSARY.md).
public class HelmHud : MonoBehaviour
{
    public Helm helm;
    public bool showKeys = true;

    GUIStyle style;

    void Update()
    {
        if (UnityEngine.InputSystem.Keyboard.current?.hKey.wasPressedThisFrame == true) showKeys = !showKeys;
    }

    void OnGUI()
    {
        var boat = helm != null ? helm.Boat : null;
        var sea = Sea.Instance;
        if (boat == null || sea == null || boat.Sail == null) return;
        style ??= new GUIStyle(GUI.skin.label) { fontSize = 15, richText = true };

        var v = boat.Body.linearVelocity;
        var flat = new Vector3(v.x, 0f, v.z);
        var fwd = Vector3.ProjectOnPlane(boat.transform.forward, Vector3.up).normalized;
        float knots = flat.magnitude * 1.94384f;
        float heading = (Mathf.Atan2(fwd.x, fwd.z) * Mathf.Rad2Deg + 360f) % 360f;
        float leeway = flat.magnitude > 0.3f ? Vector3.SignedAngle(fwd, flat, Vector3.up) : 0f;
        float heel = Vector3.SignedAngle(Vector3.ProjectOnPlane(Vector3.up, boat.transform.forward), boat.transform.up, boat.transform.forward);

        var wind = sea.weather.Wind;
        var from = -new Vector3(wind.x, 0f, wind.z).normalized;
        float offWind = Vector3.Angle(fwd, from);
        string point = PointOfSail(offWind, boat.design.squareSail);
        var sail = boat.Sail;
        string trim = sail.set < 0.01f ? "furled" : sail.Luffing ? "<color=#ffcc55>luffing</color>" : sail.AngleOfAttack > 35f ? "stalled (let out)" : "drawing";
        string set = sail.set > 0.99f ? "full" : sail.set > 0.01f ? "reefed" : "furled";

        var text =
            $"<b>{boat.design.name}</b>   {knots:0.0} kn{(boat.Root.Aground ? "  <color=#ff6655><b>aground</b></color>" : "")}   heading {heading:000}\n" +
            $"Wind {sea.weather.Name} ({sea.weather.WindSpeed:0} m/s, now {sea.WindAt(boat.transform.position).magnitude:0}), {offWind:0}° off the bow: <b>{point}</b>\n" +
            $"Sail {set}, sheet {sail.sheet:0}°, boom {sail.Boom:0}°, {trim}{(helm.autoTrim && !helm.aboard ? "  [auto-trim]" : "")}\n" +
            $"Heel {heel:0}°   leeway {leeway:0}°   oars {boat.Oars.port:0.0} / {boat.Oars.starboard:0.0}   rudder {boat.Rudder.angle:0}°\n" +
            $"Sea {sea.Waves.SignificantHeight:0.0} m   wetted {boat.Hull.WettedArea:0.0} m²   {(Sky.Instance != null ? $"{(int)Sky.Instance.hour:00}:{(int)(Sky.Instance.hour % 1f * 60f):00}  " : "")}sky: {(Sky.Instance != null ? Sky.Instance.Summary + (Sky.Instance.driveSea ? "" : " (wind by hand)") : "-")}\n" +
            Water(boat.Bilge);
        // The birds in sight: a sign of land, and of which way it lies (D14).
        if (Birds.Instance != null) text += $"\nBirds: {Birds.Instance.Seen()}";
        Box(new Rect(12, 12, 560, 168), text);

        if (helm.aboard && helm.sailor != null) Hands(helm.sailor);
        Strains(boat);

        if (showKeys)
            Box(new Rect(12, Screen.height - 132, 700, 120), helm.aboard
                ? "WASD walk · mouse look · left / right mouse button: take hold with the left / right hand\n" +
                  "What you hold decides what WASD does · Esc frees the mouse\n" +
                  "F1 helm keys · Tab next boat · Backspace reset · [ ] , . wind (\\ the weather's again) · 9 0 time of day   (H hides this)"
                : "W/S row · A/D steer · Q/E sheet in/out · R raise · F reef/furl · Space auto-trim · B bail\n" +
                  "Tab next boat · Backspace reset · RMB look · wheel zoom · F1 aboard (hands)\n" +
                  "[ ] wind strength (\\ back to the weather) · , . wind direction · 9 0 time of day   (H hides this)");
    }

    // Aboard: a dot where you look, what you'd take hold of, and what each hand holds.
    void Hands(Sailor s)
    {
        float cx = Screen.width * 0.5f, cy = Screen.height * 0.5f;
        GUI.color = s.LookingAt != null ? new Color(1f, 0.9f, 0.5f) : new Color(1f, 1f, 1f, 0.6f);
        GUI.DrawTexture(new Rect(cx - 3, cy - 3, 6, 6), Texture2D.whiteTexture);
        GUI.color = Color.white;
        if (s.LookingAt != null)
            GUI.Label(new Rect(cx + 12, cy - 10, 400, 24), $"<b>{s.LookingAt.Label}</b>  ({s.LookingAt.Use})", style);
        string Held(int i) => s.Holding[i] != null ? $"<b>{s.Holding[i].Label}</b> ({s.Holding[i].Use})" : "empty";
        Box(new Rect(12, 152, 560, 52), $"Left hand: {Held(0)}\nRight hand: {Held(1)}");
    }

    // How hard the mast and the beams are working (the sign before they break, D2), and what just happened.
    void Strains(Boat boat)
    {
        var root = boat.Root;
        string Strain(float s) => s > 0.8f ? $"<color=#ff6655><b>{s:P0}</b></color>" : s > 0.6f ? $"<color=#ffcc55>{s:P0}</color>" : $"{s:P0}";
        var text = boat.MastBroken ? "Mast <color=#ff6655><b>broken</b></color>" : $"Mast strain {Strain(boat.MastStrain)}";
        if (root.Beams.Count > 0)
        {
            float worst = 0f;
            foreach (var b in root.Beams) worst = Mathf.Max(worst, b.Strain);
            text += $"   {root.Beams.Count} beam{(root.Beams.Count == 1 ? "" : "s")}, strain {Strain(worst)}";
        }
        Box(new Rect(Screen.width - 372, 12, 360, 30), text);
        string news = null;
        if (Time.time - root.NewsAt < 6f) news = root.News;
        foreach (var b in root.Craft) if (Time.time - b.NewsAt < 6f) news = b.News;
        var s2 = helm.sailor;
        if (helm.aboard && s2 != null && Time.time - s2.SaidAt < 6f && s2.SaidAt > root.NewsAt) news = s2.Said;
        if (!string.IsNullOrEmpty(news)) Box(new Rect(Screen.width * 0.5f - 300, Screen.height * 0.68f, 600, 30), news);
    }

    static string Water(Bilge b)
    {
        if (b.Hold <= 0f) return "Water runs through or off (it never fills)";
        string holed = b.holed > 0.01f ? $"  <color=#ff6655>holed, {b.holed:0.0} L/s</color>" : "";
        string state = holed + (b.Swamped ? "<color=#ff6655><b>swamped</b></color>" : b.Inflow > 0.001f ? "<color=#ffcc55>shipping water</color>" : "");
        string bail = b.bailers > 0 ? $"  bailing {b.Outflow * 1000f:0} L/s" : "";
        return $"Water in the hull {b.Water * 1000f:0} L of {b.Hold * 1000f:0} ({b.Fill:P0}) {state}{bail}";
    }

    void Box(Rect r, string text)
    {
        GUI.color = new Color(0f, 0f, 0f, 0.45f);
        GUI.DrawTexture(r, Texture2D.whiteTexture);
        GUI.color = Color.white;
        GUI.Label(new Rect(r.x + 8, r.y + 6, r.width - 16, r.height - 12), text, style);
    }

    // The glossary's points of sail by the angle between the bow and where the wind comes from.
    static string PointOfSail(float offWind, bool square)
    {
        if (offWind < (square ? 60f : 42f)) return "in irons";
        if (offWind < 100f) return "close reach";
        if (offWind < 155f) return "broad reach";
        return "run";
    }
}
