using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// The ship put to sea a cable off the landing of an island of spires (brief 406), her sails set: the Debug page's rows "Sail to a great, a middle or a small island of spires", there only with -spire-isles; -spire-start <size> opens the game so, in a fair afternoon held, at the hour -start-hour names, the screen dark until she lies in her place. By the great one the clouds are told of the mountain.
public sealed class SailToTheSpires : MonoBehaviour
{
    public const int Rows = 161;
    public const float Off = 420f, WaitsFor = 180f, BoardsWithin = 10f, LooksFor = 6f, Lifts = 1.5f, Quiet = 0.3f, Aside = 25f, HourWithin = 0.05f;
    const int SkyLooksIn = 5;

    public static readonly WeatherCells.Local FairAfternoon = new() { humidity = 0.46f, tops = 0.2f, high = 0.3f, mid = 0.12f, cirrus = 0.35f };
    public static readonly SeaWeather FairSea = new() { windStrength = 2.3f, gusts = 0.12f, windToward = Vector2.right, swellHeight = 0.5f, swellLength = 90f, swellToward = new Vector2(0.94f, 0.34f) };

    public static bool Stands => SpireSwitch.On;
    public static SpireSize? Asked => SpireSwitch.StartOf(CommandLine.Given);
    public static bool StartsHere => Stands && Asked != null;

    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;
    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    static SailToTheSpires Here => FindAnyObjectByType<SailToTheSpires>();

    public static SpireIslesHanded.Isle SeatOn(TownSpot spot) => spot.key == PeakHanging.Key && SpireSwitch.On ? SpireIslesHanded.Current?.Nearest(IslandPlan.FocusSeed == IslandWorld.AnySeed ? GroundHere.FirstSeed : IslandPlan.FocusSeed, SpireSize.Great, World.HomeCentre) : null;

    public static void StandsAlone(TownSpot spot, IMadeGround ground)
    {
        IslandWorld.Current.StandTown(spot, ground);
        RockHanded.HandIn(PlaceRocks.Handed(spot, ground));
    }

    public static MountainCloud Clouds(SpireIslesHanded.Isle isle) => MountainCloud.Of(isle.place.centre, isle.Shape.reach, isle.Shape.Highest);

    bool arriving;
    float dark;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void PlaceRows()
    {
        if (!Stands) return;
        MenuRows.Place(Rows, true, add =>
        {
            var here = Here;
            if (here == null || here.arriving || Castaway.Instance == null || !Castaway.Instance.CanSkip) return;
            foreach (SpireSize size in System.Enum.GetValues(typeof(SpireSize)))
            {
                var to = size;
                add("Sail to a " + to.ToString().ToLowerInvariant() + " island of spires", () => here.StartCoroutine(here.PutToSea(to)));
            }
        });
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (!Stands || Here != null || GroundHere.Now == null) return;
        var go = new GameObject("Sail to the spires");
        SceneManager.MoveGameObjectToScene(go, SceneManager.GetActiveScene());
        go.AddComponent<SailToTheSpires>();
    }

    void Awake()
    {
        arriving = StartsHere;
        dark = arriving ? 1f : 0f;
    }

    IEnumerator Start()
    {
        if (!StartsHere) yield break;
        float until = GameClock.RealFrameTime + WaitsFor;
        while (GameClock.RealFrameTime < until && (Castaway.Instance == null || LandCrew.Mine == null || !theSea.Here || !theSky.Here)) yield return null;
        var cast = Castaway.Instance;
        if (cast != null && !cast.Begun) cast.Begin();
        while (GameClock.RealFrameTime < until && (cast == null || !cast.CanSkip)) yield return null;
        yield return PutToSea(Asked.Value);
    }

    IEnumerator PutToSea(SpireSize size)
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
            int seed = IslandPlan.FocusSeed == IslandWorld.AnySeed ? GroundHere.FirstSeed : IslandPlan.FocusSeed;
            var asked = LowWork.Run(() =>
            {
                var isle = SpireIslesHanded.Current.Nearest(seed, size, World.HomeCentre);
                return isle == null ? default : (isle, off: isle.LandingInWorld + IslandShape.Compass(isle.Shape.landingBearing) * Off);
            });
            while (!asked.IsCompleted) yield return null;
            var (to, at) = asked.Result;
            if (to == null)
            {
                Debug.LogError($"SAIL TO THE SPIRES: no {size} island found a free place in world {seed}");
                arriving = false;
                yield break;
            }
            if (to.Shape.Great && theSky.Here && theSky.InScene.Mountain == null)
            {
                var clouds = LowWork.Run(() => Clouds(to));
                while (!clouds.IsCompleted) yield return null;
                theSky.InScene.Raise(clouds.Result);
            }
            var boat = CitiesInWorld.Jump(cast, berth.ship, new Vector3(at.x, 0f, at.y), Quaternion.Euler(0f, to.Shape.landingBearing + 180f + Aside, 0f), true);
            HoldTheAfternoon();
            float seen = GameClock.RealFrameTime + LooksFor;
            while (GameClock.RealFrameTime < seen)
            {
                for (int k = 0; k < SkyLooksIn; k++) yield return null;
                TurnTheHour();
            }
            Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "SAIL TO THE SPIRES: the {0} {1:0} m off the landing, {2:0.0} s from the game's start", boat != null ? boat.design.name : "ship was not boarded,", Off, GameClock.RealSeconds));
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
        using var cost = Cost.Of("SailToTheSpires.Update");
        if (dark <= 0f && !(arriving && StartsHere)) return;
        dark = arriving && StartsHere ? 1f : Mathf.MoveTowards(dark, 0f, GameClock.FrameTookSeconds / Lifts);
        AudioListener.volume = Settings.Sound * Mathf.Lerp(1f, Quiet, dark);
    }

    void OnGUI()
    {
        using var cost = Cost.Of("SailToTheSpires.OnGUI");
        if (dark <= 0f || Event.current.type != EventType.Repaint) return;
        GUI.color = new Color(0f, 0f, 0f, dark);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = Color.white;
    }
}
