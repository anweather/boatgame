// Which of a recipe's skins can be one draw (#1647): a skin with no paint coordinates is one plain colour, the first dot of its paint's picture tinted by its look, so all of one paint that let as much light through, wet alike and stand as much indoors differ by a colour alone, and a small table of colours (KitDrawn) paints them all in one draw, each dot what it was. A plaited, painted or missing look keeps a draw of its own.
using System;
using System.Collections.Generic;

public static class KitTogether
{
    public readonly struct Key : IEquatable<Key>
    {
        public readonly string paint;
        public readonly float lets, porous, shine;
        public readonly bool indoors;

        public Key(string look, bool rainy)
        {
            paint = KitMesh.PaintOf(look);
            lets = KitLeaves.Lets(look);
            var stuff = rainy ? KitWetLooks.Of(look) : null;
            porous = stuff?.porous ?? 0f;
            shine = stuff?.shine ?? 0f;
            indoors = look.EndsWith(KitMesh.Indoors);
        }

        public bool Equals(Key o) => paint == o.paint && lets == o.lets && porous == o.porous && shine == o.shine && indoors == o.indoors;

        public override bool Equals(object o) => o is Key k && Equals(k);

        public override int GetHashCode() => HashCode.Combine(paint, lets, porous, shine, indoors);
    }

    public sealed class Group
    {
        public Key key;
        public readonly List<KitMesh.Skin> skins = new();

        public string Look => skins[0].look;
    }

    static string LitAs(string look)
    {
        if (look.EndsWith(KitMesh.Indoors)) return KitMesh.ShadeOf(look) >= KitMesh.NearShade ? "near" : KitMesh.ShadeOf(look) >= KitMesh.FarShade ? "far" : "farthest";
        return look is CityLooks.Limewash or CityLooks.OldLimewash or CityLooks.Cob ? "washed" : look == CityLooks.Lining || KitMesh.IsSheltered(look) ? "sheltered" : "open";
    }

    public static bool Plain(KitMesh.Skin k) => !k.Painted && k.look != CityLooks.Missing && KitPaintings.Of(k.look) == null && !Plaited(k.look);

    static bool Plaited(string look) => KitMesh.Outdoors(look) is CityLooks.Plait or CityLooks.OldPlait;

    public static List<Group> Of(IEnumerable<KitMesh.Skin> skins, bool rainy)
    {
        var groups = new List<Group>();
        var by = new Dictionary<(Key, string), Group>();
        foreach (var k in skins)
        {
            if (k.vertices.Count == 0) continue;
            if (!Plain(k))
            {
                groups.Add(new Group { skins = { k } });
                continue;
            }
            var key = new Key(k.look, rainy);
            if (!by.TryGetValue((key, LitAs(k.look)), out var group))
            {
                by[(key, LitAs(k.look))] = group = new Group { key = key };
                groups.Add(group);
            }
            group.skins.Add(k);
        }
        return groups;
    }

    public static string SharedAs(string look)
    {
        string bare = KitMesh.Outdoors(look);
        return CityLooks.Of(KitMesh.Unworn(bare))?.DrawnWith is { } with ? with + look.Substring(bare.Length) : look;
    }

    public static List<List<KitMesh.Skin>> Shared(IEnumerable<KitMesh.Skin> skins)
    {
        var groups = new List<List<KitMesh.Skin>>();
        var by = new Dictionary<string, List<KitMesh.Skin>>();
        foreach (var k in skins)
        {
            if (k.vertices.Count == 0) continue;
            string shared = SharedAs(k.look);
            if (!KitEven.Is(k) || !by.TryGetValue(shared, out var group))
            {
                groups.Add(group = new List<KitMesh.Skin>());
                if (KitEven.Is(k)) by[shared] = group;
            }
            group.Add(k);
        }
        return groups;
    }

    public static string DrawnIn(string look) => look.EndsWith(KitMesh.Indoors) ? KitMesh.IndoorLook(look, 0f) : look;
}
