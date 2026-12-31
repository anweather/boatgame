// The inside of the ship made as a home as the light is laid into it (LaidLight): her hull, decks and rooms as she is laid out (ShipLaid), what lets light through left out, in her own frame, so that the box goes where she goes. Her rooms are the same in every game until a city has given her something: that light is laid beforehand (Resources/ShipLight/new.bytes, by core/Experiments/E0647, light), with a mark of what it was laid from for a test; after that it is worked out once for each thing she is given and kept on the disk (LightKept).
using System;
using System.IO;
using UnityEngine;

public static class ShipMadeDark
{
    public const float Cell = 0.3f, Around = 0.6f, Lap = 0.15f;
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
        return place;
    }

    static bool Within(Vector3 p) => Array.Exists(new[] { p, p + Vector3.up * Lap, p + Vector3.down * Lap }, q => ShipRooms.Within(ShipRooms.RoomOf(q), q));

    public static DarkAsk Asked(ShipDress d) => new() { place = Place(d), low = Low, high = High, cell = Cell, most = Most, indoors = Within };

    public static DarkBox Laid(ShipDress d) => Asked(d).Lay();

    public const string Folder = "ShipLight", File = "new";
    const int Sign = 0x314C5348;

    public static ShipDress New => new ShipStory().Dress();

    public static bool SameInEveryGame(ShipDress d) => d.age == ShipAge.New && d.played && !d.wedge && d.stage == ShipStage.SailsAndName;

    public static byte[] Write()
    {
        var ask = Asked(New);
        var to = new MemoryStream();
        using var w = new BinaryWriter(to);
        w.Write(Sign);
        foreach (float m in DarkBoxKept.Mark(ask.place)) w.Write(m);
        DarkBoxKept.Put(w, ask.Lay());
        return to.ToArray();
    }

    public static (float[] mark, DarkBox box) Read(byte[] file)
    {
        using var r = new BinaryReader(new MemoryStream(file));
        if (r.ReadInt32() != Sign) throw new FormatException("not the light of the ship's rooms");
        var mark = new float[DarkBoxKept.MarkLong];
        for (int k = 0; k < mark.Length; k++) mark[k] = r.ReadSingle();
        return (mark, DarkBoxKept.Take(r));
    }

    public static DarkBox Box(ShipDress d, byte[] shipped) => shipped != null && SameInEveryGame(d) ? Read(shipped).box : LightKept.Of(Asked(d));
}
