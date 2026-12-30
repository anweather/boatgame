using UnityEngine;

// The valley isle's ground as it stands, cell for cell as its file has it (#1770), for whoever counts by the file's cells: the fire's heights and looks are then the ground one walks on, its river and lakes water, its raised banks and worn slopes where they are. Nothing for the isle as the file has it.
public static class OneGround
{
    public const float RiverBeyond = 300f;

    public static IsleFileGround Of(IMadeGround made)
    {
        if (made is not RiverGround { before: IsleFileGround file } river) return made is IsleFileGround { Worn: true } worn ? worn : null;
        var metres = file.Metres();
        var moved = new bool[metres.Length];
        var looks = (byte[])file.Looks.Clone();
        Vector2 low = river.land.low - Vector2.one * RiverBeyond, high = river.land.high + Vector2.one * RiverBeyond;
        GridRows.Each(file.h, y =>
        {
            for (int x = 0; x < file.w; x++)
            {
                var p = file.Middle(x, y);
                if (p.x < low.x || p.y < low.y || p.x > high.x || p.y > high.y) continue;
                int k = y * file.w + x;
                metres[k] = river.HeightAt(p);
                moved[k] = true;
                looks[k] = (byte)river.GroundAt(p);
            }
        });
        return file.Reshaped(metres, moved, looks);
    }
}
