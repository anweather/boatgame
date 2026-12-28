using System.Globalization;
using System.IO;
using System.Text;
using Unity.Netcode;
using UnityEngine;

// What this machine sees, a line a second into the file it was given (-net-report), for tools/make/net.mjs to set two machines' side by side (tools/lib/reports.mjs reads it): the session and the shared clock, every boat, the wind, the pace, the sky, the ties, the players and the voices, in that order.
public static class NetReport
{
    public static void Write(string file, NetworkManager net, ISky sky, ISea sea)
    {
        var line = new StringBuilder();
        Clock(line, net, sky);
        Boats(line, sea);
        if (sea.Here) Wind(line, sea);
        var pace = Pace.Settings;
        ThePace(line, pace);
        if (sky.InScene != null) Overhead(line, sky.InScene, sea, pace);
        Ties(line);
        Players(line);
        Voices(line);
        File.AppendAllText(file, line + "\n");
    }

    static void Add(StringBuilder line, string format, params object[] values) => line.Append(string.Format(CultureInfo.InvariantCulture, format, values));

    static void Clock(StringBuilder line, NetworkManager net, ISky sky) =>
        Add(line, "t={0:0.0} {1} listening={2} clients={3} clock={4:0.00} world={5:0.00} hour={6:0.000} times={7:0.0} jumps={8} here={9:0.000} took={10:0.000}",
            GameClock.RealSeconds, net.IsServer ? "host" : net.IsClient ? "client" : "alone", net.IsListening, net.IsServer ? net.ConnectedClientsIds.Count : -1,
            GameClock.Now, GameClock.World, sky.Here ? sky.HourAt(GameClock.World) : -1f, GameClock.Multiplier, Castaway.Instance != null ? Castaway.Instance.Jumps : -1, sky.Here ? sky.Hour : -1f, GameClock.FrameTookSeconds);

    static void Boats(StringBuilder line, ISea sea)
    {
        foreach (var b in Object.FindObjectsByType<Boat>(FindObjectsSortMode.None))
        {
            var at = b.transform.position;
            var pennant = b.Rig.PennantPoints;
            Add(line, " | {0} at ({1:0.00},{2:0.00},{3:0.00}) water={4:0.00} heading={5:0} rudder={6:0} roll={7:0.0} blade={8:0.0} pennant={9:0.0}/{10:0.0}{11}", b.ownRaft ? b.name : b.design.name, at.x, at.y, at.z,
                sea.HeightAt(at), b.transform.eulerAngles.y, b.Rudder != null ? b.Rudder.angle : 0f,
                Mathf.Atan2(b.transform.right.y, b.transform.up.y) * Mathf.Rad2Deg, b.Look.RudderBladeAngle, Mathf.Atan2(pennant.x, pennant.z) * Mathf.Rad2Deg, Mathf.Asin(Mathf.Clamp(-pennant.y, -1f, 1f)) * Mathf.Rad2Deg, b.Stowed ? " stowed" : "");
        }
    }

    static void Wind(StringBuilder line, ISea sea)
    {
        var w = sea.Weather;
        var cast = Castaway.Instance;
        double until = cast != null ? cast.BreezeUntil : double.NegativeInfinity;
        Add(line, " | wind toward {0:0.00} at {1:0.000} breeze {2}", Mathf.Repeat(Mathf.Atan2(w.windToward.x, w.windToward.y) * Mathf.Rad2Deg, 360f), w.windStrength,
            double.IsPositiveInfinity(until) ? "blowing" : double.IsNegativeInfinity(until) ? "none" : "until " + until.ToString("0.0", CultureInfo.InvariantCulture));
    }

    static void ThePace(StringBuilder line, PaceSettings pace)
    {
        Add(line, " | pace day={0:0.###} begins={1:0.###} weather={2:0.###} from={3:0.###} weathertime={4:0.00}", pace.dayMinutes, pace.startHour, pace.weatherPace, pace.weatherStart, Pace.WeatherNow);
        Add(line, " storms every={0:0.###} lasting={1:0.###} signs={2:0.###} quiet={3:0.###}", pace[Storms.StormDays], pace[Storms.StormMinutes], pace[Storms.SignMinutes], pace[Storms.QuietDays]);
        Add(line, " home={0:0.###} fade={1:0.###} homeshare={2:0.###}", pace[Storms.HomeKm], pace[Storms.HomeFadeKm], pace[Storms.HomeShare]);
        line.Append(" kinds");
        foreach (var setting in WeatherKinds.Settings) line.Append(' ').Append(setting.name).Append('=').Append(pace[setting].ToString("0.###", CultureInfo.InvariantCulture));
    }

    static void Overhead(StringBuilder line, Sky sky, ISea sea, PaceSettings pace)
    {
        var eye = Camera.main != null ? Camera.main.transform.position : Vector3.zero;
        Add(line, " storm={0:0.0000} stormnow={1:0.0000}", sky.Here.storm,
            WeatherAhead.At(sky.seed, World.Of(new Vector2(eye.x, eye.z)), GameClock.World, pace, sky.HourShift, sky.Latitude, new WeatherCells.Systems()).storm);
        Add(line, " calm={0:0.0000}", sky.CalmHere);
        Add(line, " sun={0:0.0} windspeed={1:0.00}", Mathf.Asin(Sky.SunDirection(sky.hour, sky.Latitude).y) * Mathf.Rad2Deg, sea.Here ? sea.Weather.WindSpeed : -1f);
        Add(line, " fog={0:0.0000} see={1:0.0}", sky.FogHere, sky.SeeHere);
    }

    static void Ties(StringBuilder line)
    {
        foreach (var b in Object.FindObjectsByType<Boat>(FindObjectsSortMode.None))
            if (b.Afloat.TiedTo != null)
                Add(line, " | {0} tied to post {1} on {2:0.0} m, {3:0.0} m from it", b.design.name, b.Afloat.TiedTo.Index, b.Afloat.TieLength, (b.Afloat.TiedTo.Top - b.transform.TransformPoint(b.Gear.PainterCleat)).magnitude);
    }

    static void Players(StringBuilder line)
    {
        foreach (var s in Object.FindObjectsByType<NetSailor>(FindObjectsSortMode.None))
            if (s.Placed)
                Add(line, " | player {0}{1} at ({2:0.00},{3:0.00},{4:0.00}) on {5}", s.OwnerClientId, s.IsOwner ? " (me)" : "", s.Eyes.x, s.Eyes.y, s.Eyes.z, s.BoatName);
    }

    static void Voices(StringBuilder line)
    {
        var v = NetVoice.Instance;
        if (v != null) Add(line, " | voice {0} others={1} placed={2} heard={3:0.0000}", v.Channel != null ? "on" : v.Problem ?? "off", v.Others, v.Placed, v.HeardLevel);
    }
}
