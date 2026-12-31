using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// A leap of the world's clock or of the places in it, planned before it is made (B504, #1288; the user, 2026-12-18: "plan off the main thread and then execute"): the fog banks round the places a leap lands at, and round the eye as far as a bank is seen coming (Fog.BankSeenFrom), at the time it lands at, as far back as the sea remembers (SeaWaves.Lags) and as far ahead as the calm water looks (CalmWater), with the sky's hour shift the leap lands in (#1359), are planned on worker threads while the game goes on; whoever leaps waits for Ready (or yields Until) and leaps on the frame the plans are found, so the wind, the sea and the sky that ask after the leap find them planned. Each is said once (LEAP PLANNED).
public static class LeapPlanned
{
    public const float CalmAhead = 60f;

    public sealed class Planning
    {
        public readonly double world;
        public readonly int places;
        readonly Task<int> task;
        readonly float began;

        public Planning(double world, int places, Task<int> task)
        {
            this.world = world;
            this.places = places;
            this.task = task;
            began = GameClock.RealSeconds;
        }

        public bool Ready => task.IsCompleted;

        public int Planned => task.IsCompletedSuccessfully ? task.Result : 0;

        public float Took { get; private set; } = float.NaN;

        public void Say(string what)
        {
            if (task.IsFaulted) Debug.LogWarning($"LEAP PLANNED {what}: the plans failed ({task.Exception?.GetBaseException().Message}); leaping without them");
            Took = GameClock.RealSeconds - began;
            Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "LEAP PLANNED {0} to world {1:0.0} s: {2} bank plans round {3} places found off the frame in {4:0.000} s, then leapt", what, world, Planned, places, Took));
        }
    }

    public static IReadOnlyList<double> Weathers(double world, PaceSettings pace)
    {
        var lags = SeaWaves.Lags;
        return new[]
        {
            pace.Weather(world),
            pace.Weather(System.Math.Max(0.0, world - lags[lags.Length - 1])),
            pace.Weather(world + CalmWater.Earliest + CalmWater.Samples * CalmWater.Step + CalmAhead),
        };
    }

    public static Planning Plan(int seed, double world, IReadOnlyList<Vector2> places, IReadOnlyList<Vector2> eyes, float hourShift, HoursHad had = default)
    {
        var pace = Pace.Settings;
        var weathers = Weathers(world, pace);
        var at = new List<Vector2>(places);
        var seen = new List<Vector2>(eyes);
        var task = Task.Run(() =>
        {
            int planned = Fog.PlanAll(seed, at, weathers, pace, 0f, hourShift) + Fog.PlanAll(seed, seen, weathers, pace, Fog.BankSeenFrom, hourShift);
            foreach (var place in at)
            {
                foreach (double weather in weathers)
                {
                    Fog.At(seed, place, weather, pace, hourShift);
                    Calm.Regional(seed, place, weather, pace, hourShift);
                }
                foreach (float lag in SeaWaves.Lags)
                {
                    double then = System.Math.Max(0.0, world - lag);
                    Fog.At(seed, place, pace.Weather(then), pace, had.At(then, hourShift));
                    Calm.Regional(seed, place, pace.Weather(then), pace, had.At(then, hourShift));
                }
            }
            return planned;
        });
        return new Planning(world, at.Count, task);
    }

    public static Planning Plan(double world, IReadOnlyList<Vector2> places, IReadOnlyList<Vector2> eyes, float? hourShift = null, HoursHad? had = null)
    {
        var sky = SkyInScene.Handed;
        return sky.Here ? Plan(sky.Seed, world, places, eyes, hourShift ?? sky.HourShift, had ?? sky.InScene.HoursHad) : new Planning(world, places.Count, Task.FromResult(0));
    }

    public static IEnumerator Until(Planning planning, string what)
    {
        while (!planning.Ready) yield return null;
        planning.Say(what);
    }

    public static List<Vector2> PlacesNow()
    {
        var places = new List<Vector2>();
        foreach (var b in Every<Boat>.All)
            if (b != null) places.Add(Flat(b.transform.position));
        foreach (var s in Every<Sailor>.All)
            if (s != null) places.Add(Flat(s.transform.position));
        return places;
    }

    public static Vector2 EyeNow()
    {
        var eye = Camera.main;
        return eye != null ? Flat(eye.transform.position) : Vector2.zero;
    }

    public static Vector2 Flat(Vector3 at) => new(at.x, at.z);
}
