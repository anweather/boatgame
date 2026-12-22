using UnityEngine;

// A baked fire's frames laid on a square flipbook sheet (X37): frame i at column i % Columns, row i / Columns counted from the top, each frame upright. Two sheets of RGB bytes, top row first as a PNG keeps them: the fire's (R heat, G soot) and the motion's (R and G the drift to the next frame, 0.5 still, MotionRange frames at 0 or 1).
public sealed class FireSheet
{
    public const float MotionRange = 0.25f;

    public readonly int Columns, Frame, Size;
    public readonly byte[] Fire, Motion;

    public FireSheet(int frames, int frame)
    {
        Columns = Mathf.CeilToInt(Mathf.Sqrt(frames));
        Frame = frame;
        Size = Columns * frame;
        Fire = new byte[Size * Size * 3];
        Motion = new byte[Size * Size * 3];
    }

    public Vector2Int Corner(int index) => new Vector2Int(index % Columns * Frame, index / Columns * Frame);

    public int Pixel(int index, int x, int y)
    {
        var c = Corner(index);
        return (c.y + Frame - 1 - y) * Size + c.x + x;
    }

    public static byte Byte(float v) => (byte)(v <= 0f ? 0 : v >= 1f ? 255 : (int)(v * 255f + 0.5f));

    public static float Unbyte(byte b) => b / 255f;

    public static float MotionFrom(byte b) => (b / 255f - 0.5f) * 2f * MotionRange;

    public static FireSheet Of(FireFrames frames)
    {
        var sheet = new FireSheet(frames.Count, frames.Size);
        int n = frames.Size;
        float scale = 0.5f / MotionRange;
        for (int f = 0; f < frames.Count; f++)
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    int i = y * n + x, p = sheet.Pixel(f, x, y) * 3;
                    sheet.Fire[p] = Byte(frames.Heat[f][i]);
                    sheet.Fire[p + 1] = Byte(frames.Soot[f][i]);
                    sheet.Motion[p] = Byte(0.5f + frames.MoveX[f][i] * scale);
                    sheet.Motion[p + 1] = Byte(0.5f + frames.MoveY[f][i] * scale);
                }
        return sheet;
    }
}
