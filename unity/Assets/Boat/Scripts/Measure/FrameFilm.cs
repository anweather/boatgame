using System.Collections;
using System.Globalization;
using System.IO;
using System.Text;
using Unity.Collections;
using UnityEngine;

// A small film of the screen over some seconds of real time: numbered pictures and frames.csv, a row a frame with its time, how bright the near sea, the far sea and the sky were, and the sea's clock, place and waves.
public sealed class FrameFilm
{
    const int w = 480, h = 270;

    readonly string folder;
    readonly float seconds, perSecond;

    public FrameFilm(string folder, float seconds, float perSecond)
    {
        this.folder = folder;
        this.seconds = seconds;
        this.perSecond = perSecond;
    }

    public IEnumerator Run()
    {
        Directory.CreateDirectory(folder);
        var full = new RenderTexture(Screen.width, Screen.height, 0, RenderTextureFormat.ARGB32);
        var small = new RenderTexture(w, h, 0, RenderTextureFormat.ARGB32);
        var read = new Texture2D(w, h, TextureFormat.RGB24, false);
        var rows = new StringBuilder("frame,time,dt_ms,near,far,sky,clock,origin_x,origin_z,waves,hs\n");
        float from = GameClock.RealSeconds, nextShot = 0f;
        int frame = 0, shot = 0;
        var wait = new WaitForEndOfFrame();
        while (GameClock.RealSeconds - from < seconds)
        {
            yield return wait;
            ScreenCapture.CaptureScreenshotIntoRenderTexture(full);
            Graphics.Blit(full, small);
            Read(small, read);
            var px = read.GetPixelData<byte>(0);
            if (SystemInfo.graphicsUVStartsAtTop) Upright(px, w, h);
            float t = GameClock.RealSeconds - from;
            rows.AppendLine(Row(frame, t, px));
            if (t >= nextShot)
            {
                nextShot += 1f / perSecond;
                File.WriteAllBytes(Path.Combine(folder, $"f{shot++:0000}.jpg"), read.EncodeToJPG(80));
            }
            frame++;
        }
        File.WriteAllText(Path.Combine(folder, "frames.csv"), rows.ToString());
        full.Release();
        small.Release();
        Object.Destroy(full);
        Object.Destroy(small);
        Object.Destroy(read);
    }

    static void Read(RenderTexture from, Texture2D into)
    {
        var was = RenderTexture.active;
        RenderTexture.active = from;
        into.ReadPixels(new Rect(0, 0, w, h), 0, 0);
        RenderTexture.active = was;
    }

    static string Row(int frame, float t, NativeArray<byte> px)
    {
        var sea = SeaInScene.Handed.InScene;
        return string.Format(CultureInfo.InvariantCulture, "{0},{1:0.0000},{2:0.00},{3:0.00},{4:0.00},{5:0.00},{6:0.000},{7:0.00},{8:0.00},{9},{10:0.000}",
            frame, t, GameClock.FrameTookSeconds * 1000f, Patch(px, 300, 20, 460, 70), Patch(px, 300, 100, 460, 125), Patch(px, 300, 210, 460, 260),
            GameClock.Now, sea != null ? sea.Origin.x : 0.0, sea != null ? sea.Origin.z : 0.0, sea != null ? sea.Waves.drawn : 0, sea != null ? sea.Waves.SignificantHeight : 0f);
    }

    static float Patch(NativeArray<byte> px, int x0, int y0, int x1, int y1)
    {
        long sum = 0;
        for (int y = y0; y < y1; y++)
            for (int x = x0; x < x1; x++) { int i = (y * w + x) * 3; sum += px[i] + px[i + 1] + px[i + 2]; }
        return sum / (3f * (x1 - x0) * (y1 - y0));
    }

    static void Upright(NativeArray<byte> px, int w, int h)
    {
        int row = w * 3;
        for (int y = 0; y < h / 2; y++)
        {
            int a = y * row, b = (h - 1 - y) * row;
            for (int i = 0; i < row; i++) (px[a + i], px[b + i]) = (px[b + i], px[a + i]);
        }
    }
}
