// A great city's night look (C111; the study docs/design/studies/city-kind/, round 5): the colours its night is lit in, named by the kind's night id (CityKind.night): its windows' light, its lamps' flames and their light, its lamps and fires as the skyline shows them from the sea, and the lit wisp over a smoke hole. Plain colours, no hours: a city's hours are its people's day. A town's own night (#1671) has its rows of lights besides (rows, NightRow) and its windows dimmed from the sea so those stand out (farWindows).
using UnityEngine;

public sealed class NightLook
{
    public readonly string id;
    public readonly Color window, flame, light, farLamp, farFire, wisp;
    public readonly NightRow[] rows;
    public float farWindows = 1f;

    public NightLook(string id, Color window, Color flame, Color light, Color farLamp, Color farFire, Color wisp, params NightRow[] rows)
    {
        this.id = id;
        this.window = window;
        this.flame = flame;
        this.light = light;
        this.farLamp = farLamp;
        this.farFire = farFire;
        this.wisp = wisp;
        this.rows = rows;
    }
}
