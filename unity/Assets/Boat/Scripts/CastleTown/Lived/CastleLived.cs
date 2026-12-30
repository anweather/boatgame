using System.Collections.Generic;
using UnityEngine;

// The castle town lived in (#1824), only with -castle-town: its bridges from the start, for they are the crew's and saved; and while the town stands on its raised isle its people (CastlePeople), the smoke of its hearths (SmallPlaceSmokes) and its lamps' light from dusk, those in the rooms by day too (HomeVillageLamps). All but the bridges are let go with the town.
public sealed class CastleLived : MonoBehaviour
{
    public const float LooksEvery = 0.5f, Smokes = 40f, SeenWithin = 16f, LampBright = 0.7f, LampWide = 0.24f;

    CastleBridgesInPlay bridges;
    CastlePeople people;
    GameObject about;
    Transform laidOn;
    VillagePeople looks;
    ICastleStands town;
    readonly CastlePeople.Read read = new();
    float nextLook;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (!CastleSwitch.On || CastleHanded.Current == null) return;
        var go = new GameObject("The castle town, lived in");
        DontDestroyOnLoad(go);
        go.AddComponent<CastleLived>();
    }

    void Awake() => bridges = gameObject.AddComponent<CastleBridgesInPlay>();

    void Update()
    {
        using var cost = Cost.Of("CastleLived.Update");
        if (!GameClock.Reached(nextLook)) return;
        nextLook = GameClock.Next(LooksEvery);
        town ??= FindFirstObjectByType<CastleTownInWorld>();
        bridges.town = town;
        var root = town != null && town.Ready ? town.Root : null;
        if (root == laidOn) return;
        LetGo();
        laidOn = root;
        if (root != null) Lives();
    }

    void Lives()
    {
        var plan = town.Isle.Plan;
        about = new GameObject("Smoke and lamps");
        about.transform.SetParent(town.Root, false);
        var hearths = new List<Vector3>();
        float share = Mathf.Min(1f, Smokes / Mathf.Max(1, plan.smokes.Count));
        for (int k = 0; k < plan.smokes.Count; k++)
            if (Mathf.FloorToInt((k + 1) * share) > Mathf.FloorToInt(k * share)) hearths.Add(plan.smokes[k]);
        SmallPlaceSmokes.Over(about.transform, hearths, town.Isle.centre);
        var out_ = HomeVillageLamps.Hang(about.transform, plan.lamps.ConvertAll(l => (town.Root.TransformPoint(l), LampWide)));
        out_.bright = LampBright;
        var within = HomeVillageLamps.Hang(about.transform, plan.burning.ConvertAll(l => (town.Root.TransformPoint(l), LampWide)));
        (within.litBy, within.within, within.bright) = (() => true, SeenWithin, LampBright);
        town.ByDay = () => !out_.Lit;
        if (Looks() is { } from) bridges.people = people = CastlePeople.Begin(town, bridges, from, read);
        Debug.Log($"CASTLE lived in: {hearths.Count} hearths smoke, {plan.lamps.Count} lamps, {plan.burning.Count} in the rooms");
    }

    VillagePeople Looks()
    {
        if (looks != null) return looks;
        foreach (var p in FindObjectsByType<VillagePeople>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (p.GetType() == typeof(VillagePeople)) looks = p;
        if (looks == null) Debug.LogWarning("CASTLE no people's files in this scene: the castle town stands empty");
        return looks;
    }

    void LetGo()
    {
        if (people != null) Destroy(people.gameObject);
        if (about != null) Destroy(about);
        (bridges.people, people, about, laidOn) = (null, null, null, null);
    }

    void OnDestroy() => LetGo();
}
