using System.Collections.Generic;
using UnityEngine;

// The prints' drawing as plain lists (B94, K45): a quad laid on the ground a print, along the way it was trodden, with its uv mirrored for the left foot, its own colour and its own two times, for the footprints in the sand and for a hoof's in the moss. With corners kept, a corner's place is its print's middle and how far it stands off it goes beside, so a shader can keep a small far print from falling between the pixels.
public sealed class PrintQuads
{
    public readonly List<Vector3> verts = new(), corners = new(), normals = new();
    public readonly List<Vector2> uvs = new(), times = new();
    public readonly List<Color> colors = new();
    public readonly List<int> tris = new();
    public bool keepsCorners;

    public void Clear()
    {
        verts.Clear();
        corners.Clear();
        normals.Clear();
        uvs.Clear();
        times.Clear();
        colors.Clear();
        tris.Clear();
    }

    public void Add(Vector3 at, Vector3 forward, Vector3 up, float length, float width, float lift, bool left, Color color, Vector2 time)
    {
        var side = Vector3.Cross(up, forward).normalized * (width * 0.5f);
        var ahead = forward * (length * 0.5f);
        var middle = at + up * lift;
        int k = verts.Count;
        Corner(middle, -ahead - side);
        Corner(middle, -ahead + side);
        Corner(middle, ahead + side);
        Corner(middle, ahead - side);
        float l = left ? 1f : 0f, r = 1f - l;
        uvs.Add(new Vector2(l, 0f));
        uvs.Add(new Vector2(r, 0f));
        uvs.Add(new Vector2(r, 1f));
        uvs.Add(new Vector2(l, 1f));
        for (int j = 0; j < 4; j++)
        {
            colors.Add(color);
            times.Add(time);
            normals.Add(up);
        }
        tris.Add(k); tris.Add(k + 2); tris.Add(k + 1);
        tris.Add(k); tris.Add(k + 3); tris.Add(k + 2);
    }

    void Corner(Vector3 middle, Vector3 off)
    {
        verts.Add(keepsCorners ? middle : middle + off);
        corners.Add(off);
    }
}
