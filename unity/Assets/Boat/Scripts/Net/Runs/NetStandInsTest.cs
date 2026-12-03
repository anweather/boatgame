using System.Globalization;
using System.Text;
using Unity.Netcode;
using UnityEngine;

// The other player's ship's stand-ins seen from both copies (F48; tools/make/net.mjs <folder> 120 local standins, -net-test-standins on both): once the joiner is in, the host lays the ship at her pier as the Debug page does, sets every sail and casts her off; each copy, once it has had her laid for Settled seconds, holds its own eye 3 m over the sea at each of Looks metres out to sea from her (the way from the home island's middle through her), its view narrowed so she stands half the picture high, for Held seconds, saves a picture (<who>-<metres>m.png in -net-film), holding the eye Kept seconds more so the picture is taken from it (a picture is taken at the frame's end), and logs a NET STANDINS line: the metres, the level her lines give there, her plain's and block's triangles, a sum of her block's corners (so two copies drawing her block alike say the same number), each mast's sail set and its boom's swing as this copy has them.
[DefaultExecutionOrder(32000)]
public class NetStandInsTest : MonoBehaviour
{
    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    public const string Flag = "-net-test-standins";
    public static readonly float[] Looks = { 400f, 1500f, 4000f };
    public const float LaysAt = 14f, Settled = 20f, Held = 4f, Kept = 1f, Tall = 30f, Keep = 0.5f;

    bool laid, said;
    float seenSince = -1f, lookFrom;
    int look = -1;
    Vector3 eye, aim;

    NetworkManager Net => NetworkManager.Singleton;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Join()
    {
        if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), Flag) < 0) return;
        var go = new GameObject("Net stand-ins test");
        DontDestroyOnLoad(go);
        go.AddComponent<NetStandInsTest>();
    }

    void Update()
    {
        using var cost = Cost.Of("NetStandInsTest.Update");
        var berth = OwnRafts.Instance;
        if (Net == null || !Net.IsListening || berth == null || berth.ship == null || Net.IsServer && Net.ConnectedClientsIds.Count < 2) return;
        var ship = berth.ship;
        if (Net.IsServer && !laid && GameClock.Time > LaysAt)
        {
            laid = true;
            berth.ShipForMe();
            ship.SetSails(1f);
            ship.Afloat.MakeFast(null, 0f);
            Debug.Log("NET STANDINS host lays the ship, sets her sails and casts her off");
        }
        if (ship.Stowed)
        {
            seenSince = -1f;
            return;
        }
        if (seenSince < 0f) seenSince = GameClock.Time;
        if (look < 0 && GameClock.Time - seenSince > Settled) Begin(0, ship);
        if (look < 0 || look >= Looks.Length || GameClock.Time - lookFrom < Held) return;
        if (!said)
        {
            said = true;
            Said(ship);
            return;
        }
        if (GameClock.Time - lookFrom < Held + Kept) return;
        said = false;
        if (look + 1 < Looks.Length) Begin(look + 1, ship);
        else look = Looks.Length;
    }

    void Begin(int which, Boat ship)
    {
        look = which;
        lookFrom = GameClock.Time;
        var p = ship.transform.position;
        var way = new Vector2(p.x - World.HomeCentre.x, p.z - World.HomeCentre.y).normalized;
        float level = theSea.Level;
        eye = new Vector3(p.x + way.x * Looks[which], level + 3f, p.z + way.y * Looks[which]);
        aim = p + Vector3.up * Tall * 0.3f;
        var helm = FindFirstObjectByType<Helm>();
        if (helm != null && helm.overview != null) helm.overview.enabled = false;
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("NetStandInsTest.LateUpdate");
        if (look < 0 || look >= Looks.Length) return;
        var cam = Camera.main;
        if (cam == null) return;
        cam.transform.SetPositionAndRotation(eye, Quaternion.LookRotation(aim - eye));
        cam.fieldOfView = Mathf.Clamp(2f * Mathf.Atan(Tall / Keep * 0.5f / Looks[look]) * Mathf.Rad2Deg, 0.3f, 60f);
    }

    void Said(Boat ship)
    {
        bool host = Net.IsServer;
        float metres = Looks[look];
        var args = System.Environment.GetCommandLineArgs();
        int f = System.Array.IndexOf(args, "-net-film");
        if (f >= 0 && f + 1 < args.Length)
        {
            System.IO.Directory.CreateDirectory(args[f + 1]);
            ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(args[f + 1], $"{(host ? "host" : "joiner")}-{metres:0}m.png"));
        }
        var s = ship.GetComponent<BoatStandIns>();
        var sails = new StringBuilder();
        for (int m = 0; m < ship.MastCount; m++)
        {
            var boom = ship.Rig.RigOf(m) != null ? ship.Rig.RigOf(m).Find("Boom") : null;
            sails.Append(string.Format(CultureInfo.InvariantCulture, "{0}{1:0.00}@{2:0}", m > 0 ? "/" : "", ship.SailOf(m).set, boom != null ? Mathf.DeltaAngle(0f, boom.localEulerAngles.y) : 0f));
        }
        string level = metres < BoatLevels.WholeTo ? "whole" : metres < BoatLevels.PlainTo ? "plain" : metres < BoatLevels.BlockTo ? "block" : "far";
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET STANDINS {0} metres={1:0} level={2} plain={3} block={4} blocksum={5:0.0} sails={6}", host ? "host" : "joiner", metres, level, s != null ? s.PlainTriangles : -1, s != null ? s.BlockTriangles : -1, s != null ? s.BlockSum : 0f, sails));
        var cam = Camera.main;
        var under = FindFirstObjectByType<Underwater>();
        var sea = theSea;
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET STANDINS SEEN {0} eye=({1:0.0},{2:0.0},{3:0.0}) off={4:0.0} sea={5:0.00} under={6} far={7} fov={8:0.00}", host ? "host" : "joiner", cam.transform.position.x, cam.transform.position.y, cam.transform.position.z, (cam.transform.position - ship.transform.position).magnitude, sea.Here ? sea.HeightAt(cam.transform.position) : 0f, under != null && under.Showing, FarShapes.Instance != null ? FarShapes.Instance.DrawnThings : -1, cam.fieldOfView));
    }
}
