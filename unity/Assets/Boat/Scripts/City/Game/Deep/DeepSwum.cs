using System;
using UnityEngine;

// One's own body in the city under the sea for the game (ISwumPlace, brief 361): DeepSwim's strokes, DeepBreath's air and signs, and the hand that comes when it ends (DeepRescue), in the sea's own metres. Nobody drowns.
public sealed class DeepSwum : ISwumPlace
{
    public readonly DeepSolid solid;
    public readonly DeepBreath breath = new();
    public readonly DeepRide ride = new();
    readonly DeepTurned lies;
    readonly DeepAir[] all;
    DeepSwim body;

    public DeepSwum(DeepSolid solid, Vector3 corner)
    {
        this.solid = solid;
        lies = new DeepTurned(corner);
        all = new DeepAir[solid.bells.Length + 1];
        for (int i = 0; i < solid.bells.Length; i++) all[i] = solid.bells[i];
        solid.bells = all;
        solid.hanging = true;
        Hangs();
    }

    public DeepRescue Rescue { get; private set; }
    public DeepAir Air => body?.air ?? default;
    public bool Dry => body != null && body.dry;
    public Action<Vector3, int, float> Puffs;
    public Action AsksForAPull;
    public bool hums;
    bool stepped;

    const float Beside = 6f, Moved = 1.5f, TopLeast = -0.05f, AtTheTop = 0.2f, MouthAhead = 0.25f, MouthUnder = 0.12f;

    public bool Holds(Vector3 eye)
    {
        var p = lies.Own(eye);
        return p.x > DeepRock.Lo.x - Beside && p.x < DeepRock.Hi.x + Beside && p.z > DeepRock.Lo.z - Beside && p.z < DeepRock.Hi.z + 2f * Beside && p.y < TopLeast && p.y > DeepRock.Lo.y;
    }

    public float Runs => body != null ? body.run.flow.magnitude : 0f;

    bool ISwumPlace.Dry(Vector3 at) => solid.AirAt(lies.Own(at), out _);

    public bool InTheRide => body != null && body.dry && body.air.sits == DeepRide.Sits;

    void Hangs()
    {
        solid.hangs = ride.at;
        all[all.Length - 1] = ride.Air;
    }

    void Rides(float up, float dt)
    {
        bool rides = InTheRide && Rescue == null;
        if (rides && ride.Asks(up, body.at.y > body.air.at.y + body.air.sits - AtTheTop, dt)) (AsksForAPull ?? ride.Pull)();
        var goes = ride.Step(dt);
        if (rides) body.at += goes;
        stepped = true;
        Hangs();
    }

    public void WithNobodyIn(float dt)
    {
        if (!stepped)
        {
            ride.Step(dt);
            Hangs();
        }
        stepped = false;
    }

    public Vector3? WhereItHangs(Vector3 eye)
    {
        var air = ride.Air;
        Vector3 at = lies.Own(eye), from = at - air.at;
        if (new Vector2(from.x, from.z).magnitude > air.wide || from.y < 0f || from.y > air.high) return null;
        var hangs = new DeepRide();
        return lies.World(at + hangs.at - ride.at);
    }

    public Swum Goes(Vector3 eye, SwumWish wish, float dt)
    {
        var p = lies.Own(eye);
        float yaw = DeepTurned.Look(wish.yaw);
        if (body == null || Vector3.Distance(body.at, p) > Moved) body = new DeepSwim(solid, p);
        body.at = p;
        Rides(wish.up, dt);
        if (Rescue != null) Led(dt);
        else body.Step(dt, new DeepWish { ahead = wish.ahead, side = wish.side, up = wish.up, yaw = yaw, pitch = wish.pitch, hurry = wish.hurry });
        bool air = body.dry || Rescue == null && body.at.y > -0.55f;
        float stroke = Mathf.Abs(wish.ahead) + Mathf.Abs(wish.side) + Mathf.Abs(wish.up) + (hums ? 1f : 0f);
        if (breath.Step(dt, air, stroke, wish.hurry))
        {
            float a = yaw * Mathf.Deg2Rad;
            Puffs?.Invoke(lies.World(body.at + new Vector3(Mathf.Sin(a) * MouthAhead, -MouthUnder, Mathf.Cos(a) * MouthAhead)), breath.Many, breath.BubbleWide);
        }
        breath.helped = Rescue != null && Rescue.Holds;
        if (breath.Gone && Rescue == null) Rescue = new DeepRescue(solid, body.at, yaw);
        return new Swum { eye = lies.World(body.at), breath = breath.left, under = body.dry ? 0f : Mathf.Max(0f, -body.at.y), dry = body.dry, led = Rescue != null, looks = Rescue != null ? DeepTurned.Way(Rescue.way) : Vector3.zero };
    }

    void Led(float dt)
    {
        Rescue.Step(dt);
        body.at = Rescue.eye;
        body.going = Vector3.zero;
        if (!Rescue.Done) return;
        Rescue = null;
        breath.left = DeepBreath.AfterTheHand;
        body.Step(0f, default);
    }
}
