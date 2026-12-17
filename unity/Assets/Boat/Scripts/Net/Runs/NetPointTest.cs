using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// A held-out arm points where the player looks, seen by a second player (B444; tools/make/net.mjs <folder> 120 local point), on both copies (-net-test-point): the host lays the raft 70 m off the dock and stands at its landward side, the joiner at its seaward side holds its right arm out at a fin 300 m off and then at white water over a reef 1 km off; each copy logs how far the drawn arm, shoulder to hand, lies off the sign, and the host pictures what it sees.
public class NetPointTest : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RegisterRun()
    {
        NetSession.RunWhenAsked("-net-test-point", go => go.AddComponent<NetPointTest>());
    }

    const float From = 40f, Each = 20f, MeasureAfter = 8f, FinOff = 300f, ReefOff = 1000f, FinTurn = 25f, ReefTurn = -30f, BehindBy = 1.1f, AsideBy = 1.1f;

    bool laid, boarded;
    int measured = -1, stood = -1;
    Transform fin, reef;

    NetworkManager Net => NetworkManager.Singleton;

    static Boat Raft()
    {
        foreach (var b in Every<Boat>.All)
            if (b.IsTheRaft && !b.Stowed) return b;
        return null;
    }

    static NetSailor Other()
    {
        foreach (var o in NetSailor.All)
            if (o != null && !o.IsOwner) return o;
        return null;
    }

    static Vector3 Seaward() => IslandPlan.Home(Village.Instance.seed) is var home ? new Vector3(home.villageWay.x, 0f, home.villageWay.y).normalized : Vector3.forward;

    static Vector3 Off(Boat raft, float turn, float range)
    {
        var at = raft.transform.position + Quaternion.Euler(0f, turn, 0f) * Seaward() * range;
        at.y = 0f;
        return at;
    }

    static Material Like(Boat raft, bool cloth)
    {
        Material first = null;
        foreach (var r in raft.GetComponentsInChildren<MeshRenderer>())
        {
            if (r.sharedMaterial == null) continue;
            first ??= r.sharedMaterial;
            if (cloth == r.name.ToLowerInvariant().Contains("sail")) return r.sharedMaterial;
        }
        return first;
    }

    Transform Sign(Boat raft, string name, PrimitiveType shape, Vector3 scale, Quaternion turn, bool cloth)
    {
        var go = GameObject.CreatePrimitive(shape);
        go.name = name;
        Destroy(go.GetComponent<Collider>());
        go.transform.localScale = scale;
        go.transform.rotation = turn;
        var like = Like(raft, cloth);
        if (like != null) go.GetComponent<MeshRenderer>().sharedMaterial = like;
        return go.transform;
    }

    void Update()
    {
        using var cost = Cost.Of("NetPointTest.Update");
        var s = Sailor.Mine;
        var raft = Raft();
        if (Net == null || !Net.IsListening || s == null || raft == null || Village.Instance == null || Net.IsServer && Net.ConnectedClientsIds.Count < 2) return;
        bool host = Net.IsServer;
        var sea = Seaward();
        if (host && !laid && GameClock.Time > 12f)
        {
            laid = true;
            NetHandsTest.Lay(raft);
        }
        if (GameClock.Time < 20f) return;
        if (!boarded)
        {
            boarded = true;
            var side = Vector3.Cross(Vector3.up, sea);
            s.Board(raft, raft.transform.position + (host ? -sea * 0.8f + side * 0.5f : sea * 0.8f));
            Debug.Log("NET POINT the " + (host ? "host" : "joiner") + " stands at the raft's " + (host ? "landward" : "seaward") + " side");
        }
        if (fin == null)
        {
            fin = Sign(raft, "Fin (the pointing run)", PrimitiveType.Cube, new Vector3(0.15f, 2.5f, 2.5f), Quaternion.LookRotation(sea) * Quaternion.Euler(45f, 0f, 0f), false);
            reef = Sign(raft, "White water over a reef (the pointing run)", PrimitiveType.Cylinder, new Vector3(80f, 1.2f, 30f), Quaternion.identity, true);
        }
        fin.position = Off(raft, FinTurn, FinOff);
        reef.position = Off(raft, ReefTurn, ReefOff);
        float t = GameClock.Time - From;
        int phase = t < 0f ? -1 : t < Each ? 0 : t < 2f * Each ? 1 : 2;
        var target = phase == 0 ? fin.position : reef.position;
        var mate = host ? Other() : null;
        if (host && (phase == 0 || phase == 1) && stood < phase && mate != null)
        {
            stood = phase;
            var along = target - mate.Eyes;
            along.y = 0f;
            along.Normalize();
            s.Board(raft, mate.Feet - along * BehindBy - Vector3.Cross(Vector3.up, along) * AsideBy);
            var watched = mate;
            var sign = phase == 0 ? fin : reef;
            s.TestLook(() => Camera.main == null ? sign.position : Between(Camera.main.transform.position, sign.position, watched.Robot != null ? watched.Robot.HandAt(1) : sign.position));
            Debug.Log("NET POINT the host stands behind the joiner on the line to " + (phase == 0 ? "the fin" : "the reef"));
        }
        if (!host)
        {
            if (phase == 0 || phase == 1)
            {
                s.TestLook(() => (phase == 0 ? fin : reef).position);
                s.TestFree(new ArmPoses(FreePose.None, FreePose.Ahead));
            }
            else s.TestFree(null);
        }
        int moment = phase * 3 + (int)((t - phase * Each - MeasureAfter) / 3f);
        if (phase < 0 || phase > 1 || t - phase * Each < MeasureAfter || moment >= phase * 3 + 3 || measured >= moment) return;
        var robot = host ? Other()?.Robot : s.Robot;
        if (robot == null) return;
        measured = moment;
        string what = phase == 0 ? "the fin" : "the reef";
        var shoulder = robot.UpperArmAt(1);
        var way = robot.HandAt(1) - shoulder;
        var toSign = target - shoulder;
        float yawOff = Mathf.DeltaAngle(Mathf.Atan2(toSign.x, toSign.z) * Mathf.Rad2Deg, Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg);
        float pitchOff = Mathf.Atan2(way.y, new Vector2(way.x, way.z).magnitude) * Mathf.Rad2Deg - Mathf.Atan2(toSign.y, new Vector2(toSign.x, toSign.z).magnitude) * Mathf.Rad2Deg;
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET POINT {0} sees the joiner's arm at {1} {2:0} m off: off the sign by yaw {3:0.00}, pitch {4:0.00} degrees", host ? "host" : "joiner", what, toSign.magnitude, yawOff, pitchOff));
        if (!host || moment % 3 != 0) return;
        var cam = Camera.main;
        if (cam != null)
        {
            var sp = cam.WorldToScreenPoint(target);
            var hp = cam.WorldToScreenPoint(robot.HandAt(1));
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET POINT host's screen {0}x{1}: the sign at ({2:0}, {3:0}) ahead {4}, the joiner's hand at ({5:0}, {6:0})", Screen.width, Screen.height, sp.x, Screen.height - sp.y, sp.z > 0f, hp.x, Screen.height - hp.y));
        }
        var film = Film();
        string name = "helm-sees-the-crewmate-point-at-" + (phase == 0 ? "a-fin-300m" : "a-reef-1km");
        if (film != null) ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(film, name + ".png"));
        Debug.Log("NET POINT a picture: " + name + (film != null ? "" : " (no film folder)"));
    }

    static Vector3 Between(Vector3 eye, Vector3 a, Vector3 b) => eye + (a - eye).normalized + (b - eye).normalized;

    static string Film()
    {
        var args = System.Environment.GetCommandLineArgs();
        int i = System.Array.IndexOf(args, "-net-film");
        return i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
    }
}
