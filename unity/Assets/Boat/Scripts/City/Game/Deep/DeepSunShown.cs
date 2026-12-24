using System.Threading.Tasks;
using UnityEngine;

// How deep the sun reaches in the city under the sea, handed to its shaders (DeepSunReach, DeepLit.hlsl): worked out on the workers, again when the sun has moved half a metre at the deepest street, the picture before it shown until then.
public sealed class DeepSunShown
{
    static readonly int ReachId = Shader.PropertyToID("_DeepReach"), WayId = Shader.PropertyToID("_DeepReachWay"), LiesId = Shader.PropertyToID("_DeepReachLies");

    readonly DeepSolid solid;
    readonly Texture2D picture;
    DeepSunReach shown = new(), next = new();
    Task<DeepSunReach> working;

    public DeepSunShown(DeepSolid solid)
    {
        this.solid = solid;
        picture = new Texture2D(DeepSunReach.Wide, DeepSunReach.Long, TextureFormat.RGFloat, false, true) { name = "The deep's sun", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
        Shader.SetGlobalTexture(ReachId, Texture2D.whiteTexture);
    }

    public void Follows(Vector3 toSun)
    {
        if (working != null)
        {
            if (!working.IsCompleted) return;
            Hands(working.Result);
            working = null;
        }
        var way = DeepTurned.Way(DeepSunReach.Bent(toSun));
        if (shown.Holds(way)) return;
        var one = next;
        working = LowWork.Run(() => one.Works(solid, way));
    }

    void Hands(DeepSunReach made)
    {
        (shown, next) = (made, shown);
        picture.SetPixelData(shown.told, 0);
        picture.Apply(false, false);
        Shader.SetGlobalTexture(ReachId, picture);
        Shader.SetGlobalVector(WayId, shown.Slope);
        Shader.SetGlobalVector(LiesId, new Vector4(DeepSunReach.Lo.x, DeepSunReach.Lo.y, 1f / (DeepSunReach.Wide * DeepSunReach.Cell), 1f / (DeepSunReach.Long * DeepSunReach.Cell)));
    }

    public void Gone() => Object.Destroy(picture);
}
