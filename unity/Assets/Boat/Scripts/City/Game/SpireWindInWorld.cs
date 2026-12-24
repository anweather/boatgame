using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

// The wind among the needles in the sailing world (brief 427), only with -spire-isles: of the island of spires nearest the eye the needles are laid for the wind (WindRound), worked out on a low worker, and handed to the sea, whose wind, waves and sounds then know them; past Within they are let go.
public sealed class SpireWindInWorld : MonoBehaviour
{
    public const float LookEvery = 1f, Within = 3000f;

    SpireIslesHanded.Isle laid;
    Task<WindRound> laying;
    Sea told;
    float nextLook;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (!SpireSwitch.On) return;
        var go = new GameObject("The wind among the spires");
        DontDestroyOnLoad(go);
        go.AddComponent<SpireWindInWorld>();
    }

    public static WindRound Of(SpireIsle isle, Vector2 centre) => WindRound.Between(isle.spires.Select(s => new WindRound.Post(centre + s.blades[0].heart, 0.5f * s.blades[0].thick, s.High)).ToList());

    void Update()
    {
        using var cost = Cost.Of("SpireWindInWorld.Update");
        if (laying is { IsCompleted: true } && told != null)
        {
            if (laying.IsFaulted) Debug.LogException(laying.Exception);
            else told.windRound = laying.Result;
            laying = null;
        }
        if (laying != null || !GameClock.Reached(nextLook)) return;
        nextLook = GameClock.Next(LookEvery);
        var cam = Camera.main;
        var isles = Islands.Instance;
        var sea = SeaInScene.Handed.InScene;
        if (cam == null || isles == null || sea == null || SpireIslesHanded.Current is not { } handed) return;
        Look(new Vector2(cam.transform.position.x, cam.transform.position.z), isles.Raised, sea, handed);
    }

    void Look(Vector2 eye, IEnumerable<RaisedIsland> raised, Sea sea, SpireIslesHanded handed)
    {
        SpireIslesHanded.Isle best = null;
        var centre = Vector2.zero;
        float least = Within;
        foreach (var b in raised)
        {
            float off = (b.plan.centre - eye).magnitude - b.plan.half;
            if (off >= least || handed.Under(b.plan.made) is not { } isle) continue;
            (least, best, centre) = (off, isle, b.plan.centre);
        }
        if (best == laid && told == sea) return;
        (laid, told) = (best, sea);
        sea.windRound = null;
        if (best != null) laying = LowWork.Run(() => Of(best.Shape, centre));
    }
}
