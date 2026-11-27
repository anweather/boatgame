using System.Collections.Generic;
using UnityEngine;

// A scripted walk through the city in its own scene (C38; tools/measure/city/city.mjs --walk): the player walks a list of points on the ground (the core's route, CityNetwork.Route), looking at the next and moving ahead until within Reached of it; counts the metres walked over the ground, the samples off the streets (not on the city's bare ground, IslandPlan.bare: CityBare) and in the water (swimming), and stops as stuck when it has moved under StuckUnder in StuckFor seconds.
public class CityWalk : MonoBehaviour
{
    public const float Reached = 1.6f, StuckFor = 6f, StuckUnder = 0.5f, SampleEvery = 0.5f;

    public static CityWalk Current { get; private set; }

    public List<Vector3> way = new();
    public int next;
    public float walked, seconds;
    public int samples, offStreet, wet;
    public bool Done { get; private set; }
    public bool Stuck { get; private set; }
    public Vector3 StuckAt { get; private set; }

    Vector3 last, anchor;
    float anchorSince, nextSample;
    bool begun;

    public static CityWalk Begin(List<Vector3> way)
    {
        if (Current != null) Destroy(Current.gameObject);
        var go = new GameObject("City walk");
        Current = go.AddComponent<CityWalk>();
        Current.way = way;
        return Current;
    }

    void OnDestroy()
    {
        if (Current == this) Current = null;
        var s = Sailor.Mine;
        if (s != null)
        {
            s.TestMove(Vector2.zero);
            s.TestLook(() => null);
        }
    }

    void Update()
    {
        using var cost = Cost.Of("CityWalk.Update");
        var s = Sailor.Mine;
        var city = CityScene.Instance;
        if (s == null || city == null || Done || Stuck || way.Count == 0) return;
        var feet = s.transform.position;
        if (!begun)
        {
            begun = true;
            last = anchor = feet;
            anchorSince = GameClock.Time;
        }
        var flat = new Vector2(feet.x - last.x, feet.z - last.z);
        walked += flat.magnitude;
        seconds += GameClock.Step;
        last = feet;
        while (next < way.Count && new Vector2(way[next].x - feet.x, way[next].z - feet.z).magnitude < Reached) next++;
        if (next >= way.Count)
        {
            Done = true;
            s.TestMove(Vector2.zero);
            return;
        }
        var target = way[next];
        s.TestLook(() => target + Vector3.up * 1.6f);
        s.TestMove(Vector2.up);
        if (GameClock.Reached(nextSample))
        {
            nextSample = GameClock.Next(SampleEvery);
            samples++;
            if (s.Swimming) wet++;
            if (city.Island.bare == null || !city.Island.bare(new Vector2(feet.x - city.Centre.x, feet.z - city.Centre.y))) offStreet++;
        }
        if ((feet - anchor).magnitude > StuckUnder)
        {
            anchor = feet;
            anchorSince = GameClock.Time;
        }
        else if (GameClock.Time - anchorSince > StuckFor)
        {
            Stuck = true;
            StuckAt = feet;
            s.TestMove(Vector2.zero);
        }
    }
}
