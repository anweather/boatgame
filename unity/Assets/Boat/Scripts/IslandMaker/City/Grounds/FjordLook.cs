using UnityEngine;

// What the fjord test ground is covered with, the forms its heights are made of, and a scree cone.
public enum FjordCover { Water, Mud, Sand, Shingle, Grass, Heather, Moss, Scree, Rock, Slab, Snow }

public enum FjordForm { Rock, Cone, Fan, Plain, Flat, Seabed }

public readonly struct FjordCone
{
    public readonly Vector2 apex, down;
    public readonly float top, toe, deep, eases;
    public readonly Vector2[] couloir;

    public FjordCone(Vector2 apex, Vector2 down, float top, float toe, float deep, float eases, Vector2[] couloir)
    {
        this.down = down;
        this.eases = eases;
        this.apex = apex;
        this.deep = deep;
        this.top = top;
        this.toe = toe;
        this.couloir = couloir;
    }
}
