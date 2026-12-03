using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// A test of the ship's patches with two players (X17; tools/make/net.mjs <folder> 180 local fire), on both copies (-net-test-fire; it adds itself). The host lays the ship at her pier; both board her near her wheel; the guest lights a fire on her deck (its deed goes to the host); each copy logs each second the patches' hash, how many burn and the bytes sent or taken, and the hash at every 40th patch step it holds (NET FIRE step=), the same step on both being the same patches; 90 s into the fire the guest drops its patches and asks for the whole set, as one joining would; at 97 s both board her 4 m aft of her deck's middle and look at it, and at 100 s each takes a picture (fire-host.png, fire-joiner.png in its film folder).
public class NetFireTest : MonoBehaviour
{
    double nextLog, litAt = double.NaN;
    long stepLogged = -1;
    int step;

    NetworkManager Net => NetworkManager.Singleton;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Join()
    {
        if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-net-test-fire") < 0) return;
        var go = new GameObject("Net fire test");
        DontDestroyOnLoad(go);
        go.AddComponent<NetFireTest>();
    }

    void Update()
    {
        using var cost = Cost.Of("NetFireTest.Update");
        var s = Sailor.Mine;
        var berth = OwnRafts.Instance;
        if (Net == null || !Net.IsListening || s == null || berth == null || berth.ship == null || Net.IsServer && Net.ConnectedClientsIds.Count < 2) return;
        bool host = Net.IsServer;
        var ship = berth.ship;
        var ps = PatchesShown.Instance;
        if (ps != null && ps.Set != null && GameClock.Now >= nextLog && GameClock.Time > 8f)
        {
            nextLog = System.Math.Floor(GameClock.Now + 1.0);
            var share = ps.Share as HostPatchShare;
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET FIRE clock={0:0} {1} hash={2:X16} burning={3} sent={4} taken={5} fire={6:0}",
                System.Math.Round(GameClock.Now), host ? "host" : "joiner", ps.Set.Hash(), ps.Burning, share != null ? share.BytesSent : 0, ps.BytesTaken, double.IsNaN(litAt) ? -1.0 : GameClock.Now - litAt));
        }
        if (ps != null && ps.Set != null && ps.Set.Steps != stepLogged && ps.Set.Steps % 40 == 0 && ps.Set.Steps > 0)
        {
            stepLogged = ps.Set.Steps;
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET FIRE step={0} {1} hash={2:X16} burning={3}", ps.Set.Steps, host ? "host" : "joiner", ps.Set.Hash(), ps.Burning));
        }
        if (step == 0 && host && GameClock.Time > 12f)
        {
            berth.LayShip();
            step = 1;
            return;
        }
        if (step <= 1 && !ship.Stowed && ps != null && GameClock.Time > (host ? 16f : 22f))
        {
            s.Board(ship, ship.transform.TransformPoint(ShipPlan.Helm + new Vector3(host ? -1f : 1f, 0f, 2f)));
            s.TestMove(Vector2.zero);
            step = 2;
            return;
        }
        if (step == 2 && !host && GameClock.Time > 30f)
        {
            ps.Deed(PatchesShown.DeedLight, ps.DeckMiddle(), 0.6f);
            Debug.Log("NET FIRE the joiner lights a fire on her deck");
            step = 3;
            return;
        }
        if (double.IsNaN(litAt) && ps != null && ps.Burning > 0) litAt = GameClock.Now;
        if (double.IsNaN(litAt)) return;
        double into = GameClock.Now - litAt;
        if (step <= 3 && !host && into > 90.0)
        {
            PatchPack.Load(ps.Set, null);
            ps.AskAgain();
            Debug.Log("NET FIRE the joiner drops its patches and asks for the whole set, 90 s into the fire");
            step = 4;
            return;
        }
        if (step < 5 && into > 97.0)
        {
            var spot = ps.DeckMiddle() + new Vector3(host ? -0.25f : 0.25f, 0f, -4f);
            s.Board(ship, ship.transform.TransformPoint(spot));
            s.TestMove(Vector2.zero);
            var at = ship.transform.TransformPoint(ps.DeckMiddle());
            s.TestLook(() => at);
            step = 5;
            return;
        }
        if (step == 5 && into > 100.0)
        {
            var film = Film();
            if (film != null) ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(film, host ? "fire-host.png" : "fire-joiner.png"));
            Debug.Log("NET FIRE the " + (host ? "host" : "joiner") + " pictures her deck 100 s into the fire");
            step = 6;
        }
    }

    static string Film()
    {
        var args = System.Environment.GetCommandLineArgs();
        int i = System.Array.IndexOf(args, "-net-film");
        return i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
    }
}
