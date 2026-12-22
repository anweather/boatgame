// The material library's scene part (M02, R02): the building kit's looks, the materials every built thing is made from, each from its swatch (KitPalette.SwatchOf: its colour, gloss and whether both faces are drawn; the sail its own swatch on the sail's shader, no longer the cloth's colour copied, M03) and painted by its recipe (Paint), laid before the building kit, the village, the boats and the city, which take it (scene "materials").
using UnityEngine;
using static SceneKit;

public class MaterialLibraryPart : ScenePart
{
    public override int Order => 680;

    public override void Lay(SceneBuild scene)
    {
        var library = new GameObject("Material library").AddComponent<MaterialLibrary>();
        library.looks = new Material[KitPalette.Looks];
        var grain = Tex(Paint.Grain());
        library.looks[(int)KitLook.WornPlank] = Look(KitLook.WornPlank, "Dock planks", Tex(Paint.DockPlanks()));
        library.looks[(int)KitLook.FreshPlank] = Look(KitLook.FreshPlank, "Dock boards", Tex(Paint.Planks()));
        library.looks[(int)KitLook.Log] = Look(KitLook.Log, "Village bark", Tex(Paint.Bark()));
        library.looks[(int)KitLook.Pole] = Look(KitLook.Pole, "Kit pole", grain);
        library.looks[(int)KitLook.Rope] = Look(KitLook.Rope, "Coir rope", Tex(Paint.Bark()));
        library.looks[(int)KitLook.Thatch] = Look(KitLook.Thatch, "Thatch", Tex(Paint.Bark()));
        library.looks[(int)KitLook.Mat] = Look(KitLook.Mat, "Reed wall", Tex(Paint.Cloth()));
        library.looks[(int)KitLook.Stone] = Look(KitLook.Stone, "Hearth stone");
        var cloth = Tex(Paint.Cloth());
        library.looks[(int)KitLook.Cloth] = Look(KitLook.Cloth, "Kit cloth", cloth);
        library.looks[(int)KitLook.Sealed] = Look(KitLook.Sealed, "Sealed wood", grain);
        library.looks[(int)KitLook.Tarred] = Look(KitLook.Tarred, "Tarred planks", Tex(Paint.HullPlanks()));
        library.looks[(int)KitLook.Adzed] = Look(KitLook.Adzed, "Adzed wood", Tex(Paint.Adzed()));
        library.looks[(int)KitLook.Opening] = Look(KitLook.Opening, "Doorway");
        library.looks[(int)KitLook.Sail] = Look(KitLook.Sail, "Kit sail", cloth, Shader.Find("Boat/Sail"));
        library.looks[(int)KitLook.Resin] = Look(KitLook.Resin, "Kit resin");
        library.looks[(int)KitLook.Flax] = Look(KitLook.Flax, "Kit flax");
        library.looks[(int)KitLook.Shell] = Look(KitLook.Shell, "Kit shell");
        library.looks[(int)KitLook.Earth] = Look(KitLook.Earth, "Trodden earth");
        library.looks[(int)KitLook.Fish] = Look(KitLook.Fish, "Kit fish", Tex(Paint.Scales()));
        scene.Put("materials", library);
    }

    static Material Look(KitLook look, string name, Texture2D texture = null, Shader shader = null)
    {
        var swatch = KitPalette.SwatchOf(look);
        var m = Mat(name, shader != null ? shader : Kit(), swatch.colour, smoothness: swatch.gloss, texture: texture);
        if (swatch.twoSided) m.SetFloat("_Cull", 0f);
        return m;
    }
}
