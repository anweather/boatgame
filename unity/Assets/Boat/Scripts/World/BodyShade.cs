using System.Collections.Generic;
using UnityEngine;

// A body as the few limbs that throw its shade by lamplight (-shade-by-lamplight, #1739): the trunk with the head, and each leg, one limb where it is straight and two where it is bent, so three to somebody who stands and five to somebody who sits; a child's thinner by its height. The trunk reaches down to what is sat on and a leg to its sole, for the joints lie higher and light would creep in between.
public static class BodyShade
{
    public const float Trunk = 0.115f, Leg = 0.055f, Straight = 0.985f, AdultHigh = 1.7f, Seat = 0.11f, Sole = 0.07f;

    public static void Of(Vector3 hips, Vector3 head, Vector3 kneeLeft, Vector3 footLeft, Vector3 kneeRight, Vector3 footRight, float share, List<ShadeShape> into)
    {
        into.Add(ShadeShape.Limb(hips + (hips - head).normalized * (Seat * share), head, Trunk * share));
        OneLeg(hips, kneeLeft, footLeft, share, into);
        OneLeg(hips, kneeRight, footRight, share, into);
    }

    static void OneLeg(Vector3 hips, Vector3 knee, Vector3 foot, float share, List<ShadeShape> into)
    {
        var from = Vector3.Lerp(hips, knee, 0.25f);
        foot += Vector3.down * (Sole * share);
        if ((foot - from).magnitude > Straight * ((knee - from).magnitude + (foot - knee).magnitude))
        {
            into.Add(ShadeShape.Limb(from, foot, Leg * share));
            return;
        }
        into.Add(ShadeShape.Limb(from, knee, Leg * share));
        into.Add(ShadeShape.Limb(knee, foot, Leg * share));
    }
}
