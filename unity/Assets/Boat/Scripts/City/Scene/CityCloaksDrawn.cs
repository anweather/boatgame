using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;

// The rain cloaks of a great city's people drawn (#578), the other half of CityFolkDrawn: cloth over whoever has put one on, where every fold lies at every moment laid outfit by outfit on a worker when the first drop falls (CloakBake; till an outfit's are there nobody in it puts one on), and drawn in a look of its own whose hem the wind takes (Resources/Crowd cloak). Under a cloak only what of the body still shows is drawn, a part of the same mesh. A dry town makes and draws none of it.
public sealed partial class CityFolkDrawn
{
    public const string Cloak = "Crowd cloak", CloakFading = "Crowd cloak fading";

    static readonly int windId = Shader.PropertyToID("_CrowdWind");
    Task draped;
    int cloaksHanded = -1;

    void Cloaks(double world, int layer)
    {
        foreach (var o in outfits)
        {
            if (o.cloakLook == null) continue;
            var blows = new Vector4(wind.x, wind.y, wind.z, (float)(world % 3600.0));
            o.cloakLook.SetVector(windId, blows);
            o.cloakFading.SetVector(windId, blows);
            for (int l = 0; l < o.cloakMeshes.Length; l++)
            {
                var look = l == (int)FolkLevel.Near ? o.talking : o.look;
                Many(o, o.meshes[l], o.hooded[l], look, l == (int)FolkLevel.Near ? ShadowCastingMode.Off : ShadowCastingMode.On, layer, 1);
                Many(o, o.meshes[l], o.cloaked[l], look, l == (int)FolkLevel.Near ? ShadowCastingMode.Off : ShadowCastingMode.On, layer, 2);
                Many(o, o.cloakMeshes[l], o.cloaks[l], o.cloakLook, ShadowCastingMode.On, layer);
                Many(o, o.cloakMeshes[l], o.cloaksFading[l], o.cloakFading, ShadowCastingMode.Off, layer);
            }
        }
    }

    static void Clad(Outfit o, in FolkNow f, int level, int band)
    {
        var to = band == CityPeople.Full ? o.cloaks[level] : o.cloaksFading[level];
        var one = CloakDrawn.Of(o.drape, o.packed.bake, f, Vector3.zero, 0f, o.packed.build.frame.EyeHeight);
        to.at.Add(Matrix4x4.TRS(f.now.at, f.now.Turned, Vector3.one * f.size));
        to.now.Add(new Vector4(one.now.from, one.now.to, one.now.share, one.share));
        to.was.Add(new Vector4(one.was.from, one.was.to, one.was.share, one.seatUp));
        to.who.Add(new Vector4((CityCloaks.RowOf(f.look, one.wet) + 0.5f) / (CityWardrobe.Looks * CityCloaks.WetSteps), one.headTurn, one.hood ? 1f : 0f, band));
        to.face.Add(new Vector4(one.neck.x, one.neck.y, one.neck.z, one.clock));
    }

    void Drapes()
    {
        if (draped != null) return;
        var all = outfits;
        var moves = making.Result.wardrobe.moves;
        draped = Task.Run(() =>
        {
            foreach (var o in all)
            {
                if (outfits == null) return;
                if (o.packed.build.caped) continue;
                var made = new CloakBake(o.packed.build, moves);
                foreach (var act in o.packed.bake.clips.Keys)
                    if (CloakBake.Wears(act)) made.Add(act);
                made.Flat();
                o.drape = made;
            }
        });
    }

    bool Draped(int build)
    {
        var o = outfits[build];
        if (o.cloakLook != null) return true;
        if (draped is { Exception: { } wrong })
        {
            Debug.LogError("CITY CLOTHES cloaks failed: " + wrong.InnerException);
            draped = Task.CompletedTask;
        }
        if (o.drape?.flat == null || !o.ready || cloaksHanded == GameClock.Frame) return false;
        cloaksHanded = GameClock.Frame;
        var d = o.drape;
        o.cloakMeshes[0] = Sheet(o.packed.build.name + " cloak", d.near);
        o.cloakMeshes[1] = Sheet(o.packed.build.name + " cloak from some metres", d.middle);
        o.cloakRows = new Texture2D(d.Width, d.Count, TextureFormat.RGBAHalf, false, true) { name = o.packed.build.name + " cloak's folds", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
        o.cloakRows.SetPixelData(d.flat, 0);
        o.cloakRows.Apply(false, true);
        d.flat = null;
        o.cloakColours = Pictured(o.packed.build.name + " cloak's colours", o.packed.cloakColours, CloakSheet.Squares, CityWardrobe.Looks * CityCloaks.WetSteps);
        o.cloakLook = Wears(Cloak, o, o.cloakColours);
        o.cloakFading = Wears(CloakFading, o, o.cloakColours);
        foreach (string pass in new[] { "DepthOnly", "DepthNormals" }) o.cloakFading.SetShaderPassEnabled(pass, false);
        o.cloakLook.SetTexture("_CrowdDrape", o.cloakRows);
        o.cloakFading.SetTexture("_CrowdDrape", o.cloakRows);
        return true;
    }

    static Mesh Sheet(string name, CloakSheet from)
    {
        var at = new Vector3[from.corners.Length];
        var triangles = new int[at.Length];
        for (int i = 0; i < at.Length; i++) (at[i], triangles[i]) = (new Vector3(0f, 1f, 0f), i);
        var m = new Mesh { name = name, vertices = at, normals = at, uv = from.square };
        m.SetUVs(3, from.corners);
        m.SetUVs(4, new Vector4[at.Length]);
        m.triangles = triangles;
        m.bounds = new Bounds(Vector3.up, Vector3.one * 3f);
        m.UploadMeshData(true);
        return m;
    }
}
