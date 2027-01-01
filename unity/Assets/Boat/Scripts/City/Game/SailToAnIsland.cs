using System.Collections;
using System.Globalization;
using UnityEngine;
using UnityEngine.SceneManagement;

// The ship put to sea before one of the rarer islands: a row of the Debug page, and a switch that opens the game so. Who sails where is each kind's own (SailToTheCastle, SailToTheValley); the older ones are SailTo's: it says where the ship is laid and how she lies, found on a worker.
public abstract class SailToAnIsland : MonoBehaviour
{
    public const float WaitsFor = 180f, BoardsWithin = 10f, SeesWithin = 10f;

    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;
    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    bool arriving;

    protected abstract bool Starts { get; }
    protected abstract string Told { get; }
    protected abstract (Vector3 at, float bearing)? Lies(int worldSeed);

    protected virtual void SeenThere(int worldSeed) { }

    protected virtual IEnumerator There() { yield break; }

    protected static void PlaceRow<T>(int row, string says) where T : SailToAnIsland => MenuRows.Place(row, true, add =>
    {
        var here = FindAnyObjectByType<T>();
        var cast = Castaway.Instance;
        if (here == null || here.arriving || cast == null || !cast.CanSkip) return;
        add(says, () => here.StartCoroutine(here.PutToSea()));
    });

    protected static void Stand<T>(string name) where T : SailToAnIsland
    {
        if (FindAnyObjectByType<T>() != null || FindAnyObjectByType<Islands>() == null) return;
        var go = new GameObject(name);
        SceneManager.MoveGameObjectToScene(go, SceneManager.GetActiveScene());
        go.AddComponent<T>();
    }

    IEnumerator Start()
    {
        if (!Starts) yield break;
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
            int seed = GroundHere.Seed;
            var asked = LowWork.Run(() => Lies(seed));
            while (!asked.IsCompleted) yield return null;
            if (asked.Result is not { } lies) Debug.LogError($"{Told}: no island found a free place in world {seed}");
            else
            {
                CitiesInWorld.Jump(cast, berth.ship, lies.at, Quaternion.Euler(0f, lies.bearing, 0f), false);
                Debug.Log(string.Format(CultureInfo.InvariantCulture, "{0}: there {1:0.0} s from the game's start", Told, GameClock.RealSeconds));
                float seen = GameClock.RealFrameTime + SeesWithin;
                while (GameClock.RealFrameTime < seen) yield return null;
                SeenThere(seed);
                yield return There();
            }
        }
        arriving = false;
    }
}
