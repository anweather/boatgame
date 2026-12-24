using UnityEngine;

// What the city under the sea hands to the ears (-the-deep with -town-sound): its own list, one's ears in its water and in its bells (DeepEars), the current as a draught, how near the end one's breath is, whether the bell on its rope goes up or down, and that in there no wind, no waves and no rain are heard but as the water brings them. Beside it the third note sings by itself (ThirdPlayed).
public static class DeepHeard
{
    public const string List = "the-deep";
    public const float Round = 320f, RidesAt = 0.35f, Often = 0.05f;

    public static TownHeard Of(DeepSwum body, Vector3 corner)
    {
        if (!NewSounds.Town) return null;
        var ears = new DeepEars();
        var ear = Vector3.zero;
        float low = body.ride.at.y, rides = 0f, looked = GameClock.Time;
        return TownHeard.Here = new TownHeard
        {
            town = List, corner = corner, within = Round,
            listens = at =>
            {
                ear = at;
                float dt = GameClock.Time - looked;
                if (dt < Often) return;
                rides = Mathf.Lerp(rides, Mathf.Clamp01(Mathf.Abs(body.ride.at.y - low) / dt / RidesAt), 0.3f);
                (low, looked) = (body.ride.at.y, GameClock.Time);
            },
            comes = at => ears.Comes(ear, Camera.main.transform.forward, new Vector3((float)at[0], (float)at[1], (float)at[2])),
            close = _ => ears.Dry ? 1f : 0f,
            draught = _ => Vector3.forward * (body.Runs / DeepCurrents.Pace),
            stirred = () => ears.Dry ? 0f : body.breath.Last,
            lit = () => rides,
            gone = () => ears.Since,
            ears = () =>
            {
                var cam = Camera.main;
                bool here = cam != null && body.Holds(cam.transform.position);
                if (!here) return null;
                ears.Step(body.Dry, body.Air.at.y, GameClock.Time);
                return ears.Dulled();
            },
            outside = at => body.Holds(at) ? new TownHeard.Reaching(0f, 0f, 0f) : null,
        };
    }
}
