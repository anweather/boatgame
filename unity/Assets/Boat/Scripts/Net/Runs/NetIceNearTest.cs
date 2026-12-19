using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// A friend's boat run by the host far from the host's own camera strikes the ice her screen draws (#1380; tools/make/net.mjs <folder> 260 local icenear), on both copies (-net-test-ice-near): the joiner stays aboard the raft; the host lays her 20 m short of a floe of the drifting ice and hangs in the air NearOff (800 m) east of her, then lays her 30 m short of the ice wall's face and hangs AlongOff (1.8 km) along the wall from her, both within one domain, so the host's machine runs her; the machine that runs her pushes her at the ice at 3.5 m/s and logs whether she struck, how many solid pieces of ice lay near her, how far the host's eye was and who ran her.
public class NetIceNearTest : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RegisterRun()
    {
        NetSession.RunWhenAsked("-net-test-ice-near", go => go.AddComponent<NetIceNearTest>());
    }

    public const float FloeFrom = 20f, WallFrom = 120f, Each = 100f, Settle = 8f, PushFor = 25f, Speed = 3.5f, WallShort = 30f, NearOff = 800f, AlongOff = 1800f, HostOffWall = 300f, Over = 30f, WallX = 3000f, SolidSeen = 80f;

    int laid = -1, pushed = -1;
    float pushedAt;
    Vector3 aim, hostAt;
    bool flying;

    NetworkManager Net => NetworkManager.Singleton;

    static Boat Raft()
    {
        foreach (var b in Every<Boat>.All)
            if (b.IsTheRaft && !b.Stowed) return b;
        return null;
    }

    static string What(int phase) => phase == 0 ? "the drifting ice" : "the ice wall";

    static bool Wall(out Vector3 at, out Vector3 host)
    {
        int seed = FarFaces.Islands.Seed;
        at = new Vector3(WallX, 0f, IceWall.FaceZ(seed, WallX) - WallShort);
        float hx = WallX + AlongOff;
        host = new Vector3(hx, Over, IceWall.FaceZ(seed, hx) - HostOffWall);
        return true;
    }

    void Update()
    {
        using var cost = Cost.Of("NetIceNearTest.Update");
        var s = Sailor.Mine;
        var raft = Raft();
        if (Net == null || !Net.IsListening || s == null || raft == null || !FarFaces.Filled || Net.IsServer && Net.ConnectedClientsIds.Count < 2) return;
        bool host = Net.IsServer;
        float t = (float)GameClock.World;
        int phase = t < FloeFrom ? -1 : t < WallFrom ? 0 : t < WallFrom + Each ? 1 : 2;
        if (phase < 0 || phase > 1) return;
        if (host && laid < phase)
        {
            laid = phase;
            bool found;
            Vector3 at, way = Vector3.forward;
            if (phase == 0)
            {
                found = NetAgroundTest.Floe(out at, out way);
                hostAt = at + new Vector3(NearOff, Over, 0f);
            }
            else found = Wall(out at, out hostAt);
            if (!found)
            {
                Debug.Log("NET ICENEAR no " + What(phase) + " found to lay the raft at");
                return;
            }
            at = raft.Afloat.Floating(SeaInScene.Handed, at);
            var turn = Quaternion.LookRotation(way);
            raft.Body.linearVelocity = raft.Body.angularVelocity = Vector3.zero;
            raft.Sail.set = 0f;
            raft.Body.position = at;
            raft.Body.rotation = turn;
            raft.transform.SetPositionAndRotation(at, turn);
            if (raft.TryGetComponent(out NetBoat shared)) shared.Jump(at, turn);
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET ICENEAR the host lays the raft short of {0} at ({1:0}, {2:0}) and hangs {3:0} m from her at ({4:0}, {5:0})", What(phase), at.x, at.z, Flat2(hostAt - at), hostAt.x, hostAt.z));
        }
        if (host && laid == phase)
        {
            if (!flying)
            {
                flying = true;
                s.Fly(true);
            }
            s.Strand(hostAt, 0f);
        }
        if (raft.remote || pushed >= phase || t < (phase == 0 ? FloeFrom : WallFrom) + Settle) return;
        pushed = phase;
        pushedAt = GameClock.Time;
        aim = phase == 0 && NetAgroundTest.FloeNow(raft, out var floe) ? NetAgroundTest.Flat(floe - raft.transform.position) : Vector3.forward;
        Debug.Log($"NET ICENEAR {(host ? "host" : "joiner")} runs the raft and pushes her at {What(phase)} at {Speed} m/s, {SolidNear(raft.transform.position)} solid ice within {SolidSeen} m of her");
        StartCoroutine(Push(raft, phase));
    }

    static float Flat2(Vector3 v) => new Vector2(v.x, v.z).magnitude;

    static int SolidNear(Vector3 at)
    {
        int n = 0;
        foreach (var c in Physics.OverlapSphere(at, SolidSeen, ~0, QueryTriggerInteraction.Ignore))
            if (c.enabled && IceWallDrawn.IsIce(c)) n++;
        return n;
    }

    System.Collections.IEnumerator Push(Boat raft, int phase)
    {
        float struckSeen = raft.Afloat.StruckAt;
        raft.Body.linearVelocity = aim * Speed;
        raft.row = 1f;
        while (GameClock.Time - pushedAt < PushFor && !raft.remote && raft.Afloat.StruckAt == struckSeen) yield return null;
        raft.row = 0f;
        yield return new WaitForSeconds(3f);
        bool struck = raft.Afloat.StruckAt != struckSeen;
        var p = raft.transform.position;
        var cam = Camera.main;
        float eye = Net.IsServer && cam != null ? Flat2(cam.transform.position - p) : float.NaN;
        float along = Net.IsServer && cam != null ? Mathf.Abs(World.Toward(p.x, cam.transform.position.x)) : float.NaN;
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET ICENEAR {0} at {1}: {2}, the hull holed {3:0.00} L/s, the host's eye {4:0} m off, {5:0} m along, {6} solid ice within {7:0} m of her, at ({8:0}, {9:0}), run {10}, her hold {11:0} L",
            Net.IsServer ? "host" : "joiner", What(phase), struck ? string.Format(CultureInfo.InvariantCulture, "struck at {0:0.00} m/s", raft.Afloat.StruckBy) : "NOT struck", raft.Bilge.holed, eye, along, SolidNear(p), SolidSeen, p.x, p.z, raft.remote ? "elsewhere" : "here", raft.Bilge.Hold));
    }
}
