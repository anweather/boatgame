using System.Collections.Generic;
using UnityEngine;

// The ship's oars as they are seen (B349): one oar out through each of her 24 ports, its blade at the plan's place in the middle of the drive (ShipPlan.OarBlades), all of a side swept together with the stroke her rowing station gives: forward to the catch, aft through the water in the drive and back over the sea in the recovery; backed, the other way; a side held keeps its blades still in the water, and with nobody rowing every blade is lifted clear. With nobody at her rowing station and nobody rowing for ShipAfter seconds, moored or under sail, her oars are shipped (T116, B366: before, only alongside, so under sail they hung out of her ports into the sea): drawn in and laid fore and aft in a rack along each side of her lower deck, one above another, blades to alternate ends. Beside each oar a plain place on the lower deck for whoever is seen working it, once that is chosen. In the hull's frame; an oar's own frame has its pivot at its port and its length along +z.
public static class ShipOars
{
    public const float Sweep = 22f, Lift = 0.45f, Loom = 0.08f, BladeLong = 1.1f, BladeWide = 0.22f, BladeThick = 0.035f, Easy = 0.4f;
    public const float RackLow = 0.3f, RackStep = 0.12f, RackClear = 0.03f, RackMiddle = 0f, RackStagger = 0.03f, ShipAfter = 4f;

    public static readonly Vector3[] Ports = new List<Vector3>(ShipPlan.OarPorts()).ToArray();
    public static readonly Vector3[] Blades = new List<Vector3>(ShipPlan.OarBlades()).ToArray();

    public static int Count => Ports.Length;

    public static float Outboard => ShipPlan.OarLength - ShipPlan.OarInboard;

    public static bool Starboard(int i) => Ports[i].x > 0f;

    public static List<BuiltParts.Part> Parts()
    {
        float loomLong = ShipPlan.OarInboard + Outboard - BladeLong * 0.5f;
        return new List<BuiltParts.Part>
        {
            new BuiltParts.Part(BuiltParts.Kind.Oar, KitLook.FreshPlank, BuiltParts.Shape.Round, new Vector3(0f, 0f, -ShipPlan.OarInboard + loomLong * 0.5f), new Vector3(Loom, Loom, loomLong), Quaternion.identity, "an oar"),
            new BuiltParts.Part(BuiltParts.Kind.Blade, KitLook.FreshPlank, BuiltParts.Shape.Box, new Vector3(0f, 0f, Outboard), new Vector3(BladeThick, BladeWide, BladeLong), Quaternion.identity, "an oar"),
        };
    }

    public static float Angle(float stroke, float effort, out float lifted)
    {
        lifted = 0f;
        if (Mathf.Abs(effort) < 0.01f) return 0f;
        float sweep = Sweep * Mathf.Max(Easy, Mathf.Min(1f, Mathf.Abs(effort))) * Mathf.Sign(effort);
        stroke = Mathf.Repeat(stroke, 1f);
        if (stroke < Oars.Drive) return Mathf.Lerp(sweep, -sweep, stroke / Oars.Drive);
        float t = (stroke - Oars.Drive) / (1f - Oars.Drive);
        lifted = Lift * Mathf.Sin(t * Mathf.PI);
        return Mathf.Lerp(-sweep, sweep, t);
    }

    public static Vector3 Along(int i, float stroke, float effort, bool rowed)
    {
        float angle = Angle(stroke, effort, out float lifted);
        if (!rowed) lifted = Lift;
        var rest = Blades[i] - Ports[i];
        float side = Starboard(i) ? 1f : -1f;
        float raise = Mathf.Asin(Mathf.Clamp(lifted / Outboard, -1f, 1f)) * Mathf.Rad2Deg;
        return Quaternion.AngleAxis(-side * angle, Vector3.up) * (Quaternion.AngleAxis(side * raise, Vector3.forward) * rest.normalized);
    }

    public static Quaternion Pose(int i, float stroke, float effort, bool rowed) => Quaternion.LookRotation(Along(i, stroke, effort, rowed), Vector3.up);

    public static Vector3 BladeAt(int i, float stroke, float effort, bool rowed) => Ports[i] + Along(i, stroke, effort, rowed) * Outboard;

    public static bool Shipped(bool atTheOars, bool rowed, float sinceRowed) => !atTheOars && !rowed && sinceRowed >= ShipAfter;

    public static int RackRow(int i) => i / 2;

    public static bool BladeForwardInRack(int i) => RackRow(i) % 2 == 0;

    public static float Tip => Outboard + BladeLong * 0.5f;

    public static float RackHigh(int i) => ShipPlan.LowerDeck + RackLow + RackRow(i) * RackStep;

    public static Quaternion ShippedPose(int i) => Quaternion.LookRotation(BladeForwardInRack(i) ? Vector3.forward : Vector3.back, Vector3.up);

    static Vector3[] racked;
    public static int RackWorkedOut { get; private set; }

    public static Vector3 ShippedAt(int i)
    {
        var all = racked;
        if (all == null)
        {
            all = new Vector3[Count];
            for (int k = 0; k < all.Length; k++) all[k] = RackPlace(k);
            racked = all;
        }
        return i >= 0 && i < all.Length ? all[i] : RackPlace(i);
    }

    public static Vector3 RackPlace(int i)
    {
        RackWorkedOut++;
        float y = RackHigh(i), half = (Tip + ShipPlan.OarInboard) * 0.5f + RackStagger, inside = float.PositiveInfinity;
        for (float z = RackMiddle - half; z <= RackMiddle + half + 1e-3f; z += 0.1f)
            foreach (float at in new[] { y - BladeWide * 0.5f, y + BladeWide * 0.5f })
                inside = Mathf.Min(inside, ShipPlan.Inside(z, at));
        float along = (Tip - ShipPlan.OarInboard) * 0.5f, forward = BladeForwardInRack(i) ? 1f : -1f;
        float x = inside - Loom * 0.5f - RackClear;
        return new Vector3(Starboard(i) ? x : -x, y, RackMiddle - forward * (along - RackStagger));
    }

    public static Vector3 FigureAt(int i)
    {
        var rest = Blades[i] - Ports[i];
        rest.y = 0f;
        var inboard = Ports[i] - rest.normalized * ShipPlan.OarInboard;
        return new Vector3(inboard.x, ShipPlan.LowerDeck, inboard.z);
    }
}
