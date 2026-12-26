using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Each kind of tree at each of its levels at the same place, light and distance (#1766, tools/look/trees-alike.py): started by "-tree-measure <folder>" with -views, it stands one tree before the eye of every view at its line, at half and at twice it, and takes the same piece of the picture with each level and with none.
public static class TreeMeasured
{
    public const string Flag = "-tree-measure";

    static readonly IslandPlant[] Kinds = { IslandPlant.Candlenut, IslandPlant.HillTree, IslandPlant.Breadfruit, IslandPlant.ButtressTree, IslandPlant.Ironwood, IslandPlant.Pandanus, IslandPlant.Bamboo, IslandPlant.TreeFern };
    static readonly float[] Shares = { 0.5f, 1f, 2f };

    public static string Folder
    {
        get
        {
            var args = CommandLine.Given;
            int at = System.Array.IndexOf(args, Flag);
            return at >= 0 && at + 1 < args.Length ? args[at + 1] : null;
        }
    }

    public static IEnumerator Take(string folder, string view)
    {
        Directory.CreateDirectory(folder);
        while (IslandPlantStand.Worn == null) yield return null;
        var cam = Camera.main;
        bool held = GameClock.Held;
        GameClock.Hold(true);
        foreach (var (kind, shape) in EachShape())
        {
            float line = TreeLevels.OwnFar(IslandPlantStand.ShapesOf(IslandPlantStand.Slot(kind, shape))[1].verts.ConvertAll(v => v.y).ToArray().Max());
            foreach (float share in Shares) yield return Stood(cam, folder, $"{view}_{kind}-{shape}_{Said(share)}", kind, shape, line * share, false);
            yield return Stood(cam, folder, $"{view}_{kind}-{shape}_shade", kind, shape, 40f, false, Near);
            if (shape == 0)
                for (int k = 0; k < Steps; k++) yield return Stood(cam, folder, $"{view}_{kind}-{shape}_step{k}", kind, shape, line * (1f + TreeLevels.OwnWide * k / (Steps - 1f)), true);
        }
        GameClock.Hold(held);
        Debug.Log($"TREES {TreePictures.Taken} pictures held, {TreePictures.Bytes / 1048576f:F1} MB, {Sheeted.Waiting} sheets still being packed");
    }

    static IEnumerable<(IslandPlant kind, int shape)> EachShape()
    {
        foreach (var kind in Kinds)
            for (int shape = 0; shape < IslandPlantShapes.ShapesOf(kind); shape++) yield return (kind, shape);
    }

    const int Steps = 8;

    static string Said(float share) => share.ToString(System.Globalization.CultureInfo.InvariantCulture);

    static readonly (IslandPlantStand.Forced level, string name)[] Each = { (IslandPlantStand.Forced.No, "None"), (IslandPlantStand.Forced.Low, "Low"), (IslandPlantStand.Forced.OldFar, "OldFar"), (IslandPlantStand.Forced.Picture, "Picture") }, Near = { (IslandPlantStand.Forced.No, "None"), (IslandPlantStand.Forced.Low, "Low"), (IslandPlantStand.Forced.Unshaded, "Bare"), (IslandPlantStand.Forced.Unshaded, "Crown") }, Own = { (IslandPlantStand.Forced.No, "Own") };

    static IEnumerator Stood(Camera cam, string folder, string name, IslandPlant kind, int shape, float metres, bool own, (IslandPlantStand.Forced level, string name)[] each = null)
    {
        float tall = IslandPlantStand.ShapesOf(IslandPlantStand.Slot(kind, shape))[1].verts.ConvertAll(v => v.y).ToArray().Max();
        var foot = cam.transform.position + cam.transform.forward * metres - Vector3.up * (tall * 0.5f);
        var laid = IslandPlantStand.Lay(new List<PlantedPiece> { new() { kind = kind, shape = (byte)shape, at = foot, up = Vector3.up, turn = 20f, size = 1f, high = 1f } });
        foreach (var _ in IslandPlantStand.MeshesInParts(laid, double.MaxValue)) { }
        var stand = new IslandPlantStand(IslandPlan.Home(0), laid, IslandPlantStand.Worn) { spread = 0f };
        int half = Mathf.CeilToInt(0.62f * Mathf.Max(tall, 10f) / (metres * 2f * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad)) * Screen.height);
        foreach (var (level, said) in own ? Own : each ?? Each)
        {
            if (each != null) TreePictures.Shades(0f, said == "Crown" ? 1f : 0f);
            stand.forced = level;
            for (int k = 0; k < 3; k++)
            {
                if (own || level != IslandPlantStand.Forced.No) stand.Draw(cam);
                if (k == 2) ViewTaker.DrawOffScreen();
                else yield return null;
            }
            yield return new WaitForEndOfFrame();
            Piece(cam.targetTexture, half, Path.Combine(folder, name + "_" + said + ".png"));
            cam.targetTexture = null;
            yield return null;
        }
        TreePictures.Shades(1f);
        stand.Release();
    }

    static float Max(this float[] all)
    {
        float most = float.MinValue;
        foreach (float a in all) most = Mathf.Max(most, a);
        return most;
    }

    static void Piece(RenderTexture from, int half, string path)
    {
        var flat = RenderTexture.GetTemporary(from.width, from.height, 0, RenderTextureFormat.ARGB32);
        Graphics.Blit(from, flat);
        half = Mathf.Min(half, from.height / 2);
        var read = new Texture2D(half * 2, half * 2, TextureFormat.RGB24, false);
        var was = RenderTexture.active;
        RenderTexture.active = flat;
        read.ReadPixels(new Rect(from.width / 2 - half, from.height / 2 - half, half * 2, half * 2), 0, 0);
        RenderTexture.active = was;
        File.WriteAllBytes(path, read.EncodeToPNG());
        Object.Destroy(read);
        RenderTexture.ReleaseTemporary(flat);
    }
}
