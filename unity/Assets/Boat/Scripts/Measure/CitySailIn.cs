using System.Collections;
using System.Globalization;
using System.IO;
using UnityEngine;

// The Debug page's sailing in to a great city measured (C71; tools/measure/city/visit.mjs): a game started with -sail-in <theme>:<seed> and -sail-in-measure <folder> sails the boat the jump brought (CitiesInWorld.SailInBoat) in from where it was put, its helm put over so the way it makes over the water (its bow while slower than Tracks) points at the quay's end, its leeway allowed for (steering the bow, the raft slid onto the beach beside the quay), its sheet trimmed by the Autopilot; says each SaysEvery the metres left and the speed, and at the end the minutes of the game's clock to within Arrived of the quay's end, the slowest frame on the way and how the city was laid (CITY VISIT SAIL IN); pictures sail-in-start and sail-in-arrived; arrived, the player steps onto the quay (QuayStep; sail-in-ashore). With -sail-in-hurry the player sits, so the passage hurries.
public class CitySailIn : MonoBehaviour
{
    const string Flag = "-sail-in-measure", HurryFlag = "-sail-in-hurry";
    const float Arrived = 30f, Longest = 1800f, SaysEvery = 20f, Tracks = 0.6f, ReadyWithin = 240f, PicturedAfter = 5f;

    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    string folder;
    CitiesInWorld cities;
    Boat boat;
    Autopilot pilot;
    SailInFilm film;
    long[] costSince = new long[0];
    float began, real, slowest, hurriedMost = 1f, left = float.MaxValue;
    string slowestWhen = "";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Listen()
    {
        if (!CommandLine.Has(Flag) || CityStart.In) return;
        new GameObject("City sail in").AddComponent<CitySailIn>().folder = SwitchValue.Folder(Flag, "city-sail-in");
    }

    static void Say(string line) => Debug.Log("CITY VISIT SAIL IN " + line);

    static string F(string format, params object[] args) => string.Format(Inv, format, args);

    float Minutes => (GameClock.Time - began) / 60f;

    bool ThereNow => left < Arrived;

    void Picture(string name) => ScreenCapture.CaptureScreenshot(Path.Combine(folder, name + ".png"));

    IEnumerator Start()
    {
        Directory.CreateDirectory(folder);
        film = new SailInFilm(Path.Combine(folder, "film"));
        float wait = GameClock.Time + ReadyWithin;
        while (GameClock.Time < wait && (CitiesInWorld.Instance == null || CitiesInWorld.Instance.SailInMetres <= 0f || CitiesInWorld.Instance.SailingIn)) yield return null;
        cities = CitiesInWorld.Instance;
        boat = cities != null ? cities.SailInBoat : null;
        if (cities == null || cities.SailInMetres <= 0f || boat == null)
        {
            Say("FAILED: no sailing in (start with -made-islands -aboard -sail-in <theme>:<seed>)");
            MeasuredEnd.Quit();
            yield break;
        }
        Say("begun: " + cities.SailInSaid);
        bool hurried = CommandLine.Has(HurryFlag);
        if (hurried)
        {
            yield return PassageCrew.Sit();
            Say(F("sat to hurry: {0:0.00} times", GameClock.Multiplier));
        }
        for (var sail = Sail(); sail.MoveNext();) yield return sail.Current;
        Destroy(pilot);
        Picture("sail-in-arrived");
        yield return MeasurerWait.Game(1f);
        var city = cities.Laid;
        float sailed = Minutes;
        if (hurried) Say(F("hurried at most {0:0.00} times", hurriedMost));
        if (ThereNow && city != null && city.Laid)
        {
            if (hurried) yield return PassageCrew.Stand();
            for (var step = StepAshore(city); step.MoveNext();) yield return step.Current;
        }
        Say(F("{0}: {1:0.0} minutes of the game's clock ({2:0.0} real) from {3:0} m off to {4:0} m from the quay's end{5}; the slowest frame on the way {6}; the city {7}", ThereNow ? "arrived" : boat.Afloat.Aground ? "AGROUND" : "NOT arrived", sailed, real / 60f, cities.SailInMetres, left, boat.Afloat.Aground ? " aground" : "", slowestWhen, city != null && city.Laid ? F("laid {0:0.0} s after its island was raised, its slowest frame arriving {1}", city.LaidAfterRaisedReally, city.SlowestArriving) : "NOT laid"));
        Debug.Log("CITY VISIT done");
        MeasuredEnd.Quit();
    }

