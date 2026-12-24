using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// An ordinary storm over home in the sailing world (#1706, -storms-at-home; off, nothing here is made): on the machine that decides, what a crew left lying low on home's beach is taken by the sea at the storm's height and laid down again along the shore (StormTakes), once a storm; and whether anything lies there now, for the villagers who warn of it (StormSays, LiesLow). The Debug page's rows move the clock on to the next one's first wisps, its gong or its first gust. Everything else of the storm is the weather's own (StormsAtHome) and the village's own day (HomeStormFolk).
public sealed class StormAtHomeInPlay : MonoBehaviour
{
    public const int HourRow = 416;
    public const float LooksEvery = 2f, LooksBack = 60f, JustBefore = 20f;

    public static bool LiesLow { get; private set; }

    float next;
    int done;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        LiesLow = false;
        if (Islands.Instance == null || !StormsAtHome.Comes(Pace.Settings)) return;
        DontDestroyOnLoad(new GameObject("Ordinary storms over home").AddComponent<StormAtHomeInPlay>().gameObject);
        MenuRows.Place(HourRow, false, add =>
        {
            add("An ordinary storm: its first wisps", () => To(StormsAtHome.CirrusLead));
            add("An ordinary storm: the gong", () => To(HomeStorm.WordAt));
            add("An ordinary storm: it strikes", () => To(0f));
        });
    }

    static void To(float lead)
    {
        var pace = Pace.Settings;
        double clock = Storms.Clock(pace.Weather(GameClock.World), pace) + lead + JustBefore;
        foreach (var f in StormsAtHome.Until(Islands.Instance.seed, pace, clock + 20.0 * StormsAtHome.Apart))
            if (f.overheadAt > clock)
            {
                GameClock.MoveWorldTo(StormsAtHome.WorldOf(f.overheadAt - lead - JustBefore, pace));
                return;
            }
    }

    void Update()
    {
        using var cost = Cost.Of("StormAtHomeInPlay.Update");
        if (!GameClock.Reached(next) || Islands.Instance == null || LooseThings.Instance == null) return;
        next = GameClock.Next(LooksEvery);
        var pace = Pace.Settings;
        int seed = Islands.Instance.seed;
        double clock = Storms.Clock(pace.Weather(GameClock.World), pace);
        if (!StormsAtHome.Nearest(seed, pace, clock, HomeStorm.Begins, HomeStorm.BackBy, out var front))
        {
            LiesLow = false;
            return;
        }
        var low = Low(IslandPlan.Home(seed));
        LiesLow = low.Count > 0;
        double takes = StormTakes.At(front);
        if (!LooseThings.Keeper || done == front.key || clock < takes) return;
        done = front.key;
        if (clock < takes + LooksBack) Take(seed, IslandPlan.Home(seed), low);
    }

    static List<Loose> Low(IslandPlan home)
    {
        var low = new List<Loose>();
        float sea = SeaInScene.Handed.Level;
        foreach (var x in LooseThings.Instance.All)
        {
            if (x == null || !StormTakes.Lies(x.State == LooseState.Free, !LandFaces.Gone(x.On), x.transform.position.y - sea)) continue;
            if ((World.Of(new Vector2(x.transform.position.x, x.transform.position.z)) - home.centre).magnitude < home.half * 1.42f) low.Add(x);
        }
        low.Sort((a, b) => a.Id.CompareTo(b.Id));
        return low;
    }

    static void Take(int seed, IslandPlan home, List<Loose> low)
    {
        var laid = new List<Vector2>();
        foreach (var x in low)
        {
            string was = string.Format(CultureInfo.InvariantCulture, "STORM at home took thing {0} ({1}) from ({2:0.0}, {3:0.0})", x.Id, x.Kind, x.transform.position.x, x.transform.position.z);
            if (StormTakes.Eats(x.Kind))
            {
                LooseThings.Instance.Remove(x);
                Debug.Log(was + ": gone");
                continue;
            }
            var places = StormTakes.Places(home, World.Of(new Vector2(x.transform.position.x, x.transform.position.z)), seed, 1, laid);
            if (places.Count == 0 || !places[0].onSand) continue;
            var at = places[0].at;
            laid.Add(new Vector2(at.x, at.z));
            var there = World.InScene(new Vector2(at.x, at.z));
            LooseThings.Instance.LaidByTheSea(x, new Vector3(there.x, at.y, there.y), places[0].yaw);
            Debug.Log(was + string.Format(CultureInfo.InvariantCulture, " and laid it at ({0:0.0}, {1:0.0})", there.x, there.y));
        }
    }
}
