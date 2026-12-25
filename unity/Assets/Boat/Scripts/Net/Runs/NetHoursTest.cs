using System.Globalization;
using UnityEngine;

// Two players far apart each see their own hour (W21; tools/make/net.mjs <folder> 70 local hours), on both copies (-net-test-hours). Both begin aboard the raft off the village; the host moves home's hour to 17:00 at one shared moment, and the joiner flies 30 km east (three hours later there) and hangs 30 m over the sea looking west. Every 5 s of the shared clock each copy logs a NET HOURS line: home's hour, the hour where its eye is, its eye's place and latitude and the sun's height there; at 45 s each saves a picture of its sky (host-hour.png, joiner-hour.png in its film folder).
public class NetHoursTest : NetRun
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RegisterRun() => NetSession.RunWhenAsked("-net-test-hours", go => go.AddComponent<NetHoursTest>());

    public const float HomeHourAsked = 17f, EastMetres = 30000f, Over = 30f, FliesAt = 16f, PicturedAt = 45f;

    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    bool shifted, flying, pictured;
    double nextLog;

    static Vector3 Away => new(World.HomeCentre.x + EastMetres, Over, World.HomeCentre.y);

    void Update()
    {
        using var cost = Cost.Of("NetHoursTest.Update");
        var s = Sailor.Mine;
        var sky = theSky.InScene;
        if (!InSession || s == null || sky == null || HostAlone || GameClock.Time < 12f) return;
        bool host = Net.IsServer;
        if (host && !shifted)
        {
            shifted = true;
            sky.ShiftHourAt(Mathf.Repeat(HomeHourAsked - sky.HourAt(GameClock.World), Warmth.HoursADay), SwitchPlan.DayMovesAt(GameClock.Now));
            Debug.Log("NET HOURS the host moves home's hour to " + HomeHourAsked.ToString(CultureInfo.InvariantCulture));
        }
        if (!host && GameClock.Time >= FliesAt)
        {
            if (!flying)
            {
                flying = true;
                s.Fly(true);
                Debug.Log("NET HOURS the joiner flies 30 km east");
            }
            s.Strand(Away, 270f);
        }
        if (Due(ref nextLog, 5.0))
        {
            Log(host, sky);
        }
        if (!pictured && GameClock.Time >= PicturedAt)
        {
            pictured = true;
            RunFilm.Take(Named(host) + "-hour.png");
            Debug.Log("NET HOURS a picture of the " + (host ? "host's" : "joiner's") + " sky" + RunFilm.NoFolder);
        }
    }

    static void Log(bool host, Sky sky)
    {
        var eye = Camera.main != null ? Camera.main.transform.position : Vector3.zero;
        float sun = Mathf.Asin(Sky.SunDirection(sky.HourHere, sky.Latitude).y) * Mathf.Rad2Deg;
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET HOURS {0} world={1:0.0} home={2:0.000} here={3:0.000} eye={4:0},{5:0} latitude={6:0.00} sun={7:0.0}",
            Named(host), GameClock.World, sky.HourAt(GameClock.World), sky.HourHere, eye.x, eye.z, sky.Latitude, sun));
    }
}
