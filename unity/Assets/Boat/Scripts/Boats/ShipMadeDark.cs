// The inside of the ship made as a home as the light is laid into it (LaidLight): her hull, decks and rooms as she is laid out (ShipLaid), what lets light through left out, in her own frame, so that the box goes where she goes. Her rooms and her lower deck are lived in, and lit to work in by day; the hold under them keeps its dark.
using UnityEngine;

public static class ShipMadeDark
{
    public const float Cell = 0.3f, Around = 0.6f, Lap = 0.15f, Water = 0.3f;
    public const int Most = 130000;
    static readonly Vector3 Oak = new(0.36f, 0.26f, 0.17f);
    static readonly Vector3 Low = new(-ShipPlan.Breadth * 0.5f - Around, -5f, -14f), High = new(ShipPlan.Breadth * 0.5f + Around, 5f, 14f);

    public static LaidPlace Place(ShipDress d)
    {
        var shapes = new LaidShapes();
        foreach (var p in ShipLaid.Of(d).parts.FindAll(p => !p.far && !p.shut && !p.turns && !p.sail && !p.flies && p.mast < 0))
            foreach (var k in p.skins.FindAll(k => k.look != CityLooks.WarmPane && k.look != CityLooks.FireGlass && k.look != CityLooks.Opening)) shapes.Add(k.vertices, k.normals, k.triangles, Oak);
        var place = shapes.Place(96, 60f);
        foreach (var w in ShipRooms.Ways) place.Open(w.at, w.outward, w.wide, w.high);
        foreach (var o in ShipPlan.SternWindows) place.Open(o.middle, Vector3.back, o.wide, o.high);
        place.indoors = Within;
        (place.sunlit, place.dayBounces) = (Water, 4);
        return place;
    }

    static bool Within(Vector3 p) => System.Array.Exists(new[] { p, p + Vector3.up * Lap, p + Vector3.down * Lap }, q => ShipRooms.Within(ShipRooms.RoomOf(q), q));

    public static DarkBox Laid(ShipDress d) => new(Low, High, Cell, Most, new LaidLight(Place(d)), null, Within, p => p.y > ShipPlan.LowerDeck);
}
