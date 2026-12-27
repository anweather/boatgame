using System.Collections;
using System.Globalization;
using UnityEngine;

// The crew's raft led along a way instead of sailed (HomeTried), so that a trip is the same to the metre each time it is made: its place is the world's clock's alone, whatever the wind, the waves or a frame that stood still did to it. A scripted player's lines for such a trip: under <weather> holds it (WeathersNamed; own: the world's again), raft <x> <z> <yaw> puts the player aboard there and sits them down, led <x> <z> <metres a second> leads the raft there.
public sealed class RaftLed
{
    const float Turns = 0.6f, BegunWithin = 60f;

    readonly Boat boat;

    public RaftLed(Boat boat) => this.boat = boat;

    static float N(string s) => float.Parse(s, CultureInfo.InvariantCulture);

    public static IEnumerator Deed(string line, string[] w, System.Action<string> say)
    {
        switch (w[0])
        {
            case "under":
                return Under(w[1], say);
            case "raft":
                return OnTheRaft(new Vector3(N(w[1]), 0f, N(w[2])), N(w[3]), line, say);
            case "led":
                return Led(new Vector2(N(w[1]), N(w[2])), N(w[3]), line, say);
            default:
                return null;
        }
    }

    static IEnumerator Under(string weather, System.Action<string> say)
    {
        if (weather == "own") BenchScene.ItsOwnWeather();
        else BenchScene.Weather(WeathersNamed.All[weather]);
        yield return GameClock.WaitReal(1f);
        say("under " + weather + ": " + WeatherDrawn.Said(SkyInScene.Handed.InScene, SeaInScene.Handed.InScene, Camera.main.transform.position));
    }

    static IEnumerator OnTheRaft(Vector3 at, float yaw, string line, System.Action<string> say)
    {
        double until = GameClock.RealSeconds + BegunWithin;
        while (!Castaway.Instance.CanSkip && GameClock.RealSeconds < until) yield return null;
        if (!Castaway.Instance.CanSkip)
        {
            say("NOT aboard, the game is not begun: " + line);
            yield break;
        }
        CitiesInWorld.Jump(Castaway.Instance, null, at, Quaternion.Euler(0f, yaw, 0f), true);
        yield return GameClock.WaitReal(3f);
        yield return PassageCrew.Sit();
        say(CitiesInWorld.Aboard(LandCrew.Mine) != null ? line : "NOT aboard: " + line);
    }

    static IEnumerator Led(Vector2 to, float speed, string line, System.Action<string> say)
    {
        if (CitiesInWorld.Aboard(LandCrew.Mine) is not { } boat)
        {
            say("NOT aboard: " + line);
            yield break;
        }
        yield return new RaftLed(boat).To(to, speed);
        say(string.Format(CultureInfo.InvariantCulture, "{0} at hour {1:0.0}", line, SkyInScene.Handed.Hour));
    }

    static Vector2 Flat(Vector3 v) => new(v.x, v.z);

    public static Vector2 At(Vector2 from, Vector2 to, float speed, double seconds)
    {
        var way = to - from;
        float whole = way.magnitude;
        return whole < 1e-3f ? to : from + way * Mathf.Clamp01((float)(seconds * speed) / whole);
    }

    public IEnumerator To(Vector2 to, float speed)
    {
        var from = Flat(boat.transform.position);
        double began = GameClock.World;
        var steps = new WaitForFixedUpdate();
        while (true)
        {
            var at = At(from, to, speed, GameClock.World - began);
            Hold(at, to - from);
            if (at == to && (Flat(boat.transform.position) - to).sqrMagnitude < 1f) yield break;
            yield return steps;
        }
    }

    void Hold(Vector2 at, Vector2 way)
    {
        var body = boat.Body;
        var off = (at - Flat(body.position)) / GameClock.PhysicsStep;
        body.linearVelocity = new Vector3(off.x, body.linearVelocity.y, off.y);
        float turn = Vector3.SignedAngle(boat.transform.forward, new Vector3(way.x, 0f, way.y), Vector3.up) * Mathf.Deg2Rad;
        body.angularVelocity = new Vector3(body.angularVelocity.x, turn * Turns, body.angularVelocity.z);
    }
}
