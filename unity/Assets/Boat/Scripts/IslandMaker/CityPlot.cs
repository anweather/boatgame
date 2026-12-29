using System.Collections.Generic;
using UnityEngine;

// A plot in a city: the building on it, its ground, its front on a street, who lives there and how it stands in the town.
public sealed class CityPlot
{
    public BuildingType type;
    public CityZone zone;
    public Standing standing;
    public Vector2 at, front;
    public float width, depth, floor;
    public float beside = float.MinValue, doorAside;
    public PlotSides seen;
    public string quarter, name, sign;
    public int form = -1, side, dwellers, storeys;
    public int[] households;
    public bool filled, onBoards, onPoles, underACap, mirrored, fallback, byYard, row, lifted;
    public CityStreet street;
    public string use;

    public bool Open => type.open;

    public Vector2 Side => new Vector2(front.y, -front.x);

    public Vector2 Door => at + (front.sqrMagnitude > 1e-6f ? front.normalized : Vector2.up) * (depth * 0.5f) + Side * doorAside;

    public Vector2 Building => at + front * (depth * 0.5f - BuildingDepth * 0.5f);

    public HouseForm Form => form >= 0 && type.forms != null && form < type.forms.Length ? type.forms[form] : null;

    public float BuildingWidth => filled ? width : Mathf.Min(Form?.width ?? type.width, width);

    public float BuildingDepth => filled ? depth : Mathf.Min(Form?.depth ?? type.depth, depth);

    public IEnumerable<Vector2> Points(float step, bool building = false)
    {
        float w = building ? BuildingWidth : width, d = building ? BuildingDepth : depth;
        var c = building ? Building : at;
        int nw = Mathf.Max(1, Mathf.CeilToInt(w / step)), nd = Mathf.Max(1, Mathf.CeilToInt(d / step));
        for (int j = 0; j <= nd; j++)
            for (int i = 0; i <= nw; i++) yield return c + Side * (w * (i / (float)nw - 0.5f)) + front * (d * (j / (float)nd - 0.5f));
    }
}
