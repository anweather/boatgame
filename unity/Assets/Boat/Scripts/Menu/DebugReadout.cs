using UnityEngine;

// The words of the debug panel (F2, DebugPanel): the boat, its speed and heading, the wind and the point of sail, the sail's trim, heel and leeway, the sea, the sky, the hands, the strains, what just happened, the clock when it does not run plain, the keys (H) and who plays together. The words are the glossary's (docs/design/GLOSSARY.md), those with a name of their own in HelmWords.
public static class DebugReadout
{
    const float Knots = 1.94384f, NewsFor = 6f;

    public static string Text(Helm helm, Boat boat, Sea sea, bool keys)
    {
        string text = Sailing(helm, boat, sea) + "\n" + Water(boat.Bilge);
        if (Birds.Instance != null) text += $"\nBirds: {Birds.Instance.Seen()}";
        if (Fish.Instance != null) text += $"\nFish: {Fish.Instance.Seen()}";
        if (helm.aboard && helm.sailor != null) text += Hands(helm.sailor);
        text += "\n" + Strains(helm, boat);
        if (GameClock.Multiplier != 1f) text += $"\n<color=#ffcc55><b>Game x{GameClock.Multiplier:0}</b> (all of it, the waves and the boats too)</color>";
        if (GameClock.Speed != 1f) text += $"\n<color=#ffcc55><b>Time x{GameClock.Speed:0}</b> (the day, the weather and the clouds; the waves keep their own speed)</color>";
        if (keys) text += "\n<color=#aaaaaa>" + HelmWords.Keys(helm.aboard) + "</color>";
        var net = Peers.Session;
        if (net != null) text += "\n<b>Together:</b> " + net.Status;
        if (net != null && net.Voice != null) text += "   <b>Voice:</b> " + net.Voice;
        return text;
    }

    static string Sailing(Helm helm, Boat boat, Sea sea)
    {
        var v = boat.Body.linearVelocity;
        var flat = new Vector3(v.x, 0f, v.z);
        var fwd = Vector3.ProjectOnPlane(boat.transform.forward, Vector3.up).normalized;
        float knots = flat.magnitude * Knots;
        float heading = (Mathf.Atan2(fwd.x, fwd.z) * Mathf.Rad2Deg + 360f) % 360f;
        float leeway = flat.magnitude > 0.3f ? Vector3.SignedAngle(fwd, flat, Vector3.up) : 0f;
        float heel = Vector3.SignedAngle(Vector3.ProjectOnPlane(Vector3.up, boat.transform.forward), boat.transform.up, boat.transform.forward);
        var wind = sea.weather.Wind;
        float offWind = Vector3.Angle(fwd, -new Vector3(wind.x, 0f, wind.z).normalized);
        var sail = boat.Sail;
        string set = sail.set > 0.99f ? "full" : sail.set > 0.01f ? "reefed" : "furled";
        return $"<b>{boat.design.name}</b>   {knots:0.0} kn{(boat.Root.Afloat.Aground ? "  <color=#ff6655><b>aground</b></color>" : "")}   heading {heading:000}\n" +
            $"Wind {sea.weather.Name} ({sea.weather.WindSpeed:0} m/s, now {sea.WindAt(boat.transform.position).magnitude:0}), {HelmWords.WindOffTheBow(offWind)}: <b>{HelmWords.PointOfSail(offWind, boat.design.squareSail)}</b>\n" +
            $"Sail {set}, sheet {sail.sheet:0}°, boom {sail.Boom:0}°, {HelmWords.Trim(sail.set < 0.01f, sail.Luffing, sail.AngleOfAttack > 35f)}{(helm.autoTrim && !helm.aboard ? "  [trims by itself]" : "")}\n" +
            $"Heel {heel:0}°   {HelmWords.SidewaysDrift(leeway)}   oars {boat.Oars.port:0.0} / {boat.Oars.starboard:0.0}   rudder {boat.Rudder.angle:0}°\n" +
            $"Sea {sea.Waves.SignificantHeight:0.0} m   wetted {boat.Hull.WettedArea:0.0} m²   {SkySaid()}";
    }

