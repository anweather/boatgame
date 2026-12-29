using System;
using System.Collections;
using System.Globalization;
using UnityEngine;

// How one is brought to a far town's quay, by its start flag or the Debug page's row: held where one is to stand until the ground there is laid and the frames are smooth, the raft made fast at the quay's own post, in a fair evening held over a quiet sea at the hour asked for.
public static class QuayStart
{
    public const float WaitsFor = 180f, StandsFor = 0.6f, Smooth = 0.06f, SettlesFor = 12f, RopeLong = 2.6f;
    const string Post = "The quay's post";

    public static readonly WeatherCells.Local FairEvening = new() { humidity = 0.46f, tops = 0.2f, high = 0.3f, mid = 0.12f, cirrus = 0.55f };
    public static readonly SeaWeather QuietSea = new() { windStrength = 1.4f, gusts = 0.12f, windToward = new Vector2(0.86f, -0.51f), swellHeight = 0.22f, swellLength = 70f, swellToward = new Vector2(0.6f, 0.8f) };

    public static void Hold(Sky sky, WeatherCells.Local weather)
    {
        int seed = sky.seed;
        sky.force = weather;
        sky.held = (at, into) => WeatherCells.Hold(seed, at, weather, into);
        sky.driveSea = false;
    }

    public static float HoursTo(float hour, float now) => Mathf.Repeat(hour - now + 12f, 24f) - 12f;

    public static bool MayGo => Crews.Here != null && (Castaway.Instance == null || !Castaway.Instance.Begun || Castaway.Instance.CanSkip);

    public static bool Goes => Castaway.Instance is not { Begun: true } cast || cast.ReadyToJump();

    public static IEnumerator Stand(Vector3 at, float yaw, Func<bool> laid, string town)
    {
        var s = Crews.Here;
        float from = GameClock.RealFrameTime, stood = 0f, settling = 0f;
        while (GameClock.RealFrameTime - from < WaitsFor && stood < StandsFor)
        {
            s.Strand(at, yaw);
            bool there = laid() && GroundHere.Now.Ready && Physics.Raycast(at + Vector3.up, Vector3.down, 1.5f);
            if (there) settling += GameClock.FrameTookSeconds;
            stood = there && (GameClock.FrameTookSeconds < Smooth || settling > SettlesFor) ? stood + GameClock.FrameTookSeconds : 0f;
            yield return null;
        }
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "{0} on the quay {1:0.0} s after it was asked, {2:0.0} s from the game's start", town, GameClock.RealFrameTime - from, GameClock.RealSeconds));
    }

    public static void Moor(Transform town, Vector3 post, Vector3 berth, float yaw)
    {
        foreach (var b in LandFaces.BoatsHere)
        {
            if (!b.IsTheRaft || b.remote || b.Stowed || b is not Boat raft || Castaway.Instance == null) continue;
            var stands = PostOf(town, post);
            Castaway.Instance.Place(b, town.position + berth, Quaternion.Euler(0f, yaw, 0f));
            b.LayOnSeaAgain();
            raft.Afloat.MakeFast(stands, RopeLong);
            return;
        }
    }

    static Bollard PostOf(Transform town, Vector3 at)
    {
        if (town.Find(Post) is { } stands) return stands.GetComponent<Bollard>();
        var go = new GameObject(Post);
        go.SetActive(false);
        go.transform.SetParent(town, false);
        go.transform.localPosition = at;
        var post = go.AddComponent<Bollard>();
        post.numbered = Bollard.FirstNumbered;
        post.above = CitiesInWorld.PostHead;
        go.SetActive(true);
        return post;
    }
}