    IEnumerator Sail()
    {
        pilot = boat.GetComponent<Autopilot>() ?? boat.gameObject.AddComponent<Autopilot>();
        pilot.steers = false;
        pilot.trim = true;
        var quay = cities.QuayEnd;
        began = GameClock.Time;
        float nextSay = GameClock.Time + SaysEvery;
        bool pictured = false;
        while (GameClock.Time - began < Longest)
        {
            yield return null;
            LookAtTheFrame();
            var to = quay - boat.transform.position;
            to.y = 0f;
            left = to.magnitude;
            Steer(to);
            film.Step();
            if (!pictured && GameClock.Time - began > PicturedAfter)
            {
                pictured = true;
                Picture("sail-in-start");
            }
            if (GameClock.Reached(nextSay))
            {
                nextSay = GameClock.Time + SaysEvery;
                Say(OnTheWay(to));
            }
            if (ThereNow || boat.Afloat.Aground) break;
        }
    }

    void LookAtTheFrame()
    {
        float ms = GameClock.FrameTookSeconds * 1000f;
        string parts = Cost.InAFrame(ref costSince, 3, 1.0, true);
        real += GameClock.FrameTookSeconds;
        hurriedMost = Mathf.Max(hurriedMost, GameClock.Multiplier);
        if (ms <= slowest) return;
        slowest = ms;
        slowestWhen = F("{0:0.0} ms {1:0} s in at {3:0.00} times ({2})", ms, GameClock.Time - began, parts, GameClock.Multiplier);
    }

    void Steer(Vector3 to)
    {
        if (theSea.Here)
        {
            var w = theSea.Weather.Wind;
            pilot.offWind = Vector3.SignedAngle(-new Vector3(w.x, 0f, w.z).normalized, to.normalized, Vector3.up);
        }
        var bow = Vector3.ProjectOnPlane(boat.transform.forward, Vector3.up).normalized;
        var made = boat.Body.linearVelocity;
        made.y = 0f;
        var going = made.magnitude > Tracks ? made : bow;
        boat.steer = Mathf.Clamp(Vector3.SignedAngle(going, to, Vector3.up) / 25f - boat.Body.angularVelocity.y * Mathf.Rad2Deg / 40f, -1f, 1f);
    }

    string OnTheWay(Vector3 to)
    {
        var bow = Vector3.ProjectOnPlane(boat.transform.forward, Vector3.up);
        var made = boat.Body.linearVelocity;
        made.y = 0f;
        bool sea = theSea.Here;
        return F("{0:0.0} min: {1:0} m to the quay's end, {2:0.00} m/s; the bow {3:0} degrees off the way to it, the way made {4:0} degrees off it, the way to it {5:0} degrees off the wind's way (0 dead before it), the wind toward {7:0} degrees at {8:0.0} m/s{6}", Minutes, left, made.magnitude, Vector3.SignedAngle(to, bow, Vector3.up), made.sqrMagnitude > 0.01f ? Vector3.SignedAngle(to, made, Vector3.up) : 0f, 180f - Mathf.Abs(pilot.offWind), cities.Laid != null && cities.Laid.Laid ? ", the city laid" : "", sea ? Mathf.Atan2(theSea.Weather.Wind.x, theSea.Weather.Wind.z) * Mathf.Rad2Deg : float.NaN, sea ? theSea.Weather.Wind.magnitude : float.NaN);
    }

    IEnumerator StepAshore(CityScene city)
    {
        var quay = new QuayStep(city, boat, film);
        yield return quay.Step();
        Picture("sail-in-ashore");
        yield return MeasurerWait.Game(1f);
        Say((quay.Ashore ? "stepped onto the quay" : "NOT ashore") + F(" from the {0} laid alongside it, {1:0.0} minutes after the jump ({2})", boat.design.name, Minutes, quay.JumpsSaid) + (film.Taken > 0 ? "; " + film.Taken + " pictures filmed" : ""));
        var me = Sailor.Mine;
        if (me == null) yield break;
        if (!quay.Ashore) Say(F("the player at ({0:0.0}, {1:0.00}, {2:0.0}), {3}, the quay's deck at {4:0.00}", me.transform.position.x, me.transform.position.y, me.transform.position.z, me.Aboard ? "aboard" : me.Swimming ? "swimming" : "on their feet", CityPaving.QuayDeck(theSea.Level)));
        if (CityStay.Asked && !me.Aboard && !me.Swimming) yield return CityStay.Saving(folder, city, boat, film.Step);
    }
}
