using System;
using UnityEngine;

// How a body goes on foot in a town, as plain rules over a body that can be moved and says what it met (Sailor's is Unity's character controller, SailorTown): on the ground it strides level first and lifts its feet only as high as it must, so a low ceiling over a stair does not stop it, then sinks onto what is under it, a stair's next step or a doorstep, or finds nothing there and falls; in the air it falls, stops at a ceiling, lands on what holds it, and, wedged with nothing under it, stands; and the eyes follow the steps smoothly.
public sealed class TownStride
{
    public delegate Vector3 TownMover(Vector3 from, Vector3 by, float stepUp, out bool below, out bool above);

    public const float Round = 0.18f, Tall = 1.68f, Skin = 0.02f, StepUp = 0.36f, Slope = 55f, Down = 0.38f, Look = 1.2f, Eases = 0.09f, LiftMost = 0.5f, WedgedFor = 0.3f, Flat = 0.03f, HalfUp = 0.23f;
    public const float HaulReach = 0.55f, HaulLeast = 0.15f;
    readonly TownMover moves;
    readonly float[] lifts = { Flat, HalfUp, StepUp };
    float still, hauled;

    public Vector3 At { get; private set; }
    public float Rise { get; private set; }
    public bool InAir { get; private set; }
    public float Lift { get; private set; }

    public BodyNumbers numbers;

    public TownStride(TownMover moves, BodyNumbers numbers = null)
    {
        this.moves = moves;
        this.numbers = numbers ?? new BodyNumbers();
    }

    public void Steps(Vector3 from, Vector3 step, float rise, bool inAir, bool leaps, float jump, float dt)
    {
        Rise = rise;
        InAir = inAir;
        At = from;
        if (inAir || leaps)
        {
            if (leaps) Rise = jump;
            Flies(from, step, dt);
        }
        else Walks(from, step);
        Lift = (inAir || leaps || InAir ? Lift : Mathf.Clamp(Lift + from.y - At.y, -LiftMost, LiftMost)) * Mathf.Exp(-dt / Mathf.Max(numbers.stepsEaseIn, 1e-3f));
    }

    public void Settled() => Lift = still = hauled = 0f;

    void Walks(Vector3 from, Vector3 step)
    {
        var walked = Strode(from, step);
        var sunk = moves(walked, Vector3.down * numbers.stepDown, Flat, out bool below, out _);
        At = below ? sunk : walked;
        InAir = !below;
        Rise = 0f;
    }

    void Flies(Vector3 from, Vector3 step, float dt)
    {
        Rise = SailorSums.FallenBy(Rise, dt, numbers.fallsBy, numbers.fallsAtMost);
        At = moves(from, step + Vector3.up * (Rise * dt), Rise > 0f ? Flat : numbers.stepUp, out bool below, out bool above);
        if (Rise > 0f && above) Rise = 0f;
        still = Rise <= 0f && (At - from).sqrMagnitude < 1e-6f ? still + dt : 0f;
        InAir = Rise > 0f || !below && still < WedgedFor;
        if (!InAir) Rise = still = 0f;
    }

    public Vector3 Strode(Vector3 from, Vector3 step)
    {
        var best = from;
        float most = -1f, wanted = SailorDeeds.Flat(step).magnitude;
        lifts[2] = numbers.stepUp;
        foreach (float up in lifts)
        {
            var to = moves(from, step, up, out _, out _);
            float gone = SailorDeeds.Flat(to - from).magnitude;
            if (gone > most + 1e-4f) (best, most) = (to, gone);
            if (gone >= wanted * numbers.slidesByStepsAt) break;
        }
        return best;
    }

    public static bool OntoIt(BodyNumbers n, float top, float water) => top > water + HaulLeast && top <= water + n.haulsOutHigh;

    public static bool OutOfIt(BodyNumbers n, float top, float water, float feet, bool swims) => swims ? OntoIt(n, top, water) : top > feet + n.stepsOver && top <= water + n.haulsOutHigh;

    public static bool OntoLedge(BodyNumbers n, float top, float feet, float leaptFrom) => top > feet + n.stepUp && top <= leaptFrom + n.hoistsUp;

    public bool Hauls(bool can, float dt)
    {
        hauled = can ? hauled + dt : 0f;
        if (hauled < numbers.haulsOutAfter) return false;
        Settled();
        return true;
    }
}
