// The edge of a plank walk for a player on foot (703), as 700's own body had it (PlankBody): one who only strays is held at the edge, one who walks straight at it for half a second goes over; with a hand on the chain nobody goes over at all. The wind presses outward as far as the edge and no farther, slows everybody, and in a storm nobody goes a step without the chain.
using UnityEngine;

public sealed class PlankEdge
{
    public const float Stands = 0.6f, Beside = 0.35f, Keeps = 0.1f, Straight = 0.6f;

    float dares;

    public bool Over { get; private set; }

    public static bool On(PlankWalk walk, Vector3 at, out float along, out float off)
    {
        var near = walk.line.Near(at);
        (along, off) = (near.x, near.y);
        return along >= 0f && along <= walk.length && off > walk.Inner(along) - walk.hollow.deep - 1f && off < walk.Outer(along) + Beside && Mathf.Abs(at.y - walk.Tread(along)) < Stands;
    }

    public Vector3 Step(PlankWalk walk, Vector3 at, Vector3 step, Vector3 wish, float gust, float wet, bool holds, float dt)
    {
        if (!On(walk, at, out float along, out float off))
        {
            Over = false;
            dares = 0f;
            return step;
        }
        var out_ = walk.line.Out(along);
        float pressed = off > walk.Inner(along) ? PlankWind.PressesOut(gust, holds) * dt : 0f, edge = walk.Outer(along) - Keeps;
        step = step * PlankWind.Pace(gust, wet, holds) + out_ * pressed;
        float outward = Vector3.Dot(step, out_), room = Mathf.Max(0f, edge - off);
        if (outward <= room)
        {
            dares = Mathf.Max(0f, dares - dt);
            return step;
        }
        bool means = !holds && wish.sqrMagnitude > 0.01f && Vector3.Dot(wish.normalized, out_) > Straight;
        dares = means ? dares + dt : Mathf.Max(0f, dares - dt);
        if (dares > PlankBody.Dares)
        {
            Over = true;
            return out_ * (PlankBody.StepsOut * dt + 0.02f) + (step - out_ * outward);
        }
        return step + out_ * (Mathf.Min(room, outward) - outward);
    }
}
