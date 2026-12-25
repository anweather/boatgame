using System.Collections.Generic;
using UnityEngine;

// The bone city's field wall (C96, the user: "Smooth them first", hedge or low wall lines along the fields): a low wall along a field plot's edge on the hinterland, a core of grey shingle heaped knee high and capped with a course of whole vertebrae, laid in Step lengths each at its own ground (Make takes the ground's height at the middle of each length against the first), so it follows the land; a field's edges are straight, so its walls are straight lines from the air.
public static class BoneFieldWall
{
    public const string City = "bone", Name = "field wall", Shingle = "bone.shingle", Vertebra = "bone.vertebra";
    public const float Step = 2f, Wide = 0.6f, High = 0.55f, Cap = 0.14f, Sunk = 0.25f;

    public static KitRecipe Make(IReadOnlyList<float> rise, int seed)
    {
        float length = rise.Count * Step;
        var r = new KitRecipe(City, Name, BuildingRole.Furniture, true, length, Wide, seed);
        r.Bones = BoneForm.Plain;
        r.Begin(KitPart.Wall, Shingle);
        for (int k = 0; k < rise.Count; k++)
        {
            float h = High * Mathf.Lerp(0.85f, 1.1f, Seeded.Unit(seed, 9800 + k));
            r.Add(SolidShape.Box, Shingle, new Vector3((k + 0.5f) * Step, rise[k] + (h - Sunk) * 0.5f, Wide * 0.5f), new Vector3(Step + 0.04f, h + Sunk, Wide), Quaternion.identity);
            r.Add(SolidShape.Box, Vertebra, new Vector3((k + 0.5f) * Step, rise[k] + h + Cap * 0.5f - 0.02f, Wide * 0.5f), new Vector3(Step - 0.1f, Cap, Wide * 0.7f), Quaternion.identity);
        }
        r.Bones = BoneForm.Fitted;
        r.Shut("a low wall in the open between fields: walked along or stepped over, not entered");
        return r;
    }
}
