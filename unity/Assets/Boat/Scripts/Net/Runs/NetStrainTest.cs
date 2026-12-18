using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// The mast's strain heard on every machine (B493; tools/make/net.mjs <folder> 120 local strain), on both copies (-net-test-strain): the host lays the raft 400 m off the village's dock on a beam reach under her autopilot with her sail set, the wind set by hand from level 4 to 6 to 8 with no gusts, and each machine logs `NET STRAIN` twice a second: the mast's strain as its copy has it and the creak it plays (StrainSign.MastCreak); net.mjs sets the two side by side.
public class NetStrainTest : MonoBehaviour
{
    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;
    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    public const float Every = 0.5f;
    static readonly (float from, float wind)[] Winds = { (0f, 4f), (25f, 6f), (50f, 8f) };

    NetworkManager Net => NetworkManager.Singleton;
    bool laid;
    double laidAt = double.NaN;
    int windAt = -1;
    double nextLog;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Register() => NetSession.RunWhenAsked("-net-test-strain", go => go.AddComponent<NetStrainTest>());

    void Update()
    {
        using var cost = Cost.Of("NetStrainTest.Update");
        if (Net == null) return;
        Boat raft = null;
        foreach (var b in FindObjectsByType<Boat>(FindObjectsSortMode.None)) if (b.IsTheRaft) raft = b;
        if (raft == null) return;
        if (Net.IsServer) Lead(raft);
        Log(raft);
    }

    void Lead(Boat raft)
    {
        var c = Castaway.Instance;
        var village = Village.Instance;
        if (c == null || village == null || Sailor.Mine == null || Net.ConnectedClientsIds.Count < 2 || !theSea.Here) return;
        var plan = IslandPlan.Home(village.seed);
        var toSea = new Vector3(plan.villageWay.x, 0f, plan.villageWay.y).normalized;
        if (!laid)
        {
            laid = true;
            laidAt = GameClock.World;
            var at = village.DockHead + toSea * 400f;
            at.y = 0.2f;
            c.Place(raft, at, Quaternion.LookRotation(Vector3.Cross(toSea, Vector3.up), Vector3.up));
            raft.Sail.set = 1f;
            var pilot = raft.GetComponent<Autopilot>();
            if (pilot == null) pilot = raft.gameObject.AddComponent<Autopilot>();
            pilot.offWind = 90f;
            pilot.enabled = true;
            Debug.Log("NET STRAIN the host lays the raft 400 m off the dock, both aboard, her sail set, on a beam reach");
        }
        float t = (float)(GameClock.World - laidAt);
        int phase = 0;
        for (int i = 0; i < Winds.Length; i++) if (t >= Winds[i].from) phase = i;
        if (phase == windAt) return;
        windAt = phase;
        if (theSky.Here) theSky.InScene.driveSea = false;
        var sea = theSea.InScene;
        var w = sea.weather;
        w.windStrength = Winds[phase].wind;
        w.windToward = new Vector2(toSea.x, toSea.z);
        w.gusts = 0f;
        sea.weather = w;
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET STRAIN the host sets the wind to level {0:0} at {1:0.0} s", Winds[phase].wind, t));
    }

    void Log(Boat raft)
    {
        if (GameClock.World < nextLog) return;
        nextLog = System.Math.Floor(GameClock.World / Every) * Every + Every;
        float strain = raft.Rig.MastStrain;
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET STRAIN {0} world={1:0.0} strain={2:0.000} creak={3:0.000} broken={4} remote={5}",
            Net.IsServer ? "host" : "joiner", GameClock.World, strain, StrainSign.MastCreak(strain), raft.Rig.MastBroken ? 1 : 0, raft.remote ? 1 : 0));
    }
}
