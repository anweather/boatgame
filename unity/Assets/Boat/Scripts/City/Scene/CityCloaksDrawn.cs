using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;

// The rain cloaks of a great city's people drawn (#578), the other half of CityFolkDrawn: cloth over whoever has put one on, where every fold lies at every moment laid outfit by outfit on a worker when the first drop falls (CloakBake; till an outfit's are there nobody in it puts one on), a page an outfit of one book (_CrowdDrape), all cloaks one mesh (#607) in a look of its own whose hem the wind takes (Resources/Crowd cloak). Under a cloak only what of the body still shows is drawn, a part of the same figure. A dry town makes and draws none of it.
public sealed partial class CityFolkDrawn
{
    public const string Cloak = "Crowd cloak", CloakFading = "Crowd cloak fading";

    static readonly int windId = Shader.PropertyToID("_CrowdWind");
    Task draped;
    CloakBake[] drapes;
    Material cloakLook, cloakFading;
    Texture2D cloakColours;
    Texture2DArray cloakRows;
    int cloaksHanded = -1;
    volatile bool gone;

    void Cloaks(double world, int layer)
    {
        cloaks.Hand();
        if (cloakLook == null) return;
        var blows = new Vector4(wind.x, wind.y, wind.z, (float)(world % 3600.0));
        cloakLook.SetVector(windId, blows);
        cloakFading.SetVector(windId, blows);
        cloaks.Draw(CrowdSet.Picture, cloakLook, ShadowCastingMode.Off, layer);
        cloaks.Draw(CrowdSet.Fading, cloakFading, ShadowCastingMode.Off, layer);
        cloaks.Draw(CrowdSet.ShadeNear, cloakLook, ShadowCastingMode.ShadowsOnly, layer);
    }

    void Drapes()
    {
        if (draped != null) return;
        var packed = making.Result;
        drapes = new CloakBake[packed.outfits.Length];
        draped = Task.Run(() =>
        {
            for (int k = 0; k < drapes.Length && !gone; k++)
            {
                var o = packed.outfits[k];
                if (o.build.caped) continue;
                var made = new CloakBake(o.build, packed.wardrobe.moves);
                foreach (var act in o.bake.clips.Keys)
                    if (CloakBake.Wears(act)) made.Add(act);
                made.Flat();
                System.Threading.Volatile.Write(ref drapes[k], made);
            }
        });
    }

    bool Draped(int build)
    {
        if (laid.Cloaked(build)) return true;
        if (draped is { Exception: { } wrong })
        {
            Debug.LogError("CITY CLOTHES cloaks failed: " + wrong.InnerException);
            draped = Task.CompletedTask;
        }
        if (drapes == null || System.Threading.Volatile.Read(ref drapes[build]) is not { } d || !laid.Has(build) || cloaksHanded == GameClock.Frame) return false;
        cloaksHanded = GameClock.Frame;
        if (cloakLook == null) Cloth(d.Count);
        Page(cloakRows, build, d.flat, d.Width, d.Count);
        d.flat = null;
        laid.Draped(build, d);
        return true;
    }

    void Cloth(int moments)
    {
        var packed = making.Result;
        string city = packed.wardrobe.city;
        cloakRows = new Texture2DArray(packed.outfits.Max(o => CloakBake.WidthOf(o.build)), moments, packed.outfits.Length, TextureFormat.RGBAHalf, false, true) { name = city + "'s cloaks' folds", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
        cloakColours = Pictured(city + "'s cloaks' colours", packed.cloakColours, CloakSheet.Squares, packed.High * CityCloaks.WetSteps);
        cloakLook = Wears(Cloak, cloakColours);
        cloakFading = Unseen(Wears(CloakFading, cloakColours));
        foreach (var m in new[] { cloakLook, cloakFading }) m.SetTexture("_CrowdDrape", cloakRows);
    }
}
