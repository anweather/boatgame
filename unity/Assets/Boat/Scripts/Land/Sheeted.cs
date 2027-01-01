using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;

// One sheet of a far tree's picture (#1766, TreePictures): drawn by the card into a loose texture, shown from that at once, read back, packed small on a worker (BlocksPacked) and then kept only packed, at a quarter of the memory.
public sealed class Sheeted
{
    readonly bool colour;
    RenderTexture loose;
    Texture2D packed;

    sealed class Count { public int waiting; }

    static readonly Count now = new();

    public static int Waiting => now.waiting;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Begins() => now.waiting = 0;

    public Sheeted(RenderTexture loose, bool colour)
    {
        this.loose = loose;
        this.colour = colour;
    }

    public Texture Now => packed != null ? packed : loose;

    public bool Here => packed != null || loose != null && loose.IsCreated();

    public long Bytes
    {
        get
        {
            var now = Now;
            long sum = 0;
            for (int m = 0; now != null && m < now.mipmapCount; m++)
            {
                int w = Mathf.Max(1, now.width >> m), h = Mathf.Max(1, now.height >> m);
                sum += packed != null ? BlocksPacked.Bytes(w, h, colour) : w * h * (colour ? 4 : 1);
            }
            return sum;
        }
    }

    public void From(CommandBuffer cmd, RenderTexture taken)
    {
        cmd.Blit(taken, loose);
        cmd.GenerateMips(loose);
    }

    public async void Pack()
    {
        now.waiting++;
        try
        {
            int wide = loose.width, high = loose.height, mips = TreePictures.Mips;
            var parts = new Task<byte[]>[mips];
            for (int m = 0; m < mips; m++)
            {
                int w = wide >> m, h = high >> m;
                var read = await AsyncGPUReadback.RequestAsync(loose, m, colour ? TextureFormat.RGBA32 : TextureFormat.R8);
                if (read.hasError || loose == null) return;
                var dots = read.GetData<byte>().ToArray();
                parts[m] = LowWork.Run(() => colour ? BlocksPacked.Colour(dots, w, h) : BlocksPacked.Single(dots, w, h));
            }
            await Task.WhenAll(parts);
            if (loose == null) return;
            var made = new Texture2D(wide, high, colour ? TextureFormat.DXT5 : TextureFormat.BC4, mips, !loose.sRGB) { name = loose.name, hideFlags = HideFlags.DontSave, wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear };
            for (int m = 0; m < mips; m++) made.SetPixelData(parts[m].Result, m);
            made.Apply(false, true);
            packed = made;
            loose.Release();
            if (Application.isPlaying) Object.Destroy(loose);
            else Object.DestroyImmediate(loose);
            loose = null;
        }
        finally
        {
            now.waiting--;
        }
    }
}
