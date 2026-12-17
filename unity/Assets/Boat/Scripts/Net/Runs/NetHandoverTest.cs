using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// A boat keeps her lashed course, her holes and her fire's leak when another machine takes her over (#1360, #1361, #1362; tools/make/net.mjs <folder> 100 local handover), on both copies (-net-test-handover): the host lays the ship, the joiner boards her, and the host lays her Out off the village's dock heading 200 and stands on the dock, so the joiner's machine runs her; there the joiner lashes the peg and holes her as a reef at 4 m/s does, and the host (the patches' keeper) breaks her hull under her waterline and lights her deck; then the host boards her, so its machine takes her over. Each copy logs every 2 s who runs her, the peg, her leaks and the water in her.
public class NetHandoverTest : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RegisterRun()
    {
        NetSession.RunWhenAsked("-net-test-handover", go => go.AddComponent<NetHandoverTest>());
    }

    public const float Out = 9000f, Heading = 200f, ReefBlow = 4f, LaidAt = 12f, BoardsAt = 16f, SentAt = 20f, HarmFrom = 26f, HostBoardsAt = 64f, Every = 2f;
    public const int Broken = 4;

    int step;
    float nextLog = SentAt;

    NetworkManager Net => NetworkManager.Singleton;

    void Update()
    {
        using var cost = Cost.Of("NetHandoverTest.Update");
        var s = Sailor.Mine;
        var berth = OwnRafts.Instance;
        if (Net == null || !Net.IsListening || s == null || berth == null || berth.ship == null || Village.Instance == null || Net.IsServer && Net.ConnectedClientsIds.Count < 2) return;
        bool host = Net.IsServer;
        string who = host ? "host" : "joiner";
        var ship = berth.ship;
        float t = GameClock.Time;
        if (!ship.Stowed && t >= nextLog)
        {
            nextLog = t + Every;
            Log(who, ship, t);
        }
        if (host && step == 0 && t > LaidAt)
        {
            berth.LayShip();
            step = 1;
            return;
        }
        if (!host && step == 0 && !ship.Stowed && t > BoardsAt)
        {
            s.Board(ship, ship.transform.TransformPoint(ShipPlan.Helm + new Vector3(1f, 0f, 2f)));
            s.TestMove(Vector2.zero);
            step = 1;
            Debug.Log("NET HANDOVER the joiner boards her");
            return;
        }
        if (host && step == 1 && t > SentAt)
        {
            Send(ship);
            s.Strand(Village.Instance.DockHead + Vector3.up * 0.2f, 0f);
            step = 2;
            return;
        }
        if (!host && step == 1 && !ship.remote && t > HarmFrom && (ship.transform.position - Village.Instance.DockHead).magnitude > Out * 0.5f)
        {
            ship.Helm.Peg(true);
            ship.Bilge.holed += Bilge.HoledBy(ReefBlow);
            step = 2;
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET HANDOVER the joiner runs her, lashes her at {0:0.0} deg and holes her {1:0.000} L/s", ship.Helm.PegHeading, Bilge.HoledBy(ReefBlow)));
            return;
        }
        var ps = ship.GetComponent<PatchesShown>();
        if (host && step == 2 && ship.Helm.Pegged && ps != null && ps.Set != null && t > HarmFrom + 4f)
        {
            int broken = ps.BreakAround(ps.WaterlineAt(0f) + Vector3.down, Broken);
            ps.Light(ps.DeckMiddle(), 0.6f);
            step = 3;
            Debug.Log($"NET HANDOVER the host breaks {broken} hull patches under her waterline and lights her deck");
            return;
        }
        if (host && step == 3 && t > HostBoardsAt)
        {
            s.Board(ship, ship.transform.TransformPoint(ShipPlan.Helm + new Vector3(-1f, 0f, 2f)));
            s.TestMove(Vector2.zero);
            step = 4;
            Debug.Log("NET HANDOVER the host boards her: she is the host's to run");
        }
    }

    static void Send(Boat ship)
    {
        var home = IslandPlan.Home(Village.Instance.seed);
        var way = new Vector3(home.villageWay.x, 0f, home.villageWay.y).normalized;
        var at = Village.Instance.DockHead + way * Out;
        at.y = 0.2f;
        var turn = Quaternion.Euler(0f, Heading, 0f);
        ship.Afloat.HeldBy = null;
        ship.Afloat.MakeFast(null, 0f);
        ship.Anchor.Stow();
        ship.Body.position = at;
        ship.Body.rotation = turn;
        ship.transform.SetPositionAndRotation(at, turn);
        ship.Body.linearVelocity = ship.Body.angularVelocity = Vector3.zero;
        ship.Afloat.LayOnSeaAgain();
        if (ship.TryGetComponent(out NetBoat shared)) shared.Jump(at, turn);
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET HANDOVER the host lays her {0:0} m off the village's dock heading {1:0} and stands on the dock", Out, Heading));
    }

    static void Log(string who, Boat ship, float t)
    {
        var b = ship.Bilge;
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET HANDOVER {0} t={1:0.0} run={2} pegged={3} peg={4:0.0} heading={5:0.0} holed={6:0.000} burnt={7:0.000} fought={8:0.000} water={9:0.000}",
            who, t, ship.remote ? "elsewhere" : "here", ship.Helm.Pegged ? 1 : 0, ship.Helm.PegHeading, PegPlan.Heading(ship.transform.forward), b.holed, b.burnt, b.fought, b.Water));
    }
}
