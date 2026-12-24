using System;
using UnityEngine;

// One person's way down under a wing of sailcloth in play (brief 412), plain, over the wing's own rule (ClothWing) and its air (WingAir): what the hands and the head ask turned to a bar and a lean as the page does it (tools/walk-page/page/wing.js), the same at any frame rate; what the eyes see and believe within a cloud; the drops that run and the ribbon; and how it ends: on one's feet, along the waves, a plunge, the trees, or the nets, which hold whoever flies back into the wall over the cloud. The surface, its water and trees and what stands in the way are asked of whoever flies it.
public readonly struct WingWish
{
    public readonly Vector2 move;
    public readonly float look;
    public readonly int hands;

    public WingWish(Vector2 move, float look, int hands)
    {
        this.move = move;
        this.look = look;
        this.hands = hands;
    }
}

public enum WingComesDown { Flies, OnItsFeet, AlongTheWaves, Plunged, InTheTrees, InTheNets }

public sealed class WingFlight
{
    public const float Tick = 1f / 60f, MostTicks = 30f, BarFrom = 0.6f, BarIn = 1.6f, LooksBy = 1.2f, Wets = 0.16f, Dries = 0.02f, White = 0.4f, Believes = 0.9f, BankSeen = 0.45f, NetsOver = 1200f, Drops = 9f;

    public readonly ClothWing wing;
    public readonly WingAir air;
    public Func<float, float, float> surface;
    public Func<float, float, bool> water;
    public Func<Vector3, bool> trees;
    public Func<Vector3, Vector3, bool> rock;
    public float clear = 1f;
    public Vector2 runs;

    public float Bar { get; private set; }
    public float Lean { get; private set; }
    public float Within { get; private set; }
    public float Wet { get; private set; }
    public float Rolled { get; private set; }
    public float Aloft { get; private set; }
    public WingComesDown Ended { get; private set; }

    float over, headingWas, bankWas;
    Vector3 was;

    public WingFlight(Vector3 feet, float heading, float pace, WingAir air)
    {
        this.air = air;
        wing = new ClothWing(feet + Vector3.up * ClothWing.Head, heading) { stage = WingStage.Aloft, foot = pace };
        var blows = air.Blows(wing.at);
        (was, headingWas, bankWas) = (wing.at, heading, 0f);
        wing.fast = Mathf.Max(0f, pace - blows.x * Mathf.Sin(heading) - blows.y * Mathf.Cos(heading));
    }

    public bool Flies => Ended == WingComesDown.Flies;
    float On => Flies ? over / Tick : 0f;
    public Vector3 At => wing.at + (wing.at - was) * On;
    public float Heading => wing.heading + Turned(headingWas, wing.heading) * On;
    public float Bank => wing.bank + (wing.bank - bankWas) * On;
    public Vector3 Feet => At - Vector3.up * ClothWing.Head;
    public float Sees => clear * (1f - ClothWing.Smooth(0f, 1f, Within * 1.6f));
    public float Nose => wing.climb + (wing.steep - 7f) * Mathf.Deg2Rad;
    public float DropsRun => Mathf.Clamp(wing.DropsRun * Drops, -0.9f, 0.9f);
    public float OverTheSea => wing.at.y - air.sea;

    public static float Turned(float from, float to) => Mathf.DeltaAngle(from * Mathf.Rad2Deg, to * Mathf.Rad2Deg) * Mathf.Deg2Rad;

    public float Goes(float dt, WingWish wish)
    {
        float faced = Heading;
        Reads(dt, wish.move);
        for (over = Mathf.Min(over + dt, MostTicks * Tick); over >= Tick && Flies; over -= Tick)
        {
            (was, headingWas, bankWas) = (wing.at, wing.heading, wing.bank);
            One(wish);
        }
        return Turned(faced, Heading);
    }

