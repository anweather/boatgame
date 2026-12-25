using System.Collections.Generic;
using UnityEngine;

// The fresh scars' danger in play (#1661, ScarWatch and LandPlan/ScarFalls say what falls and when, the same on every machine): what is heard and seen of it near the eye; a block knocks down this machine's own player if it meets them, and the host lets it hole a boat it comes down on. Not there at all where the cliffs are not broken rock.
public class ScarsInPlay : MonoBehaviour
{
    public const float LooksEvery = 1f;

    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;
    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    readonly ScarWatch watch = new();
    readonly List<ScarStones.Raised> raised = new();
    readonly Dictionary<Vector3, ScarStones.Raised> on = new();
    System.Func<Vector3, float> stirred;
    float nextLook;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (!BrokenCliffsStep.On && !DoorRockSwitch.On(CommandLine.Given)) return;
        var made = new GameObject("Fresh scars") { hideFlags = HideFlags.DontSave };
        DontDestroyOnLoad(made);
        made.AddComponent<ScarsInPlay>();
    }

    void Update()
    {
        using var cost = Cost.Of("ScarsInPlay.Update");
        var cam = Camera.main;
        if (cam == null) return;
        var eye = cam.transform.position;
        if (GameClock.Reached(nextLook)) Look(eye);
        watch.Step(GameClock.World, eye, stirred ??= Stirred, ScarHeard.StruckBy, ScarHeard.StruckAt);
        foreach (var h in watch.heard)
        {
            Sounds.Once(h.name, h.at, h.loud, h.pitch, h.near, h.far);
            if (h.name != ScarHeard.Pebble) Debug.Log($"SCAR {h.name} at ({h.at.x:0}, {h.at.y:0}, {h.at.z:0}), {(h.at - eye).magnitude:0} m off");
        }
        foreach (var stone in watch.stones)
        {
            if (on.TryGetValue(stone.on.middle, out var island)) ScarStones.Draw(island, stone.fall, stone.since, stone.at);
            if (stone.fall.block) Meets(stone);
        }
    }

    void Look(Vector3 eye)
    {
        nextLook = GameClock.Time + LooksEvery;
        var milk = default(Vector4);
        watch.Clear();
        on.Clear();
        ScarStones.Now(raised);
        ScarStones.KeepOnly(raised);
        foreach (var r in raised)
        {
            on[r.middle] = r;
            foreach (var scar in r.rock.Scars)
            {
                watch.Take(r.middle, scar, r.rock.TopAt, eye);
                milk = MilkyFall.Nearer(milk, MilkyFall.Of(scar, r.middle, eye), eye);
            }
        }
        SeaMilk.Show(milk);
    }

    void OnDisable() => SeaMilk.Show(default);

    float Stirred(Vector3 at)
    {
        if (!theSky.Here) return 0f;
        var sea = theSea.InScene;
        return ScarFalls.Stirred(theSky.WeatherAt(new Vector2(at.x, at.z)).Rain, sea != null ? sea.WindAt(at).magnitude : 0f);
    }

    static void Meets(in ScarWatch.Stone stone)
    {
        var me = LandCrew.Mine;
        if (me != null && !me.Shock.Down && stone.fall.Strikes(me.transform.position, stone.since, stone.InWorld))
        {
            me.Shock.Knock(Shocked.DownFor);
            Debug.Log("SCAR a block knocks the player down");
        }
        if (!stone.lands) return;
        var at = stone.InWorld;
        if (at.y < ScarWatch.Splashes) Wake.Splash(new Vector3(at.x, 0f, at.z), 1.5f + 2f * stone.fall.size, 0.6f);
        if (Shared.Together && !Shared.Keeper) return;
        foreach (var boat in Every<Boat>.All)
            if (boat != null && boat.Body != null && boat.gameObject.activeInHierarchy) Holes(boat, at, stone.fall.size);
    }

    static void Holes(Boat boat, Vector3 at, float size)
    {
        var local = boat.transform.InverseTransformPoint(at);
        if (!ScarWatch.OnDeck(local, boat.design.beam, boat.design.length, size)) return;
        var shown = boat.GetComponent<PatchesShown>();
        bool patched = shown != null && shown.Set != null;
        int broken = patched ? BoatPatches.BreakNearest(shown.Set, local, ScarWatch.Patches(size)) : 0;
        if (!patched && boat.Bilge != null) boat.Bilge.Fought(ScarWatch.RockLitres * size);
        boat.Body.AddForceAtPosition(Vector3.down * (ScarWatch.Presses * size), at, ForceMode.Impulse);
        Debug.Log($"SCAR a block comes down on {boat.name}: {broken} patches broken");
    }
}
