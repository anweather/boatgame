using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

// The kit's paintings as textures (#1708). Painting one from its numbers and pressing it small holds a frame for a tenth of a second to a whole one, and painting all of them as the game woke took 34 s of every start: so the
// build carries them finished (StreamingAssets/Paintings) and one is read when the first wall that wears it is drawn. The wall has the painting's mean at once; the picture is read off the main thread and handed to the graphics
// card one a frame. A painting there is no file of is painted and pressed on a worker (PaintingPacked), the wall in the mean until it is there, and kept beside the game under the print of the code that painted it. -paint-files paints every one of them into that folder, for the tool. The four sheets the cut leaves of home are cut from (LeafSheet) are kept the same way: painting them on every core took every start three seconds.
public static class PaintingKept
{
    public const string Flag = "-paint-files", CacheOff = "-no-island-cache";

    sealed class Places
    {
        public readonly string shipped = Path.Combine(Application.streamingAssetsPath, PaintingFile.FolderName), own = Beside();
        public int filled = -1;
    }

    static readonly Lazy<Places> places = new(() => new Places());

    public static string Own => places.Value.own;

    public static string Code => typeof(KitPaintings).Assembly.ManifestModule.ModuleVersionId.ToString("N");

    static string Beside()
    {
        if (CommandLine.Has(CacheOff)) return null;
        string beside = Path.GetDirectoryName(Application.dataPath);
        string kept = Application.isEditor ? Path.Combine(beside, "Builds", "island-cache")
            : Path.Combine(Application.platform == RuntimePlatform.OSXPlayer ? Application.temporaryCachePath : beside, "IslandCache");
        return Path.Combine(kept, "paintings", Code);
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Known()
    {
        string own = places.Value.own;
        if (!CommandLine.Has(Flag) || own == null) return;
        float from = GameClock.RealSeconds;
        long bytes = 0;
        var all = Everyone().ToList();
        foreach (var p in all)
        {
            var made = Painted(p, KitDrawn.MeanSide, out byte[] picture, out var file);
            Write(Path.Combine(own, PaintingFile.NameOf(p)), file, picture);
            bytes += picture.Length;
            UnityEngine.Object.Destroy(made);
        }
        for (int k = 0; k < CutLeaves.Sheets; k++) bytes += SheetPainted(Path.Combine(own, SheetName(k)), k).Length;
        string said = string.Format(System.Globalization.CultureInfo.InvariantCulture, "PAINTINGS {0} made, {1:0.0} MB, in {2:0} s, in {3}", all.Count + CutLeaves.Sheets, bytes / 1048576f, GameClock.RealSeconds - from, own);
        File.WriteAllText(Path.Combine(own, PaintingFile.ListName), said);
        Debug.Log(said);
        Application.Quit();
    }

    static IEnumerable<KitPainting> Everyone() => KitPaintings.All.Concat(KitGrain.Stuffs.Select(KitGrain.TonesOf));

    static string SheetName(int which) => PaintingFile.NameOf("cut-leaves-" + which, SprayPaint.Wide, SprayPaint.High);

    public static Task<byte[]> LeafSheet(int which)
    {
        string name = SheetName(which), own = places.Value.own;
        if (FileOf(name) is { } path && Opened(path, SprayPaint.Wide, SprayPaint.High, out var file) && file.bytes == BlockPacked.Bytes(SprayPaint.Wide, SprayPaint.High, SprayPaint.Mips))
            return LowWork.First(() => Body(path, file) ?? SheetPainted(null, which));
        Debug.Log($"PAINTINGS there is no file of {name}: painted now, on every core");
        return LowWork.Run(() => SheetPainted(own == null ? null : Path.Combine(own, name), which));
    }

    static byte[] SheetPainted(string into, int which)
    {
        var picture = BlockPacked.Packed(SprayPaint.Sheet(which), SprayPaint.Wide, SprayPaint.High);
        SprayPaint.LetGo(which);
        if (into != null) Write(into, new PaintingFile(SprayPaint.Wide, SprayPaint.High, (int)TextureFormat.DXT5, picture.Length, Color.black), picture);
        return picture;
    }

    static string FileOf(KitPainting p) => FileOf(PaintingFile.NameOf(p));

    static string FileOf(string name)
    {
        var at = places.Value;
        string shipped = Path.Combine(at.shipped, name);
        if (File.Exists(shipped)) return shipped;
        if (at.own == null) return null;
        string own = Path.Combine(at.own, name);
        return File.Exists(own) ? own : null;
    }

    public static bool Has(string look) => KitPaintings.Of(look) is { } p && FileOf(p) != null;

    public static Texture2D Of(KitPainting p, int side)
    {
        if (FileOf(p) is { } path && Opened(path, p.width, p.height, out var file)) return Read(p, path, file, side);
        if (Application.isPlaying) return Later(p, side);
        var made = Painted(p, side, out byte[] picture, out var kept);
        if (places.Value.own is { } own) Task.Run(() => Write(Path.Combine(own, PaintingFile.NameOf(p)), kept, picture));
        return made;
    }

    static Texture2D Later(KitPainting p, int side)
    {
        string own = places.Value.own;
        var file = new PaintingFile(p.width, p.height, (int)TextureFormat.DXT1, BlockPacked.Bytes(p.width, p.height, PaintingPacked.Levels(p.width, p.height), true), PaintingPacked.Mean);
        var picture = Plain(p, file, side);
        Fill(picture, file, LowWork.Run(() =>
        {
            var body = PaintingPacked.Of(p);
            if (own != null) Write(Path.Combine(own, PaintingFile.NameOf(p)), file, body);
            return body;
        }));
        return picture;
    }

    static bool Opened(string path, int width, int height, out PaintingFile file)
    {
        try
        {
            using var from = File.OpenRead(path);
            return PaintingFile.Head(from, width, height, out file);
        }
        catch (IOException)
        {
            file = default;
            return false;
        }
    }

    static Texture2D Plain(KitPainting p, PaintingFile file, int side)
    {
        const int Wide = 4;
        var picture = new Texture2D(Wide, Wide, TextureFormat.RGB24, false) { name = p.name, wrapMode = TextureWrapMode.Repeat, anisoLevel = 8 };
        picture.SetPixels(Enumerable.Repeat(file.mean.gamma, Wide * Wide).ToArray());
        picture.Apply(false);
        StandInLooks.Known(picture, side, file.mean);
        return picture;
    }

    static Texture2D Read(KitPainting p, string path, PaintingFile file, int side)
    {
        var picture = Plain(p, file, side);
        if (Application.isPlaying) Fill(picture, file, Task.Run(() => Body(path, file)));
        else Filled(picture, file, Body(path, file));
        return picture;
    }

    static async void Fill(Texture2D picture, PaintingFile file, Task<byte[]> coming)
    {
        byte[] body = await coming;
        while (places.Value.filled == GameClock.Frame) await Task.Yield();
        if (picture == null || body == null) return;
        places.Value.filled = GameClock.Frame;
        Filled(picture, file, body);
    }

    static byte[] Body(string path, PaintingFile file)
    {
        try
        {
            using var from = File.OpenRead(path);
            from.Seek(PaintingFile.HeadBytes, SeekOrigin.Begin);
            var body = new byte[file.bytes];
            for (int got = 0, n; got < body.Length; got += n)
                if ((n = from.Read(body, got, body.Length - got)) == 0) return null;
            return body;
        }
        catch (IOException)
        {
            return null;
        }
    }

    static void Filled(Texture2D picture, PaintingFile file, byte[] body)
    {
        if (body == null) return;
        picture.Reinitialize(file.width, file.height, (TextureFormat)file.format, true);
        picture.LoadRawTextureData(body);
        picture.Apply(false, true);
    }

    static Texture2D Painted(KitPainting p, int side, out byte[] picture, out PaintingFile file)
    {
        var made = new Texture2D(p.width, p.height, TextureFormat.RGB24, true) { name = p.name, wrapMode = TextureWrapMode.Repeat, anisoLevel = 8 };
        made.SetPixels(p.Pixels());
        made.Apply(true);
        made.Compress(true);
        picture = made.GetRawTextureData();
        file = new PaintingFile(p.width, p.height, (int)made.format, picture.Length, StandInLooks.MeanOf(made, side));
        return made;
    }

    static void Write(string path, PaintingFile file, byte[] picture)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            string part = path + ".part";
            using (var to = File.Create(part)) file.Write(to, picture);
            File.Delete(path);
            File.Move(part, path);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            Debug.Log("PAINTINGS could not be kept: " + e.Message);
        }
    }
}
