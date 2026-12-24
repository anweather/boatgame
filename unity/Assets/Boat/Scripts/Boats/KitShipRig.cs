using System.Collections.Generic;
using UnityEngine;
using static BuiltParts;
using static ShipParts;

// The ship's rig in kit parts (ShipParts lays them in order): the masts, yards, furled sails and flags, the crow's nest with its rail open at the ladders' heads, the rope ladders, and the wheel on its stand with the pole over the bow.
public static class KitShipRig
{
    const float RimProud = 0.01f, RimStep = 0.008f, FlagLong = 1.4f, FlagHigh = 0.8f;

    public static void Lay(KitShipLaid laid)
    {
        Rig(laid);
        Nest(laid);
        Ladders(laid);
        WheelAndPole(laid);
    }

    static void Rig(KitShipLaid laid)
    {
        foreach (var m in ShipPlan.Masts)
        {
            float split = m.yards[1].high - 1.2f;
            var foot = new Vector3(0f, m.Foot, m.z);
            var cap = new Vector3(0f, split + 1.6f, m.z);
            laid.Between(Kind.Mast, KitLook.Pole, Shape.Round, foot, cap, m.diameter, m.diameter, m.name, Vector3.forward);
            laid.Between(Kind.Mast, KitLook.Pole, Shape.Round, new Vector3(0f, split, m.z - m.diameter * 0.6f), new Vector3(0f, m.truck, m.z - m.diameter * 0.6f), m.diameter * 0.6f, m.diameter * 0.6f, m.name, Vector3.forward);
            laid.Add(Kind.Mast, KitLook.Sealed, Shape.Box, new Vector3(0f, split + 1.6f, m.z - m.diameter * 0.3f), new Vector3(m.diameter * 1.3f, 0.2f, m.diameter * 2.2f), Quaternion.identity, m.name);
            foreach (var (high, length) in m.yards)
            {
                float d = m.diameter * 0.45f;
                float z = m.z + m.diameter * 0.5f + d * 0.5f;
                laid.Between(Kind.Yard, KitLook.Pole, Shape.Round, new Vector3(-length * 0.5f, high, z), new Vector3(length * 0.5f, high, z), d, d, m.name, Vector3.up);
                float bundle = Mathf.Lerp(0.35f, 0.5f, length / 13f);
                laid.Between(Kind.FurledSail, KitLook.Sail, Shape.Round, new Vector3(-length * 0.44f, high - d * 0.5f - bundle * 0.4f, z + 0.05f), new Vector3(length * 0.44f, high - d * 0.5f - bundle * 0.4f, z + 0.05f), bundle, bundle, m.name, Vector3.up);
            }
            var flagAt = new Vector3(0f, m.truck - FlagHigh * 0.5f - 0.1f, m.z - m.diameter * 0.6f - FlagLong * 0.5f - 0.03f);
            laid.Add(Kind.Flag, KitLook.Cloth, Shape.Cloth, flagAt, new Vector3(0.01f, FlagHigh, FlagLong), Quaternion.identity, m.name);
        }
    }

    static void Nest(KitShipLaid laid)
    {
        const string owner = "the crow's nest";
        var m = ShipPlan.MainMast;
        float y = ShipPlan.NestFloor, r = ShipPlan.NestRadius;
        var centre = new Vector3(0f, y, m.z);
        const int rim = 10;
        for (int k = 0; k < rim; k++)
        {
            float a = k / (float)rim * Mathf.PI * 2f, b = (k + 1) / (float)rim * Mathf.PI * 2f;
            float proud = RimProud + (k % 2) * RimStep;
            var pa = centre + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * (r + 0.04f) - Vector3.up * (0.12f - proud);
            var pb = centre + new Vector3(Mathf.Cos(b), 0f, Mathf.Sin(b)) * (r + 0.04f) - Vector3.up * (0.12f - proud);
            laid.Between(Kind.NestRim, KitLook.Sealed, Shape.Box, pa, pb + (pb - pa).normalized * 0.02f, 0.1f, 0.24f, owner, Vector3.up);
        }
        foreach (float x in new[] { -0.5f, 0.5f })
            laid.Add(Kind.NestFloor, KitLook.Sealed, Shape.Box, new Vector3(x, y - BoardThick - 0.08f, m.z), new Vector3(0.14f, 0.16f, r * 2f - 0.1f), Quaternion.identity, owner);
        NestRail(laid, centre);
    }

