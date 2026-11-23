// The debug panel's rows of the helm's boat (R03, PanelRows): its name, speed, heading and whether aground; the wind and the point of sail (the glossary's, by the angle between the bow and where the wind comes from); the sail's set and trim; heel, leeway, oars and rudder; the sea, the wetted hull and the sky; the water in the hull; and how hard the mast and the beams work (the sign before they break, D2) with what just happened. The panel is drawn only with a boat that has a sail on a sea.
using UnityEngine;

public static class BoatReadout
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Register()
    {
        PanelRows.Needs(100, helm => Sea.Instance != null && helm.Boat.Sail != null);
        PanelRows.Line(100, Boat);
        PanelRows.Line(400, helm => "\n" + Strains(helm, helm.Boat));
    }

    static string Boat(Helm helm)
    {
        var boat = helm.Boat;
        var sea = Sea.Instance;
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

        return
            $"<b>{boat.design.name}</b>   {knots:0.0} kn{(boat.Root.Aground ? "  <color=#ff6655><b>aground</b></color>" : "")}   heading {heading:000}\n" +
            $"Wind {sea.weather.Name} ({sea.weather.WindSpeed:0} m/s, now {sea.WindAt(boat.transform.position).magnitude:0}), {offWind:0}° off the bow: <b>{point}</b>\n" +
            $"Sail {set}, sheet {sail.sheet:0}°, boom {sail.Boom:0}°, {trim}{(helm.autoTrim && !helm.aboard ? "  [auto-trim]" : "")}\n" +
            $"Heel {heel:0}°   leeway {leeway:0}°   oars {boat.Oars.port:0.0} / {boat.Oars.starboard:0.0}   rudder {boat.Rudder.angle:0}°\n" +
            $"Sea {sea.Waves.SignificantHeight:0.0} m   wetted {boat.Hull.WettedArea:0.0} m²   {(Sky.Instance != null ? $"{(int)Sky.Instance.hour:00}:{(int)(Sky.Instance.hour % 1f * 60f):00}  " : "")}sky: {(Sky.Instance != null ? Sky.Instance.Summary + (Sky.Instance.driveSea ? "" : " (wind by hand)") : "-")}\n" +
            Water(boat.Bilge);
    }

    static string Strains(Helm helm, Boat boat)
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
        string news = null;
        if (GameClock.Time - root.NewsAt < 6f) news = root.News;
        foreach (var b in root.Craft) if (GameClock.Time - b.NewsAt < 6f) news = b.News;
        var s2 = helm.sailor;
        if (helm.aboard && s2 != null && GameClock.Time - s2.SaidAt < 6f && s2.SaidAt > root.NewsAt) news = s2.Said;
        if (!string.IsNullOrEmpty(news)) text += $"\n<color=#ffcc55>{news}</color>";
        return text;
    }

    static string Water(Bilge b)
    {
        if (b.Hold <= 0f) return "Water runs through or off (it never fills)";
        string holed = b.holed > 0.01f ? $"  <color=#ff6655>holed, {b.holed:0.0} L/s</color>" : "";
        string state = holed + (b.Swamped ? "<color=#ff6655><b>swamped</b></color>" : b.Inflow > 0.001f ? "<color=#ffcc55>shipping water</color>" : "");
        string bail = b.bailers > 0 ? $"  bailing {b.Outflow * 1000f:0} L/s" : "";
        return $"Water in the hull {b.Water * 1000f:0} L of {b.Hold * 1000f:0} ({b.Fill:P0}) {state}{bail}";
    }

    static string PointOfSail(float offWind, bool square)
    {
        if (offWind < (square ? 60f : 42f)) return "in irons";
        if (offWind < 100f) return "close reach";
        if (offWind < 155f) return "broad reach";
        return "run";
    }
}
