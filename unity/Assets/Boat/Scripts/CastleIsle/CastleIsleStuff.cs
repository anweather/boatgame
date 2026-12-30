using UnityEngine;

// What the castle island's built things are made of (#1823), by number as each corner carries it, with the colour it is given unless told otherwise. Colours are as painted (gamma); docs/research/looks/the-castle-island/README.md says which look of the building kit each stands for.
public enum CastleIsleStuff { Plaster, Stone, Tile, Wood, Lacquer, Gold, Mat, Paper, Cloth, Boards, Earth, Thatch, Edge, Rope, Bronze, Painted, Rock, Water, Moss, Fall, Ridge, Field, Bank, Block }

public static class CastleColours
{
    public static readonly Color White = C(0xEFEAE0), Granite = C(0xA9A297), Slate = C(0x5D636B), Ridge = C(0x6E747A), Cedar = C(0x6B4A33), Dark = C(0x2E2620), Red = C(0xC23A22), RedDeep = C(0x9C2A1B), Gold = C(0xD09A36), Cord = C(0xC9B277), Roof = C(0x8E7A58), Mat = C(0xB9B57C), Paper = C(0xF6E9C8), Banner = C(0xB8281E), Clay = C(0xB59468), Bronze = C(0x5E6B58), Pale = C(0xB79B74), Brown = C(0x5A463A), Lead = C(0x3B3F45), Lime = C(0xD9D4C8);

    static Color C(int hex) => new((hex >> 16) / 255f, ((hex >> 8) & 255) / 255f, (hex & 255) / 255f, 1f);
}
