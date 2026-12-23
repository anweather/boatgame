using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// The people of the town in the caps make way in the played world (#149, behind -people-make-way with -cap-town): each frame, before they are drawn (CapFolkShown), who walks is asked of the players near (PeopleMakeWay) and drawn where they stepped (CapFolkAside). Who walks is learnt from whoever is drawn, so an hour's change of people is seen by itself; those who stand are put in their way on a worker. This eye's own: nothing is sent.
[DefaultExecutionOrder(-50)]
public sealed class CapTownMakeWay : MonoBehaviour
{
    public const string Flag = "-people-make-way", Ground = "Ways/cap-landing";

    readonly List<CapStroll> seen = new();
    readonly HashSet<CapStroll> asked = new();
    readonly WayPlayersNear near = new();
    readonly Dictionary<CapHour, Task<List<CapFolk>>> standing = new();
    CapFolkWay folk;
    WayGround ground;
    float last = float.NaN;
    bool stood;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (!CommandLine.Has(Flag) || !CapTownInWorld.On) return;
        var go = new GameObject("The caps' people make way");
        DontDestroyOnLoad(go);
        go.AddComponent<CapTownMakeWay>();
    }

    void Start()
    {
        var file = Resources.Load<TextAsset>(Ground);
        if (file == null)
        {
            Debug.LogError("No ground for the caps' people to make way on: Resources/" + Ground);
            enabled = false;
            return;
        }
        ground = WayGround.Read(file.bytes);
        CapFolkAside.Hand(Drawn);
    }

    void OnDestroy() => CapFolkAside.Hand(null);

    (Vector3 at, float turn, float step) Drawn(CapStroll s, float seconds)
    {
        if (asked.Add(s)) seen.Add(s);
        return folk == null ? s.At(seconds) : folk.Drawn(s, seconds);
    }

    static float Hour => SkyInScene.Handed.Here ? SkyInScene.Handed.Hour : 12f;

    static List<CapFolk> Standing(CapHour hour)
    {
        var settlement = TestGroundVillages.Plan(CapLanding.Key);
        var all = CapCompany.Gathered(new CapTown(CapLanding.Plan, settlement).Folk(hour, settlement), CapLanding.Plan);
        all.RemoveAll(f => CapStroll.Of(f, CapLanding.Plan) != null);
        return all;
    }

    void Update()
    {
        using var cost = Cost.Of("CapTownMakeWay.Update");
        float t = GameClock.Time, dt = float.IsNaN(last) ? 0f : t - last;
        last = t;
        if (seen.Count == 0) return;
        var hour = CapTownHours.FolkAt(Hour);
        if (!standing.TryGetValue(hour, out var there)) standing[hour] = there = LowWork.Run(() => Standing(hour));
        bool known = there.IsCompletedSuccessfully;
        if (folk == null || known != stood || !Same())
        {
            stood = known;
            folk = new CapFolkWay(seen, known ? there.Result : new List<CapFolk>(), ground);
        }
        seen.Clear();
        asked.Clear();
        near.Look(CapTownInWorld.Corner, dt);
        folk.Step(t, dt, near.players, near.Count, CapTownHours.At(Hour).lamps > 0.5f);
    }

    bool Same()
    {
        foreach (var s in seen) if (!folk.Holds(s)) return false;
        return true;
    }
}
