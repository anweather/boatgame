using System.Collections;
using System.Globalization;
using UnityEngine;
using UnityEngine.SceneManagement;

// The ship put to sea under the brim of the nearest island on a stem (brief 420): the Debug page's row "Sail under an island on a stem", there only with -stem-isles; -stem-start opens the game so. The ship lies outside the crack, where the hole in the land is overhead.
public sealed class SailUnderTheStem : MonoBehaviour
{
    public const int Rows = 162;
    public const float WaitsFor = 180f, BoardsWithin = 10f, Outside = 34f;

    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;
    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    static SailUnderTheStem Here => FindAnyObjectByType<SailUnderTheStem>();

    bool arriving;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void PlaceRows()
    {
        if (!StemSwitch.On) return;
        MenuRows.Place(Rows, true, add =>
        {
            var here = Here;
            if (here == null || here.arriving || Castaway.Instance == null || !Castaway.Instance.CanSkip) return;
            add("Sail under an island on a stem", () => here.StartCoroutine(here.PutToSea()));
        });
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (!StemSwitch.On || Here != null || GroundHere.Now == null) return;
        var go = new GameObject("Sail under the stem");
        SceneManager.MoveGameObjectToScene(go, SceneManager.GetActiveScene());
        go.AddComponent<SailUnderTheStem>();
    }

    IEnumerator Start()
    {
        if (!StemSwitch.Starts) yield break;
        arriving = true;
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
            int seed = IslandPlan.FocusSeed == IslandWorld.AnySeed ? GroundHere.FirstSeed : IslandPlan.FocusSeed;
            var asked = LowWork.Run(() =>
            {
                var isle = StemIslesHanded.Current.Nearest(seed, World.HomeCentre);
                return isle == null ? default : (isle, at: isle.MooredInWorld + new Vector3(isle.Shape.crackWay.x, 0f, isle.Shape.crackWay.y) * Outside);
            });
            while (!asked.IsCompleted) yield return null;
            var (to, at) = asked.Result;
            if (to == null) Debug.LogError($"SAIL UNDER THE STEM: no island found a free place in world {seed}");
            else
            {
                CitiesInWorld.Jump(cast, berth.ship, at, Quaternion.Euler(0f, to.Shape.crackBearing + 180f, 0f), false);
                Debug.Log(string.Format(CultureInfo.InvariantCulture, "SAIL UNDER THE STEM: {0:0} m outside the crack, {1:0.0} s from the game's start", Outside, GameClock.RealSeconds));
            }
        }
        arriving = false;
    }
}
