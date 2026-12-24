using System.Collections.Generic;
using UnityEngine;

// One painted material standing for all its tints on things with no paint coordinates of their own (#1647, KitTogether): such a thing shows only the first dot of the paint's picture times its tint, so a row of those products as the picture, a dot a tint, paints them all in one draw, each exactly as its own material would.
public sealed class ColourTable
{
    public const int Most = 256;

    static readonly int MapId = Shader.PropertyToID("_BaseMap"), TintId = Shader.PropertyToID("_BaseColor");

    readonly Texture2D colours;
    readonly Color dot;
    readonly Dictionary<string, int> places = new();

    public readonly Material look;

    public ColourTable(Material from, string name)
    {
        dot = StandInLooks.FirstDot(from.GetTexture(MapId), from.GetTextureOffset(MapId));
        colours = new Texture2D(Most, 1, TextureFormat.RGBAFloat, false, true) { name = "Colours over " + from.name, filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.DontSave };
        look = new Material(from) { name = name, hideFlags = HideFlags.DontSave };
        look.SetTexture(MapId, colours);
        look.SetTextureScale(MapId, Vector2.one);
        look.SetTextureOffset(MapId, Vector2.zero);
        look.SetColor(TintId, Color.white);
    }

    public Vector2 At(string tint, Material tinted)
    {
        if (!places.TryGetValue(tint, out int i))
        {
            i = places[tint] = places.Count;
            if (i >= Most) throw new System.InvalidOperationException($"more than {Most} tints over {look.name}");
            var c = tinted.GetColor(TintId).linear;
            colours.SetPixel(i, 0, new Color(c.r * dot.r, c.g * dot.g, c.b * dot.b, c.a * dot.a));
            colours.Apply(false);
        }
        return new Vector2((i + 0.5f) / Most, 0.5f);
    }
}
