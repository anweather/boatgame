using UnityEngine;

// Grip underfoot by a patch's wetness (X13, D38: a soaked deck is slippery), one number in the file (soakedGrip, PatchRules): the share of a dry deck's grip a soaked patch gives, a damp one halfway; 1 is the grip off. The walking the game has (SailorHands) slides a sailor down a deck tipped past its slip (the sine of the tilt: slipRaft, slipHull) at SlideGain times the excess, up to SlideMost m/s; a deck's slip times the grip of the patch underfoot (Underfoot) is that deck's slip wet. Plain C#, built in the core: Unity's half multiplies SailorHands' slipAt by GripUnder and lets the ship's walk (ShipWalk) slide by the same sum.
public static class PatchGrip
{
    public const float SlideGain = 9f, SlideMost = 3.5f, Below = 0.15f, FeetReach = 0.4f;

    public static float Of(Wetness w, PatchRules rules)
    {
        float soaked = Mathf.Clamp01(rules[PatchRule.SoakedGrip]);
        return w == Wetness.Dry ? 1f : w == Wetness.Soaked ? soaked : 0.5f * (1f + soaked);
    }

    public static float Of(Patches set, int i) => Of(set.WetnessOf(i), set.Rules);

    public static int Underfoot(Patches set, Vector3 feet, float reach = FeetReach)
    {
        int best = -1;
        float most = reach * reach;
        for (int i = 0; i < set.Count; i++)
        {
            var p = set.PlaceOf(i);
            if (p.y > feet.y + Below || p.y < feet.y - reach) continue;
            float dx = p.x - feet.x, dz = p.z - feet.z, d = dx * dx + dz * dz;
            if (d <= most)
            {
                most = d;
                best = i;
            }
        }
        return best;
    }

    public static float GripUnder(Patches set, Vector3 feet)
    {
        int i = Underfoot(set, feet);
        return i < 0 ? 1f : Of(set, i);
    }

    public static float SlideSpeed(float steep, float slipAt) => steep > slipAt ? Mathf.Min((steep - slipAt) * SlideGain, SlideMost) : 0f;

    public static float Slid(float tiltDegrees, float slipAt, float grip, float seconds) => SlideSpeed(Mathf.Sin(tiltDegrees * Mathf.Deg2Rad), slipAt * grip) * seconds;
}
