using System.Collections;
using System.Globalization;
using System.IO;
using UnityEngine;

// The hurried passage measured in a build (C72, a measurer; tools/measure/play/passage.mjs): a game started with the island maker's islands on, aboard, and -passage <folder> jumps the raft (or with -passage-ship the ship, boarded first) off the village's dock head heading for the great city nearest home (-passage-to <n>: the nth nearest, B365), its sail set, the player sitting, and sails it there by the Autopilot (PassageVoyage). -passage-rate instead jumps RateOut metres toward the city and measures the world's speed there (PassageRate), and -passage-film there films it (PassageFilm). -passage-frames <n> holds the game to n frames a second. Each step a PASSAGE line; then the game quits.
public class CityPassage : MonoBehaviour
{
    public const float RunsOffWind = 120f;
    const string Flag = "-passage", ShipFlag = "-passage-ship", RateFlag = "-passage-rate", FilmFlag = "-passage-film", FramesFlag = "-passage-frames", ToFlag = "-passage-to";
    const float StartOff = 250f, RateOut = 9000f, StartsWithin = 90f, BoardsWithin = 10f;

    string folder;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Listen()
    {
        if (!CommandLine.Has(Flag) || CityStart.In) return;
        new GameObject("City passage").AddComponent<CityPassage>().folder = SwitchValue.Folder(Flag, "passage");
        if (!SwitchValue.Whole(FramesFlag, out int frames)) return;
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = frames;
    }

    public static void Say(string line) => Debug.Log("PASSAGE " + line);

    public static string F(string format, params object[] args) => string.Format(CultureInfo.InvariantCulture, format, args);

    IEnumerator Start()
    {
        Directory.CreateDirectory(folder);
        string failed = null;
        for (var passage = Passage(why => failed = why); passage.MoveNext();) yield return passage.Current;
        Say(failed != null ? "FAILED: " + failed : "done");
        MeasuredEnd.Quit();
    }

    static bool Started => Sailor.Mine != null && Castaway.Instance != null && Islands.Instance != null && Village.Instance != null && Hurrying.Instance != null && SeaInScene.Handed.Here;

    IEnumerator Passage(System.Action<string> failed)
    {
        float wait = GameClock.Time + StartsWithin;
        while (GameClock.Time < wait && !Started) yield return null;
        var cast = Castaway.Instance;
        var made = IslandPlan.Source as MadeIslands;
        if (cast == null || made == null || Hurrying.Instance == null)
        {
            failed("no start, or the island maker's islands are not on (start with -made-islands -aboard)");
            yield break;
        }
        if (!cast.Begun) cast.Begin();
        while (GameClock.Time < wait && !cast.CanSkip) yield return null;
        int seed = Islands.Instance.seed, nth = SwitchValue.Whole(ToFlag, out int asked) ? asked : 1;
        if (!new NearestCity().Nth(seed, World.HomeCentre, nth, out var nearest) || made.CityAt(seed, nearest, out string theme) is not { } placed)
        {
            failed("no great city " + nth + " on seed " + seed);
            yield break;
        }
        var from = OffTheDock();
        var toCity = new Vector3(placed.centre.x, 0f, placed.centre.y) - from;
        toCity.y = 0f;
        Boat boat = null;
        if (CommandLine.Has(ShipFlag) && OwnRafts.Instance != null)
        {
            for (var boards = BoardTheShip(cast); boards.MoveNext();) yield return boards.Current;
            boat = CitiesInWorld.Aboard(LandCrew.Mine);
        }
        bool rate = CommandLine.Has(RateFlag), film = CommandLine.Has(FilmFlag);
        CitiesInWorld.Jump(cast, boat, rate || film ? from + toCity.normalized * RateOut : from, Quaternion.LookRotation(toCity.normalized), true);
        yield return MeasurerWait.Real(3f);
        boat = CitiesInWorld.Aboard(LandCrew.Mine);
        if (boat == null)
        {
            failed("not aboard after the jump");
            yield break;
        }
        var sky = SkyInScene.Handed;
        Say(F("{0} jumped to ({1:0}, {2:0}), the world's clock {3:0.0} s, {4:00.00} h; the city of {5} at ({6:0}, {7:0}), {8:0.00} km off; {9} frames a second asked", boat.design.name, boat.transform.position.x, boat.transform.position.z, GameClock.World, sky.Here ? sky.Hour : -1f, theme, placed.centre.x, placed.centre.y, toCity.magnitude / 1000f, Application.targetFrameRate));
        var pilot = Pilot(boat);
        yield return rate ? new PassageRate(boat, pilot).Play()
            : film ? new PassageFilm(boat, pilot, seed, folder).Play()
            : new PassageVoyage(this, boat, pilot, placed, seed).Sail(made);
    }

    static Vector3 OffTheDock()
    {
        var plan = IslandPlan.Home(Village.Instance.seed);
        return Village.Instance.DockHead + new Vector3(plan.villageWay.x, 0f, plan.villageWay.y).normalized * StartOff;
    }

    static IEnumerator BoardTheShip(Castaway cast)
    {
        cast.SkipToRaft();
        OwnRafts.Instance.ShipForMe();
        float boarded = GameClock.Time + BoardsWithin;
        while (GameClock.Time < boarded && CitiesInWorld.Aboard(LandCrew.Mine) != OwnRafts.Instance.ship) yield return null;
    }

    static Autopilot Pilot(Boat boat)
    {
        var pilot = boat.GetComponent<Autopilot>() ?? boat.gameObject.AddComponent<Autopilot>();
        pilot.steers = true;
        pilot.trim = true;
        pilot.bail = true;
        return pilot;
    }
}
