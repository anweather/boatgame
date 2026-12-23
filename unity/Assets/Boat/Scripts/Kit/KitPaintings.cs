using System;
using System.Collections.Generic;
using UnityEngine;

// The kit's painted looks: a look whose skin carries where on a painting each of its points lies, and the painting it is laid with, drawn from numbers (a ship's side with its planks, seams, wear and iron: HullPaint). A look is painted by one line in the table here; KitDrawn and the kit bench lay whatever the table says, and KitThin carries the places on the painting through every level, so a painted thing is one closed skin near and far and its colour at a distance is its painting's own mean. A painting repeats both ways; past its own distance (until) its look is laid in its mean colour alone (KitMesh.Afar), with what is not painted.
public sealed class KitPainting
{
    public readonly string name;
    public readonly int width, height;
    public readonly float until;
    readonly Func<float, float, Color> at;
    Color? mean;

    public KitPainting(string name, int width, int height, Func<float, float, Color> at, float until = float.MaxValue)
    {
        this.until = until;
        this.name = name;
        this.width = width;
        this.height = height;
        this.at = at;
    }

    public Color At(float u, float v) => at(u - Mathf.Floor(u), v - Mathf.Floor(v));

    public Color[] Pixels()
    {
        var pixels = new Color[width * height];
        System.Threading.Tasks.Parallel.For(0, height, y =>
        {
            for (int x = 0; x < width; x++) pixels[y * width + x] = at((x + 0.5f) / width, (y + 0.5f) / height);
        });
        return pixels;
    }

    const int Sampled = 4;

    public Color Mean
    {
        get
        {
            if (mean is { } known) return known;
            var sum = Vector3.zero;
            int count = 0;
            for (int y = Sampled / 2; y < height; y += Sampled)
                for (int x = Sampled / 2; x < width; x += Sampled)
                {
                    var c = at((x + 0.5f) / width, (y + 0.5f) / height).linear;
                    sum += new Vector3(c.r, c.g, c.b);
                    count++;
                }
            sum *= 1f / count;
            mean = new Color(sum.x, sum.y, sum.z, 1f).gamma;
            return mean.Value;
        }
    }
}

public static class KitPaintings
{
    static readonly Dictionary<string, KitPainting> byLook = new()
    {
        { CityLooks.HullSkinTar, HullPaint.Side("hull-tarred", RigShapes.Tar) },
        { CityLooks.HullSkinOldTar, HullPaint.Side("hull-old-tar", RigShapes.OldTar) },
        { CityLooks.HullSkinBrown, HullPaint.Side("hull-brown", RigShapes.Brown) },
        { CityLooks.HullSkinBleached, HullPaint.Side("hull-bleached", RigShapes.Bleached) },
        { CityLooks.DeckSkin, HullPaint.Deck("ship-deck") },
        { CityLooks.StreetSkin, StreetPaint.Boards("street-boards") },
        { CityLooks.CaskSkin, StreetPaint.Cask("cask", RigShapes.Plank, RigShapes.OldPlank) },
        { CityLooks.CaskSkinDark, StreetPaint.Cask("cask-dark", RigShapes.Brown, RigShapes.OldTar) },
        { CityLooks.RopeSkin, StreetPaint.Rope("rope") },
        { CityLooks.LampPanes, StreetPaint.Panes("lamp-panes") },
    };

    public static IEnumerable<string> Looks => byLook.Keys;

    public static int Draws(IEnumerable<KitMesh.Skin> skins)
    {
        int painted = 0, plain = 0;
        foreach (var k in skins)
            if (Of(k.look) != null) painted++;
            else plain = 1;
        return painted + plain;
    }

    public static string SeenFrom(string look, float away) => Of(look) is { } p && away >= p.until ? look + KitMesh.Afar : look;

    public static KitPainting Of(string look) => byLook.TryGetValue(KitMesh.Outdoors(look), out var painting) ? painting : null;
}
