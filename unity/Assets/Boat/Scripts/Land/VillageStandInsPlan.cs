using UnityEngine;

// The village's stand-ins as plain sums (F50, R47, from VillageStandIns): a merged shape moved into the stand-ins' own frame, how a part's box is squared into the plain level by its shape's name (a prism, a box or kept whole), and the three levels' shares of the screen for the view's field and the quality's bias.
public static class VillageStandInsPlan
{
    public enum Squaring { Small, Round, Box, Kept }

    public static VillageLevels.Shape Local(VillageLevels.Shape world, Matrix4x4 toLocal)
    {
        var local = new VillageLevels.Shape();
        for (int i = 0; i < world.vertices.Count; i++)
        {
            local.vertices.Add(toLocal.MultiplyPoint3x4(world.vertices[i]));
            local.normals.Add(toLocal.MultiplyVector(world.normals[i]).normalized);
            local.uvs.Add(world.uvs[i]);
        }
        local.triangles.AddRange(world.triangles);
        return local;
    }

    public static Squaring Squared(string mesh, Vector3 extents, Vector3 center, Matrix4x4 at, VillageLevels.Shape into)
    {
        var x = at.MultiplyVector(new Vector3(extents.x, 0f, 0f));
        var y = at.MultiplyVector(new Vector3(0f, extents.y, 0f));
        var z = at.MultiplyVector(new Vector3(0f, 0f, extents.z));
        if (!VillageLevels.Kept(new Vector3(x.magnitude, y.magnitude, z.magnitude) * 2f)) return Squaring.Small;
        var centre = at.MultiplyPoint3x4(center);
        switch (mesh)
        {
            case "Cylinder":
                into.Round(centre - y, centre + y, x, z, VillageLevels.SidesFor(Mathf.Max(x.magnitude, z.magnitude)));
                return Squaring.Round;
            case "Cube":
            case "Sphere":
                into.Box(centre, x, y, z);
                return Squaring.Box;
            default:
                return Squaring.Kept;
        }
    }

    public static void Levels(float size, float fov, float bias, bool low, out float wholeTo, out float plainTo, out float blockTo)
    {
        wholeTo = VillageLevels.Share(size, StandIns.To(VillageLevels.WholeTo, low), fov, bias);
        plainTo = Mathf.Min(VillageLevels.Share(size, StandIns.To(VillageLevels.PlainTo, low), fov, bias), wholeTo * VillageLevels.Below);
        blockTo = Mathf.Min(VillageLevels.Share(size, VillageLevels.BlockTo, fov, bias), plainTo * VillageLevels.Below);
    }
}
