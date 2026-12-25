using System.Collections;
using System.Globalization;
using System.IO;
using UnityEngine;

// A visit to the nearest great city in the sailing world (C68, a measurer; tools/measure/city/visit.mjs): a game started with the island maker's islands on, aboard, and -city-visit <folder> carries the raft, the player aboard, to FarOff past the reach of the great city nearest home (NearestCity; or -city-visit-at <theme>:<seed>, the world's islands and sky put on that seed first, as the city's own scene does, so a city of another seed is laid in the sailing world: Mawas, bone:13), waits for its island to be made whole and weighs the game's memory there (CityWeighed.Memory); carries it to OffQuay off the quay's end, waits for the island to be raised and the city laid round it (CitiesInWorld), its people and its doors and furnished rooms made, says how long after its island was raised it was laid and weighs the city's meshes and the memory again; in the second round takes its pictures (CityPictured) and walks the city's route from the quay (CityWalk.RouteOf, as the city's own scene walks it); carries the raft back to FarOff, waits for the city to be let go with its island and weighs again, after a collection and the unused assets let go; three rounds (Rounds), the pictures and the walk only in the second (WalkedIn), so the first and third weigh a lay and a letting go alone and each return lays the city again. Each step a CITY VISIT line; the lay's long frames are the city's own CITY HITCH lines. Then the game quits. With -city-visit-night <hour> (F53) the first round, once laid, takes the city from the sea at night, and ends.
public class CityVisit : MonoBehaviour
{
    const string Flag = "-city-visit", AtFlag = "-city-visit-at";
    const int Rounds = 3, WalkedIn = 2;
    const float FarOff = 5000f, WhileMade = 4000f, OffQuay = 150f, Settle = 6f, StartsWithin = 60f, MadeWithin = 120f, LayWithin = 180f, ReadyWithin = 240f, WalkWithin = 1500f, LetGoWithin = 90f;
    const double MB = 1048576.0;

    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    string folder, theme;
    MadeIslands made;
    PlacedIsland placed;
    int seed;
    Vector3 seaward, far, offTheQuay;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Listen()
    {
        if (!CommandLine.Has(Flag) || CityStart.In) return;
        new GameObject("City visit").AddComponent<CityVisit>().folder = SwitchValue.Folder(Flag, "city-visit");
    }

    public static void Say(string line) => Debug.Log("CITY VISIT " + line);

    static string F(string format, params object[] args) => string.Format(CultureInfo.InvariantCulture, format, args);

    static void Carry(Vector3 at, Vector3 facing)
    {
        var raft = CityBoats.Raft;
        var s = Sailor.Mine;
        if (raft == null) return;
        if (s != null) s.Fly(false);
        float sea = SeaInScene.Handed.Level;
        CityBoats.LayRaft(new Vector3(at.x, sea, at.z), Quaternion.LookRotation(new Vector3(facing.x, 0f, facing.z)));
        LandCrew.Mine?.BoardAt(raft, raft.transform.position);
    }

    IEnumerator Start()
    {
        Directory.CreateDirectory(folder);
        float wait = GameClock.Time + StartsWithin;
        while (GameClock.Time < wait && (Sailor.Mine == null || CityBoats.Raft == null || Islands.Instance == null || CitiesInWorld.Instance == null)) yield return null;
        yield return MeasurerWait.Game(3f);
        string failed = null;
        for (var visit = Visit(why => failed = why); visit.MoveNext();) yield return visit.Current;
        Say(failed != null ? "FAILED: " + failed : "done");
        MeasuredEnd.Quit();
    }

    IEnumerator Visit(System.Action<string> failed)
    {
        made = IslandPlan.Source as MadeIslands;
        if (made == null || Islands.Instance == null || CitiesInWorld.Instance == null || !CitiesInWorld.Instance.enabled)
        {
            failed("the island maker's islands are not on (start with -made-islands)");
            yield break;
        }
        if (!FindTheCity())
        {
            failed("no such great city on seed " + seed);
            yield break;
        }
        var centre = placed.centre;
        var home = (World.HomeCentre - centre).normalized;
        float reach = placed.recipe.Reach;
        Carry(new Vector3(centre.x + home.x * (reach + WhileMade), 0f, centre.y + home.y * (reach + WhileMade)), new Vector3(-home.x, 0f, -home.y));
        float wait = GameClock.Time + MadeWithin;
        IslandSites sites = null;
        while (GameClock.Time < wait && (sites = made.SitesOf(seed, placed.key)) == null) yield return null;
        if (sites == null || sites.city == null)
        {
            failed("its island not made whole within 120 s");
            yield break;
        }
        SetTheWay(sites.city, reach);
        for (int round = 1; round <= Rounds; round++)
        {
            CityScene city = null;
            for (var lay = Lay(round, laid => city = laid); lay.MoveNext();) yield return lay.Current;
            if (city == null)
            {
                failed("the city not laid within " + LayWithin + " s of arriving");
                yield break;
            }
            var pictures = new CityPictured(city, seaward, folder);
            if (CityPictured.AtNight(out float hour))
            {
                yield return pictures.Night(hour);
                yield break;
            }
            if (round == WalkedIn)
            {
                yield return pictures.ByDay();
                yield return Walk(city);
            }
            for (var letGo = LetGo(round); letGo.MoveNext();) yield return letGo.Current;
        }
    }

