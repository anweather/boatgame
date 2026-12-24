using System;
using UnityEngine;

// One's own body in the city under the sea for the game (ISwumPlace, brief 361): DeepSwim's strokes, DeepBreath's air and signs, and the hand that comes when it ends (DeepRescue), in the sea's own metres. Nobody drowns.
public sealed class DeepSwum : ISwumPlace
{
    public readonly DeepSolid solid;
    public readonly DeepBreath breath = new();
    readonly DeepTurned lies;
    DeepSwim body;

    public DeepSwum(DeepSolid solid, Vector3 corner)
    {
        this.solid = solid;
        lies = new DeepTurned(corner);
    }

    public DeepRescue Rescue { get; private set; }
    public DeepAir Air => body?.air ?? default;
    public bool Dry => body != null && body.dry;
    public Action<Vector3, int, float> Puffs;

    const float Beside = 6f, Moved = 1.5f, TopLeast = -0.05f, MouthAhead = 0.25f, MouthUnder = 0.12f;

    public bool Holds(Vector3 eye)
    {
        var p = lies.Own(eye);
        return p.x > DeepRock.Lo.x - Beside && p.x < DeepRock.Hi.x + Beside && p.z > DeepRock.Lo.z - Beside && p.z < DeepRock.Hi.z + 2f * Beside && p.y < TopLeast && p.y > DeepRock.Lo.y;
    }

    public Swum Goes(Vector3 eye, SwumWish wish, float dt)
    {
        var p = lies.Own(eye);
        float yaw = DeepTurned.Look(wish.yaw);
        if (body == null || Vector3.Distance(body.at, p) > Moved) body = new DeepSwim(solid, p);
        body.at = p;
        if (Rescue != null) Led(dt);
        else body.Step(dt, new DeepWish { ahead = wish.ahead, side = wish.side, up = wish.up, yaw = yaw, pitch = wish.pitch, hurry = wish.hurry });
        bool air = body.dry || Rescue == null && body.at.y > -0.55f;
        float stroke = Mathf.Abs(wish.ahead) + Mathf.Abs(wish.side) + Mathf.Abs(wish.up);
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
