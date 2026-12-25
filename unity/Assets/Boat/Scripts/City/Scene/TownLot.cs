using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Many of a kept town's looks in one draw, as the town in the caps has them (TownLot): looks of one sheen under one light laid as one shape, each corner knowing its look's place in the town's palette (kept in the file by name), so a street is drawn in tens of draws and not hundreds; a woven look, and a skin with its own painting, keeps a draw of its own.
public sealed class TownLot
{
    public const string Matt = "Earth", Sheen = "Shell", Wet = "Resin";
    public const int MostLooks = 256;

    public readonly KitMesh.Skin shape;
    public readonly List<byte> colours = new();

    public TownLot(KitMesh.Skin shape) => this.shape = shape;

    public static string PaintOf(string look) => KitMesh.PaintOf(look) is var p && (p == Sheen || p == Wet) ? p : Matt;

    public static bool Woven(string look) => KitMesh.Outdoors(look) is CityLooks.Plait or CityLooks.OldPlait;

    static string Lit(string look) => look.EndsWith(KitMesh.Indoors) ? KitMesh.ShadeOf(look).ToString(System.Globalization.CultureInfo.InvariantCulture) : KitMesh.IsSheltered(look) ? KitMesh.Sheltered : "";

    public static List<TownLot> Merged(IEnumerable<KitMesh.Skin> skins, List<string> looks, bool apart = true)
    {
        var lots = new List<TownLot>();
        foreach (var group in skins.GroupBy(s => !apart ? "" : Woven(s.look) ? s.look : PaintOf(s.look) + "|" + Lit(s.look)))
        {
            var all = group.ToList();
            var lot = new TownLot(new KitMesh.Skin(all[0].look, null, all[0].cell));
            lots.Add(lot);
            bool woven = apart && Woven(all[0].look);
            var soft = new List<int>();
            foreach (var s in all)
            {
                int first = lot.shape.vertices.Count, till = s.soft.Count > 0 ? s.soft[0].from : s.triangles.Count;
                lot.shape.vertices.AddRange(s.vertices);
                lot.shape.normals.AddRange(s.normals);
                for (int t = 0; t < s.triangles.Count; t++) (t < till ? lot.shape.triangles : soft).Add(first + s.triangles[t]);
                if (!woven) lot.colours.AddRange(Enumerable.Repeat(IndexOf(looks, KitMesh.Outdoors(s.look)), s.vertices.Count));
            }
            if (soft.Count == 0) continue;
            lot.shape.soft.Add((lot.shape.triangles.Count, lot.shape.triangles.Count + soft.Count));
            lot.shape.triangles.AddRange(soft);
        }
        return lots;
    }

    static byte IndexOf(List<string> looks, string look)
    {
        int i = looks.IndexOf(look);
        if (i >= 0) return (byte)i;
        if (looks.Count >= MostLooks) throw new System.InvalidOperationException("the town has more looks than its palette holds");
        looks.Add(look);
        return (byte)(looks.Count - 1);
    }
}
