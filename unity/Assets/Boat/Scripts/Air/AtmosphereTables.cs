using UnityEngine;

// The air's two tables (Atmosphere) as textures for the sky's shaders, made once from the sums.
public static partial class Atmosphere
{
    static Texture2D transmittanceTex, multiTex;

    public static Texture2D TransmittanceTable { get { Tables(); return transmittanceTex; } }
    public static Texture2D MultipleScatteringTable { get { Tables(); return multiTex; } }

    static void Tables()
    {
        if (transmittanceTex != null && multiTex != null) return;
        Make();
        transmittanceTex = Table("Atmosphere transmittance", TransmittanceW, TransmittanceH, transmittance);
        multiTex = Table("Atmosphere multiple scattering", MultiW, MultiH, multi);
    }

    static Texture2D Table(string name, int w, int h, Vector3[] data)
    {
        var tex = new Texture2D(w, h, TextureFormat.RGBAHalf, false, true)
        {
            name = name,
            wrapMode = TextureWrapMode.Clamp,
            filterMode = FilterMode.Bilinear,
            hideFlags = HideFlags.DontSave,
        };
        var px = new Color[data.Length];
        for (int i = 0; i < data.Length; i++) px[i] = new Color(data[i].x, data[i].y, data[i].z, 1f);
        tex.SetPixels(px);
        tex.Apply(false, false);
        return tex;
    }
}
