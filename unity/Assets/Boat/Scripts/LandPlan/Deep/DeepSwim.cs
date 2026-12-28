// A body in the city under the sea (briefs 316 and 361): it goes where one looks, up with the jump, is carried by whatever street of water it is in, held off by rock and coral, turned back softly before the end of what there is, and floats head and shoulders out where there is a bell of air.
using UnityEngine;

public struct DeepWish
{
    public float ahead, side, up, yaw, pitch;
    public bool hurry;
}

public sealed class DeepSwim
{
    public const float Wide = 0.3f, Stroke = 1.2f, Hurried = 2.8f, Float = -0.35f, Eases = 2.6f, Stride = 0.12f, Lifts = 5f;

    public Vector3 at, going;
    public DeepRuns run;
    public DeepAir air;
    public bool dry;
    readonly DeepSolid solid;

    public DeepSwim(DeepSolid solid, Vector3 at)
    {
        this.solid = solid;
        this.at = at;
    }

    public static Vector3 Wished(DeepWish w)
    {
        float yaw = w.yaw * Mathf.Deg2Rad, pitch = w.pitch * Mathf.Deg2Rad, level = Mathf.Cos(pitch), pace = w.hurry ? Hurried : Stroke;
        var way = new Vector3(Mathf.Sin(yaw) * level * w.ahead + Mathf.Cos(yaw) * w.side, Mathf.Sin(pitch) * w.ahead + w.up, Mathf.Cos(yaw) * level * w.ahead - Mathf.Sin(yaw) * w.side);
        return way * (pace / Mathf.Max(1f, Mathf.Sqrt(way.x * way.x + way.y * way.y + way.z * way.z)));
    }

    public void Step(float dt, DeepWish wish)
    {
        run = solid.Runs(at);
        going += (Wished(wish) + run.flow + solid.TurnsBack(at) - going) * (1f - Mathf.Exp(-dt * Eases));
        int steps = Mathf.Max(1, Mathf.CeilToInt(Vector3.Distance(Vector3.zero, going) * dt / Stride));
        for (int s = 0; s < steps; s++)
        {
            at += going * (dt / steps);
            HeldOff();
        }
        dry = solid.AirAt(at, out air);
        float top = dry ? air.at.y + air.sits : Float;
        if (at.y <= top) return;
        at.y += (top - at.y) * Mathf.Min(1f, dt * Lifts);
        if (going.y > 0f) going.y *= 0.6f;
    }

    void HeldOff()
    {
        for (int k = 0; k < 3; k++)
        {
            float d = solid.Off(at);
            if (d >= Wide) return;
            var n = solid.Out(at);
            at += n * (Wide - d);
            float into = going.x * n.x + going.y * n.y + going.z * n.z;
            if (into < 0f) going -= n * into;
        }
    }
}
