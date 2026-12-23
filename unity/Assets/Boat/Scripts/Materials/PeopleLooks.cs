using UnityEngine;

// The people's materials (#149), one a piece of a figure, painted by its own small picture (PersonPart).
public static class PeopleLooks
{
    public static Material Of(Material model, Texture2D colours, int player)
    {
        var m = new Material(model) { name = model.name, mainTexture = colours, doubleSidedGI = PersonPart.BothSides(model.name) };
        m.SetFloat("_Smoothness", PersonPart.Gloss(model.name));
        m.SetFloat("_Cull", PersonPart.Faces(model.name));
        Dye(m, player);
        return m;
    }

    public static void Dye(Material look, int player) => look.color = PersonPart.Over(look.name, player);
}
