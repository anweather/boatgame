using UnityEngine;

// When a foot falls (223, -ears): from how far a body has gone on what it stands on, how fast, which way it turns and how fast it goes down, the moment of each step and how it is made; one soft step more when it stops, the other foot brought beside the first; the hands' and feet's turn on each rung of a ladder; and how fast it came down out of the air, which the first step after knows and the water or a ladder takes away.
public sealed class StepsGait
{
    public const float RungEach = 0.3f, StopsAfter = 0.16f, StillUnder = 0.15f, StopSpeed = 0.45f, StrideUneven = 0.13f;

    public float Falls { get; set; }

    float walked, still, yaw, rose;
    bool going, known;
    int steps;

    public float Speed { get; private set; }
    public float Turning { get; private set; }
    public float Sinking { get; private set; }

    public static float Stride(float speed, int count) => Stride(speed) * (1f + StrideUneven * TouchMixer.Jig(count, 21));

    public static float Stride(float speed) => Mathf.Lerp(0.55f, DeedRecipes.RunStride, Mathf.InverseLerp(0.4f, StepsHeard.Runs, speed));

    public void Rested()
    {
        walked = still = rose = Speed = Sinking = Falls = 0f;
        going = false;
        known = false;
    }

    public bool Goes(float dt, float way, float up, float facing, out float speed)
    {
        float ease = 1f - Mathf.Exp(-dt / 0.12f);
        if (!known) yaw = facing;
        known = true;
        Speed = Mathf.Lerp(Speed, way / dt, ease);
        Turning = Mathf.Lerp(Turning, Mathf.Abs(Mathf.DeltaAngle(yaw, facing)) / dt, ease);
        Sinking = Mathf.Lerp(Sinking, Mathf.Max(0f, -up / dt), ease);
        yaw = facing;
        speed = Speed;
        walked += way;
        if (way / dt > StillUnder)
        {
            going = true;
            still = 0f;
        }
        else if (going && (still += dt) > StopsAfter)
        {
            going = false;
            bool brought = walked > 0.15f;
            walked = 0f;
            speed = StopSpeed;
            return brought;
        }
        if (walked < Stride(Speed, steps)) return false;
        walked = 0f;
        steps++;
        return true;
    }

    public bool Lands(out float drop)
    {
        drop = Falls;
        Falls = 0f;
        return drop > StepsHeard.LandsFrom;
    }

    public bool Climbs(float up)
    {
        Falls = 0f;
        rose += Mathf.Abs(up);
        if (rose < RungEach) return false;
        rose = 0f;
        return true;
    }
}
