using UnityEngine;

// The furniture kit's tools' stuffs and wear by short names.
public static class ThingToolStuff
{
    public const ThingStuff Wood = ThingStuff.Wood, NewWood = ThingStuff.NewWood, Pole = ThingStuff.Pole, Rope = ThingStuff.Rope, Twine = ThingStuff.Twine, Straw = ThingStuff.Straw, Stone = ThingStuff.Stone, Withy = ThingStuff.Withy, Linen = ThingStuff.Linen, Tar = ThingStuff.Tar;

    public static Vector3 V(float x, float y, float z) => ThingBuild.V(x, y, z);

    public static void Long(ThingBuild b, float grip)
    {
        b.recipe.rest = ThingRest.Leans;
        b.recipe.grip = grip;
    }
}