    bool FindTheCity()
    {
        seed = Islands.Instance.seed;
        var asked = SwitchValue.After(AtFlag)?.Split(':');
        if (asked != null && asked.Length == 2 && int.TryParse(asked[1], out int askedSeed))
        {
            seed = askedSeed;
            Islands.Instance.seed = seed;
            if (theSky.Here) theSky.InScene.seed = seed;
            IslandPlan.Changed();
            placed = made.CityOf(seed, asked[0]);
            theme = asked[0];
        }
        else if (new NearestCity().Find(seed, World.HomeCentre, out var nearest)) placed = made.CityAt(seed, nearest, out theme);
        if (placed == null) return false;
        var centre = placed.centre;
        Say(F((asked != null ? "the great city asked for" : "the nearest great city to home") + " on seed {0}: the city of {1} at ({2:0}, {3:0}), {4:0.0} km from home, its reach {5:0} m", seed, theme, centre.x, centre.y, (World.HomeCentre - centre).magnitude / 1000f, placed.recipe.Reach));
        return true;
    }

    void SetTheWay(CityPlan plan, float reach)
    {
        var centre = placed.centre;
        seaward = new Vector3(plan.seaward.x, 0f, plan.seaward.y).normalized;
        var quayEnd = new Vector3(centre.x + plan.quayEnd.x, 0f, centre.y + plan.quayEnd.y);
        far = new Vector3(centre.x, 0f, centre.y) + seaward * (reach + FarOff);
        offTheQuay = quayEnd + seaward * OffQuay;
        Say(F("{0}'s plan made: the quay's end at ({1:0}, {2:0}), facing ({3:0.00}, {4:0.00})", plan.name, quayEnd.x, quayEnd.z, seaward.x, seaward.z));
    }

    long before, whenLaid;

    IEnumerator Lay(int round, System.Action<CityScene> laid)
    {
        Carry(far, -seaward);
        yield return MeasurerWait.Game(Settle);
        yield return Collected();
        before = CityWeighed.Allocated;
        Say(F("round {0}, {1:0} m off its reach before: {2}", round, FarOff, CityWeighed.Memory()));
        Carry(offTheQuay, -seaward);
        float carried = GameClock.Time;
        while (GameClock.Time < carried + LayWithin && (CitiesInWorld.Instance.Laid == null || !CitiesInWorld.Instance.Laid.Laid)) yield return null;
        var city = CitiesInWorld.Instance.Laid;
        if (city == null || !city.Laid) yield break;
        Say(F("round {0}: {1} laid {2:0.0} s after its island was raised ({7:0.0} s of the game's clock, which a long frame holds short; {3:0.0} s of it after the raft was carried off its quay), over {4} frames; the slowest frame laying it: {5}; hitches over 33 ms while laying {6}", round, city.Plan.name, city.LaidAfterRaisedReally, city.LaidAt - carried, city.LaidFrames, city.SlowestArriving, city.Hitches.Count, city.LaidAfterRaised));
        float wait = GameClock.Time + ReadyWithin;
        while (GameClock.Time < wait && (CityFaces.People == null || !CityFaces.People.Ready || CityIndoorsShown.Instance == null || !CityIndoorsShown.Instance.Ready)) yield return null;
        yield return MeasurerWait.Game(Settle);
        var weight = CityWeighed.Of(city.transform);
        whenLaid = CityWeighed.Allocated;
        Say(F("round {0}, laid with its people ({1}) and its doors and rooms ({2}): its meshes {3}; {4}", round, CityFaces.People != null ? CityFaces.People.Said : "none", CityIndoorsShown.Instance != null ? CityIndoorsShown.Instance.Said : "none", weight, CityWeighed.Memory()));
        laid(city);
    }

    IEnumerator LetGo(int round)
    {
        Carry(far, -seaward);
        float wait = GameClock.Time + LetGoWithin;
        while (GameClock.Time < wait && CitiesInWorld.Instance.Laid != null) yield return null;
        bool gone = CitiesInWorld.Instance.Laid == null;
        yield return MeasurerWait.Game(Settle);
        yield return Collected();
        long after = CityWeighed.Allocated;
        int objects = 0;
        foreach (var t in FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (t.GetComponentInParent<CityScene>(true) != null) objects++;
        float share = whenLaid > before ? (float)(whenLaid - after) / (whenLaid - before) : float.NaN;
        Say(F("round {0}, carried {1:0} m off its reach: the city {2}, its objects left {3}; given back {4:0.0}% of what laying it took in Unity's count ({5:0.0} MB before, {6:0.0} laid, {7:0.0} after); {8}", round, FarOff, gone ? "let go" : "NOT let go", objects, share * 100f, before / MB, whenLaid / MB, after / MB, CityWeighed.Memory()));
    }

    static IEnumerator Collected()
    {
        System.GC.Collect();
        System.GC.WaitForPendingFinalizers();
        var unloading = Resources.UnloadUnusedAssets();
        while (!unloading.isDone) yield return null;
        System.GC.Collect();
        yield return MeasurerWait.Game(1f);
    }

    static IEnumerator Walk(CityScene city)
    {
        if (Sailor.Mine == null) yield break;
        LandCrew.Mine?.Strand(city.QuayMiddle(), city.FacingInland);
        yield return MeasurerWait.Game(2f);
        var walk = CityWalk.Logged(CityWalk.RouteOf(city));
        float wait = GameClock.Time + WalkWithin;
        while (GameClock.Time < wait && walk != null && !walk.Done && !walk.Stuck) yield return null;
        Say(walk == null ? "the walk not begun" : F("the walk from the quay {0}: {1:0} m walked of {2} points, off the streets {3} of {4} half-seconds, in the water {5}", walk.Done ? "reached its end" : walk.Stuck ? "STUCK at " + walk.StuckAt : "NOT ended in " + WalkWithin + " s", walk.walked, walk.way.Count, walk.offStreet, walk.samples, walk.wet));
        if (walk != null) Destroy(walk.gameObject);
    }
}
