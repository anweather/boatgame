// Where a place lies in a rock laid in layers (#1660, StoneLayers): which layer, how far up it and in what part, and which column, block, plate or cleft of it.
public enum LayerBreak { Columns, Blocks, Plates, Buttresses, Masses }

public enum LayerPart { Soft, Stone, Mass, Top }

public readonly struct LayerHere
{
    public readonly int layer;
    public readonly float up, thick, soft, stone, top;

    public LayerHere(int layer, float up, float thick, float soft, float stone, float top)
    {
        this.layer = layer;
        this.up = up;
        this.thick = thick;
        this.soft = soft;
        this.stone = stone;
        this.top = top;
    }

    public LayerPart Part => up < soft ? LayerPart.Soft : up < stone ? LayerPart.Stone : up < top ? LayerPart.Mass : LayerPart.Top;

    public LayerHere Unsoftened => new(layer, up, thick, 0f, stone, top);

    public LayerHere Higher(float by) => new(layer, up + by, thick, soft, stone, top);
}

public struct LayerJoint
{
    public int i, j, layer, made;
    public float x, z;

    public const int Stone = 1, CleftEast = 2, CleftNorth = 3;

    public bool Any => made != 0;
    public bool Cleft => made > Stone;
    public bool Same(in LayerJoint o) => i == o.i && j == o.j && layer == o.layer && made == o.made;
}