    static void NestRail(KitShipLaid laid, Vector3 centre)
    {
        var m = ShipPlan.MainMast;
        float y = ShipPlan.NestFloor, r = ShipPlan.NestRadius;
        var heads = new List<float>();
        foreach (var l in ShipPlan.Ladders) if (l.mast == m) heads.Add(Mathf.Atan2(l.head.z - m.z, l.head.x));
        const int ring = 32;
        var run = new List<Vector3>();
        var tops = new List<float>();
        void Flush()
        {
            if (run.Count >= 2) KitShipRails.RailRun(laid, "the crow's nest's rail", run.ToArray(), tops.ToArray(), y);
            run.Clear();
            tops.Clear();
        }
        float gap = 0.45f / r;
        float Around(int k) => k / (float)ring * Mathf.PI * 2f;
        bool ClearOfLadders(float a)
        {
            foreach (float h in heads) if (Mathf.Abs(Mathf.DeltaAngle(a * Mathf.Rad2Deg, h * Mathf.Rad2Deg)) * Mathf.Deg2Rad < gap) return false;
            return true;
        }
        int startAt = 0;
        for (int k = 0; k < ring; k++)
        {
            if (!ClearOfLadders(Around(k))) { startAt = k; break; }
        }
        for (int i = 1; i <= ring; i++)
        {
            int k = (startAt + i) % ring;
            float a = Around(k);
            if (!ClearOfLadders(a)) { Flush(); continue; }
            run.Add(centre + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * (r - 0.03f));
            tops.Add(y + ShipPlan.Rail);
        }
        Flush();
    }

    static void Ladders(KitShipLaid laid)
    {
        foreach (var l in ShipPlan.Ladders)
        {
            string owner = $"the {l.mast.name}'s rope ladder";
            var foot = new Vector3(l.foot.x, RailTop(l.foot.z), l.foot.z);
            var along = l.head - foot;
            var across = Vector3.Cross(along, Vector3.up).normalized;
            if (across.sqrMagnitude < 0.5f) across = Vector3.forward;
            var half = across * (LadderWide * 0.5f);
            laid.Between(Kind.LadderRope, KitLook.Rope, Shape.Round, foot - half, l.head - half, RopeThick, RopeThick, owner, Vector3.up);
            laid.Between(Kind.LadderRope, KitLook.Rope, Shape.Round, foot + half, l.head + half, RopeThick, RopeThick, owner, Vector3.up);
            int rungs = Mathf.FloorToInt(along.magnitude / RungEvery);
            for (int k = 1; k < rungs; k++)
            {
                var at = foot + along * (k / (float)rungs);
                laid.Between(Kind.Rung, KitLook.Rope, Shape.Round, at - half, at + half, RungThick, RungThick, owner, Vector3.up);
            }
        }
    }

    static void WheelAndPole(KitShipLaid laid)
    {
        const string wheel = "the wheel";
        var w = ShipPlan.Wheel;
        float deck = ShipPlan.WheelDeck;
        foreach (float x in new[] { -0.22f, 0.22f })
            laid.Add(Kind.WheelStand, KitLook.Sealed, Shape.Box, new Vector3(x, (deck + w.y + 0.1f) * 0.5f, w.z + 0.12f), new Vector3(0.12f, w.y + 0.1f - deck, 0.3f), Quaternion.identity, wheel);
        laid.Add(Kind.WheelStand, KitLook.Sealed, Shape.Box, new Vector3(0f, w.y + 0.12f, w.z + 0.12f), new Vector3(0.6f, 0.12f, 0.28f), Quaternion.identity, wheel);
        laid.Add(Kind.Wheel, KitLook.Sealed, Shape.Ring, w - Vector3.forward * 0.05f, new Vector3(ShipPlan.WheelDiameter, ShipPlan.WheelDiameter, 0.07f), Quaternion.identity, wheel);
        laid.Add(Kind.Spoke, KitLook.Sealed, Shape.Round, w - Vector3.forward * 0.05f, new Vector3(0.16f, 0.16f, 0.14f), Quaternion.identity, wheel);
        for (int k = 0; k < ShipPlan.WheelSpokes; k++)
        {
            float a = k / (float)ShipPlan.WheelSpokes * Mathf.PI * 2f;
            var way = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f);
            laid.Between(Kind.Spoke, KitLook.Sealed, Shape.Round, w - Vector3.forward * 0.05f, w - Vector3.forward * 0.05f + way * (ShipPlan.WheelDiameter * 0.5f + 0.14f), 0.04f, 0.04f, wheel, Vector3.forward);
        }
        laid.Between(Kind.Bowsprit, KitLook.Pole, Shape.Round, ShipPlan.BowspritHeel, ShipPlan.BowspritTip, ShipPlan.BowspritDiameter, ShipPlan.BowspritDiameter, "the pole over the bow", Vector3.up);
    }
}
