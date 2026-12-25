using UnityEngine;

// What a person's pieces are made of (#149), by the names their model gives them: Plain (skin, hair, straw), Eye, Cloth, and Dye, which takes the player's own. How each shines, whether its back is drawn, and its colour over the figure's own small picture.
public static class PersonPart
{
    public const float VillagersGloss = 0.16f;

    public const string Plain = "Plain", Eye = "Eye", Cloth = "Cloth", Dye = "Dye";

    public const float SkinGloss = 0.18f, EyeGloss = 0.75f;

    public static bool Dyed(string part) => part == Dye;

    public static bool BothSides(string part) => part == Dye || part == Cloth;

    public const float EveryFace = 0f, FrontFaces = 2f;

    public static float Faces(string part) => BothSides(part) ? EveryFace : FrontFaces;

    public static float Gloss(string part) => part == Eye ? EyeGloss : SkinGloss;

    public static Color Over(string part, int player) => Dyed(part) ? KitPalette.Dye(player) : Color.white;
}
