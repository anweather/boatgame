using UnityEngine;

// A kite on its string from a hand, a post or a reel that lies on a quay (D67, tomorrow's kite): it stands in an air it is handed, turns and climbs to it by and by, sways as the gusts are, and with too little wind comes down and hangs beside its reel. Where the air comes from is not its affair: the blue one is handed tomorrow's (TomorrowsKite.Tomorrow).
public sealed class KiteFlown
{
    public const float Long = 9f, Hangs = 0.55f, TurnsBy = 32f, ClimbsBy = 14f, Sways = 7f, Wet = 0.02f;

    public float bearing, rise = TomorrowsKite.HangsAt;
    float clock;
    bool begun;

    public bool Flying => rise > 0f;

    public float Out => Mathf.Lerp(Hangs, Long, Mathf.SmoothStep(0f, 1f, rise / 22f));

    public void Step(TomorrowsKite.Air air, bool drowned, float dt)
    {
        float toward = Mathf.Atan2(air.toward.x, air.toward.y) * Mathf.Rad2Deg, up = drowned ? TomorrowsKite.HangsAt : TomorrowsKite.Rise(air.speed);
        clock += dt * (0.6f + 0.05f * air.speed);
        if (!begun)
        {
            begun = true;
            (bearing, rise) = (toward, up);
            return;
        }
        bearing += Mathf.Clamp(Mathf.DeltaAngle(bearing, toward), -TurnsBy * dt, TurnsBy * dt);
        rise = Mathf.MoveTowards(rise, up, ClimbsBy * dt);
    }

    public Vector3 Way(float gusts)
    {
        float sway = Sways * (0.35f + gusts) * (Mathf.Sin(clock * 1.7f) * 0.7f + Mathf.Sin(clock * 0.61f + 1.3f)), dips = 0.4f * Sways * (0.35f + gusts) * Mathf.Sin(clock * 1.13f + 0.4f);
        float a = (bearing + (Flying ? sway : 0f)) * Mathf.Deg2Rad, e = Mathf.Clamp(rise + (Flying ? dips : 0f), -90f, 86f) * Mathf.Deg2Rad;
        return new Vector3(Mathf.Sin(a) * Mathf.Cos(e), Mathf.Sin(e), Mathf.Cos(a) * Mathf.Cos(e));
    }

    public Vector3 At(Vector3 from, float gusts) => from + Way(gusts) * Out;

    public Quaternion Turn(float gusts)
    {
        var way = Way(gusts);
        var flat = new Vector3(way.x, 0f, way.z);
        return Quaternion.LookRotation(flat.sqrMagnitude > 1e-6f ? flat : Vector3.forward, Vector3.up) * Quaternion.Euler(Flying ? rise - 34f : 0f, 0f, 0f);
    }
}
