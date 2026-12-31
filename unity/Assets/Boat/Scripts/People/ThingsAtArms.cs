using UnityEngine;

// What the people at arms of a walled town carry (#1824): a spear that stands on the ground, a bow upright in the left fist, a kettle hat on the crown, a quiver at the right hip; each made as PersonThings makes the rest and in its colours, and where each goes on a body.
public static class ThingsAtArms
{
    public const float SpearTall = 2.58f;

    public static bool Worn(PersonThing t) => t is PersonThing.Spear or PersonThing.Bow or PersonThing.Kettle or PersonThing.Quiver;

    public static HeldShape Make(HeldShape s, PersonThing t, Color32 ash, Color32 yew, Color32 steel, Color32 cord)
    {
        Vector3 up = Vector3.up;
        switch (t)
        {
            case PersonThing.Spear: return s.Tube(up * 0.02f, up * 2.25f, 0.018f, 0.016f, 7, ash).Tube(up * 2.24f, up * 2.34f, 0.02f, 0.045f, 4, steel).Tube(up * 2.34f, up * SpearTall, 0.045f, 0.002f, 4, steel);
            case PersonThing.Kettle: return s.Tube(up * -0.065f, up * -0.03f, 0.185f, 0.12f, 14, steel, false, false).Tube(up * -0.03f, up * -0.064f, 0.12f, 0.183f, 14, steel, false, false).Tube(up * -0.03f, up * 0.045f, 0.12f, 0.085f, 14, steel, false, false).Tube(up * 0.045f, up * 0.075f, 0.085f, 0.012f, 14, steel, false, true);
            case PersonThing.Quiver:
                s.Tube(up * -0.36f, new Vector3(0.02f, 0.12f, -0.06f), 0.045f, 0.06f, 9, yew);
                for (int i = 0; i < 6; i++) s.Tube(new Vector3(0.02f + 0.03f * (i % 3 - 1), 0.1f, -0.06f + 0.03f * (i % 2)), new Vector3(0.03f + 0.035f * (i % 3 - 1), 0.26f, -0.08f + 0.03f * (i % 2)), 0.012f, 0.016f, 4, cord);
                return s;
            default:
                Vector3 Limb(float u) => new(0f, u * 0.8f, 0.03f - 0.24f * u * u);
                for (int i = -5; i < 5; i++) s.Tube(Limb(i / 5f), Limb((i + 1f) / 5f), 0.016f - 0.0016f * Mathf.Abs(i), 0.016f - 0.0016f * Mathf.Abs(i + 1), 6, yew);
                return s.Tube(Limb(-1f), Limb(1f), 0.003f, 0.003f, 3, cord);
        }
    }

    public static (Vector3 at, Quaternion turn) At(PersonThing t, PersonPose p)
    {
        float k = p.frame.share;
        var hip = p.whole[PersonBones.Hips];
        Vector3 spear = p.PalmAt(1);
        return t switch
        {
            PersonThing.Spear => (new Vector3(spear.x, 0f, spear.z), Quaternion.identity),
            PersonThing.Kettle => (p.MarkAt(BodyMark.Crown, 1), p.whole[PersonBones.Head]),
            PersonThing.Quiver => (p.at[PersonBones.Hips] + hip * new Vector3(0.2f, 0.02f, -0.06f) * k, hip),
            _ => (p.PalmAt(0), Quaternion.LookRotation(Vector3.ProjectOnPlane(p.PalmAt(0) - p.at[PersonBones.UpperArm(0)], Vector3.up).normalized, Vector3.up)),
        };
    }
}
