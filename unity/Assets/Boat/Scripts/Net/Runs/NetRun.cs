using Unity.Netcode;
using UnityEngine;

// What every two-player run stands on: the session it runs in, which copy this is, the raft and the other player as this copy has them, and the moments of the shared clock both copies log at, so that the two logs can be set side by side. A run whose copies go through numbered steps is a NetSteps.
public abstract class NetRun : MonoBehaviour
{
    public const double EachHalfSecond = 0.5, EachSecond = 1.0;

    protected static NetworkManager Net => NetworkManager.Singleton;

    protected static bool InSession => Net != null && Net.IsListening;

    protected static bool HostAlone => Net.IsServer && Net.ConnectedClientsIds.Count < 2;

    protected static string Copy => Named(Net.IsServer);

    protected static string Named(bool host) => host ? "host" : "joiner";

    protected static T StartAlone<T>(string named) where T : Component
    {
        var go = new GameObject(named);
        DontDestroyOnLoad(go);
        return go.AddComponent<T>();
    }

    protected static Boat Raft()
    {
        foreach (var b in Every<Boat>.All)
            if (b != null && b.IsTheRaft && !b.Stowed) return b;
        return null;
    }

    protected static Boat RaftEvenStowed()
    {
        foreach (var b in Every<Boat>.All)
            if (b != null && b.IsTheRaft) return b;
        return null;
    }

    protected static NetSailor Other()
    {
        foreach (var o in NetSailor.All)
            if (o != null && !o.IsOwner) return o;
        return null;
    }

    protected static void BoardByTheHelm(Sailor s, Boat ship, bool host) =>
        s.Board(ship, ship.transform.TransformPoint(ShipPlan.Helm + new Vector3(host ? -1f : 1f, 0f, 2f)));

    protected static void SetWind(ISky sky, ISea sea, float strength, Vector2 toward)
    {
        if (sky.Here) sky.InScene.driveSea = false;
        var weather = sea.InScene.weather;
        weather.windStrength = strength;
        weather.windToward = toward;
        weather.gusts = 0f;
        sea.InScene.weather = weather;
    }

    protected static bool Due(ref double next, double every)
    {
        if (GameClock.Now < next) return false;
        next = System.Math.Floor(GameClock.Now / every + 1.0) * every;
        return true;
    }

    protected static double ToHalfSecond => System.Math.Round(GameClock.Now * 2.0) / 2.0;

    protected static double ToSecond => System.Math.Round(GameClock.Now);
}
