using System.Collections;
using System.Globalization;
using UnityEngine;

// How one comes to a place of the list (TownInWorld): the evening and the sky held as one arrives, the quay one is stood on and the raft moored there, and the wait till all of it stands.
public sealed partial class TownInWorld
{
    static void SkyWakes(Sky sky)
    {
        if (mountain != null) sky.Raise(mountain.Result);
        if (StartsHere) HoldTheEvening(sky);
    }

    static (float km, float bearing, float size)? StormAsked()
    {
        var said = After(StormFlag)?.Split('@', ':') ?? new string[0];
        float Of(int k) => float.Parse(said[k], CultureInfo.InvariantCulture);
        return said.Length == 3 ? (Of(0), Of(1), Of(2)) : null;
    }

    static TalkSign? SignHeld() => !StartsHere ? null : StormAsked() != null ? TalkSign.Storm : TalkSign.Fair;

    static void HoldTheEvening(Sky sky)
    {
        int seed = sky.seed;
        var weather = overTheCloud ? CloudUnderOne : FairEvening;
        if (StormAsked() is { } storm)
        {
            float b = storm.bearing * Mathf.Deg2Rad;
            var from = middle + new Vector2(Mathf.Sin(b), Mathf.Cos(b)) * (storm.km * 1000f);
            sky.held = (at, into) =>
            {
                WeatherCells.Hold(seed, at, weather, into);
                Storms.Hold(seed, from, storm.size, into);
            };
            sky.driveSea = false;
            return;
        }
        sky.force = weather;
        sky.held = (at, into) => WeatherCells.Hold(seed, at, weather, into);
        sky.driveSea = false;
    }

    IEnumerator Start()
    {
        if (!StartsHere) yield break;
        Arriving = true;
        float hour = Pace.Settings.startHour;
        while (LandCrew.Mine == null || !SeaInScene.Handed.Here) yield return null;
        SeaInScene.Handed.InScene.weather = QuietSea;
        yield return Standing();
        StartPlace.Eye = null;
        if (lift != null && !RopeInPlay.BeginsThere && TownUpon.Stand(Corner) == null) lift.Take(LandCrew.Mine);
        Moor();
        if (theSky.Here) theSky.ShiftHour(Mathf.Repeat(hour - theSky.Hour + 12f, 24f) - 12f);
    }

    public IEnumerator ToTheQuay()
    {
        var cast = Castaway.Instance;
        if (cast != null && cast.Begun && !cast.ReadyToJump()) yield break;
        yield return Standing();
        Moor();
    }

    void Moor()
    {
        foreach (var b in LandFaces.BoatsHere)
        {
            if (!b.IsTheRaft || b.remote || b.Stowed || !(b is Boat raft) || Castaway.Instance == null) continue;
            if (post == null)
            {
                var go = new GameObject("The quay's post");
                go.SetActive(false);
                go.transform.SetParent(transform, false);
                go.transform.localPosition = start.post;
                post = go.AddComponent<Bollard>();
                post.numbered = Bollard.FirstNumbered;
                post.above = CitiesInWorld.PostHead;
                go.SetActive(true);
            }
            Castaway.Instance.Place(b, Corner + start.berth, Quaternion.Euler(0f, start.berthYaw, 0f));
            b.LayOnSeaAgain();
            raft.Afloat.MakeFast(post, RopeLong);
            return;
        }
    }

    IEnumerator Standing()
    {
        Arriving = true;
        var (stand, yaw) = StartsHere && TownUpon.Stand(Corner) is { } upon ? upon : (Corner + start.stand, start.yaw);
        var s = LandCrew.Mine;
        float from = GameClock.RealFrameTime, stood = 0f, settling = 0f;
        while (GameClock.RealFrameTime - from < WaitsFor && stood < StandsFor)
        {
            s.Strand(stand, yaw);
            bool there = Laid && TownUpon.Laid && Islands.Instance.Ready && Physics.Raycast(stand + Vector3.up, Vector3.down, 1.5f);
            if (there) settling += GameClock.FrameTookSeconds;
            stood = there && (GameClock.FrameTookSeconds < Smooth || settling > SettlesFor) ? stood + GameClock.FrameTookSeconds : 0f;
            yield return null;
        }
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "TOWN on the quay {0:0.0} s after it was asked, {1:0.0} s from the game's start", GameClock.RealFrameTime - from, GameClock.RealSeconds));
        Arriving = false;
    }

    bool Raised()
    {
        if (Islands.Instance == null) return false;
        foreach (var b in Islands.Instance.Raised)
            if (b.plan.made == isle) return b.root != null && b.raising == null && b.solid;
        return false;
    }
}