    static string SkySaid()
    {
        if (!SkyInScene.Handed.Here) return "sky: -";
        var sky = SkyInScene.Handed.InScene;
        return $"{(int)sky.HourHere:00}:{(int)(sky.HourHere % 1f * 60f):00}  sky: {sky.Summary + (sky.driveSea ? "" : " (wind by hand)")}";
    }

    static string Hands(Sailor hands)
    {
        string Held(int i) => hands.Holding[i] != null ? $"<b>{hands.Holding[i].Label}</b> ({hands.Holding[i].Use})" : "empty";
        string text = hands.Aboard ? "" : OffTheBoat(hands);
        if (hands.CouldBoard != null) text += $": take hold to climb aboard the {hands.CouldBoard.design.name}";
        text += $"\nLeft hand: {Held(0)}   Right hand: {Held(1)}";
        if (hands.LookingAt != null) text += $"\nLooking at: <b>{hands.LookingAt.Label}</b> ({hands.LookingAt.Use})";
        return text;
    }

    static string OffTheBoat(Sailor hands)
    {
        if (hands.Under > 0.05f) return $"\n<b>Under water</b> {hands.Under:0.0} m, breath {hands.Breath:P0}";
        if (!hands.Swimming) return "\n<b>Ashore</b>";
        return hands.HangingOn != null
            ? $"\n<b>Hanging on</b> to the {hands.HangingOn.design.name}: both hands and W haul you aboard ({hands.Climb:P0})"
            : "\n<b>Swimming</b> (look down and swim to dive)";
    }

    static string Strain(float s) => s > 0.8f ? $"<color=#ff6655><b>{s:P0}</b></color>" : s > 0.6f ? $"<color=#ffcc55>{s:P0}</color>" : $"{s:P0}";

    static string Strains(Helm helm, Boat boat)
    {
        var root = boat.Root;
        var text = boat.Rig.NeedsAMast ? "Mast <color=#ff6655><b>broken</b></color>" : $"Mast strain {Strain(boat.Rig.MastStrain)}";
        if (root.Lashing.Beams.Count > 0)
        {
            float worst = 0f;
            foreach (var b in root.Lashing.Beams) worst = Mathf.Max(worst, b.Strain);
            text += $"   {root.Lashing.Beams.Count} beam{(root.Lashing.Beams.Count == 1 ? "" : "s")}, strain {Strain(worst)}";
        }
        string news = News(helm, root);
        return string.IsNullOrEmpty(news) ? text : text + $"\n<color=#ffcc55>{news}</color>";
    }

    static string News(Helm helm, Boat root)
    {
        string news = null;
        if (GameClock.Time - root.NewsAt < NewsFor) news = root.News;
        foreach (var b in root.Craft) if (GameClock.Time - b.NewsAt < NewsFor) news = b.News;
        var s = helm.sailor;
        return helm.aboard && s != null && GameClock.Time - s.SaidAt < NewsFor && s.SaidAt > root.NewsAt ? s.Said : news;
    }

    static string Water(Bilge b)
    {
        if (b.Hold <= 0f) return "Water runs through or off (it never fills)";
        string holed = b.holed > 0.01f ? $"  <color=#ff6655>holed, {b.holed:0.0} L/s</color>" : "";
        string state = holed + (b.Swamped ? "<color=#ff6655><b>" + HelmWords.Full + "</b></color>" : b.Inflow > 0.001f ? "<color=#ffcc55>" + HelmWords.TakingOn + "</color>" : "");
        string bail = b.bailers > 0 ? $"  bailing {b.Outflow * 1000f:0} L/s" : "";
        return $"Water in the hull {b.Water * 1000f:0} L of {b.Hold * 1000f:0} ({b.Fill:P0}) {state}{bail}";
    }
}