    void Reads(float dt, Vector2 move)
    {
        float y = Mathf.Clamp(move.y, -1f, 1f), rate = y < Bar ? Bar > 0.02f ? 2.2f : y != 0f ? 0.5f : 1.8f : Bar < -0.02f ? 1.8f : y != 0f ? 0.8f : 1.6f;
        Bar = Mathf.MoveTowards(Bar, y, rate * dt);
        Lean += (Mathf.Clamp(move.x, -1f, 1f) - Lean) * (1f - Mathf.Exp(-dt * 4.5f));
    }

    void One(WingWish wish)
    {
        var at = wing.at;
        var blows = air.At(at);
        float under = surface(at.x, at.z), begun = ClothWing.Smooth(BarFrom, BarFrom + BarIn, Aloft += Tick);
        if (wing.stage == WingStage.Aloft)
            wing.Flies(Tick, Bar > 0f ? Bar * begun : Bar, Lean, Mathf.Clamp(Turned(wing.heading, wish.look) / LooksBy, -1f, 1f), wish.hands, blows, air.Tilts(at), Sees, at.y - ClothWing.Head - under, OverTheSea);
        Within = air.Within(wing.at);
        Wet = Mathf.Clamp01(Wet + Tick * (Within > White ? Wets : -Dries));
        Rolled += (ClothWing.Smooth(0f, 1f, Within * 1.4f) - Rolled) * (1f - Mathf.Exp(-Tick * Believes));
        runs += new Vector2(DropsRun, 0.05f) * Tick;
        if (rock != null && rock(at, wing.at))
        {
            wing.at = at;
            Ends(at.y - air.sea > NetsOver ? WingComesDown.InTheNets : WingComesDown.InTheTrees);
            return;
        }
        under = surface(wing.at.x, wing.at.z);
        bool wet = water(wing.at.x, wing.at.z);
        wing.Meets(Tick, under, wet, !wet && trees != null && trees(wing.at), blows);
        if (wing.stage == WingStage.Down) Ends(wing.end switch { WingEnd.Stood => WingComesDown.OnItsFeet, WingEnd.RanTheWaves => WingComesDown.AlongTheWaves, WingEnd.Plunged => WingComesDown.Plunged, _ => WingComesDown.InTheTrees });
    }

    void Ends(WingComesDown how)
    {
        wing.stage = WingStage.Down;
        Ended = how;
    }

    public (Vector3 right, Vector3 up, Vector3 ahead) Frame => FrameOf(Heading - wing.slip, Bank, Nose);

    public static (Vector3 right, Vector3 up, Vector3 ahead) FrameOf(float heading, float bank, float nose)
    {
        float s = Mathf.Sin(heading), c = Mathf.Cos(heading), k = Mathf.Cos(bank), n = Mathf.Sin(bank);
        Vector3 f = new(s * Mathf.Cos(nose), Mathf.Sin(nose), c * Mathf.Cos(nose)), r = new(c, 0f, -s), u = Vector3.Cross(f, r);
        return (r * k - u * n, u * k + r * n, f);
    }

    public Vector4 Told => new(Bank, Nose, Heading - wing.slip, Bar);

    public static Vector3 InFrame(Vector3 right, Vector3 up, Vector3 ahead, Vector3 own) => right * own.x + up * own.y + ahead * own.z;

    public (Vector3 look, Vector3 up) Eyes(float yaw, float pitch)
    {
        float nod = pitch + Mathf.Clamp(wing.climb + 0.21f, -0.5f, 0.4f) * 0.6f, tilts = Bank * (BankSeen + (1f - BankSeen) * Rolled) * Mathf.Cos(Turned(Heading, yaw));
        Vector3 look = new(Mathf.Sin(yaw) * Mathf.Cos(nod), Mathf.Sin(nod), Mathf.Cos(yaw) * Mathf.Cos(nod)), side = new(Mathf.Cos(yaw), 0f, -Mathf.Sin(yaw));
        return (look, Vector3.Cross(look, side) * Mathf.Cos(tilts) + side * Mathf.Sin(tilts));
    }
}
