using System.Collections.Generic;
using UnityEngine;

// Hands in the sand (B216, GLOSSARY: down at the sand): what one player's two hands do to the soft sand while they kneel at it. Each hand is where it is on the sand and open or closed. Open and moved, its edge pushes the sand ahead of it: as much as it scrapes from behind it heaps in front. Closing takes a handful (a fixed amount, D2) from under it, leaving a hollow; held closed it carries it; opened, it pours it out over a moment where it is, so opened while moving it trickles out in a line. Both hands closed together carry two. Closed and opened again at once, quicker than a tap, it pats the sand firm: the handful goes straight back, pressed flat into a wider, lower spread. Every touch takes and gives the same volume of sand on the soft sand's own texels, so sand is moved and never made or lost. Pure arithmetic, built and tested in the core; Sailor and NetSailor step it, SandPatch presses what it gives.
public sealed class SandHands
{
    public const float Handful = 0.0005f, TakeRadius = 0.09f, PourSeconds = 0.4f, TapSeconds = 0.25f, PatSpread = 2.2f;
    public const float PushRadius = 0.07f, PushAhead = 0.1f, PushDeep = 0.012f, PushLeast = 0.01f;

    public readonly float[] carried = new float[2];
    readonly float[] pouring = new float[2], closedFor = new float[2];
    readonly bool[] closed = new bool[2];
    readonly Vector2[] was = new Vector2[2];
    bool placed;

    public bool Closed(int i) => closed[i];

    public float Carried => carried[0] + carried[1];

    public void Reset()
    {
        placed = false;
        for (int i = 0; i < 2; i++) closed[i] = false;
    }

    public void Step(Vector2[] at, bool[] shut, float seconds, Vector2 corner, List<SandPatchPlan.Stamp> into)
    {
        for (int i = 0; i < 2; i++)
        {
            if (!placed) was[i] = at[i];
            var moved = at[i] - was[i];
            if (shut[i] && !closed[i])
            {
                carried[i] += Handful;
                pouring[i] = 0f;
                closedFor[i] = 0f;
                into.Add(Take(at[i], TakeRadius, Handful, corner));
            }
            else if (!shut[i] && closed[i])
            {
                if (closedFor[i] < TapSeconds && carried[i] > 0f)
                {
                    into.Add(Give(at[i], TakeRadius * PatSpread, carried[i], corner));
                    carried[i] = 0f;
                }
                else pouring[i] = carried[i];
            }
            if (shut[i]) closedFor[i] += seconds;
            closed[i] = shut[i];
            if (!shut[i] && carried[i] > 0f)
            {
                float out_ = pouring[i] > 0f ? Mathf.Min(carried[i], pouring[i] * seconds / PourSeconds) : carried[i];
                if (carried[i] - out_ < Handful * 0.02f) out_ = carried[i];
                into.Add(Give(at[i], TakeRadius, out_, corner));
                carried[i] -= out_;
            }
            else if (!shut[i] && moved.magnitude >= PushLeast)
            {
                var way = moved.normalized;
                float volume = SandPatchPlan.BowlVolume(PushRadius, PushDeep) * moved.magnitude / PushRadius;
                into.Add(Take(was[i], PushRadius, volume, corner));
                into.Add(Give(at[i] + way * PushAhead, PushRadius, volume, corner));
            }
            if (shut[i] || moved.magnitude >= PushLeast || !placed) was[i] = at[i];
        }
        placed = true;
    }

    public static SandPatchPlan.Stamp Take(Vector2 at, float radius, float volume, Vector2 corner) =>
        new() { kind = SandPatchPlan.Kind.Hollow, at = at, radius = radius, amount = Depth(at, radius, volume, corner), way = Vector2.zero };

    public static SandPatchPlan.Stamp Give(Vector2 at, float radius, float volume, Vector2 corner) =>
        new() { kind = SandPatchPlan.Kind.Hollow, at = at, radius = radius, amount = -Depth(at, radius, volume, corner), way = Vector2.zero };

    public static float Depth(Vector2 at, float radius, float volume, Vector2 corner)
    {
        float sum = Texels(at, radius, corner);
        return sum > 1e-9f ? volume / (sum * SandPatchPlan.Texel * SandPatchPlan.Texel) : 0f;
    }

    public static float Texels(Vector2 at, float radius, Vector2 corner)
    {
        float t = SandPatchPlan.Texel, sum = 0f;
        int x0 = Mathf.FloorToInt((at.x - radius - corner.x) / t), x1 = Mathf.CeilToInt((at.x + radius - corner.x) / t);
        int z0 = Mathf.FloorToInt((at.y - radius - corner.y) / t), z1 = Mathf.CeilToInt((at.y + radius - corner.y) / t);
        for (int x = Mathf.Max(x0, 0); x <= Mathf.Min(x1, SandPatchPlan.Texels - 1); x++)
            for (int z = Mathf.Max(z0, 0); z <= Mathf.Min(z1, SandPatchPlan.Texels - 1); z++)
            {
                var w = new Vector2(corner.x + (x + 0.5f) * t, corner.y + (z + 0.5f) * t);
                sum += SandPatchPlan.BowlAt(radius, (w - at).magnitude);
            }
        return sum;
    }

    public static Vector2 Moved(Vector2 hand, Vector2 home, Vector2 by, float reach)
    {
        var to = hand + by - home;
        return home + Vector2.ClampMagnitude(to, reach);
    }
}
