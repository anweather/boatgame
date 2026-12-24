using System.Collections.Generic;
using UnityEngine;

// A great city's people telling the crew of a shore it has not walked (KnownHere, Tales), as the homes of the ordinary islands do: once a visit the grown one nearest to somebody of the crew ashore, within Unasked, and again whoever is nearest to a raised hand; in their city's own words, hummed from where they stand and written beside their head behind -talk. A visit ends when nobody of the crew has had a citizen near for a while. A city's crowd has no bodies of its own to point with yet, so they only say it.
public sealed class CityTells : MonoBehaviour
{
    public const float StepsEvery = 0.5f, Unasked = 4f, Asks = 5f, AskedEvery = 12f, Forgets = 240f, HeadShare = 0.9f;

    readonly OneSpeaks speaks = new();
    readonly List<Vector3> ears = new(), asking = new();
    readonly List<CityFigure> near = new();
    Material letters;
    float next, lastSaid = float.NegativeInfinity, lastNear = float.NegativeInfinity;
    bool told;
    int clothSaid;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (KnownHere.From == null && !CommandLine.Has(VillageTalk.Flag)) return;
        new GameObject("The cities tell").AddComponent<CityTells>();
    }

    void Update()
    {
        using var cost = Cost.Of("CityTells.Update");
        float now = GameClock.Time;
        speaks.Written(now, letters);
        if (!GameClock.Reached(next)) return;
        next = GameClock.Next(StepsEvery);
        if (KnownHere.From == null || CityFaces.People is not CityPeopleFace { Ready: true } people || Camera.main == null) return;
        ears.Clear();
        asking.Clear();
        HomesInWorld.Heard(ears, asking);
        if (now - lastSaid > AskedEvery && Tell(people, asking, Asks, now)) return;
        if (now - lastNear > Forgets) told = false;
        if (NearestOf(people, ears, Unasked, out _) is null) return;
        lastNear = now;
        if (!told) Tell(people, ears, Unasked, now);
    }

    CityFigure? NearestOf(CityPeopleFace people, List<Vector3> all, float within, out Vector3 whose)
    {
        CityFigure? best = null;
        whose = default;
        foreach (var ear in all)
        {
            if (Nearest(people, ear, within) is not { } one) continue;
            within = (one.at - new Vector2(ear.x, ear.z)).magnitude;
            best = one;
            whose = ear;
        }
        return best;
    }

    CityFigure? Nearest(CityPeopleFace people, Vector3 ear, float within)
    {
        people.Seen(new Vector2(ear.x, ear.z), within, 12, near);
        CityFigure? best = null;
        float least = within;
        foreach (var f in near)
        {
            float far = (f.at - new Vector2(ear.x, ear.z)).magnitude;
            if (f.age == CityAge.Child || f.pace > 0.05f || far >= least) continue;
            least = far;
            best = f;
        }
        return best;
    }

    bool Tell(CityPeopleFace people, List<Vector3> all, float within, float now)
    {
        if (NearestOf(people, all, within, out var ear) is not { } one || KnownHere.From(World.Of(new Vector2(ear.x, ear.z))) is not { } shore) return false;
        var who = people.Folk.people[one.who];
        int cloth = KnownHere.ClothFor(World.Of(new Vector2(ear.x, ear.z)));
        bool ofTheCloth = cloth != KnownHere.NoCloth && cloth != clothSaid;
        if (ofTheCloth) clothSaid = cloth;
        string words = ofTheCloth ? ClothWords.Lies(who.town.voice) : KnownHere.Words(who.town.voice, shore);
        float feet = ear.y - PlayerEye;
        var at = new Vector3(one.at.x, feet + one.tall * HeadShare, one.at.y);
        letters ??= Letters();
        speaks.Says(new TalkLine { kind = ofTheCloth ? TalkKind.Cloth : TalkKind.Shore, who = who, words = words, about = ofTheCloth ? cloth : shore.number, moment = TalkSettings.Default.Moment(GameClock.World) }, null, now, _ => at);
        lastSaid = now;
        told = true;
        Debug.Log($"CITY {who.name} said: {words}");
        return true;
    }

    const float PlayerEye = 1.6f;

    static Material Letters()
    {
        foreach (var p in FindObjectsByType<VillagePeople>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (p.talkLetters != null) return p.talkLetters;
        return null;
    }

    void OnDestroy() => speaks.Dispose();
}
