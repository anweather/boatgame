using UnityEngine;
using static SaltOutdoors;

// A place laid outdoors in the white salt city: a recipe standing at its own corner and drawn in the quarter's own measures.
public sealed class SaltYard
{
    public readonly KitRecipe r;
    readonly float x, z, datum = Datum;

    public SaltYard(KitRecipe r, float datum)
    {
        this.r = r;
        this.datum = datum;
    }

    public SaltYard(string name, float x, float z, int seed)
    {
        r = new KitRecipe(SaltParts.Id, name, BuildingRole.Street, true, 1f, 1f, seed);
        this.x = x;
        this.z = z;
    }

    public Vector3 W(float wx, float y, float wz) => new(wx - x, y + datum, wz - z);

    public void Box(string look, float x0, float y0, float z0, float x1, float y1, float z1) => r.Box(look, W(x0, y0, z0), W(x1, y1, z1));

    public (KitRecipe recipe, Vector3 corner, float turn) Laid => (r, new Vector3(x, -Datum, z), 0f);
}
