using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// The ship put to sea a few minutes west of the Evening Door, her sails set, a fair wind at her back, turned a little aside so the arch is seen past the sail from her wheel: the Debug page's "Sail to the Evening Door", there only where the Door stands (-evening-door-rock); -door-start opens the game so, in a fair afternoon held, at the hour -start-hour names as it is told there, the screen dark until she lies in her place.
public sealed class SailToTheDoor : MonoBehaviour
{
    public const string Flag = "-door-start";
    public const int Rows = 160;
    public const float Off = 1500f, WaitsFor = 180f, BoardsWithin = 10f, LooksFor = 6f, Lifts = 1.5f, Quiet = 0.3f, Aside = 43f, HourWithin = 0.05f;
    const int SkyLooksIn = 5;

    public static readonly WeatherCells.Local FairAfternoon = new() { humidity = 0.46f, tops = 0.2f, high = 0.3f, mid = 0.12f, cirrus = 0.35f };
    public static readonly SeaWeather FairSea = new() { windStrength = 2.3f, gusts = 0.12f, windToward = Vector2.right, swellHeight = 0.5f, swellLength = 90f, swellToward = new Vector2(0.94f, 0.34f) };

    public static bool Stands => DoorRockSwitch.On(CommandLine.Given);
    public static bool StartsHere => Stands && CommandLine.Has(Flag);

    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;
    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    static SailToTheDoor here;
    bool arriving;
    float dark;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void PlaceRows()
    {
        if (!Stands) return;
        MenuRows.Place(Rows, true, add =>
        {
            if (here != null && !here.arriving && Castaway.Instance != null && Castaway.Instance.CanSkip) add("Sail to the Evening Door", () => here.StartCoroutine(here.PutToSea()));
        });
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (!Stands || here != null || Islands.Instance == null) return;
        var go = new GameObject("Sail to the Door");
        SceneManager.MoveGameObjectToScene(go, SceneManager.GetActiveScene());
        go.AddComponent<SailToTheDoor>();
    }

    void Awake()
    {
        here = this;
        arriving = StartsHere;
        dark = arriving ? 1f : 0f;
    }

    void OnDestroy()
    {
        if (here == this) here = null;
    }

    IEnumerator Start()
    {
        if (!StartsHere) yield break;
        float until = GameClock.RealFrameTime + WaitsFor;
        while (GameClock.RealFrameTime < until && (Castaway.Instance == null || LandCrew.Mine == null || !theSea.Here || !theSky.Here)) yield return null;
        var cast = Castaway.Instance;
        if (cast != null && !cast.Begun) cast.Begin();
        while (GameClock.RealFrameTime < until && (cast == null || !cast.CanSkip)) yield return null;
        yield return PutToSea();
    }

    IEnumerator PutToSea()
    {
        var cast = Castaway.Instance;
        var berth = OwnRafts.Instance;
        arriving = true;
        if (cast != null && cast.CanSkip && berth != null && berth.ship != null)
        {
            cast.SkipToRaft();
            berth.ShipForMe();
            float boarded = GameClock.Time + BoardsWithin;
            while (GameClock.Time < boarded && CitiesInWorld.Aboard(LandCrew.Mine) != berth.ship) yield return null;
            var at = EveningDoorPlace.Centre + Vector2.left * Off;
            var boat = CitiesInWorld.Jump(cast, berth.ship, new Vector3(at.x, 0f, at.y), Quaternion.Euler(0f, 90f + Aside, 0f), true);
            HoldTheAfternoon();
            float seen = GameClock.RealFrameTime + LooksFor;
            while (GameClock.RealFrameTime < seen)
            {
                for (int k = 0; k < SkyLooksIn; k++) yield return null;
                TurnTheHour();
            }
            Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "SAIL TO THE DOOR: the {0} {1:0} m west of its middle, {2:0.0} s from the game's start", boat != null ? boat.design.name : "ship was not boarded,", Off, GameClock.RealSeconds));
        }
        arriving = false;
    }

    void HoldTheAfternoon()
    {
        if (!StartsHere || !theSky.Here || !theSea.Here) return;
        var sky = theSky.InScene;
        int seed = sky.seed;
        sky.force = FairAfternoon;
        sky.held = (at, into) => WeatherCells.Hold(seed, at, FairAfternoon, into);
        sky.driveSea = false;
        theSea.InScene.weather = FairSea;
    }

    void TurnTheHour()
    {
        if (!StartsHere || !theSky.Here) return;
        float on = Mathf.Repeat(Pace.Settings.startHour - theSky.Hour + 12f, 24f) - 12f;
        if (Mathf.Abs(on) > HourWithin) theSky.ShiftHour(on);
    }

    void Update()
    {
        using var cost = Cost.Of("SailToTheDoor.Update");
        if (dark <= 0f && !(arriving && StartsHere)) return;
        dark = arriving && StartsHere ? 1f : Mathf.MoveTowards(dark, 0f, GameClock.FrameTookSeconds / Lifts);
        AudioListener.volume = Settings.Sound * Mathf.Lerp(1f, Quiet, dark);
    }

    void OnGUI()
    {
        using var cost = Cost.Of("SailToTheDoor.OnGUI");
        if (dark <= 0f || Event.current.type != EventType.Repaint) return;
        GUI.color = new Color(0f, 0f, 0f, dark);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = Color.white;
    }
}
