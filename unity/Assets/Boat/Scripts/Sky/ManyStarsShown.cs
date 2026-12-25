using UnityEngine;

// The night's stars handed to the shaders (-many-stars): the table of them made once a world (ManyStars, StarTable), and each frame how much light puts the faint ones out, how the high ones flicker and where the evening star stands. The one writer of _StarTable, _StarLook and _EveningStar.
public static class ManyStarsShown
{
    static readonly int TableId = Shader.PropertyToID("_StarTable"), LookId = Shader.PropertyToID("_StarLook"), EveningId = Shader.PropertyToID("_EveningStar");
    static Texture2D table;
    static int madeFor;

    public static void Set(int seed, float night, float moonLit, float moonUp, float wind, double now, Vector3 evening, float eveningLight)
    {
        if (table == null || madeFor != seed) Make(seed);
        Shader.SetGlobalTexture(TableId, table);
        Shader.SetGlobalVector(LookId, new Vector4(ManyStars.PutOut(night, moonLit, moonUp), ManyStars.HighFlicker(wind), ManyStars.FlickerClock(now), 0f));
        Shader.SetGlobalVector(EveningId, new Vector4(evening.x, evening.y, evening.z, eveningLight));
    }

    static void Make(int seed)
    {
        using var cost = Cost.Of("ManyStars.Make");
        var made = new StarTable(ManyStars.All(seed));
        if (table != null) Object.Destroy(table);
        table = new Texture2D(StarTable.Width, made.height, TextureFormat.RGBAFloat, false, true) { name = "Star table", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.DontSave };
        table.SetPixelData(made.texels, 0);
        table.Apply(false, true);
        madeFor = seed;
    }
}
