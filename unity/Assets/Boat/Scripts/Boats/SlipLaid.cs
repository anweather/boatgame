using System.Collections.Generic;

// The slip laid out for the game to draw (-ship-on-the-slip, #1655), worked out on a worker: the yard round her, all of the ship that is seen from outside and what is within her, each one mesh a look, for on the slip nothing of her moves; a prop, a roller, the cradle and one plank by themselves, for the launch and for the plank that goes on while somebody watches. Outside, inside and draws stay within the ship's own budget (ShipMade.OutsideMost, InsideMost).
public sealed class SlipLaid
{
    public const string Flag = "-ship-on-the-slip";
    public const int DrawsMost = 86;

    static bool? on;

    public static bool On
    {
        get => on ??= ShipMade.On && CommandLine.Has(Flag);
        set => on = value;
    }

    public readonly KitMesh yard, ship = new(), rooms = new();

    public SlipLaid(ShipDress d, SlipLie lie, bool launching = false)
    {
        yard = KitMesh.Of(SlipYard.Laid(d, lie, launching));
        if (launching) return;
        foreach (var p in ShipMade.Pieces(d)) (p.name == ShipMade.RoomsPiece ? rooms : ship).Add(p.recipe, UnityEngine.Vector3.zero, UnityEngine.Quaternion.identity);
    }

    static KitMesh Alone(string name, System.Action<ShipWright> lay)
    {
        var w = new ShipWright(name);
        lay(w);
        return KitMesh.Of(w.r);
    }

    public static KitMesh Prop(ShipDress d, int k) => Alone("a prop", w => SlipYard.Prop(w, d, k, 0f));

    public static KitMesh Cradle() => Alone("the cradle", SlipYard.Cradle);

    public static KitMesh Roller() => Alone("a roller", w => SlipYard.Roller(w, UnityEngine.Vector3.zero, 0f));

    public static KitMesh PlankNumbered(int n)
    {
        var mesh = new KitMesh();
        foreach (var p in SlipShip.Pieces(new ShipDress { onSlip = true, played = true, stage = ShipStage.Ribs, only = n })) mesh.Add(p.recipe, UnityEngine.Vector3.zero, UnityEngine.Quaternion.identity);
        return mesh;
    }

    public static int Triangles(KitMesh m)
    {
        int n = 0;
        foreach (var k in m.skins) n += k.Triangles;
        return n;
    }

    public int Outside => Triangles(yard) + Triangles(ship);

    public int Inside => Triangles(rooms);

    public int DrawsOutside => yard.skins.Count + ship.skins.Count;
}
