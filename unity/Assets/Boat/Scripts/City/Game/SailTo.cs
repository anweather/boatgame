using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

// The ship put to sea before one of the SeaStarts: the Debug page's rows, there only for the places that stand; or, by a place's own start flag, how the game opens: in a fair afternoon held, at the hour -start-hour names as it is told there, the screen dark until she lies in her place. By a great island of spires the clouds are told of the mountain.
public sealed class SailTo : MonoBehaviour
{
    public const float WaitsFor = 180f, BoardsWithin = 10f, LooksFor = 6f, HourWithin = 0.05f;
    const int SkyLooksIn = 5;

    public static readonly WeatherCells.Local FairAfternoon = new() { humidity = 0.46f, tops = 0.2f, high = 0.3f, mid = 0.12f, cirrus = 0.35f };
    public static readonly SeaWeather FairSea = new() { windStrength = 2.3f, gusts = 0.12f, windToward = Vector2.right, swellHeight = 0.5f, swellLength = 90f, swellToward = new Vector2(0.94f, 0.34f) };

    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;
    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    static SailTo here;
    SeaStart opens;
    bool arriving, held;
    OpeningVeil veil;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void PlaceRows()
    {
        foreach (var place in SeaStarts.All(CommandLine.Given).Where(v => v.stands).GroupBy(v => v.rows))
            MenuRows.Place(place.Key, true, add =>
            {
                if (here == null || here.arriving || Castaway.Instance == null || !Castaway.Instance.CanSkip) return;
                foreach (var to in place) add(to.row, () => here.StartCoroutine(here.PutToSea(to)));
            });
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (here != null || GroundHere.Now == null || !SeaStarts.All(CommandLine.Given).Any(v => v.stands)) return;
        var go = new GameObject("Sail to");
        SceneManager.MoveGameObjectToScene(go, SceneManager.GetActiveScene());
        go.AddComponent<SailTo>();
    }

    void Awake()
    {
        here = this;
        opens = SeaStarts.All(CommandLine.Given).Find(v => v.starts);
        arriving = opens != null;
        held = opens is { staged: true };
        veil = new OpeningVeil(held);
    }

    void OnDestroy()
    {
        if (here == this) here = null;
    }

    IEnumerator Start()
    {
        if (opens == null) yield break;
        float until = GameClock.RealFrameTime + WaitsFor;
        while (GameClock.RealFrameTime < until && (Castaway.Instance == null || Crews.Here == null || !theSea.Here || !theSky.Here)) yield return null;
        var cast = Castaway.Instance;
        if (cast != null && !cast.Begun) cast.Begin();
        while (GameClock.RealFrameTime < until && (cast == null || !cast.CanSkip)) yield return null;
        yield return PutToSea(opens);
    }

    IEnumerator PutToSea(SeaStart to)
    {
        var cast = Castaway.Instance;
        var berths = OwnRafts.Instance;
        arriving = true;
        held = to.staged && to.rows == opens?.rows;
        if (cast != null && cast.CanSkip && berths != null && berths.ship != null)
        {
            cast.SkipToRaft();
            berths.ShipForMe();
            float boarded = GameClock.Time + BoardsWithin;
            while (GameClock.Time < boarded && CitiesInWorld.Aboard(Crews.Here) != berths.ship) yield return null;
            int seed = GroundHere.Seed;
            var asked = LowWork.Run(() => to.finds(seed));
            while (!asked.IsCompleted) yield return null;
            if (asked.Result is { } berth) yield return Lies(to, berth, cast, berths.ship);
            else Debug.LogError($"{to.name}: no {to.what} found a free place in world {seed}");
        }
        arriving = false;
    }

    IEnumerator Lies(SeaStart to, SeaStart.OffShore berth, Castaway cast, Boat ship)
    {
        if (berth.cloud != null && theSky.Here && theSky.InScene.Mountain == null)
        {
            var cloud = LowWork.Run(berth.cloud);
            while (!cloud.IsCompleted) yield return null;
            theSky.InScene.Raise(cloud.Result);
        }
        var boat = CitiesInWorld.Jump(cast, ship, berth.at, Quaternion.Euler(0f, berth.bearing, 0f), to.staged);
        if (held) HoldTheAfternoon();
        float seen = GameClock.RealFrameTime + LooksFor;
        while (to.staged && GameClock.RealFrameTime < seen)
        {
            for (int k = 0; k < SkyLooksIn; k++) yield return null;
            if (held) TurnTheHour();
        }
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0}: the {1} {2:0} m {3}, {4:0.0} s from the game's start", to.name, boat != null ? boat.design.name : "ship was not boarded,", to.off, to.where, GameClock.RealSeconds));
    }

    void HoldTheAfternoon()
    {
        if (!theSky.Here || !theSea.Here) return;
        QuayStart.Hold(theSky.InScene, FairAfternoon);
        theSea.InScene.weather = FairSea;
    }

    void TurnTheHour()
    {
        if (!theSky.Here) return;
        float on = QuayStart.HoursTo(Pace.Settings.startHour, theSky.Hour);
        if (Mathf.Abs(on) > HourWithin) theSky.ShiftHour(on);
    }

    void Update()
    {
        using var cost = Cost.Of("SailTo.Update");
        veil.Step(arriving && held);
    }

    void OnGUI()
    {
        using var cost = Cost.Of("SailTo.OnGUI");
        veil.Draw();
    }
}
